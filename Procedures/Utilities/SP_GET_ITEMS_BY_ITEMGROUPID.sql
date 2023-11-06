IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMS_BY_ITEMGROUPID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMS_BY_ITEMGROUPID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- 

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       11-10-2023       ZA			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMS_BY_ITEMGROUPID] 

@ItemGroupId INT

AS

BEGIN

	SELECT Item_ID, Name 
	FROM INVENTORY_setup_item_master
	WHERE 1=1
	AND Category_ID = @ItemGroupId
	AND Is_Active = 1
	AND (Name <> '' OR Name IS NOT NULL)
	AND (Item_ID <> '' OR Item_ID IS NOT NULL)
	ORDER BY Name
END
