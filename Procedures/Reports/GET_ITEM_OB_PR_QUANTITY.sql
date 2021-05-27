USE [PSL]
GO
/****** Object:  UserDefinedFunction [dbo].[GET_ITEM_OB_PR_QUANTITY]    Script Date: 7/3/2018 2:04:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--dbo.GET_ITEM_OB_QUANTITY('SPA0127', 3, 'O', 3, CAST(CONVERT(VARCHAR(10), '08/07/2013 18:54:20')
-- select [dbo].[GET_ITEM_OB_QUANTITY]('04-01-04-0007', 1, 'O', 2, CONVERT(VARCHAR(10), '01/01/2018 00:00:00'))

CREATE FUNCTION [dbo].[GET_ITEM_OB_PR_QUANTITY]
(
	@ItemId VARCHAR(50),
	--@WarehouseId  BIGINT = Null,
	@DateFrom  DATETIME
)

RETURNS money 
AS
BEGIN
	DECLARE @StartDate DATETIME, @EndDate AS DATETIME, @BalQuantity AS money
	
	-- Get Fiscal Year Start And End Dates
	SELECT @EndDate=End_Date FROM Setup_Financial_Year_Master
	WHERE @DateFrom BETWEEN Start_Date AND End_Date

--- if in case multiple OB setup in Financial year balance table so pick last OB balance date
	Select @StartDate = MAX(Balance_Date) From financial_year_balance 
	Where Balance_Date <= @DateFrom

	-- Get Item Opening Balance Quantity
	SET @BalQuantity = ISNULL((SELECT Sum(Balance_Quantity) FROM dbo.Financial_Year_Balance 
								WHERE Created_Date BETWEEN @StartDate AND @EndDate	
								AND Item_Id = @ItemId --AND Item_Nature_Id = ISNULL(@NatureId,Item_Nature_Id) 
							--	AND Status_Id = ISNULL(@StatusId,Status_Id) 
								--AND Warehouse_Id = ISNULL(@WarehouseId,Warehouse_Id)
								)
							 ,0)
	
	-- Get Total Quantity From Fiscal Start Date till current date 
	SET @BalQuantity += ISNULL((SELECT SUM(Receive_Quantity) - SUM(Issue_Quantity)
											  FROM CURRENT_BALANCE
											  WHERE 1 = 1 
											  --AND Created_Date >= @StartDate + ' 00:00:00' 
											  AND Created_Date < @DateFrom  
											  AND Item_Id = @ItemId --AND Item_Nature_Id = ISNULL(@NatureId,Item_Nature_Id)
											--  AND Status_Id = ISNULL(@StatusId,Status_Id)
											  --And Warehouse_Id = ISNULL(@WarehouseId,Warehouse_Id)
											  )
										,0)	

	RETURN @BalQuantity
END