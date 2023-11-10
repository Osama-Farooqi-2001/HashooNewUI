IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMGROUPBY_MAJORGROUPID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMGROUPBY_MAJORGROUPID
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

CREATE PROCEDURE [dbo].[SP_GET_ITEMGROUPBY_MAJORGROUPID] 

@MajorGroupId INT

AS

BEGIN


	SELECT DISTINCT 
	CM.Category_ID
,	CM.Category_Name
	FROM     dbo.INVENTORY_setup_item_master AS ISM 
	INNER JOIN dbo.SETUP_CATEGORY_MASTER AS CM ON CM.Category_ID = ISM.Category_ID
	INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = CM.Root_Category_ID
	WHERE 1=1
	AND MG.Category_ID = @MajorGroupId
	ORDER BY CM.Category_Name

END


	SELECT DISTINCT 
	CM.Category_ID
,	CM.Category_Name
	FROM     dbo.INVENTORY_setup_item_master AS ISM 
	INNER JOIN dbo.SETUP_CATEGORY_MASTER AS CM ON CM.Category_ID = ISM.Category_ID
	INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = CM.Root_Category_ID
	WHERE 1=1
	AND MG.Category_ID = 81
