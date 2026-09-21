IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert BPO.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______			_____________________________________
   001       12-04-2021      ZA				Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_INSERT]
(	
	@Effective_Date				DATETIME,
	@Validity_Date				DATETIME,
	@RFQ_Date					DATETIME,
	@Supplier_ID				BIGINT,
	@SelectedBranches			NVARCHAR(MAX),
	@Allow_Distributors			BIT,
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
	@RFQType_ID					INT,
	@Subject					NVARCHAR(500),
	@Created_By					NVARCHAR(50),	
	@Is_Draft_Saved				BIT,
	@Is_Final_Saved				BIT,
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

			DECLARE @IdentityID INT
			,       @tState NVARCHAR(MAX)
			,       @CountItemDetails  INT
			,		@CountSpecialTerms INT
			,       @Index  INT
			,       @UserName NVARCHAR(250)
			,       @UserBranch INT
			,		@Attachment NVARCHAR(MAX)
			,		@GenerateTransactionID VARCHAR(25)
			,		@FiscalYear VARCHAR(10)
			 
			 DECLARE @BranchesList TABLE
				(
						 iSNo               INT IDENTITY(1,1)
					,    iBranchesName		NVARCHAR(MAX)
				)

			SELECT @Attachment = Attachment
			FROM @AttachmentDetail 

			SELECT @UserBranch = Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @Created_By

	BEGIN TRY
	  BEGIN
		BEGIN TRANSACTION
				
				SELECT @CountItemDetails = COUNT(*) FROM @ItemDetails
				IF @CountItemDetails = 0
				BEGIN
					RAISERROR('No Record Inserted, Please add item to continue.',16,1)
				END

				SELECT @CountSpecialTerms = COUNT(*) FROM @SpecialTerms
				IF @CountSpecialTerms = 0
				BEGIN
					RAISERROR('No Record Inserted, Please add special terms to continue.',16,1)
				END

				SELECT  @FiscalYear=RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2)  
				FROM SETUP_FINANCIAL_YEAR_MASTER

                SELECT @GenerateTransactionID =('PSL'+'MC'+@FiscalYear+SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,13)) END)),3,10)) 
				FROM BLANKET_PURCHASE_ORDER_MASTER 
				WHERE 1=1
				AND SUBSTRING(Transaction_ID, 6 ,4) = @FiscalYear
				AND SUBSTRING(Transaction_ID, 1,5) = 'PSL'+'MC'

				BEGIN

						INSERT INTO @BranchesList
                         (
                            iBranchesName
                         )
                        SELECT string 
                        FROM Value_Split(@SelectedBranches, ',')
                        WHERE LEN (STRING) > 0
                        OPTION (MAXRECURSION 0)    

			     END

				IF @BPO_One_Time = 0
				BEGIN

		        BEGIN
				 INSERT INTO [BLANKET_PURCHASE_ORDER_MASTER]
					(
						[Transaction_ID],
						[Branch_ID],						
						[OverGroup_Category_ID],
						[CreditTermID],
						[Delivery_Terms_ID],
						[Competitive_Bidding_ID],
						[RFQType_ID],
						[Supplier_ID],
						[Expiry_Alert],
						[Subject],
						[Effective_Date],
						[Validity_Date],
						[Payment_Terms_Description],
						[Delivery_Terms_Description],
						[RFQ_Date],
						[RFQ_No],
						[Is_Draft_Saved],
						[Is_Final_Saved],
						[BPO_One_Time],
						[Parent_BPO_Ref],
						[Reason_BPO_One_Time],
						[Created_By],
						[Created_Date],
						[Is_Distributor_Allowed],
						[Is_Active],						
						[CostAvoidance],
						[CostReduction]
					)
					VALUES
					(
						@GenerateTransactionID
					,	@UserBranch			
					,	@OverGroup_Category_ID
					,	@CreditTermID
					,	@Delivery_Terms_ID
					,	@Competitive_Bidding_ID
					,	@RFQType_ID
					,	@Supplier_ID
					,	@Expiry_Alert
					,	@Subject
					,	@Effective_Date
					,	@Validity_Date
					,	@Payment_Terms_Description
					,	@Delivery_Terms_Description
					,	@RFQ_Date
					,	@RFQ_No
					,	@Is_Draft_Saved
					,	@Is_Final_Saved
					,	@BPO_One_Time
					,	@Parent_BPO_Ref
					,	@Reason_BPO_One_Time
					,	@Created_By
					,	GETDATE()
					,	@Allow_Distributors
					,	1
					,   @Cost_Avoidance
					,   @Cost_Reduction
					)
				END
				
				SET @IdentityID  = SCOPE_IDENTITY();
				
				BEGIN

				 INSERT INTO BLANKET_PURCHASE_ORDER_BRANCH_MAPPING
				 (
						BPO_ID
				 ,		Property_ID
				 ,		Is_Active				 
				 )
				 SELECT @IdentityID
				 ,      sbm.Branch_ID
				 ,      1				 
				 FROM @BranchesList bl
				 INNER JOIN SETUP_BRANCH_MASTER sbm ON bl.iBranchesName = sbm.Branch_Name
				
				END

           
		        BEGIN
				   IF @Attachment IS NOT NULL
				   BEGIN
						INSERT INTO  BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL
						(
						
								BPO_ID
						,		BPO_Attachment_Type_ID
						,		Attachment
						,		Attachment_Ref_No
						,		Is_Supplier_Visible

						)
						SELECT
								@IdentityID,
								[BPO_Attachment_Type_ID],
								CASE 
									WHEN [Attachment] LIKE 'PSLMC%' 
										THEN [Attachment]
									ELSE 
										@GenerateTransactionID + '-' + [Attachment]
								END AS Attachment,
								[Attachment_Ref_No],
								[Is_Supplier_Visible]
					  FROM @AttachmentDetail;

						--SELECT  
						--		@IdentityID
						--,		[BPO_Attachment_Type_ID]							   
						--,		@GenerateTransactionID + '-' + [Attachment]
						--,		[Attachment_Ref_No]
						--,		[Is_Supplier_Visible]

						--FROM @AttachmentDetail
					END
			   END

			   BEGIN
						INSERT INTO BLANKET_PURCHASE_ORDER_SPECIAL_TERMS
						(
								BPO_ID
						,		Special_Payment_Terms
						)
						SELECT
								@IdentityID
						,		Special_Payment_Terms
								FROM @SpecialTerms
								WHERE Checked = 1

			   END

			   BEGIN
			   
			   INSERT INTO [BLANKET_PURCHASE_ORDER_ITEM_DETAIL]
				(
								[BPO_ID]
					,			[Item_ID]
					,			[Description]
					,			[Quantity]
					,			[Unit_Price]
					,			[Total_Price]
					,			[TAT_Days]
					,			[Is_Active]					
				)

				SELECT			@IdentityID
					,			[Item_ID]
					,			[Description]
					,			[Quantity]
					,			[Unit_Price]
					,			[Total_Price]
					,			[TAT_Days]
					,			CASE WHEN [Is_Active] = 'Yes' Then 1 ELSE 0 END				
								FROM @ItemDetails
				 
			   END

			   BEGIN

				INSERT INTO BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS
				(
					   [BPO_ID]
					  ,[Supplier_ID]
					  ,[Transaction_Id]
					  ,[Country_Id]
					  ,[State_Id]
					  ,[Jaggaer_Code]
					  ,[Country_Code]
					  ,[Supplier_Name]
					  ,[Contact_Person]
					  ,[Backup_Contact]
					  ,[Address1]
					  ,[Address2]
					  ,[Address3]
					  ,[Phone_No]
					  ,[Fax_No]
					  ,[Mobile_No]
					  ,[Email]
					  ,[Secondary_Email]
					  ,[Sales_Tax_No]
					  ,[NTR_No]
					  ,[Make_ID]
					  ,[Make_Date]
					  ,[Edit_By]
					  ,[Edit_Date]
					  ,[Supplier_Type]
					  ,[City_Id]
					  ,[CNIC_No]
					  ,[Tax_Exempt]
					  ,[Tax_Exempt_Certificate_No]
					  ,[Tax_Exempt_Expiry_Date]
					  ,[URL]
					  ,[COA_ID]
					  ,[Postal_Code]
					  ,[Designation]
					  ,[IsActive]
					  ,[Supplier_Code]
					  ,[User_ID]
					  ,[Vendor_Category_ID]
					  ,[Vendor_Type_ID]
					  ,[Registration_Status_ID]
					  ,[Supplier_logo]
					  ,[Validity_Date]
					  ,[Credit_Term_ID]
					  ,[Business_Nature_ID]
					  ,[COA_ModifiedBy_ID]
					  ,[COA_ModifiedBy_Date]
					  ,[Bank_Id]
					  ,[Branch_Name]
					  ,[Branch_Code]
					  ,[Account_Number]
					  ,[Branch_Address]
					  ,[Branch_Contact_No]
					  ,[IBAN]
					  ,[Bank_City_Id]
					  ,[Approved1_By]
					  ,[Approved1_Date]
					  ,[IsApproved_1]
					  ,[Approved2_By]
					  ,[Approved2_Date]
					  ,[IsApproved_2]
					  ,[Approved3_By]
					  ,[Approved3_Date]
					  ,[IsApproved_3]
					  ,[Approved4_By]
					  ,[Approved4_Date]
					  ,[IsApproved_4]
					  ,[Approved5_By]
					  ,[Approved5_Date]
					  ,[IsApproved_5]
					  ,[Approved6_By]
					  ,[Approved6_Date]
					  ,[IsApproved_6]
					  ,[Is_Last_Approval]
					  ,[Last_Approved_Date]
					  ,[IsDraftMode]
					  ,[IsSafeMode]
					  ,[Versioning]
					  ,[SupplierOverGroupID]
					  ,[NTN_Status]
					  ,[STN_Status]
					  ,[Property_ID]
					  ,[Company_ID]

				)

				SELECT

				BPM.BPO_ID
			  ,	SSM.[Supplier_ID]
			  ,	SSM.[Transaction_Id]
			  ,	[Country_Id]
			  ,	[State_Id]
			  ,	[Jaggaer_Code]
			  ,	[Country_Code]
			  ,	[Supplier_Name]
			  ,	[Contact_Person]
			  ,	[Backup_Contact]
			  ,	[Address1]
			  ,	[Address2]
			  ,	[Address3]
			  ,	[Phone_No]
			  ,	[Fax_No]
			  ,	[Mobile_No]
			  ,	[Email]
			  ,	[Secondary_Email]
			  ,	[Sales_Tax_No]
			  ,	[NTR_No]
			  ,	[Make_ID]
			  ,	[Make_Date]
			  ,	[Edit_By]
			  ,	[Edit_Date]
			  ,	[Supplier_Type]
			  ,	[City_Id]
			  ,	[CNIC_No]
			  ,	[Tax_Exempt]
			  ,	[Tax_Exempt_Certificate_No]
			  ,	[Tax_Exempt_Expiry_Date]
			  ,	[URL]
			  ,	[COA_ID]
			  ,	[Postal_Code]
			  ,	[Designation]
			  ,	[IsActive]
			  ,	[Supplier_Code]
			  ,	[User_ID]
			  ,	[Vendor_Category_ID]
			  ,	[Vendor_Type_ID]
			  ,	[Registration_Status_ID]
			  ,	[Supplier_logo]
			  , SSM.[Validity_Date]
			  ,	[Credit_Term_ID]
			  ,	[Business_Nature_ID]
			  ,	[COA_ModifiedBy_ID]
			  ,	[COA_ModifiedBy_Date]
			  ,	[Bank_Id]
			  ,	[Branch_Name]
			  ,	[Branch_Code]
			  ,	[Account_Number]
			  ,	[Branch_Address]
			  ,	[Branch_Contact_No]
			  ,	[IBAN]
			  ,	[Bank_City_Id]
			  , ssm.[Approved1_By]
			  ,	[Approved1_Date]
			  ,	[IsApproved_1]
			  , SSM.[Approved2_By]
			  ,	[Approved2_Date]
			  ,	[IsApproved_2]
			  , SSM.[Approved3_By]
			  ,	[Approved3_Date]
			  ,	[IsApproved_3]
			  , SSM.[Approved4_By]
			  ,	[Approved4_Date]
			  ,	[IsApproved_4]
			  ,	[Approved5_By]
			  ,	[Approved5_Date]
			  ,	[IsApproved_5]
			  ,	[Approved6_By]
			  ,	[Approved6_Date]
			  ,	[IsApproved_6]
			  ,	[Is_Last_Approval]
			  , SSM.[Last_Approved_Date]
			  ,	[IsDraftMode]
			  ,	[IsSafeMode]
			  ,	[Versioning]
			  ,[SupplierOverGroupID]
			  ,[NTN_Status]
			  ,[STN_Status]
			  ,[Property_ID]
			  ,[Company_ID]

			  FROM setup_supplier_master SSM
			  INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPM ON BPM.Supplier_ID = SSM.Supplier_ID 
			  WHERE 1=1
			  AND SSM.IsActive = 1
			  AND BPM.Is_Active = 1
			  AND BPM.BPO_ID = @IdentityID


			   END
			   
			   END

				ELSE IF @BPO_One_Time = 1
				BEGIN
				
		        BEGIN
				 INSERT INTO [BLANKET_PURCHASE_ORDER_MASTER]
					(
						[Transaction_ID],
						[Branch_ID],						
						[OverGroup_Category_ID],
						[CreditTermID],
						[Delivery_Terms_ID],
						[Competitive_Bidding_ID],	
						[RFQType_ID],
						[Supplier_ID],
						[Expiry_Alert],
						[Subject],
						[Effective_Date],
						[Validity_Date],
						[Payment_Terms_Description],
						[Delivery_Terms_Description],
						[RFQ_No],		
						[RFQ_Date],
						[Is_Draft_Saved],
						[Is_Final_Saved],
						[BPO_One_Time],
						[Parent_BPO_Ref],
						[Reason_BPO_One_Time],
						[Created_By],
						[Created_Date],
						[Is_Distributor_Allowed],
						--[Version],
						[Is_Active],
						[CostAvoidance],
						[CostReduction]
					)
					VALUES
					(
						@GenerateTransactionID
					,	@UserBranch			
					,	@OverGroup_Category_ID
					,	@CreditTermID
					,	@Delivery_Terms_ID
					,	@Competitive_Bidding_ID
					,	@RFQType_ID
					,	@Supplier_ID
					,	@Expiry_Alert
					,	@Subject
					,	@Effective_Date
					,	@Validity_Date
					,	@Payment_Terms_Description
					,	@Delivery_Terms_Description
					,	@RFQ_No
					,	@RFQ_Date
					,	@Is_Draft_Saved
					,	@Is_Final_Saved
					,	@BPO_One_Time
					,	@Parent_BPO_Ref
					,	@Reason_BPO_One_Time
					,	@Created_By
					,	GETDATE()
					,	@Allow_Distributors
					--,	1
					,	1
					,   @Cost_Avoidance
					,   @Cost_Reduction
					)
				END
				
				SET @IdentityID  = SCOPE_IDENTITY();
				
				BEGIN

				 INSERT INTO BLANKET_PURCHASE_ORDER_BRANCH_MAPPING
				 (
						BPO_ID
				 ,		Property_ID
				 ,		Is_Active				 
				 )
				 SELECT @IdentityID
				 ,      sbm.Branch_ID
				 ,      1				 
				 FROM @BranchesList bl
				 INNER JOIN SETUP_BRANCH_MASTER sbm ON bl.iBranchesName = sbm.Branch_Name
				
				END

           
		        BEGIN
				   IF @Attachment IS NOT NULL
				   BEGIN
						INSERT INTO  BLANKET_PURCHASE_ORDER_ATTACHMENT_DETAIL
						(
						
								BPO_ID
						,		BPO_Attachment_Type_ID
						,		Attachment
						,		Attachment_Ref_No
						,		Is_Supplier_Visible

						)
						SELECT
								@IdentityID,
								[BPO_Attachment_Type_ID],
								CASE 
									WHEN [Attachment] LIKE 'PSLMC%' 
										THEN [Attachment]
									ELSE 
										@GenerateTransactionID + '-' + [Attachment]
								END AS Attachment,
								[Attachment_Ref_No],
								[Is_Supplier_Visible]
					  FROM @AttachmentDetail;

						--SELECT  
						--		@IdentityID
						--,		[BPO_Attachment_Type_ID]							   
						--,		@GenerateTransactionID + '-' + [Attachment]
						--,		[Attachment_Ref_No]
						--,		[Is_Supplier_Visible]

						--FROM @AttachmentDetail
					END
			   END

			   BEGIN
						INSERT INTO BLANKET_PURCHASE_ORDER_SPECIAL_TERMS
						(
								BPO_ID
						,		Special_Payment_Terms
						)
						SELECT
								@IdentityID
						,		Special_Payment_Terms
								FROM @SpecialTerms

			   END

			   BEGIN
			   
			   INSERT INTO [BLANKET_PURCHASE_ORDER_ITEM_DETAIL]
				(
								[BPO_ID]
					,			[Item_ID]
					,			[Description]
					,			[Quantity]					
					,			[Unit_Price]
					,			[Total_Price]
					,			[TAT_Days]
					,			[Is_Active]					
				)

				SELECT			@IdentityID
					,			[Item_ID]
					,			[Description]
					,			[Quantity]
					,			[Unit_Price]
					,			[Total_Price]
					,			[TAT_Days]
					,			CASE WHEN [Is_Active] = 'Yes' Then 1 ELSE 0 END				
								FROM @ItemDetails
				 
			   END
			   
			   END

				COMMIT TRANSACTION

				SELECT @IdentityID						
			 
			END	
		END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
	END CATCH
END --1