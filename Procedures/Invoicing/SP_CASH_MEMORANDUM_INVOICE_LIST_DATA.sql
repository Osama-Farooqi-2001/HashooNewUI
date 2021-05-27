IF OBJECTPROPERTY(object_id('SP_CASH_MEMORANDUM_INVOICE_LIST_DATA'), N'IsProcedure') = 1
DROP PROCEDURE [SP_CASH_MEMORANDUM_INVOICE_LIST_DATA]
GO
/****** Object:  StoredProcedure [dbo].[SP_CASH_MEMORANDUM_INVOICE_LIST_DATA]    Script Date: 7/19/2018 11:55:43 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get lis data for Cash memorandum invocie list
AA = Azhar Ayub
MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   002       06-08-2018       MO			  Updated.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_CASH_MEMORANDUM_INVOICE_LIST_DATA]
(
	@StartRecord int = NULL,
	@Status varchar(50) = NULL,--  Vendor status: VendorNextPending, VendorResolved
	@CashMemoInv_Transaction_ID varchar(20)=NULL,
	@Source_Ref_ID varchar(50)=NULL,
	@From_Date datetime = NULL,
	@To_Date datetime = NULL,
	@User_ID varchar(20) = NULL,
	@Supplier_ID bigint = NULL,
	@Form_Id INT,
	@ItemID VARCHAR(20)    
)
AS
BEGIN

DECLARE @SQL varchar(MAX)
,		@SQLWHERE varchar(MAX)

DECLARE @PageSize   int
,		@Count		int
,       @EmployeeID int

SELECT 
	@PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = @Form_Id

SELECT @EmployeeID = Employee_ID
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE 1=1
	AND User_ID = @User_ID

SET @SQL ='WITH DATA AS(
			  SELECT
			  DISTINCT
			  CMIM.Cash_Memo_ID,
			  CMIM.Transaction_ID AS Cash_Memo_Invoice_ID,
			  PO_ID AS Purchase_Order_ID,
			  POM.Transaction_ID AS PO_ID,
			  SSM.Supplier_ID,
			  SSM.Supplier_Name AS Supplier,
			  CMIM.Created_Date AS Prepared_Date,
			  PSAM.Sent_To AS Sent_To_ID,
			  0.00 AS Total_Sale_Amount,
			  SEPM.First_Name + '' '' + ISNULL(NULLIF(SEPM.Middle_Name, '''') + '' '', '''') + '''' + SEPM.Last_Name AS Sent_To,
			  SEPM.User_ID AS Sent_To_User,
			  PSAM.Send_Date,
			  CASE WHEN CMIM.Is_Ative = 1 THEN ''Active'' ELSE ''Inactive'' END  AS Status_Name'

SET @SQLWHERE = ' FROM Cash_Memorandum_Invoice_Master CMIM
				  INNER JOIN setup_supplier_master SSM
				  ON SSM.Supplier_ID =  CMIM.Supplier_ID
				  INNER JOIN PURCHASE_ORDER_MASTER POM
				  ON POM.Purchase_Order_ID = CMIM.PO_ID
				  LEFT OUTER JOIN Cash_Memorandum_Invoice_Item_Detail CMIID
				  ON CMIID.Cash_Memo_ID = CMIM.Cash_Memo_ID
				  INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM
				  ON PSAM.Transaction_ID = CMIM.Cash_Memo_ID
				  INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
				  ON SEPM.Employee_ID = PSAM.Sent_To

				  WHERE 1 = 1
					    AND PSAM.Form_ID = 324	 
					    AND PSAM.System_Activity_ID = (
														SELECT Max(System_Activity_ID) 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER										
														WHERE CMIM.Cash_Memo_ID = Transaction_ID							
															 AND Form_ID = 324	
															 AND ActivityType_ID <> 18
														GROUP BY Transaction_ID
													)
					  AND CMIM.Is_Ative = 1'
IF @Status <> ''
BEGIN
	IF @Status='Completed'
			SET @SQLWHERE = @SQLWHERE + '   AND PSAM.Sent_To =''' + CAST(@EmployeeID AS VARCHAR(MAX)) + ''''
END

IF @ItemID <> '-1'
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' AND CMIM.Cash_Memo_ID = CMIID.Cash_Memo_ID AND CMIID.Item_ID =''' + @ItemID + ''' ' 
END

IF @CashMemoInv_Transaction_ID IS NOT NULL
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' AND CMIM.Cash_Memo_ID = ''' + @CashMemoInv_Transaction_ID + ''''
END

IF @Supplier_ID IS NOT NULL
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' AND CMIM.Supplier_ID =''' + CONVERT(VARCHAR,@Supplier_ID) + ''' '
END

IF @Source_Ref_ID IS NOT NULL
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' AND CMIM.PO_ID =''' + @Source_Ref_ID + ''''
END

IF @From_Date IS NOT NULL AND @To_Date IS NOT NULL
BEGIN
SET @SQLWHERE = @SQLWHERE + ' AND CMIM.Cash_Memo_Date between '''+ CONVERT(VARCHAR,@From_Date,106) + ''' AND ''' + CONVERT(VARCHAR,dateadd(dd,1,@To_Date),106) + ''' '
END
ELSE IF @From_Date IS NOT NULL
BEGIN
		SET @SQLWHERE = @SQLWHERE + ' AND CMIM.Cash_Memo_Date >= ''' + CONVERT(VARCHAR,@From_Date,106) + ''' '
END
ELSE IF @To_Date IS NOT NULL
BEGIN
		SET @SQLWHERE = @SQLWHERE + ' AND CMIM.Cash_Memo_Date <= ''' + CONVERT(VARCHAR,@To_Date,106) + ''' '
END

SET @SQL = @SQL+ @SQLWHERE + ' ),
 
GetData as(SELECT *,ROW_NUMBER() OVER (ORDER BY Cash_Memo_Invoice_ID ASC ) SNO 
														from data)
SELECT * FROM GetData WHERE SNO BETWEEN ' + CONVERT(Varchar,@StartRecord) + ' AND ' + CONVERT(Varchar,@StartRecord+@pageSize) + ' ORDER BY SNO'
EXEC(@SQL +';SELECT COUNT(*) ''Count'' '+ @SQLWHERE)
print(@SQL +';SELECT COUNT(*) ''Count'' ' + @SQLWHERE)
END
