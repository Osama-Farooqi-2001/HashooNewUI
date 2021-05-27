IF OBJECTPROPERTY(object_id('SP_RECEIPT_UPDATE_CANCEL_LAST_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_RECEIPT_UPDATE_CANCEL_LAST_APPROVAL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for cancel last approval of receipt when invoice not generated
AA = Azhar Ayub
MO = Muhammed Owais


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       04-02-2019       MO			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_RECEIPT_UPDATE_CANCEL_LAST_APPROVAL]
(
	@TransactionID		NVARCHAR(50),
	@Modified_By_ID		NVARCHAR(50) 
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE     @tState Nvarchar(Max)
			,@Employee_ID int
			,@Receipt_Master_ID INT
		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
				SELECT @Employee_ID = Employee_ID 
				from SETUP_EMPLOYEE_PERSONAL_MASTER
				where User_ID = @Modified_By_ID

				SELECT @Receipt_Master_ID = Receipt_Master_ID
				FROM RECEIPT_MASTER
				WHERE 1 = 1
					  AND Transaction_ID = @TransactionID

			BEGIN 			

						UPDATE receipt_master
						SET
							Approved2_By	= NULL,
							Approved2_Date	= NULL,
							Edit_By			= @Modified_By_ID,
							Edit_Date		= GetDate(),
							Is_Closed		= NULL
							,Closed_Date	= NULL
							,Closed_By_ID	= NULL
							WHERE 1=1
						AND	Transaction_ID = @Receipt_Master_ID
	
			END	 
			BEGIN
						INSERT INTO [PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA]
						(
							[User_ID],
							[Transaction_ID],
							[Form_ID],
							[ActivityType_ID],
							[Activity_Date],
							[Sent_To],
							[Send_Date],
							[Sent_Comments],
							[Reason_ID],
							[Sent_To_Type]
						)
						VALUES
						(
							@Modified_By_ID,
							CAST(@Receipt_Master_ID AS NVARCHAR),
							163,
							2,
							GETDATE(),
							@Employee_ID,
							GETDATE(),
							'Error in generating payment advice',
							2 ,
							'E'
						)
			END
		COMMIT TRANSACTION		

		 END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1
