IF OBJECTPROPERTY(object_id('SP_GET_LIST_RECIPE_DATA_BY_ID_FOR_DETAIL_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_LIST_RECIPE_DATA_BY_ID_FOR_DETAIL_REPORT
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


CREATE PROCEDURE [dbo].[SP_GET_LIST_RECIPE_DATA_BY_ID_FOR_DETAIL_REPORT] --'HHLRC2021000009'  
(
 @Transaction_ID  nvarchar(100)
)
 
AS
 DECLARE @Recipe_ID int,@TotalCostOfSale money,@branchid int
   ,@formula nvarchar(100)=  'F:\HGP2P\Images\RecipeImages\'
 select @Recipe_ID = Recipe_ID,@branchid = Property_ID from RECIPE_MASTER where Transaction_ID = @Transaction_ID
  DECLARE  @GetUnitPrice TABLE   (iUnitPrice money
									      ,iItem_ID nvarchar(100)
										   )
       
	   	   DECLARE  @GetCostOfSale TABLE   (Cost_of_Sale money
									      ,	iItem_ID nvarchar(100)
										  , iRecipe_ID int
										   )

  BEGIN --1
       BEGIN

									INSERT INTO @GetUnitPrice (iUnitPrice,iItem_ID)
									SELECT 
									CAST(dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,GETDATE(),swm.Warehouse_ID,GETDATE()) AS DECIMAL(18,2)) AS UnitPrice
								,	rid.Item_ID
									FROM RECIPE_MASTER rm
									INNER JOIN  RECIPE_ITEM_DETAIL rid ON rm.Recipe_ID = rid.Recipe_ID
									INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = rid.Item_ID
									INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
									INNER JOIN SETUP_CATEGORY_MASTER scm1 on scm1.Category_ID=  scm.Root_Category_ID
									INNER join SETUP_CATEGORY_MASTER scm2 on scm2.Category_ID = scm1.Root_Category_ID
									INNER join SETUP_WAREHOUSE_DETAIL swd on swd.Category_ID = scm2.Category_ID
									INNER join setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID
									WHERE 1=1
									AND rm.Recipe_ID = @Recipe_ID
									and swm.Branch_Id = @branchid

									INSERT INTO @GetCostOfSale(Cost_of_Sale,iItem_ID,iRecipe_ID) 

									SELECT CASE WHEN (simt.Measurment_Type_Name = sm.Measurment_Type_Name)

									THEN CAST((up.iUnitPrice * rid.Actual_Quantity)  + ((up.iUnitPrice * rid.Actual_Quantity) * ISNULL(rid.Loss_Percentage,0) / 100) AS DECIMAL(18,2)) --Formula No 1

									WHEN (simt.Measurment_Type_Name <> sm.Measurment_Type_Name) AND dbo.GET_RECIPE_COM_CONFIG(simt.Measurment_Type_Name) = 1

									--COST OF SALE       -- FOR LOSS CALCULATION
									THEN CAST(((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * rid.Actual_Quantity)  +    ((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * rid.Actual_Quantity) * ISNULL(rid.Loss_Percentage,0) / 100 AS DECIMAL(18,2)) -- Formula no 2

									WHEN (simt.Measurment_Type_Name <> sm.Measurment_Type_Name) AND dbo.GET_RECIPE_COM_CONFIG(simt.Measurment_Type_Name) IS NULL AND dbo.GET_RECIPE_COM_CONFIG(sm.Measurment_Type_Name)  = 0
										    
									THEN CAST(((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * rid.Actual_Quantity)  +    ((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * rid.Actual_Quantity) * ISNULL(rid.Loss_Percentage,0) / 100 AS DECIMAL(18,2)) -- Formula no 3
                                           
									WHEN (simt.Measurment_Type_Name <> sm.Measurment_Type_Name) AND dbo.GET_RECIPE_COM_CONFIG(simt.Measurment_Type_Name) IS NULL AND dbo.GET_RECIPE_COM_CONFIG(sm.Measurment_Type_Name)  = 1
										    
									THEN CAST(((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * (rid.Actual_Quantity  * 1000))  +  ((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * (rid.Actual_Quantity  * 1000)) * ISNULL(rid.Loss_Percentage,0) / 100 AS DECIMAL(18,2)) -- Formula no 4

									WHEN (simt.Measurment_Type_Name <> sm.Measurment_Type_Name) AND dbo.GET_RECIPE_COM_CONFIG(simt.Measurment_Type_Name)   = 0
									THEN CAST(((up.iUnitPrice * 1000) * rid.Actual_Quantity) + ((up.iUnitPrice * 1000) * rid.Actual_Quantity) * rid.Loss_Percentage / 100 AS DECIMAL(18,2))
									END AS Cost_of_Sale
								,	rid.Item_ID
								,	rm.Recipe_ID
									FROM				RECIPE_MASTER  rm
									INNER JOIN			RECIPE_ITEM_DETAIL rid					ON		rm.Recipe_ID			=	rid.Recipe_ID
									INNER JOIN			INVENTORY_setup_item_master inv			ON		inv.Item_ID				=	rid.Item_ID
									LEFT JOIN			@GetUnitPrice up						ON		up.iItem_ID				=	rid.Item_ID
									INNER JOIN			SETUP_ITEM_MEASURMENT_TYPE simt			ON		inv.Measurement_Type	=	simt.Measurment_Type_Name -- UOM
									LEFT JOIN			SETUP_ITEM_MEASURMENT_TYPE sm			ON		sm.Measurment_Type_ID	=	rid.Stand_Portion_UoM -- Stand Portion UOM
									WHERE 1=1
									AND rm.Recipe_ID = @Recipe_ID

									SELECT @TotalCostOfSale =  SUM(Cost_of_Sale)
									FROM @GetCostOfSale

									SELECT DISTINCT 
									rm.Recipe_ID
							  ,		rm.Category_ID
							  ,		scm.Category_Name AS Major_Gorup
							  ,		rm.Department_ID
							  ,		sdm.Name
							  ,		rm.Recipe_Cuisine_ID
							  ,		srcm.Recipe_Cuisine
							  ,		rm.Property_ID
							  ,		sbm.Branch_Name
							  ,		CAST(rm.Recipe_Yield AS DECIMAL(18,2)) as Recipe_Yield
							  ,		rm.Restaurant_ID
							  ,		srm.Restaurant_Name 
							  ,		rm.Recipe_ID
							  ,		rm.Recipe_Title
							  ,		rm.Transaction_ID
							  ,		srcm1.Recipe_Category_ID
							  ,		srcm1.Recipe_Category					 
							  ,		Cast(rm.Production_Loss AS DECIMAL(18,2)) AS Production_Loss
							  ,		rm.Units_of_Measurement
							  ,		Cast(rm.Portion_Size AS DECIMAL(18,2)) AS Portion_Size
							  ,		Cast(rm.Number_of_Portion AS DECIMAL(18,2)) AS Number_of_Portion					  
							  ,		'' Item_ID
							  ,		'' AS Item_Name
							  ,		rm.Comment
							  ,		rm.Portion_UoM
									--Calculation Master Part

							  ,		CAST(rm.Net_Weight AS DECIMAL(18,2)) AS Net_Weight -- Total Ingrdient of weight
							  ,		CAST((rm.Net_Weight / rm.Number_of_Portion) AS DECIMAL(18,2)) AS CalWeightPort
							  ,		CAST((rm.Net_Weight / rm.Recipe_Yield) AS DECIMAL(18,2)) AS WeightPort
							  ,		CAST(rm.Sale_Price AS DECIMAL(18,2)) AS Sale_Price
							  ,		ISNULL(CAST(@TotalCostOfSale / rm.Number_of_Portion AS DECIMAL(18,2)),0) TotalCostofSale
							  ,		ISNULL(CAST(((@TotalCostOfSale / rm.Number_of_Portion)  / Sale_Price)  * 100 AS DECIMAL(18,2)),0) AS COSPercent
							  ,		CAST(Sale_Price - (@TotalCostOfSale / rm.Number_of_Portion) AS DECIMAL(18,2)) AS CM
							  ,		CAST(100 - CAST(((@TotalCostOfSale / rm.Number_of_Portion)  / Sale_Price)  * 100 AS DECIMAL(18,2)) AS DECIMAL(18,2)) AS CMPercent
							  ,		SEPM.First_Name + ' ' + SEPM.Middle_Name + ' ' + SEPM.Last_Name +'/'+ SBMB.Branch_Name+'/'+SDMD.Name AS PreparedByID
							  ,		rm.Created_Date
							  ,		SCO.NT_No AS NTN_No
							  ,		SCO.Sales_Tax_No
							  ,		SEPM.Email
							  ,		SEPM.Mobile_No
							  ,     sepm1.First_Name + ' ' + sepm1.Middle_Name + ' ' + sepm1.Last_Name AS Modified_By_ID 
							  ,     rm.Modified_Date
							  ,     @formula + rm.ImageURL as ImageURL
							  ,		(ISNULL(CAST(@TotalCostOfSale / rm.Number_of_Portion AS DECIMAL(18,2)),0) / rm.Number_of_Portion)  AS CostPerUnit
							,		(ISNULL(CAST(@TotalCostOfSale / rm.Number_of_Portion AS DECIMAL(18,2)),0) / rm.Number_of_Portion) + Cast(rm.Production_Loss AS DECIMAL(18,2)) AS TotalCostPerUnit
									FROM RECIPE_MASTER rm
									LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = rm.Category_ID
									INNER JOIN SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = rm.Department_ID
									INNER JOIN SETUP_RECIPE_CUISINE_MASTER srcm ON srcm.Recipe_Cuisine_ID  = rm.Recipe_Cuisine_ID
									INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = rm.Property_ID
									INNER JOIN SETUP_RESTAURANT_MASTER srm ON srm.Restaurant_ID = rm.Restaurant_ID
									INNER JOIN SETUP_RECIPE_CATEGORY_MASTER srcm1 ON srcm1.Recipe_Category_ID= rm.Recipe_Category_ID	    
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = rm.Created_By_ID
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.Employee_ID = SEPM.Employee_ID
									INNER JOIN SETUP_COMPANY_MASTER SCO ON SCO.Company_ID =  SECM.Company_ID
									LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm1 on sepm1.Employee_ID = rm.Modified_By_ID
									INNER JOIN SETUP_BRANCH_MASTER SBMB ON SBMB.Branch_ID = SEPM.Branch_Id
									INNER JOIN SETUP_DEPARTMENT_MASTER SDMD ON SDMD.Department_ID = SECM.Department_Id
									WHERE 1=1
									AND rm.Recipe_ID = @Recipe_ID
								END
					
		;WITH Getalldata AS (	    
					
									SELECT 
									ROW_NUMBER() OVER (ORDER BY inv.Name) AS Recipe_Item_Detail_ID
							,		rid.Recipe_ID
							,		rid.Ingredient_Type_ID		
							,		rid.Item_ID
							,		inv.Name AS Item_Name
							,		scm.Category_Name AS Item_Group_Name
							,		scm.Category_ID
							,		CAST(rid.Quantity AS DECIMAL(18,2)) as POT_Quantity
							,		simt.Measurment_Type_Name AS Stand_Portion_UoM
							,		simt.Measurment_Type_Name AS 'UOM'
							,		rid.Weight
							,		gs.Cost_of_Sale AS Cost_of_Sale
							,		CAST(rid.Loss_Percentage AS DECIMAL(18,2)) AS Loss_Percentage
							,		rid.Actual_Quantity
							,		rid.Comment
							,		SEPM.First_Name + ' ' + SEPM.Middle_Name + ' ' + SEPM.Last_Name +' / '+ SBM.Branch_Name+' / '+SDM.Name AS PreparedByID
							,		rm.Created_Date
							,		SCO.NT_No AS NTN_No
							,		SCO.Sales_Tax_No
							,		SEPM.Email
							,		SEPM.Mobile_No
							,		CAST(up.iUnitPrice AS DECIMAL(18,2)) AvgUnitPrice
							,		rid.BaseUnit
							,		rm.Sale_Price
							 
									FROM RECIPE_MASTER rm
									INNER JOIN  RECIPE_ITEM_DETAIL rid ON rm.Recipe_ID = rid.Recipe_ID
									INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = rid.Item_ID
									LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
									INNER JOIN SETUP_ITEM_MEASURMENT_TYPE simt ON simt.Measurment_Type_ID = rid.Stand_Portion_UoM
									LEFT JOIN @GetUnitPrice up ON up.iItem_ID = rid.Item_ID
									LEFT JOIN @GetCostOfSale gs ON gs.iItem_ID = rid.Item_ID
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = rm.Created_By_ID
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.Employee_ID = SEPM.Employee_ID
									INNER JOIN SETUP_COMPANY_MASTER SCO ON SCO.Company_ID =  SECM.Company_ID
									INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = SEPM.Branch_Id
									INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
									WHERE 1=1
									AND rm.Recipe_ID = @Recipe_ID  
	   
						   )

									SELECT distinct
									Recipe_Item_Detail_ID
							,		Recipe_ID
							,		Ingredient_Type_ID
							,		Item_ID
							,		Item_Name
							,		Item_Group_Name
							,		Category_ID
							,		POT_Quantity
							,		Stand_Portion_UoM
							,		UOM
							,		[Weight]
							,		Cost_of_Sale
							,		Loss_Percentage
							,		Actual_Quantity
							,		Comment
							,		AvgUnitPrice
							,		BaseUnit	   
							,		CAST((Cost_of_Sale / Sale_Price) * 100 AS DECIMAL(18,2)) AS CostOfPercent
							 
									FROM Getalldata
		    
		END --1