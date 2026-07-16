IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update BPO Master Details.

AA = Azhar Ayub

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       03-05-2021       ZA			  Created.
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_UPDATE]
(
	@BPO_ID						INT,
	@Effective_Date				DATETIME,
	@Validity_Date				DATETIME,	
	@RFQ_Date					DATETIME,

	@Supplier_ID				BIGINT,
	@Allow_Distributors			BIT,
	
	@SelectedBranches			NVARCHAR(MAX),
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

	@Approved1_By_ID			VARCHAR(50) = NULL,
	@Approved1_Date				DATETIME = NULL,
	@IsApproved1Approved		BIT = NULL,

	@Approved2_By_ID			VARCHAR(50) = NULL,
	@Approved2_Date				DATETIME = NULL,
	@IsApproved2Approved		BIT = NULL,

	@Approved3_By_ID			VARCHAR(50) = NULL,
	@Approved3_Date				DATETIME = NULL,
	@IsApproved3Approved		BIT = NULL,

	@Approved4_By_ID			VARCHAR(50) = NULL,
	@Approved4_Date				DATETIME = NULL,
	@IsApproved4Approved		BIT = NULL,

	@Is_Date_Revision			BIT,

	@AttachmentDetail			BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL	READONLY,
	@ItemDetails				BLANKET_PURCHASE_ORDER_ITEM_DETAIL			READONLY,
	@SpecialTerms				BLANKET_PURCHASE_ORDER_SPECIAL_TERMS		READONLY,
	--reshma
	@Cost_Avoidance INT,
	@Cost_Reduction INT
	--reshma

)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE     @tState			NVARCHAR(MAX)
			,			@Attachment		NVARCHAR(MAX)
			,           @DetailCount	INT
			,           @Count			INT
			,			@UserBranch		INT

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION

					SELECT @DetailCount = COUNT(*) FROM @ItemDetails WHERE (Item_ID IS NULL OR Item_ID = '')
					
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
			BEGIN 			

				
		SELECT @Count = Count(*) from @ItemDetails
		  IF @Count <> 0
		  BEGIN
						UPDATE [BLANKET_PURCHASE_ORDER_MASTER]
						SET
							
							[OverGroup_Category_ID]				=		@OverGroup_Category_ID,
							[CreditTermID]						=		@CreditTermID,
							
							[Delivery_Terms_ID]					=		@Delivery_Terms_ID,
							[Competitive_Bidding_ID]			=		@Competitive_Bidding_ID,
							[RFQType_ID]						=		@RFQType_ID,
							[Supplier_ID]						=		@Supplier_ID,

							[Expiry_Alert]						=		@Expiry_Alert,
							[Subject]							=		@Subject,
							[Effective_Date]					=		@Effective_Date,

							[Validity_Date]						=		@Validity_Date,
							[Payment_Terms_Description]			=		@Payment_Terms_Description,
							[Delivery_Terms_Description]		=		@Delivery_Terms_Description,
							
							[RFQ_Date]							=		@RFQ_Date,
							[RFQ_No]							=		@RFQ_No,
							[Is_Last_Approved]					=		@Is_Last_Approved,
							[Last_Approved_Date]				=		CASE WHEN @Is_Last_Approved = 1 THEN GETDATE() END,

							[Is_Draft_Saved]					=		@Is_Draft_Saved,
							[BPO_One_Time]						=		@BPO_One_Time,
							[Parent_BPO_Ref]					=		@Parent_BPO_Ref,

							[Reason_BPO_One_Time]				=		@Reason_BPO_One_Time,
							[Date_Revision]						=		@Is_Date_Revision,

							[Modified_By]						=		@Modified_By,
							[Modified_Date]						=		GETDATE(),
							[Is_Final_Saved]					=		@Is_Final_Saved,

							[Approved1_By]						=		@Approved1_By_ID,
							[Approved1_By_Date]					=		@Approved1_Date,							
							[Is_Approved1]						=		@IsApproved1Approved,

							[Approved2_By]						=		@Approved2_By_ID,
							[Approved2_By_Date]					=		@Approved2_Date,							
							[Is_Approved2]						=		@IsApproved2Approved,

							[Approved3_By]						=		@Approved3_By_ID,
							[Approved3_By_Date]					=		@Approved3_Date,							
							[Is_Approved3]						=		@IsApproved3Approved,	
							
							[Approved4_By]						=		@Approved4_By_ID,
							[Approved4_By_Date]					=		@Approved4_Date,							
							[Is_Approved4]						=		@IsApproved4Approved,
							[Is_Distributor_Allowed]			=		@Allow_Distributors,
							[CostAvoidance]                     =       @Cost_Avoidance,
							[CostReduction]                     =       @Cost_Reduction 
					
							WHERE 1=1
							AND	[BPO_ID] = @BPO_ID

							IF @Is_Last_Approved = 1
							BEGIN
								UPDATE BLANKET_PURCHASE_ORDER_MASTER
								SET Supplier_Acceptance = NULL
								,	Supplier_Acceptance_Date = NULL
								WHERE 1=1
								AND BPO_ID = @BPO_ID
							END
	
						BEGIN
								DELETE BLANKET_PURCHASE_ORDER_ITEM_DETAIL
								WHERE 1=1
								AND	[BPO_ID] = @BPO_ID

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
									[Quantity],
									Unit_Price ,
									[Total_Price],
									TAT_Days,
									CASE WHEN Is_Active	= 'Yes' THEN 1 ELSE 0 END
									FROM @ItemDetails
							END
							IF @Attachment IS NOT NULL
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
				
						END


						END
			END	

		COMMIT TRANSACTION		

		SELECT @BPO_ID

		END
		
		END TRY

BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
END CATCH

END --1
