IF OBJECTPROPERTY(OBJECT_ID('INSERT_MONTHLY_STOCK_CLOSING_BALANCE_DETAIL_BY_PROPERTY'), N'IsProcedure') = 1
DROP PROCEDURE INSERT_MONTHLY_STOCK_CLOSING_BALANCE_DETAIL_BY_PROPERTY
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
  001        18-11-2020       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

Create PROCEDURE [dbo].[INSERT_MONTHLY_STOCK_CLOSING_BALANCE_DETAIL_BY_PROPERTY](
	@Warehouse_id		INt ,
	@BalanceDate		DATETIME ,
	@Property_ID		INT,
	@Created_by_ID      int,
	@Is_Closed          bit)
	 

AS

BEGIN
DECLARE @StartDate DATETIME, @EndDate AS DATETIME, @BalQuantity AS money,@ERROR Nvarchar(Max),@CountStore int = 0
, @MonthStartDate			Datetime
	  , @MonthEndDate			datetime
DECLARE @tState				Nvarchar(Max)
       

BEGIN
 BEGIN TRY
		 BEGIN
		   BEGIN Transaction

	SELECT	@EndDate=End_Date
		,	@StartDate = Start_Date 
	
	FROM Setup_Financial_Year_Master
	WHERE @BalanceDate BETWEEN Start_Date AND End_Date
    
	SET @MonthStartDate	= DATEADD(MONTH, DATEDIFF(MONTH, 0, @BalanceDate) , 0) 
	SET @MonthEndDate = DATEADD(SECOND, -1, DATEADD(MONTH, 1,  DATEADD(MONTH, DATEDIFF(MONTH, 0, @BalanceDate), 0)))


	DECLARE @Warehouse Table(iSno int identity(1,1),iWarehouse_id int)
 	 BEGIN
	 
	 IF EXISTS (select 1 from MONTHLY_STOCK_DETAIL_BY_PROPERTY WHERE 1=1 and Convert(Date,balance_Date) =Convert(date,(@MonthEndDate + 1)) and warehouse_id = @Warehouse_id and property_id =@Property_ID)
	               BEGIN
				    
				     SET @ERROR='Error: This store is closed.'
					 RAISERROR (@ERROR,16,1)
					 RETURN
				   END

	ELSE
	    BEGIN         
 	;With GetFinancialYearQuantityData AS ( 
											SELECT 
											SUM(Balance_Quantity) AS Balance_Quantity
										,	fyb.Item_ID
										,	fyb.Warehouse_ID 
	                                        FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY fyb
											WHERE 1=1
											AND	Convert(Date,Balance_Date) =  Convert(Date,@MonthStartDate)
											and Warehouse_ID = @Warehouse_id
											AND (fyb.Property_ID = @Property_ID OR @Property_ID = -1)
											GROUP BY	fyb.Item_ID
													,	fyb.Warehouse_ID
											)

	,GetCurrentBalanceQuantity as	  (
											SELECT   
											SUM(Receive_Quantity) AS Receive_Quantity
										,	SUM(Issue_Quantity) AS Issue_Quantity
										,	cb.Item_ID
										,	cb.Warehouse_ID

											FROM CURRENT_BALANCE cb
											WHERE 1 = 1  
											AND (CB.Property_ID = @Property_ID OR @Property_ID = -1)
											AND Convert(Date,Created_Date) >= convert(Date,@MonthStartDate)
											and Warehouse_ID  = @Warehouse_id
											AND Created_Date < @MonthEndDate  Group by  cb.Item_ID,cb.Warehouse_ID)

								 
	 
 

