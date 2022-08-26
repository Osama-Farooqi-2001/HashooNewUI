IF OBJECTPROPERTY(OBJECT_ID('SP_GET_DATA_STOCK_ON_HAND_EXCEL_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_DATA_STOCK_ON_HAND_EXCEL_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get excel data for stock on hand

MO = MUHAMMAD OWAIS


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       28-03-2019       MO			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_DATA_STOCK_ON_HAND_EXCEL_REPORT]

			@FromDate				DATETIME = NULL
	,       @ToDate					DATETIME = NULL
	,		@WareHouse_ID			NVARCHAR(25)
	,		@Stock_Item				NVARCHAR(25)
	,		@Category_ID			NVARCHAR(25)
	,		@Item_ID				NVARCHAR(25)
	,		@Exp_Type				NVARCHAR(5)
	,		@Property_ID			INT
AS
BEGIN

DECLARE @StartDate DATETIME, @EndDate AS DATETIME, @BalQuantity AS money , @MonthStartDate datetime,@MOnthendDate datetime

							SELECT @EndDate = End_Date,@StartDate = Start_Date FROM Setup_Financial_Year_Master
							WHERE @FromDate BETWEEN Start_Date AND End_Date


SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@FromDate,Getdate())) , 0) 
SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@FromDate,Getdate())), 0)))

