IF OBJECTPROPERTY(OBJECT_ID('SP_ARTICLES_USING_BY_PROPERTIES_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_ARTICLES_USING_BY_PROPERTIES_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get articles using by properties report data.

ZA = ZUHAIR ALI

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-07-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ARTICLES_USING_BY_PROPERTIES_REPORT]

				@startRowIndex			INT
	   ,		@Warehouse_ID			INT
	   ,		@Property_ID			INT
	   ,		@Form_ID				INT
	   ,		@Is_Excel_Download		INT
AS
BEGIN

DECLARE	@pageSize INT

SELECT @pageSize = Page_Size FROM SETUP_PAGING_MASTER
WHERE 1 = 1
AND Form_Id = @Form_ID

IF @Is_Excel_Download = 0
BEGIN --Excle Download 0

;WITH PropertyData AS (

		SELECT DISTINCT
		SBM.Branch_Name AS Property
  ,		SCMM.Category_Name AS 'Over Group Category'
  ,		SCM.Category_Name AS 'Major Group Category'
  ,		CM.Category_Name AS  'Item Group Category'
  ,		ISM.Item_ID AS 'Article ID'
  ,		ISM.Name AS 'Item / Article Name'
  ,		ISM.Measurement_Type AS 'UoM'
  ,		ET.Expenditure_Type_Name AS 'Expense Type'
  ,		CASE WHEN ISM.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stockable
  ,		CASE WHEN ISM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Serialized
  ,		CASE WHEN ISM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Perishable
		FROM RECEIPT_DETAIL RD	
		INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = RD.Item_ID
		INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
		INNER JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = ISM.Expenditure_Type_ID
		INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = RM.Branch_ID
		WHERE 1=1 
		AND (ISM.Is_Active = 1)
		AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
		AND (RM.Branch_ID = @Property_ID OR @Property_ID = -1)
		AND (SCMM.Category_ID IN (SELECT Category_ID FROM SETUP_WAREHOUSE_DETAIL WHERE Warehouse_ID = @Warehouse_ID) OR @Warehouse_ID = -1)

		UNION ALL

		SELECT DISTINCT
		SBM.Branch_Name AS Property
  ,		SCMM.Category_Name AS 'Over Group Category'
  ,		SCM.Category_Name AS 'Major Group Category'
  ,		CM.Category_Name AS  'Item Group Category'
  ,		ISM.Item_ID AS 'Article ID'
  ,		ISM.Name AS 'Item / Article Name'
  ,		ISM.Measurement_Type AS 'UoM'
  ,		ET.Expenditure_Type_Name AS 'Expense Type'
  ,		CASE WHEN ISM.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stockable
  ,		CASE WHEN ISM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Serialized
  ,		CASE WHEN ISM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Perishable
		FROM FINANCIAL_YEAR_BALANCE FYB	
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = FYB.Item_ID
		INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
		INNER JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = ISM.Expenditure_Type_ID
		INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = FYB.Property_ID
		WHERE 1=1 
		AND (ISM.Is_Active = 1)
		AND (FYB.Property_ID = @Property_ID OR @Property_ID = -1)
		AND (FYB.Balance_Quantity > 0)
		AND (SCMM.Category_ID IN (SELECT Category_ID FROM SETUP_WAREHOUSE_DETAIL WHERE Warehouse_ID = @Warehouse_ID) OR @Warehouse_ID = -1)

		UNION ALL 

		SELECT DISTINCT
		SBM.Branch_Name AS Property
  ,		SCMM.Category_Name AS 'Over Group Category'
  ,		SCM.Category_Name AS 'Major Group Category'
  ,		CM.Category_Name AS  'Item Group Category'
  ,		ISM.Item_ID AS 'Article ID'
  ,		ISM.Name AS 'Item / Article Name'
  ,		ISM.Measurement_Type AS 'UoM'
  ,		ET.Expenditure_Type_Name AS 'Expense Type'
  ,		CASE WHEN ISM.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stockable
  ,		CASE WHEN ISM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Serialized
  ,		CASE WHEN ISM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Perishable
		FROM MONTHLY_STOCK_DETAIL_BY_PROPERTY FYB	
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = FYB.Item_ID
		INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
		INNER JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = ISM.Expenditure_Type_ID
		INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = FYB.Property_ID
		WHERE 1=1 
		AND (ISM.Is_Active = 1)
		AND (FYB.Property_ID = @Property_ID OR @Property_ID = -1)
		AND (FYB.Balance_Quantity > 0)
		AND (SCMM.Category_ID IN (SELECT Category_ID FROM SETUP_WAREHOUSE_DETAIL WHERE Warehouse_ID = @Warehouse_ID) OR @Warehouse_ID = -1)

	)

,	Count_Data AS ( 

								SELECT	COUNT(*) AS [Count]
						,		(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize
								FROM PropertyData
								
				  )

	SELECT DISTINCT 
	Property
,	[Over Group Category]
,	[Major Group Category]
,	[Item Group Category]
,	[Article ID]
,	[Item / Article Name]
,	UoM
,	[Expense Type]
,	Stockable
,	Serialized
,	Perishable
,	[Count]
,	PageSize
	FROM PropertyData
	CROSS JOIN Count_Data
	ORDER BY Property, [Over Group Category], [Major Group Category], [Item Group Category], [Item / Article Name]
	OFFSET @startRowIndex ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);

END-- END Excel Download 0

ELSE IF @Is_Excel_Download = 1
BEGIN -- Excel Download 1
;WITH PropertyData AS (

		SELECT DISTINCT
		SBM.Branch_Name AS Property
  ,		SCMM.Category_Name AS 'Over Group Category'
  ,		SCM.Category_Name AS 'Major Group Category'
  ,		CM.Category_Name AS  'Item Group Category'
  ,		ISM.Item_ID AS 'Article ID'
  ,		ISM.Name AS 'Item / Article Name'
  ,		ISM.Measurement_Type AS 'UoM'
  ,		ET.Expenditure_Type_Name AS 'Expense Type'
  ,		CASE WHEN ISM.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stockable
  ,		CASE WHEN ISM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Serialized
  ,		CASE WHEN ISM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Perishable
		FROM RECEIPT_DETAIL RD	
		INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = RD.Item_ID
		INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
		INNER JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = ISM.Expenditure_Type_ID
		INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = RM.Branch_ID
		WHERE 1=1 
		AND (ISM.Is_Active = 1)
		AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
		AND (RM.Branch_ID = @Property_ID OR @Property_ID = -1)
		AND (SCMM.Category_ID IN (SELECT Category_ID FROM SETUP_WAREHOUSE_DETAIL WHERE Warehouse_ID = @Warehouse_ID) OR @Warehouse_ID = -1)

		UNION ALL

		SELECT DISTINCT
		SBM.Branch_Name AS Property
  ,		SCMM.Category_Name AS 'Over Group Category'
  ,		SCM.Category_Name AS 'Major Group Category'
  ,		CM.Category_Name AS  'Item Group Category'
  ,		ISM.Item_ID AS 'Article ID'
  ,		ISM.Name AS 'Item / Article Name'
  ,		ISM.Measurement_Type AS 'UoM'
  ,		ET.Expenditure_Type_Name AS 'Expense Type'
  ,		CASE WHEN ISM.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stockable
  ,		CASE WHEN ISM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Serialized
  ,		CASE WHEN ISM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Perishable
		FROM FINANCIAL_YEAR_BALANCE FYB	
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = FYB.Item_ID
		INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
		INNER JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = ISM.Expenditure_Type_ID
		INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = FYB.Property_ID
		WHERE 1=1 
		AND (ISM.Is_Active = 1)
		AND (FYB.Property_ID = @Property_ID OR @Property_ID = -1)
		AND (FYB.Balance_Quantity > 0)
		AND (SCMM.Category_ID IN (SELECT Category_ID FROM SETUP_WAREHOUSE_DETAIL WHERE Warehouse_ID = @Warehouse_ID) OR @Warehouse_ID = -1)

		UNION ALL 

		SELECT DISTINCT
		SBM.Branch_Name AS Property
  ,		SCMM.Category_Name AS 'Over Group Category'
  ,		SCM.Category_Name AS 'Major Group Category'
  ,		CM.Category_Name AS  'Item Group Category'
  ,		ISM.Item_ID AS 'Article ID'
  ,		ISM.Name AS 'Item / Article Name'
  ,		ISM.Measurement_Type AS 'UoM'
  ,		ET.Expenditure_Type_Name AS 'Expense Type'
  ,		CASE WHEN ISM.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stockable
  ,		CASE WHEN ISM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Serialized
  ,		CASE WHEN ISM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Perishable
		FROM MONTHLY_STOCK_DETAIL_BY_PROPERTY FYB	
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = FYB.Item_ID
		INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
		INNER JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = ISM.Expenditure_Type_ID
		INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = FYB.Property_ID
		WHERE 1=1 
		AND (ISM.Is_Active = 1)
		AND (FYB.Property_ID = @Property_ID OR @Property_ID = -1)
		AND (FYB.Balance_Quantity > 0)
		AND (SCMM.Category_ID IN (SELECT Category_ID FROM SETUP_WAREHOUSE_DETAIL WHERE Warehouse_ID = @Warehouse_ID) OR @Warehouse_ID = -1)

	)

	SELECT DISTINCT 
	Property
,	[Over Group Category]
,	[Major Group Category]
,	[Item Group Category]
,	[Article ID]
,	[Item / Article Name]
,	UoM
,	[Expense Type]
,	Stockable
,	Serialized
,	Perishable
	FROM PropertyData
	ORDER BY Property, [Over Group Category], [Major Group Category], [Item Group Category], [Item / Article Name]

END -- END Excel Download 1

END