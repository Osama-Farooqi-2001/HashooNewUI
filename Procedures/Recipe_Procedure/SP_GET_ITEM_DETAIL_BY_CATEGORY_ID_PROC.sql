IF OBJECTPROPERTY(object_id('SP_GET_ITEM_DETAIL_BY_CATEGORY_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_DETAIL_BY_CATEGORY_ID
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


CREATE PROCEDURE [dbo].[SP_GET_ITEM_DETAIL_BY_CATEGORY_ID](
  @p_Category_ID           INT
  
)
 
AS
 
  BEGIN --1
      SELECT Item_ID,Name
	  FROM INVENTORY_setup_item_master
	  WHERE 1=1
	  AND Category_ID = @p_Category_ID
	  AND Is_Active = 1
	  Order by name
		    
   END --1