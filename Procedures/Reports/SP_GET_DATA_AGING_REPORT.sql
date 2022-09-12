IF OBJECTPROPERTY(OBJECT_ID('SP_GET_DATA_AGING_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_DATA_AGING_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get data for Inventory Aging Report.

ZA = ZUHAIR ALI

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       09-03-2022       ZA			  Created. 

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_DATA_AGING_REPORT]

			@FromDate				DATETIME = NULL
	,       @ToDate					DATETIME
	,		@CategoryId				INT
	,		@startRowIndex			INT
	,		@Property_ID			INT
AS
BEGIN
					DECLARE 
			@StartDate DATETIME
		,	@EndDate AS DATETIME
		,	@BalQuantity AS MONEY
		,	@PageSize INT
		,	@MonthStartDate DATETIME
		,	@MOnthendDate DATETIME
		,	@WareHouse_ID INT = (SELECT WM.Warehouse_ID FROM SETUP_WAREHOUSE_DETAIL WD INNER JOIN setup_warehouse_master WM ON WM.Warehouse_ID = WD.Warehouse_ID WHERE Category_ID = @CategoryId AND WM.Branch_Id = @Property_ID)

			SELECT 
			@PageSize = Page_Size
			FROM SETUP_PAGING_MASTER
			WHERE 
			1 = 1
			AND Form_Id = 338
			
			SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@ToDate,GETDATE())) , 0) 
			SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@ToDate,GETDATE())), 0))) 

			 
			 ;WITH GetInventoryHoldingOpening as (select MIN(Balance_Date) as  balanceDate , Item_ID
																	   from FINANCIAL_YEAR_BALANCE
																	   where Property_ID= @Property_ID
																	   and Warehouse_ID =@WareHouse_ID
																	   and Balance_Quantity <> 0
																	   GROUP  by Item_ID)
								
				,InventoryHoldingDays as (select ISNULL(DATEDIFF(dd, MIN(ISNULL(op.balanceDate,Receipt_Date)), @ToDate),0) AS InventoryHolding ,rdd.Item_ID
														from GetInventoryHoldingOpening op
														FULL OUTER JOIN RECEIPT_DETAIL rdd on rdd.Item_ID = op.Item_ID
														LEFT JOIN RECEIPT_MASTER  rmm on rmm.Receipt_Master_ID = rdd.Receipt_Master_ID
														LEFT JOIN CURRENT_BALANCE cb ON cb.Transaction_ID = rmm.Transaction_ID and cb.Item_ID =  rdd.Item_ID 
														 
														where 1=1
														AND (rmm.Branch_ID = @Property_ID OR @Property_ID = -1)
														AND (rmm.Is_Active = 1)
														--and rdd.Item_ID=  '02-01-01-0020'
														AND (rmm.Checked_By IS NOT NULL OR rmm.Checked_By <> '')
														AND (rmm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
														AND rmm.DocumenttR_id <> 'Store Return'
														GROUP BY rdd.Item_ID	)					                                    
					  ,  GetAllReceiving AS 
											(

												SELECT 
												SUM(rd.Quantity + ISNULL(Tolerance_Quantity,0)) Receiving, cb.Item_ID,
												SUM(((rd.Quantity + ISNULL(rd.Tolerance_Quantity,0)) * rd.Unit_Price)) AS Re_Total_Price 
											 ,  RM.Warehouse_ID
											-- , (			select ISNULL(DATEDIFF(dd, MIN(rmm.Receipt_Date), @ToDate),0) AS InventoryHolding 
											--			   from RECEIPT_MASTER rmm 
											--			inner join RECEIPT_DETAIL rdd on rdd.Receipt_Master_ID = rmm.Receipt_Master_ID --and rdd.Item_ID = rd.Item_ID
											--			where 1=1
											--			AND (rmm.Branch_ID = @Property_ID OR @Property_ID = -1)
											--			AND (rmm.Is_Active = 1)
											--			AND (rmm.Checked_By IS NOT NULL OR rmm.Checked_By <> '')
											--			AND (rmm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
											--			AND rmm.DocumenttR_id <> 'Store Return'

											--)		as InventoryHolding	
											-- ,	MIN(ISNULL(DATEDIFF(dd, RM.Receipt_Date, @ToDate),0)) AS InventoryHolding
												FROM CURRENT_BALANCE cb 
												INNER JOIN RECEIPT_MASTER RM ON RM.Transaction_ID  = cb.transaction_ID
												INNER JOIN RECEIPT_DETAIL rd ON rd.Receipt_Master_ID = rm.Receipt_Master_ID and cb.Item_ID =  rd.Item_ID
												WHERE 1=1  
												AND CONVERT(DATE,RM.Receipt_Date) BETWEEN CONVERT(DATE, @MonthStartDate) AND CONVERT(DATE, @ToDate)
												AND (RM.Branch_ID = @Property_ID OR @Property_ID = -1)
												AND (RM.Is_Active = 1)
												AND (RM.Checked_By IS NOT NULL OR RM.Checked_By <> '')
												AND (cb.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
												AND RM.DocumenttR_id <> 'Store Return'
												GROUP BY cb.Item_ID,rm.warehouse_id,rd.Item_ID)

										   
					  
					  ,GetPurchaseReturnQty AS (
													SELECT
													SUM(ID.Quantity) AS PurchaseReturnQty
												,	ID.Item_ID
												--,	IM.Receipt_Transaction_ID
												,	SUM(ID.Quantity * ID.UnitPrice) AS PurchaseReturnTotal
													FROM ISSUE_DETAIL ID
													INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
													INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = ID.Item_ID
													LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
													INNER JOIN setup_warehouse_master swm ON swm.Warehouse_ID = IM.Warehouse_ID	
													LEFT JOIN RECEIPT_MASTER RM ON RM.Transaction_ID = IM.Receipt_Transaction_ID
													LEFT JOIN RECEIPT_DETAIL RD ON RD.Receipt_Master_ID = RM.Receipt_Master_ID AND RD.Item_ID = ID.Item_ID
													WHERE 1=1
													 AND CONVERT(DATE,IM.Issue_Date) BETWEEN convert(date, @MonthStartDate) AND convert(date, @ToDate)
													AND (IM.Document_ID = 7)
													AND (IM.Is_Active = 1)
													AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
													AND (IM.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
													AND (IM.Branch_ID = @Property_ID OR @Property_ID = -1)
													GROUP BY ID.Item_ID)--, IM.Receipt_Transaction_ID

												
					, StoreReturnQty	 AS
												  (
														SELECT
														SUM(Quantity) AS StoreReturnQty
													,	RD.Item_ID
													,	SUM(Quantity * Unit_Price) AS TotalStoreReturn
														FROM RECEIPT_DETAIL RD
														INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
														INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = RD.Item_ID
														LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
														LEFT JOIN ISSUE_MASTER IM ON IM.Transaction_ID = RM.Issue_Note_Transaction_ID									
														WHERE 1=1
														AND (RM.DocumentTR_ID = 'Store Return')									
														AND (RM.Origin_Type = 'D')
														AND (RM.Is_Active = 1)
														AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
														AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')
														AND (RM.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
														AND CONVERT(DATE,RM.Receipt_Date) BETWEEN convert(date, @MonthStartDate) AND convert(date, @ToDate)
														GROUP BY RD.Item_ID

												  )

					  ,GetDetailAllissueance AS (
												
												SELECT DISTINCT id.*-- SUM(id.Quantity) Issue_Quantity ,cb.Item_ID, SUM(id.Quantity * id.UnitPrice) AS IN_Total_Price
												FROM current_Balance cb 
												INNER JOIN ISSUE_MASTER rm ON rm.Transaction_ID  = cb.transaction_ID
												INNER JOIN ISSUE_DETAIL id ON id.Transaction_ID = rm.Transaction_ID and cb.Item_ID=  id.Item_ID
												WHERE 1=1  
												AND CONVERT(DATE,rm.Issue_Date) Between  convert(date, @MonthStartDate) AND convert(date, @ToDate)
												AND rm.is_active = 1
												AND rm.Document_ID <> 7
												AND (rm.Branch_ID = @Property_ID OR @Property_ID = -1)
												AND (rm.checked_by is not null or rm.checked_by <> '' )

												AND (cb.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
											  
										   )

                       ,GetAllissueance		AS (SELECT SUM(Quantity) Issue_Quantity ,Item_ID, SUM(Quantity * UnitPrice) AS IN_Total_Price
											  FROM GetDetailAllissueance GROUP BY Item_ID)

            ,FinalQuery AS(				 SELECT
										 SBM.Branch_Name As Property
										,swm.Warehouse_Name as Store
										,scm.Category_Name as Item_Group_Category
										,inv.Item_ID  'Article ID'
										,inv.Name As 'Article Name'
										,inv.Measurement_Type
										,ISNULL(msdp.Balance_Quantity,0) as Opening_Qty
										,ISNULL(msdp.Balance_Quantity,0) * ISNULL(msdp.Unit_Price,0) AS OpeningTotal

										,ISNULL(rc.Receiving,0.00) - ISNULL(PRQ.PurchaseReturnQty,0.00) AS Total_Rec_Qty 
										,ISNULL(rc.Re_Total_Price,0.00) - ISNULL(PRQ.PurchaseReturnTotal,0.00) AS Total_Re_Total_Price
										
										,ISNULL(rm1.Issue_Quantity,0.00) - ISNULL(SRQ.StoreReturnQty,0.00) AS Total_Issue_Qty
										,ISNULL(rm1.IN_Total_Price,0.00) - ISNULL(SRQ.TotalStoreReturn,0.00) AS Total_IN_Total_Price

										,CASE WHEN inv.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stock_Item
										,SETT.Expenditure_Type_Name AS Exp_Type
										,f.InventoryHolding
										,(ISNULL(msdp.Balance_Quantity,0) + ISNULL(rc.Receiving,0.00) +  ISNULL(SRQ.StoreReturnQty,0.00)) - (ISNULL(PRQ.PurchaseReturnQty,0.00) + ISNULL(rm1.Issue_Quantity,0.00)) AS AvailableBalance
										,(ISNULL(msdp.Balance_Quantity,0) * (ISNULL(msdp.Unit_Price,0)) + ISNULL(rc.Re_Total_Price,0.00) + ISNULL(SRQ.TotalStoreReturn,0.00)) - (ISNULL(PRQ.PurchaseReturnTotal,0.00) + ISNULL(rm1.IN_Total_Price,0.00)) AS AvailableBalanceAmount


										FROM INVENTORY_setup_item_master inv 
										LEFT JOIN MONTHLY_STOCK_DETAIL_BY_PROPERTY msdp  ON msdp.Item_ID = inv.Item_ID	AND  CONVERT(DATE,msdp.Balance_Date)  
																														BETWEEN CONVERT(DATE, @MonthStartDate) AND CONVERT(DATE, @MOnthendDate) 
																														AND Property_ID = @Property_ID 																													
																														AND (msdp.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
																												
										FULL OUTER JOIN GetAllReceiving rc			     ON rc.Item_ID = inv.Item_ID
										FULL OUTER JOIN GetAllissueance rm1				 ON rm1.Item_ID = ISNULL(inv.Item_ID,ISNULL(inv.item_id,rc.Item_ID))
										LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT		 ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
										LEFT JOIN SETUP_CATEGORY_MASTER scm				 ON scm.category_ID = inv.Category_ID
										LEFT JOIN SETUP_CATEGORY_MASTER MG				 ON MG.Category_ID = SCM.Root_Category_ID
										LEFT JOIN SETUP_CATEGORY_MASTER OG				 ON OG.Category_ID = MG.Root_Category_ID
										LEFT JOIN setup_warehouse_master swm			 ON swm.Warehouse_ID = ISNULL(msdp.Warehouse_ID,rc.warehouse_id)
										INNER JOIN SETUP_BRANCH_MASTER SBM				 ON SBM.Branch_ID = @Property_ID
										LEFT JOIN GetPurchaseReturnQty PRQ				 ON PRQ.Item_ID = inv.Item_ID
										LEFT JOIN StoreReturnQty SRQ					 ON SRQ.Item_ID = inv.Item_ID
										LEFT JOIN InventoryHoldingDays f on f.Item_ID = inv.Item_ID
										WHERE 1=1
										AND inv.Name <> ''
										AND inv.Is_Active = 1
										AND (OG.Category_ID = @CategoryId OR @CategoryId = '-1')
										AND (swm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
										AND (SBM.Branch_Id = @Property_ID OR @Property_ID = -1))
																				                 
				,AvailableBalanceData AS 
				(
					SELECT 
					  Property
					 ,Item_Group_Category
					 ,[Article ID]
					 ,[Article Name]
					 ,AvailableBalance
					 ,AvailableBalanceAmount
					 ,ISNULL(AvailableBalanceAmount,0.00) / ISNULL(AvailableBalance,0.00) AS PerUnitCost
					 ,InventoryHolding
					 FROM FinalQuery 

					 WHERE 1 = 1  

					AND (AvailableBalance > 0)

				)

				,GetData as(select COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize FROM AvailableBalanceData )

					SELECT 

					  Property
					 ,Item_Group_Category
					 ,[Article ID]
					 ,[Article Name]					 

					 ,CAST(AvailableBalance AS DECIMAL(18,2)) AS Avail_Balance
					 ,CAST(AvailableBalanceAmount AS DECIMAL(18,2)) AS Avail_Balance_Amount
					 ,CAST(PerUnitCost AS DECIMAL(18,2)) AS PerUnitCost
					 ,ISNULL(InventoryHolding,0) AS Inv_Holding

					 ,CASE WHEN InventoryHolding < 30 THEN CAST((AvailableBalance) AS VARCHAR) ELSE '' END AS LessThirty
					 ,CASE WHEN InventoryHolding < 30 THEN CAST(CAST((AvailableBalance) * PerUnitCost AS DECIMAL(18,2)) AS VARCHAR) ELSE '' END AS LessThirtyAmount

					 ,CASE WHEN InventoryHolding BETWEEN 30 AND 60 THEN CAST((AvailableBalance) AS VARCHAR) ELSE '' END AS ThirtySixty
					 ,CASE WHEN InventoryHolding BETWEEN 30 AND 60 THEN CAST(CAST((AvailableBalance) * PerUnitCost AS DECIMAL(18,2)) AS VARCHAR) ELSE '' END AS ThirtySixtyAmount

					 ,CASE WHEN InventoryHolding BETWEEN 61 AND 90 THEN CAST((AvailableBalance) AS VARCHAR) ELSE '' END AS SixtyNinty
					 ,CASE WHEN InventoryHolding BETWEEN 61 AND 90 THEN CAST(CAST((AvailableBalance) * PerUnitCost AS DECIMAL(18,2)) AS VARCHAR) ELSE '' END AS SixtyNintyAmount

					 ,CASE WHEN InventoryHolding BETWEEN 91 AND 120 THEN CAST((AvailableBalance) AS VARCHAR) ELSE '' END AS Ninty1Twenty
					 ,CASE WHEN InventoryHolding BETWEEN 91 AND 120 THEN CAST(CAST((AvailableBalance) * PerUnitCost AS DECIMAL(18,2)) AS VARCHAR) ELSE '' END AS Ninty1TwentyAmount

					 ,CASE WHEN InventoryHolding BETWEEN 121 AND 180 THEN CAST((AvailableBalance) AS VARCHAR) ELSE '' END AS OneTwenty1Eighty
					 ,CASE WHEN InventoryHolding BETWEEN 121 AND 180 THEN CAST(CAST((AvailableBalance) * PerUnitCost AS DECIMAL(18,2)) AS VARCHAR) ELSE '' END AS OneTwenty1EightyAmount

					 ,CASE WHEN InventoryHolding BETWEEN 181 AND 360 THEN CAST((AvailableBalance) AS VARCHAR) ELSE '' END AS OneEighty3Sixty
					 ,CASE WHEN InventoryHolding BETWEEN 181 AND 360 THEN CAST(CAST((AvailableBalance) * PerUnitCost AS DECIMAL(18,2)) AS VARCHAR) ELSE '' END AS OneEighty3SixtyAmount

					 ,CASE WHEN InventoryHolding BETWEEN 361 AND 729 THEN CAST((AvailableBalance) AS VARCHAR) ELSE '' END AS GreaterYear
					 ,CASE WHEN InventoryHolding BETWEEN 361 AND 729 THEN CAST(CAST((AvailableBalance) * PerUnitCost AS DECIMAL(18,2)) AS VARCHAR) ELSE '' END AS GreaterYearAmount

					 ,CASE WHEN InventoryHolding > 730 THEN CAST((AvailableBalance) AS VARCHAR) ELSE '' END AS Greater2Year
					 ,CASE WHEN InventoryHolding > 730 THEN CAST(CAST((AvailableBalance) * PerUnitCost AS DECIMAL(18,2)) AS VARCHAR) ELSE '' END AS Greater2YearAmount

					 ,GetData.Count
					 ,GetData.PageSize

					 FROM AvailableBalanceData 
					 dd CROSS JOIN GetData
					 WHERE 1 = 1  

					 AND (AvailableBalance > 0)
					 GROUP BY Property, Item_Group_Category, [Article ID], [Article Name], Count, PageSize, PerUnitCost, InventoryHolding, AvailableBalance, AvailableBalanceAmount
					 ORDER BY Item_Group_Category,dd.[Article Name] OFFSET @startRowIndex ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);
END