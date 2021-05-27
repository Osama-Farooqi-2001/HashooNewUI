IF OBJECTPROPERTY(object_id('SP_GET_RECIPE_LIST_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_RECIPE_LIST_DETAIL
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


CREATE PROCEDURE [dbo].[SP_GET_RECIPE_LIST_DETAIL]  (
 @Transaction_ID  nvarchar(100)
)
 
AS
 
  BEGIN --1
  DECLARE @Recipe_ID INT
       SELECT @Recipe_ID = Recipe_ID
	   FROM RECIPE_MASTER
	   WHERE Transaction_ID = @Transaction_ID
	  
	  BEGIN
	   DECLARE  @GetUnitPrice TABLE   (iUnitPrice money
									      ,iItem_ID nvarchar(100)
										   )
       
	   	   DECLARE  @GetCostOfSale TABLE   (Cost_of_Sale money
									      ,	iItem_ID nvarchar(100)
										  , iRecipe_ID int
										   )

			 INSERT INTO @GetUnitPrice (iUnitPrice,iItem_ID)
								select Cast(dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) as decimal(18,2)) as UnitPrice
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
	;With Getalldata as (   SELECT rid.Recipe_Item_Detail_ID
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
		 ,       gs.Cost_of_Sale  as Cost_of_Sale
		 ,      Cast(rid.Loss_Percentage as decimal(18,2)) as Loss_Percentage
		 ,      rid.Actual_Quantity
		  ,     rid.Comment
		  ,      Cast(up.iUnitPrice  as decimal(18,2)) AvgUnitPrice
		  ,		rid.BaseUnit
		 ,      rm.Sale_Price
	   FROM RECIPE_MASTER rm
	   INNER JOIN  RECIPE_ITEM_DETAIL rid ON rm.Recipe_ID = rid.Recipe_ID
	   INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = rid.Item_ID
	   LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
	   INNER JOIN SETUP_ITEM_MEASURMENT_TYPE simt ON simt.Measurment_Type_ID = rid.Stand_Portion_UoM 
	   
	    LEFT JOIN @GetUnitPrice up ON up.iItem_ID = rid.Item_ID
	   LEFT JOIN @GetCostOfSale gs ON gs.iItem_ID = rid.Item_ID
	   WHERE 1=1
	   AND rm.Recipe_ID = @Recipe_ID)

	     select Recipe_Item_Detail_ID,Recipe_ID,Ingredient_Type_ID,Item_ID,Item_Name
	   ,Item_Group_Name,Category_ID,POT_Quantity,Stand_Portion_UoM,UOM,Weight,Cost_of_Sale,
	   
	   Loss_Percentage,Actual_Quantity,Comment,AvgUnitPrice,BaseUnit
	   
	   ,Cast((Cost_of_Sale / Sale_Price) * 100 as decimal(18,2)) as CostOfPercent from Getalldata

	   end
	   
		    
   END --1