IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GV_GATE_PASS_WORKFLOW_SETUP'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GV_GATE_PASS_WORKFLOW_SETUP
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass Workflow Setup Gridview Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        15-04-2020       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GV_GATE_PASS_WORKFLOW_SETUP]

	@Property_ID		BIGINT

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
		
			SELECT DISTINCT
			GatePass_Workflow_ID
		,	Property_ID
		,	SBM.Branch_Name
		,	GPWS.F_Code
		,	FTM.Designation
		,	Approval_Sequence
		,	CASE WHEN Is_HOD = 1 THEN 'Yes' ELSE 'No' END AS HOD
		,	CASE WHEN Is_Last_Approval = 1 THEN 'Yes' ELSE 'No' END AS Last_Approved
		,	CASE WHEN Is_Active = 1 THEN 'Yes' ELSE 'No' END AS Active
		,	GPWS.Created_By
		,	GPWS.Created_Date
		,	GPWS.Modified_By
		,	GPWS.Modified_Date
			FROM Gatepass_Workflow_Setup GPWS
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = GPWS.Property_ID
			INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER FTM ON FTM.F_Code = GPWS.F_Code
			WHERE 1=1
			AND GPWS.Property_ID = @Property_ID
			ORDER BY Approval_Sequence
END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1