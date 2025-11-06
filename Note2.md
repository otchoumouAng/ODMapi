Bonjour Gemini.

Nous reprenons aujourd'hui le projet ODMapi, une API Web C# (.NET 6+) destinée à une application mobile de traçabilité de lots.

Nous avons passé beaucoup de temps à définir et à déboguer l'architecture centrale. L'objectif principal est de gérer les transferts de lots (partiels ou totaux) et les réceptions.

Le concept le plus important à retenir est l'architecture "Dual-Step" (à double étape) que nous avons validée. Elle est transactionnelle et gérée par le TransfertLotController.

Voici le résumé de l'architecture "Dual-Step" :

1. Le "Grand Livre" vs. l'"En-tête"

La Vérité du Stock : La table V2_MouvementStock est le "Grand Livre" comptable. C'est elle qui détient la vérité absolue du stock.

Calcul du Stock : Le stock disponible n'est jamais lu depuis V2_Lot. Il est toujours calculé en temps réel (via SUM(quantite * sens)) par la fonction [dbo].[Vente_CalCulateAvailableLot].

L'En-tête : La table V2_Lot n'est qu'un "pointeur". Lors d'un transfert, elle est mise à jour pour pointer vers le dernier morceau déplacé (par exemple, le stock en transit au magasin 3 ou au magasin de re-usinage -2).

2. La Logique "Dual-Step" (Transfert & Réception)

Le TransfertLotController est l'orchestrateur. Il ouvre une transaction SQL et effectue deux étapes :

Pour un NOUVEAU TRANSFERT (POST /api/transfertlot)

Étape A : Écrire l'En-tête

Le TransfertLotRepository appelle [dbo].[V5_Transfert_Lot_New].

Cette SP crée la ligne dans V5_Transfert_Lot ET met à jour l'en-tête V2_Lot (ex: ltStockMagasinID = 3).

Étape B : Écrire le Mouvement

Le MouvementStockRepository (via IMouvementStockRepository) appelle [dbo].[V2_MouvementStock_New].

Il insère le mouvement de sortie (Sens = -1) depuis le magasin d'origine.

Fin : Le TransfertLotController fait un Commit ou un Rollback sur les deux opérations.

Pour une NOUVELLE RÉCEPTION (PUT /api/transfertlot/{id}/reception)

Étape A : Mettre à jour l'En-tête

Le TransfertLotRepository appelle [dbo].[V5_TransfertLot_Reception_Modify].

Cette SP met à jour la ligne V5_Transfert_Lot (statut 'RE') ET met à jour l'en-tête V2_Lot vers le magasin de destination final.

Étape B : Écrire le Mouvement

Le MouvementStockRepository (via IMouvementStockRepository) appelle [dbo].[V2_MouvementStock_New].

Il insère le mouvement d'entrée (Sens = 1) dans le magasin de destination.

Fin : Le TransfertLotController fait un Commit ou un Rollback.

Fichiers Clés du Projet (Novembre 2025)

