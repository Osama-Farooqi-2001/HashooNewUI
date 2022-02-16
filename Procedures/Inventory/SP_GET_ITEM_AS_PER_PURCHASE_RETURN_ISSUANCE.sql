IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_AS_PER_PURCHASE_RETURN_ISSUANCE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_AS_PER_PURCHASE_RETURN_ISSUANCE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

ZA = Zuhair Ali
AA = Azhar Ayoub

<ChangeLog>

Change No:		Date:				Author:				Description:                          
_________		___________			_______				__________________________
  001			14-06-2020			  ZA				Created.

</ChangeLog>

********************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_AS_PER_PURCHASE_RETURN_ISSUANCE]
 		
		@Issue_Date				DATETIME
	,	@Employee_ID			INT
	,   @ReceiptTransactionID   NVARCHAR(100)

AS
BEGIN

		DECLARE 
		@Start_Date_Current_Month				DATETIME
,       @Property_ID                            INT
,		@StartDate								DATETIME
,		@EndDate								DATETIME
,       @MonthStartDate                         DATETIME
,		@MonthEndDate                           DATETIME

		SELECT @Property_ID = Branch_Id 
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1 
		AND Employee_ID		=		@Employee_ID

		-- Get Fiscal Year Start And End Dates
		SELECT	@EndDate=End_Date
		,		@StartDate = Start_Date 
	
		FROM Setup_Financial_Year_Master
		WHERE @Issue_Date BETWEEN Start_Date AND End_Date		

		SELECT @Start_Date_Current_Month = DATEADD(DAY, -90, @Issue_Date)
	
		SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@Issue_Date,Getdate())) , 0) 
		SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@Issue_Date,Getdate())), 0)))

		--WorkingQuantity
 		;With GetFinancialYearQuantityData AS ( 
												SELECT 
												SUM(Balance_Quantity) AS Balance_Quantity
											,	fyb.Item_ID
											,	fyb.Warehouse_ID 

												FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY fyb
												
												WHERE 1=1
												AND convert(date,Balance_Date) BETWEEN convert(date,@MonthStartDate) AND convert(date,@MonthEndDate)
												AND (fyb.Property_ID = @Property_ID)
												GROUP BY	fyb.Item_ID
														,	fyb.Warehouse_ID
												)
		,GetPendingIssueNoteListOfquantity AS (
												SELECT SUM(id.Quantity) AS Quantity
											,	Item_ID
												FROM ISSUE_MASTER IM 
												INNER JOIN ISSUE_DETAIL id on im.Transaction_ID=  id.Transaction_ID
												WHERE 1=1
												AND Receipt_Transaction_ID = @ReceiptTransactionID
												AND im.Is_Active= 1
												AND im.Branch_ID= @Property_ID
												GROUP BY Item_ID
											   )

		,GetCurrentBalanceQuantity AS  (
											SELECT   
											SUM(Receive_Quantity) AS Receive_Quantity
										,	SUM(Issue_Quantity) AS Issue_Quantity
										,	cb.Item_ID
										,	cb.Warehouse_ID

											FROM CURRENT_BALANCE cb
											WHERE 1 = 1 
											AND (CB.Property_ID = @Property_ID)
											AND CONVERT(DATE,Created_Date) >= convert(date,@MonthStartDate)
											AND CONVERT(DATE,Created_Date) <= @Issue_Date
											GROUP BY 
											cb.Item_ID
										,	cb.Warehouse_ID
										
									   )


		SELECT	rd.Item_ID
		,		(ISNULL(GFYD.Balance_Quantity,0) + ISNULL(cbq.Receive_Quantity,0)) - ISNULL(cbq.Issue_Quantity,0)  AS Issued_Quantity		 
		,		Name AS Item_Name
		,		INV.Measurement_Type
		,		INV.Name + ' - ' + CONVERT(NVARCHAR(200), ISNULL(GFYD.Balance_Quantity,0)) AS Item_Detail
        ,		rd.ID AS Receipt_Item_Detail_ID 
		FROM RECEIPT_MASTER rm
		INNER JOIN RECEIPT_DETAIL rd ON rm.Receipt_Master_ID=  rd.Receipt_Master_ID
		LEFT JOIN GetFinancialYearQuantityData GFYD ON GFYD.Item_ID = rd.Item_ID
		INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = rd.Item_ID
		LEFT JOIN GetPendingIssueNoteListOfquantity f ON f.Item_ID=  rd.Item_ID
		LEFT JOIN GetCurrentBalanceQuantity cbq ON cbq.Item_ID = rd.Item_ID
		WHERE 1=1	
		AND rm.Branch_ID  = @Property_ID
		AND rm.Transaction_ID= @ReceiptTransactionID
		--AND (ISNULL(GFYD.Balance_Quantity,0) + ISNULL(cbq.Receive_Quantity,0)) - ISNULL(cbq.Issue_Quantity,0) > 0

		SELECT 
		Warehouse_ID
		FROM RECEIPT_MASTER
		WHERE 1=1
		AND Transaction_ID = @ReceiptTransactionID

		--SELECT	DISTINCT
		--		CB.Item_ID
		--,		(ISNULL(GFYD.Balance_Quantity,0)) AS Issued_Quantity		 
		--,		Name AS Item_Name
		--,		INV.Measurement_Type
		--,		INV.Name + ' - ' + CONVERT(NVARCHAR(200), (ISNULL(GFYD.Balance_Quantity,0) + ISNULL(GFYD.Balance_Quantity,0))) AS Item_Detail
        
		--FROM CURRENT_BALANCE CB
		--INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = CB.Item_ID
		--LEFT JOIN GetFinancialYearQuantityData GFYD ON GFYD.Item_ID = CB.Item_ID
		----LEFT JOIN GetCurrentBalanceQuantity GCBQ ON GCBQ.Item_ID = CB.Item_ID
		--INNER JOIN RECEIPT_DETAIL rd on rd.Item_ID = cb.Item_ID
		--inner join RECEIPT_MASTER rm on rm.Receipt_Master_ID = rd.Receipt_Master_ID and rm.Transaction_ID= @ReceiptTransactionID
		--WHERE 1=1
		--AND CB.Warehouse_ID = @WareHouse_ID				
		--AND CB.Property_ID  = @Property_ID
		--AND CONVERT(DATE,CB.Created_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@Issue_Date)		

END
