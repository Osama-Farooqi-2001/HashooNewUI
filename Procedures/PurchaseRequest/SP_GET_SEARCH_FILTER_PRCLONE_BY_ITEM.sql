IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SEARCH_FILTER_PRCLONE_BY_ITEM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SEARCH_FILTER_PRCLONE_BY_ITEM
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

CREATE PROCEDURE [dbo].[SP_GET_SEARCH_FILTER_PRCLONE_BY_ITEM]
(	
	    @p_Department_ID			INT
	,   @p_branch_ID				INT
	,	@p_Item_Name				NVARCHAR(100)
)	
 
AS
  BEGIN --1
   
	DECLARE   @SecondlevelCatName Nvarchar(Max)
	,		  @ItemCategory_ID   INT
	
	--SELECT @SecondlevelCatName = s.Category_Name
	--FROM SETUP_CATEGORY_MASTER  s
	--WHERE 1=1
	--AND Category_ID = @p_SecondLevelCategoryID
	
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

	SELECT DISTINCT TOP(50) AMR.Administrative_Material_Requisition_ID
,	0 AS Status_ID
,	AMR.Administrative_Material_Requisition_ID
,	AMR.Transaction_ID
,	AMR.Prepared_Date
,	AMRT.AMR_Type_Name
,	SCM.Category_Name AS SecondLevelCategoryName

	FROM

	ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
	INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL ISM ON ISM.Administrative_Material_Requisition_ID = AMR.Administrative_Material_Requisition_ID
	INNER JOIN INVENTORY_setup_item_master SM ON ISM.Item_ID = SM.Item_ID
	INNER JOIN SETUP_AMR_TYPE_MASTER AMRT ON AMRT.AMR_Type_ID = AMR.AMR_Type_ID
	INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
	INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID

	WHERE 1=1

	AND		AMR.BranchID				=				@p_branch_ID
	AND		AMR.Department_ID			=				@p_Department_ID
	AND		(SM.Name					=				@p_Item_Name OR @p_Item_Name			=			'')
	ORDER BY AMR.Administrative_Material_Requisition_ID DESC
	
END --1