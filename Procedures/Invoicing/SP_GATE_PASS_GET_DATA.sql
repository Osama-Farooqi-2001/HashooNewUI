IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass Data.

AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-07-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GATE_PASS_GET_DATA]

@Gatepass_ID bigint
,@Employee_ID int
AS

BEGIN
	
	DECLARE @IsCurrentUserReadyForCheckOut INT = 0
	,		@CurrentUserLoggedInReasonId INT = 0
	,		@CurrentEmployeeManualRights INT = (SELECT COUNT(F_Code) FROM GatePassClosingRights WHERE PropertyId = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID = @Employee_ID) AND F_Code = (SELECT F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE Employee_ID = @Employee_ID) AND IsActive = 1)
	SELECT 
		  Gatepass_ID,
		  Transaction_ID,
		  (
			SELECT Branch_Name 
			FROM SETUP_BRANCH_MASTER 
			WHERE Branch_ID = Property_ID
		  ) AS Property_Name,
		  Property_ID,
		  (
			SELECT Name
			FROM SETUP_DEPARTMENT_MASTER
			WHERE Department_ID = GM.Department_ID
		  ) AS Requested_By_Department_Name,
		  Department_ID,
		  Gatepass_Date,		
		  Issue_Type,
		  Is_Returnable,
		  ISNULL(Is_Closed,0) AS Is_Closed,
		  ISNULL(Last_Approved,0) AS Last_Approved,
		  ISNULL(IsCheckedOut,0) AS IsCheckedOut,
		  Gatepass_Reason_ID,
		  CASE WHEN Issue_Type = 'S' 
		  THEN (SELECT Supplier_Name FROM setup_supplier_master WHERE Supplier_ID = Issue_To_ID)
		  WHEN Issue_Type = 'B' 
		  THEN(					SELECT Branch_Name 
			                        FROM [PSL].[dbo].SETUP_BRANCH_MASTER
									WHERE 1=1
									AND [PSL].[dbo].SETUP_BRANCH_MASTER.Branch_ID =GM.Issue_To_ID
									UNION

									SELECT Branch_Name FROM [HHL].[dbo].SETUP_BRANCH_MASTER
									WHERE 1=1
									AND [HHL].[dbo].SETUP_BRANCH_MASTER.Branch_ID  =GM.Issue_To_ID
									) 
		  WHEN Issue_Type = 'O'
		  THEN (Select Gatepass_Other_Detail from SETUP_GATEPASS_OTHER_DETAIL_MASTER where Gatepass_Other_Detail_ID=Issue_To_ID) 
		  END AS Required_For,
		  Issue_To_ID,
		  Created_By_ID,
		 -- (
			--SELECT (First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name) 
			--FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			--WHERE User_ID = Created_By_ID 
		 -- ) AS Make_Name,
		  (
			SELECT User_ID 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE Employee_ID = GM.Created_By_ID 
		  ) AS Make_Name,
		  Created_Date,

		  Designation_Approval_1 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.Employee_ID = Approval1_By_ID ),
		  Designation_Approval_2 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.Employee_ID = Approval2_By_ID ),
		  Designation_Approval_3 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.Employee_ID = Approval3_By_ID ),
		  Designation_Approval_4 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.Employee_ID = Approval4_By_ID ),
		  Designation_Approval_5 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.Employee_ID = Approval5_By_ID ),
		  Designation_Approval_6 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.Employee_ID = Approval6_By_ID ),
		  Designation_Approval_7 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.Employee_ID = Approval7_By_ID ),
		  Designation_Approval_8 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.Employee_ID = Approval8_By_ID ),
		  Designation_Approval_9 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.Employee_ID = Approval9_By_ID ),
		  Designation_Approval_10 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.Employee_ID = Approval10_By_ID ),
		  Approval1_By_ID,
		  Approval1_Date,
		  Approval2_By_ID,
		  Approval2_Date,
		  Approval3_By_ID,
		  Approval3_Date,
		  Approval4_By_ID,
		  Approval4_Date,
		  Approval5_By_ID,
		  Approval5_Date,
		  Approval6_By_ID,
		  Approval6_Date,
		  Approval7_By_ID,
		  Approval7_Date,
		  Approval8_By_ID,
		  Approval8_Date,
		  Approval9_By_ID,
		  Approval9_Date,
		  Approval10_By_ID,
		  Approval10_Date,
		  Approval1Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE Employee_ID = Approval1_By_ID  
						  ),
		  Approval2Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE Employee_ID = Approval2_By_ID  
						  ),
		  Approval3Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE Employee_ID = Approval3_By_ID  
						  ),
		  Approval4Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE Employee_ID = Approval4_By_ID  
						  ),
		  Approval5Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE Employee_ID = Approval5_By_ID  
						  ),
		  Approval6Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE Employee_ID = Approval6_By_ID  
						  ),
		  Approval7Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE Employee_ID = Approval7_By_ID  
						  ),
		  Approval8Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE Employee_ID = Approval8_By_ID  
						  ),
		  Approval9Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE Employee_ID = Approval9_By_ID  
						  ),
		  Approval10Name = (SELECT	User_ID 
									FROM SETUP_EMPLOYEE_PERSONAL_MASTER
									WHERE Employee_ID = Approval10_By_ID  
						  ),
						  Actual_Return_Date,
						  Expected_Return_Date,
						  Gatepass_Instructions,
						  isnull(Is_Closed,0)Is_Closed,
						  Closed_By_ID,
						  Closed_Date
						  ,GM.Is_Active
						  ,ISNULL(TotalAmount,0.00) AS TotalAmount
						  ,(
							SELECT Name
							FROM SETUP_DEPARTMENT_MASTER
							WHERE Department_ID = GM.RequestForDepartment
						  ) AS Requested_For_Department_Name,
						  GM.RequestForDepartment
						  ,@CurrentEmployeeManualRights AS ClosingManualRights
    FROM Gatepass_Master GM
	WHERE Gatepass_ID = @Gatepass_ID
	--note please do not shuffle the sequence and let it same as user defined table type

	SELECT
	IM.Issue_ID as Issue_ID,
	IM.Transaction_ID AS Issue_Name
