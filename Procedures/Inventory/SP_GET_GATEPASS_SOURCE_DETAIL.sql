IF OBJECTPROPERTY(object_id('SP_GET_GATEPASS_SOURCE_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE [SP_GET_GATEPASS_SOURCE_DETAIL]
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

CREATE PROCEDURE [dbo].[SP_GET_GATEPASS_SOURCE_DETAIL]
(
   @GatePass_ID as bigint
  
)
AS
BEGIN
 
 select im.Transaction_ID,sdm.Name as DepartmentNmae
 from Gatepass_Source_Detail gsd
 LEFT JOIN ISSUE_MASTER im ON im.Transaction_ID = gsd.Issue_ID
 LEFT JOIN SETUP_DEPARTMENT_MASTER	sdm on sdm.Department_ID=  im.Issue_ID
 where 1=1
 and Gatepass_ID = @GatePass_ID
END




