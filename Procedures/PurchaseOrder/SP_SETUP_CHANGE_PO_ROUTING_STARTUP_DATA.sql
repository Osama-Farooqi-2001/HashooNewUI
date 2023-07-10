IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_PO_ROUTING_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_PO_ROUTING_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Change PO Routing Startup Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        24-04-2018       ZA		Script Added.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_PO_ROUTING_STARTUP_DATA]
@User_ID varchar(50)
AS

DECLARE @Property_ID INT

SELECT @Property_ID = SEPM.Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.User_ID = @User_ID

SELECT 
       Reason_ID,
       Reason_Name
FROM 
ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
WHERE PO_Routing = 1
ORDER BY Reason_ID

SELECT Employee_ID, CONCAT_WS(' ', First_Name, Middle_Name, Last_Name) AS Employee_Name
FROM SETUP_EMPLOYEE_PERSONAL_MASTER
WHERE (User_ID IS NOT NULL OR User_ID <> '')
AND IsActive = 1

SELECT Employee_ID, CONCAT_WS(' ', First_Name, Middle_Name, Last_Name) AS Employee_Name
FROM SETUP_EMPLOYEE_PERSONAL_MASTER
WHERE (User_ID IS NOT NULL OR User_ID <> '')