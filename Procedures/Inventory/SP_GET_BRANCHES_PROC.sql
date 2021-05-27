IF OBJECTPROPERTY(object_id('SP_GET_BRANCHES'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BRANCHES
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       10-19-2017      AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
-- exec [dbo].[SP_SECURITY_USER_GET_RIGHTS_NEW] 'test'
CREATE PROCEDURE [dbo].[SP_GET_BRANCHES] 
 
 @CompanyId int

AS 

  
   SELECT
    Branch_ID   = Branch_ID
   ,Branch_Name = Branch_Name
   FROM SETUP_BRANCH_MASTER
   WHERE 1=1
   AND IsActive = 1
   AND Company_ID = @CompanyId
   ORDER BY Branch_Name
 