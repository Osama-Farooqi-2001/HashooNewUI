IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ARTICLE_OPENING_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ARTICLE_OPENING_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Article Opening Startup Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       25-02-2019       MO			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ARTICLE_OPENING_STARTUP_DATA]
@UserID VARCHAR(20)
AS
BEGIN

	SELECT SBM.Branch_Name,SBM.Branch_ID,SDM.Name,SECM.Department_Id
    FROM SETUP_EMPLOYEE_COMPANY_MASTER SECM
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SPEC ON SECM.Employee_ID = SPEC.Employee_ID
	INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = SPEC.Branch_Id
	LEFT JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
	WHERE 1=1
	AND SPEC.User_ID = @UserID

	SELECT DISTINCT SCMM.Category_Name, SCMM.Category_ID, SCMM.Category_Code
	FROM INVENTORY_setup_item_master ISM 
	INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
	INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
	INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
	WHERE 1 = 1
		  AND ISM.Is_Active = 1
		  ORDER BY 1 ASC

	SELECT
	 MEASURMENT_TYPE_ID
	,MEASURMENT_TYPE_Name 
	FROM SETUP_ITEM_MEASURMENT_TYPE
	WHERE 1 = 1
	ORDER BY 2

	SELECT  
	 Expenditure_Type_ID
	,Expenditure_Type_Name
	FROM SETUP_EXPENDITURE_TYPE
	WHERE 1 = 1

	SELECT DISTINCT CM.Category_Name, CM.Category_ID, CM.Category_Code
	FROM INVENTORY_setup_item_master ISM 
	INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
	INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
	INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
	WHERE 1 = 1
		  AND ISM.Is_Active = 1
		  ORDER BY 1 ASC

END
