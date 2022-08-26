IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_AS_PER_DEPARTMENT_ISSUANCE_BY_ITEM_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_AS_PER_DEPARTMENT_ISSUANCE_BY_ITEM_ID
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
  001			23-07-2019			  AA				Created.

</ChangeLog>

********************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_AS_PER_DEPARTMENT_ISSUANCE_BY_ITEM_ID]
 
		@WareHouse_ID				INT 
	,	@Issue_Date					DATETIME
	,	@Department_ID				INT
	,	@Employee_ID				INT
	,	@Item_ID					NVARCHAR(100)
	,	@Receipt_Item_Detail_ID		INT
AS
BEGIN
		DECLARE 
		@Start_Date_Current_Month				DATETIME
,		@Start_Date_Previous_Month				DATETIME
,		@End_Date_Previous_Month				DATETIME
,       @Property_ID                            INT

		SELECT @Property_ID = Branch_Id 
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND Employee_ID= @Employee_ID


		SELECT @Start_Date_Current_Month = DATEADD(mm, DATEDIFF(mm, 0, @Issue_Date), 0)
		SELECT @Start_Date_Previous_Month = DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @Issue_Date))), 0)
		SELECT @End_Date_Previous_Month = DATEADD (dd, -1, DATEADD(mm, DATEDIFF(mm, 0, DATEADD(MONTH, -1, CONVERT(DATE, @Issue_Date))) + 1, 0))

		;WITH GetOpeningStockAsPerDepartment as (SELECT disd.Item_ID,SUM(disd.Stock_Quantity) as Opening_Stock
		                                          FROM DEPARTMENT_INVENTORY_STOCK_MASTER dism
												  INNER JOIN DEPARTMENT_INVENTORY_STOCK_DETAIL disd ON dism.Stock_ID= disd.Stock_ID
												  WHERE 1=1
												  AND Department_ID  = @Department_ID
												  AND dism.Is_Active =  1
												  AND disd.Item_ID= @Item_ID
												  AND DISM.Property_ID = @Property_ID
												  AND dism.Is_Closed = 1
												  AND CONVERT(date,Stock_Date) between convert(date,@Start_Date_Previous_Month) AND convert(date,@End_Date_Previous_Month)
												  GROUP By disd.Item_ID
												)
        ,GetTransferQtyAsPerDepartment AS		(	SELECT id.Item_ID,sum(id.Quantity) AS Transfer_Qty
													FROM ISSUE_MASTER IM
												    INNER JOIN ISSUE_DETAIL ID ON IM.Transaction_ID = ID.Transaction_ID
													WHERE 1=1
													AND im.Warehouse_ID = @WareHouse_ID
													--and (Checked_By is not null AnD Checked_By  <> '')
													AND im.Is_Active  = 1
													AND im.From_Department_ID   = @Department_ID
													AND im.Issue_Type= 'D'
													AND im.Document_ID= 55
													AND ID.Item_ID = @Item_ID
													AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@Issue_Date)
													AND IM.Branch_ID  = @Property_ID
													GROUP BY id.Item_ID
												)
		,PReturnQty	AS							(
														SELECT
														ID.Item_ID
													,	SUM(ID.Quantity) AS Issued_Qty
														FROM ISSUE_DETAIL ID
														INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
														WHERE 1=1
														AND (IM.Warehouse_ID = @WareHouse_ID)
														AND IM.Branch_ID = @Property_ID
														AND (Checked_By IS NOT NULL AND Checked_By  <> '')
														AND IM.Is_Active  = 1
														AND IM.Issue_ID   = @Department_ID
														AND IM.Issue_Type = 'D'
														AND IM.Document_ID = 3
														AND ID.Item_ID= @Item_ID
														AND ID.Receipt_Item_Detail_ID = @Receipt_Item_Detail_ID
														AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@Issue_Date)
														GROUP BY ID.Item_ID

												)
		,Issue_Qty AS							(

														SELECT
														ID.Item_ID
													,	SUM(ID.Quantity) AS Issued_Qty
														FROM ISSUE_DETAIL ID
														INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
														WHERE 1=1
														AND (IM.Warehouse_ID = @WareHouse_ID)
														AND IM.Branch_ID = @Property_ID
														AND (Checked_By IS NOT NULL AND Checked_By  <> '')
														AND im.Is_Active  = 1
														AND im.Issue_ID   = @Department_ID
														AND im.Issue_Type = 'D'
														AND im.Document_ID = 3
														AND id.Item_ID= @Item_ID
														AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@Start_Date_Current_Month) AND CONVERT(DATE,@Issue_Date)
														GROUP BY ID.Item_ID


												)


		SELECT 
			IQ.Item_ID
		,	ISNULL(IQ.Issued_Qty,0.00) - ISNULL(tq.Transfer_Qty,0.00) as Issue_Quantity
		,	ISNULL(ops.Opening_Stock,0) as Current_Month_Opening_Stock 
		,	inv.Name as Item_Name
		,	INV.Measurement_Type
		,   INV.Name +' - ' + convert(nvarchar(200), ((ISNULL(IQ.Issued_Qty,0.00)) - ISNULL(PRQ.Issued_Qty,0.00))) + ' - ' + convert(nvarchar(200), ISNULL(ops.Opening_Stock,0.00))  AS Item_Detail
		FROM  INVENTORY_setup_item_master inv
		LEFT JOIN GetOpeningStockAsPerDepartment ops ON ops.Item_ID = inv.Item_ID
		LEFT JOIN GetTransferQtyAsPerDepartment tq ON tq.Item_ID = inv.Item_ID
		LEFT JOIN PReturnQty PRQ ON PRQ.Item_ID = inv.Item_ID
		LEFT JOIN Issue_Qty IQ ON IQ.Item_ID = inv.Item_ID
		WHERE 1=1
		AND (IQ.Issued_Qty > 0.00 OR ops.Opening_Stock > 0.00)
		--and im.Warehouse_ID = @WareHouse_ID
		--and (Checked_By is not null AND Checked_By  <> '')
		--and im.Is_Active  = 1
		--AND im.Issue_ID   = @Department_ID
		--and IM.Branch_ID  = @Property_ID
		--AND im.Document_ID = 3
		--and im.Issue_Type= 'D'
		--AND CONVERT(date,Issue_Date) between convert(date,@Start_Date_Current_Month) AND convert(date,@Issue_Date)
		--AND id.Item_ID= @Item_ID
		--GROUP by IQ.Item_ID,ops.Opening_Stock,inv.Name,tq.Transfer_Qty,INV.Measurement_Type

END
