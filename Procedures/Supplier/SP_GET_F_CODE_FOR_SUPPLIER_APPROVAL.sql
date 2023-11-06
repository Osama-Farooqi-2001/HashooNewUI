IF OBJECTPROPERTY(OBJECT_ID('SP_GET_F_CODE_FOR_SUPPLIER_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_F_CODE_FOR_SUPPLIER_APPROVAL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Functional Code For Supplier Approval.

AA = Azhar Ayub

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       02-08-20222      ZA			  Created.     
                
</ChangeLog>

*******************************************************************************
*/

	
CREATE PROCEDURE [dbo].[SP_GET_F_CODE_FOR_SUPPLIER_APPROVAL]
(
	@p_User_ID				NVARCHAR(50)
 ,	@p_Approval_Sequence	INT
 ,	@p_Property_Id			INT
 ,	@p_Company_Id			INT
)
 
AS

BEGIN --1
	
			SELECT 
			sepm.Employee_ID 
	,		sepm.First_Name + CASE WHEN Middle_Name = '' OR Middle_Name IS NULL THEN ' ' ELSE +' '+ Middle_Name +' ' END + Last_Name + ' - ( ' + ftm.Designation + ' )' AS Employee_Name
	,		srah.Is_Last_Approved
	,		ftm.Designation
	,		sepm.Email
	,		sepm.User_ID
			FROM SUP_SUPPLIER_APPROVALWORKFLOW srah
			LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = srah.F_Code
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID AND sepm.Branch_Id = @p_Property_ID AND sepm.IsActive = 1
			LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON ftm.F_Code = smcm.F_Code AND ftm.IsActive = 1
			LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID
			WHERE 1=1		  
			AND srah.Property_Id = @p_Property_ID
			AND srah.Company_Id = @p_Company_Id
			AND Approval_Sequence = @p_Approval_Sequence
			AND srah.Is_Active = 1
			AND MCU.CompanyID = @p_Company_Id
			AND (srah.Is_Ho_Authority = 1 AND srah.Property_Id	= @p_Property_ID OR sepm.Branch_ID = @p_Property_ID)
			AND sepm.isactive = 1
	
END --1