IF OBJECTPROPERTY(OBJECT_ID('SP_GET_DEPT_UNCONSUMED_LIST_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_DEPT_UNCONSUMED_LIST_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Dept Unconsumed Startup Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       28-10-2019       ZA			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_DEPT_UNCONSUMED_LIST_STARTUP_DATA]

@User_ID nvarchar(50)

AS

BEGIN

	DECLARE @EmployeeID INT
	,		@BranchID INT

	SELECT @EmployeeID = Employee_ID
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE 1=1
	AND User_ID = @User_ID

	SELECT @BranchID = Branch_Id
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE 1=1
	AND User_ID = @User_ID

	SELECT DISTINCT SDM.Department_ID AS Department_ID,SDM.Name AS Name 
	FROM SETUP_DEPARTMENT_MASTER SDM
	INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER DSM ON DSM.Department_ID = SDM.Department_ID 
	WHERE 1=1
	AND	DSM.Is_Active = 1
	AND DSM.Property_ID = @BranchID
	ORDER BY 2

	SELECT DISTINCT ISM.Item_ID, ISM.Name AS Item_Name 
	FROM INVENTORY_setup_item_master ism
	INNER JOIN DEPARTMENT_INVENTORY_STOCK_DETAIL DSD ON DSD.Item_ID = ism.Item_ID
	WHERE 1=1
	AND	ism.Is_Active = 1	
	ORDER BY 2

	SELECT DISTINCT User_ID, EPM.First_Name + ' ' + ISNULL(EPM.Middle_Name,' ') + ' ' + EPM.Last_Name  AS Full_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER EPM
	INNER JOIN DEPARTMENT_INVENTORY_STOCK_MASTER DSM ON DSM.Prepared_By_ID = EPM.Employee_ID
	WHERE 1=1
	AND DSM.Property_ID = @BranchID
	AND EPM.Branch_Id = @BranchID
END
