IF OBJECTPROPERTY(OBJECT_ID('UPDATE_NULLVALUE_UNIT_PRICE'), N'IsProcedure') = 1
DROP PROCEDURE UPDATE_NULLVALUE_UNIT_PRICE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Null, Zero and Minus Values of Unit Price.

AZ = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        18-06-2021       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[UPDATE_NULLVALUE_UNIT_PRICE]
(

	@Transaction_ID		NVARCHAR(30)
,	@ItemID				NVARCHAR(30)
,	@DateDays			DATETIME
,	@Property_ID		INT
,	@Warehouse_ID		INT

)

AS

BEGIN
 BEGIN
     BEGIN TRY
		 BEGIN
		   BEGIN Transaction
		   Declare @tState nvarchar(100)

			DECLARE 

			@MonthStartDate			DATETIME
	  ,		@MonthEndDate			DATETIME	  
	  ,		@ReceiptDateTime		DATETIME
	  ,		@StoreReturnDate		DATETIME
	  ,		@Calculated_Unit_Price  DECIMAL(18,2)
	  ,		@StoreReturnID			INT
	  ,		@StoreReturnTransaction	NVARCHAR(30),@Issue_Date Datetime

	  		DECLARE @LastMonthClosingStock TABLE 
		(										
		
				iSNo				INT IDENTITY(1,1)
			,	Stock_Detail_ID		INT
			,	ItemID				NVARCHAR(100)
			,	Balance_Quantity	MONEY 
			,	Balance_Date		DATETIME
			,	Warehouse_ID		INT
			,	Unit_Price			MONEY
			,	Property_ID			INT
			
		)

		INSERT INTO @LastMonthClosingStock
		(
		   
			Stock_Detail_ID
		,	ItemID
		,	Balance_Quantity
		,	Warehouse_ID
		,	Unit_Price
		,	Property_ID
		,	Balance_Date
									
		) -- Opening Stock with unit price

			SELECT 
			Stock_Detail_ID
		,	Item_ID 
		,	Balance_Quantity
		,	Warehouse_ID
		,	Unit_Price
		,	@Property_ID
		,	Balance_Date
	        FROM MONTHLY_STOCK_DETAIL_BY_PROPERTY
			WHERE 1=1
			AND Property_ID = @Property_ID
			AND Item_ID = @ItemID
			AND CONVERT(DATE,Balance_Date) = CONVERT(DATE,@MonthStartDate)
			AND Warehouse_ID=  @Warehouse_ID

		SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, @DateDays) , 0) 
		SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, @DateDays), 0)))

		SELECT @ReceiptDateTime = MIN(Receipt_Date)
		FROM RECEIPT_MASTER RM WITH (NOLOCK)
		INNER JOIN RECEIPT_DETAIL RD  WITH (NOLOCK) ON RD.Receipt_Master_ID = RM.Receipt_Master_ID
		WHERE 1=1
		AND RD.Item_ID = @ItemID
		AND RM.DocumentTR_ID = 'Purchase'
		AND RM.Receipt_Date > @DateDays
		AND CONVERT(DATE,RM.Receipt_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
		AND RM.Is_Active = 1
		AND (RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)

		--SELECT @ReceiptDateTime
		SET @ReceiptDateTime = DATEADD(mi, 2, @ReceiptDateTime)
		--select @ReceiptDateTime
		UPDATE ISSUE_MASTER
		SET Issue_Date = @ReceiptDateTime
		,	Make_Date = @ReceiptDateTime
		,	Checked_Date = @ReceiptDateTime
		WHERE Transaction_ID = @Transaction_ID

		UPDATE CURRENT_BALANCE
		SET Created_Date = @ReceiptDateTime
		WHERE 1=1
		AND Transaction_ID = @Transaction_ID

		UPDATE PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN
		SET Send_Date = @ReceiptDateTime
		WHERE 1=1
		AND Transaction_ID = @Transaction_ID

		select @Issue_Date = Issue_Date
		from ISSUE_MASTER WITH (NOLOCK)
		where Transaction_ID= @Transaction_ID
		;WITH Unit_Price_DATA AS (
															SELECT 
															'R' AS [Type]
														,	ISNULL(SUM(Quantity),0) AS Quantity
														,	ISNULL(SUM(Quantity*Unit_Price) + SUM(ISNULL(Handling_Charges,0)),0) AS TotalPrice 
														,	Item_ID
														,	Warehouse_ID
															FROM RECEIPT_DETAIL RD  WITH (NOLOCK)
															JOIN RECEIPT_MASTER RM	 WITH (NOLOCK) ON	RD.Receipt_Master_ID = RM.Receipt_Master_ID 
															WHERE 1=1
															AND RM.Is_Active = 1
															AND RM.Document_ID <> 43 AND RM.Origin_Type <> 'W' 
															AND (RM.Checked_By <>'' AND RM.Checked_By IS NOT NULL) 
															AND CONVERT(DATE,RM.RECEIPT_DATE) >= CONVERT(DATE,@MonthStartDate)
															AND (RM.Branch_ID = @Property_ID OR @Property_ID = -1)
															AND RD.Item_ID = @ItemID
															AND RM.Warehouse_ID = @Warehouse_ID
															AND RM.RECEIPT_DATE < IsNull(@DateDays,RM.RECEIPT_DATE) 
															GROUP BY 
															Item_ID
														,	Warehouse_ID  

															UNION ALL

															SELECT 
															'I' AS [Type]
														,	ISNULL(SUM(Quantity),0) AS Quantity 
														,	ISNULL(SUM(Quantity * UnitPrice),0) TotalPrice
														,	Item_ID
														,	Warehouse_ID
															FROM ISSUE_DETAIL ID WITH (NOLOCK)
															JOIN ISSUE_MASTER IM WITH (NOLOCK) ON ID.Transaction_ID=IM.Transaction_ID 
															WHERE 1=1 
															AND IM.Is_Active=1 
															AND CONVERT(DATE,IM.ISSUE_DATE) >= CONVERT(DATE,@MonthStartDate)      
															AND IM.ISSUE_DATE < ISNULL(@DateDays,ISSUE_DATE) 
															AND (IM.Checked_By <> '' AND IM.Checked_By IS NOT NULL)
															AND (IM.Branch_ID = @Property_ID OR @Property_ID = -1)
															AND ID.item_id = @ItemID
															AND IM.Warehouse_ID = @Warehouse_id
															GROUP BY 
															Item_ID
														,	Warehouse_ID

															UNION ALL 

															SELECT 
															'F' AS [Type]
														,	Balance_Quantity
														,	Balance_Quantity * ISNULL(Unit_Price,0) AS TotalPrice
														,	ItemID 
														,	FYB.Warehouse_ID 
															FROM @LastMonthClosingStock FYB
															WHERE 1=1
															AND	CONVERT(DATE,Balance_Date) = CONVERT(DATE,@MonthStartDate) 
															AND Warehouse_ID = @Warehouse_ID
															AND ItemID = @ItemID
															AND (FYB.Property_ID = @Property_ID OR @Property_ID = -1)

															)
	
		,CalculateUnit_Price AS								(  
																SELECT
																(SUM(CASE WHEN Type='F' THEN Quantity ELSE 0 END) + SUM(CASE WHEN Type='R' THEN Quantity ELSE 0 END)) - SUM(CASE WHEN Type='I' THEN Quantity ELSE 0 END) AS Total_Quantity
														   ,	(SUM(CASE WHEN Type='F' THEN TotalPrice ELSE 0 END) + SUM(CASE WHEN Type='R' THEN TotalPrice ELSE 0 END)) - SUM(CASE WHEN Type='I' THEN TotalPrice ELSE 0 END) AS Total_Price 
														   ,	Item_ID
														   ,	Warehouse_ID
																FROM Unit_Price_DATA 
																WHERE 1=1
																AND Item_ID= @ItemID 
																GROUP BY 
																Item_ID
															,	Warehouse_ID

															) 
								 
															 SELECT  @Calculated_Unit_Price = ROUND(ss.Total_Price / (CASE WHEN ss.Total_Quantity = 0 THEN 1 ELSE ss.Total_Quantity END) ,2) 
															 FROM CalculateUnit_Price ss
															 WHERE Item_ID = @ItemID

		UPDATE ID
		SET ID.UnitPrice = CAST(@Calculated_Unit_Price AS DECIMAL(18,2))
		FROM ISSUE_DETAIL ID
		INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
		WHERE 1=1
		AND IM.Transaction_ID = @Transaction_ID
		AND ID.Item_ID = @ItemID

		IF EXISTS (SELECT Receipt_Date
					FROM RECEIPT_MASTER WITH (NOLOCK)
					WHERE 1=1
					AND DocumentTR_ID = 'Store Return'
					AND Is_Active = 1
					AND Issue_Note_Transaction_ID = @Transaction_ID
					AND (Checked_By <> '' OR Checked_By IS NOT NULL))
		
		BEGIN

				SELECT @StoreReturnDate = Receipt_Date
					FROM RECEIPT_MASTER WITH (NOLOCK)
					WHERE 1=1
					AND DocumentTR_ID = 'Store Return'
					AND Is_Active = 1
					AND Issue_Note_Transaction_ID = @Transaction_ID
					AND (Checked_By <> '' OR Checked_By IS NOT NULL)

			UPDATE RD
			SET RD.Unit_Price = CAST(@Calculated_Unit_Price AS DECIMAL(18,2))
			FROM RECEIPT_DETAIL RD
			INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
			WHERE 1=1
			AND RM.Issue_Note_Transaction_ID = @Transaction_ID
			AND RD.Item_ID = @ItemID


			IF @Issue_Date > @StoreReturnDate
			BEGIN
			
			SET @ReceiptDateTime = DATEADD(mi, 2, @ReceiptDateTime)
			UPDATE RECEIPT_MASTER
			SET Receipt_Date = @ReceiptDateTime
			,	Make_Date = @ReceiptDateTime
			,	Checked_Date = @ReceiptDateTime
			WHERE 1=1
			AND Issue_Note_Transaction_ID = @Transaction_ID

			SELECT @StoreReturnID = Receipt_Master_ID 
			FROM RECEIPT_MASTER WITH (NOLOCK)
			WHERE 1=1
			AND DocumentTR_ID = 'Store Return'
			AND Is_Active = 1
			AND Issue_Note_Transaction_ID = @Transaction_ID
			AND (Checked_By <> '' OR Checked_By IS NOT NULL)

			SELECT @StoreReturnTransaction = Transaction_ID 
			FROM RECEIPT_MASTER WITH (NOLOCK)
			WHERE 1=1
			AND DocumentTR_ID = 'Store Return'
			AND Is_Active = 1
			AND Issue_Note_Transaction_ID = @Transaction_ID
			AND (Checked_By <> '' OR Checked_By IS NOT NULL)

			UPDATE CURRENT_BALANCE
			SET Created_Date = @ReceiptDateTime
			WHERE 1=1
			AND Transaction_ID = @StoreReturnTransaction

			UPDATE PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN
			SET Send_Date = @ReceiptDateTime
			WHERE Transaction_ID = @StoreReturnID

			END

		END

		--SELECT CONVERT(DECIMAL(18,2),@Calculated_Unit_Price)
			  COMMIT TRANSACTION 
		ENd
			  
			
		END TRY
        BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			
		Rollback Transaction
	  END CATCH

    END
 END
