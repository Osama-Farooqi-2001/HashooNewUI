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

DECLARE @StartDate				DATETIME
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
	  ,@ERROR Nvarchar(Max)
	  ,@Transaction_ID			nvarchar(100)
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

	

	Declare @Calander   Table		 (iSNo                int IDENTITY(1,1)
								     ,DateDays			  Datetime
									 ,iTransaction_ID	NVARCHAR(60))
	Declare @LastMonthClosingStock Table (iSNo               int IDENTITY(1,1)
										  ,Stock_Detail_ID   int
										  ,ItemID			 Nvarchar(100)
										  ,Balance_Quantity	 Money 
										  ,Balance_Date		 Datetime
										  ,Warehouse_ID		 int
										  ,Unit_Price		 money
										  ,Property_ID		 int)

		SELECT	@EndDate   = End_Date
		,		@StartDate = Start_Date
		FROM Setup_Financial_Year_Master
		WHERE @BalanceDate BETWEEN Start_Date AND End_Date
	
		INSERT INTO @Calander
		SELECT DISTINCT im.Issue_Date,im.Transaction_ID
		FROM ISSUE_MASTER_TEMP im
		INNER JOIN ISSUE_DETAIL_TEMP id on im.Transaction_ID = id.Transaction_ID
		WHERE 1=1
		AND Branch_ID = @Property_ID
		AND CONVERT(Date,Issue_Date) BETWEEN CONVERT(Date,@MonthStartDate) AND CONVERT(Date,@MonthEndDate)
		AND im.Is_Active= 1
		AND im.Warehouse_ID = @Warehouse_id
		AND (Checked_By IS NOT NULL OR Checked_By <> '')
		ORDER BY im.Issue_Date

		BEGIN

		INSERT INTO ISSUE_MASTER_HISTORY(
							   [Transaction_ID]
							  ,[DocumentTR_ID]
							  ,[Source_Ref_No]
							  ,[External_Ref_No1]
							  ,[Issue_Date]
							  ,[Document_ID]
							  ,[Section_ID]
							  ,[Purpose_ID]
							  ,[PH_Link_Detail_ID]
							  ,[Make_Date]
							  ,[Make_ID]
							  ,[Edit_By]
							  ,[Edit_Date]
							  ,[Checked_By]
							  ,[Checked_Date]
							  ,[Received_By]
							  ,[Received_Date]
							  ,[Issue_ID]
							  ,[Issue_Type]
							  ,[Warehouse_ID]
							  ,[Service_ID]
							  ,[External_Ref_No2]
							  ,[Sent_By]
							  ,[Sent_To]
							  ,[Sending_Reason]
							  ,[Is_Active]
							  ,[Job_Code]
							  ,[Projection_Code]
							  ,[Approved2_By]
							  ,[Approved2_Date]
							  ,[Billing_Date]
							  ,[CRC_Code]
							  ,[Status_Changed_By_ID]
							  ,[Status_Changed_Date]
							  ,[Branch_ID]
							  ,[Receipt_Master_ID]
							  ,[From_Department_ID]
							  ,[posted_in_gl]
							  ,[Expenditure_Type_ID]
							  ,[Posting_By]
							  ,[Posting_Date])

		  SELECT   [Transaction_ID]
				  ,[DocumentTR_ID]
				  ,[Source_Ref_No]
				  ,[External_Ref_No1]
				  ,[Issue_Date]
				  ,[Document_ID]
				  ,[Section_ID]
				  ,[Purpose_ID]
				  ,[PH_Link_Detail_ID]
				  ,[Make_Date]
				  ,[Make_ID]
				  ,[Edit_By]
				  ,[Edit_Date]
				  ,[Checked_By]
				  ,[Checked_Date]
				  ,[Received_By]
				  ,[Received_Date]
				  ,[Issue_ID]
				  ,[Issue_Type]
				  ,[Warehouse_ID]
				  ,[Service_ID]
				  ,[External_Ref_No2]
				  ,[Sent_By]
				  ,[Sent_To]
				  ,[Sending_Reason]
				  ,[Is_Active]
				  ,[Job_Code]
				  ,[Projection_Code]
				  ,[Approved2_By]
				  ,[Approved2_Date]
				  ,[Billing_Date]
				  ,[CRC_Code]
				  ,[Status_Changed_By_ID]
				  ,[Status_Changed_Date]
				  ,[Branch_ID]
				  ,[Receipt_Master_ID]
				  ,[From_Department_ID]
				  ,[posted_in_gl]
				  ,[Expenditure_Type_ID]
				  ,[Posting_By]
				  ,[Posting_Date]
		  FROM ISSUE_MASTER
		  WHERE 1=1
		  AND Branch_ID = @Property_ID
		  AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
		  AND Warehouse_ID = @Warehouse_id
		
		END

		BEGIN

		INSERT INTO ISSUE_DETAIL_HISTORY([Transaction_ID]
								  ,[Item_ID]
								  ,[Serial_No]
								  ,[Quantity]
								  ,[From_Site_ID]
								  ,[To_Site_ID]
								  ,[Item_Nature_ID]
								  ,[Status]
								  ,[Type]
								  ,[UnitPrice]
								  ,[Description]
								  ,[From_Serial_No]
								  ,[To_Serial_no])
				SELECT im.[Transaction_ID]
								  ,[Item_ID]
								  ,[Serial_No]
								  ,[Quantity]
								  ,[From_Site_ID]
								  ,[To_Site_ID]
								  ,[Item_Nature_ID]
								  ,[Status]
								  ,[Type]
								  ,[UnitPrice]
								  ,[Description]
								  ,[From_Serial_No]
								  ,[To_Serial_no]
				FROM ISSUE_MASTER IM
				INNER JOIN ISSUE_DETAIL ID ON IM.TRANSACTION_ID = ID.TRANSACTION_ID
				WHERE 1=1
				AND Branch_ID = @Property_ID
		        AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
				AND Warehouse_ID = @Warehouse_id

		END


		BEGIN

       

       SELECT @Count  = COUNT(iSNo) FROM @Calander
			   SELECT @Index = 1
                     IF @Count > 0
                     BEGIN --2  
                        WHILE (@Index <= @Count)
                         BEGIN --1
                            SELECT @DateDays = DateDays, @Transaction_ID = iTransaction_ID FROM @Calander WHERE 1=1 AND iSNo = @Index

							--SELECT @DateDays datedays,@Transaction_ID transactionid
							UPDATE id
							SET id.UnitPrice = ROUND(dbo.GET_UNIT_PRICE_BY_MONTH_CLOSE(@BalanceDate,@Property_ID,@Warehouse_id,@DateDays,id.Item_ID),2)
							FROM ISSUE_MASTER_TEMP im
							INNER JOIN ISSUE_DETAIL_TEMP id on im.Transaction_ID = id.Transaction_ID AND im.Issue_Date =  @DateDays
							WHERE 1=1
							AND Branch_ID		= @Property_ID
							AND Issue_Date		= @DateDays
							AND IM.Is_Active	= 1 
							AND IM.Document_ID	= 3
							AND IM.Transaction_ID = @Transaction_ID
							AND IM.Warehouse_ID = @Warehouse_id

							IF EXISTS (SELECT Receipt_Date
											FROM RECEIPT_MASTER
											WHERE 1=1
											AND (DocumentTR_ID = 'Store Return')
											AND (Is_Active = 1)
											AND (Issue_Note_Transaction_ID = @Transaction_ID)
											AND (Checked_By <> '' OR Checked_By IS NOT NULL))
								BEGIN -- BEGIN IF EXIST

									UPDATE RD
									SET RD.Unit_Price = idt.UnitPrice
									FROM RECEIPT_DETAIL RD
									INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
									INNER JOIN ISSUE_MASTER_TEMP imt ON imt.transaction_ID = rm.Issue_Note_Transaction_ID
									INNER JOIN ISSUE_DETAIL_TEMP idt ON idt.transaction_id = imt.transaction_id AND rd.Item_ID = idt.Item_ID
									WHERE 1=1
									AND RM.Issue_Note_Transaction_ID = @Transaction_ID
						
								END

                            SET @Index = @Index + 1
                         END --1
                     END --2     
               END
			   END
			   END
			   COMMIT TRANSACTION 
			
		END TRY
      BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	  END CATCH

    END
 END


