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
,	@p_OperationMode	NVARCHAR(25)
,	@p_Transaction_Id	NVARCHAR(30)

)
AS	
 BEGIN
		IF @p_OperationMode = 'Add'
		BEGIN

		SELECT  SSM.Supplier_ID,SSM.Supplier_Name
		FROM Supplier_Request_Master SSM 
		WHERE 1=1		   
		AND LOWER(User_ID) =  LOWER(@p_SupplierUserId)  

		END

		IF @p_OperationMode = 'Edit'
		BEGIN

		SELECT  SSM.Supplier_ID,SSM.Supplier_Name
		FROM Supplier_Request_Master SSM 
		WHERE 1=1		   
		AND LOWER(User_ID) =  LOWER(@p_SupplierUserId) 
		AND SSM.Transaction_Id <> @p_Transaction_Id

		END
 End

 