IF OBJECTPROPERTY(OBJECT_ID('SP_Fx_Finance_Logs_STARTUP_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_Fx_Finance_Logs_STARTUP_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Supplier Request Master Startup Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-08-2022       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_Fx_Finance_Logs_STARTUP_DATA_REPORT]
@Userid varchar(50),
@companyid Int
AS
BEGIN
		--table 0 : branch id
		DEClARE @BranchID int 
		select @BranchID= Branch_Id from SETUP_EMPLOYEE_PERSONAL_MASTER where user_id = @Userid
		select @BranchID as Branch_Id

		--table 1 : property table
		SELECT Branch_ID, Branch_Name 
		FROM SETUP_BRANCH_MASTER
		WHERE IsActive = 1
		AND Branch_ID = @BranchID
		ORDER BY Branch_Name
		
		--table 2 : start and end date
		SELECT '01/' + CONVERT(VARCHAR(4) , MONTH(GETDATE())) + '/' + CONVERT(VARCHAR(4) ,YEAR(GETDATE())) AS From_Date, CONVERT(VARCHAR(10), GETDATE(), 103) AS To_Date
END