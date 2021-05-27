IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMARTICLE_FINANCIALCAPEXHEAD_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMARTICLE_FINANCIALCAPEXHEAD_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Item Article Drop Down Financial Capex Head Details
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        13-12-2017       ZA  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMARTICLE_FINANCIALCAPEXHEAD_DATA]

AS
BEGIN

	SELECT 
	
	Financial_Head_ID
,	Financial_Head 
	FROM 
	SETUP_FINANCIAL_HEAD_MASTER 
	ORDER BY 2

END