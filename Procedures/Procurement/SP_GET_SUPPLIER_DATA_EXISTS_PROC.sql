IF OBJECTPROPERTY(object_id('SP_GET_SUPPLIER_DATA_EXISTS'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SUPPLIER_DATA_EXISTS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
-- exec [dbo].[SP_AMR_MASTER_GET_DATA] 1,'khwaja.rafid'
CREATE PROCEDURE [dbo].[SP_GET_SUPPLIER_DATA_EXISTS]
(	
	 
	@p_Suppliername     nvarchar(50)
,	@p_OperationMode	NVARCHAR(25)
,	@p_Transaction_Id	NVARCHAR(30)
)
AS	
 BEGIN

	IF @p_OperationMode = 'Add'
	BEGIN
		 SELECT  SSM.Supplier_ID,SSM.Supplier_Name
		 FROM Supplier_Request_Master SSM 
		 LEFT OUTER JOIN Setup_City_Master SCM ON SSM.City_ID=SCM.City_ID 
		 LEFT OUTER JOIN SETUP_TAX_REGISTRATION_STATUS STRS ON STRS.Registration_Status_ID = SSM.Registration_Status_ID 
		 LEFT OUTER JOIN SETUP_TAX_VENDOR_CATEGORY STVC ON STVC.Vendor_Category_ID =SSM.Vendor_Category_ID 
		 LEFT OUTER JOIN SETUP_TAX_VENDOR_TYPE STVT ON STVT.Vendor_Type_ID = SSM.Vendor_Type_ID  
		 LEFT JOIN SETUP_BUSINESS_NATURE_MASTER sbnm ON sbnm.Business_Nature_ID = SSM.Business_Nature_ID 
		 LEFT JOIN SETUP_CREDIT_TERMS SCT ON SCT.CreditTermID = SSM.Credit_Term_ID 
		 WHERE 1=1		   
		 AND LOWER(Supplier_Name) =  LOWER(@p_Suppliername)  
	END

	IF @p_OperationMode = 'Edit'
	BEGIN

		 SELECT  SSM.Supplier_ID,SSM.Supplier_Name
		 FROM Supplier_Request_Master SSM 
		 LEFT OUTER JOIN Setup_City_Master SCM ON SSM.City_ID=SCM.City_ID 
		 LEFT OUTER JOIN SETUP_TAX_REGISTRATION_STATUS STRS ON STRS.Registration_Status_ID = SSM.Registration_Status_ID 
		 LEFT OUTER JOIN SETUP_TAX_VENDOR_CATEGORY STVC ON STVC.Vendor_Category_ID =SSM.Vendor_Category_ID 
		 LEFT OUTER JOIN SETUP_TAX_VENDOR_TYPE STVT ON STVT.Vendor_Type_ID = SSM.Vendor_Type_ID  
		 LEFT JOIN SETUP_BUSINESS_NATURE_MASTER sbnm ON sbnm.Business_Nature_ID = SSM.Business_Nature_ID 
		 LEFT JOIN SETUP_CREDIT_TERMS SCT ON SCT.CreditTermID = SSM.Credit_Term_ID 
		 WHERE 1=1		   
		 AND LOWER(Supplier_Name) =  LOWER(@p_Suppliername) 
		 AND SSM.Transaction_Id <> @p_Transaction_Id

	END

END