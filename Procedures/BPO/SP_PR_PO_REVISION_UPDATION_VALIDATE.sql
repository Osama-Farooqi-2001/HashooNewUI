IF OBJECTPROPERTY(OBJECT_ID('SP_PR_PO_REVISION_UPDATION_VALIDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_PR_PO_REVISION_UPDATION_VALIDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to check Revision Unit Prices.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       14-07-2021       ZA			  Created.     
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PR_PO_REVISION_UPDATION_VALIDATE] 
(	

	@Property_ID				INT
,	@Transaction_ID				NVARCHAR(30)

)

AS

BEGIN --1

			SET NOCOUNT ON
			
			DECLARE @tState	NVARCHAR(MAX)
			,		@Details NVARCHAR(MAX)
			,		@Prefix VARCHAR(2) = SUBSTRING(@Transaction_ID,4,5)

			DECLARE @CatalogItemDetail TABLE
			(
				CatalogSNo			INT IDENTITY(1,1)
			,	CatalogItem_ID		NVARCHAR(30)
			,	CatalogUnit_Price	DECIMAL(18,2)
			,	CatSupplier_ID		INT
			)

			DECLARE @PRItemDetailData TABLE
			(
				PRSNo				INT IDENTITY(1,1)
			,	PRItem_ID			NVARCHAR(30)
			,	PRUnit_Price		DECIMAL(18,2)
			,	PRTransaction_ID	NVARCHAR(30)
			,	PRSupplier_ID		INT
			)
		 
		BEGIN
		   
						IF (@Prefix = 'PR' OR @Prefix = 'CR')

						BEGIN
						
						INSERT INTO @PRItemDetailData
						(						
							PRItem_ID
						,	PRUnit_Price
						,	PRTransaction_ID
						,	PRSupplier_ID
						)
						SELECT 
							AMRID.Item_ID
						,	ISNULL(AMRID.Estimated_Unit_Price,0)
						,	AMRM.Transaction_ID
						,	AMRID.Supplier_ID
						FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
						WHERE 1=1						
						AND AMRM.Transaction_ID = @Transaction_ID

						INSERT INTO @CatalogItemDetail
						(
							CatalogItem_ID
						,	CatalogUnit_Price
						,	CatSupplier_ID
						)

						SELECT 
						CID.Item_ID
					,	ISNULL(CID.Unit_Price,0)
					,	SCM.Supplier_ID
						FROM SETUP_CATALOG_MASTER SCM
						INNER JOIN SETUP_CATALOG_ITEM_DETAIL CID ON CID.Catalog_ID = SCM.Catalog_ID
						INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING SBM ON SBM.Catalogue_ID = SCM.Catalog_ID
						WHERE 1=1
						AND SBM.Branch_ID = @Property_ID
						AND SCM.Is_Active = 1
						AND CID.ItemIsActive = 1
						AND SBM.Isactive = 1
						AND GETDATE() BETWEEN SCM.Effective_Date AND SCM.Validity_Date
						AND SCM.Supplier_ID IN (SELECT Supplier_ID FROM @PRItemDetailData)
						AND CID.Item_ID IN (SELECT PRItem_ID FROM @PRItemDetailData)

						SELECT
						@Details = STRING_AGG(AMRID.Item_ID + ' - ' + ISM.Name,', ')
						FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
						INNER JOIN @CatalogItemDetail CIDI ON CIDI.CatalogItem_ID = AMRID.Item_ID
						INNER JOIN @PRItemDetailData PRIDD ON PRIDD.PRItem_ID = AMRID.Item_ID
						INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = AMRID.Item_ID
						WHERE 1=1
						AND (AMRM.Transaction_ID = @Transaction_ID)
						AND (CIDI.CatSupplier_ID IN (SELECT Supplier_ID FROM @PRItemDetailData))
						AND (PRIDD.PRItem_ID IN (SELECT PRItem_ID FROM @PRItemDetailData))
						HAVING SUM(CIDI.CatalogUnit_Price) - SUM(PRIDD.PRUnit_Price) <> 0						

					END
					
					ELSE IF @Prefix = 'PO'
					BEGIN

						INSERT INTO @PRItemDetailData
						(						
							PRItem_ID
						,	PRUnit_Price
						,	PRTransaction_ID
						,	PRSupplier_ID
						)
						SELECT 
							POID.Item_ID
						,	ISNULL(POID.Unit_Price,0)
						,	POM.Transaction_ID
						,	POM.Supplier_ID
						FROM PURCHASE_ORDER_ITEM_DETAIL POID
						INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
						WHERE 1=1						
						AND POM.Transaction_ID = @Transaction_ID

						INSERT INTO @CatalogItemDetail
						(
							CatalogItem_ID
						,	CatalogUnit_Price
						,	CatSupplier_ID
						)

						SELECT 
						CID.Item_ID
					,	ISNULL(CID.Unit_Price,0)
					,	SCM.Supplier_ID
						FROM SETUP_CATALOG_MASTER SCM
						INNER JOIN SETUP_CATALOG_ITEM_DETAIL CID ON CID.Catalog_ID = SCM.Catalog_ID
						INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING SBM ON SBM.Catalogue_ID = SCM.Catalog_ID
						WHERE 1=1
						AND SBM.Branch_ID = @Property_ID
						AND SCM.Is_Active = 1
						AND SBM.Isactive = 1
						AND CID.ItemIsActive = 1
						AND GETDATE() BETWEEN SCM.Effective_Date AND SCM.Validity_Date
						AND SCM.Supplier_ID IN (SELECT Supplier_ID FROM @PRItemDetailData)
						AND CID.Item_ID IN (SELECT PRItem_ID FROM @PRItemDetailData)

						SELECT DISTINCT
						@Details = STRING_AGG(POID.Item_ID + ' - ' + ISM.Name,', ')
						FROM PURCHASE_ORDER_ITEM_DETAIL POID
						INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
						INNER JOIN @CatalogItemDetail CIDI ON CIDI.CatalogItem_ID = POID.Item_ID
						INNER JOIN @PRItemDetailData PRIDD ON PRIDD.PRItem_ID = POID.Item_ID
						INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = POID.Item_ID
						WHERE 1=1
						AND (POM.Transaction_ID = @Transaction_ID)
						AND (CIDI.CatSupplier_ID IN (SELECT Supplier_ID FROM @PRItemDetailData))
						AND (PRIDD.PRItem_ID IN (SELECT PRItem_ID FROM @PRItemDetailData))
						HAVING SUM(CIDI.CatalogUnit_Price) - SUM(PRIDD.PRUnit_Price) <> 0

					END
					
		END
		 
		 SELECT @Details
END --1