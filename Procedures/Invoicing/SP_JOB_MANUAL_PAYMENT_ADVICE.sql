IF OBJECTPROPERTY(OBJECT_ID('SP_JOB_MANUAL_PAYMENT_ADVICE'), N'IsProcedure') = 1
DROP PROCEDURE SP_JOB_MANUAL_PAYMENT_ADVICE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for insert Payment Advice data.

MO = Muhammad Owais


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  002        10-07-2018       MO		Script Updated.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_JOB_MANUAL_PAYMENT_ADVICE] 
AS

DECLARE	@Receipt_Transaction_ID NVARCHAR(50)
DECLARE @PreParedbyID NVARCHAR(100) 
DECLARE @LoopCount int= 0,@LoopIndex int, @CountCheckAlreadyCreatedPA INT
Declare @From_Date varchar(20)='2023-01-01'
			-- Table for missing tables 
			DECLARE  @PendingPaymentAdvices TABLE
						(
							iSNo INT IDENTITY(1,1),
							Transaction_ID  NVARCHAR(50),
							PreParedbyID  NVARCHAR(50)
						)
			--Get pending payment advices
			INSERT INTO @PendingPaymentAdvices
			(
				Transaction_ID,PreParedbyID
			)
			select rm.Transaction_ID,ISNULL(rm.Approved2_By,'')
			from RECEIPT_MASTER rm full outer join SALES_TAX_INVOICE_SOURCE_DETAIL scd 
			ON scd.Receipt_ID = rm.Receipt_Master_ID
			where scd.Receipt_ID is null
			AND rm.DocumentTR_ID <> 'Store Return' 
			AND (CONVERT(DATE,rm.Receipt_Date) > CONVERT(DATE, @From_Date))
			AND rm.is_CLosed=1
			AND rm.Is_Active=1
			AND ISNULL(RM.Approved2_By,'') <> ''
			AND (rm.Checked_Date IS NOT NULL OR rm.Checked_Date <> '')

			--looping through transactionIds

			BEGIN -- LOOP BEGIN

						SELECT @LoopCount  = COUNT(iSNo) FROM @PendingPaymentAdvices
							   
							   SELECT @LoopIndex = 1
									 
									 IF @LoopCount > 0
									 
									 BEGIN -- COUNT 
										
										WHILE (@LoopIndex <= @LoopCount)

										 BEGIN --WHILE LOOP
										
											SELECT @Receipt_Transaction_ID = Transaction_ID, @PreParedbyID = PreParedbyID FROM @PendingPaymentAdvices WHERE 1=1 AND iSNo = @LoopIndex

											-- Custom code here
											BEGIN
											DECLARE @IdentityID BIGINT
											,		@SentTO INT
											,       @DepartmentID INT = (SELECT s.department_id from SETUP_EMPLOYEE_PERSONAL_MASTER m inner join SETUP_EMPLOYEE_COMPANY_MASTER s on m.employee_id = s.employee_id where user_id = @PreParedbyID)
											,       @tState NVARCHAR(Max)				
											,       @TransactionID NVARCHAR(Max)
											,		@Receipt_ID NVARCHAR(30) = (SELECT DISTINCT Receipt_Master_ID FROM RECEIPT_MASTER WHERE Transaction_ID IN (@Receipt_Transaction_ID))
											,       @FiscalYear VARCHAR(10)
											,		@Prefix VARCHAR(5)
											,		@Count INT
											,		@SourceCount INT
											,		@Receipt_Date DATETIME = (SELECT DISTINCT Receipt_Date FROM RECEIPT_MASTER WHERE Transaction_ID IN (@Receipt_Transaction_ID))
											,		@Credit_Days INT = (SELECT DISTINCT ISNULL(CreaditDays,0) FROM RECEIPT_MASTER RM INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = RM.Origin_ID AND RM.Origin_Type = 'S' LEFT JOIN SETUP_CREDIT_TERMS CT ON CT.CreditTermID = SSM.Credit_Term_ID WHERE RM.Transaction_ID IN (@Receipt_Transaction_ID))
											,		@Total_Sale_Amount DECIMAL(18,2) = (SELECT SUM(Quantity * Unit_Price) FROM RECEIPT_DETAIL WHERE Receipt_Master_ID = (SELECT Receipt_Master_ID FROM RECEIPT_MASTER WHERE Transaction_ID =  @Receipt_Transaction_ID) )
											,		@Prepared_By_ID NVARCHAR(50) = @PreParedbyID
											,		@Transaction_Date DATETIME = (SELECT Receipt_Date FROM RECEIPT_MASTER WHERE Transaction_ID = @Receipt_Transaction_ID)
											,		@Prepared_Date DATETIME = (SELECT Receipt_Date FROM RECEIPT_MASTER WHERE Transaction_ID = @Receipt_Transaction_ID)
											,		@Received_By_Employee_ID INT = (SELECT Make_ID FROM RECEIPT_MASTER WHERE Transaction_ID = @Receipt_Transaction_ID)
											,		@Property_ID INT = (SELECT Branch_ID FROM RECEIPT_MASTER WHERE Transaction_ID = @Receipt_Transaction_ID)
											,		@NTN_No NVARCHAR(50) = (SELECT NTR_No FROM setup_supplier_master WHERE Supplier_ID = (SELECT Origin_ID FROM RECEIPT_MASTER WHERE Transaction_ID = @Receipt_Transaction_ID))				
											,		@Supplier_ID INT = (SELECT Supplier_ID FROM setup_supplier_master WHERE Supplier_ID = (SELECT Origin_ID FROM RECEIPT_MASTER WHERE Transaction_ID = @Receipt_Transaction_ID))
											BEGIN TRY
											BEGIN
														BEGIN TRANSACTION

														DECLARE @RN_ID BIGINT = (SELECT Receipt_Master_ID FROM RECEIPT_MASTER
														WHERE 1 = 1
														AND Transaction_ID = @Receipt_Transaction_ID)

														SELECT @CountCheckAlreadyCreatedPA = COUNT(ISNULL(STISM.Sales_Tax_Invoice_ID,0))
														FROM SALES_TAX_INVOICE_SOURCE_DETAIL STISM
														INNER JOIN SALES_TAX_INVOICE_MASTER STIM ON STIM.Sales_Tax_Invoice_ID = STISM.Sales_Tax_Invoice_ID
														WHERE 1=1
														AND STISM.Receipt_ID = @RN_ID 
														AND STIM.Status_ID <> 3

														SELECT @SentTO =  s.Employee_ID
														FROM PAYMENT_ADVICE_WORKFLOW_SETUP f
														INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER sem on sem.F_Code = f.F_Code
														INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER s on s.Employee_ID = sem.Employee_ID and s.Branch_Id= @Property_ID
														WHERE 1=1
														AND Property_ID= @Property_ID
														AND Approval_Sequence = 1

														DECLARE  @RECEIPTItemDetail TABLE
														(
															Item_ID NVARCHAR(50)
														,	Quantity DECIMAL(18,2)
														,	Unit_Amount DECIMAL(18,2)
														,	GST_Percentage DECIMAL(18,2)
														,	Additional_Tax_Percentage DECIMAL(18,2)
														,	Receipt_Item_Detail_Id BIGINT
														)

														DECLARE @SALES_TAX_INVOICE_SOURCE_DETAIL TABLE
														(
															Source_Ref_ID	NVARCHAR(50)
														)
						
														SELECT  @FiscalYear=RIGHT(YEAR(Start_Date), 2) + RIGHT(YEAR(End_Date), 2) 
														FROM	SETUP_FINANCIAL_YEAR_MASTER
														WHERE	GETDATE() BETWEEN Start_Date AND End_Date

														SELECT @Prefix = Prefix FROM [ERPMembership].[dbo].[MEMBERSHIP_COMPANIES]
														WHERE 1=1
														AND CompanyID = (SELECT Company_ID FROM SETUP_BRANCH_MASTER
														WHERE 1=1
														AND Branch_ID = @Property_ID)

														INSERT INTO @RECEIPTItemDetail
														(
															Item_ID
														,	Quantity
														,	Unit_Amount
														,	GST_Percentage
														,	Additional_Tax_Percentage
														,	Receipt_Item_Detail_Id
														)
															SELECT 
															Item_ID
														,	Quantity
														,	Unit_Price
														,	GstTax
														,	0.00
														,	ID
															FROM RECEIPT_DETAIL
															WHERE Receipt_Master_ID = @Receipt_ID

														SELECT @Count = COUNT(*) FROM RECEIPT_DETAIL WHERE Receipt_Master_ID = @Receipt_ID

														IF @Count = 0
														BEGIN		
															RAISERROR('No Record Inserted, Receipt Detail is Empty',16,1)
														END

														INSERT INTO @SALES_TAX_INVOICE_SOURCE_DETAIL
														(
															Source_Ref_ID
														)
						
														SELECT string 
														FROM Value_Split((SELECT STRING_AGG(Transaction_ID,',') FROM PURCHASE_ORDER_MASTER WHERE Purchase_Order_ID IN ( SELECT PO_ID FROM RECEIPT_SOURCE_DETAIL WHERE Receipt_Master_ID = @Receipt_ID)), ',')
														WHERE LEN (STRING) > 0
														OPTION (MAXRECURSION 0)

														SELECT @SourceCount = COUNT(*) FROM @SALES_TAX_INVOICE_SOURCE_DETAIL

														IF @SourceCount = 0
														BEGIN		
															RAISERROR('No Record Inserted, Receipt Source Detail is Empty',16,1)
														END

														/* getting POF080900001 into TransactionID */
														SELECT @TransactionID =(@Prefix+'PA'+@FiscalYear+SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,13)) END)),3,10))  
														FROM Sales_Tax_Invoice_Master WHERE SUBSTRING(Transaction_ID, 6 ,4) =@FiscalYear
					IF @CountCheckAlreadyCreatedPA = 0
					BEGIN -- BEGIN OF IF COUNT ALREADY CREATED PA
														 BEGIN -- BEGIN OF SALES TAX INVOICE MASTER
																INSERT INTO [SALES_TAX_INVOICE_MASTER]
																(
																	[Transaction_ID],
																	[Transaction_Date],
																	[Customer_ID],
																	[Sales_Tax_No],
																	[NTN_No],
																	[Currency_ID],
																	[Comment],
																	[Status_ID],
																	[Total_Sale_Amount],
																	[Prepared_By_ID],
																	[Prepared_Date],
																	[Prepared_Comment],
																	[Payment_Due_Duration],
																	[Wth_Holding_Tax],
																	CRC_No,
																	Ordered_For_Employee_ID,
																	Delivery_Date,
																	Received_By_Employee_ID,
																	STax_Wth_Hold,
																	Property_ID,
																	Payment_Due_Date,
																	Department_ID,
																	GeneratedAutoJob,
																	ExecutionDate
																)
																VALUES
																(
																	@TransactionID,
																	@Transaction_Date,
																	@Supplier_ID,
																	'',
																	@NTN_No,
																	1,
																	'',
																	1,
																	@Total_Sale_Amount,
																	@Prepared_By_ID,
																	@Prepared_Date,
																	'',
																	0,
																	0.00,
																	'',
																	0,
																	@Prepared_Date,
																	@Received_By_Employee_ID,
																	0.00,
																	@Property_ID,
																	(@Receipt_Date + @Credit_Days),
																	@DepartmentID,
																	1,
																	GETDATE()
																)

																SET @IdentityID = @@identity
														 END -- END OF SALES TAX INVOICE MASTER

														 BEGIN -- BEGIN OF SALES TAX SOURCE DETAIL						
																INSERT INTO [SALES_TAX_INVOICE_SOURCE_DETAIL]
																(
																	[Sales_Tax_Invoice_ID],
																	[Source_Ref_ID],
																	[Receipt_ID]
																)
																	SELECT
																	DISTINCT 
																	@IdentityID,
																	Source_Ref_ID,
																	@Receipt_ID
																	FROM @SALES_TAX_INVOICE_SOURCE_DETAIL
														 END -- END OF SALES TAX SOURCE DETAIL

														 BEGIN -- BEGIN OF SALES TAX ITEM DETAIL
																INSERT INTO [SALES_TAX_INVOICE_ITEM_DETAIL]
																(
																	[Sales_Tax_Invoice_ID],
																	[Item_ID],
																	[Description],
																	[Quantity],
																	[Unit_Amount] ,
																	[GST_Percentage] , 
																	[Additional_Tax_Percentage],
																	[Serial_No],
																	[Receipt_Item_Detail_Id]
    
																)

																SELECT 
																@IdentityID
															,	Item_ID
															,	''
															,	Quantity
															,	Unit_Price
															,	GstTax
															,	0.00
															,	Serial_No
															,	ID
																FROM RECEIPT_DETAIL
																WHERE Receipt_Master_ID = @Receipt_ID							
														 END -- EBD OF SALES TAX ITEM DETAIL

														 BEGIN-- BEGIN OF SALES TAX INVOICE SUPPLIER DETAIL
																INSERT INTO SALES_TAX_INVOICE_SUPPLIER_DETAILS
																(
																		[Sales_Tax_Invoice_Id]
																	  ,	[Supplier_ID]
																	  ,	[Transaction_Id]
																	  ,	[Country_Id]
																	  ,	[State_Id]
																	  ,	[Jaggaer_Code]
																	  ,	[Country_Code]
																	  ,	[Supplier_Name]
																	  ,	[Contact_Person]
																	  ,	[Backup_Contact]
																	  ,	[Address1]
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

																select 
																		@IdentityID
																	  ,  ssm.[Supplier_ID]
																	  , ssm.[Transaction_Id]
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
																	  ,SSM.[Sales_Tax_No]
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
																	  , ssm.[Validity_Date]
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
																	  , ssm.[Approved1_By]
																	  ,ssm.[Approved1_Date]
																	  ,[IsApproved_1]
																	  , ssm.[Approved2_By]
																	  ,ssm.[Approved2_Date]
																	  ,[IsApproved_2]
																	  , ssm.[Approved3_By]
																	  ,ssm.[Approved3_Date]
																	  ,[IsApproved_3]
																	  , ssm.[Approved4_By]
																	  ,ssm.[Approved4_Date]
																	  ,[IsApproved_4]
																	  ,[Approved5_By]
																	  ,ssm.[Approved5_Date]
																	  ,[IsApproved_5]
																	  ,[Approved6_By]
																	  ,[Approved6_Date]
																	  ,[IsApproved_6]
																	  ,ssm.[Is_Last_Approval]
																	  , ssm.[Last_Approved_Date]
																	  ,ssm.[IsDraftMode]
																	  ,[IsSafeMode]
																	  ,[Versioning]
																	,[SupplierOverGroupID]
																	,[NTN_Status]
																	,[STN_Status]
																	,ssm.[Property_ID]
																	,[Company_ID]

																	  FROM setup_supplier_master ssm
																	  INNER JOIN SALES_TAX_INVOICE_MASTER bpm ON bpm.Customer_ID = ssm.Supplier_ID 
																	  WHERE 1=1
																	  AND ssm.IsActive = 1
																	  AND bpm.Status_ID = 1
																	  AND bpm.Sales_Tax_Invoice_ID = @IdentityID
														 END-- END OF SALES TAX INVOICE SUPPLIER DETAIL

														 BEGIN-- BEGIN OF SALES TAX PROCUREMENT SYSTEM ACTIVITY
															INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PA
															(
																User_ID,
																Transaction_ID,
																Form_ID,
																ActivityType_ID,
																Activity_Date,
																Sent_To,
																Send_Date,
																Reason_ID,
																Sent_To_Type
															)
															VALUES
															(
																@Prepared_By_ID,
																@IdentityID,
																116,
																1,
																@Receipt_Date,
																@SentTO,
																@Receipt_Date,
																1,
																'E'
															)
														 END-- END OF SALES TAX PROCUREMENT SYSTEM ACTIVITY
					END-- END OF IF COUNT ALREADY CREATED PA
												 COMMIT TRANSACTION
												SELECT @IdentityID 
												END	
											END TRY
											BEGIN CATCH
											SET @tState = ERROR_MESSAGE()
											SELECT @tState		
											ROLLBACK TRANSACTION
											END CATCH
											END
											-- End Custom code

											SET @LoopIndex = @LoopIndex + 1

										 END --WHILE LOOP

									 END --COUNT
									 
			END -- LOOP END