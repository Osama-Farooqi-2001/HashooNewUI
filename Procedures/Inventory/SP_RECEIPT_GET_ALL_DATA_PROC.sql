IF OBJECTPROPERTY(object_id('SP_RECEIPT_GET_ALL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_RECEIPT_GET_ALL_DATA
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

CREATE PROCEDURE [dbo].[SP_RECEIPT_GET_ALL_DATA] (
		@p_Branch_ID	INT,
		@p_Origin_Type	NVARCHAR(5),
		@p_Company_ID	INT
)
	 
AS
	
	BEGIN
	   SELECT Transaction_ID 
	   FROM RECEIPT_MASTER
	   WHERE 1=1
	   AND Branch_ID= @p_Branch_ID

IF @p_Origin_Type = 'E' OR @p_Origin_Type = '-1'
BEGIN 	   
	SELECT distinct First_Name + ' ' + Last_Name AS UserName, SEPM.Employee_ID AS ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
	INNER JOIN RECEIPT_MASTER rm ON sepm.Employee_ID = rm.Make_ID
	AND sepm.Branch_Id= @p_Branch_ID
	Order by 1
END
ELSE IF @p_Origin_Type = 'S'
BEGIN
	SELECT supplier_Name AS UserName, SSM.Supplier_ID AS ID
	FROM setup_supplier_master SSM
	INNER JOIN setup_supplier_detail SSD ON SSM.Supplier_ID = SSD.Supplier_ID
	INNER JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER MCU ON MCU.UserName = SSD.User_ID AND MCU.CompanyID = @p_Company_ID 
	WHERE  IsActive=1
	ORDER BY 1
END

ELSE IF @p_Origin_Type = 'B'
BEGIN
	--SELECT 
	--Branch_ID AS ID,
	--Branch_Name AS UserName
	--FROM [HHL].dbo.SETUP_BRANCH_MASTER
	--WHERE 1=1
	--AND IsActive = 1

	--UNION

	SELECT 
	Branch_ID AS ID,
	Branch_Name AS UserName
	FROM [PSL].dbo.SETUP_BRANCH_MASTER
	WHERE 1=1
	AND IsActive = 1

	ORDER BY Branch_Name ASC
END

ELSE IF @p_Origin_Type = 'D'
BEGIN
	SELECT Name AS UserName, Department_ID AS ID FROM SETUP_DEPARTMENT_MASTER SDM
	--INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = @p_Branch_ID
	WHERE 1 = 1
	      --AND SDM.Company_ID = @p_Company_ID
	      AND SDM.IsActive = 1
		  --AND SBM.Branch_ID = @p_Branch_ID
ORDER BY 1 ASC
END
ELSE IF @p_Origin_Type = 'St'
BEGIN
SELECT Warehouse_Name AS UserName, Warehouse_ID AS ID
FROM setup_warehouse_master
WHERE IsActive=1
AND Branch_Id = @p_Branch_ID
Order BY 1
END

	SELECT Transaction_ID FROM PURCHASE_ORDER_MASTER WHERE 1=1 and Status_ID <> 3 and Branch_ID= @p_Branch_ID

	Select DISTINCT inv.Item_ID,Name
	from RECEIPT_DETAIL rd
	INNER JOIN INVENTORY_setup_item_master inv ON rd.Item_ID = inv.Item_ID
	INNER JOIN RECEIPT_MASTER rm ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
	 WHERE 1=1
	AND inv.Is_Active = 1
	AND (Branch_ID = @p_Branch_ID or @p_Branch_ID = -1)
	Order by Name


	END
	
	


