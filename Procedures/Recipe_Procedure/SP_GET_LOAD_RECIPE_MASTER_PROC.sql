IF OBJECTPROPERTY(object_id('SP_GET_LOAD_RECIPE_MASTER'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_LOAD_RECIPE_MASTER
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


CREATE PROCEDURE [dbo].[SP_GET_LOAD_RECIPE_MASTER](
  @p_Employee_ID           INT
  
)
 
AS
 
  BEGIN --1
      BEGIN
            SELECT sdm.Department_ID
			,      sdm.Name Department_Name
			,      sepm.Branch_ID
			,      sbm.Branch_Name
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER sepm
			inner join SETUP_EMPLOYEE_COMPANY_MASTER secm ON sepm.Employee_ID = sepm.Employee_ID
			Inner join SETUP_BRANCH_MASTER  sbm ON sbm.Branch_ID = sepm.Branch_ID
			Inner join SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = secm.department_id
			WHERE 1=1
			AND sepm.Employee_ID  = @p_Employee_ID
			Order by Branch_Name
     END
	 BEGIN

			SELECT Recipe_Cuisine_ID,Recipe_Cuisine
			FROM Setup_Recipe_Cuisine_Master
			WHERE 1=1
			AND Is_Active = 1
			Order by Recipe_Cuisine
    END
	BEGIN
			SELECT Restaurant_ID ,Restaurant_Name
			FROM Setup_Restaurant_Master
			WHERE 1=1
			AND Is_Active = 1
			AND Property_ID = (SELECT Branch_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND employee_ID  =@p_Employee_ID )
			Order by Restaurant_Name
	END
	BEGIN
	     
		With GetFirstLevel as ( SELECT Category_ID
								 FROM SETUP_CATEGORY_MASTER
								 WHERE 1=1
								 AND Category_Name IN ('FOOD','BEVERAGE'))
		    SELECT 
				Category_Code
			  ,	Category_Name AS Category_Name
              , Category_ID
			FROM SETUP_CATEGORY_MASTER
			WHERE Root_Category_ID <> 0 
			and Category_Name <> ''
			and Root_Category_ID in (select Category_ID from GetFirstLevel)
			AND Root_Category_ID 
			NOT IN (
						SELECT Category_ID 
						FROM SETUP_CATEGORY_MASTER 
						WHERE 1=1 
						AND Root_Category_ID <> 0
					)
		 Order by Category_Name
		 
		 END
		 BEGIN

		 SELECT Recipe_Cuisine_ID,Recipe_Cuisine
		 FROM SETUP_RECIPE_CUISINE_MASTER
		 WHERE 1=1
		 AND Is_Active = 1
		 Order by Recipe_Cuisine
         END
		 BEGIN
		SELECT Measurment_Type_ID ,Measurment_Type_Name

		FROM SETUP_ITEM_MEASURMENT_TYPE
		where Measurment_Type_ID in (5,
13,
149,
82,88,268)
		order by Measurment_Type_Name
		END
		BEGIN

		;With GetFirstLevelCategory as (Select Category_ID,Category_Name from SETUP_CATEGORY_MASTER Where Root_Category_ID = 0 and Category_Name in ('FOOD','BEVERAGE')),

		getallsecondlevel as (Select secc.Category_ID,sec.Category_Name
								from GetFirstLevelCategory gflc
							  INNER JOIN SETUP_CATEGORY_MASTER sec ON sec.Root_Category_ID  =  gflc.Category_ID
							  INNER JOIN SETUP_CATEGORY_MASTER secc ON secc.Root_Category_ID = sec.Category_ID)

		 
		select Item_ID,isim.Name
		from getallsecondlevel thr
		INNER JOIN INVENTORY_setup_item_master isim ON isim.Category_ID= thr.Category_ID
		AND Is_Active = 1
		  ORder by isim.Name
		  END

		  BEGIN
		  with GetAllFirstLevelCategory as (Select Category_ID,Category_Name from SETUP_CATEGORY_MASTER Where Root_Category_ID = 0 and Category_Name in ('FOOD','BEVERAGE')),

		  Getsecondlevel as (Select secc.Category_ID,sec.Category_Name
								from GetAllFirstLevelCategory gflc
							  INNER JOIN SETUP_CATEGORY_MASTER sec ON sec.Root_Category_ID  =  gflc.Category_ID
							  INNER JOIN SETUP_CATEGORY_MASTER secc ON secc.Root_Category_ID = sec.Category_ID)

							  select scm.Category_ID,scm.Category_Name,scm.Category_Code
							  from Getsecondlevel gsl
							  inner join SETUP_CATEGORY_MASTER scm  on gsl.Category_ID = scm.Category_ID
							  Order by Category_Name
		  END

		  BEGIN
		   SELECT Recipe_Category_ID ,Recipe_Category
		   FROM SETUP_RECIPE_CATEGORY_MASTER
		   WHERE 1=1
		   AND Is_Active = 1
		   Order by Recipe_Category
		  END

		       SELECT Item_ID,Name
			  FROM INVENTORY_setup_item_master
			  WHERE 1=1
			  AND substring(Item_ID,0,3) IN ('01','02')
			  AND Is_Active = 1
				Order by name
		    
   END --1