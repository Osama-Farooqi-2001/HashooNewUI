IF OBJECTPROPERTY(object_id('SP_GET_REORDER_STOCK_REPORT_SARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REORDER_STOCK_REPORT_SARTUP_DATA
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
   001       29-11-2019       MO			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_REORDER_STOCK_REPORT_SARTUP_DATA] 
	@User_ID NVARCHAR(100) 
AS

	BEGIN
		  SELECT Branch_ID , Branch_Name
		  FROM SETUP_BRANCH_MASTER
		  WHERE 1=1
		  AND IsActive= 1
		  Order by Branch_Name
 
		  SELECT Warehouse_ID ,Warehouse_Name 
		  FROM setup_warehouse_master 
		  WHERE 1 = 1 
				AND Branch_ID = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1 = 1 AND User_ID = @User_ID) 
				AND IsActive = 1
		  ORDER BY 2 

		  SELECT Branch_ID
		  FROM SETUP_BRANCH_MASTER
		  WHERE 1=1
		        AND Branch_ID = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1 = 1 AND User_ID = @User_ID)
		        AND IsActive= 1

		  SELECT CONVERT(VARCHAR, GETDATE(), 103) AS To_Date
	END
	
	


