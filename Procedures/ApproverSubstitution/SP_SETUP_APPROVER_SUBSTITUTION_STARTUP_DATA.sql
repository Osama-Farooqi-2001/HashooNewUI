IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_APPROVER_SUBSTITUTION_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_APPROVER_SUBSTITUTION_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Approver Substitution Startup Data.

HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        08-12-2023       HA		Script Added.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_APPROVER_SUBSTITUTION_STARTUP_DATA]
	@User_ID		nvarchar(50)
AS

DECLARE @Property_ID INT = (SELECT SEPM.Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.User_ID = @User_ID)


			SELECT Branch_ID,Branch_Name
			FROM SETUP_BRANCH_MASTER
			WHERE 1=1
			AND IsActive = 1
			ORDER BY Branch_Name

			SELECT Branch_Id 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE User_ID = @User_ID

			SELECT SEPM.Employee_ID, CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Employee_Name,SEPM.Branch_Id
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
			LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID
			WHERE 1=1
			AND IsActive = 1
			AND MCU.CompanyID IN ( SELECT SEPM.CompanyID FROM ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER SEPM WHERE SEPM.UserName = @User_ID )
			AND (User_ID IS NOT NULL OR User_ID <> '')
