IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_INVENTORY_AGING_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_INVENTORY_AGING_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Inventory Item Reorder Level Report Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       06-12-2019       MO			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_REPORT_INVENTORY_AGING_DATA]
		@CategoryId		BIGINT,
		@FromDate		DATETIME = null,
		@ToDate			DATETIME,
		@StartRecord    INT,
		@Property_ID	INT

AS

BEGIN

	DECLARE @FysStartDate DATETIME, @FysEndDate AS DATETIME, @BalQuantity AS MONEY

	-- Get Fiscal Year Start And End Dates	
	
	SET @FysStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@FromDate,GETDATE())) , 0) 
	SET @FysEndDate		= DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@FromDate,GETDATE())), 0)))

DECLARE 
		@PageSize		INT
		
		SELECT 
		@PageSize = Page_Size
		FROM SETUP_PAGING_MASTER
		WHERE 
		1 = 1
		AND Form_Id = 343
				
					;WITH GetFinancialYearQuantityData AS (	
															SELECT Sum(Balance_Quantity) as Balance_Quantity,fyb.Item_ID,fyb.Warehouse_ID ,Unit_Price
															FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY  fyb															
															WHERE Convert(Date,Balance_Date) BETWEEN @FysStartDate AND @FysEndDate
															AND (fyb.Property_ID = @Property_ID OR @Property_ID = -1)															
															GROUP BY 
															fyb.Item_ID
														,	fyb.Warehouse_ID
														,	Unit_Price
													  )

				,GetCurrentBalanceQuantity AS (		
													
													SELECT SUM(Receive_Quantity) as Receive_Quantity   , SUM(Issue_Quantity)  Issue_Quantity,cb.Item_ID,cb.Warehouse_ID -- Get Stock Value
													FROM CURRENT_BALANCE cb													
													WHERE 1 = 1 
													AND Created_Date >= @FysStartDate + ' 00:00:00' 
													AND (cb.Property_ID = @Property_ID OR @Property_ID = -1)													
													AND Created_Date < CONVERT(DATE,@FysEndDate) GROUP BY 
													cb.Item_ID
												,	cb.Warehouse_ID

												)

				, Unit_Price_DATA AS (
										SELECT 'R' AS Type
									,	ISNULL(SUM(Quantity),0) As Quantity
									,	ISNULL(SUM(Quantity*Unit_Price) + SUM(ISNULL(Handling_Charges,0)),0) AS TotalPrice 
									,	Item_ID
									,	Warehouse_ID
										FROM RECEIPT_DETAIL RD 
										JOIN receipt_MASTER RM ON RD.Receipt_Master_ID	=	RM.Receipt_Master_ID 
										WHERE 1=1
										AND RM.Is_Active = 1 
										AND RM.Document_ID <> 43 AND RM.Origin_Type <> 'W' 
										AND (RM.Checked_By<>'' AND RM.Checked_By IS NOT NULL) 
										AND RM.RECEIPT_DATE >= @FysStartDate  
										AND RM.RECEIPT_DATE <= ISNULL(@FysEndDate,GETDATE()) 										
										AND (RM.Branch_ID = @Property_ID OR @Property_ID = -1)
										GROUP BY 
										Item_ID
									,	Warehouse_ID 
										
										UNION ALL

										SELECT 'I' AS Type
									,	ISNULL(SUM(Quantity),0) As Quantity 
									,	ISNULL(SUM(Quantity * UnitPrice),0) AS TotalPrice
									,	Item_ID
									,	Warehouse_ID
										FROM ISSUE_DETAIL ID 
										JOIN ISSUE_MASTER IM ON ID.Transaction_ID	=	IM.Transaction_ID 
										WHERE 1=1 
										AND IM.Is_Active=1 
										AND IM.Document_ID <> 7
										AND IM.ISSUE_DATE >= @FysEndDate   										
										AND IM.ISSUE_DATE <= IsNull(@ToDate,ISSUE_DATE) 
										AND (IM.Branch_ID = @Property_ID OR @Property_ID = -1)
										GROUP BY
										Item_ID
									,	Warehouse_ID

										UNION ALL

										SELECT 'F' AS Type,Balance_Quantity,Balance_Quantity * isnull(Unit_Price,0) AS TotalPrice,Item_ID ,Warehouse_ID 
										FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY 
									    WHERE Balance_Date BETWEEN @FysEndDate AND @ToDate AND Property_ID = @Property_ID
									)
 
				,CalculateUnit_Price AS(  Select (sum(Case When Type='F' Then Quantity Else 0 End) + Sum(Case When Type='R' Then Quantity Else 0 End)) - Sum(Case When Type='I' Then Quantity Else 0 End)  as Total_Quantity
										   , (sum(Case When Type='F' Then TotalPrice Else 0 End) + Sum(Case When Type='R' Then TotalPrice Else 0 End)) - Sum(Case When Type='I' Then TotalPrice Else 0 End)  as Total_Price ,Item_ID,Warehouse_ID
											from Unit_Price_DATA Group by Item_ID,Warehouse_ID
									   )

				,GetReceiptData AS (
				
									SELECT Max(Receipt_Date) as Receipt_Date,Max(RM.Receipt_Master_ID) Receipt_Master_ID ,Max(rm.Transaction_ID) as Transaction_ID,rd.Item_ID, RM.Branch_ID
				                    FROM RECEIPT_MASTER RM
									INNER JOIN RECEIPT_DETAIL RD ON RM.Receipt_Master_ID = RD.Receipt_Master_ID 
									WHERE 1=1
									AND (RM.Checked_By IS NOT NULL OR RM.Checked_By <> '')
									AND RM.Is_Active = 1
									--AND RM.DocumentTR_ID = 'Purchase'
									AND (RM.Branch_ID = @Property_ID OR @Property_ID = -1)									
									AND (CONVERT(DATE,RM.Receipt_Date) BETWEEN ISNULL(CONVERT(DATE, @FromDate),rm.Receipt_Date) AND CONVERT(DATE, @ToDate))
									GROUP BY rd.Item_ID, RM.Branch_ID
									
									)

				,DATA AS (
								SELECT DISTINCT
								RM.Receipt_Date AS DateOfPurhcase,
								Item_G.Category_Name AS Item_Group,
								ISIM.Item_ID AS Article_ID,
								SBM.Branch_Name,
								ISIM.Name AS Items,
								CAST((ISNULL(gfy.Balance_Quantity ,0)) AS DECIMAL(18,2))AS Closing_Stock,
								ISNULL(gfy.Unit_Price,0) * CAST((ISNULL(gfy.Balance_Quantity ,0)) AS DECIMAL(18,2)) AS  Stock_Price,
								(ISNULL(RD.Quantity, 0) + ISNULL(Tolerance_Quantity, 0) - ISNULL(Rejected_Qty, 0)) AS RecQty,
								((ISNULL(RD.Quantity, 0) + ISNULL(Tolerance_Quantity, 0) - ISNULL(Rejected_Qty, 0)) * ISNULL(RD.Unit_Price, 0)) AS RecTotal
								,RM.Transaction_ID AS Receipt_ID
								,DATEDIFF(dd, RM.Receipt_Date, @ToDate) AS Inv_Holding

								FROM GetReceiptData RM
								
								INNER JOIN		RECEIPT_DETAIL  RD						ON		RM.Receipt_Master_ID	=		RD.Receipt_Master_ID AND rm.Item_ID = rd.Item_ID
								INNER JOIN		INVENTORY_setup_item_master ISIM		ON		ISIM.Item_ID			=		RD.Item_ID
								INNER JOIN		SETUP_CATEGORY_MASTER Item_G			ON		Item_G.Category_ID		=		ISIM.Category_ID
								INNER JOIN		SETUP_CATEGORY_MASTER Major_G			ON		Major_G.Category_ID		=		Item_G.Root_Category_ID
								INNER JOIN		SETUP_CATEGORY_MASTER Over_G			ON		Over_G.Category_ID		=		Major_G.Root_Category_ID
								LEFT  JOIN		GetFinancialYearQuantityData gfy		ON		gfy.Item_ID				=		RM.Item_ID
								LEFT  JOIN		GetCurrentBalanceQuantity dd			ON		dd.Item_ID				=		RM.Item_ID
								LEFT  JOIN		Unit_Price_DATA upd						ON		upd.Item_ID				=		RM.Item_ID
								LEFT  JOIN		CalculateUnit_Price CP					ON		CP.Item_ID				=		RM.Item_ID
								INNER JOIN		SETUP_BRANCH_MASTER SBM					ON		SBM.Branch_ID			=		RM.Branch_ID
								
								WHERE 1 = 1
								 
								AND (Over_G.Category_ID = @CategoryId OR @CategoryId = -1)
								AND (RM.Branch_ID = @Property_ID OR @Property_ID = -1)								
								AND (CONVERT(DATE,RM.Receipt_Date) BETWEEN ISNULL(CONVERT(DATE, @FromDate),rm.Receipt_Date) AND CONVERT(DATE, @ToDate))
								AND (ISNULL(gfy.Balance_Quantity ,0) + ISNULL(dd.Receive_Quantity,0)) - ISNULL(dd.Issue_Quantity,0) > 0
	
				) 
 ,FinalQuery AS (
					SELECT 
					Branch_Name,
					Item_Group,
					Article_ID,
					Items,
					Closing_Stock,
					Stock_Price,
					DateOfPurhcase,
					RecQty,
					RecTotal,
					Receipt_ID,
					Inv_Holding,
					CASE WHEN Inv_Holding < 30 THEN CAST(Closing_Stock AS VARCHAR) ELSE '' END AS LessThirty,
					CASE WHEN Inv_Holding BETWEEN 30 AND 60 THEN CAST(Closing_Stock AS VARCHAR) ELSE '' END AS ThirtySixty,
					CASE WHEN Inv_Holding BETWEEN 61 AND 90 THEN CAST(Closing_Stock AS VARCHAR) ELSE '' END AS SixtyNinty,
					CASE WHEN Inv_Holding BETWEEN 91 AND 120 THEN CAST(Closing_Stock AS VARCHAR) ELSE '' END AS Ninty1Twenty,
					CASE WHEN Inv_Holding BETWEEN 121 AND 180 THEN CAST(Closing_Stock AS VARCHAR) ELSE '' END AS OneTwenty1Eighty,
					CASE WHEN Inv_Holding BETWEEN 181 AND 360 THEN CAST(Closing_Stock AS VARCHAR) ELSE '' END AS OneEighty3Sixty,
					CASE WHEN Inv_Holding BETWEEN 361 AND 729 THEN CAST(Closing_Stock AS VARCHAR) ELSE '' END AS GreaterYear,
					CASE WHEN Inv_Holding > 730 THEN CAST(Closing_Stock AS VARCHAR) ELSE '' END AS Greater2Year
					FROM
					DATA
					
				)
				,GetData as(select COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX), @PageSize)) AS PageSize FROM FinalQuery ) 
				
				SELECT * FROM FinalQuery dd CROSS JOIN GetData 
				
				ORDER BY Item_Group,Items OFFSET @StartRecord ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);
END