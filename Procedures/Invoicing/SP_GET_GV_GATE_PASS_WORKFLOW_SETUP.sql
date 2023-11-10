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
	,@Is_Returnable		bit=null
	,@Issue_Type		char(2)='-1'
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
		,	CASE WHEN GPWS.IsCheckOutUser = 1 THEN 'Yes' ELSE 'No' END AS IsCheckOutUser
		,	CASE WHEN GPWS.IsFirstApproved = 1 THEN 'Yes' ELSE 'No' END AS IsFirstApproved
		,	CASE WHEN GPWS.Is_Returnable = 1 THEN 'Yes' ELSE 'No' END AS Is_Returnable
		,	CASE WHEN GPWS.Issue_Type='O' Then 'Other' when GPWS.Issue_Type='B' then 'Property' else 'Supplier' end as Issue_Type
			FROM Gatepass_Workflow_Setup GPWS
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = GPWS.Property_ID
			LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER FTM ON FTM.F_Code = GPWS.F_Code
			WHERE 1=1
			AND GPWS.Property_ID = @Property_ID
			AND (GPWS.Is_Returnable = @Is_Returnable or @Is_Returnable is null)
			AND (GPWS.Issue_Type = @Issue_Type or @Issue_Type='-1')
			ORDER BY Approval_Sequence
END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1