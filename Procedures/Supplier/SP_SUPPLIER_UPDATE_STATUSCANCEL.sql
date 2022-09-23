IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_UPDATE_STATUSCANCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_UPDATE_STATUSCANCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Cancel Status.

ZA = Zuhair Ali
HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       27-07-2022      ZA			  Created.                
   002       16-09-2022      HA			  Updated. (On Disapproved of Supplier Request if Version is Available Then Update Last Version Details and If Not Version is Available Then Simply Inactive the supplier)     

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].SP_SUPPLIER_UPDATE_STATUSCANCEL
	(
	@User_Id								varchar(25)
,	@Supplier_ID							int

,   @Approved1_By_ID						varchar(50) = NULL,
	@Approved1_Date							DATETIME = NULL,
	@IsApproved1Approved					bit = NULL,

	@Approved2_By_ID						varchar(50) = NULL,
	@Approved2_Date							DATETIME = NULL,
	@IsApproved2Approved					bit = NULL,

	@Approved3_By_ID						varchar(50) = NULL,
	@Approved3_Date							DATETIME = NULL,
	@IsApproved3Approved					bit = NULL,

	@Approved4_By_ID						varchar(50) = NULL,
	@Approved4_Date							DATETIME = NULL,
	@IsApproved4Approved					bit = NULL,

	@Approved5_By_ID						varchar(50) = NULL,
	@Approved5_Date							DATETIME = NULL,
	@IsApproved5Approved					bit = NULL,

	@Approved6_By_ID						varchar(50) = NULL,
	@Approved6_Date							DATETIME = NULL,
	@IsApproved6Approved					bit = NULL,

	@Sent_Comments							Nvarchar(255))
