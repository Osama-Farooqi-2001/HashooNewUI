IF OBJECTPROPERTY(OBJECT_ID('SP_EMAIL_ESCALATION_MASTER_CATALOGUE_EMAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_EMAIL_ESCALATION_MASTER_CATALOGUE_EMAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Email Escalation For Master Catalogue.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       29-10-2021       ZA			  Created. 
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_EMAIL_ESCALATION_MASTER_CATALOGUE_EMAIL]

AS
BEGIN

DECLARE @Form_ID int, 
		@Hours int,
		@Subject varchar(MAX), 
		@Subject2 varchar(MAX), 
		@Body varchar(MAX),
		@Body2 varchar(MAX), 
		@Action varchar(100),
		@err int, 
		@tot int,
		@Index int,
		@MC_ID NVARCHAR(30),
		@MC_Title nvarchar(100),
		@Supplier_Name nvarchar(150), 
		@Effective_Date NVARCHAR(30),
		@Validity_Date NVARCHAR(30),
		@Quotation_ID nvarchar(50),
		@Prepared_By_Name nvarchar(150),
		@Prepared_Date NVARCHAR(30),
		@Maker_Email varchar(max),
		@link nvarchar(max),
		@Expiry_Days INT,
		@Expiry_Alert INT,
		@Prepared_From_Property NVARCHAR(50),
		@Prepared_For_Property NVARCHAR(MAX),
		@OverGroup NVARCHAR(25)

SET @link = ' <br> URL: <a href=https://p2p.hashoohotels.com/Procurement/Reports/MasterCatalogueReport.aspx</a> <br> ' -- For Test

DECLARE @EmailTableCatalogue TABLE
(
       SNO INT IDENTITY(1,1),
       [Transaction_ID] nvarchar(30),
       [Subject] nvarchar(MAX),
       [Supplier_Name] nvarchar(150),
	   [Effective_Date] NVARCHAR(30),
	   [Validity_Date] NVARCHAR(30),
	   [Quotation_ID] nvarchar(50),
	   [Prepared_By_Name] nvarchar(50),
	   [Prepared_Date] NVARCHAR(30),
	   [Maker_Email] varchar(max),
	   [Expiry_Days] NVARCHAR(10),
	   [Expiry_Alert] NVARCHAR(10),
	   [Prepared_From_Property] NVARCHAR(50),
	   [Prepared_For_Property] NVARCHAR(MAX),
	   [OverGroup] NVARCHAR(25)
)

SELECT 
	@Form_ID = Form_ID,
	@Subject = Subject, 
	@Body = Body, 
	@Hours = Hours
FROM EMAIL_ESCALATION_MASTER
Where Form_ID = 390 And Action = 'Warning'
  
INSERT INTO @EmailTableCatalogue ([Transaction_ID],[Subject],[Supplier_Name],[Effective_Date],[Validity_Date],[Quotation_ID],[Prepared_By_Name],[Prepared_Date],[Maker_Email],[Expiry_Days],[Expiry_Alert], [Prepared_From_Property], [Prepared_For_Property], OverGroup)
(				
	SELECT DISTINCT
	SCM.Transaction_ID,
	SCM.Subject,
	(SSM.Supplier_Name) As Supplier_Name,	
	CAST(FORMAT(SCM.Effective_Date,'dd/MM/yyyy') AS NVARCHAR(30)) AS Effective_Date,
	CAST(FORMAT(SCM.Validity_Date,'dd/MM/yyyy')  AS NVARCHAR(30)) AS Validity_Date,
	SCM.RFQ_No,
	(SELECT SEPM.First_Name + ' ' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name FROM [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.User_ID = SCM.Created_By) AS Prepared_By_Name,	
	CAST(FORMAT(SCM.Created_Date,'dd/MM/yyyy') AS NVARCHAR(30)) AS Created_Date,
	CASE WHEN SCM.Branch_ID <> 1 THEN
	CONVERT(NVARCHAR(MAX), (SELECT Email FROM [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = SCM.Created_By) + ';  ' + 
    (			
				SELECT Email
				FROM [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM
				LEFT JOIN [PSL].dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM ON ECM.Employee_ID = EPM.Employee_ID
				WHERE 1=1
				AND ECM.Employee_ID IN (	SELECT ECM.Root_Employee_ID 
											FROM [PSL].dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM
											INNER JOIN [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = ECM.Employee_ID 
											WHERE 1 = 1
											AND EPM.User_ID = SCM.Created_By
											AND EPM.Branch_Id = SCM.Branch_ID
											--AND EPM.IsActive = 1
						
									)
				--AND ECM.F_Code IN (10,199,202,51)
				--AND EPM.IsActive = 1
	))
										
	ELSE

	CONVERT(NVARCHAR(MAX), (SELECT Email FROM [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = SCM.Created_By) + ';  ' + 
		(					SELECT Email 
							FROM [PSL].dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM 
							LEFT JOIN [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON ECM.Employee_ID = EPM.Employee_ID
							WHERE 1 = 1
							AND EPM.IsActive = 1							
							AND ECM.F_Code IN (SELECT F_Code FROM [PSL].dbo.BLANKET_PURCHASE_ORDER_WORKFLOW BPW WHERE 1=1 AND BPW.Overgroup_ID = SCM.OverGroup_Category_ID AND BPW.Branch_ID = 1 AND BPW.Is_One_Time = ISNULL(SCM.BPO_One_Time,0) AND BPW.Approval_Sequence = 1 AND BPW.Is_Date_Modification = 0)
	)) 
	END
	AS Maker_Email,
	DATEDIFF(DAY,GETDATE(),SCM.Validity_Date),
	SCM.Expiry_Alert,
	SBM.Branch_Name
	,	stuff((
															SELECT ' | ' + BM.Branch_Name
															FROM [PSL].dbo.BLANKET_PURCHASE_ORDER_BRANCH_MAPPING dd
															LEFT JOIN [PSL].dbo.BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.BPO_ID = dd.BPO_ID
															INNER JOIN [PSL].dbo.SETUP_BRANCH_MASTER BM ON BM.Branch_ID = dd.Property_ID
															WHERE 1=1
															AND BPO.BPO_ID = SCM.BPO_ID
															AND SCM.Is_Active = 1
															ORDER BY BPO.Transaction_ID
															FOR XML PATH('')
															  ),1,1,'') AS [Prepared For]
	,CM.Category_Name
	 
	FROM [PSL].dbo.BLANKET_PURCHASE_ORDER_MASTER SCM
	INNER JOIN [PSL].dbo.setup_supplier_master SSM ON SSM.Supplier_ID = SCM.Supplier_ID
	INNER JOIN [PSL].dbo.SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = SCM.Branch_ID
	INNER JOIN [PSL].dbo.SETUP_CATEGORY_MASTER CM ON CM.Category_ID = SCM.OverGroup_Category_ID
	INNER JOIN [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.User_ID = SCM.Created_By AND EPM.Branch_Id = SCM.Branch_ID
	WHERE 1=1
	AND SCM.Is_Active = 1
	AND ISNULL(SCM.Is_Last_Approved,0) = 1
	AND ISNULL(Supplier_Acceptance,0) = 1
	AND DATEDIFF(DAY,GETDATE(),SCM.Validity_Date) > 0
	AND DATEDIFF(DAY,GETDATE(),SCM.Validity_Date) <= SCM.Expiry_Alert


	UNION ALL

	SELECT DISTINCT
	SCM.Transaction_ID,
	SCM.Subject,
	(SSM.Supplier_Name) As Supplier_Name,	
	CAST(FORMAT(SCM.Effective_Date,'dd/MM/yyyy') AS NVARCHAR(30)) AS Effective_Date,
	CAST(FORMAT(SCM.Validity_Date,'dd/MM/yyyy')  AS NVARCHAR(30)) AS Validity_Date,
	SCM.RFQ_No,
	(SELECT SEPM.First_Name + ' ' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name FROM [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.User_ID = SCM.Created_By) AS Prepared_By_Name,	
	CAST(FORMAT(SCM.Created_Date,'dd/MM/yyyy') AS NVARCHAR(30)) AS Created_Date,
	CASE WHEN SCM.Branch_ID <> 1 THEN
	CONVERT(NVARCHAR(MAX), (SELECT Email FROM [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = SCM.Created_By) + ';  ' + 
    (			
				SELECT Email
				FROM [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM
				LEFT JOIN [HHL].dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM ON ECM.Employee_ID = EPM.Employee_ID
				WHERE 1=1
				AND ECM.Employee_ID IN (	SELECT ECM.Root_Employee_ID 
											FROM [HHL].dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM
											INNER JOIN [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = ECM.Employee_ID 
											WHERE 1 = 1
											AND EPM.User_ID = SCM.Created_By
											AND EPM.Branch_Id = SCM.Branch_ID
											--AND EPM.IsActive = 1
						
									)
				AND ECM.F_Code IN (10,199,202,200)
				--AND EPM.IsActive = 1
	))
										
	ELSE

	CONVERT(NVARCHAR(MAX), (SELECT Email FROM [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = SCM.Created_By AND Is_Active = 1) + ';  ' + 
		(					SELECT Email 
							FROM [HHL].dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM 
							LEFT JOIN [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON ECM.Employee_ID = EPM.Employee_ID
							WHERE 1 = 1
							AND EPM.Branch_Id = 1
							AND EPM.IsActive = 1							
							AND ECM.F_Code IN (SELECT F_Code FROM [HHL].dbo.BLANKET_PURCHASE_ORDER_WORKFLOW BPW WHERE 1=1 AND BPW.Overgroup_ID = SCM.OverGroup_Category_ID AND BPW.Branch_ID = 1 AND BPW.Is_One_Time = ISNULL(SCM.BPO_One_Time,0) AND BPW.Approval_Sequence = 1 AND BPW.Is_Date_Modification = 0)
	)) 
	END
	AS Maker_Email,
	DATEDIFF(DAY,GETDATE(),SCM.Validity_Date),
	SCM.Expiry_Alert,
	SBM.Branch_Name
	,	stuff((
															SELECT ' | ' + BM.Branch_Name
															FROM [HHL].dbo.BLANKET_PURCHASE_ORDER_BRANCH_MAPPING dd
															LEFT JOIN [HHL].dbo.BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.BPO_ID = dd.BPO_ID
															INNER JOIN [HHL].dbo.SETUP_BRANCH_MASTER BM ON BM.Branch_ID = dd.Property_ID
															WHERE 1=1
															AND BPO.BPO_ID = SCM.BPO_ID
															AND SCM.Is_Active = 1
															ORDER BY BPO.Transaction_ID
															FOR XML PATH('')
															  ),1,1,'') AS [Prepared For]
	,CM.Category_Name
	 
	FROM [HHL].dbo.BLANKET_PURCHASE_ORDER_MASTER SCM
	INNER JOIN [HHL].dbo.setup_supplier_master SSM ON SSM.Supplier_ID = SCM.Supplier_ID
	INNER JOIN [HHL].dbo.SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = SCM.Branch_ID
	INNER JOIN [HHL].dbo.SETUP_CATEGORY_MASTER CM ON CM.Category_ID = SCM.OverGroup_Category_ID
	INNER JOIN [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.User_ID = SCM.Created_By AND EPM.Branch_Id = SCM.Branch_ID
	WHERE 1=1
	AND SCM.Is_Active = 1
	AND ISNULL(SCM.Is_Last_Approved,0) = 1
	AND ISNULL(Supplier_Acceptance,0) = 1
	AND DATEDIFF(DAY,GETDATE(),SCM.Validity_Date) > 0
	AND DATEDIFF(DAY,GETDATE(),SCM.Validity_Date) <= SCM.Expiry_Alert
)
              
SET @tot=@@ROWCOUNT
SET @Index=1
WHILE @Index<=@tot   
BEGIN
			SELECT 
			@MC_ID = Transaction_ID,
			@MC_Title = [Subject], 
			@Supplier_Name = Supplier_Name,
			@Effective_Date = Effective_Date,
			@Validity_Date = Validity_Date,
			@Quotation_ID = Quotation_ID,
			@Prepared_By_Name = Prepared_By_Name, 
			@Prepared_Date = Prepared_Date,
			@Maker_Email = Maker_Email,
			@Expiry_Days = Expiry_Days,
			@Expiry_Alert = Expiry_Alert,
			@Prepared_From_Property = Prepared_From_Property,
			@Prepared_For_Property = Prepared_For_Property,
			@OverGroup = OverGroup

		FROM @EmailTableCatalogue WHERE SNO=@Index;
		
        SET @Subject2 = @Subject		
        SET @Body2 =  'Respected User, <br><br> ' + @Body + '<br><br> Expiry Alert: '+ CAST(@Expiry_Alert AS NVARCHAR(10)) + ' <br> Expired After '+ CAST(@Expiry_Days AS NVARCHAR(10)) + ' Days.' + '<br><br>  MC ID: ' + @MC_ID + ' <br> Prepared From Property: '+ @Prepared_From_Property + ' <br> Prepared For Property: '+ @Prepared_For_Property + ' <br> Subject: '+ @MC_Title + ' <br>Over Group: '+ @OverGroup + ' <br>Supplier: '+ @Supplier_Name + '<br> Effective Date: '+ CAST(@Effective_Date AS NVARCHAR(30)) +' <br>Expiry Date: '+ CAST(@Validity_Date AS NVARCHAR(30)) +' <br> RFQ/Quotation Ref. No.: '+ @Quotation_ID + '<br> Prepared By: '+ @Prepared_By_Name + '<br> Prepared Date: '+ CAST(@Prepared_Date AS NVARCHAR(30)) +'<br><br> Please click following link to view details of master catalogue:<br>' + @link + '<br> For further assistance, you may also contact us at below support numbers. <br><br> Tejari Team <br><br><i> This is a system generated notification please do not respond to this message. </i> <br> Tejari Helpline <br> Lahore: +92 42 36311 848 <br> Karachi: +92 21 32271 841–4 <br> Islamabad: +92 51 4573 238-41 <br> Email: support.tejari@zahdangroup.com'
        EXEC [msdb].[dbo].[sp_send_dbmail] @profile_name = 'P2PEmailConfiq', @recipients = @Maker_Email, @subject = @Subject2 , @body = @Body2 ,@body_format = 'HTML'
              
        SET @err = @@ERROR
        IF @err <> 0
        BEGIN
                RETURN
        END
        SET @Index=@Index+1
END
END