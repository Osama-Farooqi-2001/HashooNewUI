IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_WORKFLOW_SETUP_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_WORKFLOW_SETUP_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Pass Workflow Setup Insert.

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
CREATE PROCEDURE [dbo].[SP_GATE_PASS_WORKFLOW_SETUP_INSERT] 
(
		@Property_ID					INT,
		@Form_ID						INT,
		@F_Code							INT,
		@Approval_Sequence				INT,
		@IsHOD							BIT,
		@IsLastApproval					BIT,
		@IsActive						BIT,
		@Created_By						NVARCHAR(60),		
		@Is_Returnable					BIT,
		@Issue_Type						CHAR(2),
		@IsCheckOutUser					BIT,
		@IsFirstApproveUser				BIT
)

	AS
	BEGIN --1

		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)	

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION

				INSERT INTO Gatepass_Workflow_Setup
				(
					Form_ID
			,		Property_ID
			,		F_Code
			,		Approval_Sequence
			,		Is_HOD
			,		Is_Last_Approval
			,		Is_Active
			,		Created_By
			,		Created_Date
			,		Is_Returnable
			,		Issue_Type
			,		IsCheckOutUser
			,		IsFirstApproved
				)

				VALUES
				(
					@Form_ID
			,		@Property_ID
			,		@F_Code
			,		@Approval_Sequence
			,		@IsHOD
			,		@IsLastApproval
			,		@IsActive
			,		@Created_By
			,		GETDATE()
			,		@Is_Returnable
			,		@Issue_Type
			,		@IsCheckOutUser
			,		@IsFirstApproveUser
				)

				SET @IdentityID = @@IDENTITY
				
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