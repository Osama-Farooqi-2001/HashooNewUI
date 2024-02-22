IF OBJECTPROPERTY(OBJECT_ID('SP_GET_RECEIPT_APPROVAL_HEIRARCHY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_RECEIPT_APPROVAL_HEIRARCHY_DATA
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

CREATE PROCEDURE [dbo].[SP_GET_RECEIPT_APPROVAL_HEIRARCHY_DATA]

	@FormID						varchar(25)
,	@StoreID					varchar(25)
,	@PropertyID					varchar(25)
,	@Active						bit

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
	
			SELECT
			RE_Approval_ID				=				PRH.RE_Approval_ID
		,	Form_Id						=				PRH.Form_ID	
		,	Form_Name					=				CASE WHEN PRH.Form_ID = 163 THEN 'Receipt Note' ELSE 'Issue Request' END	
		,	Store_ID					=				PRH.Store_ID
		,	Store_Name					=				WM.Warehouse_Name
		,	Approval_Sequence			=				PRH.Approval_Sequence
		,	Functional_Code				=				PRH.Employee_ID
		,	Employee_Name				=				(SELECT First_Name + '' + Middle_Name + '' + Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM WHERE CASE WHEN PRH.Employee_ID = '' THEN NULL ELSE PRH.Employee_ID END = EPM.Employee_ID)
		,	Designation					=				TM.Designation
		,	IsHod						=				CASE WHEN PRH.Is_HOD = 1 THEN 'Yes' ELSE 'No' END
		,	Branch_Id					=				PRH.Property_ID
		,	Branch_Type					=				BM.Branch_Type
		,	Branch_Name					=				BM.Branch_Name
		,	IsLastApproved				=				CASE WHEN PRH.Is_LastApproval = 1 THEN 'Yes' ELSE 'No' END
		,	Created_Date				=				PRH.Created_Date
		,	Created_By					=				(SELECT First_Name + '' + Middle_Name + '' + Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM WHERE PRH.Created_by_ID = EPM.Employee_ID)
		,	Modified_By					=				(SELECT First_Name + '' + Middle_Name + '' + Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM WHERE PRH.Modified_by_ID = EPM.Employee_ID)
		,	Modified_Date				=				PRH.Modified_Date
		,	Is_Active					=				CASE WHEN PRH.Is_Active = 1 THEN 'Yes' ELSE 'No' END

		FROM SETUP_RECEIPT_APPROVAL_HIERARCHY PRH
		INNER JOIN SETUP_BRANCH_MASTER BM ON PRH.Property_ID				=		BM.Branch_ID
		LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER TM ON TM.F_Code				=		PRH.Employee_ID
		INNER JOIN setup_warehouse_master WM ON WM.Warehouse_ID				=		PRH.Store_ID
		WHERE 1=1
		AND (PRH.Form_ID = @FormID)
		AND (PRH.Store_ID = @StoreID)
		AND (PRH.Property_ID = @PropertyID)
		And PRH.Is_Active=@Active
		ORDER BY PRH.Form_ID, PRH.Approval_Sequence ASC

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1