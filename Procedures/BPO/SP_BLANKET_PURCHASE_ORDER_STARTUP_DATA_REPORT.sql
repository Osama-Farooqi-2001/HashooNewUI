IF OBJECTPROPERTY(OBJECT_ID('SP_BLANKET_PURCHASE_ORDER_STARTUP_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_BLANKET_PURCHASE_ORDER_STARTUP_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Blanket Purchase Order Startup Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       25-05-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BLANKET_PURCHASE_ORDER_STARTUP_DATA_REPORT]
	
	@EmployeeID INT

AS
BEGIN
DECLARE @branchID INT

		SELECT @branchID = Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1 = 1
		AND Employee_ID = @EmployeeID

		SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPO ON BPO.Created_By = SEPM.User_ID	
		WHERE 1=1
		AND BPO.Branch_ID = @branchID
		ORDER BY Employee_Name
	
		SELECT Branch_ID, Branch_Name 
		FROM SETUP_BRANCH_MASTER
		WHERE IsActive = 1
		ORDER BY Branch_Name
		
		SELECT Reason_ID, Reason_Name 
		FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
		WHERE BPO_Routing = 1
		ORDER BY Reason_Name

		SELECT DISTINCT BPOID.Item_ID, I.Name 
		FROM INVENTORY_setup_item_master I
		INNER JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPOID.Item_ID = I.Item_ID
		INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPOM ON BPOM.BPO_ID = BPOID.BPO_ID
		WHERE 1=1
		AND BPOM.Branch_ID = @branchID
		ORDER BY Name

		--SELECT DISTINCT CM.Category_ID,CM.Category_Name 
		--FROM SETUP_CATEGORY_MASTER CM		
		--WHERE CM.Root_Category_ID = 0 
		--ORDER BY CM.Category_Name
		SELECT
		Category_ID
	,	Category_Name
		FROM View_OverGroupCategory
		ORDER BY Category_Name

		SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM ON PSAM.Sent_To = SEPM.Employee_ID
		WHERE PSAM.Form_ID = 390
		ORDER BY Employee_Name

		SELECT Branch_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE IsActive = 1
		AND Employee_ID = @EmployeeID

		SELECT DISTINCT
		SSM.Supplier_ID
	,	SSM.Supplier_Name
		--FROM BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM
		FROM setup_supplier_master SSM
		INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPOM ON BPOM.Supplier_ID = SSM.Supplier_ID
		ORDER BY SSM.Supplier_Name
END