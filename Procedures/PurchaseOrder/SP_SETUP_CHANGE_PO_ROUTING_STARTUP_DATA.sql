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

		@User_ID		VARCHAR(50)

AS

DECLARE @Property_ID INT = (SELECT SEPM.Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.User_ID = @User_ID)

--DECLARE @CompanyId INT = (SELECT SEPM.CompanyID FROM ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER SEPM WHERE SEPM.UserName = @User_ID)

SELECT 
       Reason_ID,
       Reason_Name
FROM 
ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
WHERE PO_Routing = 1
ORDER BY Reason_ID

SELECT SEPM.Employee_ID, CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Employee_Name
FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID
WHERE 1=1
AND IsActive = 1
AND MCU.CompanyID IN (SELECT SEPM.CompanyID FROM ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER SEPM WHERE SEPM.UserName = @User_ID)
AND (User_ID IS NOT NULL OR User_ID <> '')

SELECT SEPM.Employee_ID, CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Employee_Name
FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID
WHERE 1=1
AND IsActive = 1
AND MCU.CompanyID IN (SELECT SEPM.CompanyID FROM ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER SEPM WHERE SEPM.UserName = @User_ID)
AND (User_ID IS NOT NULL OR User_ID <> '')