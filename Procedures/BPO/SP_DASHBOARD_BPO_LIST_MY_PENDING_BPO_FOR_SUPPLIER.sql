IF OBJECTPROPERTY(OBJECT_ID('SP_DASHBOARD_BPO_LIST_MY_PENDING_BPO_FOR_SUPPLIER'), N'IsProcedure') = 1
DROP PROCEDURE SP_DASHBOARD_BPO_LIST_MY_PENDING_BPO_FOR_SUPPLIER
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       21-04-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DASHBOARD_BPO_LIST_MY_PENDING_BPO_FOR_SUPPLIER]
@UserID varchar(20) = NULL
AS
BEGIN
DECLARE @SQL varchar(max);
DECLARE @SQLWHERE varchar(max)
,       @SupplierID int
        
		SELECT @SupplierID  = ssd.Supplier_ID
		FROM  setup_supplier_master ssm
		INNER JOIN setup_supplier_detail  ssd ON ssm.Supplier_ID = ssd.Supplier_ID
		WHERE 1=1
		AND ssd.USER_ID =  @UserID
		
		;WITH GetDataPO as (	SELECT DISTINCT
												sepm.First_Name + ' ' + ISNULL(NULLIF (sepm.Middle_Name, '') + '' , '') + '' + sepm.Last_Name + ' (' + secm.Designation + ')'  as Sent_to
											,	SAM.Transaction_ID
											,	sepm.Mobile_No
											,	sepm.Email
											,	CASE WHEN BOM.Supplier_Acceptance IS NULL THEN '' ELSE CASE WHEN BOM.Supplier_Acceptance = 0 THEN 'Declined' ELSE 'Accepted' END END AS IsSupplierApproved
												FROM BLANKET_PURCHASE_ORDER_MASTER BOM 
												LEFT JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO SAM ON SAM.Transaction_ID = BOM.BPO_ID AND SAM.Sent_To_Type = 'S'
												LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON BOM.Created_By = sepm.User_ID
												LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER secm ON sepm.Employee_ID = secm.Employee_ID
												WHERE 1=1
												AND SAM.Sent_To = @SupplierID AND SAM.Sent_To_Type = 'S'
							),
		DATA as (
				SELECT DISTINCT 
							BPO.BPO_ID
					   
					   ,	SBM.Branch_Name

					   ,	Mobile_No = DPO.Mobile_No

					   ,	Email = DPO.Email

					   ,	BPO.Transaction_ID
					
					   ,	Sent_By = DPO.Sent_to									 

					   ,	SA.Send_Date
					   
					   ,	CASE WHEN BPO.Supplier_Acceptance IS NULL THEN '' ELSE CASE WHEN BPO.Supplier_Acceptance = 0 THEN 'Declined' ELSE 'Accepted' END END AS IsSupplierApproved

	FROM BLANKET_PURCHASE_ORDER_MASTER BPO
	INNER	JOIN	BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPID ON BPO.BPO_ID = BPID.BPO_ID
	INNER	JOIN	dbo.INVENTORY_Setup_Item_Master SIM ON SIM.Item_ID = BPID.Item_ID
	INNER	JOIN	Setup_Status_Master SSM  ON BPO.Is_Active = SSM.Status_ID
	INNER	JOIN	dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO AS SA ON BPO.BPO_ID = SA.Transaction_ID --and sa.Sent_To_Type = 'S'
	INNER	JOIN	SETUP_BRANCH_MASTER SBM ON BPO.Branch_ID = SBM.Branch_ID
	INNER	JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON  sepm.USER_ID = SA.User_ID
	LEFT	JOIN	GetDataPO DPO ON DPO.Transaction_ID = 	BPO.BPO_ID							
		
	WHERE 1=1
	AND SA.Form_ID = 390
	AND SA.Sent_To = @SupplierID
	AND SA.Sent_To_Type = 'S'
	AND BPO.Is_Active = 1
	AND SA.System_Activity_ID      = (
										SELECT MAX(System_Activity_ID) 
										FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAB
										WHERE BPO.BPO_ID= Transaction_ID							
											 AND Form_ID=390
											 --AND PSAB.Reason_ID  <> 5
											 AND Sent_To_Type = 'S'
										GROUP BY Transaction_ID) ) ,

	GetDatabySno as (	SELECT ROW_NUMBER() OVER (ORDER BY BPO_ID ASC ) as SNO,*
						FROM data
						WHERE 1=1)
 
						SELECT *
						FROM GetDatabySno
	                    WHERE 1=1

						ORDER BY SNO
		
END
