IF OBJECTPROPERTY(OBJECT_ID('SP_ARTICLE_WORKFLOW_SETUP_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_ARTICLE_WORKFLOW_SETUP_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Article Workflow Setup Insert.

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

CREATE PROCEDURE [dbo].[SP_ARTICLE_WORKFLOW_SETUP_INSERT] 
	(
		@Property_ID					INT,		
		@Employee_ID					INT,
		@Approval_Sequence				INT,		
		@IsLastApproval					BIT,
		@IsActive						BIT,
		@Is_HO_Authority				BIT,
		@Is_Editable					BIT,
		@Category_ID					INT,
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

				INSERT INTO ARTICLE_OPENING_REQUEST_WORKFLOW
				(					
					Property_ID
			,		Employee_ID
			,		Is_Head_Office_Authority
			,		Is_Active
			,		Category_ID
			,		[Sequence]
			,		Is_Last_Approval
			,		Is_Editable
			,		Created_By
			,		Created_Date			
				)

				VALUES
				(					
					@Property_ID
			,		@Employee_ID
			,		@Is_HO_Authority
			,		@IsActive
			,		@Category_ID
			,		@Approval_Sequence			
			,		@IsLastApproval
			,		@Is_Editable
			,		@Created_By
			,		GETDATE()
			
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