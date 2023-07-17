IF OBJECTPROPERTY(OBJECT_ID('SP_GET_DATA_STOCK_ON_HAND_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_DATA_STOCK_ON_HAND_REPORT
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
   001       28-03-2019       MO			  Created. 
_________    ___________    _______		_____________________________________
   002       24-04-2019       MO			  Add Store Item. 

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_DATA_STOCK_ON_HAND_REPORT]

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
DECLARE @StartDate DATETIME, @EndDate AS DATETIME, @BalQuantity AS money, @PageSize int,@MonthStartDate datetime,@MOnthendDate Datetime

			SELECT 
			@PageSize = Page_Size
			FROM SETUP_PAGING_MASTER
			WHERE 
			1 = 1
			AND Form_Id = 338


			--SELECT @MonthStartDate = DATEADD(DAY, 1-DAY(@FromDate), @FromDate) 
   --         select @MOnthendDate =   EOMONTH(@FromDate) 
			
SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@FromDate,Getdate())) , 0) 
SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@FromDate,Getdate())), 0)))

			SELECT @EndDate = End_Date ,@StartDate = Start_Date FROM Setup_Financial_Year_Master
			WHERE @FromDate BETWEEN Start_Date AND End_Date
			IF @StartDate = @FromDate
				BEGIN
				SET @FromDate = @FromDate + ' 00:00:00'
				END
			ELSE
				BEGIN
				SET @FromDate = (@FromDate -1) + ' 23:59:59'
				END

					   ;WITH GetAllReceiving AS (
											 SELECT SUM(rd.Quantity + ISNULL(Tolerance_Quantity,0)) Receiving, cb.Item_ID,
											  SUM(((rd.Quantity + ISNULL(rd.Tolerance_Quantity,0)) * rd.Unit_Price)) AS Re_Total_Price 
											 ,   rm.warehouse_id
											
											 FROM current_Balance cb 
											 INNER JOIN RECEIPT_MASTER RM ON RM.Transaction_ID  = cb.transaction_ID
											 INNER JOIN RECEIPT_DETAIL rd ON rd.Receipt_Master_ID = rm.Receipt_Master_ID and cb.Item_ID =  rd.Item_ID
											 WHERE 1=1  
											 AND CONVERT(DATE,RM.Receipt_Date) BETWEEN convert(date, @MonthStartDate) AND convert(date, @MOnthendDate)
											 AND (RM.Branch_ID = @Property_ID OR @Property_ID = -1)
											 AND (RM.Is_Active = 1)
											 AND (RM.Checked_By IS NOT NULL OR RM.Checked_By <> '')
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
													INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID 
													INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = ID.Item_ID
													LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
													INNER JOIN setup_warehouse_master swm ON swm.Warehouse_ID = IM.Warehouse_ID	
													LEFT JOIN RECEIPT_MASTER RM ON RM.Transaction_ID = IM.Receipt_Transaction_ID
													LEFT JOIN RECEIPT_DETAIL RD ON RD.Receipt_Master_ID = RM.Receipt_Master_ID AND RD.Item_ID = ID.Item_ID AND RD.ID = ID.Receipt_Item_Detail_ID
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
														AND CONVERT(DATE,RM.Receipt_Date) BETWEEN convert(date, @MonthStartDate) AND convert(date, @MOnthendDate)
														GROUP BY RD.Item_ID

												  )

					  ,GetDetailAllissueance AS (
												
												SELECT DISTINCT id.*-- SUM(id.Quantity) Issue_Quantity ,cb.Item_ID, SUM(id.Quantity * id.UnitPrice) AS IN_Total_Price
												FROM current_Balance cb 
												INNER JOIN ISSUE_MASTER rm ON rm.Transaction_ID  = cb.transaction_ID
												INNER JOIN ISSUE_DETAIL id ON id.Transaction_ID = rm.Transaction_ID and cb.Item_ID=  id.Item_ID
												WHERE 1=1  
												AND CONVERT(DATE,rm.Issue_Date) Between  convert(date, @MonthStartDate) AND convert(date, @MOnthendDate)
												AND rm.is_active = 1
												AND rm.Document_ID <> 7
												AND (rm.Branch_ID = @Property_ID OR @Property_ID = -1)
												AND (rm.checked_by is not null or rm.checked_by <> '' )

												AND (cb.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
											  
										   )

                       ,GetAllissueance		AS (SELECT SUM(Quantity) Issue_Quantity ,Item_ID, SUM(Quantity * UnitPrice) AS IN_Total_Price
											  from GetDetailAllissueance GROUP BY Item_ID)

            ,FinalQuery AS(				 
										SELECT	
										 SBM.Branch_Name As Property
										,swm.Warehouse_Name as Store
										,scm.Category_Name as Item_Group_Category
										,inv.Item_ID  'Article ID'
										,inv.Name As 'Article Name'
										,inv.Measurement_Type
										,ISNULL(msdp.Balance_Quantity,0) as Opening_Qty
										,ROUND(ISNULL(msdp.Unit_Price,0),2) as Unit_Price

										,ISNULL(PRQ.PurchaseReturnQty,0.00) AS PurchaseReturnQty
										,ISNULL(PRQ.PurchaseReturnTotal,0.00) AS PurchaseReturnTotal
										,ISNULL(SRQ.StoreReturnQty,0.00) AS StoreReturnQty
										,ISNULL(SRQ.TotalStoreReturn,0.00) AS TotalStoreReturn

										,ISNULL(rc.Receiving,0.00) AS Rec_Qty 
										,ISNULL(rc.Re_Total_Price,0.00) AS Re_Total_Price

										,ISNULL(rc.Receiving,0.00) - ISNULL(PRQ.PurchaseReturnQty,0.00) AS Total_Rec_Qty 
										,ISNULL(rc.Re_Total_Price,0.00) - ISNULL(PRQ.PurchaseReturnTotal,0.00) AS Total_Re_Total_Price

										,ISNULL(rm1.Issue_Quantity,0.00) AS Issue_Qty
										,ISNULL(rm1.IN_Total_Price,0.00) AS IN_Total_Price
										
										,ISNULL(rm1.Issue_Quantity,0.00) - ISNULL(SRQ.StoreReturnQty,0.00) AS Total_Issue_Qty
										,ISNULL(rm1.IN_Total_Price,0.00) - ISNULL(SRQ.TotalStoreReturn,0.00) AS Total_IN_Total_Price

										,CASE WHEN inv.Is_Store_Item = 1 THEN 'Yes' ELSE 'No' END AS Stock_Item
										,SETT.Expenditure_Type_Name AS Exp_Type

										from INVENTORY_setup_item_master inv 
										LEFT JOIN MONTHLY_STOCK_DETAIL_BY_PROPERTY msdp  ON msdp.Item_ID = inv.Item_ID AND  CONVERT(DATE,msdp.Balance_Date)  
																															BETWEEN CONVERT(DATE, @MonthStartDate) AND CONVERT(DATE, @MOnthendDate) 
																															AND Property_ID = @Property_ID 																													
																															AND (msdp.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
																												
										FULL OUTER JOIN GetAllReceiving rc			     ON rc.Item_ID = inv.Item_ID
										FULL OUTER JOIN GetAllissueance rm1				 ON rm1.Item_ID = ISNULL(inv.Item_ID,ISNULL(inv.item_id,rc.Item_ID))
										LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT		 ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
										LEFT JOIN SETUP_CATEGORY_MASTER scm				 ON scm.category_ID = inv.Category_ID
										LEFT JOIN setup_warehouse_master swm			 ON swm.Warehouse_ID = ISNULL(msdp.Warehouse_ID,rc.warehouse_id)
										INNER JOIN SETUP_BRANCH_MASTER SBM				 ON SBM.Branch_ID = @Property_ID
										LEFT JOIN GetPurchaseReturnQty PRQ				 ON PRQ.Item_ID = inv.Item_ID 
										LEFT JOIN StoreReturnQty SRQ					 ON SRQ.Item_ID = inv.Item_ID
										WHERE 1=1
										AND inv.Name <> ''
										AND inv.Is_Active = 1
										AND (CAST(ISNULL(inv.Is_Store_Item, 0) AS NVARCHAR(25)) = @Stock_Item OR @Stock_Item = '-1')
										AND (scm.Category_ID = @Category_ID OR @Category_ID = '-1')
										AND (inv.Item_ID = @Item_ID OR @Item_ID = '-1')
										AND (SETT.Expenditure_Type_ID = @Exp_Type OR @Exp_Type = '-1')
										AND (swm.Warehouse_ID = @WareHouse_ID OR @WareHouse_ID = '-1')
										AND (SBM.Branch_Id = @Property_ID OR @Property_ID = -1))
																				                 
				,GetData as(SELECT COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize FROM FinalQuery )
		
					SELECT 
					  Property
					 ,Store
					 ,Item_Group_Category
					 ,[Article ID]
					 ,[Article Name]
					 ,Measurement_Type
					 ,PurchaseReturnQty
					 ,PurchaseReturnTotal
					 ,StoreReturnQty
					 ,TotalStoreReturn
					 
					 ,CAST(Opening_Qty AS DECIMAL(18,2)) Opening_Qty 
					 ,CAST(Opening_Qty * Unit_Price AS DECIMAL(18,2)) OB_Total_Price

					 ,CAST(Rec_Qty AS DECIMAL(18,2)) AS Rec_Qty
					 ,CAST(Re_Total_Price AS DECIMAL(18,2)) AS Re_Total_Price

					 ,CAST(Total_Rec_Qty AS DECIMAL(18,2)) AS Total_Rec_Qty
					 ,CAST(Total_Re_Total_Price AS DECIMAL(18,2)) AS Total_Re_Total_Price

					 ,CAST(Issue_Qty AS DECIMAL(18,2)) AS Issue_Qty
					 ,CAST(IN_Total_Price AS DECIMAL(18,2)) AS IN_Total_Price

					 ,CAST(Total_Issue_Qty AS DECIMAL(18,2)) AS Total_Issue_Qty
					 ,CAST(Total_IN_Total_Price AS DECIMAL(18,2)) AS Total_IN_Total_Price

					 ,CAST((ISNULL(Opening_Qty,0) + ISNULL(Total_Rec_Qty,0)) - ISNULL(Total_Issue_Qty,0) AS DECIMAL(18,2)) AS Avail_Balance
					 ,CAST((ISNULL(Opening_Qty * Unit_Price,0) + ISNULL(Total_Re_Total_Price,0)) - ISNULL(Total_IN_Total_Price,0) AS DECIMAL(18,2)) AS Avail_Balance_Amount

					 ,Stock_Item
					 ,Exp_Type
					 ,GetData.Count
					 ,GetData.PageSize
					 FROM FinalQuery 
					 dd CROSS JOIN GetData
					 WHERE 1 = 1  

					AND (Opening_Qty > 0 OR Rec_Qty > 0 OR Issue_Qty > 0)
					ORDER BY Store,Item_Group_Category,dd.[Article Name] OFFSET @startRowIndex ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);
END