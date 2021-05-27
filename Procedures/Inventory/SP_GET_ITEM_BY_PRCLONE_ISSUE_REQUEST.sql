IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEM_BY_PRCLONE_ISSUE_REQUEST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEM_BY_PRCLONE_ISSUE_REQUEST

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

CREATE PROCEDURE [dbo].[SP_GET_ITEM_BY_PRCLONE_ISSUE_REQUEST]
(
        @p_Property_ID					INT
	,	@p_Department_ID				INT
	,	@p_Store_ID						INT
)
 
AS

BEGIN --1

	SELECT DISTINCT ISM.Name AS Item_Name
,	ID.Item_ID
	FROM mrr_master IR
	LEFT JOIN mrr_detail ID ON ID.Issue_Request_ID = IR.Issue_Request_ID
	LEFT JOIN INVENTORY_setup_item_master ISM ON ID.Item_ID = ISM.Item_ID
	WHERE 1=1
	AND IR.Property_ID						=				@p_Property_ID
	AND IR.Requested_By_Department			=				@p_Department_ID
	AND IR.Store_ID							=				@p_Store_ID

END --1