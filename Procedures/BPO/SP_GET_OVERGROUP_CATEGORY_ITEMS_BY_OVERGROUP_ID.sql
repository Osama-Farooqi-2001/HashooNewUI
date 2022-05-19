IF OBJECTPROPERTY(OBJECT_ID('SP_GET_OVERGROUP_CATEGORY_ITEMS_BY_OVERGROUP_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_OVERGROUP_CATEGORY_ITEMS_BY_OVERGROUP_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Overgroup Categories by Overgroup ID.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       12-04-2021      ZA			  Created.   
                  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_OVERGROUP_CATEGORY_ITEMS_BY_OVERGROUP_ID]

@OverGroup_ID INT

AS
BEGIN

SELECT 
ISM.Item_ID,
ISM.Item_ID + '  ---  ' + ISM.Name + '  ---  ' + ISM.Measurement_Type + '  ---  ' + ISM.Description + '  ---  ' + ET.Expenditure_Type_Name + '  ---  ' + CASE WHEN ISM.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END + '  ---  ' + CASE WHEN ISM.IsPerishable = 1 THEN 'Yes' ELSE 'No'END + '  ---  ' + CASE WHEN ISM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Item_Name, 'UP' AS Flag
FROM INVENTORY_setup_item_master ISM
INNER JOIN SETUP_EXPENDITURE_TYPE ET ON ET.Expenditure_Type_ID = ISM.Expenditure_Type_ID
INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = ISM.Category_ID
INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID
WHERE 1=1
AND OG.Category_ID = @OverGroup_ID
AND ISM.Is_Active = 1

END