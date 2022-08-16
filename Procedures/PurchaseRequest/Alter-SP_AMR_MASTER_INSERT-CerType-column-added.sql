USE [PSL]
GO
/****** Object:  StoredProcedure [dbo].[SP_AMR_MASTER_GET_DATA]    Script Date: 10-Aug-22 1:44:14 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.
   002		 12-08-2022       HA              Updated
</ChangeLog>
*******************************************************************************
*/
ALTER PROCEDURE [dbo].[SP_AMR_MASTER_INSERT] 
(
	@Administrative_Material_Requisition_ID bigint = NULL OUTPUT,
	@Transaction_Date			DATETIME = NULL,
	@Status_ID					BIGINT,
	@AMR_Type_ID				INT = null,
	@Material_Required_Date		DATETIME = NULL,
	@Prepared_By_ID				VARCHAR(50),
	@Prepared_Date				DATETIME,
	@Prepared_Comment			VARCHAR(255) = NULL,
	@Is_CatalogItem				BIT = NULL, 
    @Category_Id				BIGINT = null, --Second Level
	@Budgeted_Value				MONEY = null,
	@Branch_ID					INT,
	@IsCatalog					BIT,
	@Expense_Type				INT,
	@p_isbudgted				BIT,
	@p_Total_Price				DECIMAL(18,2),
	@p_Department_ID			INT,
	@p_Department_Req_ID		INT,
	@Comments					Nvarchar(Max),
	@IsDraftMode				BIT,
	@IsSaveMode					BIT,
	@ItemDetails				ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL READONLY,
	@AttachmentDetail			ADMINISTRATIVE_MATERIAL_REQUISITION_ATTACHMENT_DETAIL READONLY,
	@cerTypeId                  int
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)
			,       @TransactionID as Nvarchar(Max)
			,       @FiscalYear as varchar(10)
			,		@Prefix as varchar(5) 
			,       @Attachment   Nvarchar(Max)
			,       @Count        int,@Validation int,@ERROR Nvarchar(255)

		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
				   /* getting 0809 into fiscalyear */
				  SELECT  @FiscalYear= RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2) 
				  FROM SETUP_FINANCIAL_YEAR_MASTER

				 SELECT @Prefix = Prefix FROM [ERPMembership].[dbo].[MEMBERSHIP_COMPANIES]
				 WHERE 1=1
				 AND CompanyID = (SELECT Company_ID FROM SETUP_BRANCH_MASTER
								 WHERE 1=1
								 AND Branch_ID = 2)
				
				 IF @AMR_Type_ID = 8
				 BEGIN 
				 
					SELECT @TransactionID =  ('PSL'+'CR'+@FiscalYear + SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,12)) END)),3,10))
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
					WHERE 1=1
					AND SUBSTRING(Transaction_ID, 6 ,4) =@FiscalYear	
					AND AMR_Type_ID = 8
					AND SUBSTRING(Transaction_ID, 1,5) = 'PSL'+'CR'
					 
					 
				 END
				 IF @AMR_Type_ID <> 8
				 BEGIN
					SELECT @TransactionID = ('PSL'+'PR'+@FiscalYear + SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,12)) END)),3,10))
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER 
					WHERE 1=1
					AND SUBSTRING(Transaction_ID, 6 ,4) =@FiscalYear
					AND AMR_Type_ID <> 8
				 END

				 SELECT @Count = Count(*) from @ItemDetails 
		  IF @Count <> 0
		  BEGIN
			BEGIN 
					INSERT INTO [ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER]
					(
							[Transaction_ID],
							[Transaction_Date],
							[Material_Required_Date],
							[Status_ID],
							[Prepared_By_ID],
							[Prepared_Date],
							[Prepared_Comment],
							[CatalogItem],
							AMR_Type_ID,
							Category_Id,
							Budgeted_Value,
							[BranchID],
							Is_Catalog,
							[Expenditure_Type_ID],
							Is_Budgeted,
							[Total_Price],
							[Is_last_Approval],
							[Department_ID],
							[Version],
							[Request_For_Department_ID],
							[Is_Closed],
							Comment,
							[IsSaveMode],
							[IsDraftMode],
							[CER_Type_Id]

					)
					VALUES
					(
						@TransactionID,
						@Transaction_Date,
						@Material_Required_Date,
						@Status_ID,
						@Prepared_By_ID,
						@Prepared_Date,
						@Prepared_Comment,
						@Is_CatalogItem,
						@AMR_Type_ID,
						@Category_Id,
						@Budgeted_Value,
						@Branch_ID ,
	                    @IsCatalog,
						@Expense_Type,
						@p_isbudgted,
						@p_Total_Price,
						0,
						@p_Department_ID,
						1,
						@p_Department_Req_ID,
						0,
						@Comments,
						@IsSaveMode,
						@IsDraftMode,
						@cerTypeId
					 
					)
				    
					SET @IdentityID = @@identity
				END

				 SELECT @Attachment = Attachment
				 FROM @AttachmentDetail 
				

              BEGIN
				   INSERT INTO ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL 
				   (
					[Administrative_Material_Requisition_ID] ,
					[Item_ID] ,
					[Item_Description] ,
					[Quantity] ,
					[Purpose_ID],
					[Department_Detail_ID] ,
					[User_ID] ,
					[Payment_Mode_ID],
					[Estimated_Unit_Price],
					[Payment_Terms],
					[BudgetHead_Name],
					[Employee_ID],
					[Sales_Tax_Perc],
					[Tag_Number],
					[Capex_Ref_No],
					[Expense_Budget_ID],
					[Acc_Dep],
					[Book_Value],
					[Category_ID],
					[Fix_Asset_Code],
					[Supplier_ID],
					[Effective_Date],
					[Validity_Date],
					[Catalog_ID],
					[Catalog_Item_Detail_ID]
					)

				SELECT 
				    @IdentityID ,
					Item_ID ,
					Item_Description,
					Quantity ,
					Purpose_ID,
					Department_Detail_ID,
					User_ID,
					Payment_Mode_ID,
					Estimated_Unit_Price,
					Payment_Terms,
					BudgetHead_Name,
					Employee_ID,
					Estimated_Sales_Tax_Perc,
					Tag_Number,
					Capex_Ref_No,
					Expense_Budget_ID,
					Acc_Dep,
					Book_Value,
					Category_ID,
					Fix_Asset_Code,
					Supplier_ID,
					Effective_Date,
					Validity_Date,
					Catalog_ID,
					Catalog_Item_Detail_ID
		       FROM @ItemDetails
			  END
			  IF @Attachment IS NOT NULL
			  
			   BEGIN
			     INSERT INTO ADMINISTRATIVE_MATERIAL_REQUISITION_ATTACHMENT_DETAIL(
				   Administrative_Material_Requisition_ID
				  ,AMR_Attachment_Type_ID
				  ,Attachment
				  ,Attachment_Ref_No
				 )

				 SELECT @IdentityID
				 ,      AMR_Attachment_Type_ID
				 ,      @TransactionID + '-' + Attachment
				 ,      Attachment_Ref_No
				 FROM @AttachmentDetail
			   END


			   select @Validation =  count(*) from ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL
				where Administrative_Material_Requisition_ID= @IdentityID

				if @Validation = 0
				BEGIN
				SET @ERROR='Error: The Items are missing in Purchase Request please try again. !'
					RAISERROR (@ERROR,16,1)
					
				END

			COMMIT TRANSACTION

				SELECT @IdentityID
						
			 END
			END	
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1

 