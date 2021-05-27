IF OBJECTPROPERTY(OBJECT_ID('SP_PAYMENT_ADVICE_WORKFLOW_SETUP_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_PAYMENT_ADVICE_WORKFLOW_SETUP_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Payment Advice Workflow Setup Update.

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
CREATE PROCEDURE [dbo].[SP_PAYMENT_ADVICE_WORKFLOW_SETUP_UPDATE] 
	(
		@PaymentAdviceWorkflow_ID		INT,
		@Property_ID					INT,
		@Form_ID						INT,
		@F_Code							INT,
		@Approval_Sequence				INT,
		@IsHOD							BIT,
		@IsLastApproval					BIT,
		@IsActive						BIT,
		@Is_Supplier					BIT,
		@Is_Editable					BIT,
		@Modified_By					NVARCHAR(60)
	)

	AS
	BEGIN --1

		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)	

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION

					UPDATE PAYMENT_ADVICE_WORKFLOW_SETUP
					SET
					Form_ID							=			@Form_ID
			,		Property_ID						=			@Property_ID
			,		F_Code							=			@F_Code
			,		Is_Supplier						=			@Is_Supplier
			,		Approval_Sequence				=			@Approval_Sequence
			,		Is_HOD							=			@IsHOD
			,		Is_Last_Approval				=			@IsLastApproval
			,		Is_Active						=			@IsActive
			,		Modified_By_ID					=			@Modified_By
			,		Modified_Date					=			GETDATE()
			,		Is_Editable						=			@Is_Editable
					WHERE 1=1
					AND PAApproval_ID = @PaymentAdviceWorkflow_ID
					
					SET @IdentityID = @PaymentAdviceWorkflow_ID
				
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