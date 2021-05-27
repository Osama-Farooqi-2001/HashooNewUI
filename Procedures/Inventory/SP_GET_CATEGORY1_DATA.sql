IF OBJECTPROPERTY(OBJECT_ID('SP_GET_CATEGORY1_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_CATEGORY1_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Category 1 Details
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        08-12-2017       ZA  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_CATEGORY1_DATA]
	@QueryMode int
,	@Warehouse_Id int
AS
BEGIN

IF @QueryMode = 0
BEGIN
	SELECT 
	STCM.Category_ID,
	STCM.Category_Name

	FROM SETUP_CATEGORY_MASTER STCM
	WHERE Root_Category_ID = 0
END

ELSE
BEGIN
	SELECT 	
	STCM.Category_ID,
	STCM.Category_Name,
	Mode = 1

	FROM SETUP_CATEGORY_MASTER STCM
	INNER JOIN SETUP_WAREHOUSE_DETAIL STWD ON STCM.Category_ID = STWD.Category_ID
	WHERE 1=1
	AND STCM.Root_Category_ID = 0
	AND STWD.Warehouse_ID = @Warehouse_Id
END

END