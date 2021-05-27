IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMARTICLE_GRIDVIEW_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMARTICLE_GRIDVIEW_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Item Article Grid View Details
ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        13-12-2017       ZA  Created.                  
_________    ___________    _______ _____________________________________
  002        12-04-2019       MO    Update and add store item check      
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMARTICLE_GRIDVIEW_DATA]
	@ItemName		varchar(100)
,	@Category_Id	varchar(100)
,	@Form_Id		int
,	@Row_Index		int
AS
BEGIN

DECLARE @PageSize   int
,		@Count		int

SELECT 
	@PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = @Form_Id


;WITH Data AS (

	SELECT 
	ROW_NUMBER() OVER (ORDER BY I.Item_Id) AS SNO
,	I.Category_ID AS [Category ID]
--,	dbo.GET_ROOT_CATEGORY(I.Category_ID) AS Category
,   dbo.GET_ROOT_CATEGORY_ITEM_ARTICLE(I.Category_ID) AS Category
,	I.Item_Id AS 'Item ID'
,	I.name AS Name
,	I.Description
,	I.Part_No AS 'Part No.'
,	I.Measurement_Type AS 'Measurement Type'
,	ET.Expenditure_Type_Name AS 'ExpenseName'
,	I.Item_Location AS Location
,	CASE WHEN I.Item_Type = 'L' THEN 'Local' ELSE 'Imported' END AS Type
,	I.Item_Mode AS Mode
,	ISNULL(I.Minimum_Level,0) AS [Min Level]
,	ISNULL(I.Maximum_Level,0) AS [Max Level]
,	ISNULL(I.Reorder_Level,0) AS [Reorder Level]
,	CONVERT(VARCHAR,I.Last_Price,102) AS [Last Price]
,	CONVERT(VARCHAR,I.Standard_Price,102) AS [Standard Price]
,	W.Warehouse_Name AS Warehouse
,	CASE WHEN I.Is_Active = '1' THEN 'Yes' ELSE 'No' END AS Active
,	I.Asset_Code AS AssetCode
,	I.Employee_Tagging AS Employee_Tagging
,	SFHM.Financial_Head AS Financial_Head
,	CASE WHEN I.Technical_Assessment_Required = '1' THEN 'Yes' ELSE 'No' END AS Technical_Assessment_Required
,	CASE WHEN I.IsPerishable = '1' THEN 'Yes' ELSE 'No' END AS IsPerishable
,	CASE WHEN I.Is_Serialized = '1' THEN 'Yes' ELSE 'No' END AS Is_Serialized
,	CASE WHEN I.MostFrequentItems = '1' THEN 'Yes' ELSE 'No' END AS MostFrequentItems
,	CASE WHEN I.Is_Store_Item = '1' THEN 'Yes' ELSE 'No' END AS Store_Item

	FROM 
	inventory_setup_Item_master I 
	LEFT JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = I.Expenditure_Type_ID
	LEFT JOIN setup_category_master C on I.Category_ID=C.Category_ID 
	LEFT JOIN setup_warehouse_master W on I.Warehouse_ID=W.warehouse_ID 
	LEFT OUTER JOIN SETUP_FINANCIAL_HEAD_MASTER  SFHM on SFHM.Financial_Head_ID = I.Financial_Head_ID
	WHERE 1=1
	AND Name LIKE '%'+ @ItemName +'%'
	AND (I.Category_ID = @Category_Id OR @Category_Id = '-1')
	)
	SELECT * FROM Data
	WHERE 1=1
	AND SNO BETWEEN'' + CONVERT(Varchar,@Row_Index) + '' AND '' + CONVERT(Varchar,@Row_Index+@PageSize) + ''
	
	ORDER BY
	Category
,	Name
	ASC

	SELECT COUNT(I.Item_ID) FROM 	
	inventory_setup_Item_master I 
	LEFT JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = I.Expenditure_Type_ID
	LEFT JOIN setup_category_master C on I.Category_ID=C.Category_ID 
	LEFT JOIN setup_warehouse_master W on I.Warehouse_ID=W.warehouse_ID 
	LEFT OUTER JOIN SETUP_FINANCIAL_HEAD_MASTER  SFHM on SFHM.Financial_Head_ID = I.Financial_Head_ID
	WHERE 1=1
	AND I.Name LIKE '%'+ @ItemName +'%'
	AND (I.Category_ID = @Category_Id OR @Category_Id = '-1')
	--AND I.Item_ID BETWEEN'' + CONVERT(Varchar,@Row_Index) + '' AND '' + CONVERT(Varchar,@Row_Index+@PageSize) + ''

	SELECT Page_Size
	FROM SETUP_PAGING_MASTER
	WHERE 1=1
	AND Form_Id = @Form_Id
--	SELECT @LENGTHSTR = LEN(@TextFilter)
--	IF @LENGTHSTR > 0 AND @DdownFilter = '0' 	
--	BEGIN
--		SET @STR = @STR + ' WHERE 1=1 AND I.Name Like ''%'+ @TextFilter +'%'''
--	END
	
--	ELSE IF @DdownFilter != '0' AND @LENGTHSTR > 0
--	BEGIN
--		SET @STR = @STR + ' WHERE 1=1 AND I.Name Like ''%'+ @TextFilter +'%'
--		SET @STR = @STR + ' AND I.Category_ID = ' + @DdownFilter + ''
--	END

--	ELSE IF @DdownFilter != '0' AND @LENGTHSTR <= 0
--	BEGIN
--		SET @STR = @STR + ' WHERE 1=1 AND I.Category_ID = ' + CAST(@DdownFilter AS VARCHAR) + ''
--	END
	
--	ELSE IF @DdownFilter = '0' AND @LENGTHSTR <= 0
--	BEGIN
--		SET @STR = @STR + ' '
--	END

--	SET @STR = @STR + ' ORDER BY
--	Category
--,	Name
--,	Item_ID'
	
--	--SELECT @STR
--	EXEC sp_executesql @STR

END