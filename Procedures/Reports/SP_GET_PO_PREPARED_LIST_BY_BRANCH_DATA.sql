IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PO_PREPARED_LIST_BY_BRANCH_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PO_PREPARED_LIST_BY_BRANCH_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for getting selected branch preparedby Data.

MO = Muhammad Owais


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-09-2019       MO			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PO_PREPARED_LIST_BY_BRANCH_DATA]
	@BranchID INT,
	@mode INT
AS
BEGIN
		IF @mode = 1
		BEGIN
		SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR ON AMR.Prepared_By_ID = SEPM.User_ID
		WHERE 1 = 1
			  AND (SEPM.Branch_Id = @branchID OR @BranchID = -1)
		ORDER BY Employee_Name
		END

		ELSE IF @mode = 2
		BEGIN
		SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Prepared_By_ID = SEPM.User_ID
		WHERE 1 = 1
			  AND (SEPM.Branch_Id = @branchID OR @BranchID = -1)
		ORDER BY Employee_Name
		END
END


