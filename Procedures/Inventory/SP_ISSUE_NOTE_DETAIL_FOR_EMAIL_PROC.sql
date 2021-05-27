IF OBJECTPROPERTY(object_id('SP_ISSUE_NOTE_DETAIL_FOR_EMAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_NOTE_DETAIL_FOR_EMAIL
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
Create PROCEDURE [dbo].[SP_ISSUE_NOTE_DETAIL_FOR_EMAIL]
   
    @Transaction_ID    	         Nvarchar(255)
   
AS
  BEGIN --1
       SELECT  DISTINCT             stuff((
															SELECT  ' | ' + inv.name	+  '  '   + Convert(nvarchar(100),dd.Quantity)  
															FROM  ISSUE_DETAIL dd
															LEFT JOIN INVENTORY_setup_item_master inv ON inv.Item_ID= dd.Item_ID
															WHERE 1=1
															AND dd.Transaction_ID = ID.Transaction_ID-- 'HHLIN1920000177'
															 
															 
															for xml path('')
															  ),1,1,'')   as Item_name
	   
	   
	 
	   FROM ISSUE_DETAIL ID
	   INNER JOIN INVENTORY_setup_item_master inv ON inv.Item_ID= id.Item_ID
	   WHERE 1=1  
	   and Transaction_ID=  @Transaction_ID 
  END --1