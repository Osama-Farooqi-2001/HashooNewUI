IF OBJECTPROPERTY(object_id('SP_UPD_ISSUE_MASTER'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPD_ISSUE_MASTER
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

 
AA = Azhar Ayoub
 

<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			__________________________
  001			26-11-2019			  AA				Created.

</ChangeLog>

********************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_UPD_ISSUE_MASTER]
	  @Transaction_ID  nvarchar(Max)
	 ,@Source_Ref_No Nvarchar(100)
	 ,@External_Ref_No1 Nvarchar(100)
	 ,@Issue_Date Datetime
	 ,@Document_ID int
	 ,@Issue_Type varchar(100)
	 ,@Issue_ID   int
	 ,@Warehouse_ID int
	 ,@Edit_By varchar(100)
	 ,@IsClosed_IR  bit
	 ,@Expense_Type_ID int
AS 

DECLARE @IssueRequestInt int
,       @IssueRequestID  nvarchar(100)
,       @DocumentID  int
,		@ReceiptDate DATETIME
,		@ReceiptID NVARCHAR(30)

SELECT @IssueRequestID= External_Ref_No1,@DocumentID = Document_ID
FROM ISSUE_MASTER
WHERE Transaction_ID= @Transaction_ID

SELECT @IssueRequestInt = Employee_ID
from mrr_master mm
iNNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.User_ID = mm.Make_ID
WHERE 1=1
and Transaction_ID  = @IssueRequestID

SELECT @ReceiptID = Receipt_Transaction_ID, @DocumentID = Document_ID
FROM ISSUE_MASTER
WHERE 1=1
AND Transaction_ID = @Transaction_ID

SELECT @ReceiptDate = Receipt_Date
FROM RECEIPT_MASTER 
WHERE 1=1
AND Transaction_ID = @ReceiptID

IF @DocumentID = 7
BEGIN

	SET @Issue_Date = @ReceiptDate
	SET @Issue_Date = DATEADD(MINUTE,2,@ReceiptDate)

END

	UPDATE ISSUE_MASTER
SET Source_Ref_No = @Source_Ref_No
,   External_Ref_No1 = CASE WHEN @DocumentID = 55 OR @DocumentID = 7 THEN NULL ELSE @External_Ref_No1 END
,   Issue_Date = @Issue_Date
,   Document_ID = @Document_ID 
,   Issue_Type = @Issue_Type
,   Issue_ID = @Issue_ID
,   Warehouse_ID = @Warehouse_ID
,   Edit_By = @Edit_By
,   Edit_Date = GETDATE()
,   Checked_By = @Edit_By
,   Checked_Date = GETDATE()
,   Expenditure_Type_ID = @Expense_Type_ID
WHERE 1=1
AND Transaction_ID = @Transaction_ID

IF @IsClosed_IR = 1
  BEGIN
         UPDATE mrr_master
         SET Is_Closed = 1,Is_Closed_By= @Edit_By,Is_Closed_Data = GETDATE()
         WHERE Transaction_ID = @IssueRequestID
  END


  INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN -- sent for Receving
	  (
	   [User_ID]
      ,[Transaction_ID]
      ,[Form_ID]
      ,[ActivityType_ID]
      ,[Activity_Date]
      ,[Sent_To]
      ,[Send_Date]
      ,[Sent_Comments]
      ,[Reason_ID] 
      ,[Sent_To_Type]
	  )

         Values(@Edit_By, @Transaction_ID, 161, 1, GETDATE(), @IssueRequestInt, GETDATE(), '', 21, 'E')