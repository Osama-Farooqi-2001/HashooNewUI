IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMARTICLE_GETCATEGORYCODE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMARTICLE_GETCATEGORYCODE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Item Article Get Category Code
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        13-12-2017       ZA	Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMARTICLE_GETCATEGORYCODE]
	@Category_Code VARCHAR(50)
AS
BEGIN

DECLARE @Case1 INT
,@Code VARCHAR(50)
,@Category_Id INT

	SELECT @Category_Id = Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Category_Code = @Category_Code
	SELECT @Case1 = SUBSTRING(MAX(Item_ID),10,1000) FROM INVENTORY_setup_item_master WHERE Category_ID = @Category_Id
	SET @Case1 = @Case1 + 1

	IF @Case1 >= 0 AND  @Case1 <= 9 
	BEGIN

	SET @Code = '000'+ CAST(@Case1 AS VARCHAR)

	END

	ELSE IF @Case1 > 9 AND @Case1 <= 99
	BEGIN

	SET @Code = '00'+ CAST(@Case1 AS VARCHAR)

	END

	ELSE IF @Case1 > 99 AND @Case1 <= 999
	BEGIN

	SET @Code = '0' + CAST(@Case1 AS VARCHAR)
	
	END

	ELSE IF @Case1 > 999

	BEGIN

	SET @Code = CAST(@Case1 AS VARCHAR)

	END

	SELECT @Code AS Code

END