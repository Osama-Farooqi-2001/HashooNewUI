IF OBJECTPROPERTY(OBJECT_ID('SP_ISSUE_LIST_ITEM_FILTERS_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_LIST_ITEM_FILTERS_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure For getting filters data of gate pass list.
AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-07-2018       ZA			  Created.
           
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ISSUE_LIST_ITEM_FILTERS_DATA]
@OriginType VARCHAR(2)
AS
BEGIN

		SELECT DISTINCT mrd.Item_ID, ism.Name AS Item_Name 
		FROM INVENTORY_setup_item_master ism
		INNER JOIN mrr_detail mrd ON mrd.Item_ID = ism.Item_ID
		WHERE 1=1		
		ORDER BY 2	
END
