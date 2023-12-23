IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_BY_PRCLONE_GATEPASS'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_BY_PRCLONE_GATEPASS

GO
SET ANSI_NULLS ON

GO
SET QUOTED_IDENTIFIER ON

GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Search Clone By Item.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       11-12-2023       ZA			  Created.                  -

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_ITEM_BY_PRCLONE_GATEPASS]
(
        @p_PropertyId					INT
	,	@p_DepartmentId					INT
	,	@p_UserId						NVARCHAR(60)
)
 
AS

BEGIN --1

	SELECT DISTINCT ISM.Name AS Item_Name
,	ID.Item_ID
	FROM Gatepass_Master IR
	LEFT JOIN Gatepass_Item_Detail ID ON ID.Gatepass_ID = IR.Gatepass_ID
	LEFT JOIN INVENTORY_setup_item_master ISM ON ID.Item_ID = ISM.Item_ID
	WHERE 1=1
	AND IR.Property_ID						=				@p_PropertyId
	AND IR.Department_ID					=				@p_DepartmentId
	AND IR.Created_By_ID					=				(SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND User_ID = @p_UserId)

END --1