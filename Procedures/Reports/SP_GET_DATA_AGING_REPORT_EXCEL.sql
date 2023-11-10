IF OBJECTPROPERTY(OBJECT_ID('SP_GET_DATA_AGING_REPORT_EXCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_DATA_AGING_REPORT_EXCEL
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

Create PROCEDURE [dbo].[SP_GET_DATA_AGING_REPORT_EXCEL]

			@FromDate				DATETIME = NULL
	,       @ToDate					DATETIME
	,		@CategoryId				INT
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

			SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@ToDate,GETDATE())) , 0) 
			SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@ToDate,GETDATE())), 0))) 

			 
			 Declare @ReceivingValues  Table  (
						iSno						int identity(1,1)
					  ,	i30DaysReceivingQty			Decimal(18,2)
					  ,	i60DaysReceivingQty			Decimal(18,2)
					  ,	i90DaysReceivingQty			Decimal(18,2)
					  ,	i120DaysReceivingQty		Decimal(18,2)
					  ,	i180DaysReceivingQty		Decimal(18,2)
					  ,	i360DaysReceivingQty		Decimal(18,2)
					  ,	i729DaysReceivingQty		Decimal(18,2)
					  ,	i2YearDaysReceivingQty		Decimal(18,2) 
					  , iItemID						NVarchar(255)
			 )			  
			 
			 ;with GetAll30Days as (select  Sum(rd.quantity) as quantity,rd.Item_ID ,30 InventoryHoldingDays  
											from RECEIPT_MASTER rm
											inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
											INNER JOIN CURRENT_BALANCE cb ON cb.Transaction_ID = rm.Transaction_ID and cb.Item_ID =  rd.Item_ID 
											where 1=1
											AND (ISNULL(rm.Branch_ID,rm.Branch_ID) = @Property_ID OR @Property_ID = -1)
											AND (ISNULL(rm.Is_Active,-1) = 1)
														
											AND (ISNULL(rm.Checked_By,-1) IS NOT NULL OR ISNULL(rm.Checked_By,-1) <> '')
											AND  (rm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1') 
											 
											and convert(date,rm.Receipt_Date) between Convert(Date,DATEADD(day, -30,@ToDate)) and convert(Date,@ToDate)
											and rm.Is_Active = 1 and rm.DocumenttR_id <> 'Store Return' Group by rd.Item_ID)


				,GetAll31to60Days as (select  Sum(rd.quantity) as quantity,rd.Item_ID  , 60  InventoryHoldingDays
											from RECEIPT_MASTER rm
											inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
											INNER JOIN CURRENT_BALANCE cb ON cb.Transaction_ID = rm.Transaction_ID and cb.Item_ID =  rd.Item_ID 
											where 1=1
											AND (ISNULL(rm.Branch_ID,rm.Branch_ID) = @Property_ID OR @Property_ID = -1)
											AND (ISNULL(rm.Is_Active,-1) = 1)
											 
											AND (ISNULL(rm.Checked_By,-1) IS NOT NULL OR ISNULL(rm.Checked_By,-1) <> '')
											AND  (rm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
											and convert(date,rm.Receipt_Date) between Convert(Date,DATEADD(day, -60, convert(date,@ToDate))) and Convert(Date,DATEADD(day, -31, convert(date,@ToDate))) -- for last 31 to 60 days

											and rm.Is_Active = 1 and rm.DocumenttR_id <> 'Store Return' Group by rd.Item_ID)

				,GetAll61to90Days as (select  Sum(rd.quantity) as quantity,rd.Item_ID , 90  InventoryHoldingDays   
															from RECEIPT_MASTER rm
															inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
															INNER JOIN CURRENT_BALANCE cb ON cb.Transaction_ID = rm.Transaction_ID and cb.Item_ID =  rd.Item_ID 
															where 1=1
															AND (ISNULL(rm.Branch_ID,rm.Branch_ID) = @Property_ID OR @Property_ID = -1)
															AND (ISNULL(rm.Is_Active,-1) = 1)
														 
															AND (ISNULL(rm.Checked_By,-1) IS NOT NULL OR ISNULL(rm.Checked_By,-1) <> '')
															AND  (rm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
															and convert(date,rm.Receipt_Date) between Convert(Date,DATEADD(day, -90, convert(date,@ToDate))) and Convert(Date,DATEADD(day, -61, convert(date,@ToDate))) -- for last 61 to 90 days
															and rm.Is_Active = 1 and rm.DocumenttR_id <> 'Store Return' Group by rd.Item_ID)


				,GetAll91to120Days as (select  Sum(rd.quantity) as quantity,rd.Item_ID ,  120  InventoryHoldingDays 
															from RECEIPT_MASTER rm
															inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
															INNER JOIN CURRENT_BALANCE cb ON cb.Transaction_ID = rm.Transaction_ID and cb.Item_ID =  rd.Item_ID 
															where 1=1
															AND (ISNULL(rm.Branch_ID,rm.Branch_ID) = @Property_ID OR @Property_ID = -1)
															AND (ISNULL(rm.Is_Active,-1) = 1)
														 
															AND (ISNULL(rm.Checked_By,-1) IS NOT NULL OR ISNULL(rm.Checked_By,-1) <> '')
															AND  (rm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1') 
															and convert(date,rm.Receipt_Date) between Convert(Date,DATEADD(day, -120, convert(date,@ToDate))) and Convert(Date,DATEADD(day, -91, convert(date,@ToDate))) -- for last 91 to 120 days
															and rm.Is_Active = 1 and rm.DocumenttR_id <> 'Store Return' Group by rd.Item_ID)

					,GetAll121to180Days as (select  Sum(rd.quantity) as quantity,rd.Item_ID ,180  InventoryHoldingDays 
															from RECEIPT_MASTER rm
															inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
															INNER JOIN CURRENT_BALANCE cb ON cb.Transaction_ID = rm.Transaction_ID and cb.Item_ID =  rd.Item_ID 
															where 1=1
															AND (ISNULL(rm.Branch_ID,rm.Branch_ID) = @Property_ID OR @Property_ID = -1)
															AND (ISNULL(rm.Is_Active,-1) = 1)
														
															AND (ISNULL(rm.Checked_By,-1) IS NOT NULL OR ISNULL(rm.Checked_By,-1) <> '')
															AND  (rm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1') 
															and convert(date,rm.Receipt_Date) between Convert(Date,DATEADD(day, -180, convert(date,@ToDate))) and Convert(Date,DATEADD(day, -121, convert(date,@ToDate))) -- for last 121 to 180 days
															and rm.Is_Active = 1 and rm.DocumenttR_id <> 'Store Return' Group by rd.Item_ID)
						,GetAll181to360Days as (select  Sum(rd.quantity) as quantity,rd.Item_ID   ,360 InventoryHoldingDays 
															from RECEIPT_MASTER rm
															inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
															INNER JOIN CURRENT_BALANCE cb ON cb.Transaction_ID = rm.Transaction_ID and cb.Item_ID =  rd.Item_ID 
															where 1=1
															AND (ISNULL(rm.Branch_ID,rm.Branch_ID) = @Property_ID OR @Property_ID = -1)
															AND (ISNULL(rm.Is_Active,-1) = 1)
														
															AND (ISNULL(rm.Checked_By,-1) IS NOT NULL OR ISNULL(rm.Checked_By,-1) <> '')
															AND  (rm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
															and convert(date,rm.Receipt_Date) between  Convert(Date,DATEADD(day, -360, convert(date,@ToDate))) and Convert(Date,DATEADD(day, -181, convert(date,@ToDate))) -- for last 181 to 360 days
															and rm.Is_Active = 1 and rm.DocumenttR_id <> 'Store Return' Group by rd.Item_ID)

						,GetAll361to729Days as (select  Sum(rd.quantity) as quantity,rd.Item_ID    , 729 InventoryHoldingDays
															from RECEIPT_MASTER rm
															inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
															INNER JOIN CURRENT_BALANCE cb ON cb.Transaction_ID = rm.Transaction_ID and cb.Item_ID =  rd.Item_ID 
															where 1=1
															AND (ISNULL(rm.Branch_ID,rm.Branch_ID) = @Property_ID OR @Property_ID = -1)
															AND (ISNULL(rm.Is_Active,-1) = 1)
														
															AND (ISNULL(rm.Checked_By,-1) IS NOT NULL OR ISNULL(rm.Checked_By,-1) <> '')
															AND  (rm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1') 
															and convert(date,rm.Receipt_Date) between Convert(Date,DATEADD(day, -729, convert(date,@ToDate))) and Convert(Date,DATEADD(day, -361, convert(date,@ToDate))) -- for last 181 to 360 days
															and rm.Is_Active = 1 and rm.DocumenttR_id <> 'Store Return' Group by rd.Item_ID)

					,GetAllgreatorthen2years as (select  Sum(rd.quantity) as quantity,rd.Item_ID ,   2000 InventoryHoldingDays
															from RECEIPT_MASTER rm
															inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
															INNER JOIN CURRENT_BALANCE cb ON cb.Transaction_ID = rm.Transaction_ID and cb.Item_ID =  rd.Item_ID 
															where 1=1
															AND (ISNULL(rm.Branch_ID,rm.Branch_ID) = @Property_ID OR @Property_ID = -1)
															AND (ISNULL(rm.Is_Active,-1) = 1)
														
															AND (ISNULL(rm.Checked_By,-1) IS NOT NULL OR ISNULL(rm.Checked_By,-1) <> '')
															AND  (rm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
															and convert(date,rm.Receipt_Date) between Convert(Date,DATEADD(day, -10000, convert(date,@ToDate))) and Convert(Date,DATEADD(day, -730, convert(date,@ToDate))) -- for last 181 to 360 daysr
															and rm.Is_Active = 1 and rm.DocumenttR_id <> 'Store Return' Group by rd.Item_ID)

					          

								 INsert into @ReceivingValues(iItemID
															,i30DaysReceivingQty
															,i60DaysReceivingQty
															,i90DaysReceivingQty
															,i120DaysReceivingQty
															,i180DaysReceivingQty
															,i360DaysReceivingQty
															,i729DaysReceivingQty
															,i2YearDaysReceivingQty
														 
															)
													select inv.Item_ID  
													 
													,ISNULL(a.quantity,0) 
													,ISNULL(b.quantity ,0) 
													,ISNULL(c.quantity,0) 
													,ISNULL(d.quantity,0) 
													,ISNULL(e.quantity,0) 
													,ISNULL(f.quantity,0) 
													,ISNULL(g.quantity,0) 
													,ISNULL(h.quantity,0) 
													 
													from INVENTORY_setup_item_master inv
													LEFT JOIN GetAll30Days a on a.Item_ID = inv.Item_ID
													LEFT JOIN GetAll31to60Days b on b.Item_ID = inv.Item_ID
													LEFT JOIN GetAll61to90Days c on c.Item_ID = inv.Item_ID 
													LEFT JOIN GetAll91to120Days d on d.Item_ID = inv.Item_ID
													LEFT JOIN GetAll121to180Days e on e.Item_ID = inv.Item_ID
													LEFT JOIN GetAll181to360Days f on f.Item_ID = inv.Item_ID
													LEFT JOIN GetAll361to729Days g on g.Item_ID = inv.Item_ID
													LEFT JOIN GetAllgreatorthen2years h on h.Item_ID = inv.Item_ID 
													 
					  ;WITH GetAllReceiving AS 
											(

												SELECT 
												SUM(rd.Quantity + ISNULL(Tolerance_Quantity,0)) Receiving, cb.Item_ID,
												SUM(((rd.Quantity + ISNULL(rd.Tolerance_Quantity,0)) * rd.Unit_Price)) AS Re_Total_Price 
											 ,  RM.Warehouse_ID
										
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
													GROUP BY ID.Item_ID) 

												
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
												
												SELECT DISTINCT id.* 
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
										,ISNULL(msdp.Balance_Quantity,0.00) as Opening_Qty
										,ISNULL(msdp.Balance_Quantity,0.00) * ISNULL(msdp.Unit_Price,0.00) AS OpeningTotal

										,ISNULL(rc.Receiving,0.00) - ISNULL(PRQ.PurchaseReturnQty,0.00) AS Total_Rec_Qty 
										,ISNULL(rc.Re_Total_Price,0.00) - ISNULL(PRQ.PurchaseReturnTotal,0.00) AS Total_Re_Total_Price
										
										,ISNULL(rm1.Issue_Quantity,0.00) - ISNULL(SRQ.StoreReturnQty,0.00) AS Total_Issue_Qty
										,ISNULL(rm1.IN_Total_Price,0.00) - ISNULL(SRQ.TotalStoreReturn,0.00) AS Total_IN_Total_Price

										,CASE WHEN inv.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stock_Item
										,SETT.Expenditure_Type_Name AS Exp_Type
										,10 as InventoryHolding
										,(ISNULL(msdp.Balance_Quantity,0) + ISNULL(rc.Receiving,0.00) +  ISNULL(SRQ.StoreReturnQty,0.00)) - (ISNULL(PRQ.PurchaseReturnQty,0.00) + ISNULL(rm1.Issue_Quantity,0.00)) AS AvailableBalance
										,(ISNULL(msdp.Balance_Quantity,0) * (ISNULL(msdp.Unit_Price,0)) + ISNULL(rc.Re_Total_Price,0.00) + ISNULL(SRQ.TotalStoreReturn,0.00)) - (ISNULL(PRQ.PurchaseReturnTotal,0.00) + ISNULL(rm1.IN_Total_Price,0.00)) AS AvailableBalanceAmount
										,swm.Warehouse_ID 
										,SBM.Branch_ID Property_ID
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
										WHERE 1=1
										AND inv.Name <> ''
										AND inv.Is_Active = 1
										AND (OG.Category_ID = @CategoryId OR @CategoryId = '-1')
										AND (swm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
										AND (SBM.Branch_Id = @Property_ID OR @Property_ID = -1)
						)
																				                 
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
					 ,Property_ID
					 ,Warehouse_ID
					 FROM FinalQuery  
					 WHERE 1 = 1   
					AND (AvailableBalance > 0) 
				) 							   
     				  
	, FinalResult as (SELECT 

					  Property
					 ,Item_Group_Category AS [Item Group Category]
					 ,[Article ID]
					 ,[Article Name]
					 ,CAST(AvailableBalance AS DECIMAL(18,2)) AS [Closing (SOH) Quantity]
					 ,CAST(AvailableBalanceAmount AS DECIMAL(18,2)) AS [Closing (SOH) Total Value]
					 ,CAST(PerUnitCost AS DECIMAL(18,2)) AS [Per Unit Cost]
					 
					,CASE WHEN AvailableBalance BETWEEN 0.01 AND ff.[i30DaysReceivingQty] 
					         THEN AvailableBalance 
							 ELSE  ISNULL(ff.[i30DaysReceivingQty],0)
					  END  AS [<30] -- for less then 30
					 
					,CASE WHEN (AvailableBalance - ff.[i30DaysReceivingQty]) <= 0 THEN 0 
					      WHEN (AvailableBalance - ff.[i30DaysReceivingQty]) > 0 AND (AvailableBalance - ff.[i30DaysReceivingQty]) BETWEEN 0 AND FF.[i60DaysReceivingQty]
						       THEN (AvailableBalance - ff.[i30DaysReceivingQty])
						  ELSE FF.[i60DaysReceivingQty] END AS [30-60]
					
							 ELSE  ISNULL(ff.[i30DaysReceivingQty],0)
					  END  AS [<30] -- for less then 30
					 
					,CASE WHEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty]) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty])) BETWEEN 0 AND FF.[i90DaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty]))
						  ELSE FF.[i90DaysReceivingQty] END AS [60-90] 
					
					,CASE WHEN (AvailableBalance - (ISNULL(ff.[i30DaysReceivingQty],0) + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty])) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty])) BETWEEN 0 AND FF.[i120DaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]))
						  ELSE FF.[i120DaysReceivingQty] END AS [90-120]
					
				    ,CASE WHEN (AvailableBalance - (ISNULL(ff.[i30DaysReceivingQty],0) + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] +ff.[i120DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty])) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty])) BETWEEN 0 AND FF.[i180DaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] + ff.[i120DaysReceivingQty]))
						  ELSE FF.[i180DaysReceivingQty] END AS [120-180]
					
					 ,CASE WHEN (AvailableBalance - (ISNULL(ff.[i30DaysReceivingQty],0) + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty]) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty]+ ff.[i180DaysReceivingQty])) BETWEEN 0 AND FF.[i360DaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] + ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty]))
						  ELSE FF.[i360DaysReceivingQty] END AS [180-360]
					
					,CASE WHEN (AvailableBalance - (ISNULL(ff.[i30DaysReceivingQty],0) + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty]) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty]+ ff.[i180DaysReceivingQty]+ ff.[i360DaysReceivingQty])) BETWEEN 0 AND FF.[i729DaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] + ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty]))
						  ELSE FF.[i729DaysReceivingQty] END AS [>1 Year]
				
					 ,CASE WHEN (AvailableBalance - (ISNULL(ff.[i30DaysReceivingQty],0) + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty] + FF.[i729DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty] + FF.[i729DaysReceivingQty]) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty]+ ff.[i180DaysReceivingQty]+ ff.[i360DaysReceivingQty] + FF.[i729DaysReceivingQty])) BETWEEN 0 AND FF.[i2YearDaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] + ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty] + FF.[i729DaysReceivingQty]))
						  ELSE FF.[i2YearDaysReceivingQty] END AS [>2 Year] 
					  
					 FROM AvailableBalanceData aa
					 LEFT JOIN @ReceivingValues ff on ff.iItemID = aa.[Article ID]
					 
					,CASE WHEN (AvailableBalance - (ISNULL(ff.[i30DaysReceivingQty],0) + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty])) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty])) BETWEEN 0 AND FF.[i120DaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]))
						  ELSE FF.[i120DaysReceivingQty] END AS [90-120]
					

 
				    ,CASE WHEN (AvailableBalance - (ISNULL(ff.[i30DaysReceivingQty],0) + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] +ff.[i120DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty])) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty])) BETWEEN 0 AND FF.[i180DaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] + ff.[i120DaysReceivingQty]))
						  ELSE FF.[i180DaysReceivingQty] END AS [120-180]
					
			 
					 
					 ,CASE WHEN (AvailableBalance - (ISNULL(ff.[i30DaysReceivingQty],0) + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty]) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty]+ ff.[i180DaysReceivingQty])) BETWEEN 0 AND FF.[i360DaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] + ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty]))
						  ELSE FF.[i360DaysReceivingQty] END AS [180-360]
					

					,CASE WHEN (AvailableBalance - (ISNULL(ff.[i30DaysReceivingQty],0) + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty]) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty]+ ff.[i180DaysReceivingQty]+ ff.[i360DaysReceivingQty])) BETWEEN 0 AND FF.[i729DaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] + ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty]))
						  ELSE FF.[i729DaysReceivingQty] END AS [>1 Year]
				

					 ,CASE WHEN (AvailableBalance - (ISNULL(ff.[i30DaysReceivingQty],0) + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty] + FF.[i729DaysReceivingQty])) <= 0 THEN 0 
					      WHEN (AvailableBalance - ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty] + FF.[i729DaysReceivingQty]) > 0 AND (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty]  +ff.[i120DaysReceivingQty]+ ff.[i180DaysReceivingQty]+ ff.[i360DaysReceivingQty] + FF.[i729DaysReceivingQty])) BETWEEN 0 AND FF.[i2YearDaysReceivingQty]
						       THEN (AvailableBalance - (ff.[i30DaysReceivingQty] + FF.[i60DaysReceivingQty] + ff.[i90DaysReceivingQty] + ff.[i120DaysReceivingQty] + ff.[i180DaysReceivingQty] + ff.[i360DaysReceivingQty] + FF.[i729DaysReceivingQty]))
						  ELSE FF.[i2YearDaysReceivingQty] END AS [>2 Year] 
					  
					 FROM AvailableBalanceData aa
					 LEFT JOIN @ReceivingValues ff on ff.iItemID = aa.[Article ID]
					 
					 WHERE 1 = 1   
					 AND (AvailableBalance > 0) 
					 )

				,Result as (	 select Property
								 ,[Item Group Category]
								 ,[Article ID]
								 ,[Article Name]
								 ,[Closing (SOH) Quantity]
								 ,[Closing (SOH) Total Value]
								 ,[Per Unit Cost]
								 ,[<30]
							 ,Convert(decimal(18,2) , [<30] * [Per Unit Cost] ) as  [<30 Total Value]
							 ,[30-60]
							 ,Convert(decimal(18,2) , [30-60] * [Per Unit Cost] ) as  [30-60 Total Value]
							 ,[60-90] 
							 ,Convert(decimal(18,2) ,[60-90]  * [Per Unit Cost] ) as  [60-90 Total Value]
							 ,[90-120]
							 ,Convert(decimal(18,2) , [90-120] * [Per Unit Cost] ) as  [90-120 Total Value]
							 ,[120-180]
							 ,Convert(decimal(18,2) , [120-180] * [Per Unit Cost] ) as  [120-180 Total Value]
							 ,[180-360]
							 ,Convert(decimal(18,2) , [180-360] * [Per Unit Cost] ) as  [180-360 Total Value]
							 ,[>1 Year]
							 ,Convert(decimal(18,2) , [>1 Year] * [Per Unit Cost] ) as  [>1 Year Total Value]

						 ,CASE WHEN ([>2 Year] = 0 and [<30] = 0 and [30-60] = 0 and [60-90]  = 0 and [90-120] = 0  and [120-180] = 0 and [180-360] = 0 and [>1 Year] = 0)  
						  THEN ISNULL([Closing (SOH) Quantity],0) 
						  WHEN ([<30] + [30-60] + [60-90]  + [90-120] + [120-180] + [180-360] + [>1 Year] = [Closing (SOH) Quantity]) THEN 0
						  WHEN ISNULL([Closing (SOH) Quantity],0)  > ([<30] + [30-60] + [60-90]  + [90-120] + [120-180] + [180-360] + [>1 Year] + [>2 Year]) THEN [>2 Year] + (ISNULL([Closing (SOH) Quantity],0) - ([<30] + [30-60] + [60-90]  + [90-120] + [120-180] + [180-360] + [>1 Year] + [>2 Year]))
						  ELSE [>2 Year]
						  end [>2 Year] 

					 from FinalResult fr)
				 

					select *,[>2 Year] * [Per Unit Cost]as [>2 Year Total Value]
					from Result 
					ORDER BY [Item Group Category],[Article Name]
  

					  
END