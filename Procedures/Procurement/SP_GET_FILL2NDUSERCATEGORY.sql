IF OBJECTPROPERTY(object_id('SP_GET_FILL2NDUSERCATEGORY'), N'IsProcedure') = 1
DROP PROCEDURE [SP_GET_FILL2NDUSERCATEGORY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Fill 2ND Level User Category.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       16-02-2018      ZA			  Created.   
                  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_FILL2NDUSERCATEGORY]

AS
BEGIN

	SELECT 
	Category_ID
  ,	Category_Name AS Category_Name
  
	FROM SETUP_CATEGORY_MASTER
    WHERE Root_Category_ID <> 0 
	AND Root_Category_ID 
	NOT IN (
				SELECT Category_ID 
				FROM SETUP_CATEGORY_MASTER 
				WHERE 1=1 
				AND Root_Category_ID <> 0
			)
 Order by Category_Name

END