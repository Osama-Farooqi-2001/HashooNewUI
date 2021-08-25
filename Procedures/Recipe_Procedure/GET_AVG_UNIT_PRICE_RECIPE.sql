
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[GET_AVG_UNIT_PRICE_RECIPE]
(
  @Item_ID varchar(50)
, @Trans_Date datetime
, @Warehouse_ID bigint
, @Checked_Date datetime = NULL
)
RETURNS Decimal(19,8)
AS
BEGIN

DECLARE @Avg_Price Decimal(18,2);
DECLARE @TABLE TABLE(Balance_Quantity Money,Balance_Price Decimal(19,8));
DECLARE @Balance_Quantity as Money;
DECLARE @Balance_TotalPrice as Decimal(19,8);
DECLARE @FISCALSTARTDATE as datetime;
DECLARE @FISCALENDDATE as datetime;
Declare @MonthStartDate as datetime;
Declare @MonthEndDate as datetime, @ERROR Nvarchar(255)

DECLARE @Property_ID INT = (SELECT Branch_Id FROM setup_warehouse_master WHERE Warehouse_ID = @Warehouse_ID)

SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, @Trans_Date) , 0) 
SET @MonthEndDate  = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, @Trans_Date), 0)))


--Set @Trans_Date = CAST(CONVERT(VARCHAR(10), @Trans_Date, 120) AS DATETIME) + ' 23:59:59'
	
				SELECT @FISCALSTARTDATE=[START_DATE],@FISCALENDDATE=[END_DATE] 
				FROM SETUP_FINANCIAL_YEAR_MASTER 
				WHERE  1=1
				AND @Trans_Date BETWEEN Start_Date AND End_Date

--GET Opening Balance Quantity and Price for fiscal year
				;WITH FISCALYEAR_ITEMBALDATA AS (
						SELECT Balance_Quantity
						,Balance_Quantity * ISNULL(Unit_Price,0) as TotalPrice
						FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY 
						WHERE Convert(date,Balance_Date) BETWEEN Convert(date,@MonthStartDate) AND Convert(date,@MonthEndDate)
						 AND Item_ID      = @Item_ID
						 And Warehouse_ID = @Warehouse_ID 
						 AND Property_ID  = @Property_ID
				                       )

				SELECT @Balance_Quantity = ISNULL(SUM(Balance_Quantity),0) ,@Balance_TotalPrice = isnull(SUM(TotalPrice),0) 
				FROM FISCALYEAR_ITEMBALDATA

--GET Current Balance Quantity and Price
;WITH DATA AS (
				SELECT 'R' as Type, IsNull(SUM((Quantity + ISNULL(Tolerance_Quantity,0))),0) As Quantity,IsNull(Sum((Quantity + ISNULL(Tolerance_Quantity,0)) *Unit_Price) + Sum(IsNull(Handling_Charges,0)),0) TotalPrice 
				FROM receipt_detail RD 
				JOIN receipt_MASTER RM ON RD.Receipt_Master_ID=RM.Receipt_Master_ID and RM.Is_Active=1 
				AND Convert(Date,RM.RECEIPT_DATE) BETWEEN Convert(Date,@MonthStartDate) and Convert(Date,@MonthEndDate)
				AND RM.Document_ID <> 43 And RM.Origin_Type <> 'W' 
				AND RM.Branch_ID = @Property_ID
				AND (RM.Checked_By<>'' and RM.Checked_By Is Not Null) 
				AND RD.ITEM_id=@Item_ID And RM.Warehouse_ID = @Warehouse_ID  
				AND RM.RECEIPT_DATE <= IsNull(@Trans_Date,RM.RECEIPT_DATE)

				UNION ALL -- 'Warehouse movement Issue' Transfer Item Add
				SELECT 'R' as Type, IsNull(SUM(Quantity),0) As Quantity,IsNull(Sum(Quantity*Unit_Price) + Sum(IsNull(Handling_Charges,0)),0) TotalPrice 
				 FROM receipt_detail RD 
				JOIN receipt_MASTER RM ON RD.Receipt_Master_ID=RM.Receipt_Master_ID and RM.Is_Active=1 
				AND Convert(Date,RM.RECEIPT_DATE) BETWEEN Convert(Date,@MonthStartDate) and Convert(Date,@MonthEndDate)
				And RM.Document_ID = 43	And RM.Origin_Type = 'W' 
				AND RM.Branch_ID = @Property_ID
				AND (RM.Checked_By<>'' and RM.Checked_By Is Not Null)  
				And RD.Item_ID =@Item_ID And RM.Warehouse_ID = @Warehouse_ID --and RD.Nature_ID NOT IN (5,6)
				And RM.RECEIPT_DATE <= IsNull(@Trans_Date,RM.RECEIPT_DATE)

				UNION ALL
				SELECT 'I' as Type,ISNULL(SUM(Quantity),0) As Quantity ,IsNull(Sum(Quantity * UnitPrice),0) TotalPrice 
				FROM ISSUE_DETAIL ID 
				JOIN ISSUE_MASTER IM ON ID.Transaction_ID=IM.Transaction_ID 
				AND IM.Is_Active=1 
				AND Convert(Date,IM.ISSUE_DATE) BETWEEN Convert(Date,@MonthStartDate) and Convert(Date,@MonthEndDate)
				AND ID.ITEM_id=@Item_ID 
				AND IM.Branch_ID = @Property_ID
				AND IM.Document_ID <> 7
				AND IM.Warehouse_ID = @Warehouse_ID 
				AND IM.ISSUE_DATE <= IsNull(@Trans_Date,IM.ISSUE_DATE)
 
				UNION ALL --'Warehouse movement Issue'
				SELECT 'I' as Type, IsNull(SUM(Quantity),0) As Quantity,IsNull(Sum(Quantity * Unit_Price) + Sum(IsNull(Handling_Charges,0)),0) TotalPrice 
				FROM receipt_detail RD 
				JOIN receipt_MASTER RM ON RD.Receipt_Master_ID=RM.Receipt_Master_ID 
				AND RM.Is_Active=1
				AND Convert(Date,RM.RECEIPT_DATE) BETWEEN Convert(Date,@MonthStartDate) and Convert(Date,@MonthEndDate) 
				AND RM.Document_ID = 43	And RM.Origin_Type = 'W' 
				AND (RM.Checked_By<>'' and RM.Checked_By Is Not Null) 
				AND RM.Branch_ID = @Property_ID
				AND RD.ITEM_id=@Item_ID And RM.Origin_ID = @Warehouse_ID  
				AND RM.RECEIPT_DATE <= IsNull(@Trans_Date,RM.RECEIPT_DATE)
			)

 SELECT @Balance_Quantity = @Balance_Quantity + Sum(Case When Type='R' Then Quantity Else 0 End) - Sum(Case When Type='I' Then Quantity Else 0 End) 
	   ,@Balance_TotalPrice = @Balance_TotalPrice + Sum(Case When Type='R' Then TotalPrice Else 0 End) - Sum(Case When Type='I' Then TotalPrice Else 0 End)  
 FROM DATA

 --Now get avg Price from fiscal year and current price
 SET @Avg_Price = @Balance_TotalPrice / (Case When @Balance_Quantity = 0 Then 1 Else @Balance_Quantity End) 
 
  RETURN Round(@Avg_Price,2) 
END