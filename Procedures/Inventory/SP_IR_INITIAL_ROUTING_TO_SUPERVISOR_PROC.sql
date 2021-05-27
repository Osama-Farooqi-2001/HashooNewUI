IF OBJECTPROPERTY(object_id('SP_IR_INITIAL_ROUTING_TO_SUPERVISOR'), N'IsProcedure') = 1
DROP PROCEDURE SP_IR_INITIAL_ROUTING_TO_SUPERVISOR
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_IR_INITIAL_ROUTING_TO_SUPERVISOR]
	 @OrderForEmp_ID Nvarchar(255)
	,@Required_for_ID int
	
AS
BEGIN
DECLARE @EmployeeID int
,       @Designation_Name Nvarchar(255),@email Nvarchar(100)

       SELECT @EmployeeID = secm.Root_Employee_ID
	   FROM SETUP_EMPLOYEE_PERSONAL_MASTER sepm
	   INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER secm ON sepm.Employee_ID = secm.Employee_ID 
	   WHERE 1=1
	   AND User_ID =  @OrderForEmp_ID

	  

		select 
		SEPM.User_ID,
		SEPM.Email,
		SEPM.First_Name  + CASE WHEN Middle_Name = '' OR Middle_Name IS NULL THEN ' ' WHEN Middle_Name <> '' OR Middle_Name IS NOT NULL THEN Middle_Name END +  SEPM.Last_Name AS [EmployeeName],
		SECM.Employee_ID,
		sdtm.designation as Designation
		from SETUP_EMPLOYEE_COMPANY_MASTER SECM
		inner join SETUP_EMPLOYEE_PERSONAL_MASTER SEPM on 
		SEPM.Employee_ID = SECM.Employee_ID 
		INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER sdtm ON sdtm.F_Code = secm.F_Code
		where SECM.Employee_ID = @EmployeeID
		and isnull(SECM.Effective_Date,'') = (select isnull(MAX(Effective_Date),'') from SETUP_EMPLOYEE_COMPANY_MASTER where Employee_ID = SECM.Employee_ID)
		and SEPM.IsActive = 1
END


