IF OBJECTPROPERTY(OBJECT_ID('SP_BLANKET_PURCHASE_ORDER_TEMPLATE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_BLANKET_PURCHASE_ORDER_TEMPLATE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Blanket Purchase Order Template Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       27-05-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BLANKET_PURCHASE_ORDER_TEMPLATE_DATA]


	@OverGroup_ID		INT

AS
BEGIN

		SELECT DISTINCT
		ROW_NUMBER() OVER(ORDER BY ISM.Name ASC) AS SNO
	,	0 AS BPO_Detail_ID
	,	ISM.Item_ID
	,	ISM.Name AS [Item_Name]
	,	ISM.Measurement_Type AS [Measurement_Type]
	,	ISM.[Description] AS [Description]
	,	SETT.Expenditure_Type_Name AS [Expenditure_Type]
	,	CASE WHEN ISM.Is_Store_Item = 1 THEN 'Stock' ELSE 'Non-Stock' END AS [Stock_Item]
	,	CASE WHEN ISM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS [Is_Perishable]
	,	CASE WHEN ISM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS [Is_Serialized]
	,	'' AS Quantity
	,	'' AS Unit_Price
	,	0.00 AS Total_Price
	,	'' AS TAT_Days
	,	'Yes' AS Is_Active
	,	'UP' AS Flag

		FROM 

		inventory_setup_item_master ISM
		
		INNER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = ISM.Expenditure_Type_ID
		INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = ISM.Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
		INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID

		WHERE 1=1
		AND ISM.Name <> ''
		AND ISM.Is_Active = 1
		AND OG.Category_ID = @OverGroup_ID
		
END