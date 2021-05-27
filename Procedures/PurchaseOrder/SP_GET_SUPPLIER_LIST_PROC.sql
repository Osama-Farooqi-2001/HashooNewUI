IF OBJECTPROPERTY(object_id('SP_GET_SUPPLIER_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SUPPLIER_LIST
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
--- exec SP_PURCHASE_ORDER_SOURCE_VALIDATION 'AMR141500028' 

CREATE PROCEDURE [dbo].[SP_GET_SUPPLIER_LIST] 
  
AS
  
SELECT   SSM.Supplier_ID   
		 ,SSM.Supplier_Code
		 ,SSM.Supplier_Name  
		 ,ISNULL(SSM.User_ID,'') 'Supplier_User_ID'
		 ,SSM.Contact_Person
		 ,SSM.Address1 
		 ,SSM.Phone_No
		 ,SSM.Email
		 ,SSM.Sales_Tax_No
		 ,SSM.NTR_No
	FROM dbo.setup_supplier_master SSM
    WHERE 1=1
	AND IsActive = 1
	Order by Supplier_Name
	 


