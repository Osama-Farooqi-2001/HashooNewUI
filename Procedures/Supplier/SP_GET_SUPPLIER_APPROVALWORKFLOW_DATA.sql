IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SUPPLIER_APPROVALWORKFLOW_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SUPPLIER_APPROVALWORKFLOW_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Supplier Approval Hierarchy Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        14-07-2022       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_SUPPLIER_APPROVALWORKFLOW_DATA]

	@SearchProperty				INT
,	@SearchCompany				INT
,	@Active						bit

AS
BEGIN
DECLARE @tState nvarchar(Max)

BEGIN TRY
	
			SELECT DISTINCT
			SupplierWorkflowApproval_Id				=				SAW.SupplierWorkflowApproval_Id
		,	User_Level								=				SAW.User_Level
		,	User_Level_Text							=				CASE WHEN SAW.User_Level = 1 THEN 'Supplier Approval' ELSE 'Financial Approval' END 
		,	Approval_Sequence						=				SAW.Approval_Sequence
		,	Functional_Code							=				SAW.F_Code
		,	Designation								=				TM.Designation
		,	Branch_Id								=				SAW.Property_Id
		,	Branch_Name								=				BM.Branch_Name
		,	IsLastApproved							=				CASE WHEN SAW.Is_Last_Approved = 1 THEN 'Yes' ELSE 'No' END
		,	IsHOAuthority							=				CASE WHEN SAW.Is_Ho_Authority = 1 THEN 'Yes' ELSE 'No' END
		,	Created_Date							=				SAW.Created_Date
		,	Created_By								=				SAW.Created_By_Id
		,	Modified_By								=				SAW.Modified_By_Id
		,	Modified_Date							=				SAW.Modified_By_Date
		,	Is_Active								=				CASE WHEN SAW.Is_Active = 1 THEN 'Yes' ELSE 'No' END
			FROM SUP_SUPPLIER_APPROVALWORKFLOW SAW
			INNER JOIN SETUP_BRANCH_MASTER BM ON SAW.Property_Id					=		BM.Branch_ID
			LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER TM ON TM.F_Code					=		SAW.F_Code
		
			WHERE 1=1
			AND (SAW.Property_Id = @SearchProperty OR @SearchProperty = -1)
			AND (SAW.Company_ID = @SearchCompany OR @SearchCompany = -1)
			AND (SAW.Is_Active = @Active)
			ORDER BY BM.Branch_Name, SAW.Approval_Sequence ASC

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1