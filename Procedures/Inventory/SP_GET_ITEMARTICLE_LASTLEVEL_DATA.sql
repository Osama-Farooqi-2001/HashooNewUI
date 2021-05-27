IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMARTICLE_LASTLEVEL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMARTICLE_LASTLEVEL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Item Article Last Level Details
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        14-12-2017       ZA  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMARTICLE_LASTLEVEL_DATA]

	@Root_Category_Id int
AS
BEGIN


	SELECT 
	Root_category_id 
	FROM SETUP_CATEGORY_MASTER 
	WHERE
	Root_category_id	= @Root_Category_Id


END