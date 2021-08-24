IF OBJECTPROPERTY(OBJECT_ID('SP_MONTHLY_STOCK_DETAIL_BY_PROPERTY'), N'IsProcedure') = 1
DROP PROCEDURE SP_MONTHLY_STOCK_DETAIL_BY_PROPERTY
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Startup Data on Base of User ID.

AZ = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        18-11-2020       AZs		Created.                  

</ChangeLog>

*******************************************************************************
*/

Create PROCEDURE [dbo].[SP_MONTHLY_STOCK_DETAIL_BY_PROPERTY]
	@Warehouse_id		INt ,
	@BalanceDate		DATETIME,
	@Property_ID		INT,
	@Closing_By_ID      INt

AS
BEGIN

	DECLARE @StartDate			DATETIME
      , @EndDate				AS DATETIME
	  , @BalQuantity			AS money
	  , @MonthStartDate			Datetime
	  , @MonthEndDate			datetime
	  , @Count					int= 0
      , @Index					int
	  , @DateDays				Datetime
	  , @Index1					int
	  , @Count1					int
	  , @ItemID					nvarchar(100)
	  , @Calculated_Unit_Price	money
	  , @ID						int
	  , @tState					nvarchar(max) 
	  , @ERROR					Nvarchar(Max)   
	  , @UnitPrice				money
	  , @TransactionID			Nvarchar(Max)   
	  , @Item_ID				Nvarchar(Max)   
	  ,	@Warehouseid			int,@StoreReturnID int, @StoreReturnTransaction Varchar(255), @StoreReturnDate Datetime ,		@ReceiptDateTime		DATETIME
	  ,@Issue_Date Datetime, @StoreReturnUnitPrice decimal(18,2)
 BEGIN
     BEGIN TRY
		 BEGIN
		   BEGIN Transaction

		   SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, @BalanceDate) , 0) 
		   SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, @BalanceDate), 0)))

		    IF EXISTS (select 1 from MONTHLY_STOCK_DETAIL_BY_PROPERTY WHERE 1=1 and Convert(Date,balance_Date) =Convert(date,(@MonthEndDate + 1)) and warehouse_id = @Warehouse_id and property_id =@Property_ID)
	               BEGIN
				    
				     SET @ERROR='Error: This store is closed.'
					 RAISERROR (@ERROR,16,1)
					 RETURN
				   END
				   
	          ELSE

			BEGIN
								DECLARE @Calander   Table		 (iSNo                INT IDENTITY(1,1)
																 ,DateDays			  DATETIME)

								DECLARE @LastMonthClosingStock Table	  (iSNo              INT IDENTITY(1,1)
																		  ,Stock_Detail_ID   INT
																		  ,ItemID			 NVARCHAR(100)
																		  ,Balance_Quantity	 MONEY 
																		  ,Balance_Date		 DATETIME
																		  ,Warehouse_ID		 INT
																		  ,Unit_Price		 MONEY
																		  ,Property_ID		 INT)

								DECLARE @NullUnitPriceUpdate Table	(iSNo					int IDENTITY(1,1)
																	  ,iBalanceDate			DATETIME
																	  ,iProperty_ID			INT
																	  ,iWarehouse_id	    INT 
																	  ,iDateDays		    DATETIME
																	  ,iItem_ID   			NVARCHAR(100)
																	  ,iUnit_Price			MONEY
																	  ,iTransactionID		NVARCHAR(200)
																	  ,iIssueDate			DATETIME
																	  ,irownumber			INT
																	   )
	
							INSERT INTO @Calander -- Get All Issue Note
							SELECT DISTINCT im.Issue_Date
							FROM ISSUE_MASTER im
							INNER JOIN ISSUE_DETAIL id on im.Transaction_ID = id.Transaction_ID
							WHERE 1=1
							AND Branch_ID = @Property_ID
							AND CONVERT(Date,Issue_Date)  Between CONVERT(Date,@MonthStartDate) and CONVERT(Date,@MonthEndDate)
							AND im.Is_Active= 1
							AND im.Warehouse_ID = @Warehouse_id
							AND (Checked_By is not null and Checked_By <> '')
							--AND im.Transaction_ID= 'HHLIN2021022122' 
							ORDER BY im.Issue_Date

				BEGIN
				  SELECT @Count  = COUNT(iSNo) FROM @Calander
				   SELECT @Index = 1
                     IF @Count > 0
					    BEGIN --2 
					      WHILE (@Index <= @Count)
							  BEGIN
										  SELECT @DateDays = DateDays FROM @Calander WHERE 1=1 AND iSNo = @Index

										    INSERT INTO @NullUnitPriceUpdate
																(iBalanceDate
																,iProperty_ID
																,iWarehouse_id
																,iDateDays
																,iItem_ID
																,iUnit_Price
																,iTransactionID
																,iIssueDate
																,irownumber)

													SELECT	 @BalanceDate
															,@Property_ID
															,@Warehouse_id
															,@DateDays
															,id.Item_ID
															,ISNULl(ROUND(dbo.GET_UNIT_PRICE_BY_MONTH_CLOSE(@BalanceDate,@Property_ID,@Warehouse_id,@DateDays,id.Item_ID),2),0) 
															,im.transaction_ID
															,im.Issue_Date,
															Row_Number() Over ( Order By im.Transaction_ID ) 
													FROM ISSUE_MASTER im
													INNER JOIN ISSUE_DETAIL id on im.Transaction_ID = id.Transaction_ID and im.Issue_Date =  @DateDays
													WHERE 1=1
													AND Branch_ID		= @Property_ID
													AND Issue_Date		= @DateDays
													AND IM.Is_Active	= 1 
													AND IM.Document_ID	= 3
													AND IM.Warehouse_ID = @Warehouse_id
													

													  SELECT @Count1  = COUNT(iSNo) 
													   FROM @NullUnitPriceUpdate 
													  WHERE 1=1
													  AND iIssueDate		= @DateDays

														SELECT @Index1 = 1
															IF @Count1 > 0
																BEGIN --2  
																	 WHILE (@Index1 <= @Count1)
																		BEGIN
																			SELECT 
																			@UnitPrice		= iUnit_Price
																		   ,@TransactionID	= iTransactionID
																		   ,@Property_ID	= iProperty_ID
																		   ,@Item_ID		= iItem_ID
																		   ,@Warehouseid	= iWarehouse_id
																		   FROM @NullUnitPriceUpdate 
																		   WHERE irownumber = @Index1
																		   AND iIssueDate=  @DateDays

																			 IF ISNULL(@UnitPrice,0) <= 0
																				   BEGIN   
																				     Exec dbo.UPDATE_NULLVALUE_UNIT_PRICE @TransactionID,@Item_ID,@DateDays,@Property_ID,@Warehouseid
																				    END
																			 ELSE
																				   BEGIN
																 
																			UPDATE id
																			SET id.UnitPrice = @UnitPrice--ROUND(dbo.GET_UNIT_PRICE_BY_MONTH_CLOSE(@BalanceDate,@Property_ID,@Warehouse_id,@DateDays,id.Item_ID),2)
																			FROM ISSUE_MASTER im
																			INNER JOIN ISSUE_DETAIL id on im.Transaction_ID = id.Transaction_ID and im.Issue_Date =  @DateDays
																			WHERE 1=1
																			AND Branch_ID		= @Property_ID
																			AND Issue_Date		= @DateDays
																			AND IM.Is_Active	= 1 
																			AND IM.Document_ID	= 3
																			AND IM.Warehouse_ID = @Warehouse_id
																			and id.Item_ID = @Item_ID
																			and im.Transaction_ID = @TransactionID

																		 IF EXISTS (SELECT Receipt_Date
																						FROM RECEIPT_MASTER
																						WHERE 1=1
																						AND DocumentTR_ID = 'Store Return'
																						AND Is_Active = 1
																						AND Issue_Note_Transaction_ID = @TransactionID
																						AND (Checked_By <> '' OR Checked_By IS NOT NULL))
		
																			BEGIN

																			 SELECT 
																					@UnitPrice		= iUnit_Price
																				   ,@TransactionID	= iTransactionID
																				   ,@Property_ID	= iProperty_ID
																				   ,@Item_ID		= iItem_ID
																				   ,@Warehouseid	= iWarehouse_id
																				   FROM @NullUnitPriceUpdate 
																				   WHERE irownumber = @Index1
																				   and iIssueDate=  @DateDays

																			 SELECT @Issue_Date = Issue_Date,@StoreReturnUnitPrice = id.UnitPrice
																			 FROM ISSUE_MASTER im
																			 INNER JOIN ISSUE_DETAIL id on im.Transaction_ID=  id.Transaction_ID
																			 WHERE 1=1
																			 AND im.Transaction_ID= @TransactionID
																			 AND id.Item_ID=  @Item_ID 
														 
			
																			SET @ReceiptDateTime = DATEADD(mi, 2, @Issue_Date)
																			UPDATE RECEIPT_MASTER
																			SET Receipt_Date = @ReceiptDateTime
																			,	Make_Date = @ReceiptDateTime
																			,	Checked_Date = @ReceiptDateTime
																			WHERE 1=1
																			AND Issue_Note_Transaction_ID = @TransactionID

																			SELECT @StoreReturnID = Receipt_Master_ID 
																			FROM RECEIPT_MASTER
																			WHERE 1=1
																			AND DocumentTR_ID = 'Store Return'
																			AND Is_Active = 1
																			AND Issue_Note_Transaction_ID = @TransactionID
																			AND (Checked_By <> '' OR Checked_By IS NOT NULL)

																			SELECT @StoreReturnTransaction = Transaction_ID 
																			FROM RECEIPT_MASTER
																			WHERE 1=1
																			AND DocumentTR_ID = 'Store Return'
																			AND Is_Active = 1
																			AND Issue_Note_Transaction_ID = @TransactionID
																			AND (Checked_By <> '' OR Checked_By IS NOT NULL)

																			UPDATE CURRENT_BALANCE
																			SET Created_Date = @ReceiptDateTime
																			WHERE 1=1
																			AND Transaction_ID = @StoreReturnTransaction

																			UPDATE PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN
																			SET Send_Date = @ReceiptDateTime
																			WHERE Transaction_ID = @StoreReturnID 
														 
																			UPDATE RD
																			SET RD.Unit_Price = CAST(@StoreReturnUnitPrice AS DECIMAL(18,2))
																			FROM RECEIPT_DETAIL RD
																			INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
																			WHERE 1=1
																			AND RM.Issue_Note_Transaction_ID = @TransactionID
																			AND RD.Item_ID = @Item_ID	

																			END
																        END
																    SET @Index1 = @Index1 + 1
																END
															END
													   SET @Index = @Index + 1
												 END
											END
										END
									END
					COMMIT TRANSACTION 
		END

		END TRY
				BEGIN CATCH
					SET @tState = ERROR_MESSAGE()
			
				Rollback Transaction
	    END CATCH
    END
 END