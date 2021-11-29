IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_ISSUE_REQUEST_ROUTING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_ISSUE_REQUEST_ROUTING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PR Routing Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-03-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_ISSUE_REQUEST_ROUTING_GET_DATA]

@Last_Sent_To		VARCHAR(50) = NULL,
@IR_ID				VARCHAR(50) = NULL

AS
BEGIN

		SELECT 
		mrr.Transaction_ID as 'IR_ID'
	,	mrr.Issue_Request_ID as 'IRID'
	,	mrr.MRR_Date as 'IR_DATE'
	,	sepm.First_Name + '' + ISNULL(sepm.Middle_Name,'') + '' + sepm.Last_Name AS Sent_To 
	,	PSAM.Sent_To AS LastSentTo
	,	AMRR.Reason_Name
		
		FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR PSAM
		INNER JOIN mrr_master mrr ON mrr.Transaction_ID = CAST(PSAM.Transaction_ID AS BIGINT) AND PSAM.Form_ID = 159
		INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON psam.Sent_To = sepm.Employee_ID
		LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = psam.Reason_ID
		
		WHERE 1=1

		AND mrr.Transaction_ID = CASE WHEN ISNULL(@IR_ID, '') = '' THEN CAST(mrr.Transaction_ID AS VARCHAR(50)) ELSE CAST(@IR_ID AS VARCHAR(50)) END
       
		AND PSAM.Sent_To = CASE WHEN ISNULL(@Last_Sent_To, 0) = 0 THEN CAST(PSAM.Sent_To AS BIGINT) ELSE CAST(@Last_Sent_To AS BIGINT) END
	
		AND PSAM.System_Activity_ID = (
												SELECT MAX(System_Activity_ID) 
												FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR                                                               
												WHERE mrr.Issue_Request_ID = Transaction_ID                                           
												AND Form_ID = 159
												AND ActivityType_ID <> 18
												GROUP BY Transaction_ID
										)
		AND mrr.IsActive = 1
		AND ISNULL(mrr.Is_Closed,0) = 0
		AND mrr.Transaction_ID NOT IN (
                                         SELECT 
										 ISMS.External_Ref_No1
										 FROM ISSUE_MASTER ISMS
                                         LEFT JOIN mrr_master mrrm ON mrrm.Transaction_ID = ISMS.External_Ref_No1
										 AND ISMS.Is_Active = 1
										)

		ORDER BY mrr.Transaction_ID, amrr.Reason_Name
END