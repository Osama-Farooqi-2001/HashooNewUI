IF OBJECTPROPERTY(object_id('SP_GET_GATE_PASS_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GATE_PASS_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass Startup Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       14-07-2018       ZA			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GATE_PASS_STARTUP_DATA] 

	@UserID				VARCHAR(50)
,	@OperationMode		VARCHAR(10)

AS

BEGIN

	DECLARE @Branch_ID INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @UserID)

	SELECT SBM.Branch_Name,SBM.Branch_ID,SDM.Name,SECM.Department_Id
    FROM SETUP_EMPLOYEE_COMPANY_MASTER SECM
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SPEC ON SECM.Employee_ID = SPEC.Employee_ID
	INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = SPEC.Branch_Id
	LEFT JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
	WHERE 1=1
	AND SPEC.User_ID = @UserID

	SELECT DISTINCT
	CAST(SSM.Supplier_ID AS VARCHAR) + ' | ' + Supplier_Name AS ID
,	Supplier_Name AS Name 
	FROM setup_supplier_master SSM
	WHERE 1=1
	AND SSM.IsActive = 1
	AND SSM.User_ID <> '' OR SSM.User_ID IS NOT NULL	
	ORDER BY Supplier_Name

	SELECT Department_ID AS ID,Name AS Name 
	FROM SETUP_DEPARTMENT_MASTER
	WHERE IsActive = 1

	SELECT Warehouse_ID AS id, Warehouse_Name AS Name 
	FROM setup_warehouse_master
	WHERE IsActive = 1
	AND Branch_Id = @Branch_ID
	ORDER BY 2

	SELECT 
	CAST(Company_ID AS VARCHAR) + ' | ' + CAST(Branch_ID AS VARCHAR) + ' | ' + Branch_Name AS ID
,	Branch_Name AS Name  
	FROM [SETUP_BRANCH_MASTER]
	WHERE 1=1
	AND IsActive = 1
	AND Branch_ID <> @Branch_ID
	ORDER BY Branch_Name

	IF @OperationMode = ''
	BEGIN
	
	SELECT 
	Gatepass_Reason_ID AS ID
,	Gatepass_Reason AS Name
,	Issue_Type
	FROM Setup_Gatepass_Reason_Master
	WHERE 1=1
	AND Is_Active = 1
	AND Property_ID=@Branch_ID
	ORDER BY Gatepass_Reason

	SELECT 
	Gatepass_Other_Detail_ID AS ID
,	Gatepass_Other_Detail AS Name
	FROM SETUP_GATEPASS_OTHER_DETAIL_MASTER
	WHERE 1=1
	AND Property_ID=@Branch_ID
	AND Is_Active = 1
	ORDER BY Gatepass_Other_Detail

	END

	ELSE

	BEGIN

		SELECT 
		Gatepass_Reason_ID AS ID
	,	Gatepass_Reason AS Name
	,	Issue_Type
		FROM Setup_Gatepass_Reason_Master
		WHERE 1=1
		ORDER BY Gatepass_Reason

		SELECT 
		Gatepass_Other_Detail_ID AS ID
	,	Gatepass_Other_Detail AS Name
		FROM SETUP_GATEPASS_OTHER_DETAIL_MASTER
		WHERE 1=1
		ORDER BY Gatepass_Other_Detail

	END

	SELECT 
	AMR_Attachment_Type_ID as AttachmentTypeID, 
	AMR_Attachment_Type_Name as AttachmentTypeName
	FROM SETUP_AMR_ATTACHMENT_TYPE_MASTER
END
