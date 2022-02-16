IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PR_PROCUREMENT_CATEGORIES_REPORT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PR_PROCUREMENT_CATEGORIES_REPORT_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Getting PR Procuremnt Categories Report Data.

ZA = ZUHAIR ALI


<ChangeLog>

Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        25-01-2022       ZA	Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PR_PROCUREMENT_CATEGORIES_REPORT_DATA]

		@Property			INT
,		@MajorGroup			INT
,		@Employee_ID		INT
,		@PRType				INT

AS 

BEGIN

			SELECT DISTINCT 
			BM.Branch_Name AS Property
	,		EPM.Employee_ID AS [Employee ID]
	,		EPM.First_Name + ' ' + EPM.Middle_Name + ' ' + EPM.Last_Name AS [Employee Name]
	,		AMRR.AMR_Type_Name AS [PR Type]
	,		SCM.Category_Name AS [Overgroup]
	,		CM.Category_Name AS [Major Group]

			FROM SETUP_PRAPPROVAL2NDLEVELCATEGORY SLC
			INNER JOIN SETUP_PR_SECONDLEVELMAPPING SLM ON SLM.PRCategoryApproval_Id = SLC.PRCategoryApproval_Id
			INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = SLM.Category_ID
			INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = SLC.Employee_ID
			INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = SLC.Branch_Id
			INNER JOIN SETUP_AMR_TYPE_MASTER AMRR ON AMRR.AMR_Type_ID = SLC.AMR_Type_ID
			WHERE 1=1
			AND	(SLC.Branch_Id = @Property OR @Property = -1)
			AND (SLC.AMR_Type_ID = @PRType OR @PRType = -1)
			AND (SLC.Employee_ID = @Employee_ID OR @Employee_ID = -1)
			AND (SCM.Category_ID = @MajorGroup OR @MajorGroup = -1)
			AND SLC.Is_Active = 1
			ORDER BY AMRR.AMR_Type_Name, SCM.Category_Name, CM.Category_Name
					
END