--Create PROCEDURE [dbo].[SP_MONTHLY_STOCK_DETAIL_BY_PROPERTY]
--	@Warehouse_id		INt ,
--	@BalanceDate		DATETIME,
--	@Property_ID		INT,
--	@Closing_By_ID      INt

--AS
--BEGIN

--	DECLARE @StartDate			DATETIME
--      , @EndDate				AS DATETIME
--	  , @BalQuantity			AS money
--	  , @MonthStartDate			Datetime
--	  , @MonthEndDate			datetime
--	  , @Count					int= 0
--      , @Index					int
--	  , @DateDays				Datetime
--	  , @Index1					int
--	  , @Count1					int
--	  , @ItemID					nvarchar(100)
--	  , @Calculated_Unit_Price	money
--	  , @ID						int
--	  , @tState					nvarchar(max) 
--	  , @ERROR					Nvarchar(Max)   
--	  , @UnitPrice				money
--	  , @TransactionID			Nvarchar(Max)   
--	  , @Item_ID				Nvarchar(Max)   
--	  ,	@Warehouseid			int,@StoreReturnID int, @StoreReturnTransaction Varchar(255), @StoreReturnDate Datetime ,		@ReceiptDateTime		DATETIME
--	  ,@Issue_Date Datetime, @StoreReturnUnitPrice decimal(18,2)
-- BEGIN
--     BEGIN TRY
--		 BEGIN
--		   BEGIN Transaction

