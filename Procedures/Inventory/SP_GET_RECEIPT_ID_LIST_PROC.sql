IF OBJECTPROPERTY(OBJECT_ID('SP_GET_RECEIPT_ID_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_RECEIPT_ID_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_RECEIPT_ID_LIST]

   	@p_Employeeid	INT
,	@SupplierID     INT
,	@Issue_Date		DATETIME

AS
BEGIN

	DECLARE @Branch_ID INT  
	,		@FirstDateofMonth DATETIME

	SELECT @Branch_ID=  Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID = @p_Employeeid
 
 	SELECT @FirstDateofMonth = CONVERT(DATE,Closing_Month)
	FROM SETUP_MONTHLY_CLOSING_MASTER
	WHERE Property_id = @Branch_ID
	AND Month_Closed = 0
	AND IsActive = 1
	ORDER BY Closing_ID DESC

	SELECT DISTINCT Transaction_ID
	FROM RECEIPT_MASTER RM
	INNER JOIN RECEIPT_DETAIL RD on RM.Receipt_Master_ID= RD.Receipt_Master_ID
	WHERE 1=1
	AND (RM.Checked_By IS NOT NULL AND RM.Checked_By <> '')
	AND (ISNULL(RM.Is_IDs_Posted,0) = 0)
	AND (RM.Branch_ID = @Branch_ID)
	AND (CONVERT(DATE,RM.Receipt_Date) BETWEEN CONVERT(DATE,@FirstDateofMonth) AND CONVERT(DATE,@Issue_Date))
	AND (RM.Is_Active= 1)
	AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
	AND (RM.DocumentTR_ID = 'Purchase')
	AND (Origin_ID= @SupplierID)
	ORDER BY Transaction_ID

END
