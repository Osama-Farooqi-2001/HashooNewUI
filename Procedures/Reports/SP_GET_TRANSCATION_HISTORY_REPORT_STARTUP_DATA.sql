IF OBJECTPROPERTY(OBJECT_ID('SP_GET_TRANSCATION_HISTORY_REPORT_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_TRANSCATION_HISTORY_REPORT_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_TRANSCATION_HISTORY_REPORT_STARTUP_DATA]
@Trasnaction NVARCHAR(50),
@User_ID NVaRCHaR(55)
AS
BEGIN

SELECT Form_ID, Description FROM inventory_setup_form_master 
WHERE 1 = 1

 AND (Description = 'Issue' OR Description = 'Receipt' OR Description = 'Store Return' OR Description = 'Purchase Return')
  AND (Type=2 OR Type = 4 OR Type = 5)
  and Form_ID <> 3
 ORDER BY 2

SELECT Warehouse_ID id, Warehouse_Name AS NAME 
FROM setup_warehouse_master
WHERE 1 = 1
 AND Branch_Id = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID)
 AND IsActive = 1 
ORDER BY 2

SELECT f.Form_id , f.name 'Name' FROM inventory_setup_Form_master f 
WHERE 1 = 1 
 AND f.Type = (SELECT Form_Type_ID FROM inventory_Setup_Form_Type_Master WHERE Type_Name= @Trasnaction) ORDER BY 2

SELECT Meal_Period_ID, Meal_Period FROM Meal_Period_Master
		WHERE 1 = 1
		ORDER BY Meal_Period

			SELECT 
				Branch_ID
			,	Branch_Name
			FROM SETUP_BRANCH_MASTER
			WHERE 1=1
			AND IsActive = 1
			ORDER BY Branch_Name

			SELECT Branch_Id 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE User_ID = @User_ID
END