--		   SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, @BalanceDate) , 0) 
--		   SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, @BalanceDate), 0)))

--		    IF EXISTS (select 1 from MONTHLY_STOCK_DETAIL_BY_PROPERTY WHERE 1=1 and Convert(Date,balance_Date) =Convert(date,(@MonthEndDate + 1)) and warehouse_id = @Warehouse_id and property_id =@Property_ID)
--	               BEGIN
				    
--				     SET @ERROR='Error: This store is closed.'
--					 RAISERROR (@ERROR,16,1)
--					 RETURN
--				   END
				   
--	          ELSE

--			BEGIN
--								DECLARE @Calander   Table		 (iSNo                INT IDENTITY(1,1)
--																 ,DateDays			  DATETIME)

--								DECLARE @LastMonthClosingStock Table	  (iSNo              INT IDENTITY(1,1)
--																		  ,Stock_Detail_ID   INT
--																		  ,ItemID			 NVARCHAR(100)
--																		  ,Balance_Quantity	 MONEY 
--																		  ,Balance_Date		 DATETIME
--																		  ,Warehouse_ID		 INT
--																		  ,Unit_Price		 MONEY
--																		  ,Property_ID		 INT)

--								DECLARE @NullUnitPriceUpdate Table	(iSNo					int IDENTITY(1,1)
--																	  ,iBalanceDate			DATETIME
--																	  ,iProperty_ID			INT
--																	  ,iWarehouse_id	    INT 
--																	  ,iDateDays		    DATETIME
--																	  ,iItem_ID   			NVARCHAR(100)
--																	  ,iUnit_Price			MONEY
--																	  ,iTransactionID		NVARCHAR(200)
--																	  ,iIssueDate			DATETIME
--																	  ,irownumber			INT
--																	   )
	
