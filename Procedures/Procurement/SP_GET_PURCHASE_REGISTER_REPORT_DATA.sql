USE [PSL]
GO

/****** Object:  StoredProcedure [dbo].[SP_GET_PURCHASE_REGISTER_REPORT_DATA]    Script Date: 9/13/2024 3:15:01 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Reshma Adil>
-- Create date: <Create Date,9-9-2024,>
-- Description:	<Description, TO Get Purchase Register Data,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_GET_PURCHASE_REGISTER_REPORT_DATA]
	
	    @FromDate		DATETIME = NULL
,		@ToDate			DATETIME = NULL
,		@StartRecord	INT
,       @Supplier_ID	varchar(25)
,       @Store_ID       varchar(25)
,       @Property_ID    varchar(25)
AS
BEGIN
	 DECLARE @PageSize			INT

		SELECT @PageSize = Page_Size
		FROM SETUP_PAGING_MASTER
		WHERE 
		1 = 1
		AND Form_Id = 319
		
					IF @FromDate IS NULL OR @FromDate = ''
					BEGIN
						SELECT @FromDate = '1/1/1990'
					END

					IF @ToDate IS NULL OR @ToDate =''
					BEGIN
						SELECT @ToDate = '1/1/2999'
					END 

					;WITH DATA AS
	(
		SELECT DISTINCT
		  srm.Supplier_Name		
       ,  swm.Warehouse_Name as Store
       ,  RM.Transaction_ID AS [Delivery Note]
       ,  FORMAT(rm.Make_Date, 'dd/MM/yyyy') As Delivery_Date	   
       ,  FORMAT(POM.Prepared_Date, 'dd/MM/yyyy') As [Order Date] --PO DATE   	  
       ,   INV.Item_ID AS [Article No]
       ,   INV.Name AS [Article]  
       ,   INV.Measurement_Type As Unit
       ,    RD.Quantity   as QTY
       ,    POID.Unit_Price AS Price
       ,    POM.Transaction_ID As [Order No]  --
       ,    arm.Transaction_ID As [Request No] --PR number      
       ,    POM.Prepared_By_ID AS [User]
       ,    0 [Last Purchase Price]   
       ,    '' AS [Last Receiving Date]
	   ,    RD.Total_Value AS [Total Price]
      
              FROM RECEIPT_MASTER RM
			  inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
			  inner join Supplier_Request_Master srm on srm.Supplier_ID=  rm.Origin_ID
			  inner join setup_warehouse_master swm on swm.Warehouse_ID = rm.Warehouse_ID
			  inner join PURCHASE_ORDER_MASTER pom on pom.Transaction_ID = rd.Source_Transaction_ID
			  inner join PURCHASE_ORDER_ITEM_DETAIL poid on poid.Purchase_Order_ID=  pom.Purchase_Order_ID and poid.Item_ID=  rd.Item_ID and poid.PO_Item_Detail_ID = rd.PO_Item_Detail_ID
			  inner join INVENTORY_setup_item_master inv on inv.Item_ID = rd.Item_ID
              inner join ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER arm on arm.Transaction_ID = poid.Source_Transaction_ID

              WHERE 1=1            
			  and rm.DocumentTR_ID=  'Purchase'
			--  and rm.Transaction_ID= 'PSLRN2324049831'
              AND (CONVERT(DATE,POM.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
			  AND (srm.Supplier_ID = @Supplier_ID OR @Supplier_ID = '' OR @Supplier_ID IS NULL)
			   AND (swm.Warehouse_ID = @Store_ID OR @Store_ID = '' OR @Store_ID IS NULL)			  
				AND (POM.Branch_ID = @Property_ID OR @Property_ID = '' OR @Property_ID IS NULL)
		)	
		,	GetData as(
		
						select COUNT(*) AS Count
					,	(						
							
							SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize 
							FROM data dt 
							
						)					
						SELECT * 
						FROM DATA dd 						
						CROSS JOIN GetData 
						ORDER BY dd.[Delivery Note] DESC OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);					

						END
GO


