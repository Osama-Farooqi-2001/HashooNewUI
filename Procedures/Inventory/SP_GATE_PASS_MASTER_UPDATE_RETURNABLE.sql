IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_MASTER_UPDATE_RETURNABLE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_MASTER_UPDATE_RETURNABLE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: --
AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       09-08-2023       ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GATE_PASS_MASTER_UPDATE_RETURNABLE] 
	(
		@Gatepass_ID												BIGINT,
		@Modified_BY_ID												BIGINT,
		@ActualReturnDate											DATETIME = NULL,
		@ReasonId													INT,
		@Gatepass_Item_Detail			GATE_PASS_DETAIL			READONLY
		--@AttachmentDetail				GATEPASS_ATTACHMENT_DETAIL	READONLY
	)

	AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE	@tState				NVARCHAR(MAX)
			,		@version			INT
			,		@Count				INT
			,		@Index				INT
			,		@ItemId				VARCHAR(25)
			,		@Count2				INT
			,		@Index2				INT
			,		@ReceivedQty		DECIMAL(18,2)
			,		@PreReceivedQty		DECIMAL(18,2)
			,		@ItemId2			VARCHAR(25)
			,		@ActReqQty			DECIMAL(18,2)
			,		@ActItemId			VARCHAR(25)
			,		@ReqQty				DECIMAL(18,2)
		BEGIN TRY		
		BEGIN TRANSACTION

			IF(@ActualReturnDate='1800-01-01')
			BEGIN
			SET @ActualReturnDate =	NULL
			END
			
			BEGIN
					UPDATE [Gatepass_Master]
					SET
					[Modified_By_ID]		=		@Modified_BY_ID,
					[Modified_Date]			=		GETDATE(),
					Actual_Return_Date		=		@ActualReturnDate
					WHERE 1=1
					AND Gatepass_ID			=		@Gatepass_ID

					
			END
			  
			-- UPDATE ITEM DETAIL ON QTY MODIFICATION ON PENDING ACTION & REASON NAME READY FOR CHECK OUT & FOR CHECK IN
			IF @ReasonId = '36'
			BEGIN --BEGIN OF REASON ID
			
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

			  		BEGIN -- LOOP BEGIN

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
								,	@Modified_BY_ID
								,	GETDATE()
								,	'Quantity Modified'
								,	1
								FROM Gatepass_Item_Detail
								WHERE 1=1
								AND Gatepass_ID = @Gatepass_ID
								AND Item_ID = @ItemId

								UPDATE Gatepass_Item_Detail
								SET Justification = 'Quantity Modified'
								,	ModifiedBy = @Modified_BY_ID
								,	ModifiedDate = GETDATE()
								,	Quantity = @ReqQty								
								WHERE 1=1
								AND Gatepass_ID = @Gatepass_ID
								AND Item_ID = @ItemId

								END -- IF END

								SET @Index = @Index + 1

							END --WHILE END

							END -- COUNT

					END -- LOOP END			
			END --END OF REASON ID

			--UPDATE RECEIVING QTY AFTER CHECK-OUT
			ELSE 
			BEGIN--BEGIN OF ELSE

			BEGIN -- LOOP BEGIN

						DECLARE @GatePassItemDetail2 TABLE
						(
							iSNo					INT IDENTITY(1,1)
						,	iItemId					VARCHAR(60)
						,	iReceivedQuantity		DECIMAL(18,2)
						,	iPreReceivedQty			DECIMAL(18,2)
						)

						INSERT INTO @GatePassItemDetail2
						(

							iItemId			
						,	iReceivedQuantity
						,	iPreReceivedQty
						)
						SELECT
						GPID.Item_ID
					,	GPID.ReceivedQuantity
					,	GPID.Pre_Receive_Quantity
						FROM @Gatepass_Item_Detail GPID

						SELECT @Count2  = COUNT(iSNo) FROM @GatePassItemDetail2

						SELECT @Index2 = 1

						IF @Count2 > 0
									 
							BEGIN -- COUNT 
										
							WHILE (@Index2 <= @Count2)
							BEGIN --WHILE BEGIN

								SELECT @ItemId2 = ISNULL(iItemId,''), @PreReceivedQty = ISNULL(iPreReceivedQty,0), @ReceivedQty = ISNULL(iReceivedQuantity,0) FROM @GatePassItemDetail2 WHERE 1=1 AND iSNo = @Index2

								UPDATE Gatepass_Item_Detail
								SET ReceivedQuantity = @ReceivedQty
								,	Pre_Receive_Quantity = @PreReceivedQty								
								WHERE 1=1
								AND Gatepass_ID = @Gatepass_ID
								AND Item_ID = @ItemId2

								SET @Index2 = @Index2 + 1

							END --WHILE END

							END -- COUNT

			END -- LOOP END

			END--END OF ELSE

			--BEGIN
			--		INSERT INTO GATEPASS_ATTACHMENT_DETAIL
			--		(
			--			GatePassId
			--		,	AttachmentTypeId
			--		,	Attachment
			--		,	AttachmentRefNo				
			--		)

			--		SELECT 
			--				@Gatepass_ID
			--		,		AttachmentTypeId
			--		,		Attachment
			--		,		AttachmentRefNo
			--		FROM @AttachmentDetail
			--END
			COMMIT TRANSACTION

			SELECT @Gatepass_ID
						
		END TRY
		BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
		END CATCH
END --1