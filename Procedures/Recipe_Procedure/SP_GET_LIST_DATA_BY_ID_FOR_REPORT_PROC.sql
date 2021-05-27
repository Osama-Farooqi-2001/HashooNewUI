IF OBJECTPROPERTY(object_id('SP_GET_LIST_DATA_BY_ID_FOR_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_LIST_DATA_BY_ID_FOR_REPORT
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


CREATE PROCEDURE [dbo].[SP_GET_LIST_DATA_BY_ID_FOR_REPORT]  (
 @Recipe_ID  int
)
 
AS
 
  BEGIN --1
       BEGIN
	   	 ;With getAllDatabyLifoMethod as (        SELECT CASE WHEN simt.Measurment_Type_Name = 'KG'
											 THEN  ISNUll(cast((dbo.GET_AVG_UNIT_PRICE(rid.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / ISNULL(simt.Consists_of_Qty,1)) * rid.Quantity as decimal(18,2)) * Cast(rid.Loss_Percentage as decimal(18,2)) / 100,0) + (cast((dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / ISNULL(simt.Consists_of_Qty,1)/1000) * rid.Quantity as decimal(18,2)))
											 ELSE  ISNULL(cast((dbo.GET_AVG_UNIT_PRICE(rid.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / ISNULL(simt.Consists_of_Qty,1)/1000) * rid.Quantity as decimal(18,2)) * Cast(rid.Loss_Percentage as decimal(18,2)) / 100,0) + cast((dbo.GET_AVG_UNIT_PRICE(inv.Item_ID,getdate(),swm.Warehouse_ID,getdate()) / ISNULL(simt.Consists_of_Qty,1)/1000) * rid.Quantity as decimal(18,2)) 
											 END as TotalCostOfSale,rid.Recipe_ID
	                                      
											   FROM RECIPE_ITEM_DETAIL rid
											   inner join SETUP_ITEM_MEASURMENT_TYPE simt on simt.Measurment_Type_ID= rid.Stand_Portion_UoM
											   INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = rid.Item_ID
											   INNER join SETUP_CATEGORY_MASTER scm on scm.Category_ID=  inv.Category_ID
											    LEFT JOIN SETUP_CATEGORY_MASTER scm1 on scm1.Category_ID=  scm.Root_Category_ID
											   LEFT join SETUP_CATEGORY_MASTER scm2 on scm2.Category_ID = scm1.Root_Category_ID
											   LEFT join SETUP_WAREHOUSE_DETAIL swd on swd.Category_ID = scm2.Category_ID
											   LEFT join setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID
											   WHERE 1=1 
											   AND Recipe_ID =@Recipe_ID )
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
					  ,rm.Units_of_Measurement as Units_of_Measurement
					  ,Cast(rm.Portion_Size as Decimal(18,2)) as Portion_Size
					  ,Cast(rm.Number_of_Portion as Decimal(18,2)) as Number_of_Portion
					  
					 
					  ,rm.Comment
					  ,rm.Portion_UoM

					  --Calculation Master Part

					  ,Cast(rm.Net_Weight as decimal(18,2))   AS  Net_Weight -- Total Ingrdient of weight
					  ,Cast((rm.Net_Weight / rm.Number_of_Portion) AS Decimal(18,2)) AS CalWeightPort
					   ,Cast((rm.Net_Weight / rm.Recipe_Yield) AS Decimal(18,2)) AS WeightPort
					  ,Cast(rm.Sale_Price as decimal(18,2))   AS Sale_Price
					  ,Cast(aslf.TotalCostOfSale / rm.Recipe_Yield AS Decimal(18,2)) TotalCostofSale
					  ,Cast(((aslf.TotalCostOfSale / rm.Recipe_Yield)  / Sale_Price)  * 100 As Decimal(18,2)) as COSPercent
					  ,Cast(Sale_Price - (aslf.TotalCostOfSale / rm.Recipe_Yield) AS Decimal(18,2))  AS CM
					  ,Cast(100 - (aslf.TotalCostOfSale / rm.Recipe_Yield) AS Decimal(18,2))  AS CMPercent
	   FROM RECIPE_MASTER rm 
	   LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = rm.Category_ID
	   INNER JOIN SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = rm.Department_ID
	   INNER JOIN SETUP_RECIPE_CUISINE_MASTER srcm ON srcm.Recipe_Cuisine_ID  = rm.Recipe_Cuisine_ID
	   INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = rm.Property_ID
	   INNER JOIN SETUP_RESTAURANT_MASTER srm ON srm.Restaurant_ID = rm.Restaurant_ID
	   INNER JOIN SETUP_RECIPE_CATEGORY_MASTER srcm1 ON srcm1.Recipe_Category_ID= rm.Recipe_Category_ID
	   LEFT JOIN getAllDatabyLifoMethod aslf ON aslf.Recipe_ID  = rm.Recipe_ID
	   WHERE 1=1
	   AND rm.Recipe_ID = @Recipe_ID
	   END
	     
		    
   END --1