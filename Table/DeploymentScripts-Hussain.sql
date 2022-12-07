------1-12-22 - Finance Logs Scripts

ALter table SETUP_MONTHLY_CLOSING_MASTER
Add IsPosted bit
-- adding values for sidebar
insert into SECURITY_FORMS (Form_ID,Form_Name,Description,Module_ID,Created_By_ID,Created_Date,IsActive)
values
((select max(Form_ID)+1 from SECURITY_FORMS),'Fx Finance Logs Report','Fx Finance Logs Report',1,'azhar.ayoub',GETDATE(),1)
insert into SECURITY_MODULES_DETAIL (Form_ID,Module_ID)
values((select Form_ID from SECURITY_FORMS where Form_Name='Fx Finance Logs Report'),1)
-- setting the limit for paging
insert into SETUP_PAGING_MASTER (Form_Id,Page_Size)
values((select Form_ID from SECURITY_FORMS where Form_Name='Fx Finance Logs Report'),25)

insert into SECURITY_FORMS (Form_ID,Form_Name,Description,Module_ID,Created_By_ID,Created_Date,IsActive)
values
((select max(Form_ID)+1 from SECURITY_FORMS),'Post Fx Finance','Post Fx Finance',1,'azhar.ayoub',GETDATE(),1)
insert into SECURITY_MODULES_DETAIL (Form_ID,Module_ID)
values((select Form_ID from SECURITY_FORMS where Form_Name='Post Fx Finance'),1)
-- setting the limit for paging
insert into SETUP_PAGING_MASTER (Form_Id,Page_Size)
values((select Form_ID from SECURITY_FORMS where Form_Name='Post Fx Finance'),25)

------20-10-22 - Supplier scripts

--alter table SETUP_TAX_VENDOR_TYPE 
--add Active int
--update SETUP_TAX_VENDOR_TYPE set Vendor_Type_Name='Sole Proprietor',Active=1 where Vendor_Type_Name='Sole proprietor ship'
--update SETUP_TAX_VENDOR_TYPE set Active=1 where Vendor_Type_Name='Private Limited Company'
--insert into SETUP_TAX_VENDOR_TYPE (Vendor_Type_Name,Active)
--values 
--('AOP',1),
--('Public Limited Company',1)
--insert into STATES (Country_Id,State_Name,Created_By,Created_Date,Is_Active)
--values 
--(1,'Gilgit-Baltistan','azhar.ayoub',getdate(),1),
--(1,'Islamabad Capital Territory','azhar.ayoub',getdate(),1)

--insert into [Setup_Supplier_Financial_Status](Financial_Status_Name,Show_For_NTN,Show_For_STRN,Is_Active,Created_By,Created_Date,Modified_By,Modified_Date)
--values
--('Active',1,1,1,1,GETDATE(),1,GETDATE()),
--('Non Active',1,1,1,1,GETDATE(),1,GETDATE())

--alter table [setup_supplier_master]
--add SupplierOverGroupID int
--alter table [Supplier_Request_Master]
--add SupplierOverGroupID int
--alter table [setup_supplier_master]
--add NTN_Status int
--alter table [setup_supplier_master]
--add STN_Status int
--alter table [Supplier_Request_Master]
--add NTN_Status int
--alter table [Supplier_Request_Master]
--add STN_Status int

--insert into SECURITY_FORMS (form_ID,Form_Name,Description,Module_ID,Created_By_ID,Created_Date,IsActive)
--values(403,'Supplier Request Report','Supplier Request Report',1,'azhar.ayoub',getdate(),1)
--insert into SECURITY_MODULES_DETAIL (Form_ID,Module_ID)
--values(403,1)

