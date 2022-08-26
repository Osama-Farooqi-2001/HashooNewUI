IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_SUPPLIER_MASTER_HISTORY_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_SUPPLIER_MASTER_HISTORY_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_SETUP_SUPPLIER_MASTER_HISTORY_REPORT]

	@SPTransaction_ID	NVARCHAR(60),
	@Status				NVARCHAR(3)

AS
BEGIN

		;WITH DATA AS (
							SELECT	
									SSM.COA_ID AS Supplier_Code,
									SSM.Transaction_Id AS [Transaction Id],
									SSM.Secondary_Email [Secondary Email],
									SSM.Supplier_ID,
									SSM.Make_ID AS [Prepared_By],
									SSM.Make_Date AS [Prepared Date],
									SSM.Supplier_Name,
									ISNULL(SMDIST.Supplier_Name,'') AS [Distributor Name],
									SCMDIST.City_Name AS [Distributor City],
									SSM.Contact_Person,
									SSM.Designation,
									SSM.CNIC_No,
									SSM.Address1,
									SSM.Address2,
									SCM.City_Name,
									SSM.Mobile_No,
									SSM.Phone_No,
									SSM.Fax_No,
									SSM.Email,
									STVC.Vendor_Category_Name,
									STVT.Vendor_Type_Name,
									STRS.Registration_Status_Name,
									SSM.NTR_No AS NTN,
									SSM.Sales_Tax_No,
									SSM.URL,
									SSM.User_ID,
									ISNULL(SSM.Jaggaer_Code,'') AS [Jaggaer Code],
									SSM.[Versioning],	
									
									ISNULL((SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To), SSM.User_ID) AS Sent_To_UserName,

									CASE WHEN SSM.IsActive =  1 THEN 'Active' Else 'Cancelled' End as [IsActive]

									FROM SETUP_SUPPLIER_MASTER_HISTORY SSM

									LEFT OUTER JOIN SETUP_CITY_MASTER SCM ON SCM.City_ID = SSM.City_ID

									LEFT OUTER JOIN SETUP_TAX_VENDOR_CATEGORY STVC ON STVC.Vendor_Category_ID = SSM.Vendor_Category_ID

									LEFT OUTER JOIN SETUP_TAX_VENDOR_TYPE STVT ON STVT.Vendor_Type_ID = SSM.Vendor_Type_ID

									LEFT JOIN SUPPLIER_DISTRIBUTOR_MAPPING SMM ON SMM.Supplier_ID = SSM.Supplier_ID

									LEFT JOIN setup_supplier_master SMDIST ON SMDIST.Supplier_ID = SMM.Distributor_ID

									LEFT OUTER JOIN SETUP_CITY_MASTER SCMDIST ON SCMDIST.City_ID = SMDIST.City_ID

									LEFT OUTER JOIN SETUP_TAX_REGISTRATION_STATUS STRS ON STRS.Registration_Status_ID = SSM.Registration_Status_ID
									
									INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP PSAM				ON PSAM.Transaction_ID = SSM.Supplier_ID AND Form_ID = 25													

									INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID

									WHERE 1=1


									AND (SSM.Transaction_Id LIKE '%' + @SPTransaction_ID + '%' OR @SPTransaction_ID = '-1')

								
									AND (SSM.IsActive = @Status OR @Status = '-1')

									
									AND PSAM.System_Activity_ID = (
																			SELECT MAX(System_Activity_ID) 
																			FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP                                                                   
																			WHERE SSM.Supplier_ID = Transaction_ID                                             
																			AND Form_ID = 25
																			AND ActivityType_ID <> 18
																			GROUP BY Transaction_ID
																	)	

									)

								
								SELECT * FROM DATA dd 
								
								ORDER BY dd.Supplier_Name
END