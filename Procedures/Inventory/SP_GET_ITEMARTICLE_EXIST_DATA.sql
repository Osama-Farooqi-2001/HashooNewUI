IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMARTICLE_EXIST_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMARTICLE_EXIST_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Item Article Details
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        14-12-2017       ZA  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMARTICLE_EXIST_DATA]

	@Item_Id varchar(50)
AS
BEGIN


	SELECT 
	Count(*) Count 
	FROM 
	Inventory_setup_Item_master 
	WHERE 1=1
	AND Item_ID = @Item_Id


END