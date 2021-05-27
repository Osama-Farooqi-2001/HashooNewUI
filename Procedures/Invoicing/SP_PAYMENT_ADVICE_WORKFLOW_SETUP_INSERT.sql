IF OBJECTPROPERTY(OBJECT_ID('SP_PAYMENT_ADVICE_WORKFLOW_SETUP_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PAYMENT_ADVICE_WORKFLOW_SETUP_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Payment Advice Workflow Setup Insert.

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

CREATE PROCEDURE [dbo].[SP_PAYMENT_ADVICE_WORKFLOW_SETUP_INSERT] 
	(
		@Property_ID					INT,
		@Form_ID						INT,
		@F_Code							INT,
		@Approval_Sequence				INT,
		@IsHOD							BIT,
		@IsLastApproval					BIT,
		@IsActive						BIT,
		@Is_Supplier					BIT,
		@Is_Editable					BIT,
		@Created_By						NVARCHAR(60)
	)

	AS
	BEGIN --1

		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)	

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION

				INSERT INTO PAYMENT_ADVICE_WORKFLOW_SETUP
				(
					Form_ID
			,		Property_ID
			,		F_Code
			,		Is_Supplier
			,		Approval_Sequence
			,		Is_HOD
			,		Is_Last_Approval
			,		Is_Active
			,		Created_By_ID
			,		Created_Date
			,		Is_Editable
				)

				VALUES
				(
					@Form_ID
			,		@Property_ID
			,		@F_Code
			,		@Is_Supplier
			,		@Approval_Sequence
			,		@IsHOD
			,		@IsLastApproval
			,		@IsActive
			,		@Created_By
			,		GETDATE()
			,		@Is_Editable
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