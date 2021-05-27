IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PROPERTY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PROPERTY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Property Details
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        12-12-2017       ZA  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PROPERTY_DATA]

	@CompanyId		int

AS
BEGIN


	SELECT 
	STBM.Branch_ID,
	STBM.Branch_Name

	FROM SETUP_BRANCH_MASTER STBM
	WHERE 
	1=1
	AND IsActive = 1
	AND Company_ID = @CompanyId
	ORDER BY STBM.Branch_Name



	SELECT Category_ID,Category_Name
	FROM SETUP_CATEGORY_MASTER
	WHERE 1=1
	AND Root_Category_ID = 0
END