IF OBJECTPROPERTY(object_id('SP_GET_SUPPLIER_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SUPPLIER_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO

AA = Azhar Ayub
ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
   002		 28-03-2018		  ZA			  Paging.
   003		 09-08-2018       MO              Updated.
</ChangeLog>

*******************************************************************************

*/


CREATE PROCEDURE [dbo].[SP_GET_SUPPLIER_DATA]
(		
		@Form_Id				int
	,	@Row_Index				int
	,	@p_BusinessnatureID		bigint
	,	@p_Suppliername			varchar(50)
)

AS	
 BEGIN
		 DECLARE @PageSize   int
		,		@Count		int

		SELECT 
		@PageSize = Page_Size
		FROM SETUP_PAGING_MASTER
		WHERE 
		1 = 1
		AND Form_Id = @Form_Id

;WITH Data AS (

		SELECT 
			ROW_NUMBER() OVER (ORDER BY Supplier_ID) AS SNO		
		,	Supplier_ID
		,	Supplier_Name
		,	Contact_Person 'Contact_Person1'
		,	Designation
		,	CNIC_No
		,	Backup_Contact 'Contact_Person2'
		,	Address1
		,	Address2
		,	Address3
		,	(CASE WHEN SSM.City_ID IS NULL THEN 1 ELSE SSM.City_ID END) 'City_ID'
		,	SCM.City_Name
		,	Postal_Code
		,	Phone_No
		,	Mobile_No
		,	Fax_No
		,	Email
		--,	sbnm.Business_Nature_Name
		,	sbnm.Category_Name as Business_Nature_Name
		,	Sales_Tax_No
		,	NTR_No
		,	(CASE WHEN SSM.Tax_Exempt = 1 THEN 'Yes' ELSE 'No' END) 'Tax_Exempt'
		,	Tax_Exempt_Certificate_No
		,	CONVERT(VARCHAR,Tax_Exempt_Expiry_Date,103) 'Tax_Exempt_Expiry_Date'
		,	Supplier_Type
		,	URL
		,	SSM.COA_ID AS Supplier_Code
		,	SSM.COA_ID
		,	User_ID
		,	(CASE WHEN SSM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive'
		,	SSM.Vendor_Category_ID
		,	STVC.Vendor_Category_Name
		,	SSM.Vendor_Type_ID
		,	STVT.Vendor_Type_Name
		,	SSM.Registration_Status_ID
		,	STRS.Registration_Status_Name
		,	SSM.Supplier_logo
		,	SCT.CreaditDays
		,	SCT.CreditTermID
		--,	sbnm.Business_Nature_ID 
		,	sbnm.Category_ID as Business_Nature_ID
		,	CONVERT(VARCHAR,SSM.Validity_Date,103) 'Validity_Date'
			
			FROM Setup_Supplier_Master SSM 
			LEFT OUTER JOIN Setup_City_Master SCM ON SSM.City_ID=SCM.City_ID 
			LEFT OUTER JOIN SETUP_TAX_REGISTRATION_STATUS STRS ON STRS.Registration_Status_ID = SSM.Registration_Status_ID 
			LEFT OUTER JOIN SETUP_TAX_VENDOR_CATEGORY STVC ON STVC.Vendor_Category_ID =SSM.Vendor_Category_ID 
			LEFT OUTER JOIN SETUP_TAX_VENDOR_TYPE STVT ON STVT.Vendor_Type_ID = SSM.Vendor_Type_ID  
			--LEFT JOIN SETUP_BUSINESS_NATURE_MASTER sbnm ON sbnm.Business_Nature_ID = SSM.Business_Nature_ID 
			LEFT JOIN  SETUP_CATEGORY_MASTER sbnm ON sbnm.Category_ID = SSM.SupplierOverGroupID
			LEFT JOIN SETUP_CREDIT_TERMS SCT ON SCT.CreditTermID = SSM.Credit_Term_ID 
		
		WHERE 1 = 1
		--AND (@p_BusinessnatureID = -1 OR sbnm.Business_Nature_ID = @p_BusinessnatureID)
	    AND (@p_BusinessnatureID = -1 OR SSM.SupplierOverGroupID = @p_BusinessnatureID)
		AND Supplier_Name LIKE '%'+ @p_Suppliername +'%'			
	)

	SELECT * FROM Data
	WHERE 1 = 1

	AND SNO BETWEEN '' + CONVERT(VARCHAR,@Row_Index) + '' AND '' + CONVERT(VARCHAR,@Row_Index+@PageSize) + ''

	ORDER BY Supplier_Name ASC

	SELECT COUNT(Supplier_ID)
	
	FROM Setup_Supplier_Master SSM 
	LEFT OUTER JOIN Setup_City_Master SCM ON SSM.City_ID=SCM.City_ID 
	LEFT OUTER JOIN SETUP_TAX_REGISTRATION_STATUS STRS ON STRS.Registration_Status_ID = SSM.Registration_Status_ID 
	LEFT OUTER JOIN SETUP_TAX_VENDOR_CATEGORY STVC ON STVC.Vendor_Category_ID =SSM.Vendor_Category_ID 
	LEFT OUTER JOIN SETUP_TAX_VENDOR_TYPE STVT ON STVT.Vendor_Type_ID = SSM.Vendor_Type_ID  
	--LEFT JOIN SETUP_BUSINESS_NATURE_MASTER sbnm ON sbnm.Business_Nature_ID = SSM.Business_Nature_ID 
	LEFT JOIN  SETUP_CATEGORY_MASTER sbnm ON sbnm.Category_ID = SSM.SupplierOverGroupID
	LEFT JOIN SETUP_CREDIT_TERMS SCT ON SCT.CreditTermID = SSM.Credit_Term_ID 
	WHERE 1 = 1
		   
	--AND (@p_BusinessnatureID = -1 OR sbnm.Business_Nature_ID = @p_BusinessnatureID)
	 AND (@p_BusinessnatureID = -1 OR SSM.SupplierOverGroupID = @p_BusinessnatureID)
	AND SSM.Supplier_Name LIKE '%'+ @p_Suppliername +'%'
	
	SELECT Page_Size
	FROM SETUP_PAGING_MASTER
	WHERE 1=1
	AND Form_Id = @Form_Id

 END

 