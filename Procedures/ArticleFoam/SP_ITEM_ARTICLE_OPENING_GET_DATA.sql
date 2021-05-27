IF OBJECTPROPERTY(OBJECT_ID('SP_ITEM_ARTICLE_OPENING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ITEM_ARTICLE_OPENING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Article Opening Item Search Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       25-02-2019       MO			  Created.      
_________    ___________    _______		_____________________________________
   002       18-03-2019       MO			  Updated.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ITEM_ARTICLE_OPENING_GET_DATA]
@ItemName NVARCHAR(20)
,@Category_Id NVARCHAR(20)
AS
BEGIN

;WITH Data AS (

	SELECT 
	I.Category_ID AS [Category ID]
,   dbo.GET_ROOT_CATEGORY_ITEM_ARTICLE(I.Category_ID) AS Category
,	I.Item_Id AS 'Item ID'
,	I.name AS Name
,	I.Description
,	I.Measurement_Type AS 'Measurement Type'
,	ET.Expenditure_Type_Name AS 'ExpenseName'
,	CASE WHEN I.Item_Type = 'L' THEN 'Local' ELSE 'Imported' END AS Type
,	CASE WHEN I.Is_Active = '1' THEN 'Yes' ELSE 'No' END AS Active
,	CASE WHEN I.IsPerishable = '1' THEN 'Yes' ELSE 'No' END AS IsPerishable
,	CASE WHEN I.Is_Serialized = '1' THEN 'Yes' ELSE 'No' END AS Is_Serialized
,	CASE WHEN I.MostFrequentItems = '1' THEN 'Yes' ELSE 'No' END AS MostFrequentItems

	FROM 
	inventory_setup_Item_master I 
	LEFT JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = I.Expenditure_Type_ID
	LEFT JOIN setup_category_master C on I.Category_ID=C.Category_ID 
	WHERE 1=1
	AND Name LIKE '%'+ @ItemName +'%'
	AND (I.Category_ID = @Category_Id OR @Category_Id = '-1')
	)
	SELECT * FROM Data
	WHERE 1=1
	ORDER BY Name ASC
END