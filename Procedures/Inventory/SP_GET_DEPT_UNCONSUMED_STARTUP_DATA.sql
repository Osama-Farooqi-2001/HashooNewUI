IF OBJECTPROPERTY(OBJECT_ID('SP_GET_DEPT_UNCONSUMED_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_DEPT_UNCONSUMED_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Dept Unconsumed Startup Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       28-10-2019       ZA			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_DEPT_UNCONSUMED_STARTUP_DATA]

@User_Name nvarchar(50)

AS

BEGIN

	SELECT DISTINCT sdm.Department_ID AS Dept_ID,Name AS Dept_Name 
	FROM SETUP_DEPARTMENT_MASTER sdm
	INNER JOIN ISSUE_MASTER IM ON IM.Issue_ID = sdm.Department_ID and im.Issue_Type = 'D'
	WHERE sdm.IsActive = 1
	ORDER BY 2

	SELECT DISTINCT SCMM.Category_ID AS id, SCMM.Category_Name AS Name 
	FROM INVENTORY_setup_item_master ISM
	INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
	INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
	INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
	WHERE 1=1
	AND SCMM.Category_ID IN (1,21)
	ORDER BY SCMM.Category_Name

	SELECT EPM.Branch_Id, SBM.Branch_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM
	INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = EPM.Branch_Id
	WHERE User_ID = @User_Name

END
