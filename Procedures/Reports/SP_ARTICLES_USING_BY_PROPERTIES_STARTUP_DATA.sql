IF OBJECTPROPERTY(OBJECT_ID('SP_ARTICLES_USING_BY_PROPERTIES_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ARTICLES_USING_BY_PROPERTIES_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get startup data of articles using by proprties.

ZA = ZUHAIR ALI

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-07-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE  PROCEDURE [dbo].[SP_ARTICLES_USING_BY_PROPERTIES_STARTUP_DATA]

AS
BEGIN

		SELECT 
		Warehouse_ID
	,	Warehouse_Name 
		FROM setup_warehouse_master
		WHERE 1=1
		AND IsActive = 1
		ORDER BY 2

		SELECT
		Branch_ID,
		Branch_Name
		FROM SETUP_BRANCH_MASTER
		WHERE 1=1
		AND IsActive = 1
		ORDER BY Branch_Name
		
END