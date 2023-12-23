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
	@Property_ID	INT
AS

BEGIN

	SELECT DISTINCT
		   ISIM.Item_ID + ' | ' + ISIM.Name + ' | ' + ISIM.Description + ' | ' + '0' + ' | ' + ISIM.Measurement_Type AS Item,
		   ISIM.Name AS Item_Name,
		   ISIM.Item_ID

	FROM		INVENTORY_setup_item_master ISIM
	--INNER JOIN	RECEIPT_DETAIL RD ON RD.Item_ID = ISIM.Item_ID
	--INNER JOIN	RECEIPT_MASTER RM ON RM.Receipt_Master_ID = RD.Receipt_Master_ID
	

	WHERE	1=1
	AND		ISIM.Is_Active = 1
	--AND		RM.Is_Active = 1
	--AND		(RM.Checked_By <> '' OR RM.Checked_By IS NOT NULL)
	--AND		RM.Branch_ID = @Property_ID
	
	UNION ALL

			SELECT DISTINCT
		   GPA.SubArticleId + ' | ' + GPA.SubArticleName + ' | ' + '' + ' | ' + '0' + ' | ' + GPA.SubUoM AS Item,
		   GPA.SubArticleName AS Item_Name,
		   GPA.SubArticleId

	FROM		INVENTORY_setup_item_master ISIM
	LEFT JOIN	GatePassArticles GPA ON GPA.RootArticleId = ISIM.Item_ID
	

	WHERE	1=1
	AND		GPA.IsActive = 1
	AND		GPA.PropertyId = @Property_ID

END --1