IF OBJECTPROPERTY(OBJECT_ID('SP_DASHBOARD_PO_LIST_MY_RECEIPT'), N'IsProcedure') = 1
DROP PROCEDURE SP_DASHBOARD_PO_LIST_MY_RECEIPT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get My Receipt.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       ZA			  Created.                  
</ChangeLog>

*******************************************************************************

*/

-- SP_DASHBOARD_PO_LIST_MY_RECEIPT 'khwaja.rafid'
CREATE PROCEDURE [dbo].[SP_DASHBOARD_PO_LIST_MY_RECEIPT]
@UserID varchar(40) = NULL
AS
BEGIN
DECLARE @SQL varchar(max);
DECLARE @SQLWHERE varchar(max)
,       @EmployeeID int
        
		SELECT @EmployeeID  =Employee_ID
		FROM  SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND USER_ID =  @UserID
;WITH DATA AS (
							SELECT DISTINCT
							RM.Receipt_Master_ID					   
						,	RM.Transaction_ID					
						,	Sent_By = sepm.First_Name + ' ' + ISNULL(NULLIF (sepm.Middle_Name, '''') + '' , '') + '' + sepm.Last_Name + '(' + secm.Designation + ')'									 
						,	RM.DocumentTR_ID
						--,	RM.Receipt_Date
						,	RM.Make_Date
						,	AMRRR.Reason_Name as ActivityType_Name
						,	SSM.Supplier_Name
						,	SA.System_Activity_ID

	FROM	RECEIPT_MASTER RM
	--INNER	JOIN RECEIPT_DETAIL RD ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
	INNER	JOIN dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN AS SA ON RM.Receipt_Master_ID = SA.Transaction_ID
	INNER	JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRRR ON AMRRR.Reason_ID = SA.Reason_ID
	INNER	JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON  sepm.USER_ID = SA.User_ID
	INNER	JOIN SETUP_ACTIVITY_TYPE SAT ON SA.ActivityType_ID = SAT.ActivityType_ID
	INNER	JOIN SETUP_EMPLOYEE_COMPANY_MASTER secm ON sepm.Employee_ID = secm.Employee_ID
	INNER	JOIN RECEIPT_MASTER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = RM.Origin_ID AND SSM.Receipt_Master_Id = RM.Receipt_Master_ID
	
	WHERE 1=1
	AND SA.Form_ID					=		163
	AND SA.Sent_To					=		@EmployeeID
	AND ISNULL(RM.Is_Closed,0)		<>		1
	AND RM.Is_Active				=		1
	AND sepm.IsActive				=		1

	)

	,RECEIPT AS (	
					SELECT MAX(so.System_Activity_ID) AS System_Activity_ID_PSAM
					FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN so 
					INNER JOIN RECEIPT_MASTER d ON d.Receipt_Master_ID = so.Transaction_ID 
					AND so.Form_ID					=		163
					Group by d.Receipt_Master_ID
				)

	,GetDatabySno AS (	SELECT ROW_NUMBER() OVER (ORDER BY Receipt_Master_ID ASC) AS SNO,dd.*
						FROM data dd						
						INNER JOIN RECEIPT d ON dd.System_Activity_ID = d.System_Activity_ID_PSAM

						WHERE 1=1)
 
						SELECT TOP(15) *
						FROM GetDatabySno

						ORDER BY SNO
		
END
