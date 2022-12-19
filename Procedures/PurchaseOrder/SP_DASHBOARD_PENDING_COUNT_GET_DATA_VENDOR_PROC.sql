IF OBJECTPROPERTY(OBJECT_ID('SP_DASHBOARD_PENDING_COUNT_GET_DATA_VENDOR'), N'IsProcedure') = 1
DROP PROCEDURE SP_DASHBOARD_PENDING_COUNT_GET_DATA_VENDOR
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Dashboard Menu Data.

ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  002        21-07-2018       MO		Change query of payment advice.                  

</ChangeLog>

*******************************************************************************
*/

-- SP_DASHBOARD_PENDING_COUNT_GET_DATA_VENDOR 'vendor.test'

CREATE PROCEDURE [dbo].[SP_DASHBOARD_PENDING_COUNT_GET_DATA_VENDOR] 
(   
   @User_ID [varchar](25) = NULL
)
AS 
		Declare @User_Name varchar(100) 
		,		@SupplierID bigint
		,       @EmployeeID bigint

	
				SELECT @SupplierID = Supplier_ID
				FROM  setup_supplier_master 
				WHERE User_ID = @User_ID
				 
				SELECT @EmployeeID = Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND User_ID = @User_ID

					--GET_TRANSACTION_COMPLETED_COUNT('Administrative Material Request',@User_ID)	
					SELECT 2 as SNO,82 as Form_ID,'Purchase Order' As 'Transaction_Name',Count(*) As 'Count',
					'Transactions List' as Module,
					'~/procurement/transaction/purchaseorderlist.aspx' as URL,
					dbo.GET_TRANSACTION_NEXTLEVEL_COUNT_FOR_VENDOR('Purchase Order',@SupplierID) as 'Pending_Next_Level_Action'
				   ,'View' as 'Status'

					FROM Purchase_Order_Master POM
					INNER JOIN  dbo.PROCUREMENT_System_Activities_Master_PO SA On POM.Purchase_Order_ID = SA.Transaction_ID 
					WHERE SA.Form_ID=82  
						AND SA.System_Activity_ID IN (SELECT Max(System_Activity_ID) 
								FROM dbo.PROCUREMENT_System_Activities_Master_PO 
								WHERE POM.Purchase_Order_ID = SA.Transaction_ID 
									AND Form_ID=82 
									AND SA.ActivityType_ID <> 18
								GROUP BY Transaction_ID) 

						And (SA.Sent_To = @SupplierID) 
						And POM.Status_ID <> 3
						AND ISNULL(Is_Closed,0) <> 1
						And (POM.Transaction_ID NOT IN ( SELECT PO_ID FROM RECEIPT_SOURCE_DETAIL 
															WHERE Receipt_Master_ID IN (SELECT Receipt_Master_ID FROM RECEIPT_MASTER
																					WHERE Is_Full_Qty_Rec =  1  
																					And Is_Active =1)
														   )
								 )




					Select 1 as SNO,102 as Form_ID,'Purchase Request' As 'Transaction_Name',
					Count(*) As 'Count',

					'Transactions List' as Module,
					'~/procurement/Transaction/AdministrativeMaterialRequestList.aspx' as URL,

					dbo.GET_TRANSACTION_NEXTLEVEL_COUNT('Administrative Material Request',@User_ID) as 'Pending_Next_Level_Action'
					,'View' as 'Status'
	 
					From Administrative_Material_Requisition_Master AMR
					Inner Join  dbo.PROCUREMENT_System_Activities_Master_PR SA 
					On AMR.Administrative_Material_Requisition_ID = SA.Transaction_ID 
	
					Left Outer join ADMINISTRATIVE_MATERIAL_REQUISITION_SERVICE_DETAIL AMRSD
					ON AMRSD.Administrative_Material_Requisition_ID = AMR.Administrative_Material_Requisition_ID

					Left Outer join Administrative_Material_Requisition_Item_Detail AMRID
					ON AMRID.Administrative_Material_Requisition_ID = AMR.Administrative_Material_Requisition_ID

					WHERE 
	 
							SA.Form_ID = 102  
							AND SA.System_Activity_ID IN (SELECT Max(System_Activity_ID) 
								From dbo.PROCUREMENT_System_Activities_Master_PR SA
								WHERE AMR.Administrative_Material_Requisition_ID = SA.Transaction_ID 
								AND Form_ID = 102
								AND SA.ActivityType_ID <> 18
								GROUP BY Transaction_ID) 
							AND (SA.Sent_To = @EmployeeID) 
							AND AMR.Status_ID <> 3
							AND ISNULL(Is_Closed,0) <> 1
							AND (ISNULL(AMRID.Quantity,0) + ISNULL(AMRSD.Quantity,0)) > (ISNULL((SELECT SUM(ISNULL(POID.Quantity,0)) 
							From Purchase_Order_Item_Detail POID
							INNER JOIN Purchase_Order_Master POM
							ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
							WHERE POID.Source_Transaction_ID = AMR.Transaction_ID 
							AND POM.Status_ID =1),0)
							+ ISNULL((Select SUM(ISNULL(POOSD.Quantity,0)) FROM PURCHASE_ORDER_OUTSOURCE_SERVICE_DETAIL POOSD
							INNER JOIN Purchase_Order_Master POM
							On POM.Purchase_Order_ID = POOSD.Purchase_Order_ID
							Where POOSD.Source_Transaction_ID = AMR.Transaction_ID AND 
							POM.Status_ID =1 ),0))

