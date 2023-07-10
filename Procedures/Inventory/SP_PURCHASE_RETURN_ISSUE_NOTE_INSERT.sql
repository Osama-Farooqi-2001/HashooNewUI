IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_RETURN_ISSUE_NOTE_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_RETURN_ISSUE_NOTE_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

ZA = Zuhair Ali
AA = Azhar Ayoub
 

<ChangeLog>

Change No:		Date:				Author:			Description:                          
_________		___________			_______			__________________________
  001			14-06-2020			  ZA				Created.

</ChangeLog>

********************************************************************************
*/
 
CREATE PROCEDURE [dbo].[SP_PURCHASE_RETURN_ISSUE_NOTE_INSERT] 
(
	 
	 @Issue_Date 		[datetime],
	 @Document_ID		[bigint] = NULL, 
	 @Make_ID			[nvarchar](20),
	 @Issue_ID			[bigint], 
	 @Warehouse_ID 		[bigint],  
     @Item_ID			[nvarchar](50), 
     @Quantity			money, 
     @UnitPrice         [Money],
	 @TransactionID     varchar(100) = null,
	 @Expenditure_Type_ID  int,
	 @ReceiptID         vARCHAR(100),
	 @Receipt_Item_ID	INT,
	 @OutPut   varchar(100) OUTPUT
	 
)
AS 
SET NOCOUNT ON
DECLARE @DocumentTRID as varchar(20) = NULL,
		@GenerateTransactionID as varchar(20),
	    @FiscalYear as varchar(10),
        @Branch_ID int,
	    @Prefix as varchar(5),
	    @tState NVARCHAR(Max),
		@message      NVARCHAR(Max),
		@Employee_ID INT
	   , @IssueDate DATETIME
	   , @IssueID NVARCHAR(30)
	   , @DocumentTR_ID NVARCHAR(30)
	   , @DocumentID INT
	   , @ReceiptDate DATETIME

SELECT @Branch_ID =Branch_Id
FROM SETUP_EMPLOYEE_PERSONAL_MASTER
WHERE 1=1
AND User_ID = @Make_ID

SELECT @Employee_ID = Employee_ID
FROM SETUP_EMPLOYEE_PERSONAL_MASTER
WHERE 1=1
AND User_ID = @Make_ID

			SELECT  @FiscalYear=RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2) 
 
			FROM setup_financial_year_master
			WHERE 1=1
			AND CONVERT(DATE,@Issue_Date) BETWEEN CONVERT(DATE,Start_Date) AND CONVERT(DATE,End_Date)
			AND IsActive = 1

                   SELECT @GenerateTransactionID =('PSL'+'RS'+@FiscalYear+SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,13)) END)),3,10)) 
				   FROM ISSUE_MASTER 
				   WHERE 1=1
				   AND SUBSTRING(Transaction_ID, 6 ,4) = @FiscalYear
				   AND SUBSTRING(Transaction_ID, 1,5) = 'PSL'+'RS'			
				   
				   IF EXISTS(select 1 from ISSUE_DETAIL where Transaction_ID = @TransactionID and Item_ID = @Item_ID)
				   BEGIN
				     Set @message = 'The Item is already exists in issue detail.' -- Exit from SP
											    raiserror(@message ,16,1)
												return
				   END
				  
				    
 			 BEGIN TRY
				BEGIN
					BEGIN TRANSACTION

						IF EXISTS (SELECT 1 
						            FROM Issue_Master 
								   WHERE 1=1
								   AND Transaction_ID = @TransactionID )
									  BEGIN
										 BEGIN
											INSERT INTO [issue_detail] 
											   ( [Transaction_ID],
											   [Item_ID],
											   [Serial_No],
											   [Quantity],
											   [From_Site_ID],
											   [To_Site_ID],
											   [Item_Nature_ID],
											   [Status],
											   [Type],
											   [UnitPrice],
											   [Description],
											   [Receipt_Item_Detail_ID]
											   --[From_Serial_No], 
											   --[To_Serial_No]
										) 
 
									select @TransactionID,
									   RTRIM(LTRIM(@Item_ID)),
									   '',
									   @Quantity,
									   0,
									   0,
									   1,
									   'O',
									   '',
									  rd.Unit_Price,
									   '',
									   @Receipt_Item_ID
								from RECEIPT_MASTER rm
								inner join RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
								where Transaction_ID = @ReceiptID
								and rd.Item_ID= @Item_ID
									END
								END
