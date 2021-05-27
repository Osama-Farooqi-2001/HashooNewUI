IF OBJECTPROPERTY(object_id('SP_CHECK_ISSUE_NOTE_ITEM_DETAIL_DUPLICATION'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHECK_ISSUE_NOTE_ITEM_DETAIL_DUPLICATION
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
CREATE PROCEDURE [dbo].[SP_CHECK_ISSUE_NOTE_ITEM_DETAIL_DUPLICATION]
(
	 
	@Transaction_ID  					varchar(100), 
	@Item_ID         					varchar(100) 
	 
	 
	 
)

AS
	BEGIN --1
		 SELECT Item_ID
		 FROM ISSUE_DETAIL
		 WHERE 1=1
		 AND Transaction_ID  = @Transaction_ID
		 AND Item_ID = @Item_ID
	END --1
