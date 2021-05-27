IF OBJECTPROPERTY(object_id('SP_GET_EXPIRED_ITEMS_REPORT_SARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_EXPIRED_ITEMS_REPORT_SARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*

*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Expired Items Report Startup Data.

MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       09-12-2019       MO			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_EXPIRED_ITEMS_REPORT_SARTUP_DATA]  

@User_ID NVARCHAR(55)

AS

	BEGIN
		  
		  SELECT
		  DISTINCT
		  CMM.Category_ID,
		  CMM.Category_Name
		  FROM
		  SETUP_CATEGORY_MASTER SCM
		  INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = SCM.Root_Category_ID
		  INNER JOIN SETUP_CATEGORY_MASTER CMM ON CMM.Category_ID = CM.Root_Category_ID
		  WHERE 1 = 1
		  ORDER BY Category_Name

		  SELECT CONVERT(VARCHAR, GETDATE(), 103) AS To_Date

		  	SELECT 
			Branch_ID
		,	Branch_Name
			FROM SETUP_BRANCH_MASTER
			WHERE 1=1
			AND IsActive = 1
			ORDER BY Branch_Name

			SELECT Branch_Id 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE User_ID = @User_ID


	END