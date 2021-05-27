IF OBJECTPROPERTY(OBJECT_ID('SP_EMAIL_ESCALATION_CATALOGUE_EMAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_EMAIL_ESCALATION_CATALOGUE_EMAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_EMAIL_ESCALATION_CATALOGUE_EMAIL]
AS
BEGIN
Declare @Form_ID int, 
		@Hours int,
		@Subject varchar(255), 
		@Subject2 varchar(255), 
		@Body varchar(MAX),
		@Body2 varchar(MAX), 
		@Action varchar(100),
		@err int, 
		@tot int,
		@Index int,
		@Catalogue_ID bigint,
		@Catalogue_Title nvarchar(100),
		@Supplier_Name nvarchar(150), 
		@Effective_Date datetime,
		@Validity_Date datetime,
		@Quotation_ID nvarchar(50),
		@Prepared_By_Name nvarchar(150),
		@Prepared_Date datetime,
		@Maker_Email varchar(max),
		@link nvarchar(max)
Set @link = ' <br> URL: <a href=http://p2p.hashoohotels.com/Inventory/Reports/CatalogReport.aspx</a> <br> ' -- For Test

Declare @EmailTableCatalogue table(
       SNO INTEGER IDENTITY(1,1),
       [Catalogue_ID] bigint,
       [Catalogue_Title] nvarchar(100),
       [Supplier_Name] nvarchar(150),
	   [Effective_Date] datetime,
	   [Validity_Date] datetime,
	   [Quotation_ID] nvarchar(50),
	   [Prepared_By_Name] nvarchar(150),
	   [Prepared_Date] datetime,
	   [Maker_Email] varchar(max)
       )

SELECT 
	@Form_ID = Form_ID,
	@Subject = Subject, 
	@Body = Body, 
	@Hours = Hours
FROM EMAIL_ESCALATION_MASTER
Where Form_ID = 332 And Action = 'Warning'
  
--Insert Into @EmailTablePR (Transaction_ID, Sent_To,Item_Name,OrderFor,Email)
Insert Into @EmailTableCatalogue ([Catalogue_ID],[Catalogue_Title],[Supplier_Name],[Effective_Date],[Validity_Date],[Quotation_ID],[Prepared_By_Name],[Prepared_Date],[Maker_Email])
(
				
SELECT 
	SCM.Catalog_ID,
	SCM.Catalog_Title,
	(SELECT SSM.Supplier_Name FROM setup_supplier_master SSM WHERE SSM.Supplier_ID = 8) As Supplier_Name,	
	SCM.Effective_Date,
	SCM.Validity_Date,
	SCM.Quotation_ID,
	(SELECT SEPM.First_Name + ' ' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = SCM.Prepared_By_ID),
	SCM.Prepared_Date,
		CONVERT(NVARCHAR(MAX), (SELECT Email FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE Employee_ID = SCM.Prepared_By_ID) + ';  ' + 
              (SELECT Email
              FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			  WHERE Employee_ID = (select Root_Employee_ID FROM SETUP_EMPLOYEE_COMPANY_MASTER
										WHERE 1 = 1
											  AND Employee_ID = SCM.Prepared_By_ID))) As Maker_Email
from SETUP_CATALOG_MASTER SCM
WHERE 
	SCM.Is_Active = 1
	AND DATEDIFF(DAY,GETDATE(),SCM.Validity_Date) = 10
)
              
SET @tot=@@ROWCOUNT
SET @Index=1
WHILE @Index<=@tot   
BEGIN
        SELECT 
			@Catalogue_ID = Catalogue_ID,
			@Catalogue_Title = Catalogue_Title, 
			@Supplier_Name = Supplier_Name,
			@Effective_Date = Effective_Date,
			@Validity_Date = Validity_Date,
			@Quotation_ID = Quotation_ID,
			@Prepared_By_Name = Prepared_By_Name, 
			@Prepared_Date = Prepared_Date,
			@Maker_Email = Maker_Email
		FROM @EmailTableCatalogue WHERE SNO=@Index;

        Set @Subject2 = @Subject
        set @Body2 =  'Respected User, <br><br> ' + @Body + '<br><br> Catalogue ID: ' + CONVERT(varchar,@Catalogue_ID) + ' <br> Catalogue Title: '+ @Catalogue_Title +' <br>Supplier: '+ @Supplier_Name +'<br> Effective Date: '+ CONVERT(varchar,@Effective_Date,103) +' <br>Validity Date: '+ CONVERT(varchar,@Validity_Date,103) +' <br> Quotation Ref: '+ @Quotation_ID + '<br> Prepared By: '+ @Prepared_By_Name + '<br> Prepared Date: '+ CONVERT(varchar,@Prepared_Date,103) +'<br><br> Please click following link to view details of catalogue:<br>' + @link + '<br>For further assistance, you may also contact us at csghelpline@ubl.com.pk or 0800-11825. <br><br> UBL Tejari Team <br><br><i>This is a system generated notification please do not respond to this message. </i>'
        exec [msdb].[dbo].[sp_send_dbmail] @profile_name = 'P2PEmailConfiq', @recipients = @Maker_Email, @subject = @Subject2 , @body = @Body2 ,@body_format = 'HTML'
              
        SET @err = @@ERROR
        IF @err <> 0
        BEGIN
                RETURN
        END
        SET @Index=@Index+1
END
END
GO