-----------------------------------------------
----inserting the record for supplier new table
----------------------------------------------
-- INSERT INTO [Supplier_Request_Master] 
--							(
--							[Supplier_ID],
--							[Transaction_Id],
--							[Supplier_Name],
--							[Contact_Person],
--							[Backup_Contact],
--							[Address1],
--							[Address2],
--							[Address3],
--							[Phone_No],
--							[Fax_No],
--							[Mobile_No],
--							[Email],
--							[Sales_Tax_No],
--							[NTR_No],
--							[Make_ID],
--							[Make_Date],
--							[Supplier_Type],
--							[City_ID],
--							[CNIC_No],
--							[Tax_Exempt],
--							[Tax_Exempt_Certificate_No],
--							[Tax_Exempt_Expiry_Date],
--							[URL],
--							--[COA_ID],
--							[Postal_Code],
--							[Designation],
--							[IsActive],
--							[COA_ID],
--							[User_ID],
--							Registration_Status_ID,
--							Vendor_Category_ID,
--							Vendor_Type_ID,
--							Supplier_logo,
--							Validity_Date,
--							Credit_Term_ID,
--							Business_Nature_ID,
--							Country_Code,
--							Country_Id,
--							State_Id,
--							Jaggaer_Code,
--							Secondary_Email,
--							Bank_Id,
--							Branch_Name,
--							Branch_Code,
--							Account_Number,
--							Branch_Address,
--							Branch_Contact_No,
--							Bank_City_Id,
--							IBAN,
--							IsSafeMode,
--							Is_Last_Approval,
--							IsSupplierApproved,
--							Version,
--							IsDraftMode

--							,[Created_By]
--							,[Created_Date]
--							,[Modified_By]
--							,[Modified_Date]

--							,SupplierOverGroupID
	 
--							) 
 
--				select 
--				[Supplier_ID],
--							[Transaction_Id],
--							[Supplier_Name],
--							[Contact_Person],
--							[Backup_Contact],
--							[Address1],
--							[Address2],
--							[Address3],
--							[Phone_No],
--							[Fax_No],
--							[Mobile_No],
--							[Email],
--							[Sales_Tax_No],
--							[NTR_No],
--							[Make_ID],
--							[Make_Date],
--							[Supplier_Type],
--							[City_ID],
--							[CNIC_No],
--							[Tax_Exempt],
--							[Tax_Exempt_Certificate_No],
--							[Tax_Exempt_Expiry_Date],
--							[URL],
--							--[COA_ID],
--							[Postal_Code],
--							[Designation],
--							[IsActive],
--							[COA_ID],
--							[User_ID],
--							Registration_Status_ID,
--							Vendor_Category_ID,
--							Vendor_Type_ID,
--							Supplier_logo,
--							Validity_Date,
--							Credit_Term_ID,
--							Business_Nature_ID,
--							Country_Code,
--							Country_Id,
--							State_Id,
--							Jaggaer_Code,
--							Secondary_Email,
--							Bank_Id,
--							Branch_Name,
--							Branch_Code,
--							Account_Number,
--							Branch_Address,
--							Branch_Contact_No,
--							Bank_City_Id,
--							IBAN,
--							IsSafeMode,
--							Is_Last_Approval,
--							IsSupplierApproved,
--							Versioning,
--							IsDraftMode

							
--							,1
--							,getdate()
--							,1
--							,getdate()

--							,SupplierOverGroupID

--							from setup_supplier_master
							 
--INSERT INTO Supplier_Request_Detail  (
--						Supplier_Request_Master_ID
--					    , Supplier_ID
--						,[User_ID]
--					   )
--					   select 
--					   (select top 1 Supplier_Request_Master_ID from Supplier_Request_Master where Supplier_ID=a.Supplier_ID)
--					   , Supplier_ID
--						,[User_ID]
--					   from setup_supplier_detail a

--INSERT INTO SUPPLIER_REQUEST_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL 
--								(
--								Supplier_Request_Master_ID
--								,	Supplier_ID
--								,	Address
--								,	Phone
--								,	City
--								,	Province_ID
--								,	FED_Percentage
--								,	Sales_Tax_No
--								,	Created_By_ID
--								,	Created_Date
--								,	Is_Active
--								)

