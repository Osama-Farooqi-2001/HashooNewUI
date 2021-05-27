IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ITEMARTICLE_EXPENDITURE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ITEMARTICLE_EXPENDITURE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get Item Article Drop Down Expenditure Details
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        13-12-2017       ZA  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ITEMARTICLE_EXPENDITURE_DATA]

AS
BEGIN


	SELECT 
	
	Expenditure_Type_ID
,	Expenditure_Type_Name 

	FROM 
	SETUP_Expenditure_Type 	
	ORDER BY Expenditure_Type_Name	


END