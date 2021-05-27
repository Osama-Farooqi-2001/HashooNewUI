IF OBJECTPROPERTY(object_id('SP_PO_MASTER_UPDATE_IS_LAST_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_PO_MASTER_UPDATE_IS_LAST_APPROVAL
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
CREATE PROCEDURE [dbo].[SP_PO_MASTER_UPDATE_IS_LAST_APPROVAL]
(
	 
	@Is_last_Approval					bit = NULL
	,@p_PO_ID int
)


AS 
  BEGIN
		  
			BEGIN 
			   UPDATE PURCHASE_ORDER_MASTER
				SET Is_last_Approval = @Is_last_Approval
					 
				WHERE 1=1
	            AND	Purchase_Order_ID = @p_PO_ID
			END	 
		 
  END
		 
 
