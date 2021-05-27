IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMARTICLE_WAREHOUSEID_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMARTICLE_WAREHOUSEID_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Item Article Drop Down Warehouse Id Details
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        13-12-2017       ZA  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMARTICLE_WAREHOUSEID_DATA]

AS
BEGIN

	SELECT 
	Warehouse_ID AS Id
,	Warehouse_Name AS Name 
	FROM 
	setup_warehouse_master 
	ORDER BY 2

END