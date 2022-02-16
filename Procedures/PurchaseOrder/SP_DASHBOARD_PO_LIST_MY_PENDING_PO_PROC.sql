IF OBJECTPROPERTY(object_id('SP_DASHBOARD_PO_LIST_MY_PENDING_PO'), N'IsProcedure') = 1
DROP PROCEDURE SP_DASHBOARD_PO_LIST_MY_PENDING_PO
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
-- SP_DASHBOARD_PO_LIST_MY_PENDING_PO 'nasar.iqbal'
CREATE PROCEDURE [dbo].[SP_DASHBOARD_PO_LIST_MY_PENDING_PO]
@UserID VARCHAR(50) = NULL
AS
BEGIN
DECLARE @SQL varchar(max);
DECLARE @SQLWHERE varchar(max)
,       @EmployeeID int
        
		SELECT @EmployeeID  =Employee_ID
		FROM  SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND USER_ID =  @UserID

;WITH Getdata AS (

						SELECT
						po.Purchase_Order_ID
					,	SATM.AMR_Type_Name AS PO_Type
					,	po.Transaction_ID				   
					,	Sent_By = sepm.First_Name + ' ' + ISNULL(NULLIF (sepm.Middle_Name, '''') + '' , '') + '' + sepm.Last_Name + ' (' + secm.Designation + ')'			 
					,	Total_Amount AS Amount
					,	AMRRR.Reason_Name
					,	SA.Send_Date
					,	CASE WHEN po.Is_Budgeted = 1 THEN 'Budgeted' ELSE 'Non-Budgeted' END AS Is_Budgeted
					,	CAST(po.Comment	 AS NVARCHAR(MAX)) AS Comment
					,	System_Activity_ID
					,	SDM.Name AS RequiredForDepartment
					,	sepm1.First_Name + ' ' + ISNULL(NULLIF (sepm1.Middle_Name, '''') + '' , '''') + '' + sepm1.Last_Name AS PreparedBy
	FROM PURCHASE_ORDER_MASTER po
	INNER JOIN Setup_Status_Master SSM  ON po.Status_ID = SSM.Status_ID
	INNER JOIN dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO AS SA ON po.Purchase_Order_ID = SA.Transaction_ID and ISNULL(sa.Sent_To_Type,'E') <> 'S' and sa.Sent_To = @EmployeeID
	INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRRR ON AMRRR.Reason_ID = SA.Reason_ID
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON CAST(sepm.USER_ID AS VARCHAR(40)) = CAST(SA.User_ID AS VARCHAR(40))
	INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER secm ON sepm.Employee_ID = secm.Employee_ID
	INNER JOIN SETUP_AMR_TYPE_MASTER SATM ON SATM.AMR_Type_ID = PO.AMR_TYPE_ID
	INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = po.PR_Department_ID
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm1 ON  sepm1.USER_ID = po.Prepared_By_ID
	
	WHERE 1=1
	AND SA.Form_ID		=		82
	AND SA.Sent_To		=		@EmployeeID
	AND po.Status_ID	=		1 
	AND PO.Is_last_Approval = 0
	AND ISNULL(PO.Is_Closed,0) <> 1	

	)
	
	,PRANDPO AS (	
					SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
					FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO so 
					INNER JOIN PURCHASE_ORDER_MASTER d ON so.Transaction_ID = d.Purchase_Order_ID 
					AND Form_ID = 82 
					AND d.Status_ID = 1
					AND d.Is_last_Approval = 0
					AND ISNULL(d.Is_Closed,0) <> 1
					GROUP BY Purchase_Order_ID 
				)

	,GetDatabySno as (	 
						
					Select --ROW_NUMBER() OVER (ORDER BY Purchase_Order_ID ASC) AS SNO,
					TOP(15) dd.*
					from Getdata dd
					INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
					
					)
 
					SELECT *
					FROM GetDatabySno

					ORDER BY Purchase_Order_ID
 
END