--							INSERT INTO @Calander -- Get All Issue Note
--							SELECT DISTINCT im.Issue_Date
--							FROM ISSUE_MASTER im WITH (NOLOCK)
--							INNER JOIN ISSUE_DETAIL id  WITH (NOLOCK) on im.Transaction_ID = id.Transaction_ID
--							WHERE 1=1
--							AND Branch_ID = @Property_ID
--							AND CONVERT(Date,Issue_Date)  Between CONVERT(Date,@MonthStartDate) and CONVERT(Date,@MonthEndDate)
--							AND im.Is_Active= 1
--							AND im.Warehouse_ID = @Warehouse_id
--							AND (Checked_By is not null and Checked_By <> '')
--							--AND im.Transaction_ID= 'HHLIN2021022122' 
--							ORDER BY im.Issue_Date

--				BEGIN
--				  SELECT @Count  = COUNT(iSNo) FROM @Calander
--				   SELECT @Index = 1
--                     IF @Count > 0
--					    BEGIN --2 
--					      WHILE (@Index <= @Count)
--							  BEGIN
--										  SELECT @DateDays = DateDays FROM @Calander WHERE 1=1 AND iSNo = @Index

--										    INSERT INTO @NullUnitPriceUpdate
--																(iBalanceDate
--																,iProperty_ID
--																,iWarehouse_id
--																,iDateDays
--																,iItem_ID
--																,iUnit_Price
--																,iTransactionID
--																,iIssueDate
--																,irownumber)

--													SELECT	 @BalanceDate
--															,@Property_ID
--															,@Warehouse_id
--															,@DateDays
--															,id.Item_ID
--															,ISNULl(ROUND(dbo.GET_UNIT_PRICE_BY_MONTH_CLOSE(@BalanceDate,@Property_ID,@Warehouse_id,@DateDays,id.Item_ID),2),0) 
--															,im.transaction_ID
--															,im.Issue_Date,
--															Row_Number() Over ( Order By im.Transaction_ID ) 
--													FROM ISSUE_MASTER  im WITH (NOLOCK)
--													INNER JOIN ISSUE_DETAIL id WITH (NOLOCK) on im.Transaction_ID = id.Transaction_ID and im.Issue_Date =  @DateDays
--													WHERE 1=1
--													AND Branch_ID		= @Property_ID
--													AND Issue_Date		= @DateDays
--													AND IM.Is_Active	= 1 
--													AND IM.Document_ID	= 3
--													AND IM.Warehouse_ID = @Warehouse_id
													

--													  SELECT @Count1  = COUNT(iSNo) 
--													   FROM @NullUnitPriceUpdate 
--													  WHERE 1=1
--													  AND iIssueDate		= @DateDays

--														SELECT @Index1 = 1
--															IF @Count1 > 0
--																BEGIN --2  
--																	 WHILE (@Index1 <= @Count1)
--																		BEGIN
--																			SELECT 
--																			@UnitPrice		= iUnit_Price
--																		   ,@TransactionID	= iTransactionID
--																		   ,@Property_ID	= iProperty_ID
--																		   ,@Item_ID		= iItem_ID
--																		   ,@Warehouseid	= iWarehouse_id
--																		   FROM @NullUnitPriceUpdate 
--																		   WHERE irownumber = @Index1
--																		   AND iIssueDate=  @DateDays

--																			 IF ISNULL(@UnitPrice,0) <= 0
--																				   BEGIN   
--																				     Exec dbo.UPDATE_NULLVALUE_UNIT_PRICE @TransactionID,@Item_ID,@DateDays,@Property_ID,@Warehouseid
--																				    END
--																			 ELSE
--																				   BEGIN
																 
--																			UPDATE id
--																			SET id.UnitPrice = @UnitPrice--ROUND(dbo.GET_UNIT_PRICE_BY_MONTH_CLOSE(@BalanceDate,@Property_ID,@Warehouse_id,@DateDays,id.Item_ID),2)
--																			FROM ISSUE_MASTER im 
--																			INNER JOIN ISSUE_DETAIL id on im.Transaction_ID = id.Transaction_ID and im.Issue_Date =  @DateDays
--																			WHERE 1=1
--																			AND Branch_ID		= @Property_ID
--																			AND Issue_Date		= @DateDays
--																			AND IM.Is_Active	= 1 
--																			AND IM.Document_ID	= 3
--																			AND IM.Warehouse_ID = @Warehouse_id
--																			and id.Item_ID = @Item_ID
--																			and im.Transaction_ID = @TransactionID

