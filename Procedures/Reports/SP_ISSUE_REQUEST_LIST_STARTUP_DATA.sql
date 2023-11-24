IF OBJECTPROPERTY(OBJECT_ID('SP_ISSUE_REQUEST_LIST_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_REQUEST_LIST_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_ISSUE_REQUEST_LIST_STARTUP_DATA]
@UserID as varchar(50)
AS

BEGIN
		SELECT
		Branch_ID,
		Branch_Name
		FROM SETUP_BRANCH_MASTER
		WHERE 1=1
		AND IsActive = 1
		ORDER BY Branch_Name
		
		SELECT 
		Issue_Request_ID,
		Transaction_ID 
		FROM mrr_master
		WHERE 1=1
		AND IsActive = 1

		SELECT DISTINCT
		mrr.required_for_id as Requested_By_Department,
		DM.Name
		FROM mrr_master mrr
		INNER JOIN SETUP_DEPARTMENT_MASTER DM ON DM.Department_ID = mrr.required_for_id
		WHERE 1=1
		AND mrr.IsActive = 1
		AND DM.IsActive = 1
		ORDER BY Name

		SELECT 
		  Warehouse_ID AS id
		, Warehouse_Name AS name 
		FROM setup_warehouse_master 
		ORDER BY 2

       --fillddlPreparedByID
		SELECT DISTINCT 
		Make_ID, 
		Make_Name = (	
						SELECT First_Name + ' ' +Last_Name AS EMP_NAME 
						FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] SEPM
						WHERE USER_ID = RM.Make_ID
					) 
		FROM dbo.mrr_master RM  
		WHERE 1=1
		AND RM.IsActive = 1
		ORDER BY Make_Name

		SELECT ''

		SELECT DISTINCT
		ISM.Item_ID,
		ISM.Name 
		FROM mrr_detail mrd
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = mrd.Item_ID
		WHERE 1=1
		AND ISM.Is_Active = 1
		ORDER BY ISM.Name

		SELECT sbm.Branch_ID
		FROM SETUP_EMPLOYEE_COMPANY_MASTER secm
		INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER spec ON secm.Employee_ID = spec.Employee_ID
		INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = spec.Branch_Id
		LEFT JOIN SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = secm.Department_Id
		WHERE 1=1
		AND spec.User_ID = @UserID

		SELECT '01/' + CONVERT(VARCHAR(4) , MONTH(GETDATE())) + '/' + CONVERT(VARCHAR(4) ,YEAR(GETDATE())) AS From_Date, CONVERT(VARCHAR(10), GETDATE(), 103) AS To_Date

		SELECT Reason_ID, Reason_Name 
		FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
		WHERE 1 = 1
		AND Reason_ID NOT IN (4, 5, 6, 7, 8, 9, 11, 12, 13, 14, 15, 16, 17, 18, 19, 22)
		ORDER BY Reason_Name

		SELECT Meal_Period_ID, Meal_Period FROM Meal_Period_Master
		WHERE 1 = 1
		ORDER BY Meal_Period

		SELECT  
		Expenditure_Type_ID
	   ,Expenditure_Type_Name
		FROM SETUP_EXPENDITURE_TYPE
		WHERE 1 = 1
		ORDER BY Expenditure_Type_Name

	--	SELECT DISTINCT
	--	SCM.Category_ID
	--,	SCM.Category_Name
	--	FROM SETUP_CATEGORY_MASTER CM
	--	INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
	--	ORDER BY SCM.Category_Name
		SELECT
		Category_ID
	,	Category_Name
		FROM View_MajorGroupCategory
		ORDER BY Category_Name

		SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR PSAM ON PSAM.Sent_To = SEPM.Employee_ID
		WHERE PSAM.Form_ID = 159
		ORDER BY Employee_Name
END