IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PRAPPROVAL2NDLEVELCATEGORY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PRAPPROVAL2NDLEVELCATEGORY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PR Approval 2nd Level Category Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        01-01-2018       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PRAPPROVAL2NDLEVELCATEGORY_DATA]

AS
BEGIN
DECLARE @tState nvarchar(Max)
,		@Transaction_IDs nvarchar(max)


BEGIN TRY
			

			SELECT
			PRCatgeoryApproval_Id		=				PRH.PRCategoryApproval_Id
		,	Value_From					=				PRH.Value_From
		,	Value_To					=				PRH.Value_To
		,	Expenditure_Type_ID			=				PRH.Expenditure_Type_ID
		,	Expenditure_Type_Name		=				ET.Expenditure_Type_Name
		,	Employee_ID					=				PRH.Employee_ID
		,	Employee_Name				=				ECM.First_Name + ' ' + ECM.Middle_Name + ' ' + ECM.Last_Name
		,	Category_ID					=				PRH.Category_ID	
		,	Category_Name				=				CM.Category_Name	
		,	AMR_Type_ID					=				PRH.AMR_Type_ID
		,	AMR_Type_Name				=				AMR.AMR_Type_Name
		,	IsCatalogue					=				CASE WHEN PRH.IsCatalogue = 1 THEN 'Yes' ELSE 'No' END		
		,	Branch_Id					=				PRH.Branch_Id
		,	Branch_Name					=				BM.Branch_Name		
		,	Created_Date				=				ISNULL(PRH.Created_Date,'')
		,	Created_By					=				PRH.Created_By
		,	Modified_Date				=				CASE WHEN PRH.Modified_Date IS NULL OR PRH.Modified_Date = '1900-01-01 00:00:00.000' THEN NULL ELSE  PRH.Modified_Date END
		,	Modified_By					=				PRH.Modified_By
		,	Is_Active					=				CASE WHEN PRH.Is_Active = 1 THEN 'Yes' ELSE 'No' END
		,   is_Budgeted                 =               CASE WHEN PRH.is_Budgeted =1 THEN 'Yes' ELSE 'No' END
		,	IsHoAuthority				=				CASE WHEN PRH.IsHoAuthority =1 THEN 'Yes' ELSE 'No' END
			
			FROM SETUP_PRAPPROVAL2NDLEVELCATEGORY PRH
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER ECM ON PRH.Employee_ID	=		ECM.Employee_ID
			LEFT JOIN SETUP_CATEGORY_MASTER CM ON PRH.Category_ID				=		CM.Category_ID
			INNER JOIN SETUP_Expenditure_Type ET ON PRH.Expenditure_Type_ID		=		ET.Expenditure_Type_ID
			INNER JOIN SETUP_BRANCH_MASTER BM ON PRH.Branch_Id					=		BM.Branch_ID			
			INNER JOIN SETUP_AMR_TYPE_MASTER AMR ON PRH.AMR_Type_ID				=		AMR.AMR_Type_ID

			WHERE 1=1

			ORDER BY BM.Branch_Name ASC


			SELECT 
			
				EPM.Employee_ID
			,	EPM.First_Name + ' ' + EPM.Middle_Name + ' ' + EPM.Last_Name AS UserName
		
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM 			
			INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER cm ON EPM.Employee_ID = cm.Employee_ID 			
			INNER JOIN [ERPMembership].dbo.aspnet_CustomProfile CP ON CP.UserName = EPM.User_ID
			INNER JOIN [ERPMembership].dbo.aspnet_Membership AM ON AM.UserId = CP.UserID	
			INNER JOIN SETUP_BRANCH_MASTER BM ON EPM.Branch_Id = BM.Branch_ID		
			WHERE 1=1
			AND EPM.User_ID IS NOT NULL
			AND EPM.IsActive = 1
			AND BM.Branch_Type = 'Branch Office'

END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1