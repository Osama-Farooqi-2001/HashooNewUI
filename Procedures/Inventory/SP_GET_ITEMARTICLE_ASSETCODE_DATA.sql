IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMARTICLE_ASSETCODE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMARTICLE_ASSETCODE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Item Article Drop Down Asset Code Details
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        13-12-2017       ZA  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMARTICLE_ASSETCODE_DATA]

AS
BEGIN


	SELECT 
	Major_Category_Code + '--' + Minor_Category_Code + '--' +  Sub_Minor_Category_Code AS Asset_Code
,	Major_Category_Description + ' -- ' + Minor_Category_Description + ' -- ' + Sub_Minor_Category_Description AS Asset_Description 
	FROM INVENTORY_SETUP_ASSET_CODE_MASTER 
	ORDER BY Major_Category_Description  
,	Minor_Category_Description 
,	Sub_Minor_Category_Description


END