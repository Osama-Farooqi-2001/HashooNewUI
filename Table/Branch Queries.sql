DECLARE @Form_ID INT

SELECT @Form_ID = MAX(Form_ID) FROM SECURITY_FORMS

INSERT INTO [dbo].[SECURITY_FORMS]
           (
			
			[Form_ID]
           ,[Form_Name]
           ,[Description]
           ,[Module_ID]
           ,[Include_Prepared_By]
           ,[Include_Checked_By]
           ,[Include_Approved_By]
           ,[Include_Recieved_By]
           ,[Created_By_ID]
           ,[Created_Date]
           ,[Modified_By_ID]
           ,[Modified_Date]
           ,[IsActive]
		   
		   )
     VALUES
           (
				@Form_ID + 1
           ,	'Setup Gate Pass Workflow'
           ,	'Setup Gate Pass Workflow'
           ,	1
           ,	0
           ,	0
           ,	0
           ,	0
           ,	'azhar.ayoub'
           ,	GETDATE()
           ,	NULL
           ,	NULL
           ,	1
		  )


		  INSERT INTO SECURITY_MODULES_DETAIL
		  (

				Form_ID,
				Module_ID
		  )

		  VALUES
		  (
				@Form_ID+1,
				1
		  )



DECLARE @Form_ID_2 INT

SELECT @Form_ID_2 = MAX(Form_ID) FROM SECURITY_FORMS

INSERT INTO [dbo].[SECURITY_FORMS]
           (
			
			[Form_ID]
           ,[Form_Name]
           ,[Description]
           ,[Module_ID]
           ,[Include_Prepared_By]
           ,[Include_Checked_By]
           ,[Include_Approved_By]
           ,[Include_Recieved_By]
           ,[Created_By_ID]
           ,[Created_Date]
           ,[Modified_By_ID]
           ,[Modified_Date]
           ,[IsActive]
		   
		   )
     VALUES
           (
				@Form_ID_2+1
           ,	'Payment Advice Workflow Setup'
           ,	'Payment Advice Workflow Setup'
           ,	1
           ,	0
           ,	0
           ,	0
           ,	0
           ,	'azhar.ayoub'
           ,	GETDATE()
           ,	NULL
           ,	NULL
           ,	1
		  )


		  INSERT INTO SECURITY_MODULES_DETAIL
		  (

				Form_ID,
				Module_ID
		  )

		  VALUES
		  (
				@Form_ID_2+1,
				1
		  )


DECLARE @Form_ID_3 INT

SELECT @Form_ID_3 = MAX(Form_ID) FROM SECURITY_FORMS

INSERT INTO [dbo].[SECURITY_FORMS]
           (
			
			[Form_ID]
           ,[Form_Name]
           ,[Description]
           ,[Module_ID]
           ,[Include_Prepared_By]
           ,[Include_Checked_By]
           ,[Include_Approved_By]
           ,[Include_Recieved_By]
           ,[Created_By_ID]
           ,[Created_Date]
           ,[Modified_By_ID]
           ,[Modified_Date]
           ,[IsActive]
		   
		   )
     VALUES
           (
				@Form_ID_3+1
           ,	'Article Workflow Setup'
           ,	'Article Workflow Setup'
           ,	1
           ,	0
           ,	0
           ,	0
           ,	0
           ,	'azhar.ayoub'
           ,	GETDATE()
           ,	NULL
           ,	NULL
           ,	1
		  )


		  INSERT INTO SECURITY_MODULES_DETAIL
		  (

				Form_ID,
				Module_ID
		  )

		  VALUES
		  (
				@Form_ID_3+1,
				1
		  )

ALTER TABLE Gatepass_Workflow_Setup
ADD Created_By NVARCHAR(60),
 Created_Date DATETIME,
 Modified_By NVARCHAR(60),
 Modified_Date DATETIME

ALTER TABLE PAYMENT_ADVICE_WORKFLOW_SETUP
ALTER COLUMN	Created_By_ID NVARCHAR(60)

ALTER TABLE PAYMENT_ADVICE_WORKFLOW_SETUP
ALTER COLUMN	Modified_By_ID NVARCHAR(60)

ALTER TABLE PAYMENT_ADVICE_WORKFLOW_SETUP
ADD	Created_Date DATETIME

ALTER TABLE PAYMENT_ADVICE_WORKFLOW_SETUP
ADD	Modified_Date DATETIME

UPDATE PAYMENT_ADVICE_WORKFLOW_SETUP
SET Created_By_ID = 'azhar.ayoub'

ALTER TABLE ARTICLE_OPENING_REQUEST_WORKFLOW
ADD Created_By NVARCHAR(60),
 Created_Date DATETIME,
 Modified_By NVARCHAR(60),
 Modified_Date DATETIME

ALTER TABLE CURRENT_BALANCE
ADD Property_ID INT NULL

UPDATE CURRENT_BALANCE
SET Property_ID = 6

ALTER TABLE FINANCIAL_YEAR_BALANCE
ADD Property_ID INT NULL

UPDATE FINANCIAL_YEAR_BALANCE
SET Property_ID = 6

ALTER TABLE ISSUE_MASTER
ADD Expenditure_Type_ID INT NULL


ALTER TABLE SALES_TAX_INVOICE_MASTER
ADD InvoiceDate DATETIME