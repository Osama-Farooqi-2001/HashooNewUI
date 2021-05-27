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
								     ,DateDays			  Datetime)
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
		select distinct im.Issue_Date
		from ISSUE_MASTER im
		inner join ISSUE_DETAIL id on im.Transaction_ID = id.Transaction_ID
		where 1=1
		and Branch_ID = @Property_ID
		and CONVERT(Date,Issue_Date)  Between CONVERT(Date,@MonthStartDate) and CONVERT(Date,@MonthEndDate)
		and im.Is_Active= 1
		and im.Warehouse_ID = @Warehouse_id
		and (Checked_By is not null and Checked_By <> '')
		Order by im.Issue_Date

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
		  from issue_master
		  where 1=1
		  and branch_id = @Property_ID
		  and convert(Date,issue_date) between convert(Date,@MonthStartDate) and convert(Date,@MonthEndDate)
		  and Warehouse_ID = @Warehouse_id
		END

		begin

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
				 and branch_id = @Property_ID
		         and convert(Date,issue_date) between convert(Date,@MonthStartDate) and convert(Date,@MonthEndDate)
				 and Warehouse_ID = @Warehouse_id

		end


		BEGIN

       --INSERT INTO @LastMonthClosingStock(Stock_Detail_ID,ItemID,Balance_Quantity,Warehouse_ID,Unit_Price,Property_ID)

							--		SELECT Max(Stock_Detail_ID) 
							--			, Item_ID 
							--			, Balance_Quantity
							--			, Warehouse_ID
							--			, Unit_Price
							--			, @Property_ID
	      --                           FROM MONTHLY_STOCK_DETAIL_BY_PROPERTY
							--		   WHERE 1=1
							--		   AND property_id= @Property_ID
							--		 GROUP BY Item_ID ,Balance_Quantity,Unit_Price,Warehouse_ID 

       SELECT @Count  = COUNT(iSNo) FROM @Calander
			   SELECT @Index = 1
                     IF @Count > 0
                     BEGIN --2  
                        WHILE (@Index <= @Count)
                         BEGIN --1
                            SELECT @DateDays = DateDays FROM @Calander WHERE 1=1 AND iSNo = @Index
							UPDATE id
							SET id.UnitPrice = ROUND(dbo.GET_UNIT_PRICE_BY_MONTH_CLOSE(@BalanceDate,@Property_ID,@Warehouse_id,@DateDays,id.Item_ID),2)
							FROM ISSUE_MASTER im
							INNER JOIN ISSUE_DETAIL id on im.Transaction_ID = id.Transaction_ID and im.Issue_Date =  @DateDays
							WHERE 1=1
							AND Branch_ID		= @Property_ID
							AND Issue_Date		= @DateDays
							AND IM.Is_Active	= 1 
							AND IM.Document_ID	= 3
							AND IM.Warehouse_ID = @Warehouse_id
                            SET @Index = @Index + 1
                         END --1
                     END --2     
               END
			   END
			   ENd
			   COMMIT TRANSACTION 
			
		END TRY
      BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	  END CATCH

    END
 END
