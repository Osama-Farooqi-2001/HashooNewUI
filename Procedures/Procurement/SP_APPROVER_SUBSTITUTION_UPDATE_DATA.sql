IF OBJECTPROPERTY(OBJECT_ID('SP_APPROVER_SUBSTITUTION_UPDATE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_APPROVER_SUBSTITUTION_UPDATE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Recipe Master.

HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       08-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_APPROVER_SUBSTITUTION_UPDATE_DATA] 
( 
	@Setup_Approver_Substitution_Id BIGINT,
	@Start_Date				DATETIME = NULL,
	@End_Date				DATETIME = NULL,
	@Modified_By			nvarchar(60),
	@Modified_Date          datetime=NULL,
	@Is_Active				bit=1
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @tState NVARCHAR(MAX)
			
		BEGIN TRY
		 BEGIN

		    BEGIN TRANSACTION
				
				UPDATE [SETUP_APPROVER_SUBSTITUTION]
				SET				
				[Start_Date]			=				@Start_Date
			,	[End_Date]				=				@End_Date
			,	[Is_Active]				=				@Is_Active
			,	[Modified_By]			=				@Modified_By
			,	[Modified_Date]			=				@Modified_Date
				WHERE 1=1
				AND Setup_Approver_Substitution_Id			=		@Setup_Approver_Substitution_Id

			COMMIT TRANSACTION

			END	
		END TRY

BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
END CATCH

END --1