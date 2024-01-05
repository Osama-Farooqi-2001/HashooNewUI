IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GV_PAYMENT_ADVICE_WORKFLOW_SETUP'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GV_PAYMENT_ADVICE_WORKFLOW_SETUP
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Payment Advice Workflow Setup Gridview Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        15-04-2020       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GV_PAYMENT_ADVICE_WORKFLOW_SETUP]

	@Property_ID		BIGINT,
	@Active				bit

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
		
			SELECT DISTINCT
			PAApproval_ID
		,	Property_ID
		,	SBM.Branch_Name
		,	PAWS.F_Code
		,	FTM.Designation
		,	Approval_Sequence
		,	CASE WHEN Is_HOD = 1 THEN 'Yes' ELSE 'No' END AS HOD
		,	CASE WHEN Is_Last_Approval = 1 THEN 'Yes' ELSE 'No' END AS Last_Approved
		,	CASE WHEN Is_Active = 1 THEN 'Yes' ELSE 'No' END AS Active
		,	CASE WHEN Is_Supplier = 1 THEN 'Yes' ELSE 'No' END AS Supplier
		,	CASE WHEN Is_Editable = 1 THEN 'Yes' ELSE 'No' END AS Editable
		,	PAWS.Created_By_ID
		,	PAWS.Created_Date
		,	PAWS.Modified_By_ID
		,	PAWS.Modified_Date
			FROM PAYMENT_ADVICE_WORKFLOW_SETUP PAWS
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = PAWS.Property_ID
			INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER FTM ON FTM.F_Code = PAWS.F_Code
			WHERE 1=1
			AND PAWS.Property_ID = @Property_ID
			AND PAWS.Is_Active = @Active
			ORDER BY Approval_Sequence
END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1