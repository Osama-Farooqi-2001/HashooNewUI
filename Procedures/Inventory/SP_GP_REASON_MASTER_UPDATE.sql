IF OBJECTPROPERTY(OBJECT_ID('SP_GP_REASON_MASTER_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GP_REASON_MASTER_UPDATE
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
CREATE PROCEDURE [dbo].[SP_GP_REASON_MASTER_UPDATE] 
	(
		@Gatepass_Reason_ID		BIGINT,
		@Gatepass_Reason			NVARCHAR(50),
		@Property_ID					INT,
		@Issue_Type						VARCHAR(2),
		@Modified_By_ID					NVARCHAR(50),
		@Modified_Date					DATETIME,
		@Is_Active						BIT
	)

	AS
	BEGIN --1

		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)	

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION

					UPDATE SETUP_GATEPASS_REASON_MASTER
					SET
					Gatepass_Reason			=			@Gatepass_Reason
			,		Property_ID						=			@Property_ID
			,		Issue_Type						=			@Issue_Type
			,		Modified_By_ID					=			@Modified_By_ID
			,		Modified_Date					=			@Modified_Date
			,		Is_Active						=			@Is_Active
					WHERE 1=1
					AND Gatepass_Reason_ID = @Gatepass_Reason_ID
					
				SET @IdentityID = @Gatepass_Reason_ID
				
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