IF OBJECTPROPERTY(OBJECT_ID('SP_MANUAL_GATE_PASS_IS_CLOSED'), N'IsProcedure') = 1
DROP PROCEDURE SP_MANUAL_GATE_PASS_IS_CLOSED
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Gate Pass Data.

AA = Azhar Ayub
ZA = Zuhair Ali
<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       16-10-2023       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_MANUAL_GATE_PASS_IS_CLOSED] 
(
	@Gatepass_ID												BIGINT,
	@Closed_By_ID												VARCHAR(60),
	@Comments													NVARCHAR(700)

)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @tState NVARCHAR(Max)
			,		@PreparedById INT = (SELECT Created_By_ID FROM Gatepass_Master WHERE 1=1 AND Gatepass_ID = @Gatepass_ID)
		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION
			  BEGIN 
	
				UPDATE Gatepass_Master
				SET 
					Is_Closed = 1,
					Closed_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Closed_By_ID), 
					Closed_Date = GETDATE(),
					Modified_Date = GETDATE()
				WHERE Gatepass_ID = @Gatepass_ID
				
				INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER
				(
					User_ID
				,	Transaction_ID
				,	Form_ID
				,	ActivityType_ID
				,	Activity_Date
				,	Sent_To
				,	Send_Date
				,	Sent_Comments
				,	Reason_ID
				,	Sent_To_Type

				)
				VALUES
				(
					@Closed_By_ID
				,	@Gatepass_ID
				,	322
				,	29 --Activity Type Manullay Close
				,	GETDATE()				
				,	@PreparedById
				,	GETDATE()
				,	'Manual Close from Cost Control: ' + @Comments
				,	40 --Routing Reason Manually Close
				,	'E'
				)
			  END
			COMMIT TRANSACTION
			END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
END CATCH
END --1