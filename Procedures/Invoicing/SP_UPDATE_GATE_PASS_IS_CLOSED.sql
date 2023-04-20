IF OBJECTPROPERTY(OBJECT_ID('SP_UPDATE_GATE_PASS_IS_CLOSED'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPDATE_GATE_PASS_IS_CLOSED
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
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-07-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_UPDATE_GATE_PASS_IS_CLOSED] 
(
	@Gatepass_ID bigint,
	@Closed_By_ID varchar(20)	,
	@ExpectedReturndate             Datetime,
		@ActualReturnDate               Datetime
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @tState NVARCHAR(Max)

		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
			  BEGIN 
			  
			  if(@ExpectedReturndate='1800-01-01')
				begin
					set @ExpectedReturndate =null
				end
					if(@ActualReturnDate='1800-01-01')
				begin
					set @ActualReturnDate =null
				end

				UPDATE Gatepass_Master
				SET 
					Is_Closed = 1,
					Closed_By_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Closed_By_ID), 
					Closed_Date = GETDATE(),
					Modified_Date = GETDATE(),
					Actual_Return_Date = @ActualReturnDate,
					Expected_Return_Date = @ExpectedReturndate
				WHERE Gatepass_ID = @Gatepass_ID	
			  END
			Commit Transaction
			END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
END CATCH
END --1