IF OBJECTPROPERTY(OBJECT_ID('SP_JOB_RN_SECOND_APPROVAL_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_JOB_RN_SECOND_APPROVAL_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- SQL Job to Update Missing RN Second Approval.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    __________    _______		_____________________________________
  001        08-11-2023       ZA		Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_JOB_RN_SECOND_APPROVAL_UPDATE] 
	
	
AS

BEGIN -- BEGIN OF PROCEDURE

DECLARE @LoopCount INT	= 0
,		@LoopIndex INT
,		@ReceiptTransactionId NVARCHAR(30)
,		@ExtractApprovalTwo INT
,		@tState NVARCHAR(Max)

	BEGIN-- BEGIN OF RN
			
			-- Table for missing Check By
			DECLARE  @MissingApprovalTwo TABLE
						(
							iSNo				INT IDENTITY(1,1),
							Transaction_ID		NVARCHAR(50)
						)
			--Get pending payment advices
			INSERT INTO @MissingApprovalTwo
			(
				Transaction_ID
			)

			SELECT	RM.Transaction_ID
			FROM RECEIPT_MASTER RM

			FULL OUTER JOIN SALES_TAX_INVOICE_SOURCE_DETAIL SRD ON SRD.Receipt_ID = RM.Receipt_Master_ID
			
			WHERE 1=1
			AND (CONVERT(DATE, RM.Receipt_Date) BETWEEN DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0) AND EOMONTH(GETDATE()))
			AND (ISNULL(RM.Approved2_By,'') = '')
			AND SRD.Receipt_ID IS NOT NULL

			BEGIN -- LOOP BEGIN

				SELECT @LoopCount  = COUNT(iSNo) FROM @MissingApprovalTwo
				
				SELECT @LoopIndex = 1
					
					IF @LoopCount > 0

					BEGIN -- COUNT 
						
						WHILE (@LoopIndex <= @LoopCount)
						BEGIN --WHILE LOOP

							SELECT @ReceiptTransactionId = Transaction_ID FROM @MissingApprovalTwo WHERE iSNo = @LoopIndex
							BEGIN TRY
								BEGIN -- BEGIN OF TRY
									BEGIN TRANSACTION

										UPDATE RECEIPT_MASTER
										SET Approved2_By = (select top 1 psam.User_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN psam
													INNER JOIN RECEIPT_MASTER RM ON psam.Transaction_ID = RM.Receipt_Master_ID 
													and RM.Transaction_ID = @ReceiptTransactionId order by System_Activity_ID desc)
										,	Approved2_Date = (select top 1 psam.Send_Date FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN psam
													INNER JOIN RECEIPT_MASTER RM ON psam.Transaction_ID = RM.Receipt_Master_ID 
													and RM.Transaction_ID = @ReceiptTransactionId order by System_Activity_ID desc) --'2022-10-29 09:54'
										,	Closed_By_ID = (select top 1 psam.User_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN psam
													INNER JOIN RECEIPT_MASTER RM ON psam.Transaction_ID = RM.Receipt_Master_ID 
													and RM.Transaction_ID = @ReceiptTransactionId order by System_Activity_ID desc)
										,	Closed_Date = (select top 1 psam.Send_Date FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN psam
													INNER JOIN RECEIPT_MASTER RM ON psam.Transaction_ID = RM.Receipt_Master_ID 
													and RM.Transaction_ID = @ReceiptTransactionId order by System_Activity_ID desc) --'2022-10-29 09:54'
										,	Is_Closed=1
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