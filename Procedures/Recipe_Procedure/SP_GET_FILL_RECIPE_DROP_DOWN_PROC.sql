IF OBJECTPROPERTY(object_id('SP_GET_FILL_RECIPE_DROP_DOWN'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_FILL_RECIPE_DROP_DOWN
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_GET_FILL_RECIPE_DROP_DOWN]  
 
AS
 
  BEGIN --1
       
	    SELECT Branch_ID,Branch_Name
		FROM SETUP_BRANCH_MASTER
		WHERE 1=1
		AND IsActive = 1
		Order by Branch_Name 	   
		    

	  
		SELECT 
			Category_Code
			,	Category_Name AS Category_Name
            , Category_ID
		FROM SETUP_CATEGORY_MASTER
		WHERE Root_Category_ID <> 0 
		AND Root_Category_ID 
		NOT IN (
					SELECT Category_ID 
					FROM SETUP_CATEGORY_MASTER 
					WHERE 1=1 
					AND Root_Category_ID <> 0
				)
		 Order by Category_Name

			SELECT Restaurant_ID ,Restaurant_Name
			FROM Setup_Restaurant_Master
			WHERE 1=1
			AND Is_Active = 1 
			Order by Restaurant_Name

			SELECT Recipe_Cuisine_ID,Recipe_Cuisine
			FROM SETUP_RECIPE_CUISINE_MASTER
			WHERE 1=1
			AND Is_Active = 1
			Order by Recipe_Cuisine
   END --1