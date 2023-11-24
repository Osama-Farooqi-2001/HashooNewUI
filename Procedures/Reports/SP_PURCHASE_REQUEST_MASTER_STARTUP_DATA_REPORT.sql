IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_REQUEST_MASTER_STARTUP_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_REQUEST_MASTER_STARTUP_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Purchase Request Master Startup Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       23-05-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PURCHASE_REQUEST_MASTER_STARTUP_DATA_REPORT]
	@Employee_ID INT
AS
BEGIN
DECLARE @branchID INT

		SELECT @branchID = Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1 = 1
			  AND Employee_ID = @Employee_ID

		SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR ON AMR.Prepared_By_ID = SEPM.User_ID
		WHERE 1 = 1
		AND SEPM.Branch_Id = @branchID
		ORDER BY Employee_Name
		
		SELECT Department_ID, Name 
		FROM SETUP_DEPARTMENT_MASTER
		WHERE IsActive = 1
		ORDER BY Name 

		SELECT Branch_ID, Branch_Name 
		FROM SETUP_BRANCH_MASTER
		WHERE IsActive = 1
		ORDER BY Branch_Name

		SELECT Expenditure_Type_ID, Expenditure_Type_Name
		FROM SETUP_EXPENDITURE_TYPE
		ORDER BY Expenditure_Type_Name
		
		SELECT Reason_ID, Reason_Name 
		FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
		WHERE PR_Routing = 1
		ORDER BY Reason_Name

		SELECT DISTINCT AMRID.Item_ID, I.Name 
		FROM INVENTORY_setup_item_master I
		INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRID.Item_ID = I.Item_ID
		ORDER BY Name

		SELECT AMR_Type_ID,AMR_Type_Name 
		FROM SETUP_AMR_TYPE_MASTER
		ORDER BY AMR_Type_Name

		SELECT DISTINCT
		IGC.Category_ID
	,	IGC.Category_Name 
		FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
		FULL JOIN View_MajorGroupCategory IGC ON IGC.Category_ID = AMR.Category_ID 
		WHERE 1=1
		AND IGC.Category_ID IS NOT NULL
		ORDER BY IGC.Category_Name

		--SELECT DISTINCT CM.Category_ID,CM.Category_Name 
		--FROM SETUP_CATEGORY_MASTER CM
		--INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR ON AMR.Category_ID = CM.Category_ID		
		--WHERE CM.Root_Category_ID <> 0 
		--AND CM.Root_Category_ID  NOT IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID <> 0)
		--ORDER BY CM.Category_Name

		SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM ON PSAM.Sent_To = SEPM.Employee_ID		
		WHERE PSAM.Form_ID = 102
		ORDER BY Employee_Name

		SELECT @branchID

		--SELECT DISTINCT CM.Category_ID,CM.Category_Name 
		--FROM SETUP_CATEGORY_MASTER CM
		--WHERE CM.Root_Category_ID = 0 		
		--ORDER BY CM.Category_Name

		SELECT 
		Category_ID
	,	Category_Name 
		FROM View_OverGroupCategory
		ORDER BY Category_Name


		SELECT 
		IGC.Category_ID
	,	IGC.Category_Name 
		FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
		FULL JOIN View_ItemGroupCategory IGC ON IGC.Category_ID = AMR.Category_ID 
		WHERE 1=1
		AND IGC.Category_ID IS NOT NULL
		ORDER BY IGC.Category_Name

		--SELECT DISTINCT SCM.Category_ID,SCM.Category_Name 
		--FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
		--INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = AMR.Category_ID
		--INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Root_Category_ID = CM.Category_ID
		--ORDER BY SCM.Category_Name

END