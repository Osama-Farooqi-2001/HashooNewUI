IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_AS_PER_PURCHASE_RETURN_ISSUANCE_BY_ITEM_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_AS_PER_PURCHASE_RETURN_ISSUANCE_BY_ITEM_ID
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

CREATE PROCEDURE [dbo].[SP_GET_ITEM_AS_PER_PURCHASE_RETURN_ISSUANCE_BY_ITEM_ID]
 
		@WareHouse_ID				INT 
	,	@Issue_Date					DATETIME
	,	@Employee_ID				INT
	,	@Item_ID					NVARCHAR(100)
	,	@ReceiptID					NVARCHAR(100)
	,	@Receipt_Item_Detail_ID		INT

AS
BEGIN

	DECLARE 
		@Start_Date_Current_Month				DATETIME
,       @Property_ID                            INT
,		@StartDate								DATETIME
,		@EndDate								DATETIME , @MonthStartDate  DATETIME , @MonthEndDate DATETIME

SELECT	@Property_ID = Branch_Id 
FROM	SETUP_EMPLOYEE_PERSONAL_MASTER
WHERE	Employee_ID= @Employee_ID


		-- Get Fiscal Year Start And End Dates
		SELECT	@EndDate=End_Date
		,		@StartDate = Start_Date 
	
		FROM Setup_Financial_Year_Master
		WHERE @Issue_Date BETWEEN Start_Date AND End_Date

		SELECT @Start_Date_Current_Month = DATEADD(DAY, -90, @Issue_Date)

		SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@Issue_Date,Getdate())) , 0) 
		SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@Issue_Date,Getdate())), 0)))


		 --WorkingQuantity
 		;With GetFinancialYearQuantityData AS ( 
											SELECT 
											SUM(Balance_Quantity) AS Balance_Quantity
										,	fyb.Item_ID
										,	fyb.Warehouse_ID 

	                                        FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY fyb
											WHERE 1=1
											AND	Convert(date,Balance_Date) BETWEEN Convert(date,@MonthStartDate) AND Convert(date,@MonthEndDate)
											AND (fyb.Property_ID = @Property_ID)
											GROUP BY	fyb.Item_ID
													,	fyb.Warehouse_ID
											)

		,GetCurrentBalanceQuantity AS  (
											SELECT   
											SUM(Receive_Quantity) AS Receive_Quantity
										,	SUM(Issue_Quantity) AS Issue_Quantity
										,	cb.Item_ID
										,	cb.Warehouse_ID

											FROM CURRENT_BALANCE cb
											WHERE 1 = 1 
											AND (CB.Property_ID = @Property_ID)
											AND CONVERT(DATE,Created_Date) >= Convert(date,@MonthStartDate)
											AND CONVERT(DATE,Created_Date) <= Getdate() 
											AND Item_ID = @Item_ID
											GROUP BY 
											cb.Item_ID
										,	cb.Warehouse_ID
										
									   )
		,GetPreviousQty AS				(
											SELECT 
											SUM(ID.Quantity) AS PreviousQty
										,	ID.Item_ID
											FROM ISSUE_DETAIL ID
											INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
											WHERE 1		=	1
											AND	(ID.Item_ID = @Item_ID)
											AND (IM.Is_Active = 1)
											AND (IM.Document_ID = 7)
											AND (IM.Warehouse_ID = @WareHouse_ID)
											AND (IM.Branch_ID = @Property_ID)
											AND (IM.Receipt_Transaction_ID = @ReceiptID)
											AND (ID.Receipt_Item_Detail_ID = @Receipt_Item_Detail_ID)
											GROUP BY ID.Item_ID
										)

	 ,GetReceiptQty AS(
	 
											SELECT 
											SUM(Quantity) AS Quantity
										,	Item_ID 										
											FROM RECEIPT_MASTER rm 
											INNER JOIN RECEIPT_DETAIL rd on rd.Receipt_Master_ID = rm.Receipt_Master_ID 
											WHERE 1=1
											AND (Transaction_ID = @ReceiptID)
											AND (RD.ID = @Receipt_Item_Detail_ID)
											GROUP BY Item_ID
						)

		SELECT	DISTINCT
				CB.Item_ID
		,		(ISNULL(GFYD.Balance_Quantity,0) + ISNULL(GCBQ.Receive_Quantity,0)) - ISNULL(GCBQ.Issue_Quantity,0) AS Stock_Quantity		 
		,		Name as Item_Name
		,		INV.Measurement_Type
		,		INV.Name +' - ' + CONVERT(NVARCHAR(200), (ISNULL(GFYD.Balance_Quantity,0) + ISNULL(GCBQ.Receive_Quantity,0)) - ISNULL(GCBQ.Issue_Quantity,0)) AS Item_Detail
		,		0.00 AS Issued_Quantity
		,       ISNULL(dd.Quantity,0.00) AS ReceiptQty
		,		ISNULL(GPQ.PreviousQty,0.00) AS PreviousQty
		FROM CURRENT_BALANCE CB
		INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID = CB.Item_ID
		LEFT JOIN GetFinancialYearQuantityData GFYD ON GFYD.Item_ID = CB.Item_ID
		LEFT JOIN GetCurrentBalanceQuantity GCBQ ON GCBQ.Item_ID = CB.Item_ID
		LEFT JOIN GetReceiptQty dd ON dd.Item_ID = cb.Item_ID
		LEFT JOIN GetPreviousQty GPQ ON GPQ.Item_ID = inv.Item_ID
		WHERE 1=1
		AND CB.Warehouse_ID = @WareHouse_ID				
		AND CB.Property_ID  = @Property_ID
		AND cb.Item_ID = @Item_ID		
		AND CB.Item_ID= @Item_ID		

END
