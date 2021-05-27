IF OBJECTPROPERTY(OBJECT_ID('SP_GET_F_CODE_FOR_PAYMENT_ADVICE_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_F_CODE_FOR_PAYMENT_ADVICE_APPROVAL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get approval hierarchy for payment advice
AA = Azhar Ayub
MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-07-2018       MO			  Created. 
   
 _________   ___________    _______		_________________________________________________
   002       14-01-2019       MO			  Add new column in Is_Editable in selection.                  
</ChangeLog>
*******************************************************************************
*/

--SP_GET_F_CODE_FOR_PAYMENT_ADVICE_APPROVAL 116,1,1
CREATE PROCEDURE [dbo].[SP_GET_F_CODE_FOR_PAYMENT_ADVICE_APPROVAL](
  @p_Form_ID            INT
 ,@p_Property_ID        INT 
 ,@p_Approval_Sequence  INT 
 --,@p_Is_Supplier		BIT = NULL
 --,@p_Item_ID			VARCHAR(20) = NULL
)
 
AS
  BEGIN --1
			  SELECT  SEPM.Employee_ID, SEPM.First_Name + ' ' + SEPM.Last_Name as Employee_Name, PAWS.Is_Last_Approval, PAWS.Is_Supplier,custpro.User_Type, sftm.Designation as Designation, 
			  SEPM.User_ID, paws.Approval_Sequence, PAWS.Is_Editable
			  FROM PAYMENT_ADVICE_WORKFLOW_SETUP PAWS
			  INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.F_Code = PAWS.F_Code
			  INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = SECM.Employee_ID and SEPM.isactive = 1
			  INNER JOIN [ERPMembership].[dbo].aspnet_CustomProfile custpro ON custpro.UserName = SEPM.User_ID
			  INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER sftm ON sftm.F_Code = PAWS.F_Code
			   where Form_ID = @p_Form_ID
			  and PAWS.Property_ID = @p_Property_ID
			  and SEPM.Branch_Id = @p_Property_ID
			  and Approval_Sequence = @p_Approval_Sequence
			  and SEPM.isactive= 1
			  and Is_Active = 1
   END --1
