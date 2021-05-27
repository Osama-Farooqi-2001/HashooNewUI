IF OBJECTPROPERTY(object_id('SP_GET_RECIPE_LIST_DETAIL_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_RECIPE_LIST_DETAIL_REPORT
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


CREATE PROCEDURE [dbo].[SP_GET_RECIPE_LIST_DETAIL_REPORT]  (
 @Transaction_ID  nvarchar(100)
)
 
AS
 
  BEGIN --1
  DECLARE @Recipe_ID INT
       SELECT @Recipe_ID = Recipe_ID
	   FROM RECIPE_MASTER
	   WHERE Transaction_ID = @Transaction_ID
	  
	  BEGIN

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
		 ,      CASE WHEN simt.Measurment_Type_Name = 'KG'
		        THEN  ISNUll(cast((dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / simt.Consists_of_Qty) * rid.Quantity as decimal(18,2)) * Cast(rid.Loss_Percentage as decimal(18,2)) / 100,0) + (cast((dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / simt.Consists_of_Qty/1000) * rid.Quantity as decimal(18,2)))
				ELSE  ISNULL(cast((dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / simt.Consists_of_Qty/1000) * rid.Quantity as decimal(18,2)) * Cast(rid.Loss_Percentage as decimal(18,2)) / 100,0) + cast((dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / simt.Consists_of_Qty/1000) * rid.Quantity as decimal(18,2))
				end as Cost_of_Sale
		,		CAST(rid.Loss_Percentage as decimal(18,2)) as Loss_Percentage
		,		rid.Actual_Quantity
		,		rid.Comment
		,		CAST(dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) AS DECIMAL(18,2)) as AvgUnitPrice
		,		rid.BaseUnit
		,		rm.Sale_Price
	   FROM RECIPE_MASTER rm
	   INNER JOIN  RECIPE_ITEM_DETAIL rid ON rm.Recipe_ID = rid.Recipe_ID
	   INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = rid.Item_ID
	   LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
	   INNER JOIN SETUP_ITEM_MEASURMENT_TYPE simt ON simt.Measurment_Type_ID = rid.Stand_Portion_UoM
	   LEFT JOIN SETUP_CATEGORY_MASTER scm1 on scm1.Category_ID=  scm.Root_Category_ID
	   LEFT join SETUP_CATEGORY_MASTER scm2 on scm2.Category_ID = scm1.Root_Category_ID
	   LEFT join SETUP_WAREHOUSE_DETAIL swd on swd.Category_ID = scm2.Category_ID
	   LEFT join setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID
	   
	    
	   WHERE 1=1
	   AND rm.Recipe_ID = @Recipe_ID)

	     select ROW_NUMBER() OVER (ORDER BY Item_Name) AS Recipe_Item_Detail_ID, Recipe_ID,Ingredient_Type_ID,Item_ID,Item_Name
	   ,Item_Group_Name,Category_ID,POT_Quantity,Stand_Portion_UoM,UOM,Weight,Cost_of_Sale
	   
		,		Loss_Percentage
		,		Actual_Quantity
		,		Comment
		,		AvgUnitPrice
		,		BaseUnit	   
		,		Cast((Cost_of_Sale / Sale_Price) * 100 as decimal(18,2)) as CostOfPercent 
	   
	   from Getalldata

	   END
	   
		    
   END --1