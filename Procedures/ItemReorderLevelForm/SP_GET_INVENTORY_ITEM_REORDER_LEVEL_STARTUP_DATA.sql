IF OBJECTPROPERTY(OBJECT_ID('SP_GET_INVENTORY_ITEM_REORDER_LEVEL_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_INVENTORY_ITEM_REORDER_LEVEL_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Inventory Item Reporder Level Startup Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-11-2019       MO			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_INVENTORY_ITEM_REORDER_LEVEL_STARTUP_DATA]
AS
BEGIN

	SELECT
	Branch_ID,
	Branch_Name
	FROM SETUP_BRANCH_MASTER
	WHERE 1=1
	AND IsActive = 1
	ORDER BY Branch_Name

	SELECT DISTINCT CM.Category_Name, CM.Category_ID, CM.Category_Code
	FROM INVENTORY_setup_item_master ISM 
	INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
	WHERE 1 = 1
		  AND ISM.Is_Active = 1
		  ORDER BY 1 ASC
END
