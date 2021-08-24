IF OBJECTPROPERTY(OBJECT_ID('SP_GET_FILL_OVERGROUP_CATEGORY'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_FILL_OVERGROUP_CATEGORY
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Fill 1st Level Categories.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       01-04-2021      ZA			  Created.   
                  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_FILL_OVERGROUP_CATEGORY]

AS
BEGIN

	SELECT 
	Category_ID
  ,	Category_Name AS Category_Name
  
	FROM SETUP_CATEGORY_MASTER
    WHERE Root_Category_ID = 0 
	ORDER BY Category_Name

END