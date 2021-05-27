IF OBJECTPROPERTY(object_id('SP_GET_RECIPE_LIST_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_RECIPE_LIST_DATA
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


CREATE PROCEDURE [dbo].[SP_GET_RECIPE_LIST_DATA]  (
@MajorGroup		int = null
,@Property_ID	int  = null
,@RecipeCuisine int = null
,@RecipeGroup	int = null
,@From_Date		varchar(max) = null
,@To_Date		varchar(max) = null
,@RecipeTitle   NVarchar(Max) = null
)
 
AS
 
  BEGIN --1
       
	   SELECT distinct rm.Category_ID,scm.Category_Name as Major_Gorup,rm.Department_ID,sdm.Name
	   ,rm.Recipe_Cuisine_ID,srcm.Recipe_Cuisine,rm.Property_ID,sbm.Branch_Name
	   ,rm.Recipe_Yield
	   ,rm.Restaurant_ID,srm.Restaurant_Name 
	   ,rm.Recipe_ID
	   ,rm.Recipe_Title
	   ,rm.Transaction_ID
	   FROM RECIPE_MASTER rm
	   INNER JOIN  RECIPE_ITEM_DETAIL rid ON rm.Recipe_ID = rid.Recipe_ID
	   LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = rm.Category_ID
	   INNER JOIN SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = rm.Department_ID
	   INNER JOIN SETUP_RECIPE_CUISINE_MASTER srcm ON srcm.Recipe_Cuisine_ID  = rm.Recipe_Cuisine_ID
	   INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = rm.Property_ID
	   INNER JOIN SETUP_RESTAURANT_MASTER srm ON srm.Restaurant_ID = rm.Restaurant_ID
	    
	   WHERE 1=1
	   AND (rm.Property_ID = @Property_ID OR @Property_ID = -1)
	   AND (rm.Recipe_Cuisine_ID = @RecipeCuisine OR @RecipeCuisine = -1)
	   AND (rm.Category_ID = @MajorGroup OR @MajorGroup = -1)
	   AND (rm.Restaurant_ID = @RecipeGroup OR 1 = -1)
	   AND rm.Recipe_Title like '%' + @RecipeTitle + '%' OR rm.Recipe_Title IS NOT NULL
	   and rm.Is_Active=  1
	   Order by rm.Transaction_ID

		    
   END --1