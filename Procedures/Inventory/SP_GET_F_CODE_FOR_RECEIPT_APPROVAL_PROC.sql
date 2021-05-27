IF OBJECTPROPERTY(object_id('SP_GET_F_CODE_FOR_RECEIPT_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_F_CODE_FOR_RECEIPT_APPROVAL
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
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_GET_F_CODE_FOR_RECEIPT_APPROVAL](
  @p_Form_ID            INT
 ,@p_Property_ID        INT 
 ,@p_Store_ID           INT
 ,@p_Approval_Sequence  INT 
 ,@p_Is_LastApproval    BIT    
  
)
 
AS
DECLARE @BranchType nvarchar(100)
  BEGIN --1
          SELECT srah.Employee_ID ,sepm.First_Name + ' ' + sepm.Middle_Name + ' ' + sepm.Last_Name AS Employee_Name,srah.Is_LastApproval, sftm.Designation as Designation
		  FROM SETUP_RECEIPT_APPROVAL_HIERARCHY srah
		  INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON srah.Employee_ID = sepm.Employee_ID
		  INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.Employee_ID = sepm.Employee_ID
		  INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER sftm ON sftm.F_Code = secm.F_Code
		  WHERE 1=1
		  AND Form_ID = @p_Form_ID
		  AND Property_ID = @p_Property_ID
		  AND Store_ID    = @p_Store_ID
		  AND Approval_Sequence = @p_Approval_Sequence
		  AND Is_Active = 1
   END --1