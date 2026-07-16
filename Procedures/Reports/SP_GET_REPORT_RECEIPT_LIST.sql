IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_RECEIPT_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_RECEIPT_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_RECEIPT_LIST]
		@Property_ID		NVARCHAR(25)
,		@Receipt_ID			NVARCHAR(25)
,		@Receipt_Type		NVARCHAR(25)
,		@Inv_Generated		NVARCHAR(25)
,		@Store_ID			NVARCHAR(25)
,		@Origin_Type_ID		NVARCHAR(25)
,		@Origin				NVARCHAR(100)
,		@Purchase_Order_ID	NVARCHAR(50)
,		@Root_Category_ID	NVARCHAR(25)
,		@Item_ID			NVARCHAR(Max)
,		@Serial_No			NVARCHAR(50)
,		@Last_Approved_ID	NVARCHAR(50)
,		@From_Date			DATETIME = NULL
,		@To_Date			DATETIME = NULL
,		@Pending_Action		NVARCHAR(25)
,		@StartRecord		INT
,		@ShowItems			BIT
,		@Stock				NVARCHAR(5)
,		@ExpType			NVARCHAR(5)
,		@Delivery_Status	NVARCHAR(20)
,		@Post				NVARCHAR(20)
,		@Status				NVARCHAR(5)
,		@IDsPosted			NVARCHAR(5)
,		@Checked			INT

WITH RECOMPILE

AS 

BEGIN

