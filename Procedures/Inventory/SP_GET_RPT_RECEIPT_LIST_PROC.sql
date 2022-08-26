IF OBJECTPROPERTY(object_id('SP_GET_RPT_RECEIPT_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_RPT_RECEIPT_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_RPT_RECEIPT_LIST]
	@Employee_ID   int
AS 

BEGIN
			 SELECT DISTINCT rm.Receipt_Master_ID 
			 ,		sbm.Branch_Name
			 ,      rm.Receipt_Date 
			 ,      rm.Make_Date Prepared_Date
			 ,      DocumentTR_ID as Receipt_Type
			 ,      ssm.Supplier_Name as Origin
			 ,      swm.Warehouse_Name
			 ,      pom.Transaction_ID PO_ID
			 ,      inv.Item_ID
			 ,      inv.Name
			 ,      rd.Serial_No
			 ,      rd.Quantity Rec_Qty
			 ,      rd.Tolerance_Quantity
			 ,      rd.Measurement_type
			 ,      rd.Unit_Price
			 ,      rd.Total_Value 
			 ,      rd.Expiry_Date
			 ,      rd.Warranty_Period
			 ,      sepm.User_ID as Prepared_BY
			 ,      CASE WHEN rm.is_CLosed = 1 THEN 'Yes' ELSE 'No' ENd as Last_Aproved
			 ,      CASE WHEN rm.Is_Active =  1 THEN 'Yes' Else 'No' End as Status_Name
			 ,	(SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
			 FROM RECEIPT_MASTER rm
			 INNER JOIN RECEIPT_DETAIL rd          ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
			 INNER JOIN SETUP_BRANCH_MASTER sbm    ON sbm.Branch_ID = rm.Branch_ID
             INNER JOIN RECEIPT_MASTER_SUPPLIER_DETAILS ssm  ON ssm.Supplier_ID = rm.Origin_ID
			 INNER JOIN setup_warehouse_master swm ON swm.Warehouse_ID = rm.Warehouse_ID
			 INNER JOIN RECEIPT_SOURCE_DETAIL psd  ON psd.Receipt_Master_ID = rm.Receipt_Master_ID
			 INNER JOIN PURCHASE_ORDER_MASTER pom  ON pom.Purchase_Order_ID = psd.PO_ID
			 INNER JOIN INVENTORY_setup_item_master inv ON inv.item_id=rd.item_id  
			 INNER JOIN setup_employee_personal_master sepm           ON sepm.Employee_ID = rm.Make_ID
			 INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN PSAM ON psam.Transaction_ID = rm.Receipt_Master_ID AND Form_ID = 163
			 WHERE 1=1
			   
			  AND PSAM.System_Activity_ID = (
											SELECT Max(System_Activity_ID) 
											FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN										
											WHERE rm.Receipt_Master_ID = Transaction_ID							
											AND Form_ID = 163
											AND ActivityType_ID <> 18
											GROUP BY Transaction_ID
									   )
END