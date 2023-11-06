IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GATEPASS_ARTICLE_SETUP_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GATEPASS_ARTICLE_SETUP_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass Startup Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       27-09-2023       ZA			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GATEPASS_ARTICLE_SETUP_STARTUP_DATA] 

@UserID VARCHAR(60)

AS

BEGIN

	DECLARE @Branch_ID INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @UserID)

	SELECT * FROM View_MajorGroupCategory ORDER BY Category_Name

	SELECT 
		Branch_ID
	,	Branch_Name

	FROM SETUP_BRANCH_MASTER
	WHERE 1=1
	AND Branch_ID = @Branch_ID

	SELECT	
	SDM.Name 
	FROM SETUP_EMPLOYEE_COMPANY_MASTER EPM
	INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = EPM.Department_Id
	WHERE 1=1
	AND EPM.Employee_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @UserID)

END