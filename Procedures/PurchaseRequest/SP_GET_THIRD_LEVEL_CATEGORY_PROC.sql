IF OBJECTPROPERTY(object_id('SP_GET_THIRD_LEVEL_CATEGORY_ISSUE_REQUEST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_THIRD_LEVEL_CATEGORY_ISSUE_REQUEST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_THIRD_LEVEL_CATEGORY_ISSUE_REQUEST](
	@p_Store_ID	int
)
 
AS
	BEGIN --1
	DECLARE @SecondlevelCatName		Nvarchar(Max)
	,		@p_OverGroup_ID			INT

	SELECT @p_OverGroup_ID = Category_ID FROM SETUP_WAREHOUSE_DETAIL WHERE Warehouse_ID = @p_Store_ID

	SELECT @SecondlevelCatName = s.Category_Name
	FROM SETUP_CATEGORY_MASTER  s
	WHERE 1=1
	AND Root_Category_ID <> 0
	AND Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)

	SELECT Category_ID   = Category_ID
	,      Category_Code = Category_Code
	,      Category_Name = Category_Name   
	,      Thirdlevel    = @SecondlevelCatName  
	FROM SETUP_CATEGORY_MASTER	 
	WHERE 1=1
	AND Root_Category_ID <> 0
	AND Root_Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)
	Order by Category_Name
   
END --1