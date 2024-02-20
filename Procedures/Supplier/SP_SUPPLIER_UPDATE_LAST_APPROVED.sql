IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_UPDATE_LAST_APPROVED'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_UPDATE_LAST_APPROVED
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Supplier as Last Approved.

ZA = Zuhair Ali
AA = Azhar Ayoub
HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       07-08-2022       ZA			  Created.   
   002       14-10-2022       HA			  Updated. code for revision table             
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SUPPLIER_UPDATE_LAST_APPROVED]
(		
		@p_Supplier_Request_Master_ID					INT
)

AS

BEGIN --1
	DECLARE     @tState NVARCHAR(MAX)
			
		BEGIN TRY -- begin try

		    BEGIN TRANSACTION
			--transaction code here
		-- update the supplier revision data
		UPDATE [Supplier_Request_Master]
		SET Is_Last_Approval = 1
		,	Last_Approved_Date = GETDATE()
		,	IsSupplierApproved = 1
		,	IsSupplierApprovedDate = GETDATE()
		--,   Version=Version+1 -- updating the version
		WHERE 1=1
		AND Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID

		-- now adding this in the real table
		declare @supplierId int=0
		set @supplierId=ISNULL((select top 1 Supplier_ID from Supplier_Request_Master where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID and Supplier_ID!=0),0) 

		if @supplierId=0  -- Add the record in the supplier table
		begin
		INSERT INTO [setup_supplier_master] 
							(
							[Transaction_Id],
							[Supplier_Name],
							[Contact_Person],
							[Backup_Contact],
							[Address1],
							[Address2],
							[Address3],
							[Phone_No],
							[Fax_No],
							[Mobile_No],
							[Email],
							[Sales_Tax_No],
							[NTR_No],
							[Make_ID],
							[Make_Date],
							[Supplier_Type],
							[City_ID],
							[CNIC_No],
							[Tax_Exempt],
							[Tax_Exempt_Certificate_No],
							[Tax_Exempt_Expiry_Date],
							[URL],
							--[COA_ID],
							[Postal_Code],
							[Designation],
							[IsActive],
							[COA_ID],
							[User_ID],
							Registration_Status_ID,
							Vendor_Category_ID,
							Vendor_Type_ID,
							Supplier_logo,
							Validity_Date,
							Credit_Term_ID,
							Business_Nature_ID,
							Country_Code,
							Country_Id,
							State_Id,
							Jaggaer_Code,
							Secondary_Email,
							Bank_Id,
							Branch_Name,
							Branch_Code,
							Account_Number,
							Branch_Address,
							Branch_Contact_No,
							Bank_City_Id,
							IBAN,
							IsSafeMode,
							Is_Last_Approval,
							IsSupplierApproved,
							Versioning,
							IsDraftMode
							,SupplierOverGroupID
							,NTN_Status
							,STN_Status
							,Supplier_Request_Master_ID
							,Property_ID
							,Company_ID
							)

							SELECT 
							[Transaction_Id],
							[Supplier_Name],
							[Contact_Person],
							[Backup_Contact],
							[Address1],
							[Address2],
							[Address3],
							[Phone_No],
							[Fax_No],
							[Mobile_No],
							[Email],
							[Sales_Tax_No],
							[NTR_No],
							[Make_ID],
							[Make_Date],
							[Supplier_Type],
							[City_ID],
							[CNIC_No],
							[Tax_Exempt],
							[Tax_Exempt_Certificate_No],
							[Tax_Exempt_Expiry_Date],
							[URL],
							--[COA_ID],
							[Postal_Code],
							[Designation],
							[IsActive],
							[COA_ID],
							[User_ID],
							Registration_Status_ID,
							Vendor_Category_ID,
							Vendor_Type_ID,
							Supplier_logo,
							Validity_Date,
							Credit_Term_ID,
							Business_Nature_ID,
							Country_Code,
							Country_Id,
							State_Id,
							Jaggaer_Code,
							Secondary_Email,
							Bank_Id,
							Branch_Name,
							Branch_Code,
							Account_Number,
							Branch_Address,
							Branch_Contact_No,
							Bank_City_Id,
							IBAN,
							IsSafeMode,
							Is_Last_Approval,
							IsSupplierApproved,
							[Version],
							IsDraftMode
							,SupplierOverGroupID
							,NTN_Status
							,STN_Status
							,Supplier_Request_Master_ID
							,Property_ID
							,Company_ID
							from Supplier_Request_Master
							where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID

		DECLARE @IdentityID int 
		set @IdentityID= @@identity -- gettting the supplier Id from actual table

		--now adding the supplier id in the version tables
		UPDATE Supplier_Request_Master set Supplier_ID=@IdentityID where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		UPDATE Supplier_Request_Detail set Supplier_ID=@IdentityID where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		UPDATE SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL set Supplier_ID=@IdentityID where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		UPDATE SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING set Supplier_ID=@IdentityID where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		UPDATE SUP_SUPPLIER_REQUEST_ATTACHMENTS set Supplier_ID=@IdentityID where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		UPDATE PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST set Transaction_ID=@IdentityID where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		UPDATE Supplier_Request_Master_Branch_Mapping SET SupplierId = @IdentityID WHERE SupplierRequesMastertId = @p_Supplier_Request_Master_ID

		--now adding the other dependent tables
		INSERT INTO setup_supplier_detail  (
					     Supplier_ID
						,[User_ID]
					   )
					   select 
					    Supplier_ID
						,[User_ID]
					   from  Supplier_Request_Detail where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID 

		INSERT INTO SUPPLIER_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL 
								(
									Supplier_ID
								,	Address
								,	Phone
								,	City
								,	Province_ID
								,	FED_Percentage
								,	Sales_Tax_No
								,	Created_By_ID
								,	Created_Date
								,	Is_Active
								)

									SELECT 
									Supplier_ID
								,	Address
								,	Phone
								,	City
								,	Province_ID
								,	FED_Percentage
								,	Sales_Tax_No
								,	Created_By_ID
								,	Created_Date
								,	Is_Active
							  
									FROM SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID

		INSERT INTO SUPPLIER_DISTRIBUTOR_MAPPING
								(
									Supplier_ID
								,	Distributor_ID
								,	Is_Active

								)
								select 
									Supplier_ID
								,	(select top 1 Supplier_ID from Supplier_Request_Master where Supplier_Request_Master_ID=SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING.Distributor_ID) --Distributor_ID should be the one from setupSupplier table
								,	Is_Active
								from SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID

		INSERT INTO Setup_Supplier_Master_Branch_Mapping
		(
				SupplierRequesMastertId
			,	SupplierId
			,	BranchId
			,	IsActive
		)
		SELECT
				SupplierRequesMastertId
			,	SupplierId
			,	BranchId
			,	IsActive
		FROM Supplier_Request_Master_Branch_Mapping
		where SupplierRequesMastertId = @p_Supplier_Request_Master_ID	
		
		INSERT INTO SUP_SUPPLIER_ATTACHMENTS 
								(
									Supplier_Id
								,	Supplier_Attachment_Type_Id
								,	Attachment
								,	Attachment_Ref_No

								)
								SELECT 
									Supplier_Id
								,	Supplier_Attachment_Type_Id
								,	Attachment
								,	Attachment_Ref_No
								FROM SUP_SUPPLIER_REQUEST_ATTACHMENTS where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID

		INSERT INTO [PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP]
								(
								[User_ID],
								[Transaction_ID],
								[Form_ID],
								[ActivityType_ID],
								[Activity_Date],
								[Sent_To],
								[Send_Date],
								[Sent_Comments],
								[Reason_ID],
								[Sent_To_Type]
								)
							select [User_ID],
								[Transaction_ID],
								[Form_ID],
								[ActivityType_ID],
								[Activity_Date],
								[Sent_To],
								[Send_Date],
								[Sent_Comments],
								[Reason_ID],
								[Sent_To_Type]
								from [PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST] where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		end
		else -- update the record in the supplier table
		begin
		update ssm set 
		    ssm.Is_Last_Approval = 1
		,	ssm.Last_Approved_Date = GETDATE()
		,	ssm.IsSupplierApproved = 1
		,	ssm.IsSupplierApprovedDate = GETDATE()
		,   ssm.Versioning=srm.Version -- updating the version
		
		,   ssm.[Transaction_Id]=srm.[Transaction_Id],
		ssm.[Supplier_Name]=srm.[Supplier_Name],
		ssm.[Contact_Person]=srm.[Contact_Person],
		ssm.[Backup_Contact]=srm.[Backup_Contact],
		ssm.[Address1]=srm.[Address1],
		ssm.[Address2]=srm.[Address2],
		ssm.[Address3]=srm.[Address3],
		ssm.[Phone_No]=srm.[Phone_No],
		ssm.[Fax_No]=srm.[Fax_No],
		ssm.[Mobile_No]=srm.[Mobile_No],
		ssm.[Email]=srm.[Email],
		ssm.[Sales_Tax_No]=srm.[Sales_Tax_No],
		ssm.[NTR_No]=srm.[NTR_No],
		ssm.[Make_ID]=srm.[Make_ID],
		ssm.[Make_Date]=srm.[Make_Date],
		ssm.[Supplier_Type]=srm.[Supplier_Type],
		ssm.[City_ID]=srm.[City_ID],
		ssm.[CNIC_No]=srm.[CNIC_No],
		ssm.[Tax_Exempt]=srm.[Tax_Exempt],
		ssm.[Tax_Exempt_Certificate_No]=srm.[Tax_Exempt_Certificate_No],
		ssm.[Tax_Exempt_Expiry_Date]=srm.[Tax_Exempt_Expiry_Date],
		ssm.[URL]=srm.[URL],
		ssm.[Postal_Code]=srm.[Postal_Code],
		ssm.[Designation]=srm.[Designation],
		ssm.[IsActive]=srm.[IsActive],
		--ssm.[COA_ID]=srm.[COA_ID], -- this should not updated
		ssm.[User_ID]=srm.[User_ID],
		ssm.Registration_Status_ID=srm.Registration_Status_ID,
		ssm.Vendor_Category_ID=srm.Vendor_Category_ID,
		ssm.Vendor_Type_ID=srm.Vendor_Type_ID,
		ssm.Supplier_logo=srm.Supplier_logo,
		ssm.Validity_Date=srm.Validity_Date,
		ssm.Credit_Term_ID=srm.Credit_Term_ID,
		ssm.Business_Nature_ID=srm.Business_Nature_ID,
		ssm.Country_Code=srm.Country_Code,
		ssm.Country_Id=srm.Country_Id,
		ssm.State_Id=srm.State_Id,
		ssm.Jaggaer_Code=srm.Jaggaer_Code,
		ssm.Secondary_Email=srm.Secondary_Email,
		ssm.Bank_Id=srm.Bank_Id,
		ssm.Branch_Name=srm.Branch_Name,
		ssm.Branch_Code=srm.Branch_Code,
		ssm.Account_Number=srm.Account_Number,
		ssm.Branch_Address=srm.Branch_Address,
		ssm.Branch_Contact_No=srm.Branch_Contact_No,
		ssm.Bank_City_Id=srm.Bank_City_Id,
		ssm.IBAN=srm.IBAN,
		ssm.IsSafeMode=srm.IsSafeMode,
		ssm.IsDraftMode=srm.IsDraftMode,
		ssm.NTN_Status=srm.NTN_Status,
		ssm.STN_Status=srm.STN_Status,
		ssm.Supplier_Request_Master_ID=srm.Supplier_Request_Master_ID
		from setup_supplier_master ssm inner join Supplier_Request_Master srm
		on ssm.Supplier_ID=srm.Supplier_ID
		and srm.Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		where  srm.Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		--now updating them in other dependent tables
		--delete from setup_supplier_detail where Supplier_ID=@supplierId
		--INSERT INTO setup_supplier_detail  (
		--			     Supplier_ID
		--				,[User_ID]
		--			   )
		--			   select 
		--			    Supplier_ID
		--				,[User_ID]
		--			   from  Supplier_Request_Detail where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID 
		update ssd  set ssd.[User_ID]=srd.User_ID from  setup_supplier_detail ssd inner join Supplier_Request_Detail srd 
		on srd.Supplier_ID=ssd.Supplier_ID 
		and srd.Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		where srd.Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID

		delete from SUPPLIER_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL where Supplier_ID=@supplierId
		INSERT INTO SUPPLIER_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL 
								(
									Supplier_ID
								,	Address
								,	Phone
								,	City
								,	Province_ID
								,	FED_Percentage
								,	Sales_Tax_No
								,	Created_By_ID
								,	Created_Date
								,	Is_Active
								)

									SELECT 
									Supplier_ID
								,	Address
								,	Phone
								,	City
								,	Province_ID
								,	FED_Percentage
								,	Sales_Tax_No
								,	Created_By_ID
								,	Created_Date
								,	Is_Active
							  
									FROM SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		delete from SUPPLIER_DISTRIBUTOR_MAPPING where Supplier_ID=@supplierId
		INSERT INTO SUPPLIER_DISTRIBUTOR_MAPPING
								(
									Supplier_ID
								,	Distributor_ID
								,	Is_Active

								)
								select 
									Supplier_ID
								,	(select top 1 Supplier_ID from Supplier_Request_Master where Supplier_Request_Master_ID=SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING.Distributor_ID) --Distributor_ID should be the one from setupSupplier table
								,	Is_Active
								from SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		
		DELETE Setup_Supplier_Master_Branch_Mapping
		WHERE SupplierId = @supplierId
		
		INSERT INTO Setup_Supplier_Master_Branch_Mapping
		(
				SupplierRequesMastertId
			,	SupplierId
			,	BranchId
			,	IsActive
		)
		SELECT
				SupplierRequesMastertId
			,	SupplierId
			,	BranchId
			,	IsActive
		FROM Supplier_Request_Master_Branch_Mapping
		where SupplierRequesMastertId = @p_Supplier_Request_Master_ID	
		
		DELETE FROM SUP_SUPPLIER_ATTACHMENTS WHERE Supplier_ID=@supplierId							
		INSERT INTO SUP_SUPPLIER_ATTACHMENTS 
								(
									Supplier_Id
								,	Supplier_Attachment_Type_Id
								,	Attachment
								,	Attachment_Ref_No

								)
								SELECT 
									Supplier_Id
								,	Supplier_Attachment_Type_Id
								,	Attachment
								,	Attachment_Ref_No
								FROM SUP_SUPPLIER_REQUEST_ATTACHMENTS 
								WHERE Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID

		DELETE FROM [PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP] where Transaction_ID=@supplierId AND Form_ID = 25
		INSERT INTO [PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP]
								(
								[User_ID],
								[Transaction_ID],
								[Form_ID],
								[ActivityType_ID],
								[Activity_Date],
								[Sent_To],
								[Send_Date],
								[Sent_Comments],
								[Reason_ID],
								[Sent_To_Type]
								)
							select [User_ID],
								[Transaction_ID],
								[Form_ID],
								[ActivityType_ID],
								[Activity_Date],
								[Sent_To],
								[Send_Date],
								[Sent_Comments],
								[Reason_ID],
								[Sent_To_Type]
								from [PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST] where Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
		end

		COMMIT TRANSACTION
		
		END TRY

		BEGIN CATCH
				SET @tState = ERROR_MESSAGE()
				SELECT @tState		
				ROLLBACK TRANSACTION
		END CATCH
END --1
