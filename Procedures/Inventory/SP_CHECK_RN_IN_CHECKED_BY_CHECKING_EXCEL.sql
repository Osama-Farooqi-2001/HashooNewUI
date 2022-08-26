IF OBJECTPROPERTY(OBJECT_ID('SP_CHECK_RN_IN_CHECKED_BY_CHECKING_EXCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHECK_RN_IN_CHECKED_BY_CHECKING_EXCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/****** Object:  StoredProcedure [dbo].[SP_GET_ISSUE_REQUEST_LIST_DATA]    Script Date: 6/11/2018 1:26:19 PM ******/
 
--SP_MRR_GET_DATA 1
-- =============================================

-- =============================================
--SP_MRR_GET_DATA 1
CREATE PROCEDURE [dbo].[SP_CHECK_RN_IN_CHECKED_BY_CHECKING_EXCEL]
    @BalanceDate     vARCHAR(MAX)
   ,@Property_ID     int
   ,@Warehouse_id    int 
AS
BEGIN
DECLARE 
	    @MonthStartDate			Datetime
	  , @MonthEndDate			datetime


    SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, @BalanceDate) , 0) 
	SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, @BalanceDate), 0)))
	   SELECT 'Receipt Note' as Type ,rm.Transaction_ID as 'Transaction ID'
	   ,Convert(date,Receipt_Date)as 'Transaction Date'
	   ,ssm.supplier_name as 'Supplier / Department'
	   ,swm.warehouse_name as Store,sbm.Branch_name as Property
	   FROM receipt_master rm
	   LEFT join setup_supplier_master ssm on ssm.supplier_id = rm.origin_ID
	   inner join setup_warehouse_master swm on swm.warehouse_id = rm.warehouse_id
	   inner join setup_branch_master sbm on sbm.branch_id= rm.branch_id
	   WHERE 1=1
	   AND IS_ACTIVE= 1
	   AND CONVERT(DATE,RECEIPT_DATE) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
	   AND RM.Branch_ID =@Property_ID
	   AND rm.warehouse_ID=  @Warehouse_id
	   AND (rm.Approved2_By is  null OR rm.Approved2_By = '')
	   
	   UNION ALL
	   SELECT 'Issue Note' as Type,Transaction_ID as 'Transaction ID',Convert(date,Issue_Date)as 'Transaction Date',sdm.Name as 'Supplier / Department'
	   ,swm.warehouse_name as Store,sbm.Branch_name as Property
	  
	   FROM issue_master im
	   LEFT join setup_department_master sdm on sdm.department_id = im.issue_ID
	   inner join setup_warehouse_master swm on swm.warehouse_id = im.warehouse_id
	   inner join setup_branch_master sbm on sbm.branch_id= im.branch_id
	   WHERE 1=1
	   AND IS_ACTIVE= 1
	   AND CONVERT(DATE,issue_date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
	   AND im.Branch_ID =@Property_ID
	   and im.warehouse_ID=  @Warehouse_id
	   and (ISNULL(checked_by,'') = '')
	   Order by 2,3
END
