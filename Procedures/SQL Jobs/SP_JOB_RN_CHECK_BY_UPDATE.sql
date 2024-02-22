IF OBJECTPROPERTY(OBJECT_ID('SP_JOB_RN_CHECK_BY_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_JOB_RN_CHECK_BY_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- SQL Job to Update Missing RN Checks By.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    __________    _______		_____________________________________
  001        08-11-2023       ZA		Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_JOB_RN_CHECK_BY_UPDATE] 
AS

BEGIN -- BEGIN OF PROCEDURE

DECLARE @LoopCount INT	= 0
,		@LoopIndex INT
,		@ReceiptTransactionId NVARCHAR(30)
,		@tState NVARCHAR(Max)

	BEGIN-- BEGIN OF RN

			-- Table for missing Check By
			DECLARE  @MissingCheckBy TABLE
						(
							iSNo INT IDENTITY(1,1),
							Transaction_ID  NVARCHAR(50),
							CountofItems INT,
							CheckedBy NVARCHAR(55)
						)

			--Get pending payment advices
			INSERT INTO @MissingCheckBy
			(
				Transaction_ID
			,	CountofItems
			,	CheckedBy
			)

			SELECT	CB.Transaction_ID
			,		COUNT(Item_ID)
			,		ISNULL(RM.Checked_By,'')

			FROM CURRENT_BALANCE CB
			INNER JOIN RECEIPT_MASTER RM ON RM.Transaction_ID = CB.Transaction_ID

			WHERE 1=1
			AND (CONVERT(DATE, Created_Date) BETWEEN DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0) AND EOMONTH(GETDATE()))
			AND (Receive_Quantity <> 0.00)
			AND (ISNULL(RM.Checked_By,'') = '')

			GROUP BY	CB.Transaction_ID
			,			RM.Checked_By
			HAVING		COUNT(Item_ID) > 0

			BEGIN -- LOOP BEGIN

				SELECT @LoopCount  = COUNT(iSNo) FROM @MissingCheckBy
				
				SELECT @LoopIndex = 1
					
					IF @LoopCount > 0

					BEGIN -- COUNT 
						
						WHILE (@LoopIndex <= @LoopCount)
						BEGIN --WHILE LOOP

							SELECT @ReceiptTransactionId = Transaction_ID FROM @MissingCheckBy WHERE iSNo = @LoopIndex
							BEGIN TRY
								BEGIN -- BEGIN OF TRY
									BEGIN TRANSACTION

												UPDATE RECEIPT_MASTER
												SET Checked_By		=	(SELECT TOP 1 Created_By_ID FROM CURRENT_BALANCE WHERE Transaction_ID = @ReceiptTransactionId)
												,	Checked_Date	=	(SELECT TOP 1 psam.send_date FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN PSAM
																		INNER JOIN RECEIPT_MASTER rm ON PSAM.Transaction_ID = RM.Receipt_Master_ID 
																		AND RM.Transaction_ID = @ReceiptTransactionId ORDER BY System_Activity_ID DESC)
												WHERE Transaction_ID = @ReceiptTransactionId
										
									COMMIT TRANSACTION
								END -- END OF TRY
							END TRY

							BEGIN CATCH
									SET @tState = ERROR_MESSAGE()
									SELECT @tState		
									ROLLBACK TRANSACTION
							END CATCH

							SET @LoopIndex = @LoopIndex + 1

						END -- WHILE LOOP

					END -- COUNT

			END -- LOOP END

	END -- END OF RN

END-- END OF PROCEDURE