,	CASE WHEN IM.Issue_Type = 'B'
	THEN (SELECT Branch_Name FROM SETUP_BRANCH_MASTER WHERE IM.Branch_ID = Branch_ID)
	WHEN IM.Issue_Type = 'S' 
	THEN SSM.Supplier_Name 	
	END AS Required_For
	FROM
	Gatepass_Source_Detail GSD
	LEFT JOIN ISSUE_MASTER IM ON GSD.Issue_ID = IM.Transaction_ID
	LEFT OUTER JOIN [setup_supplier_master] ssm ON ssm.[supplier_ID] = IM.Issue_ID
	WHERE 1=1
	AND Gatepass_ID = @Gatepass_ID

	--note please do not shuffle the sequence and let it same as user defined table type
	SELECT
		  ROW_NUMBER() OVER(ORDER BY ISNULL(ISIM.Item_ID,GPA.SubArticleId)) AS SNO,
		  ISNULL(ISIM.Item_ID,GPA.SubArticleId) AS Item_ID,
		  ISNULL(Name,GPA.SubArticleName) AS Item_Name,
		  GPID.Serial_No,
		  CAST(GPID.Quantity AS INT) AS Quantity,
		  CAST(GPID.IssueQuantity AS INT) AS IssueQuantity,
		  CAST(ISNULL(GPID.Pre_Receive_Quantity,0) AS INT) AS Pre_Receive_Quantity,
		  CAST(GPID.Quantity AS INT) - CAST(ISNULL(GPID.Pre_Receive_Quantity,0) AS INT) AS ReceivedQuantity,
		  GPID.Is_IN,
		  GPID.IN_ID,
		  GPID.Description,
		  --CASE WHEN CAST(GPID.Quantity AS INT) - CAST(GPID.ReceivedQuantity AS INT) = 0 THEN CAST(GPID.Quantity AS INT) ELSE CAST(GPID.Quantity AS INT) - CAST(ISNULL(GPID.Pre_Receive_Quantity,0) AS INT) END AS Balance_Quantity,
		  CAST(GPID.Quantity AS INT) - CAST(ISNULL(GPID.Pre_Receive_Quantity,0) AS INT) AS Balance_Quantity,
		  ISNULL(ISIM.Measurement_Type,GPA.SubUoM) AS Measurement_Type
	FROM Gatepass_Item_Detail GPID
	LEFT JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = GPID.Item_ID
	LEFT JOIN GatePassArticles GPA ON GPA.SubArticleId = GPID.Item_ID	
	WHERE Gatepass_ID = @Gatepass_ID

	SELECT
		psam.User_ID ,
		sepm.User_ID as [Sent_To],
		CONVERT(datetime,[Send_Date],103) as [Sent_Date],
		[Sent_Comments],
		psam.Reason_ID
	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psam
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = psam.Sent_To 
	WHERE
		[Transaction_ID] = @Gatepass_ID
		AND [Form_ID] = 322
		 And ActivityType_ID <> 18
	ORDER By Send_Date

	IF EXISTS (
				SELECT System_Activity_ID
				FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psm 
				INNER JOIN Gatepass_Master d on psm.Transaction_ID = d.Gatepass_ID 
				AND d.Gatepass_ID			=	@Gatepass_ID 
				AND ISNULL(d.Is_Closed,0)	<>	1 									
				WHERE psm.Form_ID			=	322	
				AND PSM.Reason_ID			=	41
				AND psm.ActivityType_ID		=	30
				AND psm.Sent_To				=	@Employee_ID
			  )

	BEGIN
		SET @IsCurrentUserReadyForCheckOut = 1
	END


	SELECT	TOP 1 	@CurrentUserLoggedInReasonId = (Reason_ID)
				FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psm 
				INNER JOIN Gatepass_Master d on psm.Transaction_ID = d.Gatepass_ID 
				AND d.Gatepass_ID			=	@Gatepass_ID 
				AND ISNULL(d.Is_Closed,0)	<>	1 									
				WHERE psm.Form_ID			=	322				
				AND psm.Sent_To				=	@Employee_ID
				ORDER BY System_Activity_ID DESC
			
	select top 1 Approval_Sequence AS lastApproval, (Approval_Sequence-1) AS secondLastApproval, @IsCurrentUserReadyForCheckOut AS IsCurrentUserReadyForCheckOut, @CurrentUserLoggedInReasonId AS CurrentUserReasonId
	from Gatepass_Workflow_Setup gws inner join Gatepass_Master gm on 
	gm.Property_ID=gws.Property_ID and gws.Is_Active=1 and gws.Is_Returnable=gm.Is_Returnable and gws.Issue_Type=gm.Issue_Type
	And gws.Form_ID = 322 AND gws.Is_Last_Approval=1 And gm.Gatepass_ID = @Gatepass_ID
	
	IF EXISTS (SELECT System_Activity_ID
			FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psm INNER JOIN Gatepass_Master d
			on psm.Transaction_ID = d.Gatepass_ID AND d.Gatepass_ID=@Gatepass_ID AND isnull(d.Is_Closed,0)<>1 									
			WHERE psm.Form_ID = 322	
			AND psm.ActivityType_ID = (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 ORDER BY System_Activity_ID DESC)
			AND psm.System_Activity_ID > isnull((select top 1 System_Activity_ID from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 and ActivityType_ID <> (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 ORDER BY System_Activity_ID DESC) ORDER BY System_Activity_ID DESC),0)
			AND psm.Sent_To=@Employee_ID)

		BEGIN -- success you can proceed
				SELECT 1 AS isLastSentToLogedInUser

				SELECT
				ROW_NUMBER() OVER (ORDER BY GatePassAttachmentId)  AS GatePassAttachmentId			
			,	BPOATT.AttachmentTypeId
			,	SATM.AMR_Attachment_Type_Name AS AttachmentTypeName
			,	Attachment
			,	AttachmentRefNo
				FROM GATEPASS_ATTACHMENT_DETAIL BPOATT
				INNER JOIN SETUP_AMR_Attachment_TYPE_MASTER SATM ON BPOATT.AttachmentTypeId = SATM.AMR_Attachment_Type_ID
				WHERE 1=1
				AND GatePassId = @Gatepass_ID
				
				RETURN
		END
		ELSE
		BEGIN -- Already Approved

				SELECT 0 AS isLastSentToLogedInUser

				SELECT
				ROW_NUMBER() OVER (ORDER BY GatePassAttachmentId)  AS GatePassAttachmentId			
			,	BPOATT.AttachmentTypeId
			,	SATM.AMR_Attachment_Type_Name AS AttachmentTypeName
			,	Attachment
			,	AttachmentRefNo
				FROM GATEPASS_ATTACHMENT_DETAIL BPOATT
				INNER JOIN SETUP_AMR_Attachment_TYPE_MASTER SATM ON BPOATT.AttachmentTypeId = SATM.AMR_Attachment_Type_ID
				WHERE 1=1
				AND GatePassId = @Gatepass_ID

				RETURN
		END

END