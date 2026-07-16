IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_MASTER_UPDATE_VERSION'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_MASTER_UPDATE_VERSION
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       29-04-2021       ZA			  Created.     
                
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_MASTER_UPDATE_VERSION]
(
	@BPO_ID						INT,
	@Effective_Date				DATETIME,
	@Validity_Date				DATETIME,	
	
	@RFQ_Date					DATETIME,
	@Supplier_ID				BIGINT,
	@Allow_Distributors			BIT,
	
	@SelectedBranches			NVARCHAR(MAX),
	@AddMoreSelectedBranches	NVARCHAR(MAX),
	@RFQ_No						NVARCHAR(50), 
	@Expiry_Alert				INT,
	
	@OverGroup_Category_ID		INT,
	@CreditTermID				BIGINT,
	@Payment_Terms_Description	NVARCHAR(500),
	
	@BPO_One_Time				BIT,
	@Delivery_Terms_ID			INT,
	@Delivery_Terms_Description	NVARCHAR(500),
	
	@Parent_BPO_Ref				NVARCHAR(50),
	@Reason_BPO_One_Time		NVARCHAR(250),
	@Competitive_Bidding_ID		INT,
	
	@Subject					NVARCHAR(500),
	@Modified_By				NVARCHAR(50),	
	@Is_Draft_Saved				BIT,

	@Is_Final_Saved				BIT,
	@Is_Last_Approved			BIT,
	@RFQType_ID					INT,

	@Is_Date_Revision			BIT,

	@AttachmentDetail			BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL	READONLY,
	@ItemDetails				BLANKET_PURCHASE_ORDER_ITEM_DETAIL			READONLY,
	@SpecialTerms				BLANKET_PURCHASE_ORDER_SPECIAL_TERMS		READONLY,
	@Cost_Avoidance int,
	@Cost_Reduction int
)

