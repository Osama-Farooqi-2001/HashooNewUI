IF OBJECTPROPERTY(OBJECT_ID('SP_GET_DATA_FOR_JAN_STOCK_ON_HAND_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_DATA_FOR_JAN_STOCK_ON_HAND_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get data for stock on hand

MO = MUHAMMAD OWAIS


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       15-05-2019       MO			  Created. 

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_DATA_FOR_JAN_STOCK_ON_HAND_REPORT]

			@FromDate				DATETIME = NULL
	,       @ToDate					DATETIME = NULL
	,		@WareHouse_ID			NVARCHAR(25)
	,		@Stock_Item				NVARCHAR(25)
	,		@Category_ID			NVARCHAR(25)
	,		@Item_ID				NVARCHAR(25)
	,		@Exp_Type				NVARCHAR(5)
	,		@startRowIndex			INT
	,		@Property_ID			INT
AS
BEGIN
DECLARE @StartDate DATETIME, @EndDate AS DATETIME, @BalQuantity AS money, @PageSize int

SELECT 
	@PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = 338

							SELECT @EndDate = End_Date FROM Setup_Financial_Year_Master
							WHERE @FromDate BETWEEN Start_Date AND End_Date

						 
							SELECT	@StartDate = MAX(Balance_Date) 
							FROM	FINANCIAL_YEAR_BALANCE FYB
							WHERE 1=1
							AND	Balance_Date <= @FromDate
							AND (FYB.Property_ID = @Property_ID OR @Property_ID = -1)

;WITH Opening_Balance AS (
						  SELECT SUM(FY.BALANCE_QUANTITY) Balance_Quantity, SUM(fy.Balance_Quantity * Unit_Price) AS OB_Total_Price, fy.Item_ID
                          FROM HHL.dbo.FINANCIAL_YEAR_BALANCE FY
						  WHERE 1=1
						  AND (FY.Property_ID = @Property_ID OR @Property_ID = -1)
                          GROUP BY FY.ITEM_ID
						 )

	   ,GetAllReceiving AS (
						 SELECT SUM(rd.Quantity) Receiving ,cb.Item_ID, SUM((rd.Quantity * rd.Unit_Price)) as Re_Total_Price
						 FROM  current_Balance cb
                     
						 INNER JOIN RECEIPT_MASTER rm ON rm.Transaction_ID  = cb.transaction_ID
						 INNER JOIN RECEIPT_DETAIL rd ON rd.Receipt_Master_ID = rm.Receipt_Master_ID and cb.Item_ID =  rd.Item_ID
						 WHERE 1=1  
						 AND CONVERT(DATE,cb.Created_Date) BETWEEN @FromDate AND @ToDate
						 AND rm.is_active = 1
						 AND (rm.checked_by IS NOT NULL and rm.checked_by <> '')
						 AND (rm.Branch_ID = @Property_ID OR @Property_ID = -1)
						 GROUP BY cb.Item_ID
	  )
 
   ,GetAllissueance AS (
						 SELECT SUM(id.Quantity) Issue_Quantity ,cb.Item_ID,sum(id.Quantity * id.UnitPrice) as IN_Total_Price
						 FROM current_Balance cb
						 INNER JOIN ISSUE_MASTER rm ON rm.Transaction_ID  = cb.transaction_ID
						 INNER JOIN ISSUE_DETAIL id ON id.Transaction_ID = rm.Transaction_ID and cb.Item_ID=  id.Item_ID
						 WHERE 1=1  
						 AND CONVERT(DATE,cb.Created_Date) BETWEEN @FromDate AND @ToDate
						 and rm.is_active = 1
						 and (rm.checked_by is not null and rm.checked_by <> '' )
						 AND (rm.Branch_ID = @Property_ID OR @Property_ID = -1)
						 GROUP BY cb.Item_ID
  )
 
 ,FinalQuery AS(
							   select distinct 

							   SBM.Branch_Name AS Property
							  ,swm.Warehouse_Name as Store
							  ,scm.Category_Name as Item_Group_Category
							  ,cb.Item_ID  'Article ID'
							  ,inv.Name As 'Article Name'
							  ,inv.Measurement_Type
							  ,ISNULL(rec.Balance_Quantity,0) Opening_Qty
							  ,isnull(rec.OB_Total_Price,0) OB_Total_Price
							  ,ISNULL(rc.Receiving,0) as Rec_Qty 
							  ,isnull(rc.Re_Total_Price,0) Re_Total_Price
							  ,ISNULL(rm1.Issue_Quantity,0) Issue_Qty
							  ,isnull(rm1.IN_Total_Price,0) IN_Total_Price
							  ,CASE WHEN inv.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stock_Item
							  ,SETT.Expenditure_Type_Name AS Exp_Type
              
				  FROM Opening_Balance rec
				  FULL OUTER JOIN current_Balance cb ON rec.item_ID  = cb.item_ID
				  LEFT JOIN GetAllReceiving rc ON rc.Item_ID = cb.Item_ID
				  LEFT JOIN GetAllissueance rm1 ON rm1.Item_ID  = cb.Item_ID
				  INNER JOIN  INVENTORY_setup_item_master inv ON inv.item_ID = cb.Item_ID
				  LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
				  INNER JOIN SETUP_CATEGORY_MASTER scm On scm.category_ID = inv.Category_ID
				  INNER JOIN setup_warehouse_master swm ON swm.Warehouse_ID = cb.Warehouse_ID
				  INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = swm.Branch_Id
				  WHERE 1=1
						 AND inv.Name <> ''
						 AND inv.Is_Active = 1
						 AND (CAST(ISNULL(inv.Is_Store_Item, 0) AS NVARCHAR(25)) = @Stock_Item OR @Stock_Item = '-1')
						 AND (scm.Category_ID = @Category_ID OR @Category_ID = '-1')
						 AND (inv.Item_ID = @Item_ID OR @Item_ID = '-1')
						 AND (SETT.Expenditure_Type_ID = @Exp_Type OR @Exp_Type = '-1')
						 AND (cb.Property_ID = @Property_ID OR @Property_ID = -1)
 )
 ,GetData as(select COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize FROM FinalQuery )
 SELECT 
		  Property
		 ,Store
		 ,Item_Group_Category
		 ,[Article ID]
		 ,[Article Name]
		 ,Measurement_Type
		 ,CAST(Opening_Qty AS DECIMAL(18,2)) Opening_Qty 
		 ,OB_Total_Price
		 ,CAST(Rec_Qty AS DECIMAL(18,2)) AS Rec_Qty
		 ,CAST(Re_Total_Price AS DECIMAL(18,2)) AS Re_Total_Price
		 ,CAST(Issue_Qty AS DECIMAL(18,2)) AS Issue_Qty
		 ,CAST(IN_Total_Price AS DECIMAL(18,2)) AS IN_Total_Price
		 ,CAST(ISNULL(Opening_Qty,0) + ISNULL(Rec_Qty,0) - ISNULL(Issue_Qty,0) AS DECIMAL(18,2)) AS Avail_Balance
		 ,Stock_Item
		 ,Exp_Type
		 ,GetData.Count
		 ,GetData.PageSize
 FROM FinalQuery 
 dd CROSS JOIN GetData
 WHERE 1 = 1  
 ORDER BY Store,Item_Group_Category,dd.[Article Name] OFFSET @startRowIndex ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);
END