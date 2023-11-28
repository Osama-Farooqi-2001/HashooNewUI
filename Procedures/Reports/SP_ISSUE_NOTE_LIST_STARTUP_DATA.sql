IF OBJECTPROPERTY(OBJECT_ID('SP_ISSUE_NOTE_LIST_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_NOTE_LIST_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_ISSUE_NOTE_LIST_STARTUP_DATA]
@UserID as varchar(50)
AS

BEGIN
		SELECT
		Branch_ID,
		Branch_Name
		FROM SETUP_BRANCH_MASTER
		WHERE 1=1
		AND IsActive= 1
		ORDER BY Branch_Name
		
		SELECT 
		Transaction_ID 
		FROM ISSUE_MASTER
		WHERE 1=1
		AND Is_Active = 1

		SELECT DISTINCT
		mrr.Requested_By_Department,
		DM.Name
		FROM mrr_master mrr
		INNER JOIN SETUP_DEPARTMENT_MASTER DM ON DM.Department_ID = mrr.Requested_By_Department
		WHERE 1=1
		AND mrr.IsActive = 1
		AND DM.IsActive = 1

		SELECT 
		  Warehouse_ID AS id
		, Warehouse_Name AS name 
		FROM setup_warehouse_master 
		WHERE 1 = 1 
			  AND Branch_ID = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1 = 1 AND User_ID = @UserID) 
			  AND IsActive = 1
		ORDER BY 2 

       --fillddlPreparedByID
		SELECT DISTINCT 
		Make_ID, 
		Make_Name = (	
						SELECT First_Name + ' ' +Last_Name AS EMP_NAME 
						FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] SEPM
						WHERE USER_ID = RM.Make_ID
					) 
		FROM dbo.ISSUE_MASTER RM  
		WHERE 1=1
		AND RM.Is_Active = 1

		SELECT 
		Issue_Request_ID,
		Transaction_ID
		FROM mrr_master
		WHERE 1=1
		AND IsActive = 1

		SELECT DISTINCT
		ISM.Item_ID,
		ISM.Name 
		FROM ISSUE_DETAIL isd
		INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = isd.Item_ID
		WHERE 1=1
		AND ISM.Is_Active = 1

		SELECT sbm.Branch_ID
			FROM SETUP_EMPLOYEE_COMPANY_MASTER secm
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER spec ON secm.Employee_ID = spec.Employee_ID
			INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = spec.Branch_Id
			LEFT JOIN SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID = secm.Department_Id
			WHERE 1=1
			AND spec.User_ID = @UserID

		SELECT '01/' + CONVERT(VARCHAR(4) , MONTH(GETDATE())) + '/' + CONVERT(VARCHAR(4) ,YEAR(GETDATE())) AS From_Date, CONVERT(VARCHAR(10), GETDATE(), 103) AS To_Date

		SELECT 
		Name AS UserName
		,Department_ID AS ID
		FROM SETUP_DEPARTMENT_MASTER
		WHERE 1 = 1
			  AND IsActive = 1
			  AND Company_ID = (
									SELECT SECM.Company_ID FROM SETUP_EMPLOYEE_COMPANY_MASTER SECM
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = SECM.Employee_ID
									WHERE 1 = 1
									AND SEPM.User_ID = @UserID
								   ) 
		ORDER BY Name

		SELECT Meal_Period_ID, Meal_Period FROM Meal_Period_Master
		WHERE 1 = 1
		ORDER BY Meal_Period

		SELECT  
		Expenditure_Type_ID
		,Expenditure_Type_Name
		FROM SETUP_EXPENDITURE_TYPE
		WHERE 1 = 1

		SELECT 
		Supplier_ID AS ID,
		Supplier_Name AS Name
		FROM setup_supplier_master
		WHERE 1=1
		AND IsActive = 1
		AND Validity_Date > GETDATE()
		AND User_ID IS NOT NULL
		ORDER BY Supplier_Name ASC

		SELECT 
		Branch_ID AS ID,
		Branch_Name AS Name
		FROM [HHL].dbo.SETUP_BRANCH_MASTER
		WHERE 1=1
		AND IsActive = 1

		UNION

		SELECT 
		Branch_ID AS ID,
		Branch_Name AS Name
		FROM [PSL].dbo.SETUP_BRANCH_MASTER
		WHERE 1=1
		AND IsActive = 1

		ORDER BY Branch_Name ASC

		SELECT
		Category_ID
	,	Category_Name
		FROM View_MajorGroupCategory
		ORDER BY Category_Name
	--	SELECT DISTINCT
	--	SCM.Category_ID
	--,	SCM.Category_Name
	--,	SCM.Category_Code
	--	FROM SETUP_CATEGORY_MASTER CM
	--	INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = CM.Root_Category_ID
	--	ORDER BY SCM.Category_Name
END

