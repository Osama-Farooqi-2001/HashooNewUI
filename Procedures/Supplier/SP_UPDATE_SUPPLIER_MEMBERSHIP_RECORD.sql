IF OBJECTPROPERTY(OBJECT_ID('SP_UPDATE_SUPPLIER_MEMBERSHIP_RECORD'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPDATE_SUPPLIER_MEMBERSHIP_RECORD 
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Membership Record of Supplier.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-01-2023       ZA			  Created.                  

</ChangeLog>
*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_UPDATE_SUPPLIER_MEMBERSHIP_RECORD]
(

  @p_Supplier_User_ID             NVARCHAR(55)
  
)
 
AS
   BEGIN --1
	
		UPDATE	ERPMembership.dbo.aspnet_CustomProfile 
		SET		Email = (SELECT Email FROM setup_supplier_master WHERE User_ID = @p_Supplier_User_ID)
		,		LastUpdatedDate = GETDATE()
		WHERE	UserName = @p_Supplier_User_ID
		AND		User_Type = 'S'

   END --1