DECLARE @PageSize   int
,		@Date_Diff INT
,		@Time_Diff VARCHAR(10)
SELECT 
	@PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = 329

					IF @From_Date IS NULL OR @From_Date = ''
					BEGIN
						SELECT @From_Date = '1/1/1990'
					END

					IF @To_Date IS NULL OR @To_Date =''
					BEGIN
						SELECT @To_Date = '1/1/2999'
					END 

					DECLARE @ItemsList Table
					(
						 iSNo               INT IDENTITY(1,1)
					,    iItemID            NVARCHAR(MAX)
					)
					BEGIN
					INSERT INTO @ItemsList
					 (
					   iItemID
					 )
					 SELECT string 
						FROM Value_Split(@Item_ID, ',')
					 WHERE LEN (STRING) > 0
					 OPTION (MAXRECURSION 0)    
					END

					Declare @ProcurmentSytemActivity Table (System_Activity_ID int)

					IF @ShowItems = 1
						BEGIN

						insert into @ProcurmentSytemActivity

						SELECT Max(so.System_Activity_ID) AS System_Activity_ID
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN so 
														INNER JOIN RECEIPT_MASTER d
														ON so.Transaction_ID = d.Receipt_Master_ID 
														AND Form_ID = 163 
														AND D.DocumentTR_ID <> 'Store Return'
														AND (d.Branch_ID = @Property_ID OR @Property_ID = '-1')
														AND (d.Transaction_ID LIKE '%' + @Receipt_ID + '%' OR  @Receipt_ID = '-1')							
														AND (d.DocumentTR_ID = CASE WHEN @Receipt_Type = '1' THEN 'Purchase'
																					 WHEN @Receipt_Type = '4' THEN 'Store Return' 
																					 WHEN @Receipt_Type = '43' THEN 'Store Transfer'
																					 WHEN @Receipt_Type = '56' THEN 'Department Transfer' END OR @Receipt_Type = '-1')
														AND (d.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
														AND (d.Origin_Type = @Origin_Type_ID OR @Origin_Type_ID = '-1')
														AND (d.Origin_ID = CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																				WHERE Name = @Origin)
																			WHEN @Origin_Type_ID = 'S' THEN (SELECT distinct Supplier_ID FROM RECEIPT_MASTER_SUPPLIER_DETAILS
																				WHERE Supplier_Name = @Origin and d.Receipt_Master_ID=Receipt_Master_ID)
																			WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_ID FROM setup_warehouse_master
																				WHERE Warehouse_Name = @Origin)
																			WHEN @Origin_Type_ID = 'E'  THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																				WHERE (First_Name + ' ' + Last_Name) = @Origin) END OR @Origin = '-1')
														AND ((@Inv_Generated = '1' AND d.Receipt_Master_ID IN (SELECT ISNULL(rcd.Receipt_ID,0)
																			FROM SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																			INNER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																			WHERE 1=1
																			and (Branch_Id = @Property_ID OR @Property_ID = '-1')))
														 OR
														 (@Inv_Generated = '0' AND d.Receipt_Master_ID IN (SELECT ISNULL(d.Receipt_Master_ID,0)
																												FROM RECEIPT_MASTER  d
																												WHERE Receipt_Master_ID not in (select ISNULL(rcd.Receipt_ID, 0) from SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																												FULL OUTER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																												WHERE 1=1
																												and (Branch_Id = @Property_ID OR @Property_ID = '-1'))))
														 OR 
														 (@Inv_Generated = '-1')
														 )
														GROUP BY Receipt_Master_ID

								;WITH RNDATA AS
								(
									SELECT
									SUM(ID.Quantity) AS PurchaseReturnQty
								,	ID.Item_ID
								,	IM.Receipt_Transaction_ID
								,	STRING_AGG(IM.Transaction_ID, ' | ') AS PurchaseReturnIDs
								,	SUM(ID.Quantity * ID.UnitPrice) AS PurchaseReturnTotal
								,	ID.Receipt_Item_Detail_ID AS Receipt_Detail_ID
									FROM ISSUE_DETAIL ID
									INNER JOIN ISSUE_MASTER IM (NOLOCK) ON IM.Transaction_ID = ID.Transaction_ID
									INNER JOIN INVENTORY_setup_item_master inv (NOLOCK) ON inv.Item_ID = ID.Item_ID
									LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT (NOLOCK) ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
									INNER JOIN setup_warehouse_master swm (NOLOCK) ON swm.Warehouse_ID = IM.Warehouse_ID	
									INNER JOIN RECEIPT_MASTER RM (NOLOCK) ON RM.Transaction_ID = IM.Receipt_Transaction_ID
									--INNER JOIN RECEIPT_DETAIL RD (NOLOCK) ON RD.Receipt_Master_ID = RM.Receipt_Master_ID AND RD.Item_ID = ID.Item_ID OR RD.ID = ID.Receipt_Item_Detail_ID
									INNER JOIN RECEIPT_DETAIL RD (NOLOCK) ON RD.Receipt_Master_ID = RM.Receipt_Master_ID AND  ISNULL(CONVERT(NVARCHAR,RD.ID),ID.Item_ID) = ISNULL(CONVERT(NVARCHAR,ID.Receipt_Item_Detail_ID),RD.Item_ID)
									WHERE 1=1
									AND (IM.Document_ID = 7)
									AND (IM.Is_Active = 1)
									AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
									AND (IM.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
									AND (IM.Branch_ID = @Property_ID OR @Property_ID = '-1')
									AND (inv.Category_ID = @Root_Category_ID OR @Root_Category_ID = '-1')
									AND (rd.Serial_No = @Serial_No OR @Serial_No = '' OR @Serial_No IS NULL)									
									AND (CONVERT(NVARCHAR, ISNULL(rm.is_CLosed,0)) = @Last_Approved_ID OR @Last_Approved_ID = '-1')
									AND (rd.Source_Transaction_ID LIKE '%' + @Purchase_Order_ID + '%' OR @Purchase_Order_ID = '-1')									
									--AND (inv.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
									AND (CONVERT(DATE,IM.Issue_Date) BETWEEN CONVERT(DATE, @From_Date) AND CONVERT(DATE, @To_Date))
									AND (CONVERT(NVARCHAR, ISNULL(inv.Is_Store_Item, 0)) = @Stock OR @Stock = '-1')
									AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')	
									AND ((@Inv_Generated = '1' AND rm.Receipt_Master_ID IN (SELECT ISNULL(rcd.Receipt_ID,0)
																		FROM SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																		INNER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																		WHERE 1=1
																		and (Branch_Id = @Property_ID OR @Property_ID = '-1')))
											OR
											(@Inv_Generated = '0' AND rm.Receipt_Master_ID IN (SELECT ISNULL(d.Receipt_Master_ID,0)
																								FROM RECEIPT_MASTER  d
																								WHERE Receipt_Master_ID not in (select ISNULL(rcd.Receipt_ID, 0) from SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																								FULL OUTER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																								WHERE 1=1
																								and (Branch_Id = @Property_ID OR @Property_ID = '-1'))))
											OR 
											(@Inv_Generated = '-1')
											)									
									AND (CONVERT(NVARCHAR, ISNULL(inv.Is_Store_Item, 0)) = @Stock OR @Stock = '-1')
									GROUP BY ID.Item_ID, IM.Receipt_Transaction_ID, ID.Receipt_Item_Detail_ID
								)

								, MasterCatalogueData AS
								(
									SELECT DISTINCT RM.Receipt_Master_ID,pom.Purchase_Order_ID,bm.Branch_Name, pom.Branch_ID, POID.PO_Item_Detail_ID, POID.Item_ID
									
									FROM RECEIPT_MASTER RM
									LEFT JOIN RECEIPT_DETAIL RD ON RD.Receipt_Master_ID = RM.Receipt_Master_ID
									LEFT JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.PO_Item_Detail_ID = RD.PO_Item_Detail_ID AND RD.Item_ID = POID.Item_ID
									LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
									LEFT JOIN PURCHASE_ORDER_SOURCE_DETAIL POS ON pos.Purchase_Order_ID = pom.Purchase_Order_ID
									LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm ON amrm.Transaction_ID = pos.Source_Transaction_ID
									LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL amrid ON amrid.Administrative_Material_Requisition_ID = amrm.Administrative_Material_Requisition_ID AND POID.AMR_Item_Detail_ID = AMRID.AMR_Item_Detail_ID
									LEFT JOIN SETUP_CATALOG_MASTER cm ON cm.Catalog_ID = amrid.Catalog_ID
									LEFT JOIN BLANKET_PURCHASE_ORDER_MASTER bpo ON bpo.BPO_ID = cm.BPO_ID
									LEFT JOIN SETUP_BRANCH_MASTER bm ON bm.Branch_ID = bpo.Branch_ID --AND BPO.Branch_ID = BPO.Branch_ID
									WHERE 1=1
									AND Is_Catalogue = 1
									AND (rm.DocumentTR_ID <> 'Store Return')
									AND (pom.Branch_ID = @Property_ID OR @Property_ID = '-1')
									AND (CONVERT(NVARCHAR, ISNULL(rm.Is_Active,0)) = @Status OR @Status = '-1')
									AND (CONVERT(NVARCHAR, ISNULL(rm.is_CLosed,0)) = @Last_Approved_ID OR @Last_Approved_ID = '-1')
									AND (rm.DocumentTR_ID = CASE WHEN @Receipt_Type = '1' THEN 'Purchase'
																		WHEN @Receipt_Type = '4' THEN 'Store Return' 
																		WHEN @Receipt_Type = '43' THEN 'Store Transfer'
																		WHEN @Receipt_Type = '56' THEN 'Department Transfer' END OR @Receipt_Type = '-1')
									AND (rm.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
									AND (rm.Origin_Type = @Origin_Type_ID OR @Origin_Type_ID = '-1')
									AND (CONVERT(DATE,RM.Receipt_Date) BETWEEN CONVERT(DATE, @From_Date) AND CONVERT(DATE, @To_Date))									

								)

								, DATA AS(

												SELECT
					 							rm.Receipt_Master_ID 
										 ,		RND.PurchaseReturnIDs
										 ,		CASE WHEN DocumentTR_ID = 'Purchase' OR DocumentTR_ID = 'Department Transfer' THEN 'Inventory/Transactions/Receipt.aspx?OperationMode=Edit&SentTo='
													 WHEN DocumentTR_ID = 'Store Return' THEN 'Inventory/Transactions/StoreReturn.aspx?OperationMode=Edit&SentTo='
												END AS Link
										 ,      sbm.Branch_Name
										 ,		MCD.Branch_Name AS [MC Prepared From]
										 ,		rm.Transaction_ID
										 ,		rm.Receipt_Date
										 ,      rm.Make_Date AS Prepared_Date
										 ,      DocumentTR_ID AS Receipt_Type
										 ,	   CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Name FROM SETUP_DEPARTMENT_MASTER 
																			   WHERE Department_ID = rm.Origin_ID)
											   WHEN @Origin_Type_ID = 'S' THEN (SELECT distinct Supplier_Name FROM RECEIPT_MASTER_SUPPLIER_DETAILS
																			   WHERE Supplier_ID = rm.Origin_ID and rm.Receipt_Master_ID=Receipt_Master_ID)
											   WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_Name FROM setup_warehouse_master
																				WHERE Warehouse_ID = rm.Origin_ID)
											   WHEN @Origin_Type_ID = 'E'  THEN (SELECT (First_Name + ' ' + Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																				WHERE Employee_ID = rm.Origin_ID) END
																				AS Origin
										 ,      swm.Warehouse_Name
										 ,      inv.Item_ID
										 ,      inv.Name
										 ,      rd.Serial_No
										 ,		SDM.Name AS Department_Name
										 ,		CONVERT(DECIMAL(18,2), ISNULL(RND.PurchaseReturnQty,0.00)) AS PurchaseReturnQty
										 ,      CONVERT(DECIMAL(18,2), rd.Quantity) AS Rec_Qty
										 ,		CONVERT(DECIMAL(18,2), (rd.Quantity + ISNULL(RD.Tolerance_Quantity,0)) - ISNULL(RND.PurchaseReturnQty,0.00)) AS Total_Received_Qty
										 ,      CONVERT(DECIMAL(18,2), rd.Tolerance_Quantity) AS Tolerance_Quantity
										 ,		CONVERT(DECIMAL(18,2), ISNULL(rd.Rejected_Qty, 0)) AS Rejected_Qty
										 ,		rd.Remarks AS Remarks
										 ,      rd.Measurement_type
										 ,      rd.Source_Transaction_ID AS [PO_ID]		
										 ,		CONCAT_WS(' - ', PT.Payment_Code, PT.Payment_Terms) AS [Payment Terms]
										 ,      CONVERT(DECIMAL(18,2), rd.Unit_Price) AS Unit_Price
										 ,      CONVERT(DECIMAL(18,2), (rd.Tolerance_Quantity + rd.Quantity)*(rd.Unit_Price) - ISNULL(RND.PurchaseReturnTotal,0.00)) AS Total_Value
										 ,		CASE WHEN rd.Expiry_Date = '1900-01-01 00:00:00.000' THEN '' ELSE CONVERT(VARCHAR(10), rd.Expiry_Date, 103) END AS E_Expiry_Date
										 ,      rd.Warranty_Period
										 ,      sepm.User_ID as Prepared_BY
										 ,      CASE WHEN rm.is_CLosed = 1 THEN 'Yes' ELSE 'No' ENd as Last_Aproved
										 ,      (SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
										 ,	    (SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
										 ,	    STISM.Transaction_ID AS Payment_Advice_ID
										 ,		IIF(AMRR.Reason_Name = 'Approval 3', 'Receiving', AMRR.Reason_Name) AS Reason_Name
										 ,		rd.PO_Item_Detail_ID
										 ,		CASE WHEN inv.Is_Store_Item = 1 THEN 'Stock' ELSE 'Non-Stock' END AS Stock
										 ,		SETT.Expenditure_Type_Name
										 ,		pom.Delivery_Date
										 ,		PSAM.System_Activity_ID
										 ,      CONVERT(DECIMAL(18,2), DATEDIFF(second,pom.Delivery_Date,  Receipt_Date) / 3600.0) AS Difference_Time 
										 ,      CASE WHEN DATEDIFF(second,pom.Delivery_Date, Receipt_Date) / 3600.0 <=  0
												THEN 'Delivery on Time' 
												WHEN DATEDIFF(second,pom.Delivery_Date, Receipt_Date) / 3600.0 IS NULL
												THEN ''
												ELSE 'Time Breach' END AS Delivery_Status
  										 ,      CASE WHEN (rm.posted_in_gl) = 1
													 THEN 'Posted'
													 ELSE 'Un-Posted' END AS posted_in_gl
										 ,      CASE WHEN (rm.Is_IDs_Posted) = 1
													  THEN 'Posted'
													  ELSE 'Un-Posted' END AS IDsPost
										 ,      ISNULL(rm.InvoiceNo,'') AS InvoiceNo
										 ,      ISNULL(rm.DeliveryChallanNo,'') AS DeliveryChallanNo
										 ,      rm.InvoiceDate
										 ,      ISNULL(rd.GstTax,0.00) AS GstTax
										 ,      CONVERT(DECIMAL(18,2), (Total_Value * rd.GstTax)/(100)) AS Gst_Amount
										 ,		CASE WHEN RM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS [Status]
										 ,		RM.Checked_By
										 ,		RM.Checked_Date
										 ,		CASE WHEN (RM.Checked_Date IS NOT NULL OR RM.Checked_Date <> '') THEN 1 ELSE 0 END AS CheckedByStatus
										 ,		RM.IDs_Posted_Date AS [IDs Posted Date]
												FROM RECEIPT_MASTER rm
												LEFT JOIN RECEIPT_DETAIL rd (NOLOCK)          ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
												LEFT OUTER JOIN SALES_TAX_INVOICE_SOURCE_DETAIL STISD (NOLOCK) ON STISD.Receipt_ID = rm.Receipt_Master_ID AND STISD.Source_Ref_ID = rd.Source_Transaction_ID
												LEFT OUTER JOIN SALES_TAX_INVOICE_MASTER STISM (NOLOCK) ON STISM.Sales_Tax_Invoice_ID = STISD.Sales_Tax_Invoice_ID AND STISM.Status_ID = 1
												INNER JOIN SETUP_BRANCH_MASTER sbm (NOLOCK)    ON sbm.Branch_ID = rm.Branch_ID
												INNER JOIN setup_warehouse_master swm (NOLOCK) ON swm.Warehouse_ID = rm.Warehouse_ID										
												LEFT OUTER JOIN PURCHASE_ORDER_MASTER pom (NOLOCK)  ON pom.Transaction_ID = rd.Source_Transaction_ID
												LEFT JOIN INVENTORY_setup_item_master inv (NOLOCK) ON inv.item_id=rd.item_id
												LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT (NOLOCK) ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
												INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm (NOLOCK) ON sepm.Employee_ID = rm.Make_ID
												INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN PSAM (NOLOCK) ON psam.Transaction_ID = rm.Receipt_Master_ID AND Form_ID = 163
												LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR (NOLOCK) ON PSAM.Reason_ID = AMRR.Reason_ID 
												LEFT JOIN SETUP_DEPARTMENT_MASTER SDM (NOLOCK) ON SDM.Department_ID = POM.PR_Department_ID
												--LEFT JOIN RNDATA RND (NOLOCK) ON RND.Receipt_Transaction_ID = RM.Transaction_ID AND RND.Item_ID = RD.Item_ID OR RND.Receipt_Detail_ID = RD.ID
												LEFT JOIN RNDATA RND (NOLOCK) ON RND.Receipt_Transaction_ID = RM.Transaction_ID AND (ISNULL(RND.Receipt_Detail_ID,rnd.Item_ID) = ISNULL(RD.ID,RD.Item_ID))
												--LEFT JOIN MasterCatalogueData MCD (NOLOCK)										ON MCD.Purchase_Order_ID = POM.Purchase_Order_ID AND MCD.Branch_ID = POM.Branch_ID AND MCD.PO_Item_Detail_ID = RD.PO_Item_Detail_ID AND RD.Item_ID = MCD.Item_ID
												LEFT JOIN MasterCatalogueData MCD (NOLOCK) ON MCD.Receipt_Master_ID = RM.Receipt_Master_ID AND MCD.Branch_ID = POM.Branch_ID AND MCD.PO_Item_Detail_ID = RD.PO_Item_Detail_ID AND RD.Item_ID = MCD.Item_ID
												LEFT JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS PT (NOLOCK) ON PT.Payment_Terms_ID = POM.Payment_Terms_ID
												WHERE 1=1   
												and rm.DocumentTR_ID <> 'Store Return'
												AND (CONVERT(NVARCHAR, ISNULL(rm.Is_IDs_Posted,0)) = @IDsPosted OR @IDsPosted = '-1')
												AND (CONVERT(NVARCHAR, ISNULL(rm.posted_in_gl,0)) = @Post OR @Post = '-1')
												AND (CONVERT(NVARCHAR, ISNULL(rm.Is_Active,0)) = @Status OR @Status = '-1')
												AND (rm.Branch_ID = @Property_ID OR @Property_ID = '-1')								
												AND (rm.Transaction_ID LIKE '%' + @Receipt_ID + '%' OR  @Receipt_ID = '-1')							
												AND (rm.DocumentTR_ID = CASE WHEN @Receipt_Type = '1' THEN 'Purchase'
																			 WHEN @Receipt_Type = '4' THEN 'Store Return' 
																			 WHEN @Receipt_Type = '43' THEN 'Store Transfer'
																			 WHEN @Receipt_Type = '56' THEN 'Department Transfer' END OR @Receipt_Type = '-1')
												AND (rm.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
												AND (rm.Origin_Type = @Origin_Type_ID OR @Origin_Type_ID = '-1')
												AND (rm.Origin_ID = CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																			   WHERE Name = @Origin)
																		 WHEN @Origin_Type_ID = 'S' THEN (SELECT distinct Supplier_ID FROM RECEIPT_MASTER_SUPPLIER_DETAILS
																			   WHERE Supplier_Name = @Origin and rm.Receipt_Master_ID=Receipt_Master_ID)
																	   WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_ID FROM setup_warehouse_master
																			   WHERE Warehouse_Name = @Origin)
																	   WHEN @Origin_Type_ID = 'E'  THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																			   WHERE (First_Name + ' ' + Last_Name) = @Origin) END OR @Origin = '-1')
												AND (rd.Source_Transaction_ID LIKE '%' + @Purchase_Order_ID + '%' OR @Purchase_Order_ID = '-1')
												AND (inv.Category_ID = @Root_Category_ID OR @Root_Category_ID = '-1')
												--AND (inv.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
												AND (inv.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
												AND (rd.Serial_No = @Serial_No OR @Serial_No = '' OR @Serial_No IS NULL)
												AND (CONVERT(NVARCHAR, ISNULL(rm.is_CLosed,0)) = @Last_Approved_ID OR @Last_Approved_ID = '-1')
												AND (CONVERT(DATE,rm.Receipt_Date) BETWEEN CONVERT(DATE, @From_Date) AND CONVERT(DATE, @To_Date))
												AND ((@Inv_Generated = '1' AND rm.Receipt_Master_ID IN (SELECT ISNULL(rcd.Receipt_ID,0)
																					FROM SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																					INNER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																					WHERE 1=1
																					and (Branch_Id = @Property_ID OR @Property_ID = '-1')))
													 OR
													 (@Inv_Generated = '0' AND rm.Receipt_Master_ID IN (SELECT ISNULL(d.Receipt_Master_ID,0)
																											FROM RECEIPT_MASTER  d
																											WHERE Receipt_Master_ID not in (select ISNULL(rcd.Receipt_ID, 0) from SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																											FULL OUTER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																											WHERE 1=1
																											and (Branch_Id = @Property_ID OR @Property_ID = '-1'))))
													 OR 
													 (@Inv_Generated = '-1')
													 )
												AND (AMRR.Reason_ID = @Pending_Action OR AMRR.Reason_ID = IIF(@Pending_Action = 22, 3, @Pending_Action) OR @Pending_Action = '-1')
												AND (CONVERT(NVARCHAR, ISNULL(inv.Is_Store_Item, 0)) = @Stock OR @Stock = '-1')
												AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')										

											 )

										

											 ,GetData as(
															select COUNT(*) AS Count
														,(	SELECT CONVERT(VARCHAR(MAX), @PageSize)) AS PageSize 
														
														FROM data dt 
														INNER JOIN	@ProcurmentSytemActivity d ON dt.System_Activity_ID = d.System_Activity_ID
														
														) 
											 
											 SELECT * FROM DATA dd 
											 INNER JOIN @ProcurmentSytemActivity d ON dd.System_Activity_ID = d.System_Activity_ID
											 CROSS JOIN GetData 
											 WHERE dd.Delivery_Status = @Delivery_Status OR @Delivery_Status = '-1' 
											 AND (dd.CheckedByStatus = @Checked OR @Checked = -1)
											 ORDER BY dd.Transaction_ID OFFSET @StartRecord ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);
						END
					ELSE
						BEGIN
						insert into @ProcurmentSytemActivity
						SELECT Max(so.System_Activity_ID) AS System_Activity_ID
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN so 
														INNER JOIN RECEIPT_MASTER d
														ON so.Transaction_ID = d.Receipt_Master_ID 
														AND Form_ID = 163 
														AND D.DocumentTR_ID <> 'Store Return'
														AND (d.Branch_ID = @Property_ID OR @Property_ID = '-1')
														AND (d.Transaction_ID LIKE '%' + @Receipt_ID + '%' OR  @Receipt_ID = '-1')							
														AND (d.DocumentTR_ID = CASE WHEN @Receipt_Type = '1' THEN 'Purchase'
																					 WHEN @Receipt_Type = '4' THEN 'Store Return' 
																					 WHEN @Receipt_Type = '43' THEN 'Store Transfer'
																					 WHEN @Receipt_Type = '56' THEN 'Department Transfer' END OR @Receipt_Type = '-1')
														AND (d.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
														AND (d.Origin_Type = @Origin_Type_ID OR @Origin_Type_ID = '-1')
														AND (d.Origin_ID = CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																				WHERE Name = @Origin)
																			WHEN @Origin_Type_ID = 'S' THEN (SELECT distinct Supplier_ID FROM RECEIPT_MASTER_SUPPLIER_DETAILS
																				WHERE Supplier_Name = @Origin and d.Receipt_Master_ID=Receipt_Master_ID)
																			WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_ID FROM setup_warehouse_master
																				WHERE Warehouse_Name = @Origin)
																			WHEN @Origin_Type_ID = 'E'  THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																				WHERE (First_Name + ' ' + Last_Name) = @Origin) END OR @Origin = '-1')
														AND ((@Inv_Generated = '1' AND d.Receipt_Master_ID IN (SELECT ISNULL(rcd.Receipt_ID,0)
																			FROM SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																			INNER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																			WHERE 1=1
																			and (Branch_Id = @Property_ID OR @Property_ID = '-1')))
														 OR
														 (@Inv_Generated = '0' AND d.Receipt_Master_ID IN (SELECT ISNULL(d.Receipt_Master_ID,0)
																												FROM RECEIPT_MASTER  d
																												WHERE Receipt_Master_ID not in (select ISNULL(rcd.Receipt_ID, 0) from SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																												FULL OUTER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																												WHERE 1=1
																												and (Branch_Id = @Property_ID OR @Property_ID = '-1'))))
														 OR 
														 (@Inv_Generated = '-1')
														 )

														GROUP BY Receipt_Master_ID


								;WITH RNDATA AS
								(
									SELECT	DISTINCT								
									--ID.Item_ID
									IM.Receipt_Transaction_ID								
								,	STRING_AGG(IM.Transaction_ID, ' | ') AS PurchaseReturnIDs								
									FROM ISSUE_DETAIL ID
									INNER JOIN ISSUE_MASTER IM (NOLOCK) ON IM.Transaction_ID = ID.Transaction_ID
									INNER JOIN INVENTORY_setup_item_master inv (NOLOCK) ON inv.Item_ID = ID.Item_ID
									LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT (NOLOCK) ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
									INNER JOIN setup_warehouse_master swm (NOLOCK) ON swm.Warehouse_ID = IM.Warehouse_ID	
									INNER JOIN RECEIPT_MASTER RM (NOLOCK) ON RM.Transaction_ID = IM.Receipt_Transaction_ID
									INNER JOIN RECEIPT_DETAIL RD (NOLOCK) ON RD.Receipt_Master_ID = RM.Receipt_Master_ID AND RD.Item_ID = ID.Item_ID
									WHERE 1=1
									AND (IM.Document_ID = 7)
									AND (IM.Is_Active = 1)
									AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
									AND (IM.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
									AND (IM.Branch_ID = @Property_ID OR @Property_ID = '-1')
									AND (inv.Category_ID = @Root_Category_ID OR @Root_Category_ID = '-1')
									AND (rd.Serial_No = @Serial_No OR @Serial_No = '' OR @Serial_No IS NULL)									
									AND (CONVERT(NVARCHAR, ISNULL(rm.is_CLosed,0)) = @Last_Approved_ID OR @Last_Approved_ID = '-1')
									AND (rd.Source_Transaction_ID LIKE '%' + @Purchase_Order_ID + '%' OR @Purchase_Order_ID = '-1')
									--AND (inv.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
									AND (inv.Item_ID IN (SELECT iItemID FROM @ItemsList) OR @Item_ID = '' OR @Item_ID IS NULL)
									AND (CONVERT(DATE,IM.Issue_Date) BETWEEN CONVERT(DATE, @From_Date) AND CONVERT(DATE, @To_Date))
									AND (CONVERT(NVARCHAR, ISNULL(inv.Is_Store_Item, 0)) = @Stock OR @Stock = '-1')
									AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')	
									AND ((@Inv_Generated = '1' AND rm.Receipt_Master_ID IN (SELECT ISNULL(rcd.Receipt_ID,0)
																		FROM SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																		INNER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																		WHERE 1=1
																		and (Branch_Id = @Property_ID OR @Property_ID = '-1')))
											OR
											(@Inv_Generated = '0' AND rm.Receipt_Master_ID IN (SELECT ISNULL(d.Receipt_Master_ID,0)
																								FROM RECEIPT_MASTER  d
																								WHERE Receipt_Master_ID not in (select ISNULL(rcd.Receipt_ID, 0) from SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																								FULL OUTER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																								WHERE 1=1
																								and (Branch_Id = @Property_ID OR @Property_ID = '-1'))))
											OR 
											(@Inv_Generated = '-1')
											)									
									AND (CONVERT(NVARCHAR, ISNULL(inv.Is_Store_Item, 0)) = @Stock OR @Stock = '-1')
									GROUP BY IM.Receipt_Transaction_ID
								)

								, MasterCatalogueData AS
								(
									SELECT DISTINCT pom.Purchase_Order_ID,bm.Branch_Name, pom.Branch_ID, POID.PO_Item_Detail_ID, POID.Item_ID
									
									FROM RECEIPT_MASTER RM
									LEFT JOIN RECEIPT_DETAIL RD ON RD.Receipt_Master_ID = RM.Receipt_Master_ID
									LEFT JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.PO_Item_Detail_ID = RD.PO_Item_Detail_ID AND RD.Item_ID = POID.Item_ID
									LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
									LEFT JOIN PURCHASE_ORDER_SOURCE_DETAIL POS ON pos.Purchase_Order_ID = pom.Purchase_Order_ID
									LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm ON amrm.Transaction_ID = pos.Source_Transaction_ID
									LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL amrid ON amrid.Administrative_Material_Requisition_ID = amrm.Administrative_Material_Requisition_ID AND POID.AMR_Item_Detail_ID = AMRID.AMR_Item_Detail_ID
									LEFT JOIN SETUP_CATALOG_MASTER cm ON cm.Catalog_ID = amrid.Catalog_ID
									LEFT JOIN BLANKET_PURCHASE_ORDER_MASTER bpo ON bpo.BPO_ID = cm.BPO_ID
									LEFT JOIN SETUP_BRANCH_MASTER bm ON bm.Branch_ID = bpo.Branch_ID AND BPO.Branch_ID = BPO.Branch_ID
									WHERE 1=1
									AND Is_Catalogue = 1
									AND (rm.DocumentTR_ID <> 'Store Return')
									AND (pom.Branch_ID = @Property_ID OR @Property_ID = '-1')
									AND (CONVERT(NVARCHAR, ISNULL(rm.Is_Active,0)) = @Status OR @Status = '-1')
									AND (CONVERT(NVARCHAR, ISNULL(rm.is_CLosed,0)) = @Last_Approved_ID OR @Last_Approved_ID = '-1')
									AND (rm.DocumentTR_ID = CASE WHEN @Receipt_Type = '1' THEN 'Purchase'
																		WHEN @Receipt_Type = '4' THEN 'Store Return' 
																		WHEN @Receipt_Type = '43' THEN 'Store Transfer'
																		WHEN @Receipt_Type = '56' THEN 'Department Transfer' END OR @Receipt_Type = '-1')
									AND (rm.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
									AND (rm.Origin_Type = @Origin_Type_ID OR @Origin_Type_ID = '-1')
									AND (CONVERT(DATE,RM.Receipt_Date) BETWEEN CONVERT(DATE, @From_Date) AND CONVERT(DATE, @To_Date))									

								)

								, DATA AS(

										SELECT DISTINCT
					 					rm.Receipt_Master_ID 
								 ,		RND.PurchaseReturnIDs
								 ,		CASE WHEN DocumentTR_ID = 'Purchase' OR DocumentTR_ID = 'Department Transfer' THEN 'Inventory/Transactions/Receipt.aspx?OperationMode=Edit&SentTo='
											 WHEN DocumentTR_ID = 'Store Return' THEN 'Inventory/Transactions/StoreReturn.aspx?OperationMode=Edit&SentTo='
										END AS Link
								 ,      sbm.Branch_Name
								 ,		MCD.Branch_Name AS [MC Prepared From]
								 ,		rm.Transaction_ID
								 ,		rm.Receipt_Date 
								 ,		SDM.Name AS Department_Name
								 ,      rm.Make_Date AS Prepared_Date
								 ,      DocumentTR_ID AS Receipt_Type
								 ,		CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Name FROM SETUP_DEPARTMENT_MASTER 
																	   WHERE Department_ID = rm.Origin_ID)
										WHEN @Origin_Type_ID = 'S' THEN (SELECT distinct Supplier_Name FROM RECEIPT_MASTER_SUPPLIER_DETAILS
																	   WHERE Supplier_ID = rm.Origin_ID and rm.Receipt_Master_ID=Receipt_Master_ID)
										WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_Name FROM setup_warehouse_master
																		WHERE Warehouse_ID = rm.Origin_ID)
										WHEN @Origin_Type_ID = 'E'  THEN (SELECT (First_Name + ' ' + Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																		WHERE Employee_ID = rm.Origin_ID) END
																		AS Origin
								 ,      swm.Warehouse_Name
								 ,      '' AS Item_ID
								 ,      '' AS Name
								 ,      '' Serial_No
								 ,		0 AS PurchaseReturnQty
								 ,      0 AS Rec_Qty
								 ,		0 AS Total_Received_Qty
								 ,      0 AS Tolerance_Quantity
								 ,		0 AS Rejected_Qty
								 ,		'' AS Remarks
								 ,      '' as Measurement_type
								 ,      0 as Unit_Price								 
								 ,		0 AS Total_Value
								 ,		'' as E_Expiry_Date
								 ,      '' as Warranty_Period
								 ,      sepm.User_ID as Prepared_BY
								 ,      CASE WHEN rm.is_CLosed = 1 THEN 'Yes' ELSE 'No' ENd as  Last_Aproved
								 ,      CASE WHEN rm.Is_Active =  1 THEN 'Yes' Else 'No' End as Status_Name
								 ,     (SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
								 ,	   STISM.Transaction_ID AS Payment_Advice_ID
								 ,	   (SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
								 ,     stuff((
															SELECT  ' | ' + scm.Transaction_ID
															FROM  RECEIPT_SOURCE_DETAIL dd
															LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.PO_ID
															WHERE 1=1
															AND dd.Receipt_Master_ID = rm.Receipt_Master_ID
															AND Status_ID <> 3
															Order BY scm.Transaction_ID
															for xml path('')
															  ),1,1,'')   as PO_ID
								 ,		CONCAT_WS(' - ', PT.Payment_Code, PT.Payment_Terms) AS [Payment Terms]
								 ,		IIF(AMRR.Reason_Name = 'Approval 3', 'Receiving', AMRR.Reason_Name) AS Reason_Name								 
								 ,		'' AS Stock
								 ,		'' Expenditure_Type_Name 
								 ,		pom.Delivery_Date
								 ,		PSAM.System_Activity_ID
								 ,		CONVERT(DECIMAL(18,2), DATEDIFF(second,pom.Delivery_Date,  Receipt_Date) / 3600.0) AS Difference_Time 
								 ,		CASE WHEN DATEDIFF(second,pom.Delivery_Date, Receipt_Date) / 3600.0 <=  0
								        THEN 'Delivery on Time' 
									    WHEN DATEDIFF(second,pom.Delivery_Date, Receipt_Date) / 3600.0 IS NULL
									    THEN ''
									    ELSE 'Time Breach' END AS Delivery_Status
  								 ,      CASE WHEN (rm.posted_in_gl) = 1
											 THEN 'Posted'
											 ELSE 'Un-Posted' END AS posted_in_gl
								 ,      CASE WHEN (rm.Is_IDs_Posted) = 1
											  THEN 'Posted'
											  ELSE 'Un-Posted' END AS IDsPost
								 ,      ISNULL(rm.InvoiceNo,'') AS InvoiceNo
								 ,      ISNULL(rm.DeliveryChallanNo,'') AS DeliveryChallanNo
								 ,      rm.InvoiceDate
								 ,      0.00 AS GstTax
								 ,      0.00 AS Gst_Amount
								 ,		RM.Checked_By
								 ,		RM.Checked_Date
								 ,		CASE WHEN RM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS [Status]
								 ,		CASE WHEN (RM.Checked_Date IS NOT NULL OR RM.Checked_Date <> '') THEN 1 ELSE 0 END AS CheckedByStatus
								 ,		RM.IDs_Posted_Date AS [IDs Posted Date]
										FROM RECEIPT_MASTER rm (NOLOCK)
										LEFT JOIN RECEIPT_DETAIL rd (NOLOCK)         ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
										LEFT OUTER JOIN SALES_TAX_INVOICE_SOURCE_DETAIL STISD (NOLOCK) ON STISD.Receipt_ID = rm.Receipt_Master_ID AND STISD.Source_Ref_ID = rd.Source_Transaction_ID
										LEFT OUTER JOIN SALES_TAX_INVOICE_MASTER STISM (NOLOCK) ON STISM.Sales_Tax_Invoice_ID = STISD.Sales_Tax_Invoice_ID AND STISM.Status_ID = 1
										INNER JOIN SETUP_BRANCH_MASTER sbm (NOLOCK)    ON sbm.Branch_ID = rm.Branch_ID
										INNER JOIN setup_warehouse_master swm (NOLOCK) ON swm.Warehouse_ID = rm.Warehouse_ID										
										LEFT OUTER JOIN PURCHASE_ORDER_MASTER pom (NOLOCK)  ON pom.Transaction_ID = rd.Source_Transaction_ID
										INNER JOIN setup_employee_personal_master sepm (NOLOCK) ON sepm.Employee_ID = rm.Make_ID
										INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN PSAM (NOLOCK) ON psam.Transaction_ID = rm.Receipt_Master_ID AND Form_ID = 163
										LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR (NOLOCK) ON PSAM.Reason_ID = AMRR.Reason_ID 
										LEFT JOIN SETUP_DEPARTMENT_MASTER SDM (NOLOCK) ON SDM.Department_ID = POM.PR_Department_ID
										LEFT JOIN RNDATA RND (NOLOCK) ON RND.Receipt_Transaction_ID = RM.Transaction_ID --AND RND.Item_ID = RD.Item_ID
										LEFT JOIN MasterCatalogueData MCD (NOLOCK)										ON MCD.Purchase_Order_ID = POM.Purchase_Order_ID AND MCD.Branch_ID = POM.Branch_ID AND MCD.PO_Item_Detail_ID = RD.PO_Item_Detail_ID AND RD.Item_ID = MCD.Item_ID
										LEFT JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS PT (NOLOCK) ON PT.Payment_Terms_ID = POM.Payment_Terms_ID
										WHERE 1=1  
										and rm.DocumentTR_ID <> 'Store Return'
										AND (CONVERT(NVARCHAR, ISNULL(rm.Is_IDs_Posted,0)) = @IDsPosted OR @IDsPosted = '-1')
										AND (CONVERT(NVARCHAR, ISNULL(rm.posted_in_gl,0)) = @Post OR @Post = '-1')
										AND (rm.Branch_ID = @Property_ID OR @Property_ID = '-1')
										AND (CONVERT(NVARCHAR, ISNULL(rm.Is_Active,0)) = @Status OR @Status = '-1')
										AND (rm.Transaction_ID LIKE '%' + @Receipt_ID + '%' OR  @Receipt_ID = '-1')		
										AND (rm.DocumentTR_ID = CASE WHEN @Receipt_Type = '1' THEN 'Purchase'
																	 WHEN @Receipt_Type = '4' THEN 'Store Return' 
																	 WHEN @Receipt_Type = '43' THEN 'Store Transfer'
																	 WHEN @Receipt_Type = '56' THEN 'Department Transfer' END OR @Receipt_Type = '-1')
										AND (rm.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
										AND (rm.Origin_Type = @Origin_Type_ID OR @Origin_Type_ID = '-1')
										AND (rm.Origin_ID = CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																	   WHERE Name = @Origin)
																 WHEN @Origin_Type_ID = 'S' THEN (SELECT distinct Supplier_ID FROM RECEIPT_MASTER_SUPPLIER_DETAILS
																	   WHERE Supplier_Name = @Origin and rm.Receipt_Master_ID=Receipt_Master_ID)
															   WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_ID FROM setup_warehouse_master
																	   WHERE Warehouse_Name = @Origin)
															   WHEN @Origin_Type_ID = 'E'  THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																	   WHERE (First_Name + ' ' + Last_Name) = @Origin) END OR @Origin = '-1')
										AND (pom.Transaction_ID LIKE '%' + @Purchase_Order_ID + '%' OR @Purchase_Order_ID = '-1')
										AND (rd.Serial_No = @Serial_No OR @Serial_No = '' OR @Serial_No IS NULL)
										AND (CONVERT(NVARCHAR, ISNULL(rm.is_CLosed,0)) = @Last_Approved_ID OR @Last_Approved_ID = '-1')
										AND (CONVERT(DATE,rm.Receipt_Date) BETWEEN CONVERT(DATE, @From_Date) AND CONVERT(DATE, @To_Date))
										AND ((@Inv_Generated = '1' AND rm.Receipt_Master_ID IN (SELECT ISNULL(rcd.Receipt_ID,0)
																			FROM SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																			INNER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																			WHERE 1=1
																			and (Branch_Id = @Property_ID OR @Property_ID = '-1')))
											 OR
											 (@Inv_Generated = '0' AND rm.Receipt_Master_ID IN (SELECT ISNULL(d.Receipt_Master_ID,0)
																									FROM RECEIPT_MASTER  d
																									WHERE Receipt_Master_ID not in (select ISNULL(rcd.Receipt_ID, 0) from SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																									FULL OUTER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																									WHERE 1=1
																									and (Branch_Id = @Property_ID OR @Property_ID = '-1'))))
											 OR 
											 (@Inv_Generated = '-1')
											 )
										AND (AMRR.Reason_ID = @Pending_Action OR AMRR.Reason_ID = IIF(@Pending_Action = 22, 3, @Pending_Action) OR @Pending_Action = '-1')										
		 

										)
										
										
										,GetData as(
															select COUNT(*) AS Count
														,(	SELECT CONVERT(VARCHAR(MAX), @PageSize)) AS PageSize 
														
															FROM data dt 
															INNER JOIN	@ProcurmentSytemActivity d ON dt.System_Activity_ID = d.System_Activity_ID
														
														) 

										SELECT distinct * FROM DATA dd 
										CROSS JOIN GetData 
										INNER JOIN @ProcurmentSytemActivity d ON dd.System_Activity_ID = d.System_Activity_ID
										WHERE dd.Delivery_Status = @Delivery_Status OR @Delivery_Status = '-1' 
										AND (dd.CheckedByStatus = @Checked OR @Checked = -1)
										ORDER BY dd.Transaction_ID OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);
					END
END