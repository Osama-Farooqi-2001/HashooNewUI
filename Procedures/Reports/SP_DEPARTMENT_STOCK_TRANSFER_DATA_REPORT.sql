IF OBJECTPROPERTY(OBJECT_ID('SP_DEPARTMENT_STOCK_TRANSFER_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_DEPARTMENT_STOCK_TRANSFER_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to SP_DEPARTMENT_STOCK_TRANSFER_DATA_REPORT

NJ = NADMAN JADI
ZA = ZUHAIR ALI

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       27-11-2019       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DEPARTMENT_STOCK_TRANSFER_DATA_REPORT]

		      @Form_ID                          INT
       ,      @From_Date                        DATETIME = NULL
       ,      @To_Date                          DATETIME = NULL
       ,      @startRowIndex					INT
	   ,	  @Property_ID						INT
	   ,	  @Closed							INT
	   ,	  @FromCostCentre_ID				INT
	   ,	  @ToCostCentre_ID					INT
	   ,	  @MajorGroupCategory_ID			INT
	   ,	  @Store_ID							INT

AS
BEGIN

DECLARE	@pageSize								INT
,		@Department								INT
,		@Start_Date_Current_Month				DATETIME

	   IF @From_Date IS NULL OR @From_Date = ''
       BEGIN
              SELECT @From_Date = '1/1/1990'
       END

       IF @To_Date IS NULL OR @To_Date =''
       BEGIN
              SELECT @To_Date = '1/1/2999'
       END;

	   SELECT @Start_Date_Current_Month = DATEADD(mm, DATEDIFF(mm, 0, @To_Date), 0)

IF @MajorGroupCategory_ID = 1
BEGIN
					
				;WITH Opening_Stock_Qty AS
					(
						
								SELECT DISTINCT
								SCM.Category_ID
							,	SUM(ISNULL(ISD.Unit_Price,0.00) * ISNULL(ISD.Stock_Quantity,0.00)) AS OS_Total_Value
							,	SUM(ISNULL(Stock_Quantity,0)) AS Stock_Quantity
								FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
								INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID								
								INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = ISD.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = INV.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID 
								INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
								INNER JOIN SETUP_WAREHOUSE_DETAIL WD ON WD.Category_ID = SCMM.Category_ID
								INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = WD.Warehouse_ID
								WHERE 1=1
								AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,DATEADD(MONTH, -1, CONVERT(DATE, @From_Date))) AND CONVERT(DATE,@From_Date)								
								AND ISM.Is_Active = 1
								AND ISM.Is_Closed = 1
								AND ISM.Property_ID = @Property_ID
								AND (SWM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND ISM.Department_ID = @ToCostCentre_ID
								GROUP BY SCM.Category_ID
					),

					StoreReturn AS
							  (
									SELECT
									SUM(Quantity) AS StoreReturnQty
								,	RD.Item_ID
								,	SUM(Quantity * Unit_Price) AS TotalStoreReturn
									FROM RECEIPT_DETAIL RD
									LEFT JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
									INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = RD.Item_ID
									WHERE 1=1
									AND (RM.DocumentTR_ID = 'Store Return')									
									AND (RM.Origin_Type = 'D')
									AND (RM.Is_Active = 1)
									AND (RM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
									AND (RM.Origin_ID = @ToCostCentre_ID)
									AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
									AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')								
									AND (CONVERT(DATE, RM.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
									GROUP BY RD.Item_ID

							  ),

					Issued_Qty AS (

								SELECT DISTINCT
								SCM.Category_ID
							,	SUM(ISNULL(ID.UnitPrice,0.00) * ISNULL(ID.Quantity,0.00)) AS TotalIssueValue
							,	SUM(ISNULL(ID.Quantity,0)) AS Issue_Quantity
								FROM ISSUE_DETAIL ID
								INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID AND IMS.Document_ID = 3
								INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = ID.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = INV.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID  
								WHERE 1=1
								AND CONVERT(DATE,IMS.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date)
								AND IMS.Is_Active = 1
								AND (IMS.Checked_By <> '' AND IMS.Checked_By IS NOT NULL)
								AND IMS.Branch_ID = @Property_ID
								AND (IMS.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND IMS.Issue_ID = @ToCostCentre_ID		
								AND ims.Issue_Type = 'D'	
								GROUP BY SCM.Category_ID			
					),

					TransferByDepartment AS (

								SELECT DISTINCT
								SCM.Category_ID
							,	SUM(ISNULL(ID.UnitPrice,0.00) * ISNULL(ID.Quantity,0.00)) AS TotalIssueValue
							,	SUM(ISNULL(ID.Quantity,0)) AS Issue_Quantity
							,	IMS.Checked_By
								FROM ISSUE_DETAIL ID
								INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID AND IMS.Document_ID = 55
								INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = ID.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = INV.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID  
								WHERE 1=1
								AND CONVERT(DATE,IMS.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date)
								AND IMS.Is_Active = 1
								AND (IMS.Checked_By <> '' AND IMS.Checked_By IS NOT NULL)
								AND IMS.Branch_ID = @Property_ID
								AND (IMS.Issue_ID = @ToCostCentre_ID)
								AND (IMS.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND (IMS.From_Department_ID = @FromCostCentre_ID OR @FromCostCentre_ID = -1)
								AND ims.Issue_Type = 'D'
								GROUP BY SCM.Category_ID, IMS.Checked_By
					),
					
					ClosingStockQuantity AS
					(

								SELECT DISTINCT
								SCM.Category_ID
							,	SUM(ISNULL(ISD.Unit_Price,0.00) * ISNULL(ISD.Stock_Quantity,0.00)) AS TotalClosingStockTotalValue
							,	SUM(ISNULL(Stock_Quantity,0)) AS TotalClosingStockValue
								FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
								INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID							
								INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = ISD.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = INV.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID  	
								INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
								INNER JOIN SETUP_WAREHOUSE_DETAIL WD ON WD.Category_ID = SCMM.Category_ID
								INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = WD.Warehouse_ID
								WHERE 1=1
								AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@To_Date)								
								AND ISM.Is_Active = 1
								AND ISM.Is_Closed = 1
								AND ISM.Property_ID = @Property_ID								
								AND ISM.Department_ID = @ToCostCentre_ID
								AND (SWM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								GROUP BY SCM.Category_ID

					),

					DATA AS (

								SELECT DISTINCT
								SCM.Category_Name AS Major_Group_Category
							,	'' AS Item_Group
							,	'' AS Article
							,	CAST(ISNULL(OSQ.Stock_Quantity,0.00) AS DECIMAL(18,2))   AS OpeningStockQuantity
							,	CAST(ISNULL(OSQ.OS_Total_Value,0.00) AS DECIMAL(18,2))   AS OpeningStockTotalValue
							,	CAST(ISNULL(IQ.Issue_Quantity,0.00) - ISNULL(ST.StoreReturnQty,0.00) AS DECIMAL(18,2)) AS TransferByStoreQuantity
							,	CAST(ISNULL(IQ.TotalIssueValue,0.00) - ISNULL(ST.TotalStoreReturn,0.00) AS DECIMAL(18,2)) AS TransferByStoreTotalValue
							,	CAST(ISNULL(TBD.Issue_Quantity,0.00) AS DECIMAL(18,2))   AS TransferByDepartmentQuantity
							,	CAST(ISNULL(TBD.TotalIssueValue,0.00) AS DECIMAL(18,2))  AS TransferByDepartmentTotalValue							
							,	CAST((ISNULL(OSQ.Stock_Quantity,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.Issue_Quantity,0.00) - ISNULL(ST.StoreReturnQty,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.Issue_Quantity,0.00)) AS DECIMAL(18,2)) AS TotalReceivingQuantity
							,	CAST((ISNULL(OSQ.OS_Total_Value,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.TotalIssueValue,0.00) - ISNULL(ST.TotalStoreReturn,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.TotalIssueValue,0.00)) AS DECIMAL(18,2))  AS TotalReceivingTotalValue
							,	CAST(ISNULL(CSQ.TotalClosingStockValue,0.00) AS DECIMAL(18,2)) AS TotalClosingStockQuantity
							,	CAST(ISNULL(CSQ.TotalClosingStockTotalValue,0.00) AS DECIMAL(18,2)) AS TotalClosingStockTotalValue
							,	CAST((ISNULL(OSQ.Stock_Quantity,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.Issue_Quantity,0.00) - ISNULL(ST.StoreReturnQty,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.Issue_Quantity,0.00)) AS DECIMAL(18,2)) - CAST(ISNULL(CSQ.TotalClosingStockValue,0.00) AS DECIMAL(18,2)) AS TotalConsumedQuantity
							,	CAST((ISNULL(OSQ.OS_Total_Value,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.TotalIssueValue,0.00) - ISNULL(ST.TotalStoreReturn,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.TotalIssueValue,0.00)) AS DECIMAL(18,2))	- CAST(ISNULL(CSQ.TotalClosingStockTotalValue,0.00)	AS DECIMAL(18,2)) AS COGS
							,	CASE WHEN TBD.Checked_By = '' OR TBD.Checked_By IS NULL THEN 0 ELSE 1 END AS Closed
								FROM INVENTORY_setup_item_master ISM

								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
								LEFT JOIN Opening_Stock_Qty OSQ ON OSQ.Category_ID = SCM.Category_ID
								LEFT JOIN Issued_Qty IQ ON IQ.Category_ID = SCM.Category_ID
								LEFT JOIN ClosingStockQuantity CSQ ON CSQ.Category_ID = SCM.Category_ID
								LEFT JOIN TransferByDepartment TBD ON TBD.Category_ID = SCM.Category_ID
								INNER JOIN ISSUE_DETAIL ID ON ID.Item_ID = ISM.Item_ID
								INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
								LEFT JOIN StoreReturn ST ON ST.Item_ID = ISM.Item_ID
								
								WHERE 1=1

								AND IM.Is_Active = 1 								
								AND IM.Branch_ID = @Property_ID
								AND (IM.Issue_ID = @ToCostCentre_ID)
								AND (IM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
								AND (IM.From_Department_ID = @FromCostCentre_ID OR @FromCostCentre_ID = -1)
							)
						
								SELECT * FROM DATA						
								WHERE 1=1
								ORDER BY DATA.Major_Group_Category ASC
		END

IF @MajorGroupCategory_ID = 2
BEGIN

					;WITH Opening_Stock_Qty AS
					(
						
								SELECT DISTINCT
								CM.Category_ID AS Item_Group
							,	SCM.Category_ID AS Major_Group
							,	SUM(ISNULL(ISD.Unit_Price,0.00) * ISNULL(ISD.Stock_Quantity,0.00)) AS OS_Total_Value
							,	SUM(ISNULL(Stock_Quantity,0)) AS Stock_Quantity
								FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
								INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID								
								INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = ISD.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = INV.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID 
								INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
								INNER JOIN SETUP_WAREHOUSE_DETAIL WD ON WD.Category_ID = SCMM.Category_ID
								INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = WD.Warehouse_ID
								WHERE 1=1
								AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,DATEADD(MONTH, -1, CONVERT(DATE, @From_Date))) AND CONVERT(DATE,@From_Date)								
								AND ISM.Is_Active = 1
								AND ISM.Is_Closed = 1
								AND ISM.Property_ID = @Property_ID
								AND (SWM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND ISM.Department_ID = @ToCostCentre_ID
								GROUP BY SCM.Category_ID,CM.Category_ID
					),

					StoreReturn AS
							  (
									SELECT
									SUM(Quantity) AS StoreReturnQty
								,	RD.Item_ID
								,	SUM(Quantity * Unit_Price) AS TotalStoreReturn
									FROM RECEIPT_DETAIL RD
									LEFT JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
									INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = RD.Item_ID
									WHERE 1=1
									AND (RM.DocumentTR_ID = 'Store Return')									
									AND (RM.Origin_Type = 'D')
									AND (RM.Is_Active = 1)
									AND (RM.Origin_ID = @ToCostCentre_ID)
									AND (RM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
									AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
									AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')								
									AND (CONVERT(DATE, RM.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
									GROUP BY RD.Item_ID

							  ),

					Issued_Qty AS (

								SELECT DISTINCT
								CM.Category_ID AS Item_Group
							,	SCM.Category_ID AS Major_Group
							,	SUM(ISNULL(ID.UnitPrice,0.00) * ISNULL(ID.Quantity,0.00)) AS TotalIssueValue
							,	SUM(ISNULL(ID.Quantity,0)) AS Issue_Quantity
								FROM ISSUE_DETAIL ID
								INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID AND IMS.Document_ID = 3
								INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = ID.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = INV.Category_ID	
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID 
								WHERE 1=1
								AND CONVERT(DATE,IMS.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date)
								AND IMS.Is_Active = 1
								AND (IMS.Checked_By <> '' OR IMS.Checked_By IS NOT NULL)
								AND IMS.Branch_ID = @Property_ID
								AND IMS.Issue_ID = @ToCostCentre_ID		
								AND ims.Issue_Type = 'D'
								AND (IMS.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								GROUP BY SCM.Category_ID,CM.Category_ID						
					),

					TransferByDepartment AS (

								SELECT DISTINCT
								CM.Category_ID AS Item_Group
							,	SCM.Category_ID AS Major_Group
							,	SUM(ISNULL(ID.UnitPrice,0.00) * ISNULL(ID.Quantity,0.00)) AS TotalIssueValue
							,	SUM(ISNULL(ID.Quantity,0)) AS Issue_Quantity
							,	IMS.Checked_By
								FROM ISSUE_DETAIL ID
								INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID AND IMS.Document_ID = 55
								INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = ID.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = INV.Category_ID	 
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID 
								WHERE 1=1
								AND CONVERT(DATE,IMS.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date)
								AND IMS.Is_Active = 1
								AND (IMS.Checked_By <> '' OR IMS.Checked_By IS NOT NULL)
								AND IMS.Branch_ID = @Property_ID
								AND (IMS.Issue_ID = @ToCostCentre_ID)
								AND (IMS.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND (IMS.From_Department_ID = @FromCostCentre_ID OR @FromCostCentre_ID = -1)
								AND ims.Issue_Type = 'D'
								GROUP BY SCM.Category_ID,CM.Category_ID, IMS.Checked_By
					),
					
					ClosingStockQuantity AS
					(

								SELECT DISTINCT
								CM.Category_ID AS Item_Group
							,	SCM.Category_ID AS Major_Group
							,	SUM(ISNULL(ISD.Unit_Price,0.00) * ISNULL(ISD.Stock_Quantity,0.00)) AS TotalClosingStockTotalValue
							,	SUM(ISNULL(Stock_Quantity,0)) AS TotalClosingStockValue
								FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
								INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID							
								INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = ISD.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = INV.Category_ID 
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID 
								INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
								INNER JOIN SETUP_WAREHOUSE_DETAIL WD ON WD.Category_ID = SCMM.Category_ID
								INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = WD.Warehouse_ID
								WHERE 1=1
								AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@To_Date)								
								AND ISM.Is_Active = 1
								AND ISM.Is_Closed = 1
								AND ISM.Property_ID = @Property_ID
								AND (SWM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND ISM.Department_ID = @ToCostCentre_ID
								GROUP BY SCM.Category_ID,CM.Category_ID
					),

					DATA AS (

								SELECT DISTINCT
								SCM.Category_Name AS Major_Group_Category
							,	CM.Category_Name AS Item_Group
							,	'' AS Article
							,	CAST(ISNULL(OSQ.Stock_Quantity,0.00) AS DECIMAL(18,2)) AS OpeningStockQuantity
							,	CAST(ISNULL(OSQ.OS_Total_Value,0.00) AS DECIMAL(18,2)) AS OpeningStockTotalValue
							,	CAST(ISNULL(IQ.Issue_Quantity,0.00) - ISNULL(ST.StoreReturnQty,0.00) AS DECIMAL(18,2)) AS TransferByStoreQuantity
							,	CAST(ISNULL(IQ.TotalIssueValue,0.00) - ISNULL(ST.TotalStoreReturn,0.00) AS DECIMAL(18,2)) AS TransferByStoreTotalValue
							,	CAST(ISNULL(TBD.Issue_Quantity,0.00) AS DECIMAL(18,2)) AS TransferByDepartmentQuantity
							,	CAST(ISNULL(TBD.TotalIssueValue,0.00) AS DECIMAL(18,2)) AS TransferByDepartmentTotalValue							
							,	CAST((ISNULL(OSQ.Stock_Quantity,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.Issue_Quantity,0.00)) - ISNULL(ST.StoreReturnQty,0.00) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.Issue_Quantity,0.00)) AS DECIMAL(18,2)) AS TotalReceivingQuantity
							,	CAST((ISNULL(OSQ.OS_Total_Value,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.TotalIssueValue,0.00)) - ISNULL(ST.TotalStoreReturn,0.00) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.TotalIssueValue,0.00)) AS DECIMAL(18,2))  AS TotalReceivingTotalValue
							,	CAST(ISNULL(CSQ.TotalClosingStockValue,0.00) AS DECIMAL(18,2)) AS TotalClosingStockQuantity
							,	CAST(ISNULL(CSQ.TotalClosingStockTotalValue,0.00) AS DECIMAL(18,2)) AS TotalClosingStockTotalValue
							,	CAST((ISNULL(OSQ.Stock_Quantity,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.Issue_Quantity,0.00)) - ISNULL(ST.StoreReturnQty,0.00) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.Issue_Quantity,0.00)) AS DECIMAL(18,2)) - CAST(ISNULL(CSQ.TotalClosingStockValue,0.00) AS DECIMAL(18,2)) AS TotalConsumedQuantity
							,	CAST((ISNULL(OSQ.OS_Total_Value,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.TotalIssueValue,0.00)) - ISNULL(ST.TotalStoreReturn,0.00) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.TotalIssueValue,0.00)) AS DECIMAL(18,2))	- CAST(ISNULL(CSQ.TotalClosingStockTotalValue,0.00)	AS DECIMAL(18,2)) AS COGS
							,	CASE WHEN TBD.Checked_By = '' OR TBD.Checked_By IS NULL THEN 0 ELSE 1 END AS Closed
								FROM INVENTORY_setup_item_master ISM

								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
								LEFT JOIN Opening_Stock_Qty OSQ ON OSQ.Item_Group = CM.Category_ID
								LEFT JOIN Issued_Qty IQ ON IQ.Item_Group = CM.Category_ID
								LEFT JOIN ClosingStockQuantity CSQ ON CSQ.Item_Group = CM.Category_ID
								LEFT JOIN TransferByDepartment TBD ON TBD.Item_Group = CM.Category_ID
								INNER JOIN ISSUE_DETAIL ID ON ID.Item_ID = ISM.Item_ID
								INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
								LEFT JOIN StoreReturn ST ON ST.Item_ID = ISM.Item_ID

								WHERE 1=1

								AND IM.Is_Active = 1 
								AND IM.Branch_ID = @Property_ID
								AND (IM.Issue_ID = @ToCostCentre_ID)
								AND (IM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
								AND (IM.From_Department_ID = @FromCostCentre_ID OR @FromCostCentre_ID = -1)
							)											

								SELECT * FROM DATA						
								WHERE 1=1
								ORDER BY DATA.Major_Group_Category, DATA.Item_Group ASC						
		END

IF @MajorGroupCategory_ID = 3 OR @MajorGroupCategory_ID = -1
BEGIN

					;WITH Opening_Stock_Qty AS
					(
						
								SELECT DISTINCT
								ISD.Item_ID
							,	SUM(ISNULL(ISD.Unit_Price * ISD.Stock_Quantity,0.00)) AS OS_Total_Value
							,	SUM(ISNULL(Stock_Quantity,0)) AS Stock_Quantity							
								FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
								INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID
								INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = ISD.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = INV.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID 
								INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
								INNER JOIN SETUP_WAREHOUSE_DETAIL WD ON WD.Category_ID = SCMM.Category_ID
								INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = WD.Warehouse_ID
								WHERE 1=1
								AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,DATEADD(MONTH, -1, CONVERT(DATE, @From_Date))) AND CONVERT(DATE,@From_Date)
								AND ISM.Is_Active = 1
								AND ISM.Is_Closed = 1
								AND ISM.Property_ID = @Property_ID
								AND (SWM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND ISM.Department_ID = @ToCostCentre_ID
								GROUP BY ISD.Item_ID
					),

					StoreReturn AS
							  (
									SELECT
									SUM(Quantity) AS StoreReturnQty
								,	RD.Item_ID
								,	SUM(Quantity * Unit_Price) AS TotalStoreReturn
									FROM RECEIPT_DETAIL RD
									LEFT JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
									INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = RD.Item_ID
									WHERE 1=1
									AND (RM.DocumentTR_ID = 'Store Return')									
									AND (RM.Origin_Type = 'D')
									AND (RM.Is_Active = 1)
									AND (RM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
									AND (RM.Origin_ID = @ToCostCentre_ID)
									AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
									AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')								
									AND (CONVERT(DATE, RM.Receipt_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
									GROUP BY RD.Item_ID

							  ),

					Issued_Qty AS (

								SELECT DISTINCT
								ID.Item_ID
							,	SUM(ISNULL(ID.UnitPrice * ID.Quantity,0.00)) AS TotalIssueValue
							,	SUM(ISNULL(ID.Quantity,0)) AS Issue_Quantity
								FROM ISSUE_DETAIL ID
								INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID AND IMS.Document_ID = 3
								   
								WHERE 1=1
								AND CONVERT(DATE,IMS.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date)
								AND IMS.Is_Active = 1
								AND (IMS.Checked_By <> '' OR IMS.Checked_By IS NOT NULL)
								AND IMS.Branch_ID = @Property_ID
								AND (IMS.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND IMS.Issue_ID = @ToCostCentre_ID		
								AND IMS.Issue_Type = 'D'
								GROUP BY	ID.Item_ID
					),

					TransferByDepartment AS (

								SELECT DISTINCT
								ID.Item_ID
							,	SUM(ISNULL(ID.UnitPrice * ID.Quantity,0.00)) AS TotalIssueValue
							,	SUM(ISNULL(ID.Quantity,0)) AS Issue_Quantity
							,	IMS.Checked_By
								FROM ISSUE_DETAIL ID
								INNER JOIN ISSUE_MASTER IMS ON IMS.Transaction_ID = ID.Transaction_ID AND IMS.Document_ID = 55
								
								WHERE 1=1
								AND CONVERT(DATE,IMS.Issue_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date)
								AND IMS.Is_Active = 1
								AND (IMS.Checked_By <> '' OR IMS.Checked_By IS NOT NULL)
								AND IMS.Branch_ID = @Property_ID
								AND (IMS.Issue_ID = @ToCostCentre_ID)
								AND (IMS.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND (IMS.From_Department_ID = @FromCostCentre_ID OR @FromCostCentre_ID = -1)
								AND ims.Issue_Type = 'D'
								GROUP BY ID.Item_ID, IMS.Checked_By
					),


					ClosingStockQuantity AS
					(

								SELECT DISTINCT
								ISD.Item_ID
							,	SUM(ISNULL(ISD.Unit_Price * ISD.Stock_Quantity,0.00)) AS TotalClosingStockTotalValue
							,	SUM(ISNULL(Stock_Quantity,0)) AS TotalClosingStockValue

								FROM DEPARTMENT_INVENTORY_STOCK_DETAIL ISD
								INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER ISM ON ISM.Stock_ID = ISD.Stock_ID			
								INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = ISD.Item_ID
								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = INV.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID 
								INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
								INNER JOIN SETUP_WAREHOUSE_DETAIL WD ON WD.Category_ID = SCMM.Category_ID
								INNER JOIN setup_warehouse_master SWM ON SWM.Warehouse_ID = WD.Warehouse_ID								
								WHERE 1=1
								AND CONVERT(DATE,ISM.Stock_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@To_Date)								
								AND ISM.Is_Active = 1
								AND ISM.Is_Closed = 1
								AND ISM.Property_ID = @Property_ID
								AND (SWM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND ISM.Department_ID = @ToCostCentre_ID
								GROUP BY ISD.Item_ID
					),
									

					DATA AS (

								SELECT DISTINCT
								SCM.Category_Name AS Major_Group_Category
							,	CM.Category_Name AS Item_Group
							,	ISM.Name AS Article
							,	CAST(ISNULL(OSQ.Stock_Quantity,0.00) AS DECIMAL(18,2)) AS OpeningStockQuantity
							,	CAST((ISNULL(OSQ.OS_Total_Value,0.00)) AS DECIMAL(18,2)) AS OpeningStockTotalValue
							,	CAST((ISNULL(IQ.Issue_Quantity,0.00) - ISNULL(ST.StoreReturnQty,0.00)) AS DECIMAL(18,2)) AS TransferByStoreQuantity
							,	CAST((ISNULL(IQ.TotalIssueValue,0.00) - ISNULL(ST.TotalStoreReturn,0.00)) AS DECIMAL(18,2)) AS TransferByStoreTotalValue
							,	CAST(ISNULL(TBD.Issue_Quantity,0.00) AS DECIMAL(18,2)) AS TransferByDepartmentQuantity
							,	CAST(ISNULL(TBD.TotalIssueValue,0.00) AS DECIMAL(18,2)) AS TransferByDepartmentTotalValue
							,	CAST((ISNULL(OSQ.Stock_Quantity,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.Issue_Quantity,0.00)) - ISNULL(ST.StoreReturnQty,0.00) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.Issue_Quantity,0.00)) AS DECIMAL(18,2)) AS TotalReceivingQuantity
							,	CAST((ISNULL(OSQ.OS_Total_Value,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.TotalIssueValue,0.00)) - ISNULL(ST.TotalStoreReturn,0.00) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.TotalIssueValue,0.00)) AS DECIMAL(18,2))  AS TotalReceivingTotalValue
							,	CAST(ISNULL(CSQ.TotalClosingStockValue,0.00) AS DECIMAL(18,2)) AS TotalClosingStockQuantity
							,	CAST(ISNULL(CSQ.TotalClosingStockTotalValue,0.00) AS DECIMAL(18,2)) AS TotalClosingStockTotalValue
							,	CAST((ISNULL(OSQ.Stock_Quantity,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.Issue_Quantity,0.00)) - ISNULL(ST.StoreReturnQty,0.00) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.Issue_Quantity,0.00)) AS DECIMAL(18,2)) - CAST(ISNULL(CSQ.TotalClosingStockValue,0.00) AS DECIMAL(18,2)) AS TotalConsumedQuantity
							,	CAST((ISNULL(OSQ.OS_Total_Value,0.00)) AS DECIMAL(18,2)) + CAST((ISNULL(IQ.TotalIssueValue,0.00)) - ISNULL(ST.TotalStoreReturn,0.00) AS DECIMAL(18,2)) + CAST((ISNULL(TBD.TotalIssueValue,0.00)) AS DECIMAL(18,2))	- CAST(ISNULL(CSQ.TotalClosingStockTotalValue,0.00)	AS DECIMAL(18,2)) AS COGS
							,	CASE WHEN TBD.Checked_By = '' OR TBD.Checked_By IS NULL THEN 0 ELSE 1 END AS Closed
								FROM INVENTORY_setup_item_master ISM

								INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
								INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID								
								LEFT JOIN Opening_Stock_Qty OSQ ON OSQ.Item_ID = ISM.Item_ID
								LEFT JOIN Issued_Qty IQ ON IQ.Item_ID = ISM.Item_ID
								LEFT JOIN ClosingStockQuantity CSQ ON CSQ.Item_ID = ISM.Item_ID
								LEFT JOIN TransferByDepartment TBD ON TBD.Item_ID = ISM.Item_ID
								INNER JOIN ISSUE_DETAIL ID ON ID.Item_ID = ISM.Item_ID
								INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID 
								LEFT JOIN StoreReturn ST ON ST.Item_ID = ISM.Item_ID
								WHERE 1=1

								AND IM.Is_Active = 1 
								AND IM.Branch_ID = @Property_ID
								AND (IM.Issue_ID = @ToCostCentre_ID)
								AND (IM.Warehouse_ID = @Store_ID OR @Store_ID = -1)
								AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
								AND (IM.From_Department_ID = @FromCostCentre_ID OR @FromCostCentre_ID = -1)					
								
							)						

								SELECT * FROM DATA						
								WHERE 1=1
								ORDER BY DATA.Major_Group_Category, DATA.Item_Group, DATA.Article ASC
		END

END