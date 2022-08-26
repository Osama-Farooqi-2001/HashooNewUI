IF OBJECTPROPERTY(OBJECT_ID('SP_SALES_TAX_INVOICE_REPORT_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SALES_TAX_INVOICE_REPORT_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Payment advice startup data.

ZA = Zuhair Ali
MO = Muhammad Owais
HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       23-05-2019       MO			Script Created.                  
   002       16-18-2022       HA            Updated. -> task 452 -> Removal of Unnecessary Fields in PA Report
   003       16-18-2022       HA            Updated. -> task 451 -> Last Sent To filter in PA Report
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SALES_TAX_INVOICE_REPORT_STARTUP_DATA]
	@User_ID		NVARCHAR(100)
AS
BEGIN

	 SELECT Branch_ID , Branch_Name
	 FROM SETUP_BRANCH_MASTER
	 WHERE 1=1
	 AND IsActive= 1
	 Order by Branch_Name
	
	 SELECT DISTINCT Supplier_ID,Supplier_Name FROM SALES_TAX_INVOICE_MASTER STIM
	 INNER JOIN SALES_TAX_INVOICE_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = STIM.Customer_ID
	 WHERE 1 = 1
		  AND SSM.IsActive = 1
	 ORDER BY 2

	 SELECT Branch_ID
	 FROM SETUP_BRANCH_MASTER
	 WHERE 1=1
	 AND Branch_ID = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1 = 1 AND User_ID = @User_ID)
	 AND IsActive= 1

	 SELECT DISTINCT SCM.Category_ID, SCM.Category_Name FROM SETUP_CATEGORY_MASTER SCM
	 INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Category_ID = SCM.Category_ID
	 WHERE 1 = 1
	 AND ISIM.Is_Active = 1
	 ORDER BY 2

	 SELECT DISTINCT INV.Item_ID,Name
	 FROM SALES_TAX_INVOICE_ITEM_DETAIL STIID
	 INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID = STIID.Item_ID
	 WHERE 1 = 1
		   AND Is_Active = 1
	 Order by Name

	 SELECT '01/' + CONVERT(VARCHAR(4) , MONTH(GETDATE())) + '/' + CONVERT(VARCHAR(4) ,YEAR(GETDATE())) AS From_Date, CONVERT(VARCHAR(10), GETDATE(), 103) AS To_Date

	 SELECT Reason_ID, Reason_Name 
	 FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
	 WHERE 1 = 1
	 AND PA_Routing=1 --Reason_ID NOT IN (4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22)
	 ORDER BY Reason_Name

	 SELECT 
	 Warehouse_ID
,	 Warehouse_Name
	 FROM setup_warehouse_master
	 WHERE 1=1
	 AND IsActive = 1 

	 SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN ERPMembership.dbo.aspnet_CustomProfile SS ON ss.UserName = SEPM.User_ID AND ss.User_Type = 'E'
		ORDER BY Employee_Name

END


