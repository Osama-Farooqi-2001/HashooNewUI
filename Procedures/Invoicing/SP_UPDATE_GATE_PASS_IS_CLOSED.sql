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
	@ActualReturnDate											DATETIME,
	@ReasonId													INT,
	@TotalAmount												VARCHAR(25),
	@Gatepass_Item_Detail			GATE_PASS_DETAIL			READONLY

)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE	@tState				NVARCHAR(MAX)
			,		@version			INT
			,		@Count				INT
			,		@Index				INT
			,		@ItemId				VARCHAR(25)
			,		@ReceivedQty		DECIMAL(18,2)
			,		@PreReceivedQty		DECIMAL(18,2)
			,		@ActReqQty			DECIMAL(18,2)
			,		@ActItemId			VARCHAR(25)
			,		@ReqQty				DECIMAL(18,2)
			,		@EmployeeId			BIGINT = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Closed_By_ID)

		BEGIN TRY
		   BEGIN TRANSACTION
			  
				IF	(@ExpectedReturndate='1800-01-01')
				BEGIN
					SET @ExpectedReturndate =	NULL
				END

				IF	(@ActualReturnDate='1800-01-01')
				BEGIN
					SET @ActualReturnDate	=		NULL
				END

				-- UPDATE ITEM DETAIL ON QTY MODIFICATION ON PENDING ACTION & REASON NAME READY FOR CHECK OUT
			
				DECLARE @GatePassItemDetail TABLE
				(
					iSNo			INT IDENTITY(1,1)
				,	iItemId			VARCHAR(60)
				,	iQuantity		DECIMAL(18,2)
				,	iAvailable		INT
				)

				INSERT INTO @GatePassItemDetail
				(

					iItemId			
				,	iQuantity		
				)
				SELECT
				GPID.Item_ID
			,	GPID.Quantity
				FROM @Gatepass_Item_Detail GPID

				SELECT @Count  = COUNT(iSNo) FROM @GatePassItemDetail

				SELECT @Index = 1

				IF @Count > 0
									 
					BEGIN -- COUNT 
										
					WHILE (@Index <= @Count)
					BEGIN --WHILE BEGIN

						SELECT @ItemId = ISNULL(iItemId,''), @ReqQty = ISNULL(iQuantity,0) FROM @GatePassItemDetail WHERE 1=1 AND iSNo = @Index

						SELECT @ActItemId = ISNULL(Item_ID,''), @ActReqQty = ISNULL(Quantity,0) FROM Gatepass_Item_Detail WHERE 1=1 AND Gatepass_ID = @Gatepass_ID AND Item_ID = @ItemId

						--WHEN QUANTITY IS MISMATCHED
						IF @ReqQty <> @ActReqQty AND @ItemId = @ActItemId AND @ReqQty <> 0
						BEGIN -- IF BEGIN
									
						INSERT INTO Gatepass_Item_Detail_History
						(
							Gatepass_ID
						,	Item_ID
						,	Quantity								
						,	[Description]
						,	Serial_No
						,	IssueQuantity
						,	Is_IN
						,	IN_ID
						,	[Version]
						,	isHODUpdate								
						,	ModifiedBy
						,	ModifiedDate
						,	Justification
						,	IsCheckOutUpdate
						)

						SELECT
							@Gatepass_ID
						,	Item_ID
						,	Quantity
						,	Description	
						,	Serial_No
						,	IssueQuantity
						,	Is_IN
						,	IN_ID
						,	0
						,	0
						,	@EmployeeId
						,	GETDATE()
						,	'Quantity Modified'
						,	1
						FROM Gatepass_Item_Detail
						WHERE 1=1
						AND Gatepass_ID = @Gatepass_ID
						AND Item_ID = @ItemId

						UPDATE Gatepass_Item_Detail
						SET Justification = 'Quantity Modified'
						,	ModifiedBy = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Closed_By_ID)
						,	ModifiedDate = GETDATE()
						,	Quantity = @ReqQty								
						WHERE 1=1
						AND Gatepass_ID = @Gatepass_ID
						AND Item_ID = @ItemId

						END -- IF END

						SET @Index = @Index + 1

					END --WHILE END

				END -- COUNT

				UPDATE Gatepass_Master
				SET 
					Is_Closed				=			1,
					Closed_By_ID			=			@EmployeeId, 
					Closed_Date				=			GETDATE(),
					Modified_Date			=			GETDATE(),
					Actual_Return_Date		=			@ActualReturnDate,
					Expected_Return_Date	=			@ExpectedReturndate,
					TotalAmount				=			@TotalAmount
				WHERE 1=1
				AND	Gatepass_ID				=			@Gatepass_ID

			COMMIT TRANSACTION
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
END CATCH
END --1