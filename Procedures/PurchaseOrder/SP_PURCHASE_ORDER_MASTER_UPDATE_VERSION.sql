IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_ORDER_MASTER_UPDATE_VERSION'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_ORDER_MASTER_UPDATE_VERSION
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Version of Purchase Order.

ZA = Zuhair Ali
HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       10-03-2018       ZA			  Created.     
   002       22-08-2022       HA			  Updated. (for payment Text)   
   003       08-09-2022       HA			  Updated. (for update expType,Potype and cerType)
                
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PURCHASE_ORDER_MASTER_UPDATE_VERSION]
(
	@Purchase_Order_ID															BIGINT,	
	@Transaction_ID																VARCHAR(20),
	@Transaction_Date															DATETIME ,
	@Comment																	VARCHAR(255) = NULL,
	@Supplier_ID																BIGINT,
	@Currency_ID																BIGINT,
	@Delivery_Date																DATETIME = NULL,
	@Status_ID																	BIGINT,
	@Other_Charges																MONEY,
	@Total_Amount																MONEY,
	@Modified_By_ID																VARCHAR(50) = NULL,
	@Modified_Date																DATETIME = NULL,
	@Status_Changed_By_ID														VARCHAR(50) = NULL,
	@Status_Changed_Date														DATETIME = NULL,
	@Approved1_By_ID															VARCHAR(50) = NULL,
	@Approved1_Date																DATETIME = NULL,
	@Approved1_Comment															VARCHAR(255) = NULL,
	@IsApproved1Approved														BIT = NULL,
	@Approved2_By_ID															VARCHAR(50) = NULL,
	@Approved2_Date																DATETIME = NULL,
	@Approved2_Commit_Date														DATETIME = NULL,
	@Approved2_Comment															VARCHAR(255) = NULL,
	@IsApproved2Approved														BIT = NULL,
	@Approved3_By_ID															VARCHAR(50) = NULL,
	@Approved3_Date																DATETIME = NULL,
	@Approved3_Comment															VARCHAR(255) = NULL,
	@IsApproved3Approved														BIT = NULL,
	@Approved4_By_ID															VARCHAR(50) = NULL,
	@Approved4_Date																DATETIME = NULL,
	@Approved4_Comment															VARCHAR(255) = NULL,
	@IsApproved4Approved														BIT = NULL,
	@Approved5_By_ID															VARCHAR(50) = NULL,
	@Approved5_Date																DATETIME = NULL,
	@Approved5_Comment															VARCHAR(255) = NULL,
	@IsApproved5Approved														BIT = NULL,
	@Import_Ref_No																VARCHAR(50) = NULL,
	@Subject																	VARCHAR(200) = NULL,	
    @WHT_Rate																	MONEY,
    @STWHT_Rate																	MONEY = NULL,
    @Deliver_To																	VARCHAR(255) = NULL,
	@Transaction_IDs															NVARCHAR(MAX),
	@Over_Group_Category_ID														NVARCHAR(MAX),
	@Department_ID																INT,
	@RFQDate																	DATETIME = NULL,
	@RFQType																	INT,
	@DeliveryTerms																INT,
	@PaymentTerms																INT,
	@CompetitiveBidding															INT,
	@IsDraftMode																BIT,
	@IsSaveMode																	BIT,
	@p_PURCHASE_ORDER_ITEM_DETAIL			PURCHASE_ORDER_ITEM_DETAIL			READONLY,
	@p_PURCHASE_ORDER_ATTACHMENT_DETAIL		PURCHASE_ORDER_ATTACHMENT_DETAIL	READONLY,
	@Payment_Term_Details					PURCHASE_ORDER_PO_TERMS_DETAIL		READONLY,
	@p_PURCHASE_ORDER_SPECIAL_TERMS_DETAIL	PURCHASE_ORDER_SPECIAL_TERMS_DETAIL	READONLY,
	@PaymentTermsDescription													NVARCHAR(500) = NULL
	
	--HA for update expType,Potype and cerType
	,@ExpenditureTypeID															INT = NULL
	,@POTypeId																	INT = NULL
	,@CERTypeId																	INT = NULL,

	@Approved6_By_ID															VARCHAR(50) = NULL,
	@Approved6_Date																DATETIME = NULL,	
	@IsApproved6Approved														BIT = NULL,

	@Approved7_By_ID															VARCHAR(50) = NULL,
	@Approved7_Date																DATETIME = NULL,	
	@IsApproved7Approved														BIT = NULL,

	@Approved8_By_ID															VARCHAR(50) = NULL,
	@Approved8_Date																DATETIME = NULL,	
	@IsApproved8Approved														BIT = NULL,

	@Approved9_By_ID															VARCHAR(50) = NULL,
	@Approved9_Date																DATETIME = NULL,	
	@IsApproved9Approved														BIT = NULL,

	@Approved10_By_ID															VARCHAR(50) = NULL,
	@Approved10_Date															DATETIME = NULL,	
	@IsApproved10Approved														BIT = NULL,

	@Approved11_By_ID															VARCHAR(50) = NULL,
	@Approved11_Date															DATETIME = NULL,	
	@IsApproved11Approved														BIT = NULL,

	@Approved12_By_ID															VARCHAR(50) = NULL,
	@Approved12_Date															DATETIME = NULL,	
	@IsApproved12Approved														BIT = NULL
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE     @tState Nvarchar(Max)
			,			@Version int
			,           @Attachment Nvarchar(Max)
			,           @Count int,@Validation int,@ERROR Nvarchar(255)

			DECLARE @PURCHASE_ORDER_SOURCE_DETAIL TABLE
			(
					 iSNo                      INT IDENTITY(1,1)
				,    iSource_Transaction_ID    NVARCHAR(MAX)
					 
			)

			DECLARE @OVERGROUP TABLE
			(
					 iSNo						INT IDENTITY(1,1)
				,    iOvergroup					NVARCHAR(MAX)
					 
			)

			DECLARE @OVERGROUPIDS TABLE
			(
					 iSNo						INT IDENTITY(1,1)
				,    iOvergroupIDS					INT
					 
			)

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION
				
				BEGIN

					SELECT @Count = count(*) from @p_PURCHASE_ORDER_ITEM_DETAIL
					SELECT @Attachment = Attachment
					FROM @p_PURCHASE_ORDER_ATTACHMENT_DETAIL


			         INSERT INTO @PURCHASE_ORDER_SOURCE_DETAIL
                         (
                            iSource_Transaction_ID
						 
                         )
                        SELECT string
                            FROM Value_Split(@Transaction_IDs, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)    
											 
						INSERT INTO @OVERGROUP
                         (
                            iOvergroup
						 
                         )
                        SELECT string
                        FROM Value_Split(@Over_Group_Category_ID, ',')
                        WHERE LEN (STRING) > 0
                        OPTION (MAXRECURSION 0) 

						INSERT INTO @OVERGROUPIDS
                         (
                            iOvergroupIDS						 
                         )
						 SELECT CM.Category_ID 
						 FROM SETUP_CATEGORY_MASTER CM
						 INNER JOIN @OVERGROUP OG ON OG.iOvergroup = CM.Category_Name
						 WHERE 1=1
						 AND CM.Category_Name IN (SELECT iOvergroup FROM @OVERGROUP)
			     END
			BEGIN 			

			IF @Count <> 0
			BEGIN
			
			IF @IsSaveMode = 1
			BEGIN
					SELECT @Version = ISNULL([Version],0) FROM PURCHASE_ORDER_MASTER WHERE Purchase_Order_ID = @Purchase_Order_ID
					SET @Version = @Version + 1
			END
			
			INSERT INTO PURCHASE_ORDER_MASTER_HISTORY
			(
				Purchase_Order_ID
			,	Transaction_ID
			,	Transaction_Date
			,	Comment
			,	Supplier_ID
			,	Currency_ID
			,	Delivery_Date
			,	Status_ID
			,	Other_Charges
			,	Total_Amount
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
			,	Approved2_Commit_Date
			,	Approved2_Comment
			,	Approved3_By_ID
			,	Approved3_Date
			,	Approved3_Comment
			,	Approved4_By_ID
			,	Approved4_Date
			,	Approved4_Comment
			,	Received_Date
			,	Expected_Receipt_Date
			,	Import_Ref_No
			,	Subject
			,	Quotation_No
			,	Quotation_Date
			,	Note_For_Advance_Cheque_Note
			,	WHT_RATE
			,	Is_Accrued
			,	Order_From_PR
			,	Send_To_Vendor
			,	STax_Wth_Hold
			,	Deliver_To
			,	IsSupplierApproved
			,	Substitue_User
			,	Supplier_Delivered_Date
			,	IsBravoUploaded
			,	IsBravoUploadedDate
			,	IsSupplierApprovedDate
			,	Expenditure_Type_ID
			,	AMR_TYPE_ID
			,	Is_Catalogue
			,	Is_Budgeted
			,	IsApproved1
			,	IsApproved2
			,	IsApproved3
			,	IsApproved4
			,	IsApproved5
			,	Branch_ID
			,	Is_last_Approval
			,	Version
			,	Approved5_By_ID
			,	Approved5_Date
			,	Approved5_Comment
			,	PR_Department_ID
			,	RFQ_Date
			,	RFQType_ID
			,	Delivery_Terms_ID
			,	Payment_Terms_ID
			,	Competitive_Bidding_ID
			,   CER_Type_Id
			,	PO_Approved6_By_ID
			,	PO_Approved6_Date
			,	PO_IsApproved6
			,	PO_Approved7_By_ID
			,	PO_Approved7_Date
			,	PO_IsApproved7
			,	PO_Approved8_By_ID
			,	PO_Approved8_Date
			,	PO_IsApproved8
			,	PO_Approved9_By_ID
			,	PO_Approved9_Date
			,	PO_IsApproved9
			,	PO_Approved10_By_ID
			,	PO_Approved10_Date
			,	PO_IsApproved10
			,	PO_Approved11_By_ID
			,	PO_Approved11_Date
			,	PO_IsApproved11
			,	PO_Approved12_By_ID
			,	PO_Approved12_Date
			,	PO_IsApproved12
			)

			SELECT

			Purchase_Order_ID
			,	Transaction_ID
			,	Transaction_Date
			,	Comment
			,	Supplier_ID
			,	Currency_ID
			,	Delivery_Date
			,	Status_ID
			,	Other_Charges
			,	Total_Amount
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
			,	Approved2_Commit_Date
			,	Approved2_Comment
			,	Approved3_By_ID
			,	Approved3_Date
			,	Approved3_Comment
			,	Approved4_By_ID
			,	Approved4_Date
			,	Approved4_Comment
			,	Received_Date
			,	Expected_Receipt_Date
			,	Import_Ref_No
			,	Subject
			,	Quotation_No
			,	Quotation_Date
			,	Note_For_Advance_Cheque_Note
			,	WHT_RATE
			,	Is_Accrued
			,	Order_From_PR
			,	Send_To_Vendor
			,	STax_Wth_Hold
			,	Deliver_To
			,	IsSupplierApproved
			,	Substitue_User
			,	Supplier_Delivered_Date
			,	IsBravoUploaded
			,	IsBravoUploadedDate
			,	IsSupplierApprovedDate
			,	Expenditure_Type_ID
			,	AMR_TYPE_ID
			,	Is_Catalogue
			,	Is_Budgeted
			,	IsApproved1
			,	IsApproved2
			,	IsApproved3
			,	IsApproved4
			,	IsApproved5
			,	Branch_ID
			,	Is_last_Approval
			,	Version
			,	Approved5_By_ID
			,	Approved5_Date
			,	Approved5_Comment
			,	@Department_ID
			,	RFQ_Date
			,	RFQType_ID
			,	Delivery_Terms_ID
			,	Payment_Terms_ID
			,	Competitive_Bidding_ID
			,   CER_Type_Id
			,	PO_Approved6_By_ID
			,	PO_Approved6_Date
			,	PO_IsApproved6
			,	PO_Approved7_By_ID
			,	PO_Approved7_Date
			,	PO_IsApproved7
			,	PO_Approved8_By_ID
			,	PO_Approved8_Date
			,	PO_IsApproved8
			,	PO_Approved9_By_ID
			,	PO_Approved9_Date
			,	PO_IsApproved9
			,	PO_Approved10_By_ID
			,	PO_Approved10_Date
			,	PO_IsApproved10
			,	PO_Approved11_By_ID
			,	PO_Approved11_Date
			,	PO_IsApproved11
			,	PO_Approved12_By_ID
			,	PO_Approved12_Date
			,	PO_IsApproved12

				FROM PURCHASE_ORDER_MASTER
				WHERE 1=1
				AND Purchase_Order_ID = @Purchase_Order_ID

			INSERT INTO PURCHASE_ORDER_ITEM_DETAIL_HISTORY
			(
				PO_Item_Detail_ID
			,	Purchase_Order_ID
			,	Source_Transaction_ID
			,	MPR_Item_Detail_ID
			,	AMR_Item_Detail_ID
			,	Item_ID
			,	Item_Description
			,	Quantity
			,	Unit_Price
			,	Tax_Rate
			,	Estimated_Landed_Cost
			,	FED_Rate
			,	Department_Detail_Id
			,	From_Series
			,	To_Series
			)

			SELECT
				PO_Item_Detail_ID
			,	Purchase_Order_ID
			,	Source_Transaction_ID
			,	MPR_Item_Detail_ID
			,	AMR_Item_Detail_ID
			,	Item_ID
			,	Item_Description
			,	Quantity
			,	Unit_Price
			,	Tax_Rate
			,	Estimated_Landed_Cost
			,	FED_Rate
			,	Department_Detail_Id
			,	From_Series
			,	To_Series
				FROM PURCHASE_ORDER_ITEM_DETAIL
				WHERE 1=1
				AND Purchase_Order_ID = @Purchase_Order_ID

			 UPDATE [PURCHASE_ORDER_MASTER]
			   SET
				[Transaction_ID]			=			@Transaction_ID,
				[Transaction_Date]			=			@Transaction_Date,
				[Comment]					=			@Comment,
				[Supplier_ID]				=			@Supplier_ID,
				[Currency_ID]				=			@Currency_ID,
				[Delivery_Date]				=			@Delivery_Date, 
				[Status_ID]					=			@Status_ID,
				[Other_Charges]				=			@Other_Charges,
				[Total_Amount]				=			@Total_Amount,
				[Modified_By_ID]			=			@Modified_By_ID,
				[Modified_Date]				=			GETDATE(),
				[Status_Changed_By_ID]		=			@Status_Changed_By_ID,
				[Status_Changed_Date]		=			@Status_Changed_Date,
				[Approved1_By_ID]			=			@Approved1_By_ID,
				[Approved1_Date]			=			@Approved1_Date,
				[Approved1_Comment]			=			@Approved1_Comment,
				[IsApproved1]				=			@IsApproved1Approved,
				[Approved2_By_ID]			=			@Approved2_By_ID,
				[Approved2_Date]			=			@Approved2_Date,
				[Approved2_Commit_Date]		=			@Approved2_Commit_Date,
				[Approved2_Comment]			=			@Approved2_Comment,
				[IsApproved2]				=			@IsApproved2Approved,
				[Approved3_By_ID]			=			@Approved3_By_ID,
				[Approved3_Date]			=			@Approved3_Date,
				[Approved3_Comment]			=			@Approved3_Comment,
				[IsApproved3]				=			@IsApproved3Approved,
				[Approved4_By_ID]			=			@Approved4_By_ID,
				[Approved4_Date]			=			@Approved4_Date,
				[Approved4_Comment]			=			@Approved4_Comment, 
				[Approved5_By_ID]			=			@Approved5_By_ID,
				[Approved5_Date]			=			@Approved5_Date,
				[Approved5_Comment]			=			@Approved5_Comment, 
				[IsApproved5]				=			@IsApproved5Approved,
				[IsApproved4]				=			@IsApproved4Approved,
				[Import_Ref_No]				=			@Import_Ref_No,
				[Subject]					=			@Subject, 
				[WHT_Rate]					=			@WHT_Rate, 
				[STax_Wth_Hold]				=			@STWHT_Rate,
				[Deliver_To]				=			@Deliver_To,
				[Version]					=			@Version,
				[over_group_Category_ID]	=			(SELECT DISTINCT iOvergroupIDS FROM @OVERGROUPIDS),
				[PR_Department_ID]			=			@Department_ID,
				[RFQ_Date]					=			@RFQDate,
				[RFQType_ID]				=			@RFQType,
				[Competitive_Bidding_ID]	=			@CompetitiveBidding,
				[Delivery_Terms_ID]			=			@DeliveryTerms,
				[Payment_Terms_ID]			=			@PaymentTerms,
				[IsSaveMode]				=			@IsSaveMode,
				[IsDraftMode]				=			@IsDraftMode,
				[Payment_Terms_Description]	=           @PaymentTermsDescription,
				
				[PO_Approved6_By_ID]		=			@Approved6_By_ID,
				[PO_Approved6_Date]			=			@Approved6_Date,
				[PO_IsApproved6]			=			@IsApproved6Approved,

				[PO_Approved7_By_ID]		=			@Approved7_By_ID,
				[PO_Approved7_Date]			=			@Approved7_Date,
				[PO_IsApproved7]			=			@IsApproved7Approved,
				
				[PO_Approved8_By_ID]		=			@Approved8_By_ID,
				[PO_Approved8_Date]			=			@Approved8_Date,
				[PO_IsApproved8]			=			@IsApproved8Approved,

				[PO_Approved9_By_ID]		=			@Approved9_By_ID,
				[PO_Approved9_Date]			=			@Approved9_Date,
				[PO_IsApproved9]			=			@IsApproved9Approved,

				[PO_Approved10_By_ID]		=			@Approved10_By_ID,
				[PO_Approved10_Date]		=			@Approved10_Date,
				[PO_IsApproved10]			=			@IsApproved10Approved,

				[PO_Approved11_By_ID]		=			@Approved11_By_ID,
				[PO_Approved11_Date]		=			@Approved11_Date,
				[PO_IsApproved11]			=			@IsApproved11Approved,

				[PO_Approved12_By_ID]		=			@Approved12_By_ID,
				[PO_Approved12_Date]		=			@Approved12_Date,
				[PO_IsApproved12]			=			@IsApproved12Approved
				
				--HA for update expType,Potype and cerType
				,[PURCHASE_ORDER_MASTER].Expenditure_Type_ID=@ExpenditureTypeID
				,[PURCHASE_ORDER_MASTER].AMR_TYPE_ID=@POTypeId
				,[PURCHASE_ORDER_MASTER].CER_Type_Id=@CERTypeId

			WHERE 1=1
			AND	[Purchase_Order_ID]			=	@Purchase_Order_ID
	
			END	
			
			BEGIN
			DELETE PURCHASE_ORDER_SOURCE_DETAIL
			WHERE 1=1
			AND Purchase_Order_ID	=	@Purchase_Order_ID

				   INSERT INTO PURCHASE_ORDER_SOURCE_DETAIL(
				    [Purchase_Order_ID],
					[PO_Source_Transaction_Type_ID],
					[Source_Transaction_ID]
				   )
				   SELECT DISTINCT
				    @Purchase_Order_ID
				   ,null
				   ,iSource_Transaction_ID
				   FROM @PURCHASE_ORDER_SOURCE_DETAIL
			END
			
			BEGIN
				
				DELETE PURCHASE_ORDER_ITEM_DETAIL
				WHERE Purchase_Order_ID = @Purchase_Order_ID

				 INSERT INTO [PURCHASE_ORDER_ITEM_DETAIL]
					(
							[Purchase_Order_ID],
							[Source_Transaction_ID],
							[MPR_Item_Detail_ID],	
							[AMR_Item_Detail_ID],	
							[Item_ID],
							[Item_Description], 
							[Quantity],
							[Unit_Price],
							[Tax_Rate]
							
					)
				  SELECT @Purchase_Order_ID
				  ,      Source_Transaction_ID 
				  ,      MPR_Item_Detail_ID
				  ,      AMR_Item_Detail_ID
				  ,      Item_ID
				  ,      Item_Description
				  ,      Ordered_Quantity
				  ,      Unit_Price
				  ,		 Tax_Rate
				  FROM @p_PURCHASE_ORDER_ITEM_DETAIL
				  WHERE 1=1
			      AND Ordered_Quantity <> 0

			END

			
			BEGIN

			  DELETE SETUP_MAPPING_PO_TERMS_DETAIL
			  WHERE PURCHASE_ORDER_ID = @Purchase_Order_ID


			   INSERT INTO SETUP_MAPPING_PO_TERMS_DETAIL(
			    PURCHASE_ORDER_ID
			   ,Description
			   ,Isactive
			   ,Created_By_ID
			   ,Created_Date
			   )
				SELECT DISTINCT @Purchase_Order_ID
			   ,      PO_Payment_Term_Description
			   ,      1
			   ,      @Modified_By_ID
			   ,      GETDATE()
			   FROM @Payment_Term_Details
			   WHERE Checked = 1

			END


			BEGIN

				DELETE PURCHASE_ORDER_SPECIAL_TERMS
				WHERE PO_ID = @Purchase_Order_ID

				INSERT INTO PURCHASE_ORDER_SPECIAL_TERMS
				(
					PO_ID
				,	Special_Terms
				,	Created_By
				,	Created_Date
				,	Is_Active
				)

				SELECT
					@Purchase_Order_ID
				,	Special_Terms
				,	@Modified_By_ID
				,	GETDATE()
				,	1
				FROM @p_PURCHASE_ORDER_SPECIAL_TERMS_DETAIL

			END

			IF @Attachment IS NOT NULL
			BEGIN

					DELETE PURCHASE_ORDER_ATTACHMENT_DETAIL
					WHERE Purchase_Order_ID = @Purchase_Order_ID

					INSERT INTO PURCHASE_ORDER_ATTACHMENT_DETAIL(
					Purchase_Order_ID
				   ,PO_Attachment_Type_ID
				   ,Attachment
				   ,Attachment_Ref_No
				   ,Is_Supplier_Show
				   )
				   SELECT @Purchase_Order_ID
				   ,      PO_Attachment_Type_ID
				   ,      Attachment
				   ,      Attachment_Ref_No
				   ,	  Is_Supplier_Show
				   FROM @p_PURCHASE_ORDER_ATTACHMENT_DETAIL

			END
			
				SELECT @Validation =  count(*) from PURCHASE_ORDER_ITEM_DETAIL
				where Purchase_Order_ID= @Purchase_Order_ID

				if @Validation = 0
				BEGIN
				SET @ERROR='Error: The Items are missing in Purchase Order please try again. !'
					RAISERROR (@ERROR,16,1)
					
				END


		COMMIT TRANSACTION		
		    END
		 END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1