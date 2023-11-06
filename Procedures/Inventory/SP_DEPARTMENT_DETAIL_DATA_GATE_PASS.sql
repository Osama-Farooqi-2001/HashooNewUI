IF OBJECTPROPERTY(OBJECT_ID('SP_DEPARTMENT_DETAIL_DATA_GATE_PASS'), N'IsProcedure') = 1
DROP PROCEDURE SP_DEPARTMENT_DETAIL_DATA_GATE_PASS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Department Detail Data Gate Pass.
AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-10-2023       ZA			  Created.                  
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DEPARTMENT_DETAIL_DATA_GATE_PASS] 

AS

BEGIN

	SELECT 
		   CONCAT_WS(' | ', DM.Department_ID, DM.Name) AS Department,
		   DM.Name AS Department_Name,
		   DM.Department_ID

	FROM		SETUP_DEPARTMENT_MASTER DM
	ORDER BY	DM.Name

	
END --1