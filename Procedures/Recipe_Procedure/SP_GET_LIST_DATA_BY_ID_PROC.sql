IF OBJECTPROPERTY(object_id('SP_GET_LIST_DATA_BY_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_LIST_DATA_BY_ID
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


CREATE PROCEDURE [dbo].[SP_GET_LIST_DATA_BY_ID]  (
 @Recipe_ID  int
)
 
AS
 
  BEGIN --1
       BEGIN
	   Declare @CompanyLogg nvarchar(100),@TotalCostOfSale money
	   select @CompanyLogg =  substring(Transaction_ID,1,3) from RECIPE_MASTER
	   where Recipe_ID=  @Recipe_ID

	   Declare @Branch_ID  int

	   select @Branch_ID = Property_ID
	   from recipe_master
	   where recipe_id = @Recipe_ID

	   DECLARE  @GetUnitPrice TABLE   (iUnitPrice money
									      ,iItem_ID nvarchar(100)
										   )
       
	   	   DECLARE  @GetCostOfSale TABLE   (Cost_of_Sale money
									      ,	iItem_ID nvarchar(100)
										  , iRecipe_ID int
										   )


								INSERT INTO @GetUnitPrice (iUnitPrice,iItem_ID)
								select Cast(dbo.GET_AVG_UNIT_PRICE_RECIPE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) as decimal(18,2)) as UnitPrice
								,rid.Item_ID
								from RECIPE_MASTER rm
								INNER JOIN  RECIPE_ITEM_DETAIL rid ON rm.Recipe_ID = rid.Recipe_ID
								INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = rid.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER scm1 on scm1.Category_ID=  scm.Root_Category_ID
								INNER join SETUP_CATEGORY_MASTER scm2 on scm2.Category_ID = scm1.Root_Category_ID
								INNER join SETUP_WAREHOUSE_DETAIL swd on swd.Category_ID = scm2.Category_ID
								INNER join setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID
								WHERE 1=1
							    AND rm.Recipe_ID = @Recipe_ID
								and swm.branch_id = @branch_id

							    INSERT INTO @GetCostOfSale(Cost_of_Sale,iItem_ID,iRecipe_ID) 

		                        select CASE WHEN (simt.Measurment_Type_Name = sm.Measurment_Type_Name)

		                        THEN Cast((up.iUnitPrice * rid.Actual_Quantity)  + ((up.iUnitPrice * rid.Actual_Quantity) * ISNULL(rid.Loss_Percentage,0) / 100) as decimal(18,2)) --Formula No 1


								WHEN (simt.Measurment_Type_Name <> sm.Measurment_Type_Name) and dbo.GET_RECIPE_COM_CONFIG(simt.Measurment_Type_Name) = 1

										                                                        --Cost Of Sale          -- For Loss Calculation
									THEN CAST(((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * rid.Actual_Quantity)  +    ((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * rid.Actual_Quantity) * ISNULL(rid.Loss_Percentage,0) / 100 as Decimal(18,2)) -- Formula no 2

                                WHEN (simt.Measurment_Type_Name <> sm.Measurment_Type_Name) AND dbo.GET_RECIPE_COM_CONFIG(simt.Measurment_Type_Name) IS NULL AND dbo.GET_RECIPE_COM_CONFIG(sm.Measurment_Type_Name)  = 0
										    
									THEN CAST(((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * rid.Actual_Quantity)  +    ((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * rid.Actual_Quantity) * ISNULL(rid.Loss_Percentage,0) / 100 as Decimal(18,2)) -- Formula no 3
                                           
								WHEN (simt.Measurment_Type_Name <> sm.Measurment_Type_Name) AND dbo.GET_RECIPE_COM_CONFIG(simt.Measurment_Type_Name) IS NULL AND dbo.GET_RECIPE_COM_CONFIG(sm.Measurment_Type_Name)  = 1
										    
								THEN CAST(((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * (rid.Actual_Quantity  * 1000))  +  ((up.iUnitPrice / ISNULL(simt.Consists_of_Qty,1)) * (rid.Actual_Quantity  * 1000)) * ISNULL(rid.Loss_Percentage,0) / 100    as decimal(18,2)) -- Formula no 4

								WHEN (simt.Measurment_Type_Name <> sm.Measurment_Type_Name) AND dbo.GET_RECIPE_COM_CONFIG(simt.Measurment_Type_Name)   = 0
									THEN Cast(((up.iUnitPrice * 1000) * rid.Actual_Quantity) + ((up.iUnitPrice * 1000) * rid.Actual_Quantity) * rid.Loss_Percentage / 100 as decimal(18,2))
								END as Cost_of_Sale
								,rid.Item_ID
								,rm.Recipe_ID
		                       from RECIPE_MASTER  rm
								   INNER JOIN  RECIPE_ITEM_DETAIL rid ON rm.Recipe_ID = rid.Recipe_ID
								   INNER JOIN INVENTORY_setup_item_master inv on inv.Item_ID = rid.Item_ID
								   LEFT JOIN @GetUnitPrice up on up.iItem_ID=  rid.Item_ID
								   INNER JOIN SETUP_ITEM_MEASURMENT_TYPE simt ON inv.Measurement_Type = simt.Measurment_Type_Name -- UOM
								   LEFT JOIN SETUP_ITEM_MEASURMENT_TYPE sm ON sm.Measurment_Type_ID = rid.Stand_Portion_UoM -- Stand Portion UOM
							   where 1=1
							   and rm.Recipe_ID = @Recipe_ID


        select @TotalCostOfSale =  SUM(Cost_of_Sale)
		from @GetCostOfSale
	   
	 --;With getAllDatabyLifoMethod as (        SELECT CASE WHEN simt.Measurment_Type_Name = 'KG'
		--													THEN  SUM(ISNUll(cast((dbo.GET_AVG_UNIT_PRICE(rid.Item_ID,getdate(),swm.Warehouse_ID,getdate()) /ISNULL(simt.Consists_of_Qty,1)) * rid.Quantity as decimal(18,2)) * Cast(rid.Loss_Percentage as decimal(18,2)) / 100,0) + (cast((dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / ISNULL(simt.Consists_of_Qty,1)/1000) * rid.Quantity as decimal(18,2))))
		--													ELSE  SUM(ISNULL(cast((dbo.GET_AVG_UNIT_PRICE(rid.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / ISNULL(simt.Consists_of_Qty,1)/1000) * rid.Quantity as decimal(18,2)) * Cast(rid.Loss_Percentage as decimal(18,2)) / 100,0) + cast((dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / ISNULL(simt.Consists_of_Qty,1)/1000) * rid.Quantity as decimal(18,2))) 
		--												 END as TotalCostOfSale,rid.Recipe_ID
	                                      
		--									   FROM RECIPE_ITEM_DETAIL rid
		--									   inner join SETUP_ITEM_MEASURMENT_TYPE simt on simt.Measurment_Type_ID= rid.Stand_Portion_UoM
		--									   INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = rid.Item_ID
		--									   INNER join SETUP_CATEGORY_MASTER scm on scm.Category_ID=  inv.Category_ID
		--									    LEFT JOIN SETUP_CATEGORY_MASTER scm1 on scm1.Category_ID=  scm.Root_Category_ID
		--									   LEFT join SETUP_CATEGORY_MASTER scm2 on scm2.Category_ID = scm1.Root_Category_ID
		--									   LEFT join SETUP_WAREHOUSE_DETAIL swd on swd.Category_ID = scm2.Category_ID
		--									   LEFT join setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID
		--									   WHERE 1=1 
		--									   AND Recipe_ID =@Recipe_ID GROUP BY simt.Measurment_Type_Name,rid.Recipe_ID) 
		--						,GetSum as (select SUM(TotalCostOfSale) as TotalCostOfSale,Recipe_ID from getAllDatabyLifoMethod group by Recipe_ID)
							
	   SELECT DISTINCT 
					   rm.Recipe_ID
					  ,rm.Category_ID
					  ,scm.Category_Name as Major_Gorup
					  ,rm.Department_ID
					  ,sdm.Name
					  ,rm.Recipe_Cuisine_ID
					  ,srcm.Recipe_Cuisine
					  ,rm.Property_ID
					  ,sbm.Branch_Name
					  ,Cast(rm.Recipe_Yield as Decimal(18,2)) as Recipe_Yield
					  ,rm.Restaurant_ID
					  ,srm.Restaurant_Name 
					  ,rm.Recipe_ID
					  ,rm.Recipe_Title
					  ,rm.Transaction_ID
					  ,srcm1.Recipe_Category_ID
					  ,srcm1.Recipe_Category 
					  ,Cast(rm.Production_Loss as Decimal(18,2)) as Production_Loss
					  ,rm.Units_of_Measurement
					  ,Cast(rm.Portion_Size as Decimal(18,2)) as Portion_Size
					  ,Cast(rm.Number_of_Portion as Decimal(18,2)) as Number_of_Portion  
					  ,rm.Comment
					  ,rm.Portion_UoM

					  --Calculation Master Part

					  ,Cast(rm.Net_Weight as decimal(18,2))   AS  Net_Weight -- Total Ingrdient of weight
					  ,Cast((rm.Net_Weight / rm.Number_of_Portion) AS Decimal(18,2)) AS CalWeightPort
					   ,Cast((rm.Net_Weight / rm.Number_of_Portion) AS Decimal(18,2)) AS WeightPort
					  ,Cast(rm.Sale_Price as decimal(18,2))   AS Sale_Price
					  ,Cast(@TotalCostOfSale / rm.Number_of_Portion AS Decimal(18,2)) TotalCostofSale
					  ,Cast(((@TotalCostOfSale / rm.Number_of_Portion)  / Sale_Price)  * 100 As Decimal(18,2)) as COSPercent
					  ,Cast(Sale_Price - (@TotalCostOfSale / rm.Number_of_Portion) AS Decimal(18,2))  AS CM
					  ,Cast(100 - Cast(((@TotalCostOfSale / rm.Number_of_Portion)  / Sale_Price)  * 100 As Decimal(18,2)) as decimal(18,2)) as CMPercent
					  --,Cast(100 - (aslf.TotalCostOfSale / rm.Number_of_Portion) AS Decimal(18,2))  AS CMPercent
					  ,ImageURL
					  ,@CompanyLogg as Companylogo
	   FROM RECIPE_MASTER rm 
	   LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = rm.Category_ID
	   INNER JOIN SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = rm.Department_ID
	   INNER JOIN SETUP_RECIPE_CUISINE_MASTER srcm ON srcm.Recipe_Cuisine_ID  = rm.Recipe_Cuisine_ID
	   INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = rm.Property_ID
	   INNER JOIN SETUP_RESTAURANT_MASTER srm ON srm.Restaurant_ID = rm.Restaurant_ID
	   INNER JOIN SETUP_RECIPE_CATEGORY_MASTER srcm1 ON srcm1.Recipe_Category_ID= rm.Recipe_Category_ID
	  
	   WHERE 1=1
	   AND rm.Recipe_ID = @Recipe_ID
	   --GROUP BY rm.Recipe_ID
				--	  ,rm.Category_ID,scm.Category_Name ,rm.Department_ID
				--	  ,sdm.Name
				--	  ,rm.Recipe_Cuisine_ID
				--	  ,srcm.Recipe_Cuisine
				--	  ,rm.Property_ID
				--	  ,sbm.Branch_Name,rm.Recipe_Yield, rm.Restaurant_ID
				--	  ,srm.Restaurant_Name 
				--	  ,rm.Recipe_ID
				--	  ,rm.Recipe_Title
				--	  ,rm.Transaction_ID
				--	  ,srcm1.Recipe_Category_ID
				--	  ,srcm1.Recipe_Category,rm.Production_Loss,rm.Units_of_Measurement,rm.Portion_Size,rm.Number_of_Portion
 			--		  ,rm.Comment
				--	  ,rm.Portion_UoM,rm.Net_Weight,rm.Sale_Price ,ImageURL
	   
	   END







	   BEGIN

	     SELECT rid.Actual_Quantity
		 ,      rid.Comment
		 ,      rid.Ingredient_Type_ID
		 ,      rid.Is_Active
		 ,      rid.Item_ID
		 ,      rid.Loss_Percentage
		 ,      rid.Parent_Recipe_ID
		 ,      rid.Quantity
		 ,      rid.Stand_Portion_UoM
		 ,      rid.Weight
	   FROM RECIPE_MASTER rm
	   INNER JOIN  RECIPE_ITEM_DETAIL rid ON rm.Recipe_ID = rid.Recipe_ID
	   LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = rm.Category_ID
	   INNER JOIN SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = rm.Department_ID
	   INNER JOIN SETUP_RECIPE_CUISINE_MASTER srcm ON srcm.Recipe_Cuisine_ID  = rm.Recipe_Cuisine_ID
	   INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = rm.Property_ID
	   INNER JOIN SETUP_RESTAURANT_MASTER srm ON srm.Restaurant_ID = rm.Restaurant_ID
	    
	   WHERE 1=1
	   AND rm.Recipe_ID = @Recipe_ID
      END

	  BEGIN

	   



		;with Getalldata as (	   SELECT   rid.Recipe_Item_Detail_ID
									 ,      rid.Recipe_ID
									 ,      rid.Ingredient_Type_ID
									 ,      rid.Item_ID
									 ,      inv.Name as Item_Name
									 ,      scm.Category_Name  as Item_Group_Name
									 ,      scm.Category_ID
									 ,      Cast(rid.Quantity as decimal(18,2)) as POT_Quantity
									 ,      simt.Measurment_Type_ID as Stand_Portion_UoM
									 ,      simt.Measurment_Type_Name  as 'UOM'
									 ,      rid.Weight
                                     ,      gs.Cost_of_Sale  as Cost_of_Sale
									 ,      Cast(rid.Loss_Percentage as decimal(18,2)) as Loss_Percentage
									 ,      rid.Actual_Quantity
									 ,      rid.Comment
									 ,      Cast(up.iUnitPrice  as decimal(18,2)) AvgUnitPrice
									 ,		rid.BaseUnit
									 ,      rm.Sale_Price
									 ,      rm.Number_of_Portion
							   FROM RECIPE_MASTER rm
								   INNER JOIN  RECIPE_ITEM_DETAIL rid ON rm.Recipe_ID = rid.Recipe_ID
								   INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = rid.Item_ID
								   LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
								   INNER JOIN SETUP_ITEM_MEASURMENT_TYPE simt ON simt.Measurment_Type_ID = rid.Stand_Portion_UoM
								   LEFT JOIN @GetUnitPrice up ON up.iItem_ID = rid.Item_ID
								   LEFT JOIN @GetCostOfSale gs ON gs.iItem_ID = rid.Item_ID
							   WHERE 1=1
								AND rm.Recipe_ID = @Recipe_ID)

	  	   select distinct Recipe_Item_Detail_ID
	         ,Recipe_ID
			 ,Ingredient_Type_ID
			 ,Item_ID
			 ,Item_Name
			 ,Item_Group_Name
			 ,Category_ID
			 ,POT_Quantity
			 ,Stand_Portion_UoM
			 ,UOM
			 ,Weight
			 ,Cast(Cost_of_Sale as decimal(18,2)) as Cost_of_Sale, 
	         Loss_Percentage
			 ,Actual_Quantity
			 ,Comment
			 ,AvgUnitPrice
			 ,BaseUnit
	         ,Cast((Cost_of_Sale / Sale_Price) * 100 as decimal(18,2)) as CostOfPercent 
			 from Getalldata


	  END
	   
		    
   END --1