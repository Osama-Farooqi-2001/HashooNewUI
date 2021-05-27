IF OBJECTPROPERTY(OBJECT_ID('SETUP_GET_WEIGHT_CONSISTOF_AS_PER_ITEM_ID'), N'IsProcedure') = 1
DROP PROCEDURE SETUP_GET_WEIGHT_CONSISTOF_AS_PER_ITEM_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- For created category master data
Nj = Muhammad Nadman

<ChangeLog>
Change No:   Date:          Author: Description:                          
_________    ___________    _______ _____________________________________
  001       12-02-2020       NJ  Created.
</ChangeLog>
*******************************************************************************
*/


Create PROCEDURE [dbo].[SETUP_GET_WEIGHT_CONSISTOF_AS_PER_ITEM_ID](
            
@p_Branchid		INT,
@p_ItemID       Nvarchar(100))

AS
BEGIN
Declare @Warehouse_id int

select @Warehouse_id = swm.Warehouse_ID
from INVENTORY_setup_item_master inv
inner join SETUP_CATEGORY_MASTER scm ON scm.Category_ID = inv.Category_ID
inner join SETUP_CATEGORY_MASTER scm1 on scm1.Category_ID=  scm.Root_Category_ID
inner join SETUP_CATEGORY_MASTER scm2 on scm2.Category_ID= scm1.Root_Category_ID
inner join SETUP_WAREHOUSE_DETAIL swd on swd.Category_ID =scm2.Category_ID
inner join setup_warehouse_master swm on swm.Warehouse_ID = swd.Warehouse_ID
where 1=1
and inv.Item_ID= @p_ItemID
and swm.branch_id = @p_Branchid
  
 
; With Getalldata as (SELECT SIMT.*,INV.item_id-- ISNULL(dd.Consists_of_Qty,1) as Consists_of_Qty,SIMT.Order_Name,INV.Item_ID,dd.Measurment_Type_Name as BaseUnit
						 FROM INVENTORY_setup_item_master INV
						 LEFT JOIN SETUP_ITEM_MEASURMENT_TYPE SIMT ON SIMT.Measurment_Type_Name = INV.Measurement_Type 
						  WHERE 1=1
						 AND Item_ID= @p_ItemID)

 select ISNULL(d.Consists_of_Qty,1) as Consists_of_Qty,d.Order_Name,stm.Measurment_Type_Name as BaseUnit,d.item_id
 from Getalldata d
 LEFT JOIN SETUP_ITEM_MEASURMENT_TYPE stm on stm.Measurment_Type_ID = d.Base_Unit
 
 select unitpirce = ISNULL(dbo.GET_AVG_UNIT_PRICE(@p_ItemID,Getdate(),@Warehouse_id,Getdate()),0)

END