--									SELECT 
--									(select top 1 Supplier_Request_Master_ID from Supplier_Request_Master where Supplier_ID=b.Supplier_ID)
--								,	Supplier_ID
--								,	Address
--								,	Phone
--								,	City
--								,	Province_ID
--								,	FED_Percentage
--								,	Sales_Tax_No
--								,	Created_By_ID
--								,	Created_Date
--								,	Is_Active
							  
--									FROM SUPPLIER_PROVINCIAL_DELIVERY_LOCATIONS_DETAIL b

--INSERT INTO SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING
--								(
--								Supplier_Request_Master_ID
--								,	Supplier_ID
--								,	Distributor_ID
--								,	Is_Active

--								)
--								select 
--								(select top 1 Supplier_Request_Master_ID from Supplier_Request_Master where Supplier_ID=c.Supplier_ID)
--								,	Supplier_ID
--								,	Distributor_ID
--								,	Is_Active
--								from SUPPLIER_DISTRIBUTOR_MAPPING c

--INSERT INTO SUP_SUPPLIER_REQUEST_ATTACHMENTS 
--								(
--								Supplier_Request_Master_ID
--								,	Supplier_Id
--								,	Supplier_Attachment_Type_Id
--								,	Attachment
--								,	Attachment_Ref_No

--								)
--								select 
--								(select top 1 Supplier_Request_Master_ID from Supplier_Request_Master where Supplier_ID=d.Supplier_ID)
--								,	Supplier_Id
--								,	Supplier_Attachment_Type_Id
--								,	Attachment
--								,	Attachment_Ref_No
--								from SUP_SUPPLIER_ATTACHMENTS d

--INSERT INTO [dbo].[PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST]
--           ([User_ID]
--           ,[Transaction_ID]
--           ,[Supplier_Request_Master_ID]
--           ,[Form_ID]
--           ,[ActivityType_ID]
--           ,[Activity_Date]
--           ,[Sent_To]
--           ,[Send_Date]
--           ,[Sent_Comments]
--           ,[Reason_ID]
--           ,[Sent_To_Type])
--     select
--            [User_ID]
--           ,[Transaction_ID]
--           ,(select top 1 Supplier_Request_Master_ID from Supplier_Request_Master where Supplier_ID=CONVERT(int,e.Transaction_ID))
--           ,[Form_ID]
--           ,[ActivityType_ID]
--           ,[Activity_Date]
--           ,[Sent_To]
--           ,[Send_Date]
--           ,[Sent_Comments]
--           ,[Reason_ID]
--           ,[Sent_To_Type]
--		   from [PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP] e
----------------------------------------------------
---- ending up the supplier new table data insertion
----------------------------------------------------

--alter table [setup_supplier_master]
--add Supplier_Request_Master_ID int

--update setup_supplier_master set Supplier_Request_Master_ID= (select top 1 Supplier_Request_Master_ID from Supplier_Request_Master where Supplier_Request_Master.Supplier_ID=setup_supplier_master.Supplier_ID)

--alter table [setup_supplier_master]
--add Property_ID int
--alter table [setup_supplier_master]
--add Company_ID int

--alter table [Supplier_Request_Master]
--add Property_ID int
--alter table [Supplier_Request_Master]
--add Company_ID int



--update setup_supplier_master set Property_ID=1,Company_ID=1
--update Supplier_Request_Master set Property_ID=1,Company_ID=1

--insert into SETUP_ACTIVITY_TYPE(ActivityType_Name,Created_By,Created_Date,Is_Active)
--values('Save As Draft','HA',getdate(),1)

--alter table [SUP_SUPPLIER_APPROVALWORKFLOW]
--add Company_ID int

--update  SUP_SUPPLIER_APPROVALWORKFLOW set Company_ID=1

