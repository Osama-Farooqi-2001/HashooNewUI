IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PRAPPROVALHIERARCHY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PRAPPROVALHIERARCHY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PR Approval Hierarchy Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        21-12-2017       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PRAPPROVALHIERARCHY_DATA]

	@ExpenditureType			varchar(25)
,	@POType						varchar(25)
,	@SearchProperty				varchar(25)
,	@Catalogue					bit
,	@Budgeted					bit
,	@Active						bit

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
	
			SELECT DISTINCT
			PRApproval_Id				=				PRH.PRApproval_Id
		,	Value_From					=				PRH.Value_From
		,	Value_To					=				PRH.Value_To
		,	Expenditure_Type_ID			=				PRH.Expenditure_Type_ID
		,	Expenditure_Type_Name		=				ET.Expenditure_Type_Name
		,	Approval_Sequence			=				PRH.Approval_Sequence
		,	Functional_Code				=				PRH.F_Code
		,	Designation					=				TM.Designation
		,	AMR_Type_ID					=				PRH.AMR_Type_ID
		,	AMR_Type_Name				=				AMR.AMR_Type_Name
		,	IsCatalogue					=				CASE WHEN PRH.IsCatalogue = 1 THEN 'Yes' ELSE 'No' END
		,	IsHod						=				CASE WHEN PRH.IsHod = 1 THEN 'Yes' ELSE 'No' END
		,	Branch_Id					=				PRH.Branch_Id
		,	Branch_Type					=				PRH.Branch_Type
		,	Branch_Name					=				BM.Branch_Name
		,	IsLastApproved				=				CASE WHEN PRH.IsLastApproved = 1 THEN 'Yes' ELSE 'No' END
		,	IsBudgeted					=				CASE WHEN PRH.IsBudgeted = 1 THEN 'Yes' ELSE 'No' END
		,	IsHOAuthority				=				CASE WHEN PRH.IsHOAuthority = 1 THEN 'Yes' ELSE 'No' END
		,	Created_Date				=				PRH.Created_Date
		,	Created_By					=				PRH.Created_By
		,	Modified_By					=				PRH.Modified_By
		,	Modified_Date				=				PRH.Modified_Date
		,	Is_Active					=				CASE WHEN PRH.Is_Active = 1 THEN 'Yes' ELSE 'No' END
		,   Is_Editable                 =			    CASE WHEN PRH.Is_Editable = 1 THEN 'Yes' ELSE 'No' END
		,             stuff((
															SELECT  ' | ' + scm.Category_Name
															FROM PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY ser1
															LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_ID = ser1.Category_ID
															WHERE 1=1
															AND ser1.PRApproval_Id = PRH.PRApproval_Id

															Order BY ser1.Category_ID
															for xml path('')
															  ),1,1,'')   as Category_Name
		FROM SETUP_PRAPPROVAL_HIERARCHY PRH
		INNER JOIN SETUP_Expenditure_Type ET ON PRH.Expenditure_Type_ID		=		ET.Expenditure_Type_ID
		INNER JOIN SETUP_BRANCH_MASTER BM ON PRH.Branch_Id					=		BM.Branch_ID
		LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER TM ON TM.F_Code				=		PRH.F_Code
		INNER JOIN SETUP_AMR_TYPE_MASTER AMR ON PRH.AMR_Type_ID				=		AMR.AMR_Type_ID
		LEFT JOIN PR_APPROVAL_DETAIL_MAPPING_WITH_CATEGORY sdmc     ON sdmc.PRApproval_Id = PRH.PRApproval_Id
		
		WHERE 1=1
		AND (PRH.Expenditure_Type_ID = @ExpenditureType OR @ExpenditureType = -1)
		AND (PRH.AMR_Type_ID = @POType OR @POType = -1)
		AND (PRH.Branch_Id = @SearchProperty OR @SearchProperty = -1)
		AND (PRH.IsBudgeted = @Budgeted)
		AND (PRH.IsCatalogue = @Catalogue)
		AND (PRH.Is_Active = @Active)

		ORDER BY PRH.Value_From, PRH.Approval_Sequence ASC

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1