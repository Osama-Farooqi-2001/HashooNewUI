IF OBJECTPROPERTY(object_id('SP_CASH_MEMO_INVOICE_INSERT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE [SP_CASH_MEMO_INVOICE_INSERT_DATA]
GO
/****** Object:  StoredProcedure [dbo].[SP_CASH_MEMO_INVOICE_INSERT_DATA]    Script Date: 7/27/2018 4:54:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for insert data for Cash Memo Invoice.

ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       01-08-2018       MO			  Created.      
               
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_CASH_MEMO_INVOICE_INSERT_DATA] 
@Transaction_Date datetime,
@Supplier_ID int,
@Department_ID int,
@Property_ID int,
@PO_ID int,
@Ref_No varchar(50),
@Comment varchar(max),
@Created_By varchar(50),
@Modified_By varchar(50),
@Closed_By varchar(50),
@CMItemDetail CASH_MEMORANDUM_ITEM_DETAIL Readonly

AS
BEGIN --1
			SET NOCOUNT ON
				DECLARE @IdentityID BIGINT
				,       @tState VARCHAR(Max)
				,       @TransactionID VARCHAR(Max)
				,       @FiscalYear VARCHAR(10)
				,		@Prefix VARCHAR(5)  
			BEGIN TRY
			 BEGIN
		       BEGIN Transaction					SELECT  @FiscalYear=RIGHT(YEAR(Start_Date), 2) + RIGHT(YEAR(End_Date), 2) 					FROM SETUP_FINANCIAL_YEAR_MASTER
					WHERE  @Transaction_Date BETWEEN Start_Date and End_Date

					SELECT @Prefix = Prefix FROM [ERPMembership].[dbo].[MEMBERSHIP_COMPANIES]
									 WHERE 1=1
									 AND CompanyID = (SELECT Company_ID FROM SETUP_BRANCH_MASTER
													 WHERE 1=1
													 AND Branch_ID = @Property_ID)

					/* getting POF080900001 into TransactionID */
					Select @TransactionID =(@Prefix+'CM'+@FiscalYear+SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,14,10)) END)),3,10))  
					From Cash_Memorandum_Invoice_Master where SUBSTRING(Transaction_ID, 6 ,4) =@FiscalYear

			     BEGIN

						INSERT INTO [Cash_Memorandum_Invoice_Master]
						(
							Transaction_ID,
							Cash_Memo_Date,
							Supplier_ID,
							Deparment_ID,
							Property_ID,
							PO_ID,
							Ref_No,
							Comment,
							Is_Ative,
							Created_By_ID,
							Created_Date,
							Modified_By_ID,
							Modified_Date,
							Closed_By_ID,
							Closed_Date,
							Is_Closed
						)
						VALUES
						(
							@TransactionID,
							@Transaction_Date,
							@Supplier_ID,
							@Department_ID,
							@Property_ID,
							@PO_ID,
							@Ref_No,
							@Comment,
							1,
							@Created_By,
							GETDATE(),
							@Modified_By,
							GETDATE(),
							@Closed_By,
							GETDATE(),
							1
						)

						Set @IdentityID = @@identity
			     END

				 BEGIN
						INSERT INTO [Cash_Memorandum_Invoice_Item_Detail]
						(
							Cash_Memo_ID,
							Item_ID,
							Description,
							Quantity,
							Unit_Price
						)
							SELECT 
								@IdentityID,
								Item_ID,
								Description,
								Quantity,
								Unit_Price
							FROM @CMItemDetail
				 END
				Commit Transaction
				SELECT @IdentityID 
				END	
			END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1