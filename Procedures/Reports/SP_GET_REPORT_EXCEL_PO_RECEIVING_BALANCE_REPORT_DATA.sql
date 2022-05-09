IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_EXCEL_PO_RECEIVING_BALANCE_REPORT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_EXCEL_PO_RECEIVING_BALANCE_REPORT_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for PO Receiving Balance Report Excel Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       05-12-2019       MO			  Created.      
_________    ___________    _______		_____________________________________
   002       31-01-2020       MO			  Updated and add item filter.
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_REPORT_EXCEL_PO_RECEIVING_BALANCE_REPORT_DATA]
		@POID		    NVARCHAR(50),
		@Property		INT,
		@Item			NVARCHAR(25),
		@FromDate		DATETIME = NULL,
		@ToDate			DATETIME = NULL,
		@PendingAction	NVARCHAR(25),
		@Supplier		INT,
		@CategoryID		INT
AS
BEGIN

IF @FromDate IS NULL OR @FromDate = ''
					BEGIN
						SELECT @FromDate = '1/1/1990'
					END

					IF @ToDate IS NULL OR @ToDate =''
					BEGIN
						SELECT @ToDate = '1/1/2999'
					END 
					           ;WITH GetReceivingData AS (
																SELECT 
																SUM(rd.Quantity + ISNULL(Tolerance_Quantity,0) - ISNULL(rd.Rejected_Qty,0.00)) AS PO_Quantity															
															,	Item_ID
															,	PO_Item_Detail_ID
																FROM RECEIPT_MASTER RM 
																INNER JOIN RECEIPT_DETAIL rd ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
																INNER JOIN RECEIPT_SOURCE_DETAIL rsd on rsd.Receipt_Master_ID=  rm.Receipt_Master_ID
																INNER JOIN PURCHASE_ORDER_MASTER pom on pom.Purchase_Order_ID = rsd.PO_ID
																WHERE 1=1										   
																AND RM.Is_Active = 1
																AND CONVERT(DATE, rm.Make_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate)
																AND RM.Branch_ID = @Property 
																AND (POM.Transaction_ID LIKE '%' + @POID + '%' OR @POID = '-1')
																GROUP BY 
																Item_ID
															,	PO_Item_Detail_ID
														)
							, GETPRDATA AS (
				
									SELECT
									SUM(ID.Quantity) AS PurchaseReturnQty
								,	ID.Item_ID
								,	IM.Receipt_Transaction_ID
									FROM ISSUE_DETAIL ID
									INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
									INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = ID.Item_ID
									LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID									
									INNER JOIN RECEIPT_MASTER RM ON RM.Transaction_ID = IM.Receipt_Transaction_ID
									INNER JOIN RECEIPT_SOURCE_DETAIL rsd on rsd.Receipt_Master_ID=  rm.Receipt_Master_ID
									INNER JOIN PURCHASE_ORDER_MASTER pom on pom.Purchase_Order_ID = rsd.PO_ID
									WHERE 1=1
									AND (IM.Document_ID = 7)
									AND (IM.Is_Active = 1)
									AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
									AND (IM.Branch_ID = @Property OR @Property = -1)		
									AND (POM.Transaction_ID LIKE '%' + @POID + '%' OR @POID = '-1')
									AND (CONVERT(DATE,IM.Issue_Date) BETWEEN CONVERT(DATE, @FromDate) AND CONVERT(DATE, @ToDate))									
									GROUP BY ID.Item_ID, IM.Receipt_Transaction_ID
								)
				, GetCategoryData AS(		SELECT Category_ID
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
																							WHERE (Category_ID =  @CategoryID OR @CategoryID = 0))
								)

				, DATA AS (
								 SELECT
								 BM.Branch_Name AS [Property],
								 POM.Transaction_ID AS [PO ID],
								 CONVERT(VARCHAR ,POM.Prepared_Date, 103) AS [PO Date],
								 ISIM.Item_ID AS [Article ID],
								 ISIM.Name AS [Item / Article Name],
								 POID.Quantity AS [PO Quantity],
								 ISNULL(grd.PO_Quantity, 0) - ISNULL(PRD.PurchaseReturnQty,0.00) AS [Received Quantity],
								 POID.Quantity - (ISNULL(grd.PO_Quantity, 0.00) - ISNULL(PRD.PurchaseReturnQty,0.00)) AS [PO Balance Quantity],
								 --CAST(SUM(ISNULL(RD.Quantity, 0) + ISNULL(RD.Tolerance_Quantity, 0) - ISNULL(RD.Rejected_Qty, 0)) AS DECIMAL(18,2)) AS [Received Quantity],
								 ISIM.Measurement_Type AS UoM,
								 AMRR.Reason_Name AS [Pending Action],
								 SSM.Supplier_Name AS Supplier
									FROM PURCHASE_ORDER_MASTER POM
									INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID
									INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = POID.Item_ID							 
									LEFT JOIN GetReceivingData grd ON grd.Item_ID=  poid.Item_ID and poid.PO_Item_Detail_ID = grd.PO_Item_Detail_ID
									LEFT JOIN GETPRDATA PRD ON PRD.Item_ID = ISIM.Item_ID
									INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = POM.Branch_ID
									INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM ON PSAM.Transaction_ID = POM.Purchase_Order_ID
									INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
									INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = POM.Supplier_ID
									INNER JOIN SETUP_CATEGORY_MASTER MGC ON MGC.Category_ID = ISIM.Category_ID
									INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = MGC.Root_Category_ID
								 WHERE 1 = 1
										AND POM.Status_ID <> 3
										AND CONVERT(DATE, POM.Prepared_Date) BETWEEN @FromDate AND @ToDate
										AND (POM.Transaction_ID LIKE '%' + @POID + '%' OR @POID = '-1')
										AND (POM.Branch_ID = @Property OR @Property = -1)
										AND (ISIM.Item_ID = @Item OR @Item = '-1')
										AND (PSAM.Reason_ID = @PendingAction OR @PendingAction = '-1')
										AND (POM.Supplier_ID = @Supplier OR @Supplier = '-1')
										AND ((POM.over_Group_Category_ID IN (SELECT Category_ID FROM GetCategoryData))
										OR (ISIM.Category_ID IN (SELECT Category_ID FROM GetCategoryData)) OR (MG.Category_ID IN (SELECT Category_ID FROM GetCategoryData)) )
								 --GROUP BY POM.Transaction_ID, POM.Prepared_Date, ISIM.Item_ID, ISIM.Name, POID.Quantity, ISIM.Measurement_Type,grd.PO_Quantity,
								 --grd.Rejected_Qty
				)
				SELECT 
				[Property],
				[PO ID],
				Supplier,
				[PO Date],
				[Article ID],
				[Item / Article Name],
				[PO Quantity],
				[Received Quantity],
				[PO Balance Quantity],
				UoM,
				[Pending Action]
				FROM DATA
				ORDER BY [Property],[PO ID] DESC
END