IF OBJECTPROPERTY(OBJECT_ID('SP_ITEM_DETAIL_DATA_GATE_PASS'), N'IsProcedure') = 1
DROP PROCEDURE SP_ITEM_DETAIL_DATA_GATE_PASS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Item Detail Data Gate Pass.
AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       01-08-2018       ZA			  Created.                  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ITEM_DETAIL_DATA_GATE_PASS] 

AS

BEGIN

	SELECT 
		   ISIM.Item_ID + ' | ' + ISIM.Name + ' | ' + ISIM.Description + ' | ' + '0' + ' | ' + ISIM.Measurement_Type AS Item,
		   ISIM.Name AS Item_Name,
		   ISIM.Item_ID

	FROM	INVENTORY_setup_item_master ISIM 
	WHERE	1=1
	AND		ISIM.Is_Active = 1
	ORDER BY 
			Item_ID
		,	Name

END --1