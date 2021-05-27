IF OBJECTPROPERTY(object_id('SP_GET_DEPARTMENTS'), N'IsProcedure') = 1
DROP PROCEDURE [SP_GET_DEPARTMENTS]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       29-01-2018      ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GET_DEPARTMENTS] 

AS
    	
	SELECT
	Department_ID,
	Name
	FROM 
	SETUP_DEPARTMENT_MASTER
	WHERE 1=1
	AND IsActive = 1
	ORDER BY Name