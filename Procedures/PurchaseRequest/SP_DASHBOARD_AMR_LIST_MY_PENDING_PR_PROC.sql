IF OBJECTPROPERTY(OBJECT_ID('SP_DASHBOARD_AMR_LIST_MY_PENDING_PR'), N'IsProcedure') = 1
DROP PROCEDURE SP_DASHBOARD_AMR_LIST_MY_PENDING_PR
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
-- SP_DASHBOARD_AMR_LIST_MY_PENDING_PR 0,10,'Pending Your Action','deepak.kumar'
CREATE PROCEDURE [dbo].[SP_DASHBOARD_AMR_LIST_MY_PENDING_PR]
@startRowIndex int,
@pageSize int,
@Status varchar(30)=NULL,
@UserID varchar(40) = NULL
AS
BEGIN
 
DECLARE @SQL varchar(max);
DECLARE @SQLWHERE varchar(max)
,       @EmployeeID int
        
		SELECT @EmployeeID = Employee_ID
		FROM  SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND USER_ID =  @UserID
 

		;With Getdata as		(SELECT 
					   AMR.Administrative_Material_Requisition_ID
					   ,SATM.AMR_Type_Name
					   ,AMR.Transaction_ID
					   ,CAST(AMR.Comment AS NVARCHAR(MAX)) AS Comment
					   ,Sent_By = sepm.First_Name + ' ' + ISNULL(NULLIF (sepm.Middle_Name, '''') + '' , '''') + '' + sepm.Last_Name + ' (' + secm.Designation + ')'	 
					   ,Total_Price AS Amount
					   ,AMRRR.Reason_Name
					   ,SA.Send_Date
					   ,SA.Sent_To
					   ,CASE WHEN AMR.Is_Budgeted = 1 THEN 'Budgeted' ELSE 'Non-Budgeted' END AS Is_Budgeted
					   ,System_Activity_ID
					   ,sepm1.First_Name + ' ' + ISNULL(NULLIF (sepm1.Middle_Name, '''') + '' , '''') + '' + sepm1.Last_Name AS PreparedBy
					   ,SDM.Name AS RequiredForDepartment
					  
	From ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
	INNER  JOIN Setup_Status_Master SSM  ON AMR.Status_ID = SSM.Status_ID
	INNER  JOIN dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR AS SA ON AMR.Administrative_Material_Requisition_ID = SA.Transaction_ID AND sa.Sent_To = @EmployeeID
	INNER  JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRRR ON AMRRR.Reason_ID = SA.Reason_ID
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON  sepm.USER_ID = SA.User_ID
	INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER secm ON sepm.Employee_ID = secm.Employee_ID
	INNER JOIN SETUP_AMR_TYPE_MASTER SATM ON SATM.AMR_Type_ID = AMR.AMR_Type_ID
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm1 ON  sepm1.USER_ID = AMR.Prepared_By_ID
	INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = AMR.Request_For_Department_ID
	
	WHERE 1=1
	AND SA.Form_ID=102	
	AND ISNULL(AMR.Is_Closed,0) <> 1
	AND AMR.Is_last_Approval = 0
	AND SA.Sent_To = @EmployeeID
	AND AMR.Status_ID = 1)

	 ,PRANDPO as (select Max(so.System_Activity_ID) as System_Activity_ID 
	              from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR so INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d
				on so.Transaction_ID = d.Administrative_Material_Requisition_ID and Form_ID = 102 WHERE 1=1 AND d.Is_last_Approval = 0 AND ISNULL(d.Is_Closed,0) <> 1 AND d.Status_ID = 1 Group by Administrative_Material_Requisition_ID )

	,GetDatabySno as (	 
						
						Select --ROW_NUMBER() OVER (ORDER BY Administrative_Material_Requisition_ID ASC) AS SNO,
						TOP(15) dd.*
						from Getdata dd
						INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
						
						)
 
						SELECT *
						FROM GetDatabySno

						ORDER BY Administrative_Material_Requisition_ID		
	 
END
