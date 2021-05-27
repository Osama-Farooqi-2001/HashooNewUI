IF OBJECTPROPERTY(OBJECT_ID('SP_ARTICLE_WORKFLOW_SETUP_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_ARTICLE_WORKFLOW_SETUP_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Article Workflow Setup Update.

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

CREATE PROCEDURE [dbo].[SP_ARTICLE_WORKFLOW_SETUP_UPDATE] 
	(
		@Article_Workflow_ID			INT,
		@Property_ID					INT,		
		@Employee_ID					INT,
		@Approval_Sequence				INT,		
		@IsLastApproval					BIT,
		@IsActive						BIT,
		@Is_HO_Authority				BIT,
		@Is_Editable					BIT,
		@Category_ID					INT,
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

					UPDATE ARTICLE_OPENING_REQUEST_WORKFLOW
					SET				
					Property_ID							=				@Property_ID
			,		Employee_ID							=				@Employee_ID
			,		Is_Head_Office_Authority			=				@Is_HO_Authority
			,		Is_Active							=				@IsActive
			,		Category_ID							=				@Category_ID
			,		[Sequence]							=				@Approval_Sequence
			,		Is_Last_Approval					=				@IsLastApproval
			,		Is_Editable							=				@Is_Editable
			,		Modified_By							=				@Modified_By
			,		Modified_Date						=				GETDATE()
				
					WHERE 1=1
					AND Approval_Workflow_ID			=				@Article_Workflow_ID
				

				SET @IdentityID = @Article_Workflow_ID
				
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