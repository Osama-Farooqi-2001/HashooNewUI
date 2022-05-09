IF OBJECTPROPERTY(OBJECT_ID('GET_ITEM_OB_VALUE_FOR_LEDGER'), N'IsScalarFunction') = 1
DROP FUNCTION GET_ITEM_OB_VALUE_FOR_LEDGER
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[GET_ITEM_OB_VALUE_FOR_LEDGER]
(
	@ItemId  VARCHAR(20),
	@NatureId  BIGINT,
	@StatusId  CHAR(1),
	@WarehouseId  BIGINT,
	@DateFrom  DATETIME,
	@Property_ID INT
)
RETURNS decimal(20,8) 
AS
BEGIN

	DECLARE @StartDate DATETIME, @EndDate AS DATETIME, @BalValue AS DECIMAL(20,8) ,@MonthStartDate Datetime,@MonthEndDate datetime
	
	-- Get Fiscal Year Start And End Dates
	SELECT @StartDate=Start_Date, @EndDate=End_Date FROM Setup_Financial_Year_Master
	WHERE @DateFrom BETWEEN Start_Date AND End_Date

	SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@DateFrom,Getdate())) , 0) 
	SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, ISNULL(@DateFrom,Getdate())), 0)))
	
	-- Get Item Opening Balance Quantity
	SET @BalValue = ISNULL((
	
								SELECT ISNULL(Balance_Quantity,0)*ISNULL(Unit_Price,0)
								FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY 
								WHERE CONVERT(DATE,Balance_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
								AND Item_Id=@ItemId 
								AND Warehouse_Id=@WarehouseId 
								AND Property_ID = @Property_ID
							
							)
					,0)
	
	---- Add Receipt Total Quantity From Fiscal Start Date till Required From Date. cb.Receive_Quantity > 0 to avoid Transfer Doc
	----SET @BalValue+= ISNULL((Select SUM(Val) FROM (SELECT (Select SUM(ISNULL(rd.Total_Value,0)+ISNULL(rd.Handling_Charges,0)) 
	----						From Receipt_Detail rd INNER JOIN Receipt_Master rm on rd.Transaction_id = rm.Transaction_id  
	----						where rd.item_id = cb.Item_Id AND rm.transaction_id = cb.transaction_id AND rd.Nature_id = cb.Nature_Id And rd.Status=cb.Status_Id 
	----						And rm.Warehouse_Id=cb.Warehouse_Id and ISNULL(Approved2_By,'') <> '' ) Val
	----						FROM CURRENT_BALANCE cb
	----						--INNER JOIN Receipt_Master rm ON cb.Transaction_Id = rm.Transaction_Id 
	----						--INNER JOIN Receipt_Detail rd ON rd.Transaction_Id = rm.Transaction_Id 
	----						WHERE Created_Date >= @StartDate + ' 00:00:00' AND Created_Date < @DateFrom 
	----						--AND rd.Item_Id=cb.Item_Id 
	----						--AND rd.Nature_Id = cb.Nature_Id 
	----						--AND rd.Status = cb.Status_Id
	----						AND cb.Item_Id=@ItemId 
	----						AND cb.Nature_Id=@NatureId 
	----						AND cb.Status_Id=@StatusId 
	----						And cb.Warehouse_Id=@WarehouseId 
	----						And cb.Receive_Quantity > 0 and ISNULL(transaction_id,'') <> '') t)
	----					   ,0)
	
	--	SET @BalValue+= ISNULL((
	--							SELECT 
	--							SUM(Val) 
	--							FROM (SELECT (Select SUM(ISNULL(rd.Total_Value,0)+ISNULL(rd.Handling_Charges,0)) 
	--							From Receipt_Detail rd INNER JOIN Receipt_Master rm on rd.Receipt_Master_ID = rm.Receipt_Master_ID AND rm.Branch_ID = @Property_ID  
	--							where rd.item_id = t.Item_Id AND rm.transaction_id = t.transaction_id AND rd.Item_Nature_id = t.Item_Nature_Id And rd.Status=t.Status_Id 
	--							And rm.Warehouse_Id=t.Warehouse_Id and ISNULL(Approved2_By,'') <> '' ) Val
	--							From (
	--							Select Distinct Item_Id, transaction_id, item_nature_id, status_id, Warehouse_id 
	--							FROM CURRENT_BALANCE cb
	--						--INNER JOIN Receipt_Master rm ON cb.Transaction_Id = rm.Transaction_Id 
	--						--INNER JOIN Receipt_Detail rd ON rd.Transaction_Id = rm.Transaction_Id 
	--							WHERE 1=1
	--							AND CONVERT(DATE,Created_Date) >= CONVERT(DATE,@MonthStartDate) 
	--							--AND CONVERT(DATE,Created_Date) < CONVERT(DATE,@MonthEndDate) 
	--							AND Created_Date < @MonthEndDate + '23:59:59'
	--						--AND rd.Item_Id=cb.Item_Id 
	--						--AND rd.Nature_Id = cb.Nature_Id 
	--						--AND rd.Status = cb.Status_Id
	--							AND cb.Item_Id=@ItemId 
	--							AND cb.Property_ID = @Property_ID
	--							AND cb.item_Nature_Id=@NatureId 
	--							AND cb.Status_Id=@StatusId 
	--							And cb.Warehouse_Id=@WarehouseId 
	--							And cb.Receive_Quantity > 0 and ISNULL(transaction_id,'') <> '') t) t1)
	--					   ,0)
	

	---- Minus Issue Total Quantity From Fiscal Start Date till Required From Date
	--	SET @BalValue-= ISNULL(
	--							(
	--								Select SUM(Val) 
	--								FROM 
	--								(
	--									Select (SELECT SUM(ISNULL(id.UnitPrice,0)*ISNULL(id.Quantity,0))
	--											From Issue_Master im
	--											INNER JOIN Issue_Detail id ON id.Transaction_Id = im.Transaction_Id 
	--											where id.item_id = t.Item_Id 
	--											AND im.Branch_ID = @Property_ID
	--											and id.transaction_id = t.transaction_id
	--											AND id.item_Nature_Id = t.item_Nature_Id AND id.Status = t.Status_Id) Val
	--									From 
	--									(
	--										Select Distinct Transaction_Id,item_id, item_nature_id, status_id, Warehouse_id 
	--										FROM CURRENT_BALANCE cb
	--										WHERE 1=1
	--										AND CONVERT(DATE,Created_Date) >= CONVERT(DATE,@MonthStartDate) 
	--										--AND CONVERT(DATE,Created_Date) < CONVERT(DATE,@MonthEndDate)
	--										AND Created_Date < @MonthEndDate + '23:59:59'
	--										AND cb.Property_ID = @Property_ID
	--										AND cb.Item_Id=@ItemId AND cb.item_Nature_Id=@NatureId AND cb.Status_Id=@StatusId And cb.Warehouse_Id=@WarehouseId
	--										And substring(Transaction_id,4,2)='IN'
											
	--									) t
	--								)t1
	--							)
	--						,0)
							
	--	--ISNULL((SELECT SUM(ISNULL(id.UnitPrice,0)*ISNULL(id.Quantity,0))
	--	--					FROM CURRENT_BALANCE cb
	--	--					INNER JOIN Issue_Master im ON cb.Transaction_Id = im.Transaction_Id 
	--	--					INNER JOIN Issue_Detail id ON id.Transaction_Id = im.Transaction_Id 
	--	--					WHERE Created_Date >= @StartDate + ' 00:00:00' AND Created_Date < @DateFrom 
	--	--					AND ISNULL(Approved2_By,'') <> '' AND id.Item_Id=cb.Item_Id AND id.Nature_Id = cb.Nature_Id AND id.Status = cb.Status_Id
	--	--					AND cb.Item_Id=@ItemId AND cb.Nature_Id=@NatureId AND cb.Status_Id=@StatusId And cb.Warehouse_Id=@WarehouseId)
	--	--				   ,0)
	----SET @BalValue-= ISNULL((SELECT SUM(ISNULL(id.UnitPrice,0)*ISNULL(id.Quantity,0))
	----						FROM CURRENT_BALANCE cb
	----						INNER JOIN Issue_Master im ON cb.Transaction_Id = im.Transaction_Id 
	----						INNER JOIN Issue_Detail id ON id.Transaction_Id = im.Transaction_Id 
	----						WHERE Created_Date >= @StartDate + ' 00:00:00' AND Created_Date < @DateFrom 
	----						AND ISNULL(Approved2_By,'') <> '' AND id.Item_Id=cb.Item_Id AND id.Nature_Id = cb.Nature_Id AND id.Status = cb.Status_Id
	----						AND cb.Item_Id=@ItemId AND cb.Nature_Id=@NatureId AND cb.Status_Id=@StatusId And cb.Warehouse_Id=@WarehouseId)
	----					   ,0)

	------ Minus Transfer Receipt Total Quantity From Fiscal Start Date till Required From Date. cb.Issue_Quantity > 0 to count Transfer doc
	--SET @BalValue-= ISNULL((
	--							SELECT 
	--							SUM(ISNULL(rd.Total_Value,0)+ISNULL(rd.Handling_Charges,0))
	--							FROM CURRENT_BALANCE cb
	--							INNER JOIN Receipt_Master rm ON cb.Transaction_Id = rm.Transaction_Id AND rm.Branch_ID = @Property_ID
	--							INNER JOIN Receipt_Detail rd ON rd.Receipt_Master_ID = rm.Receipt_Master_ID 
	--							WHERE 1=1 
	--							AND CONVERT(DATE,Created_Date) >= CONVERT(DATE,@MonthStartDate) 
	--							--AND CONVERT(DATE,Created_Date) < CONVERT(DATE,@MonthEndDate)
	--							AND Created_Date < @MonthEndDate + '23:59:59'
	--							AND cb.Property_ID = @Property_ID
	--							AND ISNULL(Approved2_By,'') <> '' 
	--							AND rd.Item_Id=cb.Item_Id 
	--							AND rd.item_Nature_Id = cb.item_Nature_Id 
	--							AND rd.Status = cb.Status_Id
	--							AND cb.Item_Id=@ItemId 
	--							AND cb.item_Nature_Id=@NatureId 
	--							AND cb.Status_Id=@StatusId 
	--							AND cb.Warehouse_Id=@WarehouseId 
	--							AND cb.Issue_Quantity > 0
	--						)
	--					   ,0)

	RETURN @BalValue
END

