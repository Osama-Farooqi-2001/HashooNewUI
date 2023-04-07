IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GATE_PASS_REPORT_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GATE_PASS_REPORT_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass Report Startup Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-03-2020       ZA			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GATE_PASS_REPORT_STARTUP_DATA]

@UserID VARCHAR(50)

AS

BEGIN

	DECLARE @Branch_ID INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @UserID)

	SELECT	CAST(SECM.Employee_ID AS VARCHAR) AS ID
	,		(SECM.First_Name + ' ' + SECM.Middle_Name + ' ' + SECM.Last_Name) AS Name
    FROM SETUP_EMPLOYEE_PERSONAL_MASTER SECM
	WHERE 1=1
	AND SECM.IsActive = 1

	SELECT DISTINCT
	SSM.Supplier_ID AS ID
,	Supplier_Name AS Name 
	FROM setup_supplier_master SSM
	INNER JOIN Gatepass_Master GPM ON GPM.Issue_To_ID = SSM.Supplier_ID AND GPM.Issue_Type = 'S'
	WHERE 1=1
	AND SSM.IsActive = 1
	AND GPM.Property_ID = @Branch_ID
	ORDER BY Supplier_Name

	SELECT DISTINCT 
	DM.Department_ID AS ID
,	Name AS Name 
	FROM SETUP_DEPARTMENT_MASTER DM
	INNER JOIN Gatepass_Master GPM ON GPM.Department_ID = DM.Department_ID
	WHERE IsActive = 1
	AND GPM.Property_ID = @Branch_ID
	ORDER BY Name

	SELECT 
	Branch_ID 
,	Branch_Name
	FROM
	SETUP_BRANCH_MASTER
	WHERE 1=1
	AND IsActive = 1
	ORDER BY Branch_Name

	SELECT 
	Branch_ID AS ID
,	Branch_Name AS Name  
	FROM [PSL].[dbo].[SETUP_BRANCH_MASTER]
	WHERE 1=1
	AND IsActive = 1

	UNION

	SELECT 
	Branch_ID AS ID
,	Branch_Name AS Name  
	FROM [HHL].[dbo].[SETUP_BRANCH_MASTER]
	WHERE 1=1
	AND IsActive = 1
	ORDER BY Branch_Name

	SELECT 
	Gatepass_Reason_ID AS ID
,	Gatepass_Reason AS Name
,	Issue_Type
	FROM Setup_Gatepass_Reason_Master
	WHERE 1=1
	AND Is_Active = 1
	AND Property_ID=@Branch_ID
	ORDER BY Gatepass_Reason

	SELECT DISTINCT
	ISIM.Item_ID
,	ISIM.Name
	FROM Gatepass_Master GPM
	INNER JOIN Gatepass_Item_Detail GPID ON GPID.Gatepass_ID = GPM.Gatepass_ID
	INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = GPID.Item_ID AND ISIM.Is_Active = 1
	WHERE 1=1
	AND GPM.Property_ID = @Branch_ID

	SELECT 
	Branch_Id 	
	FROM 
	SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE User_ID = @UserID

	SELECT DISTINCT
	Branch_ID AS ID,
	Branch_Name AS Name
	FROM 
	SETUP_BRANCH_MASTER BM
	INNER JOIN Gatepass_Master GPM ON GPM.Property_ID = BM.Branch_ID
	WHERE 1=1
	AND GPM.Property_ID = @Branch_ID

	SELECT '01/' + CONVERT(VARCHAR(4) , MONTH(GETDATE())) + '/' + CONVERT(VARCHAR(4) ,YEAR(GETDATE())) AS From_Date, CONVERT(VARCHAR(10), GETDATE(), 103) AS To_Date
	
	SELECT Reason_ID, Reason_Name
	FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS
	WHERE GP_Routing = 1
	ORDER BY Reason_Name
END
