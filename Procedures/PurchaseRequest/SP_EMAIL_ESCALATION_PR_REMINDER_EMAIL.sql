IF OBJECTPROPERTY(OBJECT_ID('SP_EMAIL_ESCALATION_PR_REMINDER_EMAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_EMAIL_ESCALATION_PR_REMINDER_EMAIL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Email Escalation For Purchase Request.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-08-2022       ZA			  Created. 
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_EMAIL_ESCALATION_PR_REMINDER_EMAIL]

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
		@Prepared_By_Name NVARCHAR(150),
		@Prepared_Date NVARCHAR(30),
		@Pending_Email VARCHAR(60),
		@Transaction_ID NVARCHAR(30),
		@Request_For_Department NVARCHAR(150),
		@PR_Type NVARCHAR(30),
		@CatNonCat NVARCHAR(50),
		@Send_Date NVARCHAR(50),
		@Sent_To NVARCHAR(100),
		@Routing_Reason NVARCHAR(100),
		@PR_Title NVARCHAR (500)

DECLARE @EmailTablePR TABLE
(
       SNO INT IDENTITY(1,1),
       [Transaction_ID] NVARCHAR(30),
       [Subject] NVARCHAR(MAX),
       [Request_For_Department] NVARCHAR(150),
	   [PR_Type] NVARCHAR(30),
	   [CatNonCat] NVARCHAR(50),
	   [Prepared_By_Name] NVARCHAR(50),
	   [Prepared_Date] NVARCHAR(30),
	   [Sent_To_Email] NVARCHAR(50),
	   [Send_Date] NVARCHAR(50),
	   [Sent_To] NVARCHAR(100),
	   [Routing_Reason] NVARCHAR(100)
)

SELECT 
	@Form_ID = Form_ID,
	@Subject = Subject, 
	@Body = Body, 
	@Hours = Hours
FROM EMAIL_ESCALATION_MASTER
Where Form_ID = 102 And Action = 'Alert'
  
INSERT INTO @EmailTablePR ([Transaction_ID],[Subject],[Request_For_Department],[PR_Type],[CatNonCat],[Prepared_By_Name],[Prepared_Date],[Send_Date],[Sent_To], [Sent_To_Email], [Routing_Reason])
(				
	SELECT 
	AMRM.Transaction_ID,
	AMRM.Comment,
	SDM.Name,	
	AMRT.AMR_Type_Name,
	CASE WHEN AMRM.Is_Catalog = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END,
	SEPM.First_Name + ' ' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name,
	CAST(FORMAT(AMRM.Prepared_Date,'dd/MM/yyy') AS NVARCHAR(30)),
	FORMAT(PSAM.Send_Date,'dd/MM/yyyy'),
	SEPMSENTTO.First_Name + ' ' + ISNULL(NULLIF(SEPMSENTTO.Middle_Name, '') + ' ', '') + '' + SEPMSENTTO.Last_Name,
	(SELECT Email FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID = PSAM.Sent_To),
	--(SELECT EPM.Email FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON EPM.Employee_ID = ECM.Root_Employee_ID WHERE 1=1 AND ECM.Employee_ID = PSAM.Sent_To),
	AMRR.Reason_Name
	FROM [PSL].dbo.ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM
	INNER JOIN [PSL].dbo.SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = AMRM.Request_For_Department_ID
	INNER JOIN [PSL].dbo.SETUP_AMR_TYPE_MASTER AMRT ON AMRT.AMR_Type_ID = AMRM.AMR_Type_ID
	INNER JOIN [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.User_ID = AMRM.Prepared_By_ID AND SEPM.IsActive = 1
	INNER JOIN [PSL].dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM ON PSAM.Transaction_ID = AMRM.Administrative_Material_Requisition_ID
	INNER JOIN [PSL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER SEPMSENTTO ON SEPMSENTTO.Employee_ID = PSAM.Sent_To
	INNER JOIN [PSL].dbo.ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
	WHERE 1=1
	AND AMRM.Status_ID = 1
	AND PSAM.System_Activity_ID IN (
										SELECT MAX(so.System_Activity_ID)
										FROM [PSL].dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR so 
										INNER JOIN [PSL].dbo.ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d ON d.Administrative_Material_Requisition_ID = so.Transaction_ID
										
										AND ISNULL(d.Is_last_Approval,0) = 0
										AND ISNULL(d.Is_Closed,0) = 0
										AND d.Status_ID = 1
										GROUP BY d.Administrative_Material_Requisition_ID
								   )
	AND ISNULL(AMRM.Is_last_Approval,0) = 0
	AND PSAM.Reason_ID <> 24
	AND ISNULL(AMRM.Is_Closed,0) = 0
	AND DATEDIFF(DAY,PSAM.Send_Date,GETDATE()) >= 1

	UNION ALL

	SELECT 
	AMRM.Transaction_ID,
	AMRM.Comment,
	SDM.Name,	
	AMRT.AMR_Type_Name,
	CASE WHEN AMRM.Is_Catalog = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END,
	SEPM.First_Name + ' ' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name,
	CAST(FORMAT(AMRM.Prepared_Date,'dd/MM/yyy') AS NVARCHAR(30)),
	FORMAT(PSAM.Send_Date,'dd/MM/yyyy'),
	SEPMSENTTO.First_Name + ' ' + ISNULL(NULLIF(SEPMSENTTO.Middle_Name, '') + ' ', '') + '' + SEPMSENTTO.Last_Name,
	(SELECT Email FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID = PSAM.Sent_To),
	--(SELECT EPM.Email FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON EPM.Employee_ID = ECM.Root_Employee_ID WHERE 1=1 AND ECM.Employee_ID = PSAM.Sent_To),
	AMRR.Reason_Name
	FROM [HHL].dbo.ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM
	INNER JOIN [HHL].dbo.SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = AMRM.Request_For_Department_ID
	INNER JOIN [HHL].dbo.SETUP_AMR_TYPE_MASTER AMRT ON AMRT.AMR_Type_ID = AMRM.AMR_Type_ID
	INNER JOIN [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.User_ID = AMRM.Prepared_By_ID AND SEPM.IsActive = 1
	INNER JOIN [HHL].dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM ON PSAM.Transaction_ID = AMRM.Administrative_Material_Requisition_ID
	INNER JOIN [HHL].dbo.SETUP_EMPLOYEE_PERSONAL_MASTER SEPMSENTTO ON SEPMSENTTO.Employee_ID = PSAM.Sent_To
	INNER JOIN [HHL].dbo.ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
	WHERE 1=1
	AND AMRM.Status_ID = 1
	AND PSAM.System_Activity_ID IN (
										SELECT MAX(so.System_Activity_ID)
										FROM [HHL].dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR so 
										INNER JOIN [HHL].dbo.ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d ON d.Administrative_Material_Requisition_ID = so.Transaction_ID
										
										AND ISNULL(d.Is_last_Approval,0) = 0
										AND ISNULL(d.Is_Closed,0) = 0
										AND d.Status_ID = 1
										GROUP BY d.Administrative_Material_Requisition_ID
								   )
	AND ISNULL(AMRM.Is_last_Approval,0) = 0
	AND PSAM.Reason_ID <> 24
	AND ISNULL(AMRM.Is_Closed,0) = 0
	AND DATEDIFF(DAY,PSAM.Send_Date,GETDATE()) >= 1
)
              
SET @tot=@@ROWCOUNT
SET @Index=1
WHILE @Index<=@tot   
BEGIN
			SELECT 
			@Transaction_ID = Transaction_ID,
			@PR_Title = [Subject], 
			@Request_For_Department = Request_For_Department,
			@PR_Type = PR_Type,
			@CatNonCat = CatNonCat,
			@Prepared_By_Name = Prepared_By_Name,
			@Prepared_Date = Prepared_Date,
			@Send_Date = Send_Date,
			@Sent_To = Sent_To,
			@Pending_Email = Sent_To_Email,
			@Routing_Reason = Routing_Reason

			FROM @EmailTablePR 
			WHERE 1=1 
			AND SNO=@Index;

        SET @Subject2 = @Subject
        SET @Body2 =  'Respected User, <br><br> ' + @Body + '<br><br> PR ID: ' + @Transaction_ID + ' <br> Subject: '+ @PR_Title +' <br>Request For Department: '+ @Request_For_Department +'<br> PR Type: '+ @PR_Type +' <br>Catalogue/Non-Catalogue: '+ @CatNonCat +' <br> Prepared By: '+ @Prepared_By_Name + '<br> Prepared Date: '+ @Prepared_Date + '<br> Sent To: '+ @Sent_To + '<br> Pending Email: '+ @Pending_Email + '<br> Routing Reason: '+ @Routing_Reason + '<br> Send Date: '+ CAST(@Send_Date AS NVARCHAR(30)) +'<br><br> Please click following link to view details of Purchase Request: For further assistance, you may also contact us at below support numbers. <br><br> Tejari Team <br><br><i> This is a system generated notification please do not respond to this message. </i> <br> Tejari Helpline <br> Lahore: +92 42 36311 848 <br> Karachi: +92 21 32271 841–4 <br> Islamabad: +92 51 4573 238-41 <br> Email: support.tejari@zahdangroup.com'
        EXEC [msdb].[dbo].[sp_send_dbmail] @profile_name = 'P2PEmailConfiq', @recipients = @Pending_Email, @subject = @Subject2 , @body = @Body2 ,@body_format = 'HTML'
              
        SET @err = @@ERROR
        IF @err <> 0
        BEGIN
                RETURN
        END
        SET @Index=@Index+1
END
END