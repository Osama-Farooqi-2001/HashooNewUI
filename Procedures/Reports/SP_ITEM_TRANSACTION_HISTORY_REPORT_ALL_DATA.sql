IF OBJECTPROPERTY(OBJECT_ID('SP_ITEM_TRANSACTION_HISTORY_REPORT_ALL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ITEM_TRANSACTION_HISTORY_REPORT_ALL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_ITEM_TRANSACTION_HISTORY_REPORT_ALL_DATA]--'','','197','2','76',0,50
 
 @Transction     NVARCHAR(100),
 @Warehouse_ID   NVARCHAR(25),
 @DocumentTRID   NVARCHAR(25),
 @Segment		 NVARCHAR(50),
 @ItemID         NVARCHAR(50),
 @Serialno		 NVARCHAR(50),
 @From_Date		 DATETIME = NULL,
 @To_Date		 DATETIME = NULL,
 @CategoryID     NVARCHAR(25),
 @Property_ID	 INT

 AS
BEGIN

DECLARE @SQL VARCHAR(MAX)
 
 IF @From_Date IS NULL OR @From_Date = ''
	BEGIN
		SELECT @From_Date = '1/1/1990'
	END

IF @To_Date IS NULL OR @To_Date =''
	BEGIN
		SELECT @To_Date = '1/1/2999'
	END
	IF @Transction = '35'
	 BEGIN 
						 SELECT 
								  DISTINCT
								  r.Transaction_ID 'Rec_Transaction_ID', 			  
								  '' Iss_Transaction_ID, 
								  SBM.Branch_Name,
								  r.Receipt_Date 'Date',
								  Case when r.DocumentTR_ID ='Purchase' Then 'Receipt' else r.DocumentTR_ID end AS 'Document',
								  dbo.GET_CUSTOMER_NAME(r.Origin_Type,r.Origin_ID) AS ID,
								  '' 'Segment',
								  '' 'Meal_Type',
								  INV.Name 'Item_Name', 
								  rd.Serial_No, 
								  rd.Quantity  + ISNULL(rd.Tolerance_Quantity,0) 'Rec_Quantity', 0 Iss_Quantity,
								  rd.ID, 
								  r.Receipt_Date 'Date2', 
								  rd.Unit_Price, 
								  ((rd.Quantity  + ISNULL(rd.Tolerance_Quantity,0)) * rd.Unit_Price) As 'Total_Price' ,
								  ISNULL(r.Checked_Date,r.Receipt_Date) 'Checked_Date2'  
								FROM receipt_master r  
								INNER JOIN receipt_detail rd ON rd.Receipt_Master_ID = r.Receipt_Master_ID 
								LEFT JOIN RECEIPT_SOURCE_DETAIL RSD ON RSD.Receipt_Master_ID = r.Receipt_Master_ID 
								LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = RSD.PO_ID 
								LEFT JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID AND rd.Item_ID = POID.Item_ID
								INNER JOIN inventory_setup_item_master INV ON INV.Item_ID = rd.Item_ID
								INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = r.Branch_ID
								INNER JOIN INVENTORY_setup_form_master ISFM ON ISFM.Form_ID = 35  
								WHERE  1 = 1
								  AND rd.Item_ID= INV.Item_ID
								  AND (r.Warehouse_ID = @Warehouse_ID OR @Warehouse_ID = '-1')
								  AND (r.DocumentTR_ID = @DocumentTRID OR @DocumentTRID = '-1')
								  AND (rd.Item_ID = @ItemID)
								  AND (r.Is_Active = 1)
								  AND (r.Branch_ID = @Property_ID OR @Property_ID = -1)
								  AND (rd.Serial_No = @Serialno OR @Serialno = '-1')
								  AND (CONVERT(DATE,r.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
								  AND (rd.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CAST(@CategoryID AS BIGINT)))) OR @CategoryID = '-1')
							ORDER BY 4 
					   SELECT @@ROWCOUNT AS Total
		END
	
	ELSE IF @Transction = '4'
							BEGIN
		
									SELECT 
									  DISTINCT
			  
									  im.Transaction_ID 'Rec_Transaction_ID', 
									  '' Iss_Transaction_ID,
									  SBM.Branch_Name,
									  r.Receipt_Date 'Date',
									  Case when r.DocumentTR_ID ='Purchase' Then 'Receipt' else r.Document_ID end AS 'Document',
									  dbo.GET_CUSTOMER_NAME(r.Origin_Type,r.Origin_ID) AS ID,
									  '' 'Segment',
									  '' 'Meal_Type', 
									  INV.Name 'Item_Name', 
									  rd.Serial_No, 
									  rd.Quantity  + ISNULL(rd.Tolerance_Quantity,0) 'Rec_Quantity',
									  0 AS Iss_Quantity,
									  rd.ID, 
									  r.Receipt_Date 'Date2', 
									  rd.Unit_Price, 
									  ((rd.Quantity  + ISNULL(rd.Tolerance_Quantity,0)) * rd.Unit_Price) As 'Total_Price' ,
									  r.Receipt_Date 'Checked_Date2'  

									FROM RECEIPT_MASTER r  
									INNER JOIN RECEIPT_DETAIL rd ON rd.Receipt_Master_ID = r.Receipt_Master_ID 			
									INNER JOIN inventory_setup_item_master INV ON INV.Item_ID = rd.Item_ID
									INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = r.Branch_ID
									INNER JOIN INVENTORY_setup_form_master ISFM ON ISFM.Form_ID = 4
									INNER JOIN ISSUE_MASTER im on im.Transaction_ID = r.Issue_Note_Transaction_ID
									WHERE  1 = 1
									  AND rd.Item_ID= INV.Item_ID
									  AND (r.Warehouse_ID = @Warehouse_ID OR @Warehouse_ID = '-1')
									  AND (r.DocumentTR_ID = 'Store Return')
									  AND (rd.Item_ID = @ItemID)
									  AND (r.Is_Active = 1)
									  AND (r.Branch_ID = @Property_ID OR @Property_ID = -1)
									  AND (CONVERT(DATE,r.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
									  AND (rd.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CAST(@CategoryID AS BIGINT)))) OR @CategoryID = '-1')
									  ORDER BY 4 
									  SELECT @@ROWCOUNT AS Total
							END

	ELSE IF @Transction = '36'
										BEGIN
											 SELECT 
												  DISTINCT
			  
												  '' Rec_Transaction_ID, 
												  r.Transaction_ID 'Iss_Transaction_ID', 
												  SBM.Branch_Name,
												  Case when r.Document_ID = 55 then 'Department Transfer' ELSE ISFM.Description END   'Document', 
												  dbo.GET_CUSTOMER_NAME(r.Issue_Type,r.Issue_ID) AS ID,
												  MPM.Meal_Period 'Segment',
												  MP.Meal_Type,
												  INV.Name 'Item_Name', 
												  sd.Serial_No, 
												  0 Rec_Quantity, 
												  sd.Quantity 'Iss_Quantity', 
												  sd.ID,r.Issue_Date 'Date2', 
												  sd.UnitPrice 'Unit_Price', 
												  (sd.Quantity  * sd.UnitPrice) As 'Total_Price',  
												  ISNULL(r.Checked_Date,r.Issue_Date) 'Checked_Date2'   
									FROM issue_master r  
									INNER JOIN issue_detail sd ON sd.Transaction_ID= r.Transaction_ID
									LEFT JOIN mrr_master MRR ON MRR.Transaction_ID = r.External_Ref_No1
									LEFT OUTER JOIN Meal_Period_Master MPM ON MPM.Meal_Period_ID = MRR.Meal_Period_ID
									LEFT OUTER JOIN Meal_Type MP ON MP.Meal_Type_ID = MRR.Meal_Type_ID
									LEFT OUTER JOIN PURCHASE_ORDER_MASTER POM ON POM.Transaction_ID = r.External_Ref_No1 
									LEFT OUTER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID AND POID.Item_ID = sd.Item_ID
									INNER JOIN inventory_setup_form_master ISFM ON ISFM.Form_ID = 36
									INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = r.Branch_ID
									INNER JOIN inventory_setup_item_master INV ON INV.Item_ID = sd.Item_ID
									WHERE  1 = 1
												  AND sd.Item_ID = INV.Item_ID
												  AND (r.Warehouse_ID = @Warehouse_ID OR @Warehouse_ID = '-1')
												  AND (Convert(Nvarchar(255),r.Document_ID) = @DocumentTRID OR @DocumentTRID = '-1')
												  AND (MPM.Meal_Period_ID = @Segment OR @Segment = '-1')
												  AND (sd.Item_ID = @ItemID)
												  AND (r.Is_Active = 1)
												  AND (r.Branch_ID = @Property_ID OR @Property_ID = -1)
												  AND (sd.Serial_No = @Serialno OR @Serialno = '-1')
												  AND (CONVERT(DATE,r.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
												  AND (sd.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CAST(@CategoryID AS BIGINT)))) OR @CategoryID = '-1')
									ORDER BY 4 
									 SELECT @@ROWCOUNT AS Total
								END
	ELSE IF @Transction = '7'

	BEGIN
										SELECT 
												  DISTINCT
			  
												  '' Rec_Transaction_ID, 
												  rm.Transaction_ID 'Iss_Transaction_ID', 
												  SBM.Branch_Name,
												  r.Issue_Date 'Date', 
												  'Purchase Return'   'Document', 
												  dbo.GET_CUSTOMER_NAME(r.Issue_Type,r.Issue_ID) AS ID,
												  '' 'Segment',
												  '' as Meal_Type,
												  INV.Name 'Item_Name', 
												  sd.Serial_No, 
												  0 Rec_Quantity, 
												  sd.Quantity 'Iss_Quantity', 
												  sd.ID,r.Issue_Date 'Date2', 
												  sd.UnitPrice 'Unit_Price', 
												  (sd.Quantity * sd.UnitPrice) As 'Total_Price',  
												  ISNULL(r.Checked_Date,r.Issue_Date) 'Checked_Date2'   
									FROM issue_master r  
									INNER JOIN issue_detail sd ON sd.Transaction_ID= r.Transaction_ID
									INNER JOIN inventory_setup_form_master ISFM ON ISFM.Form_ID = 36
									INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = r.Branch_ID
									INNER JOIN inventory_setup_item_master INV ON INV.Item_ID = sd.Item_ID
									INNER JOIN RECEIPT_MASTER rm on rm.Transaction_ID = r.Receipt_Transaction_ID
									WHERE  1 = 1
									AND sd.Item_ID = INV.Item_ID
									AND (r.Warehouse_ID = @Warehouse_ID OR @Warehouse_ID = '-1')
									AND (r.Document_ID = 7)
									AND (sd.Item_ID = @ItemID)
									AND (r.Is_Active = 1)
									AND (r.Branch_ID = @Property_ID OR @Property_ID = -1)
									AND (sd.Serial_No = @Serialno OR @Serialno = '-1')
									AND (CONVERT(DATE,r.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
									AND (sd.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CAST(@CategoryID AS BIGINT)))) OR @CategoryID = '-1')
									ORDER BY 4 
									SELECT @@ROWCOUNT AS Total
	END

	ELSE IF @Transction = '-1'
	BEGIN

			  SELECT 
			  DISTINCT
			  
              r.Transaction_ID 'Rec_Transaction_ID', 
              '' Iss_Transaction_ID,
			  SBM.Branch_Name,
			  r.Receipt_Date 'Date',
			  Case when r.DocumentTR_ID ='Purchase' Then 'Receipt' ELSE r.DocumentTR_ID   end AS 'Document',
              dbo.GET_CUSTOMER_NAME(r.Origin_Type,r.Origin_ID) AS ID,
			  '' 'Segment',
			  '' 'Meal_Type', 
              INV.Name 'Item_Name', 
              rd.Serial_No, 
              rd.Quantity + ISNULL(rd.Tolerance_Quantity,0) 'Rec_Quantity', '' Iss_Quantity,
			  rd.ID, 
              r.Receipt_Date 'Date2', 
              rd.Unit_Price, 
              ((rd.Quantity  + ISNULL(rd.Tolerance_Quantity,0)) * rd.Unit_Price) As 'Total_Price' ,
              r.Receipt_Date 'Checked_Date2'  

			FROM receipt_master r  
			INNER JOIN receipt_detail rd ON rd.Receipt_Master_ID = r.Receipt_Master_ID 
			LEFT JOIN RECEIPT_SOURCE_DETAIL RSD ON RSD.Receipt_Master_ID = r.Receipt_Master_ID 
			LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = RSD.PO_ID
			LEFT JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID AND rd.Item_ID = POID.Item_ID
			INNER JOIN inventory_setup_item_master INV ON INV.Item_ID = rd.Item_ID
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = r.Branch_ID
			INNER JOIN INVENTORY_setup_form_master ISFM ON ISFM.Form_ID = 35
			WHERE  1 = 1
              AND rd.Item_ID= INV.Item_ID
			  AND (r.Warehouse_ID = @Warehouse_ID OR @Warehouse_ID = '-1')
			  AND (r.DocumentTR_ID = @DocumentTRID OR @DocumentTRID = '-1')
			  AND (rd.Item_ID = @ItemID)
			  AND (r.Is_Active = 1)
			   AND (r.DocumentTR_ID <> 'Store Return')
			  AND (rd.Serial_No = @Serialno OR @Serialno  = '-1')
			  AND (r.Branch_ID = @Property_ID OR @Property_ID = -1)
			  AND (CONVERT(DATE,r.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
			  AND (rd.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CAST(@CategoryID AS BIGINT)))) OR @CategoryID = '-1')
	
	UNION ALL

				SELECT 
			  DISTINCT
			  
              r.Transaction_ID 'Rec_Transaction_ID', 
              '' Iss_Transaction_ID,
			  SBM.Branch_Name,
			  r.Receipt_Date 'Date',
			  Case when r.DocumentTR_ID ='Purchase' Then 'Receipt' else r.DocumentTR_ID  end AS 'Document',
              dbo.GET_CUSTOMER_NAME(r.Origin_Type,r.Origin_ID) AS ID,
			  '' 'Segment',
			  '' 'Meal_Type', 
              INV.Name 'Item_Name', 
              rd.Serial_No, 
              rd.Quantity  + ISNULL(rd.Tolerance_Quantity,0) 'Rec_Quantity', '' Iss_Quantity,
			  rd.ID, 
              r.Receipt_Date 'Date2', 
              rd.Unit_Price, 
              ((rd.Quantity  + ISNULL(rd.Tolerance_Quantity,0)) * rd.Unit_Price) As 'Total_Price' ,
              r.Receipt_Date 'Checked_Date2'  

			FROM RECEIPT_MASTER r  
			INNER JOIN RECEIPT_DETAIL rd ON rd.Receipt_Master_ID = r.Receipt_Master_ID 			
			INNER JOIN inventory_setup_item_master INV ON INV.Item_ID = rd.Item_ID
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = r.Branch_ID
			INNER JOIN INVENTORY_setup_form_master ISFM ON ISFM.Form_ID = 4
			WHERE  1 = 1
              AND rd.Item_ID= INV.Item_ID
			  AND (r.Warehouse_ID = @Warehouse_ID OR @Warehouse_ID = '-1')
			  AND (r.DocumentTR_ID = 'Store Return')
			  AND (rd.Item_ID = @ItemID)
			  AND (r.Is_Active = 1)
			  AND (r.Branch_ID = @Property_ID OR @Property_ID = -1)
			  AND (CONVERT(DATE,r.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
			  AND (rd.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CAST(@CategoryID AS BIGINT)))) OR @CategoryID = '-1')


	UNION ALL

		 SELECT 
			  DISTINCT
			  
              '' Rec_Transaction_ID, 
              r.Transaction_ID 'Iss_Transaction_ID', 
			  SBM.Branch_Name,
              r.Issue_Date 'Date', 
              Case when r.Document_ID = 55 then 'Department Transfer' ELSE ISFM.Description END   'Document', 
              dbo.GET_CUSTOMER_NAME(r.Issue_Type,r.Issue_ID) AS ID,
			  MPM.Meal_Period 'Segment',
			  MP.Meal_Type,
              INV.Name 'Item_Name', 
              sd.Serial_No, 
              '' Rec_Quantity, 
              sd.Quantity 'Iss_Quantity', 
              sd.ID,r.Issue_Date 'Date2', 
              sd.UnitPrice 'Unit_Price', 
              (sd.Quantity * sd.UnitPrice) As 'Total_Price',  
              r.Issue_Date 'Checked_Date2'   
			FROM issue_master r  
			INNER JOIN issue_detail sd ON sd.Transaction_ID= r.Transaction_ID
			LEFT JOIN mrr_master MRR ON MRR.Transaction_ID = r.External_Ref_No1
			LEFT OUTER JOIN Meal_Period_Master MPM ON MPM.Meal_Period_ID = MRR.Meal_Period_ID
			LEFT OUTER JOIN Meal_Type MP ON MP.Meal_Type_ID = MRR.Meal_Type_ID 
			LEFT OUTER JOIN PURCHASE_ORDER_MASTER POM ON POM.Transaction_ID = r.External_Ref_No1
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = r.Branch_ID
			LEFT OUTER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID AND POID.Item_ID = sd.Item_ID
			INNER JOIN inventory_setup_form_master ISFM ON ISFM.Form_ID = 36
			INNER JOIN inventory_setup_item_master INV ON INV.Item_ID = sd.Item_ID
			WHERE  1 = 1
			  AND sd.Item_ID = INV.Item_ID
			  AND (r.Warehouse_ID = @Warehouse_ID OR @Warehouse_ID = '-1')
			  AND (Convert(Nvarchar(255),r.Document_ID) = @DocumentTRID OR @DocumentTRID = '-1')
			  AND (MPM.Meal_Period_ID = @Segment OR @Segment = '-1')
			  AND (sd.Item_ID = @ItemID)
			  AND (r.Is_Active = 1)
			  and r.Document_ID <> 7
			  AND (sd.Serial_No = @Serialno OR @Serialno = '-1')
			  AND (r.Branch_ID = @Property_ID OR @Property_ID = -1)
			  AND (CONVERT(DATE,r.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
			  AND (sd.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CAST(@CategoryID AS BIGINT)))) OR @CategoryID = '-1')
			 

    UNION ALL

	
				SELECT 
							DISTINCT
			  
							'' Rec_Transaction_ID, 
							r.Transaction_ID 'Iss_Transaction_ID', 
							SBM.Branch_Name,
							r.Issue_Date 'Date', 
							'Purchase Return'   'Document', 
							dbo.GET_CUSTOMER_NAME(r.Issue_Type,r.Issue_ID) AS ID,
							'' 'Segment',
							'' as Meal_Type,
							INV.Name 'Item_Name', 
							sd.Serial_No, 
							0 Rec_Quantity, 
							sd.Quantity 'Iss_Quantity', 
							sd.ID,r.Issue_Date 'Date2', 
							sd.UnitPrice 'Unit_Price', 
							(sd.Quantity * sd.UnitPrice) As 'Total_Price',  
							ISNULL(r.Checked_Date,r.Issue_Date) 'Checked_Date2'   
			FROM issue_master r  
			INNER JOIN issue_detail sd ON sd.Transaction_ID= r.Transaction_ID
			INNER JOIN inventory_setup_form_master ISFM ON ISFM.Form_ID = 36
			INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = r.Branch_ID
			INNER JOIN inventory_setup_item_master INV ON INV.Item_ID = sd.Item_ID
			INNER JOIN RECEIPT_MASTER rm on rm.Transaction_ID = r.Receipt_Transaction_ID
			WHERE  1 = 1
			AND sd.Item_ID = INV.Item_ID
			AND (r.Warehouse_ID = @Warehouse_ID OR @Warehouse_ID = '-1')
			AND (Convert(Nvarchar(255),r.Document_ID) = @DocumentTRID OR @DocumentTRID = '-1')
			AND (sd.Item_ID = @ItemID)
			AND (r.Is_Active = 1)
			and r.Document_ID= 7
			AND (r.Branch_ID = @Property_ID OR @Property_ID = -1)
			AND (sd.Serial_No = @Serialno OR @Serialno = '-1')
			AND (CONVERT(DATE,r.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
			AND (sd.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CAST(@CategoryID AS BIGINT)))) OR @CategoryID = '-1')
									
									
	 ORDER BY 4 
	SELECT @@ROWCOUNT AS Total
	END
END