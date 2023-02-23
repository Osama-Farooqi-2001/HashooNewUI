IF OBJECTPROPERTY(object_id('SP_GET_F_CODE_FOR_GATEPASS_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_F_CODE_FOR_GATEPASS_APPROVAL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Functional Code For Gate Pass Approval.
AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-07-2018      ZA			  Created.     
                
</ChangeLog>

*******************************************************************************
*/

	
CREATE PROCEDURE [dbo].[SP_GET_F_CODE_FOR_GATEPASS_APPROVAL]
(
  @p_Form_ID            INT
 ,@p_Property_ID        INT 
 ,@p_Approval_Sequence  INT
 ,@GatePassID           nvarchar(100)
 ,@Is_Returnable		bit=null
 ,@Issue_Type			char(2)='-1'
)
 
AS

  BEGIN --1

  

          SELECT sepm.Employee_ID ,sepm.First_Name + CASE WHEN Middle_Name = '' OR Middle_Name IS NULL THEN ' ' ELSE +' '+ Middle_Name +' ' END + Last_Name as Employee_Name,srah.Is_Last_Approval, ftm.Designation
		  ,sepm.Email
		  FROM Gatepass_Workflow_Setup srah
			LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = srah.F_Code
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID AND sepm.Branch_Id = @p_Property_ID AND sepm.IsActive = 1
			LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON ftm.F_Code = smcm.F_Code AND ftm.IsActive = 1
		  WHERE 1=1
		  AND Form_ID = @p_Form_ID
		  AND Property_ID = @p_Property_ID
		  AND Approval_Sequence = @p_Approval_Sequence
		  AND Is_Active = 1
		  AND sepm.isactive = 1
		  AND (srah.Is_Returnable = @Is_Returnable or @Is_Returnable is null)
		  AND (srah.Issue_Type = @Issue_Type or @Issue_Type='-1')

		  select sepm.Email + ';' + sepm1.Email as InitiatorHODEmail
		  from Gatepass_Master gpm 
		  LEFT join SETUP_EMPLOYEE_PERSONAL_MASTER sepm on gpm.Created_By_ID = sepm.Employee_ID
		  LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm1 on sepm1.Employee_ID=  gpm.Approval1_By_ID
		  where 1=1
		  and gpm.Transaction_ID=  @GatePassID
		  AND (gpm.Is_Returnable = @Is_Returnable or @Is_Returnable is null)
		  AND (gpm.Issue_Type = @Issue_Type or @Issue_Type='-1')

   END --1