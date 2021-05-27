IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_BY_PRCLONE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_BY_PRCLONE

GO
SET ANSI_NULLS ON

GO
SET QUOTED_IDENTIFIER ON

GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Search PR Clone By Item.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       10-04-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_BY_PRCLONE]
(
        @p_Property_ID					INT
	,	@p_Department_ID				INT
)
 
AS

BEGIN --1

	SELECT DISTINCT ISM.Name AS Item_Name
,	AMRID.Item_ID
	FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
	LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Administrative_Material_Requisition_ID = AMR.Administrative_Material_Requisition_ID
	LEFT JOIN INVENTORY_setup_item_master ISM ON AMRID.Item_ID = ISM.Item_ID
	WHERE 1=1
	AND AMR.BranchID				=				@p_Property_ID
	AND AMR.Department_ID			=				@p_Department_ID

END --1