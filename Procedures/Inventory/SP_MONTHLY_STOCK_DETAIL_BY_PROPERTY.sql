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

CREATE PROCEDURE [dbo].[SP_MONTHLY_STOCK_DETAIL_BY_PROPERTY] --9,'2022-11-30', 9, 155
	@Warehouse_id		INt ,
	@BalanceDate		DATETIME,
	@Property_ID		INT,
	@Closing_By_ID      INt

AS

BEGIN--PROCEDURE START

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
	  , @ERROR Nvarchar(Max)
	  , @Transaction_ID			nvarchar(100)

	BEGIN -- MAIN START
		
		BEGIN TRY
		BEGIN -- BEGIN TRY
		   
		   BEGIN TRANSACTION

		   SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, @BalanceDate) , 0) 
		   SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, @BalanceDate), 0)))
			
			IF EXISTS (SELECT 1 FROM MONTHLY_STOCK_DETAIL_BY_PROPERTY WHERE 1=1 AND CONVERT(DATE,balance_Date) = CONVERT(DATE,(@MonthEndDate + 1)) AND warehouse_id = @Warehouse_id AND property_id =@Property_ID)
	               BEGIN --IF EXISTS
				    
				     SET @ERROR='Error: This store is closed.'
					 RAISERROR (@ERROR,16,1)
					 RETURN
				   END -- IF EXISTS

			ELSE

					BEGIN -- ELSE IF EXISTS

	

						DECLARE @Calendar				TABLE		 (
																		iSNo					INT IDENTITY(1,1)
																	,	DateDays				DATETIME
																	,	iTransaction_ID			NVARCHAR(60)
														
																	)

						DECLARE @LastMonthClosingStock	TABLE		(
																		iSNo                INT IDENTITY(1,1)
																	,	Stock_Detail_ID		INT
																	,	ItemID				NVARCHAR(100)
																	,	Balance_Quantity	MONEY 
																	,	Balance_Date		DATETIME
																	,	Warehouse_ID		INT
																	,	Unit_Price			MONEY
																	,	Property_ID			INT
														
																	)

						SELECT	@EndDate   = End_Date
					,			@StartDate = Start_Date
								FROM Setup_Financial_Year_Master
								WHERE @BalanceDate BETWEEN Start_Date AND End_Date
	
						INSERT INTO @Calendar
						SELECT DISTINCT im.Issue_Date,im.Transaction_ID
						FROM ISSUE_MASTER_TEMP im
						INNER JOIN ISSUE_DETAIL_TEMP id on im.Transaction_ID = id.Transaction_ID
						WHERE 1=1
						AND (Checked_By IS NOT NULL OR Checked_By <> '')
						AND Branch_ID = @Property_ID
						AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
						AND im.Is_Active= 1
						AND im.Warehouse_ID = @Warehouse_id						
						ORDER BY im.Issue_Date

						--BEGIN -- BEGIN MASTER

						--INSERT INTO ISSUE_MASTER_HISTORY
						--				(
						--					   [Transaction_ID]
						--					  ,[DocumentTR_ID]
						--					  ,[Source_Ref_No]
						--					  ,[External_Ref_No1]
						--					  ,[Issue_Date]
						--					  ,[Document_ID]
						--					  ,[Section_ID]
						--					  ,[Purpose_ID]
						--					  ,[PH_Link_Detail_ID]
						--					  ,[Make_Date]
						--					  ,[Make_ID]
						--					  ,[Edit_By]
						--					  ,[Edit_Date]
						--					  ,[Checked_By]
						--					  ,[Checked_Date]
						--					  ,[Received_By]
						--					  ,[Received_Date]
						--					  ,[Issue_ID]
						--					  ,[Issue_Type]
						--					  ,[Warehouse_ID]
						--					  ,[Service_ID]
						--					  ,[External_Ref_No2]
						--					  ,[Sent_By]
						--					  ,[Sent_To]
						--					  ,[Sending_Reason]
						--					  ,[Is_Active]
						--					  ,[Job_Code]
						--					  ,[Projection_Code]
						--					  ,[Approved2_By]
						--					  ,[Approved2_Date]
						--					  ,[Billing_Date]
						--					  ,[CRC_Code]
						--					  ,[Status_Changed_By_ID]
						--					  ,[Status_Changed_Date]
						--					  ,[Branch_ID]
						--					  ,[Receipt_Master_ID]
						--					  ,[From_Department_ID]
						--					  ,[posted_in_gl]
						--					  ,[Expenditure_Type_ID]
						--					  ,[Posting_By]
						--					  ,[Posting_Date]
											  
						--				)

						--  SELECT   [Transaction_ID]
						--		  ,[DocumentTR_ID]
						--		  ,[Source_Ref_No]
						--		  ,[External_Ref_No1]
						--		  ,[Issue_Date]
						--		  ,[Document_ID]
						--		  ,[Section_ID]
						--		  ,[Purpose_ID]
						--		  ,[PH_Link_Detail_ID]
						--		  ,[Make_Date]
						--		  ,[Make_ID]
						--		  ,[Edit_By]
						--		  ,[Edit_Date]
						--		  ,[Checked_By]
						--		  ,[Checked_Date]
						--		  ,[Received_By]
						--		  ,[Received_Date]
						--		  ,[Issue_ID]
						--		  ,[Issue_Type]
						--		  ,[Warehouse_ID]
						--		  ,[Service_ID]
						--		  ,[External_Ref_No2]
						--		  ,[Sent_By]
						--		  ,[Sent_To]
						--		  ,[Sending_Reason]
						--		  ,[Is_Active]
						--		  ,[Job_Code]
						--		  ,[Projection_Code]
						--		  ,[Approved2_By]
						--		  ,[Approved2_Date]
						--		  ,[Billing_Date]
						--		  ,[CRC_Code]
						--		  ,[Status_Changed_By_ID]
						--		  ,[Status_Changed_Date]
						--		  ,[Branch_ID]
						--		  ,[Receipt_Master_ID]
						--		  ,[From_Department_ID]
						--		  ,[posted_in_gl]
						--		  ,[Expenditure_Type_ID]
						--		  ,[Posting_By]
						--		  ,[Posting_Date]
						--		  FROM ISSUE_MASTER
						--		  WHERE 1=1
						--		  AND Branch_ID = @Property_ID
						--		  AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
						--		  AND Warehouse_ID = @Warehouse_id
		
						--END -- END MASTER

						BEGIN -- BEGIN DETAIL HISTORY

						INSERT INTO ISSUE_DETAIL_HISTORY
												(
												   [Transaction_ID]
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
												 )
								SELECT			   im.[Transaction_ID]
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
												  ,[To_Serial_No]

								FROM ISSUE_MASTER IM
								INNER JOIN ISSUE_DETAIL ID ON IM.TRANSACTION_ID = ID.TRANSACTION_ID
								WHERE 1=1
								AND Branch_ID = @Property_ID
								AND CONVERT(DATE,Issue_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
								AND Warehouse_ID = @Warehouse_id

						END -- END DETAIL HISTORY

						BEGIN -- LOOP BEGIN

						SELECT @Count  = COUNT(iSNo) FROM @Calendar
							   
							   SELECT @Index = 1
									 
									 IF @Count > 0
									 
									 BEGIN -- COUNT 
										
										WHILE (@Index <= @Count)

										 BEGIN --WHILE LOOP
										
											SELECT @DateDays = DateDays, @Transaction_ID = iTransaction_ID FROM @Calendar WHERE 1=1 AND iSNo = @Index

											UPDATE ID
											--SET ID.UnitPrice = ROUND(dbo.GET_UNIT_PRICE_BY_MONTH_CLOSE(@BalanceDate,@Property_ID,@Warehouse_id,@DateDays,id.Item_ID),2)
											SET ID.UnitPrice = 2
											FROM ISSUE_MASTER_TEMP IM
											INNER JOIN ISSUE_DETAIL_TEMP ID on IM.Transaction_ID = ID.Transaction_ID AND IM.Issue_Date = @DateDays
											WHERE 1=1
											AND Branch_ID			= @Property_ID
											AND Issue_Date			= @DateDays
											AND IM.Is_Active		= 1 
											AND IM.Document_ID		= 3
											AND IM.Transaction_ID	= @Transaction_ID
											AND IM.Warehouse_ID		= @Warehouse_id

											IF EXISTS	(		
																SELECT Receipt_Date
																FROM RECEIPT_MASTER
																WHERE 1=1
																AND (DocumentTR_ID = 'Store Return')
																AND (Is_Active = 1)
																AND (Checked_By <> '' OR Checked_By IS NOT NULL)
																AND (Issue_Note_Transaction_ID = @Transaction_ID)																
														)

												BEGIN -- BEGIN IF EXIST

													UPDATE RD
													SET RD.Unit_Price = idt.UnitPrice
													FROM RECEIPT_DETAIL RD
													INNER JOIN RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
													INNER JOIN ISSUE_MASTER_TEMP IMT ON IMT.transaction_ID = RM.Issue_Note_Transaction_ID
													INNER JOIN ISSUE_DETAIL_TEMP IDT ON IDT.transaction_id = IMT.transaction_id AND RD.Item_ID = IDT.Item_ID
													WHERE 1=1
													AND RM.Issue_Note_Transaction_ID = @Transaction_ID
						
												END

											SET @Index = @Index + 1

										 END --WHILE LOOP

									 END --COUNT
									 
						END -- LOOP END

						UPDATE IM
						SET Issue_Date = IMT.Issue_Date
						FROM ISSUE_MASTER IM
						INNER JOIN ISSUE_MASTER_TEMP IMT ON IM.Transaction_ID=  IMT.Transaction_ID
						WHERE 1=1
						AND IM.Warehouse_ID = @Warehouse_id
						AND IM.Branch_ID	= @Property_ID
						AND CONVERT(DATE,IM.Issue_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
						AND IM.Is_Active = 1

						UPDATE CB
						SET Created_Date = IM.Issue_Date
						FROM CURRENT_BALANCE CB
						INNER JOIN ISSUE_DETAIL ID ON CB.Transaction_ID = ID.Transaction_ID AND ID.Item_ID = CB.Item_ID
						INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID	= ID.Transaction_ID
						WHERE 1=1
						AND IM.Warehouse_ID = @Warehouse_id
						AND IM.Branch_ID	= @Property_ID
						AND CONVERT(DATE,IM.Issue_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
						AND IM.Is_Active = 1

						UPDATE ID
						SET UnitPrice = IMT.UnitPrice
						FROM ISSUE_DETAIL ID
						INNER JOIN ISSUE_DETAIL_TEMP IMT ON ID.ID	=  IMT.ID
						INNER JOIN ISSUE_MASTER IM ON IM.Transaction_ID = ID.Transaction_ID
						WHERE 1=1
						AND IM.Warehouse_ID = @Warehouse_id
						AND IM.Branch_ID = @Property_ID
						AND CONVERT(DATE,IM.Issue_Date) BETWEEN CONVERT(DATE,@MonthStartDate) AND CONVERT(DATE,@MonthEndDate)
						AND IM.Is_Active = 1

		END -- ELSE IF EXISTS END

		END-- END TRY
		
		COMMIT TRANSACTION 
			
		END TRY
		
		BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
		
		END CATCH

	END -- MAIN END

END--PROCEDURE END