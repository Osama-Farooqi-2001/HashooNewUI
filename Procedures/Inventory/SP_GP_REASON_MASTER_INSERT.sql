IF OBJECTPROPERTY(OBJECT_ID('SP_GP_REASON_MASTER_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GP_REASON_MASTER_INSERT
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
CREATE PROCEDURE [dbo].[SP_GP_REASON_MASTER_INSERT] 
	(
		@Gatepass_Reason			NVARCHAR(50),
		@Property_ID					INT,
		@Issue_Type						NVARCHAR(2),
		@Created_By_ID					NVARCHAR(50),
		@Created_Date					DATETIME,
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

				INSERT INTO SETUP_GATEPASS_REASON_MASTER
				(
					Gatepass_Reason
			,		Property_ID
			,		Issue_Type
			,		Created_By_ID	
			,		Created_Date
			,		Is_Active
				
				)

				VALUES
				(
					@Gatepass_Reason
			,		@Property_ID
			,		@Issue_Type
			,		@Created_By_ID
			,		@Created_Date
			,		@Is_Active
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