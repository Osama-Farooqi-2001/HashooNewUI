IF OBJECTPROPERTY(OBJECT_ID('SP_REQUEST_SUPPLIER_MASTER_REPORT_EXCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_REQUEST_SUPPLIER_MASTER_REPORT_EXCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_REQUEST_SUPPLIER_MASTER_REPORT_EXCEL]
	
	@supplierName		VARCHAR(MAX),
	@Supplier_COA_Code	NVARCHAR(50),
	@NTNo				NVARCHAR(50),
	@User_ID			NVARCHAR(60),
	@PrimaryEmail		NVARCHAR(60),
	@TransactionId		NVARCHAR(60),
	@Status				NVARCHAR(3),
	@LastApproved		NVARCHAR(3),
	@PreparedBy			NVARCHAR(100),
	@LastSentTo			NVARCHAR(100),
	@FromDate			DATETIME = NULL,
	@ToDate				DATETIME = NULL,
	@PendingAction		NVARCHAR(20)
,	@Property_Id INT
,	@Company_Id	 INT
AS

BEGIN

		IF @FromDate IS NULL OR @FromDate = ''
		BEGIN
			SELECT @FromDate = '1/1/1990'
		END

		IF @ToDate IS NULL OR @ToDate =''
		BEGIN
			SELECT @ToDate = '1/1/2999'
		END 

		;WITH DATA AS (
									SELECT	

									SSM.Transaction_Id AS [Transaction Id],
									SSM.[Version] AS [Version],

									ISNULL(SSM.Jaggaer_Code,'') AS [Jaggaer Code],
									SSM.Supplier_Name AS [Supplier Name],

									STUFF((
									SELECT  ' | ' + BM.Branch_Name
									FROM  Supplier_Request_Master_Branch_Mapping dd
									LEFT JOIN Supplier_Request_Master scm ON scm.Supplier_Request_Master_ID = dd.SupplierRequesMastertId
									INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = dd.BranchId
									WHERE 1=1
									AND scm.Supplier_Request_Master_ID = SSM.Supplier_Request_Master_ID
									AND SSM.IsActive = 1
									ORDER BY scm.Transaction_ID
									FOR XML PATH('')),1,1,'') AS [Request By Property],

									SSM.User_ID AS [User ID],
									SSM.COA_ID AS [Supplier Code],
									CM.Category_Name AS [Supplier Group],
									ISNULL(SMDIST.Supplier_Name,'') AS [Distributor Name],

									SCMDIST.City_Name AS [Distributor City],
									SSM.Contact_Person AS [Contact Person],
									SSM.Designation,
									SSM.CNIC_No AS [CNIC],

									SSM.Address1,
									SSM.Address2,
									SCM.City_Name AS [City],

									SSM.Mobile_No AS [Mobile No.],
									SSM.Phone_No AS [Phone No.],
									SSM.Fax_No AS [Fax No.],

									SSM.Email AS [Primary Email],
									SSM.Secondary_Email [Secondary Email],
									ISNULL((SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To),SSM.Supplier_Name) AS [Sent To],

									FORMAT(PSAM.Send_Date,'dd/MM/yyyy') AS [Sent To Date],
									CASE WHEN SSM.Is_last_Approval = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Finally Approved],
									AMRR.Reason_Name AS [Pending Action],
									STVC.Vendor_Category_Name AS [Supplier Category],
									STVT.Vendor_Type_Name AS [Supplier Type],

									SSM.Make_ID AS [Prepared_By],
									FORMAT(SSM.Make_Date, 'dd/MM/yyyy') AS [Prepared Date],
									
									STRS.Registration_Status_Name AS [Registration Status],
									SSM.NTR_No AS [NTR No.],
									SSM.Sales_Tax_No AS [Sales Tax No.],
									CASE WHEN SSM.IsActive =  1 THEN 'Active' Else 'Cancelled' End as [Status]
									,SBM.Branch_Name as [Branch Name]

									FROM Supplier_Request_Master SSM

									LEFT OUTER JOIN SETUP_CITY_MASTER SCM ON SCM.City_ID = SSM.City_ID

									LEFT OUTER JOIN SETUP_TAX_VENDOR_CATEGORY STVC ON STVC.Vendor_Category_ID = SSM.Vendor_Category_ID

									LEFT OUTER JOIN SETUP_TAX_VENDOR_TYPE STVT ON STVT.Vendor_Type_ID = SSM.Vendor_Type_ID

									LEFT JOIN SUPPLIER_REQUEST_DISTRIBUTOR_MAPPING SMM ON SMM.Supplier_Request_Master_ID = SSM.Supplier_Request_Master_ID

									LEFT JOIN Supplier_Request_Master SMDIST ON SMDIST.Supplier_Request_Master_ID = SMM.Distributor_ID

									LEFT OUTER JOIN SETUP_CITY_MASTER SCMDIST ON SCMDIST.City_ID = SMDIST.City_ID

									LEFT OUTER JOIN SETUP_TAX_REGISTRATION_STATUS STRS ON STRS.Registration_Status_ID = SSM.Registration_Status_ID
									
									INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST PSAM				ON PSAM.Supplier_Request_Master_ID = SSM.Supplier_Request_Master_ID AND Form_ID = 25

									INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID

									LEFT OUTER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = SSM.Property_ID

									LEFT JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = SSM.SupplierOverGroupID

									WHERE 1=1

									AND (SSM.Supplier_Name LIKE '%' + @supplierName + '%' OR @supplierName = '-1')

									AND (SSM.COA_ID LIKE '%' + @Supplier_COA_Code + '%' OR @Supplier_COA_Code = '-1')

									AND (SSM.User_ID LIKE '%' + @User_ID + '%' OR @User_ID = '-1')

									AND (SSM.Make_ID = @PreparedBy OR @PreparedBy = '' OR @PreparedBy IS NULL)

									AND (SSM.Transaction_Id LIKE '%' + @TransactionId + '%' OR @TransactionId = '-1')

									AND (PSAM.Sent_To = @LastSentTo OR @LastSentTo = '' OR @LastSentTo IS NULL)

									AND (SSM.IsActive = @Status OR @Status = '-1')

									AND (CAST(SSM.Is_Last_Approval AS NVARCHAR) = @LastApproved OR @LastApproved = '-1')

									AND (SSM.NTR_No LIKE '%' + @NTNo + '%' OR @NTNo = '-1')

									AND (SSM.Email LIKE '%' + @PrimaryEmail + '%' OR @PrimaryEmail = '-1')

									AND (CONVERT(DATE,SSM.Make_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
									
									AND (PSAM.Reason_ID = @PendingAction OR @PendingAction = '-1')

									AND (SSM.Property_ID = @Property_Id OR @Property_Id = -1)	
									--AND (SSM.Company_ID = @Company_Id OR @Company_Id = -1)

									AND PSAM.System_Activity_ID = (
																						SELECT MAX(System_Activity_ID) 
																						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST                                                                   
																						WHERE SSM.Supplier_Request_Master_ID = Supplier_Request_Master_ID                                             
																						AND Form_ID = 25
																						AND ActivityType_ID <> 18
																						GROUP BY Supplier_Request_Master_ID
																	)	

									)
								
									SELECT * FROM DATA dd 
									ORDER BY dd.[Supplier Name]
END