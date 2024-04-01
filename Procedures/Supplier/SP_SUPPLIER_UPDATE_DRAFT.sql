IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_UPDATE_DRAFT'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_UPDATE_DRAFT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Supplier as Draft.

ZA = Zuhair Ali
AA = Azhar Ayoub

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       07-08-2022       ZA			  Created.   
                  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SUPPLIER_UPDATE_DRAFT]
(
		@Supplier_Name 					[nvarchar](150),
		@Contact_Person1 				[nvarchar](50) = NULL,
		@Contact_Person2 				[nvarchar](50) = NULL,
		@Address1 						[nvarchar](255) = NULL,
		@Address2 						[nvarchar](50) = NULL,
		@Address3 						[nvarchar](50) = NULL,
		@Phone_No 						[nvarchar](50) = NULL,
		@Fax_No 						[nvarchar](50) = NULL,
		@Mobile_No 						[nvarchar](50) = NULL,
		@Email 							[nvarchar](50) = NULL,
		@Sales_Tax_No 					[nvarchar](50) = NULL,
		@NTR_No 						[nvarchar](50) = NULL,
		@Modified_By_ID 				[nvarchar](20) = NULL,		
		@Supplier_Type 					[nvarchar](1) = NULL,
		@City_ID 						[bigint] = NULL,
		@CNIC_No 						[varchar](50) = NULL,
		@Tax_Exempt 					[bit] = NULL,
		@Tax_Exempt_Certificate_No 		[varchar](50) = NULL,
		@Tax_Exempt_Expiry_Date			[datetime] = null,
		@URL 							[varchar](50) = NULL,
		@COA_ID 						[varchar](20) = NULL,
		@Postal_Code 					[varchar](20) = NULL,
		@Designation 					[varchar](50) = NULL,
		@IsActive 						[bit] = NULL,
		@Supplier_Code 					[varchar](20) = NULL,
		@User_ID						[varchar](50) = NULL,
		@Registration_Status_ID			bigint = NULL,
		@Vendor_Category_ID				bigint = NULL,
		@Vendor_Type_ID					bigint = NULL,
		@Supplier_logo					[varchar](255) = null,
		@p_CompanyIDs					[Nvarchar](250) = null,
		@p_ValidityDate					DateTime = null,
		@p_CreditTermID					bigint,
		@p_Business_Nature_ID			int,
		@p_CountryId					INT,
		@p_BankId						INT,
		@p_StateId						INT,
		@p_Jaggaer_Code					NVARCHAR(50),
		@p_CountryCode					NVARCHAR(50),
		@p_SecondaryEmail				NVARCHAR(MAX),
		@p_BranchName					NVARCHAR(200),
		@p_Branch_Code					NVARCHAR(100),
		@p_Account_Number				NVARCHAR(100),
		@p_Branch_Contact_No			NVARCHAR(100),
		@p_Branch_Address				NVARCHAR(500),
		@p_BranchCityId					INT,
		@p_IBAN							NVARCHAR(100),

		@p_TransactionID				NVARCHAR(55),
		@p_SupplierID					INT,
		@p_IsSaveMode					BIT,
		@p_IsDraftMode					BIT,
		@p_SupplierOverGroupID			INT,

		@p_Supplier_Request_Master_ID	INT,
		
		@p_NTN_Status					INT,
		@p_STN_Status					INT,

		@p_Property_ID					INT,
		@p_Company_ID					INT,
		@p_RequestForProperty			VARCHAR(500),

		@Supplier_Delivery_Locations	SUPPLIER_DETAILS_DELIVERY_LOCATIONS READONLY,
		@Distrubutor					SUPPLIER_DISTRIBUTOR_MAPPING READONLY,
		@Attachment						SUPPLIER_ATTACHMENT_DETAIL READONLY
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE     @tState NVARCHAR(MAX)
			,			@AttachmentCount NVARCHAR(MAX)
			,			@ERROR NVARCHAR(255)
			,			@DistributorRowCount INT
			,			@DeliveryLocationRowCount INT

		BEGIN TRY

		BEGIN --Begin Try

		   BEGIN TRANSACTION
		    

							DECLARE @BranchesList TABLE
							(
										iSNo				INT IDENTITY(1,1)
								,		iBranchesName		NVARCHAR(MAX)
							)


							
							INSERT INTO @BranchesList
							 (
								iBranchesName
							 )
							SELECT string 
							FROM Value_Split(@p_RequestForProperty, ',')
							WHERE LEN (STRING) > 0
							OPTION (MAXRECURSION 0)   

							SELECT @AttachmentCount =  COUNT(Supplier_Attachment_Id)
							FROM @Attachment 

							SELECT @DistributorRowCount =  COUNT(Distributor_ID)
							FROM @Distrubutor 
			
							SELECT @DeliveryLocationRowCount =  COUNT(Supplier_Details_ID)
							FROM @Supplier_Delivery_Locations 
						
						BEGIN --Setup Supplier

						UPDATE [Supplier_Request_Master]
						SET
													
							[Country_Id]					=		@p_CountryId
						,	[State_Id]						=		@p_StateId
						,	[Jaggaer_Code]					=		@p_Jaggaer_Code
						,	[Country_Code]					=		@p_CountryCode
						,	[Supplier_Name]					=		@Supplier_Name
						,	[Contact_Person]				=		@Contact_Person1						
						,	[Backup_Contact]				=		@Contact_Person2
						,	[Address1]						=		@Address1
						,	[Address2]						=		@Address2
						,	[Address3]						=		@Address3
						,	[Phone_No]						=		@Phone_No
						,	[Fax_No]						=		@Fax_No
						,	[Mobile_No]						=		@Mobile_No
						,	[Email]							=		@Email
						,	[Secondary_Email]				=		@p_SecondaryEmail
						,	[Sales_Tax_No]					=		@Sales_Tax_No
						,	[NTR_No]						=		@NTR_No						
						,	[Edit_By]						=		@Modified_By_ID
						,	[Edit_Date]						=		GETDATE()
						,	[Supplier_Type]					=		@Supplier_Type
						,	[City_Id]						=		@City_ID
						,	[CNIC_No]						=		@CNIC_No
						,	[Tax_Exempt]					=		@Tax_Exempt
						,	[Tax_Exempt_Certificate_No]		=		@Tax_Exempt_Certificate_No
						,	[Tax_Exempt_Expiry_Date]		=		(CASE WHEN @Tax_Exempt_Expiry_Date IS NULL THEN '' ELSE @Tax_Exempt_Expiry_Date END)
						,	[URL]							=		@URL
						,	[COA_ID]						=		@COA_ID
						,	[Postal_Code]					=		@Postal_Code
						,	[Designation]					=		@Designation						
						,	[Supplier_Code]					=		@Supplier_Code
						,	[User_ID]						=		@User_ID
						,	[Vendor_Category_ID]			=		@Vendor_Category_ID
						,	[Vendor_Type_ID]				=		@Vendor_Type_ID
						,	[Registration_Status_ID]		=		@Registration_Status_ID
						,	[Supplier_logo]					=		@Supplier_logo
						,	[Validity_Date]					=		@p_ValidityDate
						,	[Credit_Term_ID]				=		@p_CreditTermID
						,	[Business_Nature_ID]			=		@p_Business_Nature_ID
						,	[Bank_Id]						=		@p_BankId
						,	[Branch_Name]					=		@p_BranchName
						,	[Branch_Code]					=		@p_Branch_Code
						,	[Account_Number]				=		@p_Account_Number
						,	[Branch_Address]				=		@p_Branch_Address
						,	[Branch_Contact_No]				=		@p_Branch_Contact_No
						,	[IBAN]							=		@p_IBAN
						,	[Bank_City_Id]					=		@p_BranchCityId
						,	[IsSafeMode]					=		@p_IsSaveMode
						,	[IsDraftMode]					=		@p_IsDraftMode
						,	[SupplierOverGroupID]			=		@p_SupplierOverGroupID
						,	[NTN_Status]					=		@p_NTN_Status
						,	[STN_Status]					=		@p_STN_Status
						,	[Property_ID]					=		@p_Property_ID
						,	[Company_ID]					=		@p_Company_ID
						,   Supplier_ID						=		@p_SupplierID
						WHERE 1=1
						AND	Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID							
						
						END --Setup Supplier

						BEGIN --Attachment

						IF @AttachmentCount <> 0
							BEGIN --If Attachment Count
								
								DELETE SUP_SUPPLIER_REQUEST_ATTACHMENTS
								WHERE 1=1
								AND Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
							 
								INSERT INTO SUP_SUPPLIER_REQUEST_ATTACHMENTS
								(
								Supplier_Request_Master_ID
								,	Supplier_Id
								,	Supplier_Attachment_Type_Id
								,	Attachment
								,	Attachment_Ref_No

								)

								SELECT	
								@p_Supplier_Request_Master_ID
								,		@p_SupplierID
								,		Supplier_Attachment_Type_Id
								,		Attachment
								,		Attachment_Ref_No
								FROM	@Attachment
							
							END -- End Attachment Count

						END --Attachment

						BEGIN --Distributor

							IF @DistributorRowCount <> 0
							BEGIN --If Distributor Count

								DELETE SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING
								WHERE Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID

								INSERT INTO SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING
								(
									Supplier_Request_Master_ID
								,	Supplier_ID
								,	Distributor_ID
								,	Is_Active
								)

								SELECT
									@p_Supplier_Request_Master_ID
								,	@p_SupplierID
								,	Distributor_ID
								,	1

								FROM @Distrubutor

							END -- End Distributor Count

						END --Distributor

						BEGIN

							DELETE Supplier_Request_Master_Branch_Mapping
							WHERE SupplierRequesMastertId = @p_Supplier_Request_Master_ID

							INSERT INTO Supplier_Request_Master_Branch_Mapping
							(
									SupplierRequesMastertId
							,		BranchId
							,		SupplierId
							,		IsActive

							)
									SELECT @p_Supplier_Request_Master_ID
							 ,      sbm.Branch_ID
							 ,		@p_SupplierID
							 ,      1				 
							 FROM @BranchesList bl
							 INNER JOIN SETUP_BRANCH_MASTER sbm ON bl.iBranchesName = sbm.Branch_Name

						END

						BEGIN --Delivery Location

							IF @DeliveryLocationRowCount <> 0
							BEGIN --IF Delivery Count
							
							
							UPDATE b SET b.Address = a.Address, b.Phone = a.Phone, b.City = a.City, b.Province_ID = a.Province_ID, 
							b.FED_Percentage = a.FED_Percentage, b.Modified_By_ID = a.Modified_By_ID, b.Modified_Date = GETDATE(), b.Is_Active = a.Is_Active
							FROM @Supplier_Delivery_Locations a
							JOIN SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL b ON b.Supplier_Details_ID = a.Supplier_Details_ID

							DELETE SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL
							WHERE 1 = 1 
							AND [Supplier_Request_Master_ID] = @p_Supplier_Request_Master_ID
							AND Supplier_Details_ID NOT IN (SELECT Supplier_Details_ID  FROM @Supplier_Delivery_Locations WHERE 1=1 AND [Supplier_Request_Master_ID] = @p_Supplier_Request_Master_ID)
							
							IF EXISTS(SELECT Supplier_ID FROM @Supplier_Delivery_Locations WHERE Supplier_Details_ID IS NULL)
							BEGIN
								INSERT INTO SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL
								(
								Supplier_Request_Master_ID
									,Supplier_ID
									,Address
									,Phone
									,City
									,Province_ID
									,FED_Percentage
									,Sales_Tax_No
									,Created_By_ID
									,Created_Date
									,Is_Active
								)

								SELECT @p_Supplier_Request_Master_ID
								,Supplier_ID
								,Address
								,Phone
								,City
								,Province_ID
								,FED_Percentage
								,Sales_Tax_No
								,Created_By_ID
								,GETDATE()
								,Is_Active
								FROM @Supplier_Delivery_Locations
								WHERE Supplier_Details_ID IS NULL AND Supplier_ID = @p_SupplierID							
							END

							;WIth Temp as (Select MIN(Supplier_Details_ID) as Supplier_Details_ID,Province_ID
							from SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL 
							WHERE 1=1 and Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID group by Province_ID)

							DELETE SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL
							WHere 1=1
							AND Supplier_Details_ID NOT IN (Select Supplier_Details_ID from Temp) and Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID


							END	-- End Delivery Count

							ELSE
								BEGIN
									DELETE SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL
									WHERE 1 = 1 
									AND [Supplier_Request_Master_ID] = @p_Supplier_Request_Master_ID
								END
							END

						END --Delivery Location

			 COMMIT TRANSACTION
		
		END TRY

		BEGIN CATCH
				SET @tState = ERROR_MESSAGE()
				SELECT @tState		
				ROLLBACK TRANSACTION
		END CATCH

END --1
