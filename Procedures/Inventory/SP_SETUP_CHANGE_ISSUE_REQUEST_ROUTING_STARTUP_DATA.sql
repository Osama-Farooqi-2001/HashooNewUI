IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_ISSUE_REQUEST_ROUTING_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_ISSUE_REQUEST_ROUTING_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Change Routing Startup Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        24-04-2018       ZA		Script Added.                  

</ChangeLog>

*******************************************************************************
*/

CREATE procedure [dbo].[SP_SETUP_CHANGE_ISSUE_REQUEST_ROUTING_STARTUP_DATA]

@User_ID VARCHAR(30)

AS

SELECT 
       Reason_ID,
       Reason_Name
FROM 
ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
WHERE PR_Routing = 1
ORDER BY Reason_ID

SELECT DISTINCT Employee_ID, First_Name + ISNULL(Middle_Name, ' ') + Last_Name AS Employee_Name
FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR PSAM ON PSAM.Sent_To = SEPM.Employee_ID
WHERE PSAM.Form_ID = 159
ORDER BY Employee_Name

