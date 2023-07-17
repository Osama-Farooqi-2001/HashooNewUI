IF OBJECTPROPERTY(object_id('SP_RECEIPT_MASTER_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_RECEIPT_MASTER_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_RECEIPT_MASTER_INSERT] 
(
	 
	@Receipt_Date           DATETIME = NULL,
	@DocumentTR_ID          varchar(50),
	@Branch_ID              int = null,
	@User_ID                int = null,
	@Warehouse_ID           int  = null,
	@Origin_Type            Varchar(10),
	@Origin_ID              int,
	@Source_Ref_No          Nvarchar(10), 
	@DeliveryChallanNo		varchar(50),
	@InvoiceNo				varchar(50),
	@InvoiceDate			datetime= NULL,
	@POTransaction_ID       Nvarchar(Max),
	@Rec_Qty                Nvarchar(Max),
	@Item_IDs               Nvarchar(Max),
	@Item_Descriptions      Nvarchar(Max),
	@Item_SerialNo          Nvarchar(Max),
	@Direct_Department_ID   int = 0,
	@p_RECEIPT_DETAIL RECEIPT_DETAIL READONLY,
	@p_RECEIPT_ATTACHMENT_DETAIL RECEIPT_ATTACHMENT_DETAIL READONLY
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)
			,       @TransactionID as Nvarchar(Max)
			,       @FiscalYear as varchar(10)
			,		@Prefix as varchar(5) 
			,       @Attachment   Nvarchar(Max)
			,		@Count INT
			,		@Index INT,@Validation int,@ERROR Nvarchar(Max),@StartDate Datetime,@Enddate datetime

			DECLARE @Purchase_order_ID Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iPO_ID    Nvarchar(250)
					 
				)

			DECLARE @Receipt_Detail Table
				(
						 iSNo      int					
					 
				)

			DECLARE @Receipt_Quantity Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iQuantity          money
					 
				)
			DECLARE @Item_ID Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iItem_ID           nvarchar(Max)
					 
				)

			DECLARE @Descriptions Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iDescription       nvarchar(Max)
					 
				)
			DECLARE @SerialNo Table
				(
						 iSNo               int IDENTITY(1,1)
					,    Item_Serial_No       nvarchar(Max)
					 
				)

				 
				BEGIN
			         INSERT INTO @SerialNo
                         (
                            Item_Serial_No
						 
                         )
                        SELECT string
                            FROM Value_Split(@Item_SerialNo, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)    

			     END

				BEGIN

			         INSERT INTO @Descriptions
                         (
                            iDescription
						 
                         )
                        SELECT string
                            FROM Value_Split(@Item_Descriptions, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)    

			     END

				BEGIN

			         INSERT INTO @Purchase_Order_ID
                         (
                            iPO_ID
						 
                         )
						 SELECT Purchase_Order_ID 
						 FROM PURCHASE_ORDER_MASTER 
						 WHERE Transaction_ID IN ( 
													SELECT 
													PO_Transaction_ID 
													FROM @p_RECEIPT_DETAIL 
													WHERE (iReceived_Qty <> 0)													
												  ) 
                        --SELECT string
                        --    FROM Value_Split(@POTransaction_ID, ',')
                        --WHERE LEN (STRING) > 0
                        --    OPTION (MAXRECURSION 0)    

			     END

				 BEGIN
			         INSERT INTO @Receipt_Quantity
                         (
                            iQuantity
						 
                         )
                        SELECT string
                            FROM Value_Split(@Rec_Qty, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)  
			     END

				  BEGIN
			         INSERT INTO @Item_ID
                         (
                            iItem_ID
						 
                         )
                        SELECT distinct string
                            FROM Value_Split(@Item_IDs, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0) 
			     END
             
			 
			  select @StartDate= Start_Date,@endDate = End_Date
			 from SETUP_FINANCIAL_YEAR_MASTER
			 where @Receipt_Date between Start_Date AND End_Date

		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
				   /* getting 0809 into fiscalyear */
				  SELECT  @FiscalYear= RIGHT(YEAR(MAX(Start_Date)), 2) + RIGHT(YEAR(MAX(End_Date)), 2) 
				  FROM SETUP_FINANCIAL_YEAR_MASTER
				  WHERE 1=1
				  AND CONVERT(DATE,@Receipt_Date) BETWEEN CONVERT(DATE,Start_Date) AND CONVERT(DATE,End_Date)
				  AND IsActive = 1

				   IF EXISTS (select 1
							from SETUP_MONTHLY_CLOSING_MASTER 
							where  Month_Closed= 1 
							and Property_id = @Branch_ID
							AND Convert(Date,@Receipt_Date) between Convert(Date,@StartDate) and Convert(Date,Closing_month))
							BEGIN
							SET @ERROR='Error: Please note month of the Receipt Date has been closed, please enter valid Receipt Date !'
							RAISERROR (@ERROR,16,1)
							END
				   
							 
				 SELECT @Prefix = Prefix FROM [ERPMembership].[dbo].[MEMBERSHIP_COMPANIES]
				 WHERE 1=1
				 AND CompanyID = (SELECT Company_ID FROM SETUP_BRANCH_MASTER
								 WHERE 1=1
								 AND Branch_ID = @Branch_ID)
				 
				 
				 SELECT @TransactionID = (@Prefix+'RN'+@FiscalYear + SUBSTRING(CONVERT(VARCHAR,10000001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,13)) END)),3,10)) 
				 From RECEIPT_MASTER where SUBSTRING(Transaction_ID, 6 ,4) =@FiscalYear

				BEGIN 
					INSERT INTO [RECEIPT_MASTER]
					(
							[Transaction_ID],
							[Receipt_Date],
							[DocumentTR_ID],
							[Branch_ID],
							[Make_Date],
							[Make_ID],
							[Warehouse_ID],
							[Origin_Type],
							[Is_Active],
							[Origin_ID],
							[Source_Ref_No],
							[DeliveryChallanNo],
							[InvoiceNo],
							[InvoiceDate],
							Posted_In_GL,
							Posting_By,
							Posting_Date,
							Direct_Department_ID
					)
					VALUES
					(
						@TransactionID,
						@Receipt_Date,
						@DocumentTR_ID,
						@Branch_ID,
						GetDate(),
						@User_ID,
						@Warehouse_ID,
						@Origin_Type,
						1,
						@Origin_ID,
						@Source_Ref_No 	,
						@DeliveryChallanNo	,
						@InvoiceNo,
						 @InvoiceDate
						,0,null,null
						,@Direct_Department_ID
										 
					)
				    
					Set @IdentityID = SCOPE_IDENTITY()

					SELECT @Attachment = Attachment 
					FROM @p_RECEIPT_ATTACHMENT_DETAIL
				END
				 BEGIN
							BEGIN

							 INSERT INTO RECEIPT_DETAIL
							 (
									Receipt_Master_ID
								 ,	Item_ID
								 ,	Description
								 ,	Serial_No
								 ,	Quantity
								 ,	Item_Nature_ID
								 ,	Type
								 ,	Status
								 ,	TAX_Rate
								 ,	FED_Rate
								 ,	Unit_Price
								 ,	Handling_Charges
								 ,	Total_Value
								 ,	POBalanceQty
								 ,	Manufacturing_Date
								 ,	Expiry_Date
								 ,	Warranty_Period
								 ,	Tolerance_Quantity
								 ,  Remarks
								 ,	Measurement_Type
								 ,  [PO_item_Detail_ID]
								 ,  [Source_Transaction_ID]
								 ,  [GstTax]
							 )
				 

								 SELECT
									@IdentityID
								,	rd.Item_ID
								,	rd.Description
								,	rd.SerialNo
								,	rd.iReceived_Qty
								,	1
								,	''
								,	'O'
								,	0
								,	0
								,	rd.Unit_Price
								,	0
								,	rd.Total_Value
								,	rd.POBalanceQty - rd.iReceived_Qty
								,	Convert(datetime, rd.Manufacturing_Date)
								,	Convert(datetime, rd.Expiry_Date)
								,	rd.Warranty_Period
								,	rd.Tolerance_Quantity						 
								,	rd.Remarks
								,	rd.Measurement_Type
								,   PO_item_Detail_ID
								,   [PO_Transaction_ID]
								,   rd.GstTax
									FROM @p_RECEIPT_DETAIL rd
									WHERE (rd.SerialNo <> '')
									AND rd.IsSerialized = 'Yes'		
							END

							BEGIN

							 INSERT INTO RECEIPT_DETAIL
							 (
									Receipt_Master_ID
								 ,	Item_ID
								 ,	Description
								 ,	Serial_No
								 ,	Quantity
								 ,	Item_Nature_ID
								 ,	Type
								 ,	Status
								 ,	TAX_Rate
								 ,	FED_Rate
								 ,	Unit_Price
								 ,	Handling_Charges
								 ,	Total_Value
								 ,	POBalanceQty
								 ,	Manufacturing_Date
								 ,	Expiry_Date
								 ,	Warranty_Period
								 ,	Tolerance_Quantity
								 ,	Rejected_Qty
								 ,	Remarks
								 ,	Measurement_Type
								 ,  [PO_item_Detail_ID]
								 ,  [Source_Transaction_ID]
								 , [GstTax]
							 )
				 

								 SELECT
									@IdentityID
								,	rd.Item_ID
								,	rd.Description
								,	rd.SerialNo
								,	rd.iReceived_Qty
								,	1
								,	''
								,	'O'
								,	0
								,	0
								,	rd.Unit_Price
								,	0
								,	rd.Total_Value
								,	rd.POBalanceQty - rd.iReceived_Qty
								,	Convert(datetime, rd.Manufacturing_Date)
								,	Convert(datetime, rd.Expiry_Date)
								,	rd.Warranty_Period
								,	rd.Tolerance_Quantity
								,	rd.Rejected_Qty
								
								,	rd.Remarks
								,	rd.Measurement_Type
								,   PO_item_Detail_ID
								,   [PO_Transaction_ID]
								,   rd.GstTax
								
									FROM @p_RECEIPT_DETAIL rd
									WHERE (rd.iReceived_Qty <> 0)
									AND rd.IsSerialized = 'No'		
							END					
			 
							 BEGIN
							 INSERT INTO RECEIPT_SOURCE_DETAIL
							 (
									Receipt_Master_ID
								,	PO_ID
							 )
							 SELECT @IdentityID,iPO_ID
							 FROM @Purchase_order_ID

							 END

			 IF @Attachment IS NOT NULL
				BEGIN
							INSERT INTO RECEIPT_ATTACHMENT_DETAIL
							(
							Receipt_Master_ID
							,AMR_Attachment_Type_ID
							,Attachment
							,Attachment_Ref_No
							)

							SELECT @IdentityID
							,      AMR_Attachment_Type_ID
							,      @TransactionID + '-' + Attachment
							,      Attachment_Ref_No
							FROM @p_RECEIPT_ATTACHMENT_DETAIL

				END

				BEGIN

						INSERT INTO RECEIPT_MASTER_SUPPLIER_DETAILS
						(
								 [RECEIPT_MASTER_ID]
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
									@IdentityID
								,	ssm.[Supplier_ID]
								,	ssm.[Transaction_Id]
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
								,	bpm.[Make_ID]
								,	bpm.[Make_Date]
								,	bpm.[Edit_By]
								,	bpm.[Edit_Date]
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
								,	ssm.[Validity_Date]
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
								,	ssm.[Approved1_By]
								,	ssm.[Approved1_Date]
								,	[IsApproved_1]
								,	ssm.[Approved2_By]
								,	ssm.[Approved2_Date]
								,	[IsApproved_2]
								,	ssm.[Approved3_By]
								,	ssm.[Approved3_Date]
								,	[IsApproved_3]
								,	ssm.[Approved4_By]
								,	ssm.[Approved4_Date]
								,	[IsApproved_4]
								,	[Approved5_By]
								,	ssm.[Approved5_Date]
								,	[IsApproved_5]
								,	[Approved6_By]
								,	[Approved6_Date]
								,	[IsApproved_6]
								,	ssm.[Is_Last_Approval]
								,	ssm.[Last_Approved_Date]
								,	ssm.[IsDraftMode]
								,	[IsSafeMode]
								,	[Versioning]
								 ,[SupplierOverGroupID]
								  ,[NTN_Status]
								  ,[STN_Status]
								  ,[Property_ID]
								  ,[Company_ID]
	

								FROM setup_supplier_master ssm
								INNER JOIN RECEIPT_MASTER bpm on bpm.Origin_ID = ssm.Supplier_ID  AND BPM.Origin_Type = 'S'
								WHERE 1=1
								AND ssm.IsActive = 1
								AND bpm.Is_Active = 1
								AND BPM.Receipt_Master_ID = @IdentityID

				END

				select @Validation =  count(*) from RECEIPT_DETAIL
				where Receipt_Master_ID= @IdentityID

				if @Validation = 0
				BEGIN
				SET @ERROR='Error: The Items are missing in receipt note please try again. !'
					RAISERROR (@ERROR,16,1)
					
				END
			COMMIT TRANSACTION

					SELECT @IdentityID
						
			 
			END	
				END
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1

 