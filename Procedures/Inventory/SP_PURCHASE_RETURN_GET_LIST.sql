IF OBJECTPROPERTY(object_id('SP_PURCHASE_RETURN_GET_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_RETURN_GET_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*

*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Attachment Detail Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       22-06-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_PURCHASE_RETURN_GET_LIST] 
	@User_ID NVARCHAR(100) 
AS
DECLARE @p_Company_ID INT = (SELECT TOP 1 CompanyID FROM ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER mcu
						     WHERE 1 = 1
							 AND mcu.UserName = @User_ID)
						


	BEGIN
	  SELECT Branch_ID , Branch_Name
	  FROM SETUP_BRANCH_MASTER
	  WHERE 1=1
	  --AND Branch_ID = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1 = 1 AND User_ID = @User_ID)
	  AND IsActive= 1
	  Order by Branch_Name

	  SELECT Transaction_ID
	  FROM RECEIPT_MASTER 
	  Order by Transaction_ID

	  SELECT Distinct SFM.Form_ID, SFM.Name 
	  FROM inventory_setup_form_master SFM
	  WHERE SFM.Type = 4 and Is_Active=1
	  AND Form_ID = 4
	  ORDER BY SFM.Name 
		 
		 
	select Warehouse_ID id,Warehouse_Name name 
	FROM setup_warehouse_master 
	WHERE 1 = 1 
		  AND Branch_ID = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1 = 1 AND User_ID = @User_ID) 
		  AND IsActive = 1
	ORDER BY 2 
	 
	--SELECT distinct First_Name + ' ' + Last_Name as UserName FROM SETUP_EMPLOYEE_PERSONAL_MASTER sepm
	--INNER JOIN RECEIPT_MASTER rm ON sepm.Employee_ID = rm.Make_ID
	--Order by 1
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
									AND SEPM.User_ID = @User_ID
								   ) 
		ORDER BY Name
	 

	 

	SELECT Transaction_ID FROM PURCHASE_ORDER_MASTER WHERE 1=1 and Status_ID <> 3 Order by 1

	Select DISTINCT inv.Item_ID,Name
	from RECEIPT_DETAIL rd
	INNER JOIN INVENTORY_setup_item_master inv ON rd.Item_ID = inv.Item_ID WHERE 1=1
	AND Is_Active = 1
	Order by Name

	SELECT Branch_ID
	  FROM SETUP_BRANCH_MASTER
	  WHERE 1=1
	  AND Branch_ID = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1 = 1 AND User_ID = @User_ID)
	  AND IsActive= 1

	SELECT '01/' + CONVERT(VARCHAR(4) , MONTH(GETDATE())) + '/' + CONVERT(VARCHAR(4) ,YEAR(GETDATE())) AS From_Date, CONVERT(VARCHAR(10), GETDATE(), 103) AS To_Date

	SELECT Reason_ID, Reason_Name 
	FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
	WHERE 1 = 1
	AND Reason_ID NOT IN (3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21,22,23)
	ORDER BY Reason_Name

	SELECT  
	Expenditure_Type_ID
   ,Expenditure_Type_Name
	FROM SETUP_EXPENDITURE_TYPE
	WHERE 1 = 1

	END
	
	