AS
DECLARE @Employee_ID int
DECLARE @Prepared_By_Employee_ID int
BEGIN
		SELECT @Employee_ID = Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		where  user_id  = @User_Id

    	SELECT @Prepared_By_Employee_ID = Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		where  user_id  = (select top 1 Make_ID from setup_supplier_master where Supplier_ID=@Supplier_ID)

	--HA update changes 16-09-2022
		declare @isVersionExist int=0
		set @isVersionExist=(select Versioning from SETUP_SUPPLIER_MASTER where Supplier_ID = @Supplier_ID and (ISNULL(Versioning,0))>0 )
		if @isVersionExist>0
		begin
		update  sm
						set
							 sm.[Transaction_Id]=smh.[Transaction_Id]
							,sm.[Country_Id]=smh.[Country_Id]
							,sm.[State_Id]=smh.[State_Id]
							,sm.[Jaggaer_Code]=smh.[Jaggaer_Code]
							,sm.[Country_Code]=smh.[Country_Code]
							,sm.[Supplier_Name]=smh.[Supplier_Name]
							,sm.[Contact_Person]=smh.[Contact_Person]
							,sm.[Backup_Contact]=smh.[Backup_Contact]
							,sm.[Address1]=smh.[Address1]
							,sm.[Address2]=smh.[Address2]
							,sm.[Address3]=smh.[Address3]
							,sm.[Phone_No]=smh.[Phone_No]
							,sm.[Fax_No]=smh.[Fax_No]
							,sm.[Mobile_No]=smh.[Mobile_No]
							,sm.[Email]=smh.[Email]
							,sm.[Secondary_Email]=smh.[Secondary_Email]
							,sm.[Sales_Tax_No]=smh.[Sales_Tax_No]
							,sm.[NTR_No]=smh.[NTR_No]
							,sm.[Make_ID]=smh.[Make_ID]
							,sm.[Make_Date]=smh.[Make_Date]
							,sm.[Edit_By]=smh.[Edit_By]
							,sm.[Edit_Date]=smh.[Edit_Date]
							,sm.[Supplier_Type]=smh.[Supplier_Type]
							,sm.[City_Id]=smh.[City_Id]
							,sm.[CNIC_No]=smh.[CNIC_No]
							,sm.[Tax_Exempt]=smh.[Tax_Exempt]
							,sm.[Tax_Exempt_Certificate_No]=smh.[Tax_Exempt_Certificate_No]
							,sm.[Tax_Exempt_Expiry_Date]=smh.[Tax_Exempt_Expiry_Date]
							,sm.[URL]=smh.[URL]
							,sm.[COA_ID]=smh.[COA_ID]
							,sm.[Postal_Code]=smh.[Postal_Code]
							,sm.[Designation]=smh.[Designation]
							,sm.[IsActive]=smh.[IsActive]
							,sm.[Supplier_Code]=smh.[Supplier_Code]
							,sm.[User_ID]=smh.[User_ID]
							,sm.[Vendor_Category_ID]=smh.[Vendor_Category_ID]
							,sm.[Vendor_Type_ID]=smh.[Vendor_Type_ID]
							,sm.[Registration_Status_ID]=smh.[Registration_Status_ID]
							,sm.[Supplier_logo]=smh.[Supplier_logo]
							,sm.[Validity_Date]=smh.[Validity_Date]
							,sm.[Credit_Term_ID]=smh.[Credit_Term_ID]
							,sm.[Business_Nature_ID]=smh.[Business_Nature_ID]
							,sm.[COA_ModifiedBy_ID]=smh.[COA_ModifiedBy_ID]
							,sm.[COA_ModifiedBy_Date]=smh.[COA_ModifiedBy_Date]
							,sm.[Bank_Id]=smh.[Bank_Id]
							,sm.[Branch_Name]=smh.[Branch_Name]
							,sm.[Branch_Code]=smh.[Branch_Code]
							,sm.[Account_Number]=smh.[Account_Number]
							,sm.[Branch_Address]=smh.[Branch_Address]
							,sm.[Branch_Contact_No]=smh.[Branch_Contact_No]
							,sm.[IBAN]=smh.[IBAN]
							,sm.[Bank_City_Id]=smh.[Bank_City_Id]
							,sm.[Is_Last_Approval]=smh.[Is_Last_Approval]
							,sm.[Last_Approved_Date]=smh.[Last_Approved_Date]
							,sm.[IsDraftMode]=smh.[IsDraftMode]
							,sm.[IsSafeMode]=smh.[IsSafeMode]
							,sm.[Versioning]=smh.[Versioning]

						from setup_supplier_master sm inner join SETUP_SUPPLIER_MASTER_HISTORY smh
						on smh.[Supplier_ID]=sm.[Supplier_ID]
						and smh.[Supplier_ID]= @Supplier_ID 
						and smh.Versioning=@isVersionExist-1
						where smh.[Supplier_ID]= @Supplier_ID 
		-- For routing			
	    INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP
	(User_ID
	,Transaction_ID
	,Form_ID
	,ActivityType_ID
	,Activity_Date
	,Sent_To
	,Send_Date
	,Sent_Comments
	,Reason_ID
	,Sent_To_Type)

	Values( @User_Id
			,@Supplier_ID
			,25
			,21
			,GETDATE()
			,@Prepared_By_Employee_ID
			,GETDATE()
			,@Sent_Comments
			,31
			,'E'
		  )
		end
	------------------------------
	else
	begin
		UPDATE setup_supplier_master
	SET IsActive = 0
	,	Edit_By	=	@User_Id
	,	Edit_Date	=	GETDATE()
	,[Approved1_By] = @Approved1_By_ID,
	[Approved1_Date] = @Approved1_Date,
	[IsApproved_1] = @IsApproved1Approved,

	[Approved2_By] = @Approved2_By_ID,
	[Approved2_Date] = @Approved2_Date,
	[IsApproved_2] = @IsApproved2Approved,

	[Approved3_By] = @Approved3_By_ID,
	[Approved3_Date] = @Approved3_Date,
	[IsApproved_3] = @IsApproved3Approved,	
							
	[Approved4_By] = @Approved4_By_ID,
	[Approved4_Date] = @Approved4_Date,
	[IsApproved_4] = @IsApproved4Approved,	

	[Approved5_By] = @Approved5_By_ID,
	[Approved5_Date] = @Approved5_Date,
	[IsApproved_5] = @IsApproved5Approved,	

	[Approved6_By] = @Approved6_By_ID,
	[Approved6_Date] = @Approved6_Date,
	[IsApproved_6] = @IsApproved6Approved

	WHERE 1=1
	AND Supplier_ID = @Supplier_ID
	
	    INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP
	(User_ID
	,Transaction_ID
	,Form_ID
	,ActivityType_ID
	,Activity_Date
	,Sent_To
	,Send_Date
	,Sent_Comments
	,Reason_ID
	,Sent_To_Type)

	Values( @User_Id
			,@Supplier_ID
			,25
			,21
			,GETDATE()
			,@Employee_ID
			,GETDATE()
			,@Sent_Comments
			,31
			,'E'
		  )
	end


END
		    