IF @StartDate = @FromDate
BEGIN
SET @FromDate = @FromDate + ' 00:00:00'
END
ELSE
BEGIN
SET @FromDate = (@FromDate -1) + ' 23:59:59'
END

   ;with GetAllReceiving AS (
									 SELECT 
										SUM(rd.Quantity + ISNULL(Tolerance_Quantity,0)) Receiving
									 ,	cb.Item_ID
									 ,	SUM(((rd.Quantity + ISNULL(rd.Tolerance_Quantity,0)) * rd.Unit_Price)) AS Re_Total_Price 
									 ,   rm.warehouse_id
									 FROM CURRENT_BALANCE cb 
									 INNER JOIN RECEIPT_MASTER (NOLOCK) rm ON rm.Transaction_ID  = cb.transaction_ID
									 INNER JOIN RECEIPT_DETAIL (NOLOCK) rd ON rd.Receipt_Master_ID = rm.Receipt_Master_ID and cb.Item_ID =  rd.Item_ID
									 WHERE 1=1  
									 AND CONVERT(DATE,rm.Receipt_Date) BETWEEN convert(date, @MonthStartDate) AND convert(date, @MOnthendDate)
									 AND rm.is_active = 1
									 AND (rm.checked_by IS NOT NULL OR rm.checked_by <> '')
									 AND (rm.Branch_ID = @Property_ID OR @Property_ID = -1)
									 AND (cb.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
									  and rm.DocumenttR_id <> 'Store Return'
									 GROUP BY cb.Item_ID,rm.warehouse_id
					   )
	,GetPurchaseReturnQty AS (
													SELECT
													SUM(ID.Quantity) AS PurchaseReturnQty
												,	ID.Item_ID
												,	SUM(ID.Quantity * ID.UnitPrice) AS PurchaseReturnTotal
													FROM ISSUE_DETAIL ID
													INNER JOIN ISSUE_MASTER (NOLOCK) IM ON IM.Transaction_ID = ID.Transaction_ID
													INNER JOIN INVENTORY_setup_item_master (NOLOCK) inv ON inv.Item_ID = ID.Item_ID
													LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE (NOLOCK) SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
													INNER JOIN setup_warehouse_master (NOLOCK) swm ON swm.Warehouse_ID = IM.Warehouse_ID	
													LEFT JOIN RECEIPT_MASTER (NOLOCK) RM ON RM.Transaction_ID = IM.Receipt_Transaction_ID
													LEFT JOIN RECEIPT_DETAIL (NOLOCK) RD ON RD.Receipt_Master_ID = RM.Receipt_Master_ID AND RD.Item_ID = ID.Item_ID AND RD.ID = ID.Receipt_Item_Detail_ID
													WHERE 1=1
													AND CONVERT(DATE,IM.Issue_Date) BETWEEN convert(date, @MonthStartDate) AND convert(date, @MOnthendDate)
													AND (IM.Document_ID = 7)
													AND (IM.Is_Active = 1)
													AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
													AND (IM.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
													AND (IM.Branch_ID = @Property_ID OR @Property_ID = -1)
													GROUP BY ID.Item_ID

												)
		, StoreReturnQty	 AS
							  (
									SELECT
									SUM(Quantity) AS StoreReturnQty
								,	RD.Item_ID
								,	SUM(Quantity * Unit_Price) AS TotalStoreReturn
									FROM RECEIPT_DETAIL RD
									INNER JOIN RECEIPT_MASTER (NOLOCK) RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
									INNER JOIN INVENTORY_setup_item_master (NOLOCK) inv ON inv.Item_ID = RD.Item_ID
									LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE (NOLOCK) SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
									LEFT JOIN ISSUE_MASTER (NOLOCK) IM ON IM.Transaction_ID = RM.Issue_Note_Transaction_ID									
									WHERE 1=1
									AND (RM.DocumentTR_ID = 'Store Return')									
									AND (RM.Origin_Type = 'D')
									AND (RM.Is_Active = 1)
									AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
									AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')
									AND (RM.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
									AND CONVERT(DATE,RM.Receipt_Date) BETWEEN CONVERT(DATE, @MonthStartDate) AND CONVERT(DATE, @MOnthendDate)
									GROUP BY RD.Item_ID

							  )
 
    ,GetDetailAllissueance AS (
											 SELECT DISTINCT id.*-- SUM(id.Quantity) Issue_Quantity ,cb.Item_ID, SUM(id.Quantity * id.UnitPrice) AS IN_Total_Price
											 FROM current_Balance cb 
											 INNER JOIN ISSUE_MASTER (NOLOCK) rm ON rm.Transaction_ID  = cb.transaction_ID
											 INNER JOIN ISSUE_DETAIL (NOLOCK) id ON id.Transaction_ID = rm.Transaction_ID and cb.Item_ID=  id.Item_ID
											 WHERE 1=1  
											 AND CONVERT(DATE,rm.Issue_Date) BETWEEN CONVERT(DATE, @MonthStartDate) AND CONVERT(DATE, @MOnthendDate)
											 AND rm.is_active = 1
											 AND rm.Document_ID <> 7
											 AND (rm.Branch_ID = @Property_ID OR @Property_ID = -1)
											 AND (rm.checked_by IS NOT NULL OR rm.checked_by <> '' )
											 AND (cb.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
											  
										   )

                               ,GetAllissueance as (select SUM(Quantity) Issue_Quantity ,Item_ID, SUM(Quantity * UnitPrice) AS IN_Total_Price
											  from GetDetailAllissueance GROUP BY Item_ID)
  


  ,FinalQuery AS(    SELECT				 SBM.Branch_Name As Property
										,swm.Warehouse_Name as Store
										,scm.Category_Name as 'Item Group'
										,inv.Item_ID  'Article ID'
										,inv.Name As 'Item / Article Name'
										,inv.Measurement_Type 'UoM'
										,ISNULL(msdp.Balance_Quantity,0) as Opening_Qty
										,ROUND(ISNULL(msdp.Unit_Price,0),2) as Unit_Price
										
										,ISNULL(PRQ.PurchaseReturnQty,0.00) AS PurchaseReturnQty
										,ISNULL(PRQ.PurchaseReturnTotal,0.00) AS PurchaseReturnTotal

										,ISNULL(rc.Receiving,0.00)  AS Rec_Qty 
										,ISNULL(rc.Re_Total_Price,0.00) AS Re_Total_Price

										,ISNULL(rc.Receiving,0.00) - ISNULL(PRQ.PurchaseReturnQty,0.00) AS Total_Rec_Qty 
										,ISNULL(rc.Re_Total_Price,0.00) - ISNULL(PRQ.PurchaseReturnTotal,0.00) AS Total_Re_Total_Price
										
										,ISNULL(SRQ.StoreReturnQty,0.00) AS StoreReturnQty
										,ISNULL(SRQ.TotalStoreReturn,0.00) AS TotalStoreReturn

										,ISNULL(rm1.Issue_Quantity,0.00) AS Issue_Qty
										,ISNULL(rm1.IN_Total_Price,0.00) AS IN_Total_Price

										,ISNULL(rm1.Issue_Quantity,0.00) - ISNULL(SRQ.StoreReturnQty,0.00) AS Total_Issue_Qty
										,ISNULL(rm1.IN_Total_Price,0.00) - ISNULL(SRQ.TotalStoreReturn,0.00) AS Total_IN_Total_Price
										
										,CASE WHEN inv.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stock_Item
										,SETT.Expenditure_Type_Name AS Exp_Type

								FROM INVENTORY_setup_item_master (NOLOCK) inv 
								LEFT JOIN MONTHLY_STOCK_DETAIL_BY_PROPERTY (NOLOCK) msdp  ON msdp.Item_ID = inv.Item_ID and convert(date,msdp.Balance_Date) between convert(date, @MonthStartDate) AND convert(date, @MOnthendDate) and Property_ID = @Property_ID and msdp.Warehouse_ID = @WareHouse_ID
								FULL OUTER JOIN GetAllReceiving rc	 (NOLOCK)		     ON rc.Item_ID = inv.Item_ID
								FULL OUTER JOIN GetAllissueance rm1	 (NOLOCK)			 ON rm1.Item_ID = ISNULL(inv.Item_ID,ISNULL(inv.item_id,rc.Item_ID))
								LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT	 (NOLOCK)	 ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
								LEFT JOIN SETUP_CATEGORY_MASTER scm			 (NOLOCK)	 ON scm.category_ID = inv.Category_ID
								LEFT JOIN setup_warehouse_master swm		 (NOLOCK)	 ON swm.Warehouse_ID = ISNULL(msdp.Warehouse_ID,rc.warehouse_id)
								INNER JOIN SETUP_BRANCH_MASTER SBM			 (NOLOCK)	 ON SBM.Branch_ID = @Property_ID
								LEFT JOIN GetPurchaseReturnQty PRQ				 ON PRQ.Item_ID = inv.Item_ID
								LEFT JOIN StoreReturnQty SRQ					 ON SRQ.Item_ID = inv.Item_ID
								WHERE 1=1
								AND inv.Name <> ''
								AND inv.Is_Active = 1
								AND (CAST(ISNULL(inv.Is_Store_Item, 0) AS NVARCHAR(25)) = @Stock_Item OR @Stock_Item = '-1')
								AND (scm.Category_ID = @Category_ID OR @Category_ID = '-1')
								AND (inv.Item_ID = @Item_ID OR @Item_ID = '-1')
								AND (swm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
								AND (SETT.Expenditure_Type_ID = @Exp_Type OR @Exp_Type = '-1')
								AND (SBM.Branch_Id = @Property_ID OR @Property_ID = -1) )

 
 
,GetAllData as ( SELECT 
		  Property
		 ,Store
		 ,[Item Group]
		 ,[Article ID]
		 ,[Item / Article Name]
		 ,UoM
		 ,Stock_Item AS 'Stock Item'
		 ,Exp_Type AS 'Exp Type'
		 ,FORMAT(Opening_Qty, 'N3') 'Opening Qty' 
		 ,FORMAT(Opening_Qty * Unit_Price, 'N3') 'Opening Amount'

		 ,FORMAT(PurchaseReturnQty, 'N3') AS 'Purchase Return Qty'
		 ,FORMAT(PurchaseReturnTotal, 'N3') AS 'Purchase Return Amount'
		 
		 ,FORMAT(Rec_Qty, 'N3') AS 'Rec Qty'
		 ,FORMAT(Re_Total_Price, 'N3') AS 'Receiving Amount'
		 
		 ,FORMAT(Total_Rec_Qty, 'N3') AS 'Total Rec Qty'
		 ,FORMAT(Total_Re_Total_Price, 'N3') AS 'Total Receiving Amount'

		 ,FORMAT(StoreReturnQty, 'N3') AS 'Store Return Qty'
		 ,FORMAT(TotalStoreReturn, 'N3') AS 'Store Return Amount'

		 ,FORMAT(Issue_Qty, 'N3') AS 'Issue Qty'
		 ,FORMAT(IN_Total_Price, 'N3') AS 'Issuance Amount'

		 ,FORMAT(Total_Issue_Qty, 'N3') AS 'Total Issue Qty'
		 ,FORMAT(Total_IN_Total_Price, 'N3') AS 'Total Issuance Amount'

		 ,FORMAT((ISNULL(Opening_Qty,0) + ISNULL(Total_Rec_Qty,0)) - ISNULL(Total_Issue_Qty,0), 'N3') AS [BalanceQty]
		--, Round(ISNULL(un.Total_Price,0) / (Case When ISNULL(un.Total_Quantity,0) = 0 Then 1 Else ISNULL(un.Total_Quantity,0)  End) ,2)  as UnitPrice
		 FROM FinalQuery fq
		 WHERE 1=1
		 AND (Opening_Qty > 0 OR Rec_Qty > 0 OR Issue_Qty > 0))

 SELECT Property
       ,Store
	   ,[Item Group]
	   ,[Article ID]
	   ,[Item / Article Name]
	   ,UoM
	   ,[Stock Item]
	   ,[Exp Type]
       ,[Opening Qty]
	   ,[Opening Amount]
	   ,[Purchase Return Qty]
	   ,[Purchase Return Amount]
	   ,[Rec Qty]
	   ,[Receiving Amount]
	   ,[Total Rec Qty]
	   ,[Total Receiving Amount]
	   ,[Store Return Qty]
	   ,[Store Return Amount]
	   ,[Issue Qty]
	   ,[Issuance Amount]
	   ,[Total Issue Qty]
	   ,[Total Issuance Amount]
	   ,[BalanceQty] AS [Balance Qty]
	   ,CAST([Opening Amount] AS MONEY) + CAST([Total Receiving Amount] AS MONEY) - CAST([Total Issuance Amount] AS MONEY) AS [Balance Amount]
	   --, (CONVERT(DECIMAL(18,2),[Opening Total] ) + CONVERT(DECIMAL(18,2),[Receiving Total] )) - CONVERT(DECIMAL(18,2),[Issuance Total] )  [Total Price]
	    --,(CAST([Opening Total]AS DECIMAL(18,2))  + CAST([Receiving Total]AS DECIMAL(18,2)))  - CAST([Issuance Total]AS DECIMAL(18,2)) [Total Price]
		into #GetAllData
	  -- ,(CAST([Balance Qty]AS DECIMAL(18,2)) * (CAST([Opening Total] AS DECIMAL(18,2)) + CAST([Receiving Total] AS DECIMAL(18,2))) - CAST([Issuance Total] AS DECIMAL(18,2))) as [Balance Total]
		 FROM GetAllData
		 ORDER BY Store,[Item Group],[Item / Article Name]
 
	 SELECT *
	 FROM #GetAllData
	 ORDER BY Store,[Item Group],[Item / Article Name]
	 DROP TABLE #GetAllData
END
