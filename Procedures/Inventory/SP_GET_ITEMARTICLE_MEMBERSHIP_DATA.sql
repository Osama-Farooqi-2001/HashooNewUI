IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMARTICLE_MEMBERSHIP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMARTICLE_MEMBERSHIP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Item Article Drop Down Membership Details
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        13-12-2017       ZA  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMARTICLE_MEMBERSHIP_DATA]

AS
BEGIN

	SELECT 
	MEASURMENT_TYPE_ID
,	MEASURMENT_TYPE_Name 
	FROM SETUP_ITEM_MEASURMENT_TYPE 
	
	ORDER BY 2

END