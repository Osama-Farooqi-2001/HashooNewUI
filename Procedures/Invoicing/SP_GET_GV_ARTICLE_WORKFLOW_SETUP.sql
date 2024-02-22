IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GV_ARTICLE_WORKFLOW_SETUP'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GV_ARTICLE_WORKFLOW_SETUP
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Article Workflow Setup Gridview Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        15-04-2020       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GV_ARTICLE_WORKFLOW_SETUP]

	@Property_ID		BIGINT
,	@Employee_ID		BIGINT
,	@Category_ID		BIGINT
,	@Active				bit

AS
BEGIN

DECLARE @tState NVARCHAR(MAX)

BEGIN TRY
		
			SELECT DISTINCT
			Approval_Workflow_ID
		,	Property_ID
		,	SBM.Branch_Name
		,	AOWS.Employee_ID
		,	EPM.First_Name + ' ' + EPM.Middle_Name + ' ' + EPM.Last_Name AS Employee_Name
		,	SCM.Category_Name
		,	AOWS.Category_ID
		,	[Sequence] AS Approval_Sequence
		,	CASE WHEN Is_Last_Approval = 1 THEN 'Yes' ELSE 'No' END AS Last_Approved
		,	CASE WHEN Is_Active = 1 THEN 'Yes' ELSE 'No' END AS Active
		,	CASE WHEN Is_Head_Office_Authority = 1 THEN 'Yes' ELSE 'No' END AS HOAuthority
		,	CASE WHEN Is_Editable = 1 THEN 'Yes' ELSE 'No' END AS Editable
		,	AOWS.Created_By
		,	AOWS.Created_Date
		,	AOWS.Modified_By
		,	AOWS.Modified_Date
			FROM ARTICLE_OPENING_REQUEST_WORKFLOW AOWS
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = AOWS.Property_ID
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = AOWS.Employee_ID
			INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = AOWS.Category_ID
			WHERE 1=1
			AND AOWS.Property_ID = @Property_ID
			AND (AOWS.Employee_ID = @Employee_ID OR @Employee_ID = -1)
			AND (AOWS.Category_ID = @Category_ID OR @Category_ID = -1)
			And AOWS.Is_Active=@Active
			ORDER BY Approval_Workflow_ID
END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1