---- adding the new columns in the dependent tables (MC,PO,PRecp etc)
----PO
--alter table [PURCHASE_ORDER_SUPPLIER_DETAILS]
--add SupplierOverGroupID int
--alter table [PURCHASE_ORDER_SUPPLIER_DETAILS]
--add NTN_Status int
--alter table [PURCHASE_ORDER_SUPPLIER_DETAILS]
--add STN_Status int
--alter table [PURCHASE_ORDER_SUPPLIER_DETAILS]
--add Property_ID int
--alter table [PURCHASE_ORDER_SUPPLIER_DETAILS]
--add Company_ID int
---- IM (Purchase Return)
--alter table [ISSUE_MASTER_SUPPLIER_DETAILS]
--add SupplierOverGroupID int
--alter table [ISSUE_MASTER_SUPPLIER_DETAILS]
--add NTN_Status int
--alter table [ISSUE_MASTER_SUPPLIER_DETAILS]
--add STN_Status int
--alter table [ISSUE_MASTER_SUPPLIER_DETAILS]
--add Property_ID int
--alter table [ISSUE_MASTER_SUPPLIER_DETAILS]
--add Company_ID int
----MC
--alter table [BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS]
--add SupplierOverGroupID int
--alter table [BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS]
--add NTN_Status int
--alter table [BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS]
--add STN_Status int
--alter table [BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS]
--add Property_ID int
--alter table [BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS]
--add Company_ID int
----RM
--alter table [RECEIPT_MASTER_SUPPLIER_DETAILS]
--add SupplierOverGroupID int
--alter table [RECEIPT_MASTER_SUPPLIER_DETAILS]
--add NTN_Status int
--alter table [RECEIPT_MASTER_SUPPLIER_DETAILS]
--add STN_Status int
--alter table [RECEIPT_MASTER_SUPPLIER_DETAILS]
--add Property_ID int
--alter table [RECEIPT_MASTER_SUPPLIER_DETAILS]
--add Company_ID int
----Payment Advice
--alter table [SALES_TAX_INVOICE_SUPPLIER_DETAILS]
--add SupplierOverGroupID int
--alter table [SALES_TAX_INVOICE_SUPPLIER_DETAILS]
--add NTN_Status int
--alter table [SALES_TAX_INVOICE_SUPPLIER_DETAILS]
--add STN_Status int
--alter table [SALES_TAX_INVOICE_SUPPLIER_DETAILS]
--add Property_ID int
--alter table [SALES_TAX_INVOICE_SUPPLIER_DETAILS]
--add Company_ID int
----19-09-22

--update BLANKET_PURCHASE_ORDER_PAYMENT_TERMS set Payment_Code='ADV',Payment_Terms='ADV IN PO' where Payment_Code='PIA'

----08-09-22

--ALTER TABLE [PURCHASE_ORDER_MASTER_HISTORY]
--ADD CER_Type_Id int;

----22-08-22

--ALTER TABLE PURCHASE_ORDER_MASTER
--ADD  Payment_Terms_Description nvarchar(500);

----17-08-22

--ALTER TABLE ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
--ADD  AR_Routing int;

--ALTER TABLE ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
--ADD  PA_Routing int;

--update ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS 
--set AR_Routing=1 where Reason_ID not in (5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21,27,24,30,25,26,29,28)
--update ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS 
--set AR_Routing=0 where Reason_ID in (5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21,27,24,30,25,26,29,28)

--update ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS 
--set PA_Routing=1 where Reason_ID not in (4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22,3,27,24,30,25,26,23,29,28)
--update ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS 
--set PA_Routing=0 where Reason_ID in (4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22,3,27,24,30,25,26,23,29,28)

----12-08-22

--ALTER TABLE [ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER]
--ADD CER_Type_Id int;

--ALTER TABLE PURCHASE_ORDER_MASTER
--ADD CER_Type_Id int;

--ALTER TABLE [ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER_HISTORY]
--ADD CER_Type_Id int;
