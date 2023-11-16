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
	@Gatepass_ID												BIGINT,
	@Closed_By_ID												VARCHAR(60),
	@ExpectedReturndate											DATETIME,
	@ActualReturnDate											DATETIME
	--@Gatepass_Item_Detail			GATE_PASS_DETAIL			READONLY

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

				BEGIN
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

			--	BEGIN

			--	DELETE Gatepass_Item_Detail
			--	WHERE Gatepass_ID = @Gatepass_ID

			--	INSERT INTO Gatepass_Item_Detail
			--	(
			--		Gatepass_ID
			--	,	Item_ID
			--	,	Description
			--	,	Serial_No
			--	,	Quantity
			--	,	IssueQuantity
			--	,	Pre_Receive_Quantity
			--	,	ReceivedQuantity
			--	,	Is_IN
			--	,	IN_ID

			--	)
			--	SELECT 
			--		@Gatepass_ID
			--,		Item_ID
			--,		Description
			--,		Serial_No
			--,		Quantity
			--,		IssueQuantity
			--,		ReceivedQuantity
			--,		0.00
			--,		Is_IN
			--,		IN_ID

			--	FROM @Gatepass_Item_Detail



			--	END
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