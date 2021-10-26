IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_GET_ALL_BRANCHES'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_GET_ALL_BRANCHES
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- 
AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-06-2021      ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_GET_ALL_BRANCHES] 
 

AS 

			SELECT 
			Branch_ID
		,	Branch_Name 
			FROM SETUP_BRANCH_MASTER
			WHERE 1=1
			AND IsActive = 1
			ORDER BY 2	