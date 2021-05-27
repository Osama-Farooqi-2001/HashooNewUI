IF OBJECTPROPERTY(OBJECT_ID('SP_GET_INVENTORY_ITEM_REORDER_LEVEL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_INVENTORY_ITEM_REORDER_LEVEL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Inventory Item Reorder Level Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       21-11-2019       MO			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_INVENTORY_ITEM_REORDER_LEVEL_DATA]
@Property INT,
@ItemGroup INT
AS
BEGIN


	SELECT
	INV.Item_ID,
	INV.Name AS Item_Name,
	INV.Measurement_Type,
	CAST(0 AS DECIMAL(18, 2)) AS Minimum_Level,
	CAST(0 AS DECIMAL(18, 2)) AS Reorder_Level,
	CAST(0 AS DECIMAL(18, 2)) AS Maximum_Level
	FROM
	INVENTORY_setup_item_master INV
	WHERE 1 = 1
		  AND INV.Category_ID = @ItemGroup
		  AND INV.Is_Store_Item = 1
		  AND INV.Is_Active = 1
		  AND Item_ID NOT IN (SELECT Item_ID from SETUP_ITEM_STOCK_LEVEL_MASTER WHERE Property_ID = @Property and Category_ID = @ItemGroup )

	UNION ALL

	SELECT
		INV.Item_ID,
		INV.Name AS Item_Name,
		INV.Measurement_Type,
		CAST(ISNULL(SISLM.Minimum_Level, 0) AS DECIMAL(18, 2)) AS Minimum_Level,
		CAST(ISNULL(SISLM.Reorder_Level, 0) AS DECIMAL(18, 2)) AS Reorder_Level,
		CAST(ISNULL(SISLM.Maximum_Level, 0) AS DECIMAL(18, 2)) AS Maximum_Level
	FROM
	INVENTORY_setup_item_master INV
	INNER JOIN SETUP_ITEM_STOCK_LEVEL_MASTER SISLM ON SISLM.Item_ID = INV.Item_ID 
	WHERE 1 = 1
		  AND SISLM.Property_ID = @Property
		  AND SISLM.Category_ID = @ItemGroup
		  AND INV.Is_Store_Item = 1
		  AND INV.Is_Active = 1
	ORDER BY Name

END
