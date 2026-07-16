IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_RECEIPT_LIST_EXCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_RECEIPT_LIST_EXCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_RECEIPT_LIST_EXCEL]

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

					IF @ShowItems = 1
						BEGIN

								;WITH RNDATA AS
								(
									SELECT
									SUM(ID.Quantity) AS PurchaseReturnQty
								,	ID.Item_ID
								,	IM.Receipt_Transaction_ID
								,	SUM(ID.Quantity * ID.UnitPrice) AS PurchaseReturnTotal
								,	STRING_AGG(IM.Transaction_ID, ' | ') AS PurchaseReturnIDs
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
									--AND (inv.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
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
									AND (CONVERT(NVARCHAR,ISNULL(inv.Is_Store_Item, 0)) = @Stock OR @Stock = '-1')
									GROUP BY ID.Item_ID, IM.Receipt_Transaction_ID, ID.Receipt_Item_Detail_ID
								)

								, MasterCatalogueData AS
								(
									SELECT DISTINCT RM.Receipt_Master_ID,pom.Purchase_Order_ID,bm.Branch_Name, pom.Branch_ID, POID.PO_Item_Detail_ID, POID.Item_ID
									
									FROM RECEIPT_MASTER RM																		
									INNER JOIN RECEIPT_DETAIL RD ON RD.Receipt_Master_ID = RM.Receipt_Master_ID
									INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.PO_Item_Detail_ID = RD.PO_Item_Detail_ID AND RD.Item_ID = POID.Item_ID
									INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POID.Purchase_Order_ID
									INNER JOIN PURCHASE_ORDER_SOURCE_DETAIL POS ON pos.Purchase_Order_ID = pom.Purchase_Order_ID
									INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm ON amrm.Transaction_ID = pos.Source_Transaction_ID
									INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL amrid ON amrid.Administrative_Material_Requisition_ID = amrm.Administrative_Material_Requisition_ID AND POID.AMR_Item_Detail_ID = AMRID.AMR_Item_Detail_ID
									INNER JOIN SETUP_CATALOG_MASTER cm ON cm.Catalog_ID = amrid.Catalog_ID
									INNER JOIN BLANKET_PURCHASE_ORDER_MASTER bpo ON bpo.BPO_ID = cm.BPO_ID
									INNER JOIN SETUP_BRANCH_MASTER bm ON bm.Branch_ID = bpo.Branch_ID --AND BPO.Branch_ID = BPO.Branch_ID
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
					 					rm.Transaction_ID AS [Receipt ID]
								 ,		RND.PurchaseReturnIDs AS [Purchase Return ID]
								 ,      sbm.Branch_Name AS Property
								 ,		MCD.Branch_Name AS [MC Prepared From]
								 ,      DocumentTR_ID AS [Receipt Type]
								 ,	    STISM.Transaction_ID AS [Payment Advice ID]
								 ,		CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Name FROM SETUP_DEPARTMENT_MASTER 
																	   WHERE Department_ID = rm.Origin_ID)
									   WHEN @Origin_Type_ID = 'S' THEN (SELECT distinct Supplier_Name FROM RECEIPT_MASTER_SUPPLIER_DETAILS
																	   WHERE Supplier_ID = rm.Origin_ID and rm.Receipt_Master_ID=Receipt_Master_ID)
									   WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_Name FROM setup_warehouse_master
																		WHERE Warehouse_ID = rm.Origin_ID)
									   WHEN @Origin_Type_ID = 'E'  THEN (SELECT (First_Name + ' ' + Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																		WHERE Employee_ID = rm.Origin_ID) END
																		AS Origin
								 ,		FORMAT(pom.Delivery_Date, 'dd/MM/yyyy') AS [Delivery Date]
								 ,		FORMAT(pom.Delivery_Date, 'HH:mm') AS [Delivery Time]
								 ,      FORMAT(rm.Receipt_Date, 'dd/MM/yyyy') AS [Receipt Date]
								 ,      FORMAT(rm.Receipt_Date, 'HH:mm') AS [Receipt Time]
								 ,		CONVERT(DECIMAL(18,2),DATEDIFF(second,pom.Delivery_Date,  Receipt_Date) / 3600.0) AS 'Time Difference'
								 ,		Case When DATEDIFF(second,pom.Delivery_Date, Receipt_Date) / 3600.0 <=  0
								        THEN 'Delivery on Time' 
									    WHEN DATEDIFF(second,pom.Delivery_Date, Receipt_Date) / 3600.0 IS NULL
									    THEN ''
									    ELSE 'Time Breach' END AS 'Delivery Status'
								 ,      FORMAT(rm.Make_Date, 'dd/MM/yyyy') AS [Prepared Date]
								 ,		sepm.User_ID AS [Prepared By]
								 ,		RM.Checked_By AS [Checked By]
								 ,		FORMAT(RM.Checked_Date, 'dd/MM/yyyy') AS [Checked Date]
								 ,		FORMAT(RM.Checked_Date, 'HH:mm') AS [Checked Time]
								 ,      (SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Sent To]
								 ,      swm.Warehouse_Name [Store]
								 ,      inv.Item_ID AS [Article ID]
								 ,      inv.Name AS [Item / Article Name]
								 ,		CONVERT(DECIMAL(18,2), ISNULL(RND.PurchaseReturnQty,0.00)) AS [Purchase Return Qty]
								 ,      CONVERT(DECIMAL(18,2),rd.Quantity) AS [Rec Qty]
								 ,      CONVERT(DECIMAL(18,2), rd.Tolerance_Quantity) AS [Tolerance Qty]
								 ,		CONVERT(DECIMAL(18,2), (rd.Quantity + ISNULL(RD.Tolerance_Quantity,0)) - ISNULL(RND.PurchaseReturnQty,0.00)) AS [Total Rec Qty]								 
								 ,		CONVERT(DECIMAL(18,2), ISNULL(rd.Rejected_Qty, 0)) AS [Rej Qty]
								 ,      rd.Measurement_type AS [UoM]
								 ,      rd.Serial_No AS [Serial No.]
								 ,      FORMAT(CONVERT(DECIMAL(18,2), rd.Unit_Price),'N2') AS [Unit Price]
								 ,      FORMAT(CONVERT(DECIMAL(18,2),((rd.Quantity + rd.Tolerance_Quantity) * rd.Unit_Price) - (ISNULL(RND.PurchaseReturnTotal,0.00))),'N2') AS [Total Price]
								 ,		rd.Remarks AS [Remarks]
								  ,     ISNULL(rd.GstTax,0.00) as [GST %]
								 ,      CONVERT(DECIMAL(18,2), (Total_Value * rd.GstTax)/(100)) as [GST Amount]
								 ,		CASE WHEN inv.Is_Store_Item = 1 THEN 'Stock' ELSE 'Non-Stock' END AS [Stock]
								 ,		SETT.Expenditure_Type_Name AS [Exp Type]
								 --,		CASE WHEN rd.Expiry_Date = '1/1/1990' THEN '' ELSE FORMAT(rd.Expiry_Date, 'dd/MM/yyyy') END AS [Expiry Date]
								 ,		CASE WHEN rd.Expiry_Date = '1900-01-01 00:00:00.000' THEN '' ELSE CONVERT(VARCHAR(10), rd.Expiry_Date, 103) END AS [Expiry Date]
								 ,      rd.Warranty_Period AS [Warranty Period]
								 --,		IIF(AMRR.Reason_Name = 'Approval 3', 'Receiving', AMRR.Reason_Name) AS [Pending Action]
								 ,      CASE WHEN rm.is_CLosed = 1 THEN 'Yes' ELSE 'No' ENd as [Closed]
								 ,      rd.Source_Transaction_ID AS [PO ID]
								 ,		CONCAT_WS(' - ', PT.Payment_Code, PT.Payment_Terms) AS [Payment Terms]
								 ,		POM.Import_Ref_No AS [RFQ No.]
								 ,		SDM.Name AS 'PO Department'
								 ,		PSAM.System_Activity_ID
								 ,      CASE WHEN (rm.posted_in_gl)=1
											  THEN 'Posted'
											  ELSE 'Un-Posted' END AS [MFF Post]
								 ,      CASE WHEN (rm.Is_IDs_Posted) = 1
											  THEN 'Posted'
											  ELSE 'Un-Posted' END AS [IDs Post]
								 ,		FORMAT(RM.IDs_Posted_Date,'dd/MM/yyyy') AS [IDs Posted Date]
								 ,		ISNULL(rm.DeliveryChallanNo,'') as [DC No]
								 ,      ISNULL(rm.InvoiceNo,'') as [Invoice No]
								 ,      rm.InvoiceDate as [Invoice Date]
								 ,		CASE WHEN RM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS [Status]
								 ,      stuff((
															SELECT  ' | ' + scm.Import_Ref_No
															FROM  RECEIPT_SOURCE_DETAIL dd
															LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.PO_ID
															WHERE 1=1
															AND dd.Receipt_Master_ID = rm.Receipt_Master_ID
															AND Status_ID <> 3
															Order BY scm.Transaction_ID
															for xml path('')
										),1,1,'') AS [Import Ref No.]
								 ,		CASE WHEN (RM.Checked_By IS NOT NULL OR RM.Checked_By <> '') THEN 1 ELSE 0 END AS CheckedByStatus
										FROM RECEIPT_MASTER rm (NOLOCK)
										LEFT JOIN RECEIPT_DETAIL rd (NOLOCK) ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
										LEFT OUTER JOIN SALES_TAX_INVOICE_SOURCE_DETAIL STISD (NOLOCK) ON STISD.Receipt_ID = rm.Receipt_Master_ID AND STISD.Source_Ref_ID = rd.Source_Transaction_ID
										LEFT OUTER JOIN SALES_TAX_INVOICE_MASTER STISM (NOLOCK) ON STISM.Sales_Tax_Invoice_ID = STISD.Sales_Tax_Invoice_ID AND STISM.Status_ID = 1
										INNER JOIN SETUP_BRANCH_MASTER sbm (NOLOCK)    ON sbm.Branch_ID = rm.Branch_ID
										INNER JOIN setup_warehouse_master swm (NOLOCK) ON swm.Warehouse_ID = rm.Warehouse_ID										
										LEFT OUTER JOIN PURCHASE_ORDER_MASTER pom (NOLOCK)   ON pom.Transaction_ID = rd.Source_Transaction_ID
										LEFT JOIN INVENTORY_setup_item_master inv (NOLOCK) ON inv.item_id=rd.item_id
										LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT (NOLOCK) ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
										INNER JOIN setup_employee_personal_master sepm (NOLOCK) ON sepm.Employee_ID = rm.Make_ID
										INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN PSAM (NOLOCK) ON psam.Transaction_ID = rm.Receipt_Master_ID AND Form_ID = 163
										LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR (NOLOCK) ON PSAM.Reason_ID = AMRR.Reason_ID 
										LEFT JOIN SETUP_DEPARTMENT_MASTER SDM (NOLOCK) ON SDM.Department_ID = POM.PR_Department_ID
										--LEFT JOIN RNDATA RND (NOLOCK) ON RND.Receipt_Transaction_ID = RM.Transaction_ID AND RND.Item_ID = RD.Item_ID OR RND.Receipt_Detail_ID = RD.ID
										LEFT JOIN RNDATA RND (NOLOCK) ON RND.Receipt_Transaction_ID = RM.Transaction_ID AND (ISNULL(RND.Receipt_Detail_ID,rnd.Item_ID) = ISNULL(RD.ID,RD.Item_ID))
										--LEFT JOIN MasterCatalogueData MCD (NOLOCK)	ON MCD.Purchase_Order_ID = POM.Purchase_Order_ID AND MCD.Branch_ID = POM.Branch_ID AND MCD.PO_Item_Detail_ID = RD.PO_Item_Detail_ID AND RD.Item_ID = MCD.Item_ID
										LEFT JOIN MasterCatalogueData MCD (NOLOCK)	ON MCD.Receipt_Master_ID = RM.Receipt_Master_ID AND MCD.Branch_ID = POM.Branch_ID AND MCD.PO_Item_Detail_ID = RD.PO_Item_Detail_ID AND RD.Item_ID = MCD.Item_ID
										LEFT JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS PT (NOLOCK) ON PT.Payment_Terms_ID = POM.Payment_Terms_ID
										WHERE 1=1
                        				AND rm.DocumentTR_ID <> 'Store Return'
										AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')
										AND (CONVERT(NVARCHAR, ISNULL(RM.Is_IDs_Posted,0)) = @IDsPosted OR @IDsPosted = '-1')
										AND (CONVERT(NVARCHAR, ISNULL(RM.posted_in_gl,0)) = @Post OR @Post = '-1')
										AND (CONVERT(NVARCHAR, ISNULL(RM.Is_Active,0)) = @Status OR @Status = '-1')
										AND (RM.Transaction_ID LIKE '%' + @Receipt_ID + '%' OR  @Receipt_ID = '-1')							
										AND (RM.DocumentTR_ID = CASE WHEN @Receipt_Type = '1' THEN 'Purchase'
																	 WHEN @Receipt_Type = '4' THEN 'Store Return' 
																	 WHEN @Receipt_Type = '43' THEN 'Store Transfer'
																	 WHEN @Receipt_Type = '56' THEN 'Department Transfer' END OR @Receipt_Type = '-1')
										AND (RM.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
										AND (RM.Origin_Type = @Origin_Type_ID OR @Origin_Type_ID = '-1')
										AND (RM.Origin_ID = CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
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
																									WHERE Receipt_Master_ID not in (select ISNULL(rcd.Receipt_ID,0) from SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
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

										,	RECEIPT AS (SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN so (NOLOCK) 
														INNER JOIN RECEIPT_MASTER d (NOLOCK)
														ON so.Transaction_ID = d.Receipt_Master_ID 
														AND Form_ID = 163 
														AND d.DocumentTR_ID <> 'Store Return'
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
														AND (CONVERT(NVARCHAR, ISNULL(d.is_CLosed,0)) = @Last_Approved_ID OR @Last_Approved_ID = '-1')
														AND (CONVERT(DATE,d.Receipt_Date) BETWEEN CONVERT(DATE, @From_Date) AND CONVERT(DATE, @To_Date))
														AND ((@Inv_Generated = '1' AND d.Receipt_Master_ID IN (SELECT ISNULL(rcd.Receipt_ID,0)
																							FROM SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																							INNER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																							WHERE 1=1
																							and (Branch_Id = @Property_ID OR @Property_ID = '-1')))
															 OR
															 (@Inv_Generated = '0' AND d.Receipt_Master_ID IN (SELECT ISNULL(d.Receipt_Master_ID,0)
																													FROM RECEIPT_MASTER  d
																													WHERE Receipt_Master_ID not in (select ISNULL(rcd.Receipt_ID,0) from SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																													FULL OUTER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																													WHERE 1=1
																													and (Branch_Id = @Property_ID OR @Property_ID = '-1'))))
															 OR 
															 (@Inv_Generated = '-1')
															 )

														GROUP BY Receipt_Master_ID)

										 
										SELECT 
										[Receipt ID]
									,	[Purchase Return ID]
									,	Property
									,	[MC Prepared From]
									,	[Receipt Type]
									,	[Payment Advice ID]
									,	Origin
									,	[Delivery Date]
									,   [Delivery Time]
									,	[Receipt Date]
									,   [Receipt Time]
									,	[Time Difference]
									,	[Delivery Status]
									,	[Prepared Date]
									,	[Prepared By]
									,	[Checked By]
									,	[Checked Date]
									,   [Checked Time]
									,	[Sent To]
									,	[Store]
									,	[Article ID]
									,	[Item / Article Name]
									,	[Purchase Return Qty]
									,	[Rec Qty]
									,	[Total Rec Qty]
									,	[Tolerance Qty]
									,	[Rej Qty]
									,	[UoM]
									,	[Serial No.]
									,	[Unit Price]
									,	[Total Price]
									,	Remarks
									,	[GST %]
									,	[GST Amount]
									,	Stock
									,	[Exp Type]
									,	[Expiry Date]
									,	[Warranty Period]
									,	[Closed]
									,	[PO ID]
									,	[Payment Terms]
									,	[RFQ No.]
									,	[PO Department]
									,	dd.System_Activity_ID
									,	dd.System_Activity_ID AS System_Activity_ID1
									,	[MFF Post]
									,	[IDs Post]
									,	[IDs Posted Date]
									,	[DC No]
									,	[Invoice No]
									,	[Invoice Date]
									,	[Status]									
										
										FROM DATA dd
										INNER JOIN RECEIPT d ON dd.System_Activity_ID = d.System_Activity_ID
										WHERE 1=1
										AND (dd.CheckedByStatus = @Checked OR @Checked = -1)
										AND dd.[Delivery Status] = @Delivery_Status OR @Delivery_Status = '-1'
										ORDER BY [Receipt ID] OPTION (RECOMPILE);
						END
					ELSE
						BEGIN
						
						;WITH RNDATA AS
								(
									SELECT
									ID.Item_ID
								,	IM.Receipt_Transaction_ID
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
									GROUP BY ID.Item_ID, IM.Receipt_Transaction_ID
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
									AND (pom.Branch_ID = @Property_ID OR @Property_ID = '-1')	
									AND (CONVERT(DATE,pom.Prepared_Date) BETWEEN CONVERT(DATE, @From_Date) AND CONVERT(DATE, @To_Date))									

								)

							 ,DATA AS(
							 
										SELECT DISTINCT
										rm.Transaction_ID AS [Receipt ID]
								 ,		RND.PurchaseReturnIDs AS [Purchase Return ID]
								 ,      sbm.Branch_Name AS Property
								 ,		MCD.Branch_Name AS [MC Prepared From]
								 ,      DocumentTR_ID AS [Receipt Type]
								 ,	    STISM.Transaction_ID AS [Payment Advice ID]
								 ,		CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Name FROM SETUP_DEPARTMENT_MASTER 
																	   WHERE Department_ID = rm.Origin_ID)
										WHEN @Origin_Type_ID = 'S' THEN (SELECT distinct Supplier_Name FROM RECEIPT_MASTER_SUPPLIER_DETAILS
																	   WHERE Supplier_ID = rm.Origin_ID and rm.Receipt_Master_ID=Receipt_Master_ID AND RM.Origin_Type = 'S')
										WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_Name FROM setup_warehouse_master
																		WHERE Warehouse_ID = rm.Origin_ID)
										WHEN @Origin_Type_ID = 'E'  THEN (SELECT (First_Name + ' ' + Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																		WHERE Employee_ID = rm.Origin_ID) END
																		AS Origin
								 ,		FORMAT(pom.Delivery_Date, 'dd/MM/yyyy') AS [Delivery Date]
								 ,		FORMAT(pom.Delivery_Date, 'HH:mm') AS [Delivery Time]											 
								 ,      FORMAT(rm.Receipt_Date, 'dd/MM/yyyy') AS [Receipt Date]
								 ,      FORMAT(rm.Receipt_Date, 'HH:mm') AS [Receipt Time]
								 ,		CONVERT(DECIMAL(18,2), DATEDIFF(second,pom.Delivery_Date,  Receipt_Date) / 3600.0) AS 'Time Difference'
								 ,		Case When DATEDIFF(second,pom.Delivery_Date, Receipt_Date) / 3600.0 <=  0
								        THEN 'Delivery on Time' 
									    WHEN DATEDIFF(second,pom.Delivery_Date, Receipt_Date) / 3600.0 IS NULL
									    THEN ''
									    ELSE 'Time Breach' END AS 'Delivery Status'
								 ,		sepm.User_ID AS [Prepared By]
								 ,		RM.Checked_By AS [Checked By]
								 ,		FORMAT(RM.Checked_Date, 'dd/MM/yyyy') AS [Checked Date]
								 ,		FORMAT(RM.Checked_Date, 'HH:mm') AS [Checked Time]
								 ,     (SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Sent To]
								 ,      swm.Warehouse_Name [Store]
								 ,      ''  AS [Article ID]
								 ,      '' AS [Item / Article Name]
								 ,		CONVERT(DECIMAL(18,2),0) AS [Purchase Return Qty]
								 ,      CONVERT(DECIMAL(18,2),0) AS [Rec Qty]
								 ,		CONVERT(DECIMAL(18,2),0) AS [Total Rec Qty]
								 ,      CONVERT(DECIMAL(18,2),0) AS [Tolerance Qty]
								 ,		0 AS [Rej Qty]
								 ,      '' AS [UoM]
								 ,      '' AS [Serial No.]
								 ,      0 AS [Unit Price]
								 --,		CAST((SELECT SUM((rdd.Quantity + rdd.Tolerance_Quantity) * rdd.Unit_Price) FROM RECEIPT_DETAIL rdd
									--	WHERE 1 = 1
									--		  AND  rdd.Receipt_Master_ID = rm.Receipt_Master_ID) AS DECIMAL(18,2)) AS [Total Price]
								 ,		0 AS [Total Price]
								 ,		'' AS [Remarks]
								 --,		CASE WHEN inv.Is_Store_Item = 1 THEN 'Stock' ELSE 'Non-Stock' END AS [Stock]
								 ,		'' AS [Stock]
								 ,		'' AS [Exp Type]
								 ,		'' AS [Expiry Date]
								 ,      '' AS [Warranty Period]
								 --,		IIF(AMRR.Reason_Name = 'Approval 3', 'Receiving', AMRR.Reason_Name) AS [Pending Action]
								 ,      CASE WHEN rm.is_CLosed = 1 THEN 'Yes' ELSE 'No' ENd  as [Closed]
								 ,     stuff((
															SELECT  ' | ' + scm.Transaction_ID
															FROM  RECEIPT_SOURCE_DETAIL dd
															LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.PO_ID
															WHERE 1=1
															AND dd.Receipt_Master_ID = rm.Receipt_Master_ID
															AND Status_ID <> 3
															Order BY scm.Transaction_ID
															for xml path('')
															  ),1,1,'') AS [PO ID]
								,		CONCAT_WS(' - ', PT.Payment_Code, PT.Payment_Terms) AS [Payment Terms]
								,		POM.Import_Ref_No AS [RFQ No.]
								,		SDM.Name AS 'PO Department'
								,		PSAM.System_Activity_ID
								,		CASE WHEN (rm.posted_in_gl)=1
											  THEN 'Posted'
											  ELSE 'Un-Posted' END AS [MFF Post]
								,		CASE WHEN (rm.Is_IDs_Posted) = 1
											  THEN 'Posted'
											  ELSE 'Un-Posted' END AS [IDs Post]
								 ,		FORMAT(RM.IDs_Posted_Date,'dd/MM/yyyy') AS [IDs Posted Date]
								 ,		ISNULL(rm.DeliveryChallanNo,'') as [DC No]
								 ,      ISNULL(rm.InvoiceNo,'') as [Invoice No]
								 ,      FORMAT(rm.InvoiceDate, 'dd/MM/yyyy hh:mm tt') as [Invoice Date]
								,		CASE WHEN RM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS [Status]								  
								,		stuff((
															SELECT  ' | ' + scm.Import_Ref_No
															FROM  RECEIPT_SOURCE_DETAIL dd
															LEFT JOIN PURCHASE_ORDER_MASTER scm ON scm.Purchase_Order_ID = dd.PO_ID
															WHERE 1=1
															AND dd.Receipt_Master_ID = rm.Receipt_Master_ID
															AND Status_ID <> 3
															Order BY scm.Transaction_ID
															for xml path('')
															  ),1,1,'') AS [Import Ref No.]
								,		CASE WHEN (RM.Checked_By IS NOT NULL OR RM.Checked_By <> '') THEN 1 ELSE 0 END AS CheckedByStatus
								,		RM.Receipt_Master_ID
										FROM RECEIPT_MASTER rm (NOLOCK)
										LEFT JOIN RECEIPT_DETAIL rd	(NOLOCK)											ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
										LEFT OUTER JOIN SALES_TAX_INVOICE_SOURCE_DETAIL STISD (NOLOCK)					ON STISD.Receipt_ID = rm.Receipt_Master_ID AND STISD.Source_Ref_ID = rd.Source_Transaction_ID
										LEFT OUTER JOIN SALES_TAX_INVOICE_MASTER STISM	(NOLOCK)						ON STISM.Sales_Tax_Invoice_ID = STISD.Sales_Tax_Invoice_ID AND STISM.Status_ID = 1
										INNER JOIN SETUP_BRANCH_MASTER sbm	(NOLOCK)									ON sbm.Branch_ID = rm.Branch_ID
										INNER JOIN setup_warehouse_master swm (NOLOCK)									ON swm.Warehouse_ID = rm.Warehouse_ID										
										LEFT OUTER JOIN PURCHASE_ORDER_MASTER pom	(NOLOCK)							ON pom.Transaction_ID = rd.Source_Transaction_ID
										INNER JOIN setup_employee_personal_master sepm (NOLOCK)							ON sepm.Employee_ID = rm.Make_ID
										INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN PSAM	(NOLOCK)				ON psam.Transaction_ID = rm.Receipt_Master_ID AND Form_ID = 163
										LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR (NOLOCK)		ON PSAM.Reason_ID = AMRR.Reason_ID 
										LEFT JOIN SETUP_DEPARTMENT_MASTER SDM	(NOLOCK)								ON SDM.Department_ID = POM.PR_Department_ID
										LEFT JOIN RNDATA RND	(NOLOCK)												ON RND.Receipt_Transaction_ID = RM.Transaction_ID AND RND.Item_ID = RD.Item_ID
										LEFT JOIN MasterCatalogueData MCD (NOLOCK)										ON MCD.Purchase_Order_ID = POM.Purchase_Order_ID AND MCD.Branch_ID = POM.Branch_ID AND MCD.PO_Item_Detail_ID = RD.PO_Item_Detail_ID AND RD.Item_ID = MCD.Item_ID
										LEFT JOIN BLANKET_PURCHASE_ORDER_PAYMENT_TERMS PT (NOLOCK) ON PT.Payment_Terms_ID = POM.Payment_Terms_ID
										WHERE 1=1
										AND rm.DocumentTR_ID <> 'Store Return'
										AND (rm.Branch_ID = @Property_ID OR @Property_ID = '-1')
										AND (rm.Transaction_ID LIKE '%' + @Receipt_ID + '%' OR  @Receipt_ID = '-1')
										AND (CONVERT(NVARCHAR, ISNULL(rm.Is_Active,0)) = @Status OR @Status = '-1')
										AND (CONVERT(NVARCHAR, ISNULL(rm.Is_IDs_Posted,0)) = @IDsPosted OR @IDsPosted = '-1')
										AND (CONVERT(NVARCHAR, ISNULL(rm.posted_in_gl,0)) = @Post OR @Post = '-1')
										AND (rm.DocumentTR_ID = CASE WHEN @Receipt_Type = '1' THEN 'Purchase'
																	 WHEN @Receipt_Type = '4' THEN 'Store Return' 
																	 WHEN @Receipt_Type = '43' THEN 'Store Transfer'
																	 WHEN @Receipt_Type = '56' THEN 'Department Transfer' END OR @Receipt_Type = '-1')
										AND (rm.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
										AND (rm.Origin_Type = @Origin_Type_ID OR @Origin_Type_ID = '-1')
										--AND (rm.Origin_ID = CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
										--							   WHERE Name = @Origin)
										--						 WHEN @Origin_Type_ID = 'S' THEN (SELECT distinct Supplier_ID FROM RECEIPT_MASTER_SUPPLIER_DETAILS
										--							   WHERE Supplier_Name = @Origin and rm.Receipt_Master_ID=Receipt_Master_ID)
										--					   WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_ID FROM setup_warehouse_master
										--							   WHERE Warehouse_Name = @Origin)
										--					   WHEN @Origin_Type_ID = 'E'  THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
										--							   WHERE (First_Name + ' ' + Last_Name) = @Origin) END OR @Origin = '-1')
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
											 (@Inv_Generated = '0' AND rm.Receipt_Master_ID IN (	SELECT ISNULL(d.Receipt_Master_ID,0)
																									FROM RECEIPT_MASTER  d
																									WHERE Receipt_Master_ID NOT IN (select ISNULL(rcd.Receipt_ID,0) from SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																									FULL OUTER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																									WHERE 1=1
																									AND (Branch_Id = @Property_ID OR @Property_ID = '-1'))))
											 OR 
											 (@Inv_Generated = '-1')
											 )
										AND (AMRR.Reason_ID = @Pending_Action OR AMRR.Reason_ID = IIF(@Pending_Action = 22, 3, @Pending_Action) OR @Pending_Action = '-1')										
										
										 )
										
										,	RECEIPT AS (SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN so  (NOLOCK)
														INNER JOIN RECEIPT_MASTER d (NOLOCK)
														ON so.Transaction_ID = d.Receipt_Master_ID 
														AND Form_ID = 163 
														AND d.DocumentTR_ID <> 'Store Return'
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
														AND (CONVERT(NVARCHAR, ISNULL(d.is_CLosed,0)) = @Last_Approved_ID OR @Last_Approved_ID = '-1')
														AND (CONVERT(DATE,d.Receipt_Date) BETWEEN CONVERT(DATE, @From_Date) AND CONVERT(DATE, @To_Date))
														AND ((@Inv_Generated = '1' AND d.Receipt_Master_ID IN (SELECT ISNULL(rcd.Receipt_ID,0)
																							FROM SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																							INNER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																							WHERE 1=1
																							and (Branch_Id = @Property_ID OR @Property_ID = '-1')))
															 OR
															 (@Inv_Generated = '0' AND d.Receipt_Master_ID IN (SELECT ISNULL(d.Receipt_Master_ID,0)
																													FROM RECEIPT_MASTER  d
																													WHERE Receipt_Master_ID not in (select ISNULL(rcd.Receipt_ID,0) from SALES_TAX_INVOICE_SOURCE_DETAIL rcd 
																													FULL OUTER JOIN RECEIPT_MASTER RM ON rcd.Receipt_ID = RM.Receipt_Master_ID
																													WHERE 1=1
																													and (Branch_Id = @Property_ID OR @Property_ID = '-1'))))
															 OR 
															 (@Inv_Generated = '-1')
															 )

														GROUP BY Receipt_Master_ID)
										
										SELECT 
										[Receipt ID]
									,	[Purchase Return ID]
									,	Property
									,	[MC Prepared From]
									,	[Receipt Type]
									,	[Payment Advice ID]
									,	Origin
									,	[Delivery Date]
									,   [Delivery Time]
									,	[Receipt Date]
									,   [Receipt Time]
									,	[Delivery Status]
									,	[Prepared By]
									,	[Checked By]
									,	[Checked Date]
									,   [Checked Time]
									,	[Sent To]
									,	[Store]
									,	[Article ID]
									,	[Item / Article Name]
									,	[Purchase Return Qty]
									,	[Rec Qty]
									,	[Total Rec Qty]
									,	[Tolerance Qty]
									,	[Rej Qty]
									,	[UoM]
									,	[Serial No.]
									,	[Unit Price]
									,	[Total Price]
									,	Remarks
									,	Stock
									,	[Exp Type]
									,	[Expiry Date]
									,	[Warranty Period]
									,	[Closed]
									,	[PO ID]
									,	[Payment Terms]
									,	[RFQ No.]
									,	[PO Department]
									,	dd.System_Activity_ID
									,	dd.System_Activity_ID AS System_Activity_ID1
									,	[MFF Post]
									,	[IDs Post]
									,	[IDs Posted Date]
									,	[DC No]
									,	[Invoice No]
									,	[Invoice Date]
									,	[Status]									
										FROM DATA dd
										INNER JOIN RECEIPT d ON dd.System_Activity_ID = d.System_Activity_ID
										WHERE 1=1
										AND (dd.CheckedByStatus = @Checked OR @Checked = -1)
										AND dd.[Delivery Status] = @Delivery_Status OR @Delivery_Status = '-1'
										ORDER BY [Receipt ID] OPTION (RECOMPILE);
						END
END