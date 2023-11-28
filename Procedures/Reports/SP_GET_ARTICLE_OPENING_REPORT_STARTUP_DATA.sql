IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ARTICLE_OPENING_REPORT_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ARTICLE_OPENING_REPORT_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Article Opening Report Startup Data.

MO = Muhammad Owais
HA = Hussain Ali
<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       27-005-2019       MO			  Created.      
   002       16-18-2022        HA             Updated. -> task 448 -> Removal of Unnecessary Fields in AR Report             
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ARTICLE_OPENING_REPORT_STARTUP_DATA]
@UserID VARCHAR(20)
AS
BEGIN

	SELECT
	Branch_ID,
	Branch_Name
	FROM SETUP_BRANCH_MASTER
	WHERE 1=1
	AND IsActive = 1
	ORDER BY Branch_Name

	SELECT SBM.Branch_Name,SBM.Branch_ID,SDM.Name,SECM.Department_Id
    FROM SETUP_EMPLOYEE_COMPANY_MASTER SECM
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SPEC ON SECM.Employee_ID = SPEC.Employee_ID
	INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = SPEC.Branch_Id
	LEFT JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
	WHERE 1=1
	AND SPEC.User_ID = @UserID

	--SELECT DISTINCT Category_Name, Category_ID, Category_Code
	--FROM SETUP_CATEGORY_MASTER CM 
	--WHERE 1 = 1
	--	  AND Root_Category_ID = 0
	--	  ORDER BY 1 ASC
	SELECT
	Category_ID
,	Category_Name
	FROM View_OverGroupCategory
	ORDER BY Category_Name

	SELECT Reason_ID, Reason_Name 
	FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
	WHERE 1 = 1
	AND AR_Routing=1 --Reason_ID NOT IN (5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21)
	ORDER BY Reason_Name

END
