IF OBJECTPROPERTY(OBJECT_ID('SP_GET_F_CODE_FOR_BPO_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_F_CODE_FOR_BPO_APPROVAL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Functional Code For BPO Approval.
AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       13-04-2021      ZA			  Created.     
                
</ChangeLog>

*******************************************************************************
*/

	
CREATE PROCEDURE [dbo].[SP_GET_F_CODE_FOR_BPO_APPROVAL]
(
	@p_User_ID				NVARCHAR(50)
 ,	@p_Approval_Sequence	INT
 ,	@p_BPO_ID				NVARCHAR(50)
 ,	@p_Overgroup_ID			NVARCHAR(50)
 ,	@p_One_Time				BIT
 ,	@p_Is_Last_Approved		BIT
 ,	@p_DateRevision			BIT
)
 
AS

	DECLARE @p_Property_ID	INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND User_ID = @p_User_ID)
			
	--,		@CompanyPrefix VARCHAR(3)

	DECLARE @CompanyId	INT = (SELECT Company_ID FROM SETUP_BRANCH_MASTER WHERE Branch_ID = @p_Property_ID)

	--SELECT @CompanyPrefix = SUBSTRING(@p_BPO_ID,0,4)

	--IF @CompanyPrefix = 'PSL'
	--BEGIN
	--	SET @CompanyId = 1
	--END
	--ELSE 
	--BEGIN
	--	SET @CompanyId = 2
	--END

  BEGIN --1
	
	IF	@p_Is_Last_Approved = 0
	BEGIN
			IF @p_Property_ID = 1
			BEGIN

			SELECT DISTINCT
			sepm.Employee_ID 
	,		CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) + ' (' + ftm.Designation + ') ' as Employee_Name
	,		srah.Is_Last_Approval
	,		ftm.Designation
	,		sepm.Email
	,		sepm.User_ID
			FROM BLANKET_PURCHASE_ORDER_WORKFLOW srah
			LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = srah.F_Code
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID AND sepm.IsActive = 1
			LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON ftm.F_Code = smcm.F_Code AND ftm.IsActive = 1
			LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
			WHERE 1=1		  
			AND sepm.Branch_Id = CASE WHEN srah.Is_HO_Authority = 1  
							         THEN 1
									 ELSE @p_Property_ID END
			AND srah.Branch_ID = @p_Property_ID
			AND Approval_Sequence = @p_Approval_Sequence
			AND Is_Active = 1
			AND MCU.CompanyID		=	@CompanyId
			AND srah.Overgroup_ID = @p_Overgroup_ID
			AND srah.Is_One_Time = @p_One_Time
			AND srah.Is_Date_Modification = @p_DateRevision
			AND sepm.isactive = 1

			END

			ELSE

			BEGIN

			SELECT DISTINCT
			sepm.Employee_ID 
	,		CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) + ' (' + ftm.Designation + ') ' as Employee_Name
	,		srah.Is_Last_Approval
	,		ftm.Designation
	,		sepm.Email		  
	,		sepm.User_ID
			FROM BLANKET_PURCHASE_ORDER_WORKFLOW srah
			LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = srah.F_Code
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID  AND sepm.IsActive = 1
			LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON ftm.F_Code = smcm.F_Code AND ftm.IsActive = 1
			LEFT JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SEPM.User_ID 
			WHERE 1=1		  
			AND sepm.Branch_Id = CASE WHEN srah.Is_HO_Authority = 1  
							         THEN 1
									 ELSE @p_Property_ID END
			AND srah.Branch_ID = @p_Property_ID
			AND Approval_Sequence = @p_Approval_Sequence
			AND Is_Active = 1
			AND srah.Is_One_Time = @p_One_Time
			AND MCU.CompanyID		=	@CompanyId
			AND srah.Is_Date_Modification = @p_DateRevision
			AND sepm.isactive = 1

			END
		END

	ELSE

		BEGIN
			SELECT 
			BPOM.Supplier_ID
		,	SSM.Supplier_Name
		,	SSM.Email
			FROM BLANKET_PURCHASE_ORDER_MASTER BPOM 
			INNER JOIN setup_supplier_master SSM ON SSM.Supplier_ID = BPOM.Supplier_ID
			WHERE 1=1
			AND BPOM.Transaction_ID = @p_BPO_ID

		END

   END --1