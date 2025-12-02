USE [DigitalFlow.tnci]
GO
/****** Object:  StoredProcedure [dbo].[V5_Transfert_Lot_Select]    Script Date: 11/10/2025 4:49:26 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
ALTER PROCEDURE [dbo].[V5_Transfert_Lot_Select] 
	-- Add the parameters for the stored procedure here
	@CropYear Varchar(9) = '{Tous}',
	@StartDate DateTime,   
	@EndDate DateTime,
	@siteID int  = -1,
	@ExportateurID int  = -1,
	@statut varchar(2) = '-1',
	@MagasinExpeditionID int,
	@MagasinReceptionID int,
	@EnTransit int 
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

   select 
		tfID ID,
		tfCampagneID CampagneID,
		tfSiteID SiteID,
		S.siNom SiteNom,
		tfLotID LotID,
		tfNumeroExpedition NumeroExpedition,
		tfNumBordereauExpedition NumBordereauExpedition,
		tfMagasinExpeditionID MagasinExpeditionID,
		ME.maDesignation MagasinExpeditionNom,
		tfNombreSacsExpedition NombreSacsExpedition,
		tfNombrePaletteExpedition NombrePaletteExpedition,
		tfTareSacsExpedition TareSacsExpedition,
		tfTarePaletteExpedition TarePaletteExpedition,
		tfPoidsBrutExpedition PoidsBrutExpedition,
		tfPoidsNetExpedition PoidsNetExpedition,
		tfImmTracteurExpedition ImmTracteurExpedition,
		tfImmRemorqueExpedition ImmRemorqueExpedition,
		tfDateExpedition DateExpedition,
		tfCommentaireExpedition CommentaireExpedition,
		tfNumBordereauReception NumBordereauReception,
		tfMagasinReceptionID MagasinReceptionID,
		MR.maDesignation MagasinReceptionNom,
		tfNombreSacsReception NombreSacsReception,
		tfNombrePaletteReception NombrePaletteReception,
		tfPoidsNetReception PoidsNetReception,
		tfPoidsBrutReception PoidsBrutReception,
		tfTareSacsReception TareSacsReception,
		tfTarePaletteReception TarePaletteReception,
		tfImmTracteurReception ImmTracteurReception,
		tfImmRemorqueReception ImmRemorqueReception,
		tfCommentaireReception CommentaireReception,
		tfDateReception DateReception,
		tfStatut Statut,
		tfDesactive Desactive,
		tfCreationUtilisateur CreationUtilisateur,
		tfCreationDate CreationDate,
		tfModificationUtilisateur ModificationUtilisateur,
		tfModificationDate ModificationDate,
		tfRowVersion RowVersionKey,
		ltNumeroLot NumeroLot,
		ltExportateurID ExportateurID,
		Ex.exNom ExportateurNom,
		tfMagReceptionTheo MagReceptionTheoID,
		Mtheo.maDesignation MagReceptionTheoNom,
		Typ.tpEntreeSortie mvEntreeSortie,
		Typ.tpID TypeOperationID,
		Typ.tpDesignation LibelleTypeOperation,
		Md.mdID ModeTransfertID,
		Md.mdDesignation LibelleModeTransfert,
		LOT.ltCertificationID AS CertificationID,
		LOT.ltProduitID AS ProduitID,
		MS.mvEmballageTypeID AS SacTypeID
	from Dbo.V5_Transfert_Lot TF
		inner join Dbo.V2_Magasin ME on ME.maID = TF.tfMagasinExpeditionID
		left join dbo.V2_Magasin MR on MR.maID = TF.tfMagasinReceptionID
		left join dbo.V2_Magasin Mtheo on Mtheo.maID = TF.tfMagReceptionTheo
		inner join dbo.Site S on TF.tfSiteID = S.siID
		inner join dbo.V2_Lot LOT on LOT.ltID = TF.tfLotID
		inner join dbo.Exportateur EX on EX.exID = LOT.ltExportateurID
		left join dbo.V6_TypeOperation Typ on Typ.tpID = TF.tfTypeOperationID
		left join dbo.V6_ModeTransfert Md on Md.mdID = TF.tfModeTransfertID
		left join dbo.V2_MouvementStock MS ON TF.tfID = MS.mvObjetEnStockID --AND MS.mvSens = -1
	where (@EnTransit = cast(0 as int) and (
			(@CropYear = '{Tous}' or TF.tfCampagneID = @CropYear)
			and (@MagasinExpeditionID = -1 or TF.tfMagasinExpeditionID = @MagasinExpeditionID)
			and (@MagasinReceptionID = -1 or TF.tfMagasinReceptionID = @MagasinReceptionID)
			and (@siteID = -1 or TF.tfSiteID = @siteID)
			and (@ExportateurID = -1 or LOT.ltExportateurID = @ExportateurID)
			AND (@StartDate  is null or CAST(TF.tfDateExpedition as Date) >= CAST(@StartDate as Date))
			AND (@EndDate is null or CAST(TF.tfDateExpedition as Date) <= CAST(@EndDate as Date))
			AND (@statut = '-1' or TF.tfDesactive = cast(@statut as int))
			)	
		)
		or (
				@EnTransit = cast(1 as int) 
				and  (
						TF.tfDesactive = 0 and LOT.ltStockMagasinID = 3
					and (@CropYear = '{Tous}' or TF.tfCampagneID = @CropYear)
					AND TF.tfDateReception is null
					and (@MagasinExpeditionID = -1 or TF.tfMagasinExpeditionID = @MagasinExpeditionID)					
					and (@siteID = -1 or TF.tfSiteID = @siteID)
					and (@ExportateurID = -1 or LOT.ltExportateurID = @ExportateurID)
				)
		)
		OR (
			@EnTransit = cast(2 as int) 
			and (
			(@CropYear = '{Tous}' or TF.tfCampagneID = @CropYear)
			and (@MagasinExpeditionID = -1 or TF.tfMagasinExpeditionID = @MagasinExpeditionID)
			and (@MagasinReceptionID = -1 or TF.tfMagasinReceptionID = @MagasinReceptionID)
			and (@siteID = -1 or TF.tfSiteID = @siteID)
			and (TF.tfMagasinReceptionID is not null)
			and (@ExportateurID = -1 or LOT.ltExportateurID = @ExportateurID)
			AND (@StartDate  is null or CAST(TF.tfDateExpedition as Date) >= CAST(@StartDate as Date))
			AND (@EndDate is null or CAST(TF.tfDateExpedition as Date) <= CAST(@EndDate as Date))
			AND (@statut = '-1' or TF.tfDesactive = cast(@statut as int))
			)	
		)
END
