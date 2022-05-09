IF OBJECTPROPERTY(OBJECT_ID('SP_GET_WAREHOUSE_FOOD_BEVERAGES_DATA_BY_PROPERTY_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_WAREHOUSE_FOOD_BEVERAGES_DATA_BY_PROPERTY_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*

*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Warehouse Data on Based of Property ID.

MO = Muhammad Owais
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       09-04-2020       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_WAREHOUSE_FOOD_BEVERAGES_DATA_BY_PROPERTY_ID] 
	@Property_ID INT
AS

	BEGIN
 
		  SELECT 
				SWM.Warehouse_ID 
		  ,		SWM.Warehouse_Name 
		  FROM setup_warehouse_master swm
		  INNER JOIN SETUP_WAREHOUSE_DETAIL SWD ON SWD.Warehouse_ID = SWM.Warehouse_ID
		  WHERE 1 = 1 
				AND Branch_ID = @Property_ID
				AND IsActive = 1
				AND SWD.Category_ID IN (1,21)
		  ORDER BY 2 
	END