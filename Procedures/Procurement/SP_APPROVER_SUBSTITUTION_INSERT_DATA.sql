IF OBJECTPROPERTY(OBJECT_ID('SP_APPROVER_SUBSTITUTION_INSERT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_APPROVER_SUBSTITUTION_INSERT_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert Master Data of Issue Request.
HA = Hussain Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________  
   001		 08-12-2023		 HA				Created.
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_APPROVER_SUBSTITUTION_INSERT_DATA] 
(
	@Branch_Id              BIGINT = NULL,
	@Start_Date				DATETIME = NULL,
	@End_Date				DATETIME = NULL,
	@Is_Immediate			bit = NULL,
	@Is_Active				bit = 1,
	@Is_Closed              bit = 0,
	@Is_Job_Run             bit = 0,
	@User_Id_From           BIGINT = NULL,
	@User_Id_To				BIGINT = NULL,
	@Is_Resigned			bit,
	@Created_By				nvarchar(60),
	@Created_Date           datetime=NULL
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID BIGINT
			,       @tState NVARCHAR(Max)
			,		@insertCount int

		BEGIN TRY
		set @insertCount=(
		select count(Setup_Approver_Substitution_Id) from SETUP_APPROVER_SUBSTITUTION 
		where User_Id_From=@User_Id_From
		and Is_Active=1
		and Is_Closed!=1
		and Branch_Id=@Branch_Id
		)
		if(@insertCount>0)
		BEGIN
			--SET @tState = 'There is already an active request for approver substitution against this user.'
			--	SELECT @tState	
			RAISERROR('There is already an active request for approver substitution against this user.',16,1)	
		END
		ELSE
		 BEGIN
		   BEGIN Transaction
			  BEGIN 
					INSERT INTO [SETUP_APPROVER_SUBSTITUTION]
					(
						[Branch_Id],
						[Start_Date],
						[End_Date],
						[Is_Immediate],
						[Is_Resigned],
						[User_Id_From],
						[User_Id_To],
						[Is_Closed],
						[Is_Job_Run],
						[Is_Active],
						[Created_By],
						[Created_Date]
					)
					VALUES
					(
						@Branch_Id,
						@Start_Date,
						@End_Date,
						@Is_Immediate,
						@Is_Resigned,
						@User_Id_From,
						@User_Id_To,
						@Is_Closed,
						@Is_Job_Run,
						@Is_Active,
						@Created_By,
						@Created_Date
					)
				    
					Set @IdentityID = @@identity
			  END
			  
			Commit Transaction
			SELECT @IdentityID 
			END	
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1