IF OBJECTPROPERTY(object_id('SP_RECEIPT_GET_LIST_REPORT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_RECEIPT_GET_LIST_REPORT_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*

*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Attachment Detail Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       22-06-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_RECEIPT_GET_LIST_REPORT_DATA] (
		 @p_Branch_ID					int
		,@p_Receipt_Transaction_ID		NVarchar(100)
		,@p_Receipt_Type				NVarchar(100)
		,@p_Stor_ID						int
		,@p_Origin_Type					NVarchar(100)
		,@p_Origin                      Nvarchar(100)
		,@p_PO_Transaction_ID           Nvarchar(100)
		,@p_Category_ID                 int
		,@p_item_ID                     Nvarchar(100)
		,@p_Serial_NO                   NVarchar(100)
		,@p_Final_Approved              bit
		,@p_From_Date                   Datetime 
		,@p_TO_Date                     Datetime	
)
	 
AS
	
	BEGIN
	    
		SELECT DISTINCT
		  Receipt_ID		= rm.Transaction_ID
		 ,Property_ID		= rm.Branch_ID
		 ,Property			= sbm.Branch_Name
		 ,Receipt_Date		= rm.Receipt_Date
		 ,Make_Date			= rm.Make_Date
		 ,Document			= rm.DocumentTR_ID
		 ,Origin_ID			= rm.Origin_ID
		 ,Warehouse_ID		= swm.Warehouse_ID
		 ,Warehouse_Name	= swm.Warehouse_Name
		 ,Item_ID			= inv.Item_ID
		 ,Name				= inv.Name
		 ,POID				= pom.Transaction_ID
		 ,Over_Group_ID		= scm.Category_Name
		 ,Serial_NO			= rd.Serial_No
		 ,Tol_Qty			= Tolerance_Quantity
		 ,Received_Qty      = rd.Quantity
		 ,Total_Value       = rd.Total_Value
		 ,Unit_Price        = rd.Unit_Price
		 ,Expiry_Date       = rd.Expiry_Date
		 ,Warranty_Period   = rd.Warranty_Period
		 ,Prepared_By_ID    = rm.Make_ID
		 ,Last_Sent_To      = sem.User_ID
		 ,Final_Approved    = Case WHEN rm.Is_Closed = 1 THEN 'Approved' ELSE 'Not Approved'END 
		 ,Status            = Case WHEN rm.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END
		FROM RECEIPT_MASTER rm	
		INNER JOIN SETUP_BRANCH_MASTER sbm						ON rm.Branch_ID= sbm.Branch_ID
		INNER Join setup_warehouse_master swm					ON swm.Warehouse_ID = rm.Warehouse_ID
		INNER Join RECEIPT_SOURCE_DETAIL rsd					ON rsd.Receipt_Master_ID = rm.Receipt_Master_ID
		INNER JOIN PURCHASE_ORDER_MASTER POM					ON pOM.Purchase_Order_ID = rsd.PO_ID
		INNER JOIN RECEIPT_DETAIL rd							ON rd.Receipt_Master_ID = rm.Receipt_Master_ID
		INNER JOIN INVENTORY_setup_item_master inv				ON inv.Item_ID = rd.Item_ID
		INNER JOin SETUP_CATEGORY_MASTER scm					ON scm.Category_ID = POM.over_Group_Category_ID
		INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN PSAM	ON PSAM.Transaction_ID = rm.Receipt_Master_ID and Form_ID = 163
		INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sem			ON sem.Employee_ID = PSAM.Sent_To
		WHERE 1=1
		AND (rm.Branch_ID		= @p_Branch_ID				 OR @p_Branch_ID = -1)
		AND (rm.Transaction_ID	= @p_Receipt_Transaction_ID  OR @p_Receipt_Transaction_ID = -1)
		AND (rm.DocumentTR_ID	= @p_Receipt_Type			 OR @p_Receipt_Type = -1)
		AND (rm.Warehouse_ID	= @p_Stor_ID				 OR @p_Stor_ID = -1)
		AND (rm.Origin_Type		= @p_Origin_Type			 OR @p_Origin_Type = -1)
		AND (rm.Origin_ID		= @p_Origin					 OR @p_Origin = -1)
		AND (POM.Transaction_ID	= @p_PO_Transaction_ID		 OR @p_PO_Transaction_ID = -1)
		AND (POM.over_Group_Category_ID		= @p_Category_ID OR @p_Category_ID = -1)
		AND (inv.Item_ID		= @p_item_ID				 OR @p_item_ID = -1)
		AND (rd.Serial_No		= @p_Serial_NO				 OR @p_Serial_NO = -1)
		AND (rm.Is_Closed		= @p_Final_Approved				 OR @p_Final_Approved = -1)
		AND (rm.Branch_ID		= @p_Branch_ID				 OR @p_Branch_ID = -1)
		AND rm.Make_Date Between @p_From_Date AND @p_TO_Date
		AND PSAM.System_Activity_ID = (
											SELECT Max(System_Activity_ID) 
											FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN										
											WHERE rm.Receipt_Master_ID = Transaction_ID							
											AND Form_ID = 163
											AND ActivityType_ID <> 18
											GROUP BY Transaction_ID
									   )
		
	END
	
	


