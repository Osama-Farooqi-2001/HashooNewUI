IF OBJECTPROPERTY(OBJECT_ID('SP_INS_RECEIPT_WORKFLOW_HIERARCHY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_INS_RECEIPT_WORKFLOW_HIERARCHY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert Receipt Workflow Hierarchy Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        29-06-2018       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_INS_RECEIPT_WORKFLOW_HIERARCHY_DATA]

	@Form_Id						bigint
,	@Approval_Sequence				varchar(100)
,	@Functional_Code				varchar(100)
,	@IsHod							bit
,	@Branch_Id						bigint
,	@IsLastApproved					bit
,	@Store_Id						bigint
,	@Created_By						varchar(50)
,	@Is_Active						bit
AS
BEGIN
DECLARE @tState VARCHAR(MAX)

BEGIN TRY
	  BEGIN
		BEGIN Transaction

	INSERT INTO SETUP_RECEIPT_APPROVAL_HIERARCHY
	(
		Form_ID
	,	Property_ID
	,	Store_ID
	,	Approval_Sequence
	,	Employee_ID
	,	Is_HOD
	,	Is_LastApproval
	,	Created_by_ID
	,	Created_Date
	,	Is_Active
	)
	
	VALUES
	( 
		@Form_Id
	,	@Branch_Id
	,	@Store_Id
	,	@Approval_Sequence
	,	@Functional_Code
	,	@IsHod
	,	@IsLastApproved	
	,	@Created_By
	,	GETDATE()
	,	@Is_Active 
	
	)
	
	COMMIT TRANSACTION	
								 
END
		
END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1