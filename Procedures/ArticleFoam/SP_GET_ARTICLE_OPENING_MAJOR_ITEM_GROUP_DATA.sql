IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ARTICLE_OPENING_MAJOR_ITEM_GROUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ARTICLE_OPENING_MAJOR_ITEM_GROUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Article Opening Major/Item Group Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       25-02-2019       MO			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ARTICLE_OPENING_MAJOR_ITEM_GROUP_DATA]
@Category_ID NVARCHAR(20)
,@SelecttionMode NVARCHAR(20)
AS
BEGIN

		IF @SelecttionMode = 1
		BEGIN
			SELECT DISTINCT SCM.Category_Name, SCM.Category_ID, SCM.Category_Code
			FROM SETUP_CATEGORY_MASTER CM
			--INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
			INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
			INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
			WHERE 1 = 1
				  --AND ISM.Is_Active = 1
				  AND SCMM.Category_ID = @Category_ID
				  ORDER BY 1 ASC
		END
		ELSE
		BEGIN
			SELECT DISTINCT CM.Category_Name, CM.Category_ID, CM.Category_Code
			FROM SETUP_CATEGORY_MASTER CM --INVENTORY_setup_item_master ISM 
			--INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = ISM.Category_ID
			INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
			INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = SCM.Root_Category_ID
			WHERE 1 = 1
				  --AND ISM.Is_Active = 1
				  AND SCM.Category_ID = @Category_ID
				  ORDER BY 1 ASC
		END
END
