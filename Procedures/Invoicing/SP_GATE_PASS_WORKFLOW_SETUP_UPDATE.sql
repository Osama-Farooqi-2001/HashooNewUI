IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_WORKFLOW_SETUP_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_WORKFLOW_SETUP_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Pass Workflow Setup Update.

AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______			_____________________________________
   001       15-04-2020       ZA			  Created.  
   
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GATE_PASS_WORKFLOW_SETUP_UPDATE] 
	(
		@GatePassWorkflow_ID			INT,
		@Property_ID					INT,
		@Form_ID						INT,
		@F_Code							INT,
		@Approval_Sequence				INT,
		@IsHOD							BIT,
		@IsLastApproval					BIT,
		@IsActive						BIT,
		@Modified_By					NVARCHAR(60),
		@Is_Returnable					BIT,
		@Issue_Type						CHAR(2),
		@IsCheckOutUser					BIT,
		@IsFinalApproveUser				BIT
	)

	AS
	BEGIN --1

		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)	

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION

					UPDATE Gatepass_Workflow_Setup
					SET
					Form_ID							=			@Form_ID
			,		Property_ID						=			@Property_ID
			,		F_Code							=			@F_Code
			,		Approval_Sequence				=			@Approval_Sequence
			,		Is_HOD							=			@IsHOD
			,		Is_Last_Approval				=			@IsLastApproval
			,		Is_Active						=			@IsActive
			,		Modified_By						=			@Modified_By
			,		Modified_Date					=			GETDATE()
			,		Is_Returnable					=			@Is_Returnable
			,		Issue_Type						=			@Issue_Type
			,		IsCheckOutUser					=			@IsCheckOutUser
			,		IsFirstApproved					=			@IsFinalApproveUser

					WHERE 1=1
					AND GatePass_Workflow_ID = @GatePassWorkflow_ID
					
					SET @IdentityID = @GatePassWorkflow_ID
				
			COMMIT TRANSACTION

			SELECT @IdentityID
						
			END	
	
		END TRY
	
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
	END CATCH
END --1