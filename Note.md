#Procedure stockée V5_StatutStockLot_Select

-> Ajoute de LOT.ltID AS LotID dans la selection

#Procedure stockée V2_MouvementStock_Select

-> Ajoute des parenthèses à (@campagneID = '{Toute}' Or MS.mvCampagneID = @campagneID) dans la clause WHERE