--																		 IF EXISTS (SELECT Receipt_Date
--																						FROM RECEIPT_MASTER WITH (NOLOCK)
--																						WHERE 1=1
--																						AND DocumentTR_ID = 'Store Return'
--																						AND Is_Active = 1
--																						AND Issue_Note_Transaction_ID = @TransactionID
--																						AND (Checked_By <> '' OR Checked_By IS NOT NULL))
		
--																			BEGIN

--																			 SELECT 
--																					@UnitPrice		= iUnit_Price
--																				   ,@TransactionID	= iTransactionID
--																				   ,@Property_ID	= iProperty_ID
--																				   ,@Item_ID		= iItem_ID
--																				   ,@Warehouseid	= iWarehouse_id
--																				   FROM @NullUnitPriceUpdate 
--																				   WHERE irownumber = @Index1
--																				   and iIssueDate=  @DateDays

--																			 SELECT @Issue_Date = Issue_Date,@StoreReturnUnitPrice = id.UnitPrice
--																			 FROM ISSUE_MASTER im WITH (NOLOCK)
--																			 INNER JOIN ISSUE_DETAIL id WITH (NOLOCK) on im.Transaction_ID=  id.Transaction_ID
--																			 WHERE 1=1
--																			 AND im.Transaction_ID= @TransactionID
--																			 AND id.Item_ID=  @Item_ID 
														 
			
--																			SET @ReceiptDateTime = DATEADD(mi, 2, @Issue_Date)
--																			UPDATE RECEIPT_MASTER 
--																			SET Receipt_Date = @ReceiptDateTime
--																			,	Make_Date = @ReceiptDateTime
--																			,	Checked_Date = @ReceiptDateTime
--																			WHERE 1=1
--																			AND Issue_Note_Transaction_ID = @TransactionID

--																			SELECT @StoreReturnID = Receipt_Master_ID 
--																			FROM RECEIPT_MASTER WITH (NOLOCK)
--																			WHERE 1=1
--																			AND DocumentTR_ID = 'Store Return'
--																			AND Is_Active = 1
--																			AND Issue_Note_Transaction_ID = @TransactionID
--																			AND (Checked_By <> '' OR Checked_By IS NOT NULL)

--																			SELECT @StoreReturnTransaction = Transaction_ID 
--																			FROM RECEIPT_MASTER WITH (NOLOCK)
--																			WHERE 1=1
--																			AND DocumentTR_ID = 'Store Return'
--																			AND Is_Active = 1
--																			AND Issue_Note_Transaction_ID = @TransactionID
--																			AND (Checked_By <> '' OR Checked_By IS NOT NULL)

--																			UPDATE CURRENT_BALANCE  
--																			SET Created_Date = @ReceiptDateTime
--																			WHERE 1=1
--																			AND Transaction_ID = @StoreReturnTransaction

--																			UPDATE PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN
--																			SET Send_Date = @ReceiptDateTime
--																			WHERE Transaction_ID = @StoreReturnID 
														 
--																			UPDATE RD
--																			SET RD.Unit_Price = CAST(@StoreReturnUnitPrice AS DECIMAL(18,2))
--																			FROM RECEIPT_DETAIL RD 
--																			INNER JOIN RECEIPT_MASTER RM  ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
--																			WHERE 1=1
--																			AND RM.Issue_Note_Transaction_ID = @TransactionID
--																			AND RD.Item_ID = @Item_ID	

--																			END
--																        END
--																    SET @Index1 = @Index1 + 1
--																END
--															END
--													   SET @Index = @Index + 1
--												 END
--											END
--										END
--									END
--					COMMIT TRANSACTION 
--		END

--		END TRY
--				BEGIN CATCH
--					SET @tState = ERROR_MESSAGE()
			
--				Rollback Transaction
--	    END CATCH
--    END
-- END