IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SEARCH_FILTER_ISSUE_REQUEST_PRCLONE_BY_ITEM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SEARCH_FILTER_ISSUE_REQUEST_PRCLONE_BY_ITEM
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Search PR Item By Item Name.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_SEARCH_FILTER_ISSUE_REQUEST_PRCLONE_BY_ITEM]
(	
		@p_Store_ID					INT -- 2nd Level Category
	,   @p_Required_Type			NVARCHAR(2)
	,   @p_Department_ID			INT
	,   @p_branch_ID				INT
	,	@p_Item_Name				NVARCHAR(100)
	,	@p_Item_ID					NVARCHAR(100)
)
 
AS
  BEGIN --1
   
	DECLARE  @ItemCategory_ID   INT

	IF @p_Item_ID = ''
	BEGIN
		SET @p_Item_ID = '-1'
	END
	
	IF @p_Item_Name = '' 
	
	BEGIN
		SET @ItemCategory_ID = -1
	END
	
	ELSE
	
	BEGIN
		SELECT @ItemCategory_ID = ISM.Category_ID

		FROM INVENTORY_setup_item_master ISM
		WHERE 1=1
		AND		ISM.Name		=		@p_Item_Name
	END

	SELECT DISTINCT MR.Issue_Request_ID
,	0 AS Status_ID
,	MR.Issue_Request_ID
,	MR.Transaction_ID
,	MR.Make_Date

	FROM

	mrr_master MR
	INNER JOIN mrr_detail ISM ON ISM.Issue_Request_ID = MR.Issue_Request_ID AND MR.Required_For_ID = @p_Department_ID AND MR.Required_For_Type = @p_Required_Type
	INNER JOIN INVENTORY_setup_item_master SM ON ISM.Item_ID = SM.Item_ID

	WHERE 1=1

	AND		MR.Property_ID						=				@p_branch_ID
	AND		MR.Store_ID							=				@p_Store_ID
	AND		(SM.Item_ID							=				@p_Item_ID				OR				@p_Item_ID = '-1')

	ORDER BY MR.Issue_Request_ID DESC

END --1