IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PO_RECEIVING_REPORT_SARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PO_RECEIVING_REPORT_SARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*

*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Reorder Stock Report Startup Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       21-01-2020       MO			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_PO_RECEIVING_REPORT_SARTUP_DATA] 
	@User_ID NVARCHAR(100) 
AS

	BEGIN
			SELECT Branch_ID , Branch_Name
			FROM SETUP_BRANCH_MASTER
			WHERE 1=1
			AND IsActive= 1
			ORDER BY Branch_Name

			SELECT Branch_ID
			FROM SETUP_BRANCH_MASTER
			WHERE 1=1
		        AND Branch_ID = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1 = 1 AND User_ID = @User_ID)
		        AND IsActive= 1

			SELECT DISTINCT
			ISM.Item_ID,
			ISM.Name AS Item
			FROM PURCHASE_ORDER_ITEM_DETAIL POID
			INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = POID.Item_ID
			WHERE 1=1
			AND ISM.Is_Active = 1

			SELECT Reason_ID, Reason_Name 
			FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
			WHERE PO_Routing = 1
			ORDER BY Reason_Name

			SELECT DISTINCT
			SSM.Supplier_ID
	,		SSM.Supplier_Name
			--FROM PURCHASE_ORDER_SUPPLIER_DETAILS SSM
			FROM setup_supplier_master SSM
			INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Supplier_ID = SSM.Supplier_ID
			WHERE 1=1
			AND POM.Status_ID = 1
			ORDER BY SSM.Supplier_Name

			SELECT FORMAT(MAX(Start_Date),'dd/MM/yyyy') AS Fiscal_Start_Date, FORMAT(MAX(End_Date),'dd/MM/yyy') AS Fiscal_End_Date 
			FROM SETUP_FINANCIAL_YEAR_MASTER
			WHERE IsActive = 1
	END