UNION 	ALL
	
	-- not optimized commented by HA - 30-11-22

--Select 2 as SNO,82 as Form_ID,'Purchase Order' As 'Transaction_Name',Count(*) As 'Count',
--'Transactions List' as Module,
--'~/procurement/transaction/purchaseorderlist.aspx' as URL,
--dbo.GET_TRANSACTION_NEXTLEVEL_COUNT_FOR_VENDOR('Purchase Order',@SupplierID) as 'Pending_Next_Level_Action'
--   ,'View' as 'Status'

--	From Purchase_Order_Master POM
--	Inner Join  dbo.PROCUREMENT_System_Activities_Master_PO SA 
--	On POM.Purchase_Order_ID = SA.Transaction_ID  and sa.Sent_To_Type = 'S' 
	
--	WHERE SA.Form_ID=82 
--	    AND sent_to =   @SupplierID
--		AND ISNULL(Is_Closed,0) <> 1
--		AND SA.System_Activity_ID IN (SELECT Max(System_Activity_ID) 
--				FROM dbo.PROCUREMENT_System_Activities_Master_PO SA				
--				WHERE POM.Purchase_Order_ID = SA.Transaction_ID 
--					AND Form_ID=82 
--					And SA.ActivityType_ID <> 18
--				GROUP BY Transaction_ID) 

SELECT 2 as SNO,82 as Form_ID,'Purchase Order' As 'Transaction_Name',Count(*) As 'Count',
					'Transactions List' as Module,
					'~/procurement/transaction/purchaseorderlist.aspx' as URL,
					dbo.GET_TRANSACTION_NEXTLEVEL_COUNT_FOR_VENDOR('Purchase Order',@SupplierID) as 'Pending_Next_Level_Action'
				   ,'View' as 'Status'

					FROM Purchase_Order_Master POM
					INNER JOIN  dbo.PROCUREMENT_System_Activities_Master_PO SA On POM.Purchase_Order_ID = SA.Transaction_ID 
					WHERE SA.Form_ID=82  
						AND SA.System_Activity_ID IN (SELECT Max(System_Activity_ID) 
								FROM dbo.PROCUREMENT_System_Activities_Master_PO 
								WHERE POM.Purchase_Order_ID = SA.Transaction_ID 
									AND Form_ID=82 
									AND SA.ActivityType_ID <> 18
								GROUP BY Transaction_ID) 

						And (SA.Sent_To = @SupplierID) 
						And POM.Status_ID <> 3
						AND ISNULL(Is_Closed,0) <> 1
						And (POM.Transaction_ID NOT IN ( SELECT PO_ID FROM RECEIPT_SOURCE_DETAIL 
															WHERE Receipt_Master_ID IN (SELECT Receipt_Master_ID FROM RECEIPT_MASTER
																					WHERE Is_Full_Qty_Rec =  1  
																					And Is_Active =1)
														   )
								 )	 
	
	UNION ALL
	 
	SELECT 
	12 AS SNO
,	163 AS Form_ID
,	'Receipt' AS 'Transaction_Name'
,	COUNT(*) AS 'Count'
,	'Transactions List' AS Module
,	'~/Inventory/Transactions/ReceiptList.aspx' AS URL
,	dbo.GET_TRANSACTION_NEXTLEVEL_COUNT('Receipt',@User_ID) AS 'Pending_Next_Level_Action'
,	'View' AS 'Status'
	
	FROM Receipt_Master 
	WHERE Is_Active = 1 AND (Checked_By IS NULL OR Checked_By = '') 
	AND (Sent_To = @User_ID) 

	UNION ALL

	SELECT 
	12 AS SNO
