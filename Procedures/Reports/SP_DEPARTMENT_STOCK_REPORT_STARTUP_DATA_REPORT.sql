IF OBJECTPROPERTY(OBJECT_ID('SP_DEPARTMENT_STOCK_REPORT_STARTUP_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_DEPARTMENT_STOCK_REPORT_STARTUP_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to SP_DEPARTMENT_STOCK_REPORT_STARTUP_DATA_REPORT

ZA = ZUHAIR ALI


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-11-2019       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE  PROCEDURE [dbo].[SP_DEPARTMENT_STOCK_REPORT_STARTUP_DATA_REPORT]
@Userid varchar(50)
AS
BEGIN

Declare @Branch_ID int

select @Branch_ID= Branch_Id
from SETUP_EMPLOYEE_PERSONAL_MASTER
where User_ID= @Userid

		SELECT DISTINCT Branch_ID, Branch_Name 
		FROM SETUP_BRANCH_MASTER
		WHERE IsActive = 1		
		ORDER BY 2 

		SELECT DISTINCT
		SDM.Department_ID,
		Name AS Dept_Name
		FROM SETUP_DEPARTMENT_MASTER SDM
		WHERE 1=1
		AND SDM.IsActive = 1
		ORDER BY Dept_Name

		SELECT
		Branch_Id
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		WHERE 1=1
		AND User_ID = @Userid

		SELECT swm.Warehouse_ID, swm.Warehouse_Name
		FROM setup_warehouse_master swm 
		INNER JOIN SETUP_WAREHOUSE_DETAIL swd on swm.Warehouse_ID=  swd.Warehouse_ID
		WHERE swm.Branch_Id= @Branch_ID
		AND swd.Category_ID IN (1,21)
		ORDER BY 2
END