, Unit_Price_DATA AS (
							SELECT 'R' as Type
						,	IsNull(SUM(Quantity),0) As Quantity
						,	IsNull(Sum(Quantity*Unit_Price) + Sum(IsNull(Handling_Charges,0)),0) AS TotalPrice 
						,	Item_ID
						,	Warehouse_ID
							FROM RECEIPT_DETAIL RD 
							JOIN receipt_MASTER RM	ON	RD.Receipt_Master_ID = RM.Receipt_Master_ID 
							WHERE 1=1
							AND RM.Is_Active=1 
							AND RM.Document_ID <> 43 And RM.Origin_Type <> 'W' 
							AND (RM.Checked_By<>'' and RM.Checked_By Is Not Null) 
							AND Convert(Date,RM.RECEIPT_DATE) >= convert(Date,@MonthStartDate)  
							AND (RM.Branch_ID = @Property_ID OR @Property_ID = -1)
							and Warehouse_ID = @Warehouse_id
							AND RM.RECEIPT_DATE <= IsNull(@MonthEndDate ,getDate()) 
							GROUP BY 
							Item_ID
						,	Warehouse_ID  

						UNION ALL

						select 'I' as Type,IsNull(Sum(Quantity),0) As Quantity ,IsNull(Sum(Quantity * UnitPrice),0) TotalPrice,Item_ID,Warehouse_ID
						 from ISSUE_DETAIL ID 
						JOIN ISSUE_MASTER IM ON ID.Transaction_ID=IM.Transaction_ID 
						WHERE 1=1 
						AND IM.Is_Active=1 
						AND Convert(Date,IM.ISSUE_DATE) >= convert(Date,@MonthStartDate)   
						And IM.ISSUE_DATE <= IsNull(@MonthEndDate ,ISSUE_DATE)  
						AND (IM.Checked_By<>'' and IM.Checked_By Is Not Null)
						AND (IM.Document_ID <> 7)
						AND (IM.Branch_ID = @Property_ID OR @Property_ID = -1) 
						and Warehouse_ID = @Warehouse_id
						Group by Item_ID,Warehouse_ID

						UNION ALL 

						SELECT 
						'F' as Type
					,	Balance_Quantity
					,	Case WHEN Balance_Quantity = 0 THEN 1 * isnull(Unit_Price,0) ELSE Balance_Quantity * isnull(Unit_Price,0) END   as TotalPrice
					,	Item_ID 
					,	FYB.Warehouse_ID 
						FROM dbo.MONTHLY_STOCK_DETAIL_BY_PROPERTY FYB
						WHERE 1=1
						AND	Convert(Date,Balance_Date) =  Convert(Date,@MonthStartDate)
						AND (FYB.Property_ID = @Property_ID OR @Property_ID = -1)
						and Warehouse_ID=  @Warehouse_id
				)
 
			,CalculateUnit_Price as(  Select (sum(Case When Type='F' Then Quantity Else 0 End) + Sum(Case When Type='R' Then Quantity Else 0 End)) - Sum(Case When Type='I' Then Quantity Else 0 End)  as Total_Quantity
								   , (sum(Case When Type='F' Then TotalPrice Else 0 End) + Sum(Case When Type='R' Then TotalPrice Else 0 End)) - Sum(Case When Type='I' Then TotalPrice Else 0 End)  as Total_Price ,Item_ID,Warehouse_ID
							 from Unit_Price_DATA Group by Item_ID,Warehouse_ID) -- CHange after financial year transfer
  
		 , GETALLSTOCKINHAND as

					 (	
				 
						SELECT DISTINCT
						CB.Item_ID,
						(ISNULL(gfy.Balance_Quantity,0) + ISNULL(dd.Receive_Quantity,0)) - ISNULL(dd.Issue_Quantity,0) AS Balance_Quantity
						, Round(ss.Total_Price / (Case When ss.Total_Quantity = 0 Then 1 Else ss.Total_Quantity  End) ,2) as Unit_Price
						FROM dbo.current_balance CB
						INNER JOIN dbo.INVENTORY_SETUP_ITEM_MASTER ISIM				ON			CB.Item_ID = ISIM.Item_ID
						LEFT JOIN GetFinancialYearQuantityData gfy					ON			gfy.Item_ID = cb.Item_ID
						LEFT JOIN GetCurrentBalanceQuantity dd						ON			dd.Item_ID = CB.Item_ID 
						LEFT JOIN CalculateUnit_Price ss							ON			ss.Item_ID  = cb.Item_ID AND ss.Warehouse_ID = cb.Warehouse_ID
						WHERE 1=1
					 
						AND ISIM.Is_Active = 1 
						AND (CB.Warehouse_ID = @Warehouse_id OR @Warehouse_id = '-1') 
						AND (CB.Property_ID = @Property_ID OR @Property_ID = -1) 
					)
 
				
			
			   INSERT INTO MONTHLY_STOCK_DETAIL_BY_PROPERTY(Item_ID,Balance_Quantity,Balance_Date,Warehouse_ID,Created_By_ID,Created_Date,Unit_Price,Property_ID)

			   SELECT 
					Item_ID,Balance_Quantity,DATEADD(d, -1, DATEADD(m, DATEDIFF(m, 0, @MonthEndDate) + 1, 0)) + 1,@Warehouse_id,@Created_by_ID,Getdate(),Unit_Price,@Property_ID
				
				FROM GETALLSTOCKINHAND   
				WHERE 1 = 1
	            and Balance_Quantity > 0
			    
		        END

				END
              BEGIN
			  	INSERT  INTO @Warehouse (iWarehouse_id)
			    select distinct warehouse_id from MONTHLY_STOCK_DETAIL_BY_PROPERTY where 1=1 and balance_Date =(DATEADD(d, -1, DATEADD(m, DATEDIFF(m, 0, @MonthEndDate) + 1, 0)) + 1) and property_id = @Property_ID 
				select @CountStore = count(*) from @Warehouse
			  END
			   IF(@CountStore = 4)
			   BEGIN
					update SETUP_MONTHLY_CLOSING_MASTER
					SET Month_Closed = 1,Closed_By_Emp_ID = @Created_by_ID,Closed_Date= Getdate(),Closing_Month = @MonthEndDate
					WHERE 1=1
					and Convert(date,Closing_Month) Between  Convert(date,@MonthStartDate) and Convert(date,@MonthEndDate)
					and Property_id = @Property_ID
				
				 INSERT INTO SETUP_MONTHLY_CLOSING_MASTER(Property_id,Month_Closed,Closing_Month,Closed_By_Emp_ID,Closed_Date,IsActive)

				 Values(@Property_ID,0,(@MonthEndDate+1),null,null,1)
				END
              END
			

			  
			   COMMIT TRANSACTION 
			
		END TRY
      BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	  END CATCH

    END
 END
