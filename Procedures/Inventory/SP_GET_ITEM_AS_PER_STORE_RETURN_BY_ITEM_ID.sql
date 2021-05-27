IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_AS_PER_STORE_RETURN_BY_ITEM_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_AS_PER_STORE_RETURN_BY_ITEM_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

ZA = Zuhair Ali
AA = Azhar Ayoub

<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			__________________________
  001			29-12-2020			  ZA				Created.

</ChangeLog>

********************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_AS_PER_STORE_RETURN_BY_ITEM_ID]
 
	 @WareHouse_ID			INT 
	,@Receipt_Date          DATETIME
	,@Department_ID         INT
	,@Employee_ID           INT
	,@Item_ID               NVARCHAR(100)
	,@Transaction_ID		NVARCHAR(30)
AS
BEGIN
	DECLARE 
		@Start_Date_Current_Month				DATETIME
,		@Start_Date_Previous_Month				DATETIME
,		@End_Date_Previous_Month				DATETIME
,       @Property_ID                            INT

SELECT @Property_ID = Branch_Id 
from SETUP_EMPLOYEE_PERSONAL_MASTER
where Employee_ID= @Employee_ID


		SELECT @Start_Date_Current_Month = DATEADD(mm, DATEDIFF(mm, 0, @Receipt_Date), 0)
		SELECT @Start_Date_Previous_Month = DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @Receipt_Date))), 0)
		SELECT @End_Date_Previous_Month = DATEADD (dd, -1, DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @Receipt_Date))) + 1, 0))


		--;WITH GetOpeningStockAsPerDepartment AS (SELECT disd.Item_ID,SUM(disd.Stock_Quantity) as Opening_Stock
		--                                          FROM DEPARTMENT_INVENTORY_STOCK_MASTER dism
		--										  INNER JOIN DEPARTMENT_INVENTORY_STOCK_DETAIL disd ON dism.Stock_ID= disd.Stock_ID
		--										  WHERE 1=1
		--										  and Department_ID  = @Department_ID
		--										  AND dism.Is_Active =  1
		--										  AND disd.Item_ID= @Item_ID
		--										  AND DISM.Property_ID = @Property_ID
		--										  and dism.Is_Closed = 1
		--										  and CONVERT(date,Stock_Date) between convert(date,@Start_Date_Previous_Month) AND convert(date,@End_Date_Previous_Month)
		--										  GROUP By disd.Item_ID
		--										)
        ;WITH GetTransferQtyAsPerDepartment AS	(	select id.Item_ID,sum(id.Quantity) as Transfer_Qty
													from ISSUE_MASTER im
												    INNER JOIN ISSUE_DETAIL id ON im.Transaction_ID = id.Transaction_ID
													WHERE 1=1
													and im.Warehouse_ID = @WareHouse_ID
													--and (Checked_By is not null AnD Checked_By  <> '')
													AND im.Is_Active  = 1
													AND im.From_Department_ID   = @Department_ID
													AND im.Issue_Type= 'D'
													AND im.Document_ID= 55
													AND id.Item_ID = @Item_ID
													--AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,EOMONTH(@Start_Date_Current_Month))
													and IM.Branch_ID  = @Property_ID
													 GROUP by id.Item_ID)
		,Issue_Qty AS							(

														SELECT
														ID.Item_ID
													,	SUM(ID.Quantity) AS Issued_Qty
													,	ID.UnitPrice
														FROM ISSUE_DETAIL ID
														INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
														WHERE 1=1
														AND (IM.Warehouse_ID = @WareHouse_ID)
														AND IM.Branch_ID = @Property_ID
														AND (Checked_By IS NOT NULL OR Checked_By  <> '')
														AND im.Is_Active  = 1
														AND im.Issue_ID   = @Department_ID
														AND im.Issue_Type = 'D'
														AND IM.Transaction_ID = @Transaction_ID
														AND im.Document_ID = 3
														AND id.Item_ID= @Item_ID
														--AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,EOMONTH(@Start_Date_Current_Month))
														GROUP BY ID.Item_ID, ID.UnitPrice


												)

		,PreviousStoreReturnQty AS
												  (

						  							SELECT
													RD.Item_ID
												,	SUM(RD.Quantity) AS Receipt_Qty
													FROM RECEIPT_DETAIL RD
													INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
													WHERE 1=1
													AND (RM.Warehouse_ID = @WareHouse_ID)
													AND (RM.Branch_ID = @Property_ID)
													--AND (Checked_By IS NULL OR Checked_By = '')
													AND RM.Is_Active  = 1
													AND RM.Origin_ID   = @Department_ID
													AND RD.Item_ID= @Item_ID
													AND RM.DocumentTR_ID = 'Store Return'
													AND RM.Issue_Note_Transaction_ID = @Transaction_ID
													--AND CONVERT(DATE,Receipt_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,EOMONTH(@Start_Date_Current_Month))
													GROUP BY RD.Item_ID

												  )


			SELECT 
			IQ.Item_ID
		,	ISNULL(IQ.Issued_Qty,0.00) - ISNULL(tq.Transfer_Qty,0.00) - ISNULL(PRQ.Receipt_Qty,0.00) AS Issue_Quantity
		--,	CASE WHEN ISNULL(ops.Opening_Stock,0) - ISNULL(PRQ.Receipt_Qty,0.00) < 0.00 THEN 0.00 ELSE ISNULL(ops.Opening_Stock,0) - ISNULL(PRQ.Receipt_Qty,0.00) END AS Current_Month_Opening_Stock 
		,	inv.Name as Item_Name
		,	INV.Measurement_Type
		,   INV.Name +' - ' + CONVERT(NVARCHAR(200), ISNULL(IQ.Issued_Qty,0.00)) AS Item_Detail	
		,	IQ.UnitPrice AS AVG_Unit_Price
		--,	dbo.GET_AVG_UNIT_PRICE(IQ.Item_ID, @Receipt_Date, @WareHouse_ID, @Receipt_Date) AS AVG_Unit_Price
		,	CASE WHEN INV.Is_Store_Item = 1 THEN 'Yes' ELSE 'Direct' END AS Stock_Item
		,	CASE WHEN INV.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Serialized
		,	ISNULL(PRQ.Receipt_Qty,0.00) AS PreviousReceiptQty
			FROM  INVENTORY_setup_item_master inv			
			LEFT JOIN GetTransferQtyAsPerDepartment tq ON tq.Item_ID = inv.Item_ID
			LEFT JOIN Issue_Qty IQ ON IQ.Item_ID = inv.Item_ID
			LEFT JOIN PreviousStoreReturnQty PRQ ON PRQ.Item_ID = inv.Item_ID
			WHERE 1=1
			AND (IQ.Issued_Qty > 0.00)
END
