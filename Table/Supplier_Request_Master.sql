/*
*******************************************************************************

-- Description / Purpose: -- Table created to add supplier revision

HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       21-09-2022      HA			  Created.                

</ChangeLog>

*******************************************************************************
*/
CREATE TABLE [dbo].[Supplier_Request_Master](
	[Supplier_Request_Master_ID] [bigint] IDENTITY(1,1) NOT NULL,
	[Supplier_ID] [bigint] NOT NULL,
	[Transaction_Id] [nvarchar](55) NULL,
	[Country_Id] [int] NULL,
	[State_Id] [int] NULL,
	[Jaggaer_Code] [nvarchar](50) NULL,
	[Country_Code] [nvarchar](50) NULL,
	[Supplier_Name] [nvarchar](150) NOT NULL,
	[Contact_Person] [nvarchar](50) NULL,
	[Backup_Contact] [nvarchar](50) NULL,
	[Address1] [text] NULL,
	[Address2] [nvarchar](100) NULL,
	[Address3] [nvarchar](100) NULL,
	[Phone_No] [nvarchar](50) NULL,
	[Fax_No] [nvarchar](50) NULL,
	[Mobile_No] [nvarchar](50) NULL,
	[Email] [nvarchar](50) NULL,
	[Secondary_Email] [nvarchar](max) NULL,
	[Sales_Tax_No] [nvarchar](50) NULL,
	[NTR_No] [nvarchar](50) NULL,
	[Make_ID] [nvarchar](20) NULL,
	[Make_Date] [datetime] NULL,
	[Edit_By] [nvarchar](20) NULL,
	[Edit_Date] [datetime] NULL,
	[Supplier_Type] [nvarchar](1) NULL,
	[City_ID] [bigint] NULL,
	[CNIC_No] [varchar](50) NULL,
	[Tax_Exempt] [bit] NULL,
	[Tax_Exempt_Certificate_No] [varchar](50) NULL,
	[Tax_Exempt_Expiry_Date] [datetime] NULL,
	[URL] [varchar](50) NULL,
	[COA_ID] [nvarchar](20) NULL,
	[Postal_Code] [varchar](20) NULL,
	[Designation] [varchar](50) NULL,
	[IsActive] [bit] NULL,
	[Supplier_Code] [varchar](20) NULL,
	[User_ID] [varchar](50) NULL,
	[Vendor_Category_ID] [bigint] NULL,
	[Vendor_Type_ID] [bigint] NULL,
	[Registration_Status_ID] [bigint] NULL,
	[Supplier_logo] [varchar](255) NULL,
	[Validity_Date] [datetime] NULL,
	[Credit_Term_ID] [int] NULL,
	[Business_Nature_ID] [int] NULL,
	[COA_ModifiedBy_ID] [nvarchar](50) NULL,
	[COA_ModifiedBy_Date] [nvarchar](50) NULL,
	[Bank_Id] [int] NULL,
	[Branch_Name] [nvarchar](200) NULL,
	[Branch_Code] [nvarchar](100) NULL,
	[Account_Number] [nvarchar](100) NULL,
	[Branch_Address] [nvarchar](500) NULL,
	[Branch_Contact_No] [nvarchar](100) NULL,
	[IBAN] [nvarchar](100) NULL,
	[Bank_City_Id] [int] NULL,
	[Approved1_By] [nvarchar](60) NULL,
	[Approved1_Date] [datetime] NULL,
	[IsApproved_1] [bit] NULL,
	[Approved2_By] [nvarchar](60) NULL,
	[Approved2_Date] [datetime] NULL,
	[IsApproved_2] [bit] NULL,
	[Approved3_By] [nvarchar](60) NULL,
	[Approved3_Date] [datetime] NULL,
	[IsApproved_3] [bit] NULL,
	[Approved4_By] [nvarchar](60) NULL,
	[Approved4_Date] [datetime] NULL,
	[IsApproved_4] [bit] NULL,
	[Approved5_By] [nvarchar](60) NULL,
	[Approved5_Date] [datetime] NULL,
	[IsApproved_5] [bit] NULL,
	[Approved6_By] [nvarchar](60) NULL,
	[Approved6_Date] [datetime] NULL,
	[IsApproved_6] [bit] NULL,
	[IsSupplierApproved] [bit] NULL,
	[IsSupplierApprovedDate] [datetime] NULL,
	[Is_Last_Approval] [bit] NULL,
	[Last_Approved_Date] [datetime] NULL,
	[IsDraftMode] [bit] NULL,
	[IsSafeMode] [bit] NULL,
	[Version] [int] NULL,
	--Audit Fields
	[Created_By] [nvarchar](60),
	[Created_Date] [datetime]  NULL,
	[Modified_By] [nvarchar](60),
	[Modified_Date] [datetime]  NULL,

 CONSTRAINT [supplier_request_master_PRIMARY] PRIMARY KEY NONCLUSTERED 
(
	[Supplier_Request_Master_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO