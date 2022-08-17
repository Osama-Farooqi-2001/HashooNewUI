IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PRCLONE_BY_ITEM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PRCLONE_BY_ITEM
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Search PR Clone By Item.

ZA = Zuhair Ali
HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       ZA			  Created. 
   002       17-08-2022       HA			  Updated (for Cer Type).

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_PRCLONE_BY_ITEM]
(	
	@PR_ID INT
)
 
AS
BEGIN --1
	DECLARE @p_IsCatalog BIT  
	,		@p_Branch_ID INT

	SELECT @p_IsCatalog = AMR.Is_Catalog FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR WHERE AMR.Administrative_Material_Requisition_ID = @PR_ID
	SELECT @p_Branch_ID = AMR.BranchID FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR WHERE AMR.Administrative_Material_Requisition_ID = @PR_ID

	SELECT

	CONVERT(VARCHAR(40), AMR.Material_Required_Date, 103) AS Material_Required_Date
,	CASE WHEN AMR.Is_Catalog = 1 THEN 'Yes' ELSE 'No' END AS Is_Catalog
,	AMR.AMR_Type_ID
,	amr.Category_ID
	FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
	
	WHERE 1=1
	AND AMR.Administrative_Material_Requisition_ID = @PR_ID

	IF @p_IsCatalog = 1
	BEGIN

 	SELECT
	ROW_NUMBER() OVER( ORDER BY AMRID.AMR_Item_Detail_ID ASC) AS SNO
,	AMRID.AMR_Item_Detail_ID
,	AMRID.Category_ID
,	ISIM.Expenditure_Type_ID AS ItemType
,	SCM.Category_Name
,	AMRID.Item_ID
,	ISIM.Name AS Item_Name
,	IMST.Measurment_Type_Name AS Measurement_Type
,	AMRID.Item_Description AS Item_Description
,	AMRID.Quantity
,	AMRID.Estimated_Unit_Price AS Unit_Price
,	SPM.Name AS Purpose_Name
,	ET.Expenditure_Type_Name
,	AMRID.Expense_Budget_ID
,	AMRID.Estimated_Unit_Price * AMRID.Quantity AS ItemTotalPrice
,	AMRID.BudgetHead_Name AS BudgetHead
,	AMRID.Expense_Budget_ID
,	AMRM.Expenditure_Type_ID
,	BudgetedStatus = ''
,	budgetedValueBefore = 0
,	budgetedValueAfter = 0
,	ISIM.FixAssets AS Fix_Asset_Code
,	CM.Supplier_ID
,	SSM.Supplier_Name
,	CM.Effective_Date
,	CM.Validity_Date
,	AMRID.Catalog_ID
,	AMRID.Catalog_Item_Detail_ID
,   AMRM.AMR_Type_ID
,	isnull(AMRM.CER_Type_Id,0) as CER_Type_Id

	FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm
	INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID	ON	amrm.Administrative_Material_Requisition_ID			=		AMRID.Administrative_Material_Requisition_ID
	LEFT JOIN SETUP_CATEGORY_MASTER SCM									ON	amrm.Category_ID									=		SCM.Category_ID
	LEFT JOIN INVENTORY_setup_item_master ISIM							ON	AMRID.Item_ID										=		ISIM.Item_ID
	INNER JOIN SETUP_CATALOG_ITEM_DETAIL scid							ON	scid.Item_ID										=		ISIM.Item_ID AND scid.ItemIsActive = 1
	INNER JOIN SETUP_CATALOG_MASTER CM									ON	CM.Catalog_ID										=		SCID.Catalog_ID
	INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING sbm						ON	sbm.Catalogue_ID									=		CM.Catalog_ID AND sbm.Branch_ID = @p_branch_ID AND GETDATE() BETWEEN CM.Effective_Date AND CM.Validity_Date
	INNER JOIN setup_supplier_master ssm								ON	ssm.Supplier_ID										=		CM.Supplier_ID
	LEFT JOIN SETUP_ITEM_MEASURMENT_TYPE IMST							ON	ISIM.Measurement_Type								=		IMST.Measurment_Type_Name
	LEFT JOIN setup_purpose_master SPM									ON	AMRID.Purpose_ID									=		SPM.Purpose_ID
	LEFT JOIN SETUP_EXPENDITURE_TYPE ET									ON	ISIM.Expenditure_Type_ID							=		ET.Expenditure_Type_ID
	
	WHERE 1=1

	AND AMRID.Administrative_Material_Requisition_ID =  @PR_ID

	END


	IF @p_IsCatalog = 0
	BEGIN

 	SELECT
	ROW_NUMBER() OVER( ORDER BY AMRID.AMR_Item_Detail_ID ASC) AS SNO
,	AMRID.AMR_Item_Detail_ID
,	AMRID.Category_ID
,	ISIM.Expenditure_Type_ID AS ItemType
,	SCM.Category_Name
,	AMRID.Item_ID
,	ISIM.Name AS Item_Name
,	IMST.Measurment_Type_Name AS Measurement_Type
,	AMRID.Item_Description AS Item_Description
,	AMRID.Quantity
,	AMRID.Estimated_Unit_Price AS Unit_Price
,	SPM.Name AS Purpose_Name
,	ET.Expenditure_Type_Name
,	AMRID.Expense_Budget_ID
,	AMRID.Estimated_Unit_Price * AMRID.Quantity AS ItemTotalPrice
,	AMRID.BudgetHead_Name AS BudgetHead
,	AMRID.Expense_Budget_ID
,	AMRM.Expenditure_Type_ID
,	BudgetedStatus = ''
,	budgetedValueBefore = 0
,	budgetedValueAfter = 0
,	ISIM.FixAssets as Fix_Asset_Code
,	'' AS Supplier_Name
,	'' AS Supplier_ID
,	'' AS Effective_Date
,	'' AS Validity_Date
,	'' AS Catalog_ID
,	'' AS Catalog_Item_Detail_ID
,   AMRM.AMR_Type_ID
,	isnull(AMRM.CER_Type_Id,0) as CER_Type_Id

	FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm
	INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID	ON	amrm.Administrative_Material_Requisition_ID			=		AMRID.Administrative_Material_Requisition_ID
	LEFT JOIN SETUP_CATEGORY_MASTER SCM									ON	amrm.Category_ID									=		SCM.Category_ID
	LEFT JOIN INVENTORY_setup_item_master ISIM							ON	AMRID.Item_ID										=		ISIM.Item_ID
	LEFT JOIN SETUP_ITEM_MEASURMENT_TYPE IMST							ON	ISIM.Measurement_Type								=		IMST.Measurment_Type_Name
	LEFT JOIN setup_purpose_master SPM									ON	AMRID.Purpose_ID									=		SPM.Purpose_ID
	LEFT JOIN SETUP_EXPENDITURE_TYPE ET									ON	ISIM.Expenditure_Type_ID							=		ET.Expenditure_Type_ID
	
	WHERE 1=1

	AND AMRID.Administrative_Material_Requisition_ID =  @PR_ID

	END


END --1