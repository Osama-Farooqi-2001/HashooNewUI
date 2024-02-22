IF OBJECTPROPERTY(OBJECT_ID('SP_JOB_IR_CHECK_BY_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_JOB_IR_CHECK_BY_UPDATE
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
  001        01-12-2023       ZA		Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_JOB_IR_CHECK_BY_UPDATE] 
AS

BEGIN -- BEGIN OF PROCEDURE

DECLARE @Count INT	= 0
,		@Index INT
,		@MrrTransactionId VARCHAR(25)
,		@tState NVARCHAR(Max)

	BEGIN-- BEGIN OF MRR

				DECLARE @MRRTABLE TABLE
				(
					iSNO			INT IDENTITY(1,1)
				,	iTransactionId	VARCHAR(25)

				)

				INSERT INTO @MRRTABLE (iTransactionId)
				SELECT Transaction_ID FROM mrr_master
				WHERE Is_LastApproval = 1
				AND (Checked_By IS NULL OR Checked_By = '')
				AND IsActive = 1
				AND (Checked_Date IS NOT NULL or Checked_Date <> '')


				BEGIN -- LOOP BEGIN

				SELECT @Count  = COUNT(iSNo) FROM @MRRTABLE

				SELECT @Index = 1
					
					IF @Count > 0
					BEGIN -- COUNT 

						WHILE (@Index <= @Count)
						BEGIN --WHILE LOOP

						SELECT @MrrTransactionId = iTransactionId FROM @MRRTABLE WHERE iSNo = @Index
						BEGIN TRY
								BEGIN -- BEGIN OF TRY
								BEGIN TRANSACTION

								UPDATE mrr_master

								SET Checked_By = 

								(SELECT TOP 1 User_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR
								WHERE Transaction_ID = (SELECT Issue_Request_ID FROM mrr_master WHERE Transaction_ID = @MrrTransactionId)
								AND Reason_ID = 2)

								,	Checked_Date = 
								(SELECT TOP 1 Send_Date FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR
								WHERE Transaction_ID = (SELECT Issue_Request_ID FROM mrr_master WHERE Transaction_ID = @MrrTransactionId)
								AND Reason_ID = 2)

								WHERE 1=1
								AND Transaction_ID = @MrrTransactionId
						
								COMMIT TRANSACTION

								PRINT 'IRID = ' + @MrrTransactionId 
								PRINT 'Index = ' + CAST(@Index AS VARCHAR)

								END -- END OF TRY

							END TRY

							BEGIN CATCH
									SET @tState = ERROR_MESSAGE()
									SELECT @tState		
									ROLLBACK TRANSACTION
							END CATCH

								SET @Index = @Index + 1

						END --WHILE LOOP
						
					END --COUNT

				END -- LOOP END

	END -- END OF MRR


END --END OF PROCEDURE