ELSE
    BEGIN 
			  BEGIN
			    INSERT INTO [ISSUE_MASTER] 
						(
							 [DocumentTR_ID],
							 [Transaction_ID],
							 [Source_Ref_No],
							 [External_Ref_No1],
							 [Issue_Date],
							 [Document_ID],
							-- [Purpose_ID],
							 [PH_Link_Detail_ID],
							 [Make_Date],
							 [Make_ID],
							 [Issue_ID],
							 [Issue_Type],
							 [Warehouse_ID],							 
							 [External_Ref_No2],
							 [Sent_By],
							 [Sent_To],
							 [Sending_Reason],
							 [Is_Active],
							 [Job_Code],
							 [Projection_Code],
							 [Billing_Date],
							 [Section_ID],
							 [Branch_ID],
							 [From_Department_ID],
							 Expenditure_Type_ID,
							 Receipt_Transaction_ID
						) 
						VALUES 
						( 
							 NULL,
							 @GenerateTransactionID,
							 NULL,
							 NULL,
							 @Issue_Date,
							 @Document_ID,
							 
							 NULL,
							 Getdate(),
							 @Make_ID,
							 @Issue_ID,
							 'S',
							 @Warehouse_ID ,
							 NULL,
							 @Make_ID,
							 @Make_ID,
							 'Transfer issue note Qty',
							 1,
							 NULL,
							 NULL,
							 NULL, 
							 NULL,
							 @Branch_ID,
							 NULL,
							 @Expenditure_Type_ID,
							 @ReceiptID
						)

						SELECT @ReceiptID = Receipt_Transaction_ID, @DocumentID = Document_ID
						FROM ISSUE_MASTER
						WHERE 1=1
						AND Transaction_ID = @GenerateTransactionID

						SELECT @ReceiptDate = Receipt_Date
						FROM RECEIPT_MASTER 
						WHERE 1=1
						AND Transaction_ID = @ReceiptID

						IF @DocumentID = 7
						BEGIN

							SET @Issue_Date = @ReceiptDate
							SET @Issue_Date = DATEADD(MINUTE,2,@ReceiptDate)

						END

						UPDATE ISSUE_MASTER
						SET Issue_Date = @Issue_Date
						WHERE Transaction_ID = @GenerateTransactionID
			  END
			  BEGIN

		        INSERT INTO [ISSUE_DETAIL] 
						   ( [Transaction_ID],
						   [Item_ID],
						   [Serial_No],
						   [Quantity],
						   [From_Site_ID],
						   [To_Site_ID],
						   [Item_Nature_ID],
						   [Status],
						   [Type],
						   [UnitPrice],
						   [Description],
						   [Receipt_Item_Detail_ID]
					) 


					SELECT DISTINCT @GenerateTransactionID,
						   RTRIM(LTRIM(@Item_ID)),
						   '',
						   @Quantity,
						   0,
						   0,
						   1,
						   'O',
						   '',
						  rd.Unit_Price,
						   '',
						   @Receipt_Item_ID
					FROM RECEIPT_MASTER rm
					INNER JOIN RECEIPT_DETAIL rd on rm.Receipt_Master_ID = rd.Receipt_Master_ID
					WHERE Transaction_ID = @ReceiptID
					AND rd.Item_ID= @Item_ID
 
					 
		      END

			  BEGIN

					INSERT INTO ISSUE_MASTER_SUPPLIER_DETAILS
					(
						   [IN_Transaction_Id]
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

					select 
							@GenerateTransactionID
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
						  ,[Sales_Tax_No]
						  ,[NTR_No]
						  ,bpm.[Make_ID]
						  ,bpm.[Make_Date]
						  ,bpm.[Edit_By]
						  ,bpm.[Edit_Date]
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
					  ,[Property_ID]
					  ,[Company_ID]


						  FROM setup_supplier_master ssm
						  INNER JOIN ISSUE_MASTER bpm on bpm.Issue_ID = ssm.Supplier_ID AND bpm.Issue_Type = 'S' AND bpm.Document_ID = 7
						  WHERE 1=1
						  AND ssm.IsActive = 1
						  AND bpm.Is_Active = 1
						  AND BPM.Transaction_Id = @GenerateTransactionID

			  END

			  BEGIN
						INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IN
						(
							User_ID
						,	Transaction_ID
						,	Form_ID
						,	ActivityType_ID
						,	Activity_Date
						,	Sent_To
						,	Send_Date
						,	Sent_Comments
						,	Reason_ID
						,	Sent_To_Type

						)
						VALUES
						(
							@Make_ID
						,	@GenerateTransactionID
						,	161
						,	1
						,	GETDATE()
						,	@Employee_ID
						,	GETDATE()
						,	''
						,	21
						,	'E'
						)
			  END
    END
        IF @TransactionID = ''
		BEGIN
		  SET @OutPut = @GenerateTransactionID
		END
		ELSE
		BEGIN
		 SET @OutPut = @TransactionID
		END
		  
		 
		-- ISNULL(@TransactionID,@GenerateTransactionID)
 	Commit Transaction
	END	
		END TRY
BEGIN CATCH
		SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH

