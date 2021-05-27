IF OBJECTPROPERTY(OBJECT_ID('SP_UPD_RECEIPT_WORKFLOW_HIERARCHY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPD_RECEIPT_WORKFLOW_HIERARCHY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Receipt Workflow Hierarchy Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        29-06-2018       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_UPD_RECEIPT_WORKFLOW_HIERARCHY_DATA]

	@Receipt_Workflow_Id			bigint
,	@Form_Id						bigint
,	@Approval_Sequence				varchar(100)
,	@Functional_Code				varchar(100)
,	@IsHod							bit
,	@Branch_Id						bigint
,	@IsLastApproved					bit
,	@Store_Id						bigint
,	@Modified_By					varchar(50)
,	@Is_Active						bit

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
	  BEGIN
		BEGIN Transaction
	
					UPDATE SETUP_RECEIPT_APPROVAL_HIERARCHY

					SET

						Form_ID						=			@Form_Id
					,	Property_ID					=			@Branch_Id
					,	Store_ID					=			@Store_Id
					,	Approval_Sequence			=			@Approval_Sequence
					,	Employee_ID					=			@Functional_Code						
					,	Is_HOD						=			@IsHod
					,	Is_LastApproval				=			@IsLastApproved
					,	Modified_Date				=			GETDATE()
					,	Modified_by_ID				=			@Modified_By
					,	Is_Active					=			@Is_Active

					WHERE 1=1

					AND RE_Approval_ID				=			@Receipt_Workflow_Id	

			COMMIT TRANSACTION	
		END

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1