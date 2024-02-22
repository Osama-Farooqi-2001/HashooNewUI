IF OBJECTPROPERTY(OBJECT_ID('SP_SUPPLIER_GET_DATA_ONLOAD'), N'IsProcedure') = 1
DROP PROCEDURE SP_SUPPLIER_GET_DATA_ONLOAD
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Supplier Data On Load.

AA = Azhar Ayub
ZA = Zuhair Ali
HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-07-2022       ZA			  Created.          
   002       14-10-2022       HA			  Update. now get the data from the revision data
           
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SUPPLIER_GET_DATA_ONLOAD]
(	
		@Supplier_Request_Master_ID		INT
)
AS

			SELECT 
			Supplier_Request_Master_ID
	  ,		[Supplier_ID]
      ,		[Transaction_Id]
	  ,		AMR.Make_Date AS Transaction_Date
      ,		[Supplier_Name]
      ,		[Contact_Person]
      ,		[Backup_Contact]
      ,		AMR.[Address1]
      ,		AMR.[Address2]
      ,		AMR.[Address3]
      ,		AMR.[Phone_No]
      ,		AMR.[Mobile_No]
      ,		AMR.[Email]
      ,		[Sales_Tax_No]
      ,		[NTR_No]
      ,		[Make_ID]
      ,		[Make_Date]
	  ,		ISNULL(Jaggaer_Code,'') AS Jaggaer_Code
	  ,		ISNULL(AMR.State_Id,-1) AS State_Id
      ,		[Edit_By]
      ,		[Edit_Date]
      ,		[Supplier_Type]
      ,		ISNULL(AMR.[City_Id],-1) AS [City_Id]
      ,		ISNULL([CNIC_No],'') AS [CNIC_No]
      ,		ISNULL([Tax_Exempt],0) AS Tax_Exempt
      ,		ISNULL([Tax_Exempt_Certificate_No],'') AS Tax_Exempt_Certificate_No
	  ,		CASE WHEN CONVERT(DATE, Tax_Exempt_Expiry_Date) = '1900-01-01'
			THEN ''  else Tax_Exempt_Expiry_Date
			END AS Tax_Exempt_Expiry_Date
      ,		ISNULL(AMR.[URL],'') AS [URL]
      ,		ISNULL(AMR.[Postal_Code],'') AS [Postal_Code]
	  ,		ISNULL(AMR.Secondary_Email,'') AS Secondary_Email
	  ,		ISNULL(AMR.Business_Nature_ID,-1) AS Business_Nature_ID
      ,		ISNULL([Designation],'') AS [Designation]
      ,		AMR.[IsActive]
      ,		ISNULL([User_ID],'') AS [User_ID]
      ,		ISNULL([Vendor_Category_ID],-1) AS [Vendor_Category_ID]
      ,		ISNULL([Vendor_Type_ID],-1) AS [Vendor_Type_ID]
      ,		ISNULL([Registration_Status_ID],-1) AS [Registration_Status_ID]
      ,		[Validity_Date]
      ,		ISNULL([Credit_Term_ID],-1) AS Credit_Term_ID
      ,		ISNULL(AMR.[Bank_Id],-1) AS Bank_Id
      ,		ISNULL(AMR.[Branch_Name],'') AS Branch_Name
      ,		ISNULL(AMR.[Branch_Code],'') AS Branch_Code
      ,		ISNULL([Account_Number],'') AS Account_Number
      ,		ISNULL([Branch_Address],'') AS Branch_Address
      ,		ISNULL([Branch_Contact_No],'') AS Branch_Contact_No
      ,		ISNULL([IBAN],'') AS IBAN
	  ,		AMR.Fax_No
	  ,		AMR.Jaggaer_Code
	  ,		ISNULL(AMR.User_ID,'') AS [User_ID]
	  ,		ISNULL(AMR.Country_Id,-1) AS Country_Id
	  ,		ISNULL(AMR.Country_Code,'') AS Country_Code
	  ,		ISNULL(AMR.Bank_City_Id, -1) AS Bank_City_Id	  
	  ,		AMR.IsActive

	  ,[Prepared_ID] = (	SELECT Employee_ID 
							FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
							WHERE [USER_ID] =	AMR.[Make_ID]
						)

      ,[Prepared_EMP_Name]=	(
								SELECT (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) AS EMP_NAME 
								FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
								WHERE [USER_ID] =AMR.[Make_ID]
							)

      ,CONVERT(DATETIME,[Make_Date] ,103) AS [Prepared_Date]
	  
	  ,AMR.Edit_By
	  
	  ,Modified_Emp_Name = (Select (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) AS EMP_NAME 
									FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
									WHERE [USER_ID] = AMR.Edit_By
							)
      
	  ,AMR.[Edit_Date]


      
      ,[Approved1_By]

	  ,[Approved1_EMP_Name]=	(	SELECT (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) AS EMP_NAME 
									FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
									WHERE [USER_ID] =AMR.[Approved1_By]
								)
      
	  ,CONVERT(DATETIME,[Approved1_Date] ,103) AS [Approved1_Date]      
      ,IsApproved_1



      ,[Approved2_By]
	  ,[Approved2_EMP_Name]=	(
										SELECT (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) AS EMP_NAME 
										FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
										WHERE [USER_ID] =AMR.[Approved2_By]
								)

      ,CONVERT(DATETIME,[Approved2_Date] ,103) AS [Approved2_Date]

	  ,IsApproved_2



      ,[Approved3_By]
	  ,[Approved3_EMP_Name]=	(	SELECT (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) AS EMP_NAME 
									FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
									WHERE [USER_ID] =AMR.[Approved3_By]
								)
      ,CONVERT(DATETIME,[Approved3_Date] ,103) AS [Approved3_Date]
	  ,IsApproved_3


	 
	  ,[Approved4_By]
	  ,[Approved4_EMP_Name]=	(		SELECT (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) AS EMP_NAME 
										FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
										WHERE [USER_ID] =AMR.[Approved4_By]
								)

      ,CONVERT(DATETIME,[Approved4_Date] ,103) AS [Approved4_Date]
	  ,IsApproved_4

	  ,[Approved5_By]
	  ,[Approved5_EMP_Name]=	(	SELECT (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) AS EMP_NAME 
									FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
									WHERE [USER_ID] =AMR.[Approved5_By]
								)
      ,CONVERT(DATETIME,[Approved5_Date] ,103) AS [Approved5_Date]
	  ,[IsApproved_5]


	  ,[Approved6_By]
	  ,[Approved6_EMP_Name]=	(		SELECT (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) AS EMP_NAME 
										FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
										WHERE [USER_ID] =AMR.[Approved6_By]
								)
      ,CONVERT(DATETIME,[Approved6_Date] ,103) AS [Approved6_Date]
	  ,[IsApproved_6]

	  ,ISNULL(AMR.Is_last_Approval,0) AS Is_last_Approval
	  ,ISNULL(AMR.Version,0) AS [Versioning] 

	  ,Designation_Approval_1 = (	SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = AMR.Approved1_By )
	  ,Designation_Approval_2 = (	SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = AMR.Approved2_By )
	  ,Designation_Approval_3 = (	SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = AMR.Approved3_By )
	  ,Designation_Approval_4 = (	SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = AMR.Approved4_By )

	  ,Designation_Approval_5 = (	SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = AMR.Approved5_By )
	  ,Designation_Approval_6 = (	SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = AMR.Approved6_By )


		,isnull(AMR.SupplierOverGroupID,0) as SupplierOverGroupID
		,isnull(AMR.NTN_Status,0) as NTN_Status
		,isnull(AMR.STN_Status,0) as STN_Status
		,ISNULL(AMR.IsSupplierApproved,0) AS IsSupplierApproved

		FROM [Supplier_Request_Master] AMR

		WHERE 1=1
		AND		Supplier_Request_Master_ID	= @Supplier_Request_Master_ID
	
		SELECT
		PSAM.User_ID ,
		SEPM.User_ID AS [Sent_To],
		CONVERT(DATETIME,[Send_Date],103) AS [Sent_Date],
		[Sent_Comments]
		FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST PSAM
		INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To 
		WHERE 1=1
		AND [Supplier_Request_Master_ID] = @Supplier_Request_Master_ID		
		AND ActivityType_ID <> 18
		ORDER BY Send_Date

		SELECT			
				ROW_NUMBER() OVER (ORDER BY AMRAD.Supplier_Attachment_Id)  as Supplier_Attachment_Id
			,	AMRAD.Supplier_Id AS Supplier_ID
			,	AMRAD.Supplier_Attachment_Type_Id
			,	SATM.Supplier_Attachment_Type_Name
			,	Attachment
			,	Attachment_Ref_No

		FROM [SUP_SUPPLIER_REQUEST_ATTACHMENTS] AMRAD
		INNER JOIN [SUP_SUPPLIER_ATTACHMENT_TYPE_MASTER] SATM ON SATM.Supplier_Attachment_Type_Id	=	AMRAD.Supplier_Attachment_Type_Id
		WHERE 1=1
		AND AMRAD.Supplier_Request_Master_ID = @Supplier_Request_Master_ID
		
		SELECT 
		SDM.Distributor_ID,
		SSM.Supplier_Name AS Distributor_Name,
		SSM.Mobile_No AS Phone,	
		SSM.Contact_Person,
		SSM.Address1 AS [Address],
		SDM.Is_Active
		FROM SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING AS SDM
		INNER JOIN Supplier_Request_Master SSM ON SSM.Supplier_Request_Master_ID = SDM.Distributor_ID
		WHERE SDM.Supplier_Request_Master_ID = @Supplier_Request_Master_ID

		SELECT Reason_ID 
		FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST 
		WHERE 1=1 
		AND System_Activity_ID = 
		(	
			SELECT
			MAX(System_Activity_ID)	
			FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST
			WHERE Supplier_Request_Master_ID = @Supplier_Request_Master_ID
		)

		SELECT 
		SupplierId			=		SCM.SupplierId,
		BranchId			=		SCM.BranchId,
		IsActive			=		(CASE WHEN SCM.IsActive = 1 THEN 'Yes' ELSE 'No' END) ,
		Branch_Name			=		sbm.Branch_Name,
		Flag				=		1
		FROM Supplier_Request_Master_Branch_Mapping SCM
		INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = SCM.BranchId
		WHERE 1=1
		AND SCM.SupplierRequesMastertId = @Supplier_Request_Master_ID
		AND sbm.IsActive = 1		

		UNION ALL

		SELECT 
		BPO_ID				=	0,
		Property_ID			=	SCM.Branch_ID,
		IsActive            =	(CASE WHEN SCM.IsActive = 1 THEN 'Yes' ELSE 'No' END) ,
		Branch_Name         =	SCM.Branch_Name,
		Flag                =	0
		FROM SETUP_BRANCH_MASTER SCM
		WHERE 1=1
		AND SCM.IsActive =1 
		AND Branch_ID NOT IN (SELECT BranchId FROM Supplier_Request_Master_Branch_Mapping t WHERE 1=1 AND t.SupplierRequesMastertId = @Supplier_Request_Master_ID)
		ORDER BY Branch_Name