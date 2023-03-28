IF OBJECTPROPERTY(OBJECT_ID('SP_GET_APPROVALS_FOR_ARTICLE_OPENING'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_APPROVALS_FOR_ARTICLE_OPENING
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get approval hierarchy for article opening
MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       04-03-2019       MO			  Created. 
                     
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_APPROVALS_FOR_ARTICLE_OPENING](
  @p_Property_ID        INT 
 ,@p_Approval_Sequence  INT 
 ,@p_Category_ID		INT
 ,@p_Last_Approved		BIT
 ,@p_Employee_ID		INT
)
 
AS
 IF @p_Last_Approved = 0
 BEGIN
			  IF @p_Property_ID <> 1
			  BEGIN

				SELECT 
				CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) as Employee_Name
		,		AORW.Is_Last_Approval, sftm.Designation as Designation
		,		SEPM.User_ID
		,		AORW.Sequence
		,		AORW.Is_Editable
		,		SEPM.Email AS Email
				FROM ARTICLE_OPENING_REQUEST_WORKFLOW AORW
				INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = AORW.Employee_ID
				INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.Employee_ID = AORW.Employee_ID
				INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER SFTM ON SFTM.F_Code = SECM.F_Code
				WHERE 1 = 1
				AND (AORW.Is_Head_Office_Authority = 1 AND  AORW.Property_ID = @p_Property_ID OR SEPM.Branch_ID = @p_Property_ID) 
				--AND AORW.Property_ID = @p_Property_ID
				--AND SEPM.Branch_Id = @p_Property_ID
				AND AORW.Sequence = @p_Approval_Sequence
				AND AORW.Category_ID = @p_Category_ID
				AND AORW.Is_Active = 1
				ORDER BY Sequence

			  END

			  IF @p_Property_ID = 1
			  BEGIN

				SELECT 
				CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) as Employee_Name
			,	AORW.Is_Last_Approval
			,	sftm.Designation as Designation
			,	SEPM.User_ID
			,	AORW.Sequence
			,	AORW.Is_Editable
			,	SEPM.Email AS Email
				FROM ARTICLE_OPENING_REQUEST_WORKFLOW AORW
				INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = AORW.Employee_ID
				INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.Employee_ID = AORW.Employee_ID
				INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER SFTM ON SFTM.F_Code = SECM.F_Code
				WHERE 1 = 1
				AND (AORW.Is_Head_Office_Authority = 1 AND  AORW.Property_ID = @p_Property_ID OR SEPM.Branch_ID = @p_Property_ID) 
				AND AORW.Property_ID = @p_Property_ID
				AND SEPM.Branch_Id = @p_Property_ID
				AND AORW.Sequence = @p_Approval_Sequence
				AND AORW.Category_ID = @p_Category_ID
				AND AORW.Is_Active = 1
				ORDER BY Sequence

			  END
   END --1
    ELSE
 BEGIN
		SELECT Email FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1 = 1
		AND Employee_ID = @p_Employee_ID
 END