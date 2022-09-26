IF OBJECTPROPERTY(object_id('SP_AMR_MASTER_UPDATE_VERSION'), N'IsProcedure') = 1
DROP PROCEDURE SP_AMR_MASTER_UPDATE_VERSION
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update PO Version.

ZA = Zuhair Ali
HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       09-02-2018       ZA			  Created.
   002       17-08-2022       HA			  Updated (adding CerType).
                  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_AMR_MASTER_UPDATE_VERSION]
(

	@Administrative_Material_Requisition_ID bigint OUTPUT,
	@Transaction_ID							varchar(20),
	@Transaction_Date						DATETIME,
	@Material_Required_Date					DATETIME = null, 
	@Status_ID								bigint,
	@Modified_By_ID							varchar(50) = NULL,
	@Modified_Date							DATETIME = NULL,
	@Status_Changed_By_ID					varchar(50) = NULL,
	@Status_Changed_Date					DATETIME = NULL,

	@Approved1_By_ID						varchar(50) = NULL,
	@Approved1_Date							DATETIME = NULL,
	@Approved1_Comment						varchar(255) = NULL,

	@Is_CatalogItem							bit = NULL,
	@IsApproved1Approved					bit = NULL,
	@AMR_Type_ID							int = null,

	@Approved2_By_ID						varchar(50) = NULL,
	@Approved2_Date							DATETIME = NULL,
	@Approved2_Comment						varchar(255) = NULL,
	@IsApproved2Approved					bit = NULL,

	@Approved3_By_ID						varchar(50) = NULL,
	@Approved3_Date							DATETIME = NULL,
	@Approved3_Comment						varchar(255) = NULL,
	@IsApproved3Approved					bit = NULL,
	@Category_Id							int, --Second Level Category ID
	@p_Department_Req_ID                    int,
	@p_Expense_type_id                      int,
	@p_Is_Budgeted                          bit,
	@p_Total_Price						    decimal(18,2),
	@Comments								Nvarchar(Max),
	@IsDraftMode							BIT,
	@IsSaveMode								BIT,
	@CERType								INT,
	@ItemDetails							ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL ReadOnly,
	@AttachmentDetail						ADMINISTRATIVE_MATERIAL_REQUISITION_ATTACHMENT_DETAIL ReadOnly
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE     @tState NVARCHAR(MAX)
			,			@Version INT
			,			@Count   INT
			,			@Attachment NVARCHAR(MAX)
			,           @DetailCount INT
			,			@Validation INT
			,			@ERROR NVARCHAR(255)
			,			@CheckDraftMode INT = (SELECT IsDraftMode FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER WHERE Administrative_Material_Requisition_ID = @Administrative_Material_Requisition_ID)

		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
		    
			SELECT @DetailCount = Count(*) FROM @ItemDetails
			SELECT @Attachment =  AMR_Attachment_Detail_ID
			FROM @AttachmentDetail 
			
			BEGIN 
					BEGIN

					IF @IsSaveMode = 1
					BEGIN

						SELECT @Version = [Version] FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER WHERE Administrative_Material_Requisition_ID = @Administrative_Material_Requisition_ID
						
						SET @Version = @Version + 1

					END					
					
             IF @DetailCount <> 0 
			 BEGIN
					INSERT INTO ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER_HISTORY

					(
						Administrative_Material_Requisition_ID
					,	Transaction_ID
					,	Transaction_Date
					,	Material_Required_Date
					,	Source_Ref_No
					,	Comment
					,	Total_Price
					,	Status_ID
					,	Prepared_By_ID
					,	Prepared_Date
					,	Prepared_Comment
					,	Modified_By_ID
					,	Modified_Date
					,	Status_Changed_By_ID
					,	Status_Changed_Date
					,	Approved1_By_ID
					,	Approved1_Date
					,	Approved1_Comment
					,	Approved2_By_ID
					,	Approved2_Date
					,	Approved2_Comment
					,	Approved3_By_ID
					,	Approved3_Date
					,	Approved3_Comment
					,	Approved4_By_ID
					,	Approved4_Date
					,	Approved4_Comment
					,	Approved5_By_ID
					,	Approved5_Date
					,	Approved5_Comment
					,	Approved6_By_ID
					,	Approved6_Date
					,	Approved6_Comment
					,	Approved7_By_ID
					,	Approved7_Date
					,	Approved7_Comment
					,	Approved8_By_ID
					,	Approved8_Date
					,	Approved8_Comment
					,	Received_By_ID
					,	Received_Date
					,	Received_Comment
					,	Expenditure_Type_ID
					,	Currency_ID
					,	Is_Budgeted
					,	CatalogItem
					,	Is_Own_CRC
					,	CRC_Code
					,	Deliver_To
					,	Sales_Tax_WH_Perc
					,	Income_Tax_WH_Perc
					,	IsApproved1
					,	IsApproved2
					,	AMR_Type_ID
					,	IsApproved3
					,	Acc_Dep
					,	Is_Orignal
					,	IsApproved4
					,	Justification
					,	Is_TechnicalAssessment
					,	Category_Id
					,	IsApproved5
					,	IsApproved6
					,	IsApproved7
					,	IsApproved8
					,	Substitue_User
					,	Is_Initiator_Reviewed_TA
					,	Order_For_Detail
					,	Existing_Item_Detail
					,	Budgeted_Value
					,	BranchID
					,	Is_Catalog
					,	Is_last_Approval
					,	Department_ID
					,	Version
					,	Request_For_Department_ID
					,	Request_For_Department
				    ,	CER_Type_Id
					)

					SELECT
						Administrative_Material_Requisition_ID
					,	Transaction_ID
					,	Transaction_Date
					,	Material_Required_Date
					,	Source_Ref_No
					,	Comment
					,	Total_Price
					,	Status_ID
					,	Prepared_By_ID
					,	Prepared_Date
					,	Prepared_Comment
					,	Modified_By_ID
					,	Modified_Date
					,	Status_Changed_By_ID
					,	Status_Changed_Date
					,	Approved1_By_ID
					,	Approved1_Date
					,	Approved1_Comment
					,	Approved2_By_ID
					,	Approved2_Date
					,	Approved2_Comment
					,	Approved3_By_ID
					,	Approved3_Date
					,	Approved3_Comment
					,	Approved4_By_ID
					,	Approved4_Date
					,	Approved4_Comment
					,	Approved5_By_ID
					,	Approved5_Date
					,	Approved5_Comment
					,	Approved6_By_ID
					,	Approved6_Date
					,	Approved6_Comment
					,	Approved7_By_ID
					,	Approved7_Date
					,	Approved7_Comment
					,	Approved8_By_ID
					,	Approved8_Date
					,	Approved8_Comment
					,	Received_By_ID
					,	Received_Date
					,	Received_Comment
					,	Expenditure_Type_ID
					,	Currency_ID
					,	Is_Budgeted
					,	CatalogItem
					,	Is_Own_CRC
					,	CRC_Code
					,	Deliver_To
					,	Sales_Tax_WH_Perc
					,	Income_Tax_WH_Perc
					,	IsApproved1
					,	IsApproved2
					,	AMR_Type_ID
					,	IsApproved3
					,	Acc_Dep
					,	Is_Orignal
					,	IsApproved4
					,	Justification
					,	Is_TechnicalAssessment
					,	Category_Id
					,	IsApproved5
					,	IsApproved6
					,	IsApproved7
					,	IsApproved8
					,	Substitue_User
					,	Is_Initiator_Reviewed_TA
					,	Order_For_Detail
					,	Existing_Item_Detail
					,	Budgeted_Value
					,	BranchID
					,	Is_Catalog
					,	Is_last_Approval
					,	Department_ID
					,	Version
					,	Request_For_Department_ID
					,	Request_For_Department
					,   CER_Type_Id
						FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER
						WHERE 1=1
						AND Administrative_Material_Requisition_ID = @Administrative_Material_Requisition_ID

					INSERT INTO ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL_HISTORY
					(
						AMR_Item_Detail_ID
					,	Administrative_Material_Requisition_ID
					,	Item_ID
					,	Item_Description
					,	Quantity
					,	Purpose_ID
					,	Department_Detail_ID
					,	User_ID
					,	Payment_Mode_ID

					,	Estimated_Unit_Price
					,	Payment_Terms
					,	From_Series
					,	To_Series
					,	BudgetHead_Name
					,	Employee_ID
					,	Sales_Tax_Perc
					,	Tag_Number
					,	Capex_Ref_No
					,	Expense_Budget_ID
					,	Acc_Dep
					,	Book_Value
					,	Category_ID
					,	Fix_Asset_Code
					,	Supplier_ID
					,	Effective_Date
					,	Validity_Date
					,	Catalog_ID
					,	Catalog_Item_Detail_ID
					)

					SELECT
						AMR_Item_Detail_ID
					,	Administrative_Material_Requisition_ID
					,	Item_ID
					,	Item_Description
					,	Quantity
					,	Purpose_ID
					,	Department_Detail_ID
					,	User_ID
					,	Payment_Mode_ID
					,	Estimated_Unit_Price
					,	Payment_Terms
					,	From_Series
					,	To_Series
					,	BudgetHead_Name
					,	Employee_ID
					,	Sales_Tax_Perc
					,	Tag_Number
					,	Capex_Ref_No
					,	Expense_Budget_ID
					,	Acc_Dep
					,	Book_Value
					,	Category_ID					
					,	Fix_Asset_Code
					,	Supplier_ID
					,	Effective_Date
					,	Validity_Date
					,	Catalog_ID
					,	Catalog_Item_Detail_ID
						FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL
						WHERE 1=1
						AND Administrative_Material_Requisition_ID = @Administrative_Material_Requisition_ID

					UPDATE [ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER]
					SET
						[Transaction_ID]				= @Transaction_ID,
						[Transaction_Date]				= @Transaction_Date,
						[Material_Required_Date]		= @Material_Required_Date,
						[Modified_By_ID]				= @Modified_By_ID,
						[Modified_Date]					= @Modified_Date,
						[Status_Changed_By_ID]			= @Status_Changed_By_ID,
						[Status_Changed_Date]			= @Status_Changed_Date,
						[Approved1_By_ID]				= @Approved1_By_ID,
						[Approved1_Date]				= @Approved1_Date,
						[Approved1_Comment]				= @Approved1_Comment,
						[IsApproved1]					= @IsApproved1Approved,
						[Approved2_By_ID]				= @Approved2_By_ID,
						[Approved2_Date]				= @Approved2_Date,
						[Approved2_Comment]				= @Approved2_Comment,
						[IsApproved2]					= @IsApproved2Approved,
						[Approved3_By_ID]				= @Approved3_By_ID,
						[Approved3_Date]				= @Approved3_Date,
						[Approved3_Comment]				= @Approved3_Comment,
						[IsApproved3]					= @IsApproved3Approved,
						[Category_Id]					= @Category_Id,
						[Version]						= @Version,
						AMR_Type_ID						= @AMR_Type_ID,
						[Request_For_Department_ID]		= @p_Department_Req_ID,
						[is_catalog]                    = @Is_CatalogItem,
						[CatalogItem]					= @Is_CatalogItem,
						[Expenditure_type_id]           = @p_Expense_type_id,
						[Is_Budgeted]                   = @p_Is_Budgeted,
						[Total_Price]                   = @p_Total_Price,
						Comment                         = @Comments,
						[IsSaveMode]					= @IsSaveMode,
						[IsDraftMode]					= @IsDraftMode,
						[CER_Type_Id]					= @CERType

						WHERE 1=1
						AND	[Administrative_Material_Requisition_ID] = @Administrative_Material_Requisition_ID							
						
						END

						BEGIN
								DELETE ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL
								WHERE 1=1
								AND Administrative_Material_Requisition_ID = @Administrative_Material_Requisition_ID

								 INSERT INTO ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL (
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
									@Administrative_Material_Requisition_ID ,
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
							  
								DELETE ADMINISTRATIVE_MATERIAL_REQUISITION_ATTACHMENT_DETAIL
								WHERE 1=1
								AND Administrative_Material_Requisition_ID = @Administrative_Material_Requisition_ID
							 
								INSERT INTO ADMINISTRATIVE_MATERIAL_REQUISITION_ATTACHMENT_DETAIL(
								Administrative_Material_Requisition_ID
								,AMR_Attachment_Type_ID
								,Attachment
								,Attachment_Ref_No
								)

								SELECT @Administrative_Material_Requisition_ID
								,      AMR_Attachment_Type_ID
								,      Attachment
								,      Attachment_Ref_No
								FROM @AttachmentDetail

						END
			END	 

			   select @Validation =  count(*) from ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL
				where Administrative_Material_Requisition_ID= @Administrative_Material_Requisition_ID

				if @Validation = 0
				BEGIN
				SET @ERROR='Error: The Items are missing in Purchase Request please try again. !'
					RAISERROR (@ERROR,16,1)
					
				END


		Commit Transaction		

				 
			 END
		 END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1