TransfertLotController.cs (L'orchestrateur transactionnel)

TransfertLotRepository.cs (Gère l'Étape A)

MouvementStockRepository.cs (Gère l'Étape B)

IMouvementStockRepository.cs (L'interface pour l'injection)

Program.cs (Où l'injection AddScoped<IMouvementStockRepository, MouvementStockRepository>() est configurée)

TransfertLot.cs / MouvementStock.cs (Les modèles DTO et entités)

Procédures Stockées Clés


1. Fonction de Calcul (Le Cœur du Système)
[dbo].[Vente_CalCulateAvailableLot] (Fonction)

Description : C'est la "logique fondamentale" de votre stock. Elle calcule le stock réel (sacs, poids, etc.) d'un lot en additionnant (SUM) tous ses mouvements (+1 ou -1) depuis la table V2_MouvementStock. C'est grâce à elle que le stock d'un même lot peut être réparti dans plusieurs magasins.

2. Flux Transactionnel (Écriture : Créer & Modifier)
[dbo].[V5_Transfert_Lot_New]

Description : Étape A du Transfert. Crée l'enregistrement d'en-tête dans V5_Transfert_Lot et met à jour l'en-tête V2_Lot (par ex: ltStockMagasinID = 3 pour le transit).

[dbo].[V5_TransfertLot_Reception_Modify]

Description : Étape A de la Réception. Met à jour l'enregistrement V5_Transfert_Lot (change le statut en 'RE', ajoute les infos de réception) et met à jour l'en-tête V2_Lot vers le magasin de destination final.

[dbo].[V2_MouvementStock_New] 

Description : Étape B (Transfert & Réception). C'est la procédure appelée par votre API C# (via AddMouvementTransactionnel) pour insérer le mouvement comptable (Sens = -1 pour une sortie, Sens = 1 pour une entrée) dans le "grand livre" V2_MouvementStock.

3. Flux de Sélection (Lecture & Reporting)
[dbo].[V4_Lot_SelectLot]

Description : "Quoi transférer ?" Affiche les lots disponibles dans un magasin d'origine, en utilisant Vente_CalCulateAvailableLot pour s'assurer que leur stock est supérieur à zéro.

# PROCEDURE MODIFIER #

[dbo].[V4_Lot_SelectLotReception]

Description : "Quoi recevoir ?" Une autre procédure pour lister les lots prêts à être réceptionnés (probablement ceux en transit).

[dbo].[V5_Transfert_Lot_Select]

Description : "Historique & Filtres des Transferts." C'est la procédure de lecture principale utilisée par votre TransfertLotRepository. Elle peut lister l'historique (@EnTransit = 0) ou lister spécifiquement les lots "En attente de Réception" (@EnTransit = 1).

[dbo].[V2_MouvementStock_Select]

Description : "Historique des Mouvements." Affiche l'historique brut de toutes les écritures du "grand livre" V2_MouvementStock.

[dbo].[V5_StatutStockLot_Select]

Description : "Rapport de Stock (Global)." Affiche un état agrégé (GROUP BY) du stock total par magasin, produit, grade, etc.

[dbo].[V5_StatutStockLot_SelectDetail]

Description : "Rapport de Stock (Détaillé)." Fournit le détail du rapport de stock, avec une logique spéciale pour afficher les lots en transit si @magasinID = 3.




#Exemple de code postman:
-> Nouveau transfert

http://localhost:5104/api/transfertlot

{
    "campagneID": "2024/2025",
    "siteID": 1,
    "lotID": "2e3fe217-fa18-41f9-9362-8e5f5d76c612",
    "numeroLot": "1001",
    "numBordereauExpedition": "B-100-TEST",
    "magasinExpeditionID": 2,
    "nombreSacsExpedition": 50,
    "nombrePaletteExpedition": 2,
    "tareSacsExpedition": 5.0,
    "tarePaletteExpedition": 30.0,
    "poidsBrutExpedition": 3160.0,
    "poidsNetExpedition": 3125.0,
    "immTracteurExpedition": "TRACT-001",
    "immRemorqueExpedition": "REM-001",
    "dateExpedition": "2025-11-01T15:30:00Z",
    "commentaireExpedition": "Test transfert partiel via Postman",
    "statut": "NA",
    "magReceptionTheoID": 139,
    "produitID": 1,
    "exportateurID": 17,
    "modeTransfertID": 2,
    "typeOperationID": 1,
    "mouvementTypeID":30,
    "creationUtilisateur": "postman_test",
    "certificationID": 1,
    "sacTypeID": 1
}


Reponse:

{
    "id": "005b3ae0-ec13-461c-b506-93fc32c70364",
    "campagneID": "2024/2025",
    "siteID": 1,
    "siteNom": null,
    "lotID": "2e3fe217-fa18-41f9-9362-8e5f5d76c612",
    "numeroLot": "1001",
    "exportateurID": 17,
    "exportateurNom": null,
    "numeroExpedition": "24VT0020",
    "numBordereauExpedition": "B-100-TEST",
    "magasinExpeditionID": 2,
    "magasinExpeditionNom": null,
    "nombreSacsExpedition": 50,
    "nombrePaletteExpedition": 2,
    "tareSacsExpedition": 5.0,
    "tarePaletteExpedition": 30.0,
    "poidsBrutExpedition": 3160.0,
    "poidsNetExpedition": 3125.0,
    "immTracteurExpedition": "TRACT-001",
    "immRemorqueExpedition": "REM-001",
    "dateExpedition": "2025-11-01T15:30:00Z",
    "commentaireExpedition": "Test transfert partiel via Postman",
    "numBordereauReception": null,
    "magasinReceptionID": null,
    "magasinReceptionNom": null,
    "nombreSacsReception": null,
    "nombrePaletteReception": null,
    "poidsNetReception": null,
    "poidsBrutReception": null,
    "tareSacsReception": null,
    "tarePaletteReception": null,
    "immTracteurReception": null,
    "immRemorqueReception": null,
    "commentaireReception": null,
    "dateReception": null,
    "statut": "NA",
    "desactive": null,
    "creationUtilisateur": "postman_test",
    "creationDate": "0001-01-01T00:00:00",
    "modificationUtilisateur": null,
    "modificationDate": null,
    "magReceptionTheoID": 139,
    "magReceptionTheoNom": null,
    "modeTransfertID": 2,
    "typeOperationID": 1,
    "certificationID": 1,
    "produitID": 1,
    "sacTypeID": 1,
    "rowVersionKey": "AAAAAAAAw2o="
}



-> Nouvelle réception

http://localhost:5104/api/transfertlot/af7ddb8c-f8e5-42d5-a8ec-e17804af9e3e/reception

{
    "dateReception": "2025-11-02T13:40:00Z",
    "destinationID": 139,
    "modificationUser": "postman_reception_4005",
    "immTracteurRec": "TRACT-RECEP-02",
    "immRemorqueRec": "REM-RECEP-02",
    "numBordereauRec": "BR-RECEP-4005",
    "commentaireRec": "Test réception du lot 4005 OK",
    "statut": "RE",
    "mouvementTypeId":31,
    "nombreSac": 5,
    "nombrePalette": 1,
    "poidsNetRecu": 321.0,
    "tareSacRecu": 4.0,
    "poidsBrut": 325.0,
    "tarePaletteArrive": 0.0,
    "rowVersionKey": "AAAAAAAAw3M="
}


Reponse:

{
    "message": "Réception du lot validée avec succès.",
    "newRowVersionKey": "AAAAAAAAw3k="
}