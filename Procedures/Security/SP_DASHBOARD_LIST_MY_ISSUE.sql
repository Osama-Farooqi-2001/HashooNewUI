IF OBJECTPROPERTY(OBJECT_ID('SP_DASHBOARD_LIST_MY_ISSUE'), N'IsProcedure') = 1
DROP PROCEDURE SP_DASHBOARD_LIST_MY_ISSUE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get My Issue.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-06-2018       ZA			  Created.    
                 
</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_DASHBOARD_LIST_MY_ISSUE]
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
;WITH data AS (
							SELECT DISTINCT 
							IM.Issue_Request_ID
						,	IM.Transaction_ID					
						,	Sent_By = sepm.First_Name + ' ' + ISNULL(NULLIF (sepm.Middle_Name, '''') + '' , '') + '' + sepm.Last_Name + ' (' + secm.Designation + ')'
						--,	IM.MRR_Date
						,	IM.Make_Date
						,	IM.Sent_To
						,   AMRRR.Reason_Name
						,	SA.System_Activity_ID

	FROM	mrr_master IM
	--INNER	JOIN mrr_detail ID ON IM.Issue_Request_ID = ID.Issue_Request_ID
	INNER	JOIN dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR AS SA ON IM.Issue_Request_ID = SA.Transaction_ID
	INNER	JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRRR ON AMRRR.Reason_ID = SA.Reason_ID
	INNER	JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON  sepm.USER_ID = SA.User_ID 
	INNER	JOIN SETUP_ACTIVITY_TYPE SAT ON SA.ActivityType_ID = SAT.ActivityType_ID
	INNER	JOIN SETUP_EMPLOYEE_COMPANY_MASTER secm ON sepm.Employee_ID = secm.Employee_ID									
	
	WHERE 1=1
	AND SA.Form_ID					=		159
	AND IM.IsActive					=		1
	AND sepm.IsActive				=		1
	AND ISNULL(IM.Is_Closed,0)      =       0
	AND SA.Sent_To					=		@EmployeeID
											
	)

	,IR AS (	
					SELECT MAX(so.System_Activity_ID) AS System_Activity_ID_PSAM
					FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR so 
					INNER JOIN mrr_master d ON d.Issue_Request_ID = so.Transaction_ID 
					AND so.Form_ID					=		159
					GROUP BY d.Issue_Request_ID
				)

	,GetDatabySno AS (	SELECT ROW_NUMBER() OVER (ORDER BY Issue_Request_ID ASC) AS SNO,dd.*
						FROM data dd
						INNER JOIN IR d ON dd.System_Activity_ID = d.System_Activity_ID_PSAM
					 )
 
						SELECT TOP(20) *
						FROM GetDatabySno

						ORDER BY SNO
		
END