AS
	BEGIN --1

		SET NOCOUNT ON

			DECLARE     @tState			NVARCHAR(MAX)
			,			@Attachment		NVARCHAR(MAX)
			,           @DetailCount	INT
			,           @Count			INT
			,			@UserBranch		INT
			,			@Version		INT

					SELECT @DetailCount = COUNT(*) FROM @ItemDetails 
					
					SELECT @Attachment =  BPO_Attachment_ID
					FROM @AttachmentDetail 

					SELECT @UserBranch = Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND User_ID = @Modified_By

					DECLARE @BranchesList TABLE
					(
						 iSNo               INT IDENTITY(1,1)
					,    iBranchesName		NVARCHAR(MAX)
					)

					INSERT INTO @BranchesList
                    (
						iBranchesName
                    )
                    SELECT string 
                    FROM Value_Split(@SelectedBranches, ',')
                    WHERE LEN (STRING) > 0
                    OPTION (MAXRECURSION 0) 

					DECLARE @AddMoreBranchesList TABLE
					(
						 iSNo               INT IDENTITY(1,1)
					,    iBranchesName		NVARCHAR(MAX)
					)

					INSERT INTO @AddMoreBranchesList
                    (
						iBranchesName
                    )
                    SELECT string 
                    FROM Value_Split(@AddMoreSelectedBranches, ',')
                    WHERE LEN (STRING) > 0
                    OPTION (MAXRECURSION 0) 

					SELECT @Version = ISNULL([Version],0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID
					SET @Version = @Version + 1

		BEGIN TRY

		BEGIN TRANSACTION
		
		IF @Is_Date_Revision = 1
		BEGIN
			
			INSERT INTO BLANKET_PURCHASE_ORDER_MASTER_HISTORY
			(
				[BPO_ID]
			  ,	[Transaction_ID]
			  ,	[Branch_ID]
			  ,	[OverGroup_Category_ID]
			  ,	[CreditTermID]
			  ,	[Delivery_Terms_ID]
			  ,	[Competitive_Bidding_ID]
			  , [RFQType_ID]
			  ,	[Supplier_ID]
			  ,	[Expiry_Alert]
			  ,	[Subject]
			  ,	[Effective_Date]
			  ,	[Validity_Date]
			  ,	[Payment_Terms_Description]
			  ,	[Delivery_Terms_Description]
			  ,	[RFQ_Date]
			  ,	[RFQ_No]
			  ,	[Approved1_By]
			  ,	[Approved1_By_Date]
			  ,	[Is_Approved1]
			  ,	[Approved2_By]
			  ,	[Approved2_By_Date]
			  ,	[Is_Approved2]
			  ,	[Approved3_By]
			  ,	[Approved3_By_Date]
			  ,	[Is_Approved3]
			  ,	[Approved4_By]
			  ,	[Approved4_By_Date]
			  ,	[Is_Approved4]
			  ,	[Supplier_Acceptance]
			  ,	[Supplier_Acceptance_Date]
			  ,	[Last_Approved_Date]
			  ,	[Is_Last_Approved]
			  ,	[Is_Draft_Saved]
			  ,	[Is_Final_Saved]
			  ,	[BPO_One_Time]
			  ,	[Parent_BPO_Ref]
			  ,	[Reason_BPO_One_Time]
			  , [Date_Revision]
			  ,	[Created_By]
			  ,	[Created_Date]
			  ,	[Modified_By]
			  ,	[Modified_Date]
			  ,	[Is_Distributor_Allowed]
			  ,	[Version]
			  ,	[Is_Active]
			  ,[CostAvoidance]
			  ,[CostReduction]
			)

			SELECT
				@BPO_ID
			  ,	[Transaction_ID]
			  ,	[Branch_ID]
			  ,	[OverGroup_Category_ID]
			  ,	[CreditTermID]
			  ,	[Delivery_Terms_ID]
			  ,	[Competitive_Bidding_ID]
			  , [RFQType_ID]
			  ,	[Supplier_ID]
			  ,	[Expiry_Alert]
			  ,	[Subject]
			  ,	[Effective_Date]
			  ,	[Validity_Date]
			  ,	[Payment_Terms_Description]
			  ,	[Delivery_Terms_Description]
			  ,	[RFQ_Date]
			  ,	[RFQ_No]
			  ,	[Approved1_By]
			  ,	[Approved1_By_Date]
			  ,	[Is_Approved1]
			  ,	[Approved2_By]
			  ,	[Approved2_By_Date]
			  ,	[Is_Approved2]
			  ,	[Approved3_By]
			  ,	[Approved3_By_Date]
			  ,	[Is_Approved3]
			  ,	[Approved4_By]
			  ,	[Approved4_By_Date]
			  ,	[Is_Approved4]
			  ,	[Supplier_Acceptance]
			  ,	[Supplier_Acceptance_Date]
			  ,	[Last_Approved_Date]
			  ,	[Is_Last_Approved]
			  ,	[Is_Draft_Saved]
			  ,	[Is_Final_Saved]
			  ,	[BPO_One_Time]
			  ,	[Parent_BPO_Ref]
			  ,	[Reason_BPO_One_Time]
			  , [Date_Revision]
			  ,	[Created_By]
			  ,	[Created_Date]
			  ,	[Modified_By]
			  ,	[Modified_Date]			  
			  , [Is_Distributor_Allowed]
			  ,	[Version]
			  ,	[Is_Active]
			  , [CostAvoidance]
			  , [CostReduction]
				FROM BLANKET_PURCHASE_ORDER_MASTER
				WHERE 1=1
				AND BPO_ID = @BPO_ID

				UPDATE [BLANKET_PURCHASE_ORDER_MASTER]
			    SET
				[Branch_ID]					=			@UserBranch,
				[OverGroup_Category_ID]		=			@OverGroup_Category_ID,
				[CreditTermID]				=			@CreditTermID,
				[Delivery_Terms_ID]			=			@Delivery_Terms_ID,
				[Competitive_Bidding_ID]	=			@Competitive_Bidding_ID, 
				[RFQType_ID]				=			@RFQType_ID,
				[Supplier_ID]				=			@Supplier_ID,
				[Expiry_Alert]				=			@Expiry_Alert,
				[Subject]					=			@Subject,
				[Effective_Date]			=			@Effective_Date,
				[Validity_Date]				=			@Validity_Date,
				[Payment_Terms_Description]	=			@Payment_Terms_Description,
				[Delivery_Terms_Description]=			@Delivery_Terms_Description,
				[RFQ_Date]					=			@RFQ_Date,
				[RFQ_No]					=			@RFQ_No,
				[Approved1_By]				=			NULL,
				[Approved1_By_Date]			=			NULL,
				[Is_Approved1]				=			NULL,
				[Approved2_By]				=			NULL,
				[Approved2_By_Date]			=			NULL,
				[Is_Approved2]				=			NULL,
				[Approved3_By]				=			NULL,
				[Approved3_By_Date]			=			NULL,
				[Is_Approved3]				=			NULL,
				[Approved4_By]				=			NULL,
				[Approved4_By_Date]			=			NULL,
				[Is_Approved4]				=			NULL, 
				[Is_Last_Approved]			=			0,
				[Is_Draft_Saved]			=			0,
				[Is_Final_Saved]			=			1,
				[BPO_One_Time]				=			@BPO_One_Time,
				[Parent_BPO_Ref]			=			@Parent_BPO_Ref,
				[Reason_BPO_One_Time]		=			@Reason_BPO_One_Time,
				[Date_Revision]				=			@Is_Date_Revision,
				[Modified_By]				=			@Modified_By,
				[Modified_Date]				=			GETDATE(),
				[Is_Distributor_Allowed]	=			@Allow_Distributors,
				[Version]					=			@Version,
				[CostAvoidance]             =           @Cost_Avoidance,
				[CostReduction]             =           @Cost_Reduction
				WHERE 1=1
				AND	[BPO_ID]			=	@BPO_ID

		END

		ELSE

		BEGIN			
			
			INSERT INTO BLANKET_PURCHASE_ORDER_MASTER_HISTORY
			(
				[BPO_ID]
			  ,	[Transaction_ID]
			  ,	[Branch_ID]
			  ,	[OverGroup_Category_ID]
			  ,	[CreditTermID]
			  ,	[Delivery_Terms_ID]
			  ,	[Competitive_Bidding_ID]
			  , [RFQType_ID]
			  ,	[Supplier_ID]
			  ,	[Expiry_Alert]
			  ,	[Subject]
			  ,	[Effective_Date]
			  ,	[Validity_Date]
			  ,	[Payment_Terms_Description]
			  ,	[Delivery_Terms_Description]
			  ,	[RFQ_Date]
			  ,	[RFQ_No]
			  ,	[Approved1_By]
			  ,	[Approved1_By_Date]
			  ,	[Is_Approved1]
			  ,	[Approved2_By]
			  ,	[Approved2_By_Date]
			  ,	[Is_Approved2]
			  ,	[Approved3_By]
			  ,	[Approved3_By_Date]
			  ,	[Is_Approved3]
			  ,	[Approved4_By]
			  ,	[Approved4_By_Date]
			  ,	[Is_Approved4]
			  ,	[Supplier_Acceptance]
			  ,	[Supplier_Acceptance_Date]
			  ,	[Last_Approved_Date]
			  ,	[Is_Last_Approved]
			  ,	[Is_Draft_Saved]
			  ,	[Is_Final_Saved]
			  ,	[BPO_One_Time]
			  ,	[Parent_BPO_Ref]
			  ,	[Reason_BPO_One_Time]
			  , [Date_Revision]
			  ,	[Created_By]
			  ,	[Created_Date]
			  ,	[Modified_By]
			  ,	[Modified_Date]
			  ,	[Is_Distributor_Allowed]
			  ,	[Version]
			  ,	[Is_Active]
			  ,[CostAvoidance]
			  ,[CostReduction]
			)

			SELECT
				@BPO_ID
			  ,	[Transaction_ID]
			  ,	[Branch_ID]
			  ,	[OverGroup_Category_ID]
			  ,	[CreditTermID]
			  ,	[Delivery_Terms_ID]
			  ,	[Competitive_Bidding_ID]
			  , [RFQType_ID]
			  ,	[Supplier_ID]
			  ,	[Expiry_Alert]
			  ,	[Subject]
			  ,	[Effective_Date]
			  ,	[Validity_Date]
			  ,	[Payment_Terms_Description]
			  ,	[Delivery_Terms_Description]
			  ,	[RFQ_Date]
			  ,	[RFQ_No]
			  ,	[Approved1_By]
			  ,	[Approved1_By_Date]
			  ,	[Is_Approved1]
			  ,	[Approved2_By]
			  ,	[Approved2_By_Date]
			  ,	[Is_Approved2]
			  ,	[Approved3_By]
			  ,	[Approved3_By_Date]
			  ,	[Is_Approved3]
			  ,	[Approved4_By]
			  ,	[Approved4_By_Date]
			  ,	[Is_Approved4]
			  ,	[Supplier_Acceptance]
			  ,	[Supplier_Acceptance_Date]
			  ,	[Last_Approved_Date]
			  ,	[Is_Last_Approved]
			  ,	[Is_Draft_Saved]
			  ,	[Is_Final_Saved]
			  ,	[BPO_One_Time]
			  ,	[Parent_BPO_Ref]
			  ,	[Reason_BPO_One_Time]
			  , [Date_Revision]
			  ,	[Created_By]
			  ,	[Created_Date]
			  ,	[Modified_By]
			  ,	[Modified_Date]			  
			  , [Is_Distributor_Allowed]
			  ,	[Version]
			  ,	[Is_Active]
			  , [CostAvoidance]
			  ,[CostReduction]
				FROM BLANKET_PURCHASE_ORDER_MASTER
				WHERE 1=1
				AND BPO_ID = @BPO_ID

			INSERT INTO BLANKET_PURCHASE_ORDER_ITEM_DETAIL_HISTORY
			(
				
				[BPO_ID]
			,	[Item_ID]
			,	[Description]
			,	[Quantity]
			,	[Unit_Price]
			,	[Total_Price]
			,	[TAT_Days]
			,	[Deactivation_Reason]
			,	[Is_Active]
			,	[Version]
			,	[BPO_History_ID]
			)

			SELECT
				
				@BPO_ID
			,	[Item_ID]
			,	[Description]
			,	[Quantity]
			,	[Unit_Price]
			,	[Total_Price]
			,	[TAT_Days]
			,	[Deactivation_Reason]
			,	BPOID.[Is_Active]
			,	(SELECT ISNULL([Version],0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID)
			,	BPOM.BPO_History_ID
				FROM BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID
				INNER JOIN BLANKET_PURCHASE_ORDER_MASTER_HISTORY BPOM ON BPOM.BPO_ID = BPOID.BPO_ID
				WHERE 1=1
				AND BPOID.BPO_ID = @BPO_ID

			INSERT INTO BLANKET_PURCHASE_ORDER_SPECIAL_TERMS_HISTORY
			(
				
				[BPO_ID]
			,	[Special_Payment_Terms]
			,	[Version]
			)

			SELECT				
				@BPO_ID
			,	[Special_Payment_Terms]
			,	(SELECT ISNULL([Version],0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID)
			FROM BLANKET_PURCHASE_ORDER_SPECIAL_TERMS
			WHERE BPO_ID = @BPO_ID

			INSERT INTO BLANKET_PURCHASE_ORDER_BRANCH_MAPPING_HISTORY
			(
				[BPO_ID]
			,	[Property_ID]
			,	[Is_Active]
			,	[Version]
			)
			SELECT 
				@BPO_ID
			,	[Property_ID]
			,	[Is_Active]
			,	(SELECT ISNULL([Version],0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID)
			FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING
			WHERE BPO_ID = @BPO_ID

			INSERT INTO BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL_HISTORY
			(
			    [BPO_ID]
			,	[BPO_Attachment_Type_ID]
			,	[Attachment]
			,	[Attachment_Ref_No]
			,	[Is_Supplier_Visible]
			,	[Version]
			)

			SELECT
				@BPO_ID
			,	[BPO_Attachment_Type_ID]
			,	[Attachment]
			,	[Attachment_Ref_No]
			,	[Is_Supplier_Visible]
			,	(SELECT ISNULL([Version],0) FROM BLANKET_PURCHASE_ORDER_MASTER WHERE BPO_ID = @BPO_ID)
			FROM BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL
			WHERE BPO_ID = @BPO_ID

			UPDATE [BLANKET_PURCHASE_ORDER_MASTER]
			   SET
				[Branch_ID]					=			@UserBranch,
				[OverGroup_Category_ID]		=			@OverGroup_Category_ID,
				[CreditTermID]				=			@CreditTermID,
				[Delivery_Terms_ID]			=			@Delivery_Terms_ID,
				[Competitive_Bidding_ID]	=			@Competitive_Bidding_ID, 
				[RFQType_ID]				=			@RFQType_ID,
				[Supplier_ID]				=			@Supplier_ID,
				[Expiry_Alert]				=			@Expiry_Alert,
				[Subject]					=			@Subject,
				[Effective_Date]			=			@Effective_Date,
				[Validity_Date]				=			@Validity_Date,
				[Payment_Terms_Description]	=			@Payment_Terms_Description,
				[Delivery_Terms_Description]=			@Delivery_Terms_Description,
				[RFQ_Date]					=			@RFQ_Date,
				[RFQ_No]					=			@RFQ_No,
				[Approved1_By]				=			NULL,
				[Approved1_By_Date]			=			NULL,
				[Is_Approved1]				=			NULL,
				[Approved2_By]				=			NULL,
				[Approved2_By_Date]			=			NULL,
				[Is_Approved2]				=			NULL,
				[Approved3_By]				=			NULL,
				[Approved3_By_Date]			=			NULL,
				[Is_Approved3]				=			NULL,
				[Approved4_By]				=			NULL,
				[Approved4_By_Date]			=			NULL,
				[Is_Approved4]				=			NULL, 
				[Is_Last_Approved]			=			0,
				[Is_Draft_Saved]			=			0,
				[Is_Final_Saved]			=			1,
				[BPO_One_Time]				=			@BPO_One_Time,
				[Parent_BPO_Ref]			=			@Parent_BPO_Ref,
				[Reason_BPO_One_Time]		=			@Reason_BPO_One_Time,
				[Date_Revision]				=			@Is_Date_Revision,
				[Modified_By]				=			@Modified_By,
				[Modified_Date]				=			GETDATE(),
				[Is_Distributor_Allowed]	=			@Allow_Distributors,
				[Version]					=			@Version,
				[CostAvoidance]             =           @Cost_Avoidance,
				[CostReduction]             =           @Cost_Reduction
			WHERE 1=1
			AND	[BPO_ID]			=	@BPO_ID
			
			BEGIN
					DELETE BLANKET_PURCHASE_ORDER_ITEM_DETAIL
					WHERE 1=1
					AND BPO_ID	=	@BPO_ID

				   INSERT INTO BLANKET_PURCHASE_ORDER_ITEM_DETAIL 
								 (
									[BPO_ID],
									[Item_ID] ,
									[Description] ,
									[Quantity],
									[Unit_Price] ,
									[Total_Price],
									[TAT_Days],
									[Is_Active] 																	
								)

					SELECT 

					@BPO_ID,
					Item_ID ,
					[Description],
					Quantity,
					Unit_Price ,
					Total_Price,
					TAT_Days,
					CASE WHEN Is_Active	= 'Yes' THEN 1 ELSE 0 END
					FROM @ItemDetails
			END

			BEGIN
					DELETE BLANKET_PURCHASE_ORDER_SPECIAL_TERMS
					WHERE BPO_ID = @BPO_ID

					INSERT INTO BLANKET_PURCHASE_ORDER_SPECIAL_TERMS
					(
						BPO_ID
					,	Special_Payment_Terms								

					)
					SELECT
						@BPO_ID
					,	Special_Payment_Terms								

					FROM @SpecialTerms
					WHERE Checked = 1
			END

			BEGIN

						 DELETE BLANKET_PURCHASE_ORDER_BRANCH_MAPPING
						 WHERE BPO_ID = @BPO_ID

						 INSERT INTO BLANKET_PURCHASE_ORDER_BRANCH_MAPPING
						 (
								BPO_ID
						 ,		Property_ID
						 ,		Is_Active				 
						 )
						 SELECT @BPO_ID
						 ,      sbm.Branch_ID
						 ,      1				 
						 FROM @BranchesList bl
						 INNER JOIN SETUP_BRANCH_MASTER sbm ON bl.iBranchesName = sbm.Branch_Name
						 
						 UNION ALL
						 
						 SELECT @BPO_ID
						 ,      sbm.Branch_ID
						 ,      1				 
						 FROM @AddMoreBranchesList bl
						 INNER JOIN SETUP_BRANCH_MASTER sbm ON bl.iBranchesName = sbm.Branch_Name
			END

			BEGIN

								DELETE BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL
								WHERE 1=1
								AND	[BPO_ID] = @BPO_ID
							 
								INSERT INTO BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL
								(
									BPO_ID
								,	BPO_Attachment_Type_ID
								,	Attachment
								,	Attachment_Ref_No
								,	Is_Supplier_Visible
								)

								SELECT 
										@BPO_ID
								,		BPO_Attachment_Type_ID
								,		Attachment
								,		Attachment_Ref_No
								,		Is_Supplier_Visible
								FROM @AttachmentDetail

			END
			
			END

		COMMIT TRANSACTION		
		    SELECT @BPO_ID
		END TRY

BEGIN CATCH
		SET @tState = ERROR_MESSAGE()
		SELECT @tState		
		ROLLBACK TRANSACTION
END CATCH

END --1