IF OBJECTPROPERTY(OBJECT_ID('SP_GET_BPO_WORKFLOW_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BPO_WORKFLOW_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get BPO Workflow Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        01-04-2021       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_BPO_WORKFLOW_DATA]

	@Property_ID				INT
,	@Date_Revision				INT
,	@Active						bit

AS
BEGIN

DECLARE @tState NVARCHAR(MAX)

BEGIN TRY
	
			SELECT DISTINCT

			BPO_Workflow_ID				=				PRH.BPO_Workflow_ID
		,	Approval_Sequence			=				PRH.Approval_Sequence
		,	Branch_Id					=				PRH.Branch_ID
		,	Functional_Code				=				PRH.F_Code
		,	Designation					=				TM.Designation
		,	Branch_Name					=				BM.Branch_Name
		,	Overgroup_ID				=				PRH.Overgroup_ID
		,	Overgroup_Category			=				SCM.Category_Name
		,	Created_Date				=				PRH.Created_Date
		,	Created_By					=				PRH.Created_By
		,	Modified_By					=				PRH.Modified_By
		,	Modified_Date				=				PRH.Modified_Date
		,	Is_Date_Revision			=				CASE WHEN PRH.Is_Date_Modification = 1 THEN 'Yes' ELSE 'No' END
		,	IsLastApproved				=				CASE WHEN PRH.Is_Last_Approval = 1 THEN 'Yes' ELSE 'No' END
		,	IsHOAuthority				=				CASE WHEN PRH.Is_HO_Authority = 1 THEN 'Yes' ELSE 'No' END
		,	Is_Active					=				CASE WHEN PRH.Is_Active = 1 THEN 'Yes' ELSE 'No' END
		,	Is_One_Time					=				CASE WHEN PRH.Is_One_Time = 1 THEN 'Yes' ELSE 'No' END

			FROM BLANKET_PURCHASE_ORDER_WORKFLOW PRH
			INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID					=		PRH.Branch_ID
			LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER TM ON TM.F_Code				=		PRH.F_Code
			LEFT JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID				=		PRH.Overgroup_ID
			WHERE 1=1
			AND (PRH.Branch_ID = @Property_ID OR @Property_ID = -1)
			AND (CAST(PRH.Is_Date_Modification AS NVARCHAR) = @Date_Revision OR @Date_Revision = -1)
			AND (PRH.Is_Active = @Active )
			ORDER BY PRH.Approval_Sequence ASC

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1