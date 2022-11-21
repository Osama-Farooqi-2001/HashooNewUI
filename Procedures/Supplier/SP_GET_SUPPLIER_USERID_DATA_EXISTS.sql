IF OBJECTPROPERTY(object_id('SP_GET_SUPPLIER_USERID_DATA_EXISTS'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SUPPLIER_USERID_DATA_EXISTS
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
CREATE PROCEDURE [dbo].[SP_GET_SUPPLIER_USERID_DATA_EXISTS]
(	
	 
	@p_SupplierUserId     nvarchar(50)
)
AS	
 BEGIN
		select  SSM.Supplier_ID,SSM.Supplier_Name
		 from Supplier_Request_Master SSM 
		  WHere 1=1
		   
		   AND lower(User_ID) =  lower(@p_SupplierUserId)  
 End

 