,	160 AS Form_ID
,	'Issue Request' AS 'Transaction_Name'
,	COUNT(*) AS 'Count'
,	'Transactions List' AS Module
,	'~/Inventory/Transactions/ReceiptList.aspx' AS URL
,	dbo.GET_TRANSACTION_NEXTLEVEL_COUNT('Issue',@User_ID) AS 'Pending_Next_Level_Action'
,	'View' AS 'Status'
	
	FROM mrr_master 
	WHERE (Checked_By IS NULL OR Checked_By = '') 
	AND (Sent_To = @User_ID) 

	UNION ALL

	SELECT 
	12 AS SNO
,	160 AS Form_ID
,	'Issue Note' AS 'Transaction_Name'
,	COUNT(*) AS 'Count'
,	'Transactions List' AS Module
,	'~/Inventory/Transactions/IssueList.aspx' AS URL
,	dbo.GET_TRANSACTION_NEXTLEVEL_COUNT('Issue',@User_ID) AS 'Pending_Next_Level_Action'
,	'View' AS 'Status'
	
	FROM ISSUE_MASTER 
	WHERE Is_Active = 1 AND (Checked_By IS NULL OR Checked_By = '') 
	AND (Sent_To = @User_ID) 
	
	UNION ALL
				 
SELECT 
	22 AS SNO
,	116 AS Form_ID
,	'Payment Advice' AS 'Transaction_Name'
,	COUNT(DISTINCT STIM.Sales_Tax_Invoice_ID) AS 'Count'
,	'Transactions List' AS Module
,	'~/Invoicing/Transaction/SalesTaxInvoiceList.aspx' AS URL
,	dbo.GET_TRANSACTION_NEXTLEVEL_COUNT_FOR_VENDOR('Payment Advice',@User_ID) AS 'Pending_Next_Level_Action'
,	'View' AS 'Status'

	From SALES_TAX_INVOICE_MASTER STIM
	INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA AS SA
	ON SA.Transaction_ID = STIM.Sales_Tax_Invoice_ID
	INNER JOIN SALES_TAX_INVOICE_SOURCE_DETAIL STISD1
	on STISD1.Sales_Tax_Invoice_ID = STIM.Sales_Tax_Invoice_ID

	Where (Status_ID <> 3 ) 
			AND SA.Form_ID = 116	
			AND SA.Sent_To = @SupplierID
			AND SA.System_Activity_ID = (SELECT Max(System_Activity_ID) 
									FROM dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA	SAM									
									WHERE STIM.Sales_Tax_Invoice_ID= Transaction_ID							
										 AND Form_ID=116
										 AND SA.ActivityType_ID <> 18
									GROUP BY Transaction_ID) 
			AND (STIM.Approved3_By_ID IS NULL OR STIM.Approved3_By_ID = '')
			AND (STIM.Closed_By_ID IS NULL OR STIM.Closed_By_ID = '')

UNION ALL
				 
SELECT 
	22 AS SNO
,	390 AS Form_ID
,	'Master Catalogue' AS 'Transaction_Name'
,	COUNT(DISTINCT BOM.BPO_ID) AS 'Count'
,	'Transactions List' AS Module
,	'~/Procurement/Transaction/MasterCatalogueList.aspx' AS URL
,	dbo.GET_TRANSACTION_NEXTLEVEL_COUNT_FOR_VENDOR('Master Catalogue',@User_ID) AS 'Pending_Next_Level_Action'
,	'View' AS 'Status'

	From BLANKET_PURCHASE_ORDER_MASTER BOM
	INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO AS SA ON SA.Transaction_ID = BOM.BPO_ID
	INNER JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOD ON BPOD.BPO_ID = BOM.BPO_ID

	WHERE 1=1
	AND	(BOM.Is_Active <> 0) 
	AND SA.Form_ID = 390
	AND SA.Sent_To_Type = 'S'
	AND ISNULL(BOM.Supplier_Acceptance,0) = 0
	AND SA.Sent_To = @SupplierID
	AND SA.System_Activity_ID = (			
											SELECT MAX(System_Activity_ID) 
											FROM dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO	SAM									
											WHERE BOM.BPO_ID= Transaction_ID							
											AND Form_ID=390											
											AND SAM.Sent_To_Type = 'S'
											GROUP BY Transaction_ID
								) 