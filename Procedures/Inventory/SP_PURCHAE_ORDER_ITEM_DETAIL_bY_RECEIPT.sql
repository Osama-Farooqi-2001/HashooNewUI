IF OBJECTPROPERTY(object_id('SP_PURCHAE_ORDER_ITEM_DETAIL_bY_RECEIPT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHAE_ORDER_ITEM_DETAIL_bY_RECEIPT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose:
AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.     
   002		 30-10-2023		  ZA			  Optimizations.
   003		 21-11-2023		  ZA			  Applied Substring on Import Ref No Because of Limit Characters Limitation.

</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PURCHAE_ORDER_ITEM_DETAIL_bY_RECEIPT]
(
	@Purchase_Order_IDs    nVarchar(Max)
  ,	@Ware_House_ID        INT
)
     
   
AS
DECLARE @BranchType nvarchar(100)
,       @Count      int
,       @Index      int
,       @ItemID     Nvarchar(100)
,       @PoQuanitity money
,       @Is_Serealized bit
,       @Index1        int
,       @Count1        int
,       @Unit_Price     money
,       @Category_Name Nvarchar(Max)
,       @po_Item_Detail_ID int
,       @PO_Transaction_ID Nvarchar(Max)
,		@Gst_Tax			DECIMAL(18,2)

  BEGIN --1

		DECLARE @Purchase_order_Item_Detail Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iIs_Serialized     bit
					,    iItem_ID           Nvarchar(100)
					,    iPo_Quanitity      Money
					,    iUnit_Price        Money
					,    iPO_Item_Detail_ID int
					,    i_PO_Transaction_ID Nvarchar(100)
					,	 i_GstTax				DECIMAL(18,2)
					
				)
					 
         DECLARE @Purchase_Item_Detail Table
				(
						  iSNo					int IDENTITY(1,1)
					 ,    iIsSerialized			bit
					 ,    iItemID				Nvarchar(100)
					 ,    iPoQuanitity			Money
				     ,    iUnit_Price			Money
					 ,    iReceived_Qty			Money
					 ,    iPO_Item_Detail_ID	int
					 ,    i_PO_Transaction_ID	Nvarchar(100)					 
					 ,	  i_GstTax				DECIMAL(18,2)
				)
		   DECLARE @Purchase_Order_Master Table
				(
						 iSNo              int IDENTITY(1,1)
					 
					,    iPoID      int)

			BEGIN 
			         INSERT INTO @Purchase_Order_Master
                         (
                            iPoID
						 
                         )
                        SELECT string
                            FROM Value_Split(@Purchase_Order_IDs, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)     
			     END

		    SELECT @Category_Name = scm.Category_Name  
			FROM  SETUP_WAREHOUSE_DETAIL SWD
			INNER JOIN setup_warehouse_master swm 
			ON swm.Warehouse_ID= swd.Warehouse_ID
			INNER JOIN SETUP_CATEGORY_MASTER scm on scm.Category_ID = swd.Category_ID
			WHERE 1=1
			AND SWD.Warehouse_ID = @Ware_House_ID


		    INSERT INTO @Purchase_order_Item_Detail(iIs_Serialized,iItem_ID,iPo_Quanitity,iUnit_Price,iPO_Item_Detail_ID,i_PO_Transaction_ID, i_GstTax)


			SELECT isim.Is_Serialized ,isim.Item_ID,poid.Quantity,Poid.Unit_Price,poid.PO_Item_Detail_ID,pom.Transaction_ID, poid.Tax_Rate
			 FROM PURCHASE_ORDER_MASTER Pom
			INNER JOIN PURCHASE_ORDER_ITEM_DETAIL poid ON pom.Purchase_Order_ID = poid.Purchase_Order_ID
			INNER JOIN INVENTORY_setup_item_master isim ON isim.Item_ID = poid.Item_ID
			 INNER JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = isim.Category_ID
			 WHERE 1=1
			AND poid.Purchase_Order_ID in (SELECT iPoID FROM @Purchase_Order_Master)
			AND Root_Category_ID  IN  (
													select Category_ID
													from SETUP_CATEGORY_MASTER isim
													WHERE 1=1
													AND Root_Category_ID  IN (
																				SELECT Category_ID  
																				FROM  SETUP_WAREHOUSE_DETAIL SWD
																				INNER JOIN setup_warehouse_master swm 
																				ON swm.Warehouse_ID= swd.Warehouse_ID
																				WHERE 1=1
																				AND SWD.Warehouse_ID = @Ware_House_ID
																				)
												)
												ORDER BY Item_ID,Name
			 
			SELECT @Count  = COUNT(iSNo) FROM @Purchase_order_Item_Detail
                     
                     SELECT @Index = 1
                     IF @Count > 0
                      BEGIN --7  
                        WHILE (@Index <= @Count)
                         BEGIN --8

                                 SELECT @Is_Serealized = iIs_Serialized
								 ,		@ItemID  = iItem_ID 
								 ,		@PoQuanitity = iPo_Quanitity
								 ,		@Unit_Price = iUnit_Price
								 ,		@po_Item_Detail_ID = iPO_Item_Detail_ID
								 ,		@PO_Transaction_ID = i_PO_Transaction_ID
								 ,		@Gst_Tax = i_GstTax
										FROM @Purchase_order_Item_Detail  
										WHERE 1=1 and iSNo = @Index
								 --SELECT @ItemID = iItem_ID FROM @Purchase_order_Item_Detail  WHERE 1=1 and iSNo = @Index
								 --SELECT @PoQuanitity = iPo_Quanitity FROM @Purchase_order_Item_Detail  WHERE 1=1 and iSNo = @Index
                                 --SELECT @Unit_Price = iUnit_Price FROM @Purchase_order_Item_Detail  WHERE 1=1 and iSNo = @Index
								 --SELECT @po_Item_Detail_ID = iPO_Item_Detail_ID FROM @Purchase_order_Item_Detail  WHERE 1=1 and iSNo = @Index
								 --SELECT @PO_Transaction_ID = i_PO_Transaction_ID FROM @Purchase_order_Item_Detail  WHERE 1=1 and iSNo = @Index
								 --SELECT @Gst_Tax = i_GstTax FROM @Purchase_order_Item_Detail  WHERE 1=1 and iSNo = @Index
							IF @Is_Serealized = 0
							
							BEGIN
							   INSERT INTO @Purchase_Item_Detail (iIsSerialized,iItemID,iPoQuanitity,iUnit_Price,iReceived_Qty,iPO_Item_Detail_ID,i_PO_Transaction_ID,i_GstTax)
							   Values(@Is_Serealized,@ItemID,@PoQuanitity,@Unit_Price,0,@po_Item_Detail_ID,@PO_Transaction_ID,@Gst_Tax)
							END

							ELSE
						     
							SELECT @Count1 = iPo_Quanitity
							 FROM @Purchase_order_Item_Detail  
							 WHERE 1=1 and iSNo = @Index
							 
							 SELECT @Index1 = 1
								 IF @Count1 > 0
								  BEGIN --1  
									WHILE (@Index1 <= @Count1)
									 BEGIN --2
										 IF @Is_Serealized = 1
										 BEGIN
										   INSERT INTO @Purchase_Item_Detail (iIsSerialized,iItemID,iPoQuanitity,iUnit_Price,iReceived_Qty,iPO_Item_Detail_ID,i_PO_Transaction_ID,i_GstTax)
										   Values(@Is_Serealized,@ItemID,CASE WHEN @Index1 = 1 THEN @PoQuanitity ELSE @PoQuanitity - (@Index1-1) END,@Unit_Price,1,@po_Item_Detail_ID,@PO_Transaction_ID,@Gst_Tax)
										  END 										  
									   SET @Index1 = @Index1 + 1
									 END --2
								 END --1
									 
                           SET @Index = @Index + 1
                         END --8
                     END --7


					 ;WITH GetPreRecQuantity as (SELECT distinct  SUM(ISNULL((RD.Quantity),0))  as Quantity,rd.Item_ID,POM.Transaction_ID,POID.PO_Item_Detail_ID--,RSD.MPR_ID
											FROM  dbo.RECEIPT_DETAIL RD 
											--LEFT OUTER JOIN dbo.RECEIPT_SOURCE_DETAIL RSD  ON RSD.Receipt_Master_ID = RD.Receipt_Master_ID
											INNER JOIN RECEIPT_MASTER rm ON rm.Receipt_Master_ID = rd.Receipt_Master_ID and rm.Is_Active = 1 AND RM.Warehouse_ID = @Ware_House_ID
											INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.PO_Item_Detail_ID = Rd.PO_Item_Detail_ID
											INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = poid.Purchase_Order_ID
											WHERE  1=1
											AND POM.Purchase_Order_ID IN (SELECT iPoID FROM @Purchase_Order_Master) group by rd.Item_ID,POM.Transaction_ID,POID.PO_Item_Detail_ID)
				                               

                   ,GetAllReceiptQty as (	SELECT SUM(id.Quantity) AS RetQuantity , id.Item_ID 											
											FROM ISSUE_MASTER im
											INNER JOIN ISSUE_DETAIL id ON im.Transaction_ID	= id.Transaction_ID
											WHERE 1=1
											AND Receipt_Transaction_ID IN (	select Transaction_ID 
																			from RECEIPT_SOURCE_DETAIL rsd 
																			inner join RECEIPT_MASTER rm on rm.Receipt_Master_ID = rsd.Receipt_Master_ID
																			where PO_ID in (SELECT iPoID FROM @Purchase_Order_Master))
										   AND (im.Is_Active = 1)
										   AND (im.Checked_By IS NOT NULL OR Checked_By <> '')
										   AND (IM.Warehouse_ID = @Ware_House_ID)
										   AND (im.Issue_Type = 'S')
										   GROUP BY id.Item_ID)
				,	GetAllData AS (
										 SELECT  iSNo     as  UniqueID 
										 ,       iSNo     as  SNo        
										 ,    CASE WHEN  iIsSerialized = 1 THEN 'Yes' ELSe 'No'END as Is_Serialized
										 ,    iItemID       as Item_ID    
										 ,    CAST(iPoQuanitity AS INT)   as Ordered_Quantity 
										 ,    ism.Name as Item_Name
										 ,	 CASE WHEN ISNULL(ism.Is_Store_Item,0) = 1 THEN 'Stock' ELSE 'Non-Stock' END AS Stock_Item
										 ,    ism.Description 
										 ,    CAST(iUnit_Price AS DECIMAL(18,2)) as Unit_Price
										 ,    CAST(iReceived_Qty AS DECIMAL(18,2)) * CAST(iUnit_Price AS DECIMAL(18,2)) as Total_Value
										 --	  Changes by Owais 23-01-2019
										 ,    ISNULL((iPoQuanitity - prq.Quantity) + (iReceived_Qty + ISNUll(q.RetQuantity,0)), iPoQuanitity)  as POBalanceQty 
										 ,    iReceived_Qty AS iReceived_Qty
										 --,    CAST(iReceived_Qty AS INT) AS iReceived_Qty
										 ,    '' Serial_No
										 ,    0.00 Tolerance_Qty
										 ,	  0.00 AS Rejected_Qty
										 ,    CAST(ISNULL(pid.i_GstTax,0.00) AS DECIMAL(18,2)) as GstTax
										 ,	  '' AS Remarks
										 ,    0.00 AS TotalPer
										 ,    0.00 AS TotalTaxValue					 
										 ,	  ism.Measurement_Type
										 ,    '' Manufacturing_Date
										 ,    '' Expiry_Date
										 ,    '' Warranty_Period
										 ,   @Category_Name AS Category_Name
										 ,   iPO_Item_Detail_ID
										 ,	 i_PO_Transaction_ID					 

										 FROM @Purchase_Item_Detail pid
										 INNER JOIN INVENTORY_setup_item_master  ism ON ism.Item_ID = pid.iItemID 
										 LEFT JOIN GetPreRecQuantity prq ON prq.Item_ID = ism.Item_ID and pid.i_PO_Transaction_ID = prq.Transaction_ID and pid.iPO_Item_Detail_ID = prq.PO_Item_Detail_ID
										 LEFT JOIN GetAllReceiptQty q on q.Item_ID=  pid.iItemID
										 WHERE 1=1
										 GROUP BY 
													iSNo
											,		iIsSerialized
											,		iItemID
											,		iPoQuanitity
											,		Name
											,		ism.Description 
											,		iUnit_Price
											,		iReceived_Qty
											,		ism.Measurement_Type
											,		prq.Quantity
											,		iPO_Item_Detail_ID
											,		i_PO_Transaction_ID
											,		i_GstTax
											,		ism.Is_Store_Item
											,       q.RetQuantity
													HAVING SUM(ISNULL(pid.iPoQuanitity,0)+ ISNUll(q.RetQuantity,0)) - SUM(ISNULL(prq.Quantity,0)) > 0

						)

						SELECT * FROM GetAllData

						SELECT
						SUBSTRING(ISNULL(Import_Ref_No,''),1,20) AS RFQNo
						FROM PURCHASE_ORDER_MASTER
						WHERE 1=1
						AND Purchase_Order_ID IN (SELECT iPoID FROM @Purchase_Order_Master)

   END --1
GO