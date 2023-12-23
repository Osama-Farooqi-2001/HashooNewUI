IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ISSUE_REQUEST_ITEM_DETAIL_ITEM_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ISSUE_REQUEST_ITEM_DETAIL_ITEM_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO

AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-02-2019       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

Create PROCEDURE [dbo].[SP_GET_ISSUE_REQUEST_ITEM_DETAIL_ITEM_ID] --'2657','01-04-19-0135','2020-09-24',9,9
(
		@p_IRID					NVARCHAR(MAX)
	,	@p_ItemIDs				NVARCHAR(MAX)
	,	@MRR_Date				DATETIME		=	NULL
	,	@Store_ID				INT
	,	@Property_ID			INT
)
 
AS
	BEGIN --1

					DECLARE 
					@CheckedValue int = 0
				,	@COunt int
				,	@StartDate DATETIME
				,	@EndDate AS DATETIME
				,	@BalQuantity AS MONEY,@MonthStartDate Datetime,@MonthEndDate Datetime
	
					SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@MRR_Date,GETDATE())) , 0) 
					SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@MRR_Date,GETDATE())), 0)))
					
					DECLARE @ItemsList Table
					(
								iSNo               int IDENTITY(1,1)
						,    iItemID            NVARCHAR(MAX)
					)
					
					INSERT INTO @ItemsList
					(
					iItemID
					)
					SELECT string 
					FROM Value_Split(@p_ItemIDs, ',')
					WHERE LEN (STRING) > 0
					OPTION (MAXRECURSION 0)   

				-- Get Fiscal Year Start And End Dates
					SELECT 
					@EndDate		=	End_Date
				,	@StartDate		=	Start_Date 
					FROM Setup_Financial_Year_Master
					WHERE GETDATE() BETWEEN Start_Date AND End_Date

			 

				;WITH GetFinancialYearQuantityData AS 
													(
														
														SELECT
														SUM(Balance_Quantity) AS Balance_Quantity
														, fyb.Item_ID
														, fyb.Warehouse_ID

														FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY fyb
														WHERE 1=1														
														AND (fyb.Property_ID = @Property_ID)
														AND fyb.Warehouse_ID= @Store_ID
														AND fyb.Item_ID IN (SELECT iItemID FROM @ItemsList)
														AND CONVERT(DATE,fyb.Balance_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE, @MonthEndDate)
														GROUP BY 
														fyb.Item_ID
													,	fyb.Warehouse_ID

													)

					,	GetCurrentBalanceQuantity AS  
													(
															
															SELECT  
															SUM(Receive_Quantity) AS Receive_Quantity
														,	SUM(Issue_Quantity) AS Issue_Quantity
														,	cb.Item_ID
														,	ISNULL(cb.Warehouse_ID,@Store_ID) AS Warehouse_ID

															FROM CURRENT_BALANCE cb
															WHERE 1 = 1
															AND (CB.Property_ID = @Property_ID)
															AND Created_Date >= @MonthStartDate + ' 00:00:00'																												
															AND Created_Date < GETDATE() 
															AND cb.Warehouse_ID = @Store_ID
															AND cb.Item_ID IN (SELECT iItemID FROM @ItemsList)
															GROUP BY 
															cb.Item_ID
														,	cb.Warehouse_ID

													)


					,	Unit_Price_DATA AS 
									(
															SELECT 
											
															'R' as Type
														,	ISNULL(SUM(Quantity),0) As Quantity
														,	ISNULL(SUM(Quantity*Unit_Price) + SUM(ISNULL(Handling_Charges,0)),0) AS TotalPrice
														,	Item_ID
														,	Warehouse_ID
															FROM RECEIPT_DETAIL RD
															JOIN receipt_MASTER RM ON RD.Receipt_Master_ID = RM.Receipt_Master_ID
															INNER JOIN @ItemsList ItmID ON ItmID.iItemID = RD.Item_ID
															WHERE 1=1
															AND RM.Is_Active	=	1
															AND RM.Document_ID <> 43 And RM.Origin_Type <> 'W'
															AND (RM.Checked_By<>'' and RM.Checked_By Is Not Null)
															AND Convert(date,RM.RECEIPT_DATE) >= Convert(date,@MonthStartDate) 
															AND RD.Item_Id = ISNULL(ItmID.iItemID,Item_ID)
															AND RM.Warehouse_ID = @Store_ID
															AND (RM.Branch_ID = @Property_ID)
															--AND RM.RECEIPT_DATE <= ISNULL(@MRR_Date,GETDATE())
															AND RM.RECEIPT_DATE <= GETDATE()
															GROUP BY
															Item_ID
														,	Warehouse_ID  

															UNION ALL

															SELECT

															'I' AS Type
														,	ISNULL(SUM(Quantity),0) AS Quantity 
														,	ISNULL(SUM(Quantity * UnitPrice),0) TotalPrice
														,	Item_ID
														,	Warehouse_ID
															FROM ISSUE_DETAIL ID
															JOIN ISSUE_MASTER IM ON ID.Transaction_ID=IM.Transaction_ID
															INNER JOIN @ItemsList ItmID ON ItmID.iItemID = ID.Item_ID
															WHERE 1=1
															AND IM.Is_Active=1
															AND  Convert(date,IM.ISSUE_DATE) >=  Convert(date,@MonthStartDate) 
															--And IM.ISSUE_DATE <= ISNULL(@MRR_Date,ISSUE_DATE)
															And IM.ISSUE_DATE <= GETDATE()
															AND (IM.Checked_By <> ''AND IM.Checked_By IS NOT NULL)
															AND (IM.Branch_ID = @Property_ID)
															AND (IM.Document_ID <> 7)
															AND ID.Item_Id = ISNULL(ItmID.iItemID,Item_ID)
															AND IM.Warehouse_Id = @Store_ID
															--and id.ID not in  (@IssueID)
															AND CONVERT(DATE, im.Issue_Date) > '2020-06-30'
															GROUP BY 
															Item_ID
														,	Warehouse_ID


														  UNION ALL

															SELECT

															'I' AS Type
														,	ISNULL(SUM(Quantity),0) AS Quantity 
														,	ISNULL(SUM(Quantity * UnitPrice),0) TotalPrice
														,	Item_ID
														,	Warehouse_ID
															FROM ISSUE_DETAIL ID
															JOIN ISSUE_MASTER IM ON ID.Transaction_ID=IM.Transaction_ID
															INNER JOIN @ItemsList ItmID ON ItmID.iItemID = ID.Item_ID
															WHERE 1=1
															AND IM.Is_Active=1
															AND  Convert(date,IM.ISSUE_DATE) >=  Convert(date,@MonthStartDate) 
															--And IM.ISSUE_DATE <= ISNULL(@MRR_Date,ISSUE_DATE)
															And IM.ISSUE_DATE <= GETDATE()
															AND (IM.Checked_By <> ''AND IM.Checked_By IS NOT NULL)
															AND (IM.Branch_ID = @Property_ID)
															 and SUBSTRING(im.Transaction_ID,4,2) = 'RS'
															AND ID.Item_Id = ISNULL(ItmID.iItemID,Item_ID)
															AND IM.Warehouse_Id = @Store_ID
															--and id.ID not in  (@IssueID)
															AND CONVERT(DATE, im.Issue_Date) > '2020-06-30'
															GROUP BY 
															Item_ID
														,	Warehouse_ID


															UNION ALL

															SELECT

															'F' AS Type
													,		Balance_Quantity
													,		CASE WHEN Balance_Quantity = 0 THEN 1 * ISNULL(Unit_Price,0) ELSE Balance_Quantity * ISNULL(Unit_Price,0) END   as TotalPrice
													,		Item_ID
													,		FYB.Warehouse_ID
															FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY FYB
															WHERE 1=1
															AND Convert(date,Balance_Date) BETWEEN Convert(date,@MonthStartDate) AND Convert(Date,@MonthEndDate)
															AND (FYB.Property_ID = @Property_ID)
															AND FYB.Warehouse_ID = @Store_ID
															AND FYB.Item_ID IN (SELECT iItemID FROM @ItemsList )
									)
 
					,	CalculateUnit_Price AS 
									(  
											
															SELECT 
															(SUM(CASE WHEN Type='F' THEN Quantity ELSE 0 END) + SUM(CASE WHEN Type='R' THEN Quantity ELSE 0 END)) - SUM(CASE WHEN Type='I' THEN Quantity ELSE 0 END) AS Total_Quantity
														,	(SUM(CASE WHEN Type='F' THEN TotalPrice ELSE 0 END) + SUM(CASE WHEN Type='R' THEN TotalPrice ELSE 0 END)) - SUM(CASE WHEN Type='I' THEN TotalPrice ELSE 0 END) AS Total_Price 
														,	Item_ID
														,	Warehouse_ID
															FROM Unit_Price_DATA 
															GROUP BY 
															Item_ID
														,	Warehouse_ID
											
									) -- Change after financial year transfer
 
					, GetLastIssueNoteIDs AS
					  (
						SELECT
						MAX(ID.ID) AS Issue_Detail_ID
					,	ID.Item_ID
						FROM ISSUE_DETAIL ID
						INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
						WHERE 1=1
						AND (IM.Is_Active = 1)
						AND (IM.Warehouse_ID = @Store_ID)
						AND (Checked_By <> '' OR Checked_By IS NOT NULL) 
						AND (IM.Issue_Type = 'D')
						AND (IM.Branch_ID = @Property_ID)
						and id.Item_ID in (select iItemID from @ItemsList) 
						AND (IM.Document_ID = 3)
						AND (ID.UnitPrice > 0.00)
						GROUP BY ID.Item_ID
					  )

					 , GetLastIssueNoteUnitPrice AS
										  (

											SELECT 
											ID.UnitPrice
										,	ID.Item_ID
											FROM ISSUE_DETAIL ID
											INNER JOIN GetLastIssueNoteIDs LIN ON LIN.Issue_Detail_ID = ID.ID
											INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
					  						WHERE 1=1
											AND (IM.Is_Active = 1)
											AND (IM.Warehouse_ID = @Store_ID)
											AND (Checked_By <> '' OR Checked_By IS NOT NULL)
											 and id.Item_ID in (select iItemID from @ItemsList) 
											AND (IM.Issue_Type = 'D')
											AND (IM.Branch_ID = @Property_ID)
											AND (IM.Document_ID = 3)
											AND (ID.UnitPrice > 0.00)

										  )


	,GetAllData as (			SELECT 
								ROW_NUMBER() OVER( ORDER BY inv.Item_ID ASC) AS SNO,
								inv.Item_ID,
								inv.Name AS Item_Name,
								inv.Description,
								ISNULL(MRD.Quantity,0) AS Quantity,
								ISNULL(ROUND(ss.Total_Price / (CASE WHEN ss.Total_Quantity = 0 THEN 1 ELSE ss.Total_Quantity END) ,2), 0) AS Unit_Price,
								0 AS Total_Price,
								CONVERT(VARCHAR(10), ISNUll(d.Balance_Quantity,0) + SUM(ISNULL(cb.Receive_Quantity,0)) - SUM(ISNULL(cb.Issue_Quantity,0))) AS StockQty,
								inv.Measurement_Type AS Measurement_Type,
								CASE WHEN inv.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END AS [StockNonStock],
								CASE WHEN inv.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Serialized,
								CASE WHEN inv.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Perishable 
				FROM INVENTORY_setup_item_master INV

				LEFT JOIN GetFinancialYearQuantityData d				ON		d.Item_ID			=		INV.Item_ID
				LEFT JOIN GetCurrentBalanceQuantity cb					ON		cb.Item_ID			=		INV.Item_ID
				LEFT JOIN mrr_detail MRD								ON		MRD.Item_ID			=		INV.Item_ID			AND MRD.Issue_Request_ID			=		@p_IRID
				LEFT JOIN SETUP_CATEGORY_MASTER scmm					ON		scmm.Category_ID	=		INV.Category_ID
				LEFT JOIN CalculateUnit_Price ss						ON		ss.Item_ID			=		INV.Item_ID			AND ss.Warehouse_ID					=		ISNULL(cb.Warehouse_ID,@Store_ID)
	            
				WHERE 1=1

				AND inv.Item_ID IN (SELECT iItemID FROM @ItemsList)
				

				GROUP BY 
							inv.Item_ID
						,	inv.Description
						,	inv.Name
						,	inv.Measurement_Type 
						,	d.Balance_Quantity
						,	inv.Category_ID
						,	MRD.Quantity
						,	ss.Total_Quantity
						,   ss.Total_Price
						,	inv.Is_Serialized
						,	inv.Is_Store_Item
						,	inv.IsPerishable)


						SELECT 
							SNO
						,	g.Item_ID
						,	Item_Name
						,	Description
						,	Quantity
						,	CASE WHEN StockQty = '0.00' THEN ISNULL(f.UnitPrice,0) ELSE ISNULL(Unit_Price,0) END AS Unit_Price						
						,	Total_Price
						,	StockQty
						,	Measurement_Type
						,	StockNonStock
						,	Serialized
						,	Perishable
							FROM GetAllData g
							LEFT JOIN GetLastIssueNoteUnitPrice f on f.Item_ID = g.Item_ID
				ORDER BY 
							Item_Name											  

END --1