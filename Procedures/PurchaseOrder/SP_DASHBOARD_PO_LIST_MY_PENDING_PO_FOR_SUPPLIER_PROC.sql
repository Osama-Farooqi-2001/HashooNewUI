IF OBJECTPROPERTY(object_id('SP_DASHBOARD_PO_LIST_MY_PENDING_PO_FOR_SUPPLIER'), N'IsProcedure') = 1
DROP PROCEDURE SP_DASHBOARD_PO_LIST_MY_PENDING_PO_FOR_SUPPLIER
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
-- SP_DASHBOARD_AMR_LIST_MY_PENDING_PR 0,10,'Pending Your Action','khwaja.rafid'
CREATE PROCEDURE [dbo].[SP_DASHBOARD_PO_LIST_MY_PENDING_PO_FOR_SUPPLIER]
@UserID varchar(20) = NULL
AS
BEGIN
DECLARE @SQL varchar(max);
DECLARE @SQLWHERE varchar(max)
,       @SupplierID int
        
		SELECT @SupplierID  =ssd.Supplier_ID
		FROM  setup_supplier_master ssm
		INNER JOIN setup_supplier_detail  ssd ON ssm.Supplier_ID = ssd.Supplier_ID
		WHERE 1=1
		AND ssd.USER_ID =  @UserID
		
		;WITH GetDataPO as (	SELECT DISTINCT
												sepm.First_Name + ' ' + ISNULL(NULLIF (sepm.Middle_Name, '') + '' , '') + '' + sepm.Last_Name + ' (' + secm.Designation + ')'  as Sent_to
											,	SAM.Transaction_ID
											,	sepm.Mobile_No
											,	sepm.Email
											,	CASE WHEN POM.IsSupplierApproved IS NULL THEN '' ELSE CASE WHEN POM.IsSupplierApproved = 0 THEN 'Declined' ELSE 'Accepted' END END AS IsSupplierApproved
												FROM PURCHASE_ORDER_MASTER POM 
												LEFT JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER SAM ON SAM.Transaction_ID = POM.Purchase_Order_ID AND SAM.Sent_To_Type = 'S'
												LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON POM.Prepared_By_ID = sepm.User_ID
												LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER secm ON sepm.Employee_ID = secm.Employee_ID
												WHERE 1=1
												AND SAM.Sent_To = @SupplierID AND SAM.Sent_To_Type = 'S'
							),
		DATA as (
				SELECT DISTINCT 
							po.Purchase_Order_ID
					   
					   ,	SBM.Branch_Name

					   ,	Mobile_No = DPO.Mobile_No

					   ,	Email = DPO.Email

					   ,	po.Transaction_ID
					
					   ,	Sent_By = DPO.Sent_to
									 
					   ,	Total_Amount AS Amount

					   ,	SA.Send_Date
					   
					   ,	CASE WHEN po.IsSupplierApproved IS NULL THEN '' ELSE CASE WHEN po.IsSupplierApproved = 0 THEN 'Declined' ELSE 'Accepted' END END AS IsSupplierApproved

	FROM PURCHASE_ORDER_MASTER po
	INNER	JOIN	PURCHASE_ORDER_ITEM_DETAIL POID ON po.Purchase_Order_ID = POID.Purchase_Order_ID
	INNER	JOIN	dbo.INVENTORY_Setup_Item_Master SIM ON SIM.Item_ID = POID.Item_ID
	INNER	JOIN	Setup_Status_Master SSM  ON po.Status_ID = SSM.Status_ID
	INNER	JOIN	dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO AS SA ON po.Purchase_Order_ID = SA.Transaction_ID --and sa.Sent_To_Type = 'S'
	INNER	JOIN	SETUP_BRANCH_MASTER SBM ON po.Branch_ID = SBM.Branch_ID
	INNER	JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON  sepm.USER_ID = SA.User_ID
	LEFT	JOIN	GetDataPO DPO ON DPO.Transaction_ID = 	po.Purchase_Order_ID							
		
	WHERE 1=1
	AND SA.Form_ID = 82
	AND SA.Sent_To = @SupplierID
	AND SA.Sent_To_Type = 'S'
	AND po.Status_ID = 1
	 AND ISNULL(PO.Is_Closed,0) <> 1
	AND SA.System_Activity_ID      = (
										SELECT Max(System_Activity_ID) 
										FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO										
										where po.Purchase_Order_ID= Transaction_ID							
											 AND Form_ID=82
											 And ActivityType_ID  <> 18
										GROUP BY Transaction_ID) ) ,

	GetDatabySno as (	SELECT ROW_NUMBER() OVER (ORDER BY Purchase_Order_ID ASC ) as SNO,*
						FROM data
						WHERE 1=1)
 
						SELECT *
						FROM GetDatabySno
	                    WHERE 1=1

						ORDER BY SNO
		
END
