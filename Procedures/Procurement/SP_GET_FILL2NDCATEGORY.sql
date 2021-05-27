IF OBJECTPROPERTY(object_id('SP_GET_FILL2NDCATEGORY'), N'IsProcedure') = 1
DROP PROCEDURE [SP_GET_FILL2NDCATEGORY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Fill 2ND Category
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       01-01-2018      ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_FILL2NDCATEGORY]

AS
BEGIN

	SELECT 
	Category_ID
  ,	Category_Name + ' (' + Category_Code + ') ' AS Category_Name
  
	FROM SETUP_CATEGORY_MASTER
    WHERE Root_Category_ID <> 0 
	AND Root_Category_ID 
	NOT IN (
				SELECT Category_ID 
				FROM SETUP_CATEGORY_MASTER 
				WHERE 1=1 
				AND Root_Category_ID <> 0
			)

END