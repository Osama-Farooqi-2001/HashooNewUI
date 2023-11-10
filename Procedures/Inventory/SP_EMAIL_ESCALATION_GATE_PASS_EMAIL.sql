IF OBJECTPROPERTY(OBJECT_ID('SP_EMAIL_ESCALATION_GATE_PASS_EMAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_EMAIL_ESCALATION_GATE_PASS_EMAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Email Escalation For Gate Pass.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       22-05-2023       ZA			  Created. 
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_EMAIL_ESCALATION_GATE_PASS_EMAIL]

AS
BEGIN

DECLARE @Form_ID					INT, 
		@Hours						INT,
		@Subject					VARCHAR(1000), 
		@Subject2					VARCHAR(1000), 
		@Body						VARCHAR(2500),
		@Body2						VARCHAR(2500), 
		@Action						varchar(100),
		@err						INT, 
		@tot						INT,
		@Index						INT,
		@link						NVARCHAR(1000),
		@TransactionID				NVARCHAR(30),
		@GatePassInstructions		NVARCHAR(1000),
		@ExpectedReturnDate			NVARCHAR(20),
		@DepartmentName				NVARCHAR(150),
		@GatePassReason				NVARCHAR(30),
		@IssueType					NVARCHAR(30),
		@PreparedByName				NVARCHAR(100),
		@PreparedDate				NVARCHAR(30),
		@Maker_Email				varchar(max),
		@Prepared_From_Property		NVARCHAR(50)

SET @link = ' <br> URL: <a href=https://p2p.hashoohotels.com/Inventory/Reports/GatePassReport.aspx</a> <br> ' -- For Test

DECLARE @EmailTableGatePass TABLE
(
       SNO INT IDENTITY(1,1),
       [Transaction_ID] nvarchar(30),
       [GatePassInstructions] nvarchar(1000),
	   [ExpectedReturnDate] NVARCHAR(20),
       [DepartmentName] nvarchar(150),
	   [GatePassReason] NVARCHAR(30),
	   [IssueType] NVARCHAR(30),
	   [Prepared_By_Name] nvarchar(100),
	   [Prepared_Date] NVARCHAR(30),
	   [Maker_Email] varchar(max),	   
	   [Prepared_From_Property] NVARCHAR(50)	   
)

SELECT 
	@Form_ID = Form_ID,
	@Subject = Subject, 
	@Body = Body, 
	@Hours = Hours
FROM EMAIL_ESCALATION_MASTER
Where Form_ID = 322
  
INSERT INTO @EmailTableGatePass ([Transaction_ID],[GatePassInstructions], [ExpectedReturnDate], [DepartmentName], [GatePassReason],[IssueType],[Prepared_By_Name],[Prepared_Date],[Maker_Email], [Prepared_From_Property])
(				
	SELECT DISTINCT
	GPM.Transaction_ID,
	GPM.Gatepass_Instructions,
	FORMAT(GPM.Expected_Return_Date,'dd/MM/yyyy'),
	SDM.Name,
	GRM.Gatepass_Reason,
	CASE WHEN GPM.Issue_Type = 'S' THEN 'Supplier' WHEN GPM.Issue_Type = 'O' THEN 'Other' WHEN GPM.Issue_Type = 'B' THEN 'Property' END,
	(SELECT CONCAT_WS(' ', First_Name, Middle_Name, Last_Name) FROM [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = GPM.Created_By_ID),	
	CAST(FORMAT(GPM.Created_Date,'dd/MM/yyyy') AS NVARCHAR(30)),
	
	
	CONVERT(NVARCHAR(MAX),(SELECT Email FROM [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID = GPM.Created_By_ID) + ';  ' + 
    (			
				SELECT Email
				FROM [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM
				LEFT JOIN [HHL].dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM ON ECM.Employee_ID = EPM.Employee_ID
				WHERE 1=1
				AND ECM.Employee_ID IN (	SELECT ECM.Root_Employee_ID 
											FROM [HHL].dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM
											INNER JOIN [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = ECM.Employee_ID 
											WHERE 1 = 1
											AND EPM.Employee_ID = GPM.Created_By_ID
											AND EPM.Branch_Id = GPM.Property_ID															
									)
	)
	+ '; ' + (SELECT Email FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON ECM.Employee_ID = EPM.Employee_ID WHERE 1=1 AND Branch_Id = GPM.Property_ID AND ECM.Department_Id IN (45,185))),
	
	SBM.Branch_Name
	 
	FROM [PSL].dbo.Gatepass_Master GPM
	INNER JOIN [PSL].dbo.SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = GPM.Department_ID
	INNER JOIN [PSL].dbo.SETUP_GATEPASS_REASON_MASTER GRM ON GRM.Gatepass_Reason_ID = GPM.Gatepass_Reason_ID
	INNER JOIN [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = GPM.Created_By_ID AND EPM.Branch_Id = GPM.Property_ID
	INNER JOIN [PSL].dbo.SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = GPM.Property_ID
	WHERE 1=1
	AND GPM.Is_Active = 1
	AND ISNULL(GPM.Is_Returnable,0) = 1
	AND ISNULL(GPM.Last_Approved,0) = 1
	AND DATEDIFF(DAY,GETDATE(),CONVERT(DATE,GPM.Expected_Return_Date)) > 0
	AND DATEDIFF(DAY,GETDATE(),CONVERT(DATE,GPM.Expected_Return_Date)) <= 3


	UNION ALL

	SELECT DISTINCT
	GPM.Transaction_ID,
	GPM.Gatepass_Instructions,
	FORMAT(GPM.Expected_Return_Date,'dd/MM/yyyy'),
	SDM.Name,
	GRM.Gatepass_Reason,
	CASE WHEN GPM.Issue_Type = 'S' THEN 'Supplier' WHEN GPM.Issue_Type = 'O' THEN 'Other' WHEN GPM.Issue_Type = 'B' THEN 'Property' END,
	(SELECT CONCAT_WS(' ', First_Name, Middle_Name, Last_Name) FROM [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = GPM.Created_By_ID),	
	CAST(FORMAT(GPM.Created_Date,'dd/MM/yyyy') AS NVARCHAR(30)),
	
	CONVERT(NVARCHAR(MAX),(SELECT Email FROM [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID = GPM.Created_By_ID) + ';  ' + 
    (			
				SELECT Email
				FROM [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM
				LEFT JOIN [HHL].dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM ON ECM.Employee_ID = EPM.Employee_ID
				WHERE 1=1
				AND ECM.Employee_ID IN (	SELECT ECM.Root_Employee_ID 
											FROM [HHL].dbo.SETUP_EMPLOYEE_COMPANY_MASTER ECM
											INNER JOIN [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = ECM.Employee_ID 
											WHERE 1 = 1
											AND EPM.Employee_ID = GPM.Created_By_ID
											AND EPM.Branch_Id = GPM.Property_ID															
									)
	)
	+ '; ' + (SELECT Email FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON ECM.Employee_ID = EPM.Employee_ID WHERE 1=1 AND Branch_Id = GPM.Property_ID AND ECM.Department_Id IN (45,185))),
	
	SBM.Branch_Name
	 
	FROM [HHL].dbo.Gatepass_Master GPM
	INNER JOIN [HHL].dbo.SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = GPM.Department_ID
	INNER JOIN [HHL].dbo.SETUP_GATEPASS_REASON_MASTER GRM ON GRM.Gatepass_Reason_ID = GPM.Gatepass_Reason_ID
	INNER JOIN [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = GPM.Created_By_ID AND EPM.Branch_Id = GPM.Property_ID
	INNER JOIN [HHL].dbo.SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = GPM.Property_ID
	WHERE 1=1
	AND GPM.Is_Active = 1
	AND ISNULL(GPM.Is_Returnable,0) = 1
	AND ISNULL(GPM.Last_Approved,0) = 1
	AND DATEDIFF(DAY,GETDATE(),CONVERT(DATE,GPM.Expected_Return_Date)) > 0
	AND DATEDIFF(DAY,GETDATE(),CONVERT(DATE,GPM.Expected_Return_Date)) <= 3
)
              
SET @tot=@@ROWCOUNT
SET @Index=1
WHILE @Index<=@tot   
BEGIN
			SELECT 
			@TransactionID = Transaction_ID,
			@GatePassInstructions = [GatePassInstructions], 
			@ExpectedReturnDate = ExpectedReturnDate,
			@DepartmentName = DepartmentName,
			@GatePassReason = GatePassReason,
			@IssueType = IssueType,
			@PreparedByName = Prepared_By_Name, 
			@PreparedDate = Prepared_Date,
			@Maker_Email = Maker_Email,
			@Prepared_From_Property = Prepared_From_Property			

		FROM @EmailTableGatePass WHERE SNO=@Index;
		
        SET @Subject2 = @Subject		
        SET @Body2 =  'Respected User, <br><br> ' + @Body + '<br><br>  GP ID: ' + @TransactionID + ' <br> Gate Pass Instructions: '+ @GatePassInstructions + ' <br> Expected Return Date: '+ @ExpectedReturnDate + ' <br> Department Name: '+ @DepartmentName + ' <br>Gate Pass Reason: '+ @GatePassReason + ' <br>Issue Type: '+ @IssueType + '<br> Prepared By: '+ @PreparedByName +' <br>Prepared Date: '+ @PreparedDate +' <br> Prepared From Property: '+ @Prepared_From_Property +'<br><br> Please click following link to view details of Gate Pass:<br>' + @link + '<br> For further assistance, you may also contact us at below support numbers. <br><br> Tejari Team <br><br><i> This is a system generated notification please do not respond to this message. </i> <br> Tejari Helpline <br> Lahore: +92 42 36311 848 <br> Karachi: +92 21 32271 841–4 <br> Islamabad: +92 51 4573 238-41 <br> Email: support.tejari@zahdangroup.com'
        EXEC [msdb].[dbo].[sp_send_dbmail] @profile_name = 'P2PEmailConfiq', @recipients = @Maker_Email, @subject = @Subject2 , @body = @Body2 ,@body_format = 'HTML'
              
        SET @err = @@ERROR
        IF @err <> 0
        BEGIN
                RETURN
        END
        SET @Index=@Index+1
END
END