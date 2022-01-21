IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_EXCEL_INVENTORY_ITEM_REORDER_LEVEL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_EXCEL_INVENTORY_ITEM_REORDER_LEVEL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Inventory Item Reorder Level Report Excel Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       02-12-2019       MO			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_REPORT_EXCEL_INVENTORY_ITEM_REORDER_LEVEL_DATA]
		@CategoryId		BIGINT,
		@PropertyID		BIGINT,
		@Warehouse		BIGINT,
		@Date			DATETIME,
		@ShowMinStock	BIT,
		@ShowMaxStock	BIT
AS

BEGIN

DECLARE 
		@PrevoiusMonthDate		DATE,
		@PrevoiusYearDate		DATE,
		@StartDate				DATETIME, 
		@EndDate				AS DATETIME,
		@MonthStartDate			DATETIME,
		@MonthEndDate			DATETIME

		SELECT @PrevoiusMonthDate = DATEADD(mm, -1, CONVERT(DATE, @Date))

		SELECT @PrevoiusYearDate = DATEADD(yy, -1, CONVERT(DATE, @Date))

		SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, @Date) , 0) 
		SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, @Date), 0)))

		SELECT @EndDate=End_Date, @StartDate = Start_Date FROM Setup_Financial_Year_Master
		WHERE CONVERT(DATE,@Date) BETWEEN Start_Date AND End_Date

		;With GetCategoryData AS(	 SELECT Category_ID
									 FROM SETUP_CATEGORY_MASTER
									 WHERE 1=1
									 AND category_ID IN	(SELECT Category_ID
														 FROM SETUP_CATEGORY_MASTER
														 WHERE 1=1
														 AND Root_Category_ID IN (	SELECT Category_ID
																					FROM SETUP_CATEGORY_MASTER
																					WHERE Root_Category_ID IN (

																						SELECT Category_ID
																						FROM SETUP_CATEGORY_MASTER
																						WHERE 1=1
																						AND (Category_ID =  @CategoryID OR @CategoryID = 0)) )
																						
																						UNION ALL
																						
																						SELECT Category_ID
																						FROM SETUP_CATEGORY_MASTER
																						WHERE Root_Category_ID  in (

																						SELECT Category_ID
																						FROM SETUP_CATEGORY_MASTER
																						WHERE 1=1
																						AND (Category_ID =  @CategoryID OR @CategoryID = 0))  
																						
																						UNION ALL 
																						
																						SELECT Category_ID
																						FROM SETUP_CATEGORY_MASTER
																						WHERE (Category_ID =  @CategoryID OR @CategoryID = 0)))

				,GetItemIDS AS (
								SELECT
								Item_ID
								FROM
								SETUP_ITEM_STOCK_LEVEL_MASTER SLM
								INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = SLM.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = IG.Root_Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER OG ON OG.Category_ID = MG.Root_Category_ID
								INNER JOIN SETUP_WAREHOUSE_DETAIL WD ON WD.Category_ID = OG.Category_ID
								INNER JOIN setup_warehouse_master WM ON WM.Warehouse_ID = WD.Warehouse_ID AND WM.Warehouse_ID = @Warehouse
								WHERE 1 = 1
								      AND SLM.Is_Active = 1
									  AND WM.Warehouse_ID = @Warehouse
									  AND Property_ID = @PropertyID
									  --AND (Minimum_Level > 0.00 OR Maximum_Level > 0.00 OR Reorder_Level > 0.00)
									  AND SLM.Category_ID IN (SELECT Category_ID FROM GetCategoryData)
								)

				,GetReceiptQuantity as (select  SUM(CB.Receive_Quantity) as Receive_Quantity,cb.Item_ID, cb.Property_ID
										 from  CURRENT_BALANCE CB 
										INNER JOIN RECEIPT_MASTER rm ON rm.Transaction_ID = CB.Transaction_ID	 
										WHERE 1=1
										and Branch_ID  = @PropertyID
										AND RM.Warehouse_ID = @Warehouse
										AND CB.Warehouse_ID = @Warehouse
										AND CB.Property_ID = @PropertyID
										AND (rm.Checked_By is not null AND rm.Checked_By <> '') 
										and rm.Is_Active= 1
										AND CONVERT(DATE ,rm.Receipt_Date) BETWEEN CONVERT(DATE ,@StartDate) AND CONVERT(DATE ,@EndDate)
									    AND CB.Item_ID IN
																		(
																			SELECT Item_ID FROM GetItemIDS
																		)
						
						               AND CB.Issue_Quantity = 0 GROUP BY cb.Item_ID, cb.Property_ID)

				--For On order
				,GetOnOrder AS (SELECT  (SUM(POID.Quantity) - rd.Receive_Quantity) On_Order, POID.Item_ID 
				                 FROM PURCHASE_ORDER_MASTER POM
								INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID
							    LEFT JOIN GetReceiptQuantity rd ON rd.Item_ID = poid.Item_ID AND RD.Property_ID = @PropertyID
				                WHERE 1 = 1
								 AND POM.Status_ID <> 3
								 AND POM.Branch_ID = @PropertyID  
								 and ISNULL(pom.Is_Closed,0) = 0
								 AND POID.Item_ID IN
																		(
																			SELECT Item_ID FROM GetItemIDS
																		)
								GROUP BY POID.Item_ID,rd.Receive_Quantity
								)
				,ThirtyDays AS (

										SELECT DISTINCT
										ID.Item_ID
									,	SUM(ISNULL(ID.Quantity,0)) AS Issue_Quantity
									,	IMS.Warehouse_ID
									FROM ISSUE_DETAIL ID
									INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID and ims.Document_ID = 3  
									WHERE 1=1
									AND CONVERT(DATE,IMS.Issue_Date) BETWEEN CONVERT(DATE, @PrevoiusMonthDate) AND CONVERT(DATE,@Date)
									AND IMS.Is_Active = 1
									AND IMS.Branch_ID = @PropertyID 
									AND IMS.Warehouse_ID = @Warehouse
									AND (IMS.Checked_By IS NOT NULL AND IMS.Checked_By <> '')
									AND ID.Item_ID IN
																		(
																			SELECT Item_ID FROM GetItemIDS
																		)
									GROUP BY ID.Item_ID, IMS.Warehouse_ID
				)

				,ThreeSixtyFiveDays AS (

										SELECT DISTINCT
										ID.Item_ID
									,	SUM(ISNULL(ID.Quantity,0)) AS Issue_Quantity
									,	IMS.Warehouse_ID
										FROM ISSUE_DETAIL ID
										INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID and ims.Document_ID = 3 
										WHERE 1=1
										AND CONVERT(DATE,IMS.Make_Date) BETWEEN CONVERT(DATE, @PrevoiusYearDate) AND CONVERT(DATE,@Date)
										AND IMS.Is_Active = 1
										AND IMS.Warehouse_ID = @Warehouse
										AND IMS.Branch_ID = @PropertyID
										AND (IMS.Checked_By IS NOT NULL AND IMS.Checked_By <> '')
										AND ID.Item_ID IN
																		(
																			SELECT Item_ID FROM GetItemIDS
																		)
										GROUP BY	ID.Item_ID
										,			IMS.Warehouse_ID

										 
				)

				,GetFinancialYearQuantityData AS (			
															SELECT	
															SUM(Balance_Quantity) as Balance_Quantity,fyb.Item_ID,fyb.Warehouse_ID  -- For Stock Get
															FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY  fyb
															WHERE Balance_Date BETWEEN @MonthStartDate AND @MonthEndDate
															AND fyb.Property_ID = @PropertyID
															AND fyb.Warehouse_ID = @Warehouse
															AND fyb.Item_ID IN 
																				(
																					SELECT Item_ID FROM GetItemIDS
																				)
															GROUP BY 
															fyb.Item_ID
														,	fyb.Warehouse_ID
												)

				,GetCurrentBalanceQuantity AS	(	SELECT   SUM(Receive_Quantity) as Receive_Quantity , SUM(Issue_Quantity) Issue_Quantity,cb.Item_ID,cb.Warehouse_ID -- For Stock Get
													FROM CURRENT_BALANCE cb 
													WHERE 1 = 1 
													AND Created_Date >= @MonthStartDate + ' 00:00:00' 
													AND cb.Property_ID = @PropertyID
													AND CB.Warehouse_ID = @Warehouse
													AND Created_Date < CONVERT(DATE,@MonthEndDate) 
													AND CB.Item_ID IN
																		(
																			SELECT Item_ID FROM GetItemIDS
																		)
													GROUP BY
													cb.Item_ID
												,	cb.Warehouse_ID
												)
				,GetStockQty AS					(
														
														SELECT

														(ISNULL(FYQ.Balance_Quantity ,0) + ISNULL(dd.Receive_Quantity,0)) - ISNULL(dd.Issue_Quantity,0) AS StockQty
													,	dd.Item_ID
													,	dd.Warehouse_ID
														FROM GetCurrentBalanceQuantity dd
														LEFT JOIN GetFinancialYearQuantityData FYQ ON FYQ.Item_ID = dd.Item_ID AND dd.Warehouse_ID = FYQ.Warehouse_ID AND FYQ.Warehouse_ID = @Warehouse AND dd.Warehouse_ID = @Warehouse
														WHERE 1=1														
														AND (ISNULL(FYQ.Balance_Quantity ,0) + ISNULL(dd.Receive_Quantity,0)) - ISNULL(dd.Issue_Quantity,0) > 0
														AND dd.Item_ID IN 
																		(
																			SELECT Item_ID FROM GetItemIDS
																		)
												)

				--,GetFinancialYearQuantityData as ( SELECT Sum(Balance_Quantity) as Balance_Quantity,fyb.Item_ID,fyb.Warehouse_ID  -- For Stock Get
				--											FROM dbo.Financial_Year_Balance  fyb
				--											WHERE Balance_Date BETWEEN @StartDate AND @EndDate
				--											AND fyb.Property_ID = @PropertyID
				--											AND fyb.Warehouse_ID = @Warehouse
				--											Group by fyb.Item_ID,fyb.Warehouse_ID)

				--,GetCurrentBalanceQuantity as	  (SELECT   SUM(Receive_Quantity) as Receive_Quantity , SUM(Issue_Quantity) Issue_Quantity,cb.Item_ID,cb.Warehouse_ID -- For Stock Get
				--									FROM CURRENT_BALANCE cb 
				--									WHERE 1 = 1 
				--								   AND Created_Date >= @StartDate + ' 00:00:00' 
				--								   AND cb.Property_ID = @PropertyID
				--								   AND CB.Warehouse_ID = @Warehouse
				--								   AND Created_Date < CONVERT(DATE,@EndDate) Group by  cb.Item_ID,cb.Warehouse_ID)

				,DATA AS (
								 SELECT
								 DISTINCT
								 SWM.Warehouse_Name AS [Store],
								 Over_G.Category_Name AS [Over Group],
								 Major_G.Category_Name AS [Major Group],
								 Item_G.Category_Name AS [Item Group],
								 ISIM.Item_ID AS [Article ID],
								 ISIM.Name AS [Item / Article Name],
								 --CAST((ISNULL(gfy.Balance_Quantity,0) + ISNULL(dd.Receive_Quantity,0)) - ISNULL(dd.Issue_Quantity,0) AS DECIMAL(18,2)) AS [Stock On Hand],
								 ISNULL(GSQ.StockQty,0) AS [Stock On Hand],
								 ISIM.Measurement_Type AS UoM,
								 CAST(SISLM.Minimum_Level AS DECIMAL(18,2)) AS [Min Stock],
								 CAST(SISLM.Maximum_Level AS DECIMAL(18,2)) AS [Max Level],
								 CAST(ISNULL(OD.On_Order, 0) AS DECIMAL(18,2)) AS [On Order],
								 CAST(SISLM.Reorder_Level AS DECIMAL(18,2)) AS [Reorder Level],
								 CAST(ISNULL(TD.Issue_Quantity, 0) AS DECIMAL(18,2)) AS [30 Days Cons.],
								 CAST(ISNULL(TSD.Issue_Quantity, 0) AS DECIMAL(18,2)) AS [365 Days Cons.]
								FROM SETUP_ITEM_STOCK_LEVEL_MASTER SISLM

								INNER JOIN SETUP_CATEGORY_MASTER Item_G ON Item_G.Category_ID = SISLM.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER Major_G ON Major_G.Category_ID = Item_G.Root_Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER Over_G ON Over_G.Category_ID = Major_G.Root_Category_ID
								INNER JOIN SETUP_WAREHOUSE_DETAIL swd ON swd.Category_ID = Over_G.Category_ID
								INNER JOIN setup_warehouse_master SWM ON swd.Warehouse_ID = swm.Warehouse_ID AND SWM.Branch_Id = @PropertyID
								INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = SISLM.Item_ID
								--LEFT JOIN GetFinancialYearQuantityData gfy ON gfy.Item_ID = SISLM.Item_ID and gfy.Warehouse_ID = swm.Warehouse_ID
								--LEFT JOIN GetCurrentBalanceQuantity dd ON dd.Item_ID = SISLM.Item_ID and dd.Warehouse_ID = swm.Warehouse_ID
								LEFT JOIN GetOnOrder OD ON OD.Item_ID = SISLM.Item_ID
								LEFT JOIN ThirtyDays TD ON TD.Item_ID = SISLM.Item_ID AND TD.Warehouse_ID = @Warehouse
								LEFT JOIN ThreeSixtyFiveDays TSD ON TSD.Item_ID = SISLM.Item_ID AND TSD.Warehouse_ID = @Warehouse
								LEFT JOIN GetStockQty GSQ ON GSQ.Item_ID = SISLM.Item_ID AND GSQ.Warehouse_ID = @Warehouse
								WHERE 1 = 1
									  AND (Property_ID = @PropertyID OR (@PropertyID = -1))
									  AND (SISLM.Category_ID IN (select Category_ID from GetCategoryData))
									  AND (SWM.Warehouse_ID = @Warehouse OR (@Warehouse = -1))
									  AND (SISLM.Item_ID IN (SELECT Item_ID FROM GetItemIDS))
									  --AND ((@ShowMinStock = 1 AND SISLM.Minimum_Level <= (ISNULL(gfy.Balance_Quantity,0) + ISNULL(dd.Receive_Quantity,0)) - ISNULL(dd.Issue_Quantity,0)) OR (@ShowMinStock = 0))
									  --AND ((@ShowMaxStock = 1 AND SISLM.Maximum_Level <= (ISNULL(gfy.Balance_Quantity,0) + ISNULL(dd.Receive_Quantity,0)) - ISNULL(dd.Issue_Quantity,0)) OR (@ShowMaxStock = 0))
				)
				SELECT * FROM DATA
				WHERE 1 = 1
				AND ((@ShowMinStock = 1 AND [Min Stock] >= [Stock On Hand]) OR (@ShowMinStock = 0))
				AND ((@ShowMaxStock = 1 AND [Max Level] >= [Stock On Hand]) OR (@ShowMaxStock = 0))
				ORDER BY [Over Group], [Major Group], [Item Group], [Item / Article Name]
END