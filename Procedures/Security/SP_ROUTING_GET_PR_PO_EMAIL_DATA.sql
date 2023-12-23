IF OBJECTPROPERTY(OBJECT_ID('SP_ROUTING_GET_PR_PO_EMAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ROUTING_GET_PR_PO_EMAIL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PR/PO email Routing Data.

ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   00       25-10-2018       MO			  Updated.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ROUTING_GET_PR_PO_EMAIL_DATA] 
@TransactionID varchar(20)
AS
DECLARE @prefix varchar(10) = SUBSTRING(@TransactionID, 4,2);
BEGIN

IF @prefix = 'PR' OR @prefix = 'CR'
BEGIN
select 
	  --amrm.Transaction_ID as 'PR_ID',
	  amrm.Transaction_ID as 'PR_ID',
	  amrm.Comment As Subject,
	  (SELECT Branch_Name FROM SETUP_BRANCH_MASTER SBM WHERE amrm.BranchID = Branch_ID AND SBM.IsActive = 1) AS Branch,
	  amrm.BranchID AS Branch_ID,
	  (SELECT Name FROM SETUP_DEPARTMENT_MASTER SDM WHERE amrm.Department_ID = Department_ID AND SDM.IsActive = 1) AS Department,
	  amrm.Department_ID AS Department_ID,
	  IIF(amrm.Is_Budgeted = 1, 'Yes', 'No') AS Budgeted,
	  (SELECT AMR_Type_Name FROM SETUP_AMR_TYPE_MASTER WHERE AMR_Type_ID = amrm.AMR_Type_ID) AS PR_Type,
	  IIF(amrm.Is_Catalog = 1, 'Yes', 'No') AS Catalogue,
	  (SELECT Expenditure_Type_Name FROM SETUP_EXPENDITURE_TYPE WHERE amrm.Expenditure_Type_ID = Expenditure_Type_ID) AS Expense_Type,
	  amrm.Total_Price AS Total_Price,
	  amrm.Transaction_Date as 'PR_DATE',
	  CONVERT(VARCHAR(50),sepm2.Employee_ID) AS Prepared_By,
	  sepm.First_Name + '' + ISNULL(sepm.Middle_Name,'') + '' + sepm.Last_Name AS Sent_To , 
	  psam.Sent_To AS LastSentTo
from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR psam
inner join ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER amrm
on amrm.Administrative_Material_Requisition_ID = psam.Transaction_ID
inner join SETUP_EMPLOYEE_PERSONAL_MASTER sepm on psam.Sent_To = sepm.Employee_ID
inner join SETUP_EMPLOYEE_PERSONAL_MASTER sepm2 on amrm.Prepared_By_ID = sepm2.User_ID
where 1 = 1
AND amrm.Transaction_ID = @TransactionID
AND psam.System_Activity_ID = (
                                                       SELECT Max(System_Activity_ID) 
                                                       FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR                                                               
                                                       where amrm.Administrative_Material_Requisition_ID = Transaction_ID                                           
                                                              AND Form_ID=102
                                                              And ActivityType_ID <> 18
                                                       GROUP BY Transaction_ID
                                                )
and amrm.Status_ID = 1
AND PSAM.Reason_ID <> 30
--and amrm.Transaction_ID not in (
--                                         select POSD.Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL POSD
--                                         inner join PURCHASE_ORDER_MASTER POM
--                                         on POM.Purchase_Order_ID = POSD.Purchase_Order_ID
--										 AND POM.Status_ID <> 3
--)

order by amrm.Transaction_ID
END

ELSE IF @prefix = 'PO'
BEGIN
select 
	  pom.Transaction_ID as 'PO_ID',
	  pom.Comment As Subject,
	  (SELECT Branch_Name FROM SETUP_BRANCH_MASTER SBM WHERE pom.Branch_ID = Branch_ID AND SBM.IsActive = 1) AS Branch,
	  pom.Branch_ID AS Branch_ID,
	  (SELECT Name FROM SETUP_DEPARTMENT_MASTER SDM WHERE pom.PR_Department_ID = Department_ID AND SDM.IsActive = 1) AS Department,
	  pom.PR_Department_ID AS Department_ID,
	  IIF(pom.Is_Budgeted = 1, 'Yes', 'No') AS Budgeted,
	  (SELECT AMR_Type_Name FROM SETUP_AMR_TYPE_MASTER WHERE AMR_Type_ID = pom.AMR_Type_ID) AS PR_Type,
	  IIF(pom.Is_Catalogue = 1, 'Yes', 'No') AS Catalogue,
	  (SELECT Expenditure_Type_Name FROM SETUP_EXPENDITURE_TYPE WHERE pom.Expenditure_Type_ID = Expenditure_Type_ID) AS Expense_Type,
	  pom.Total_Amount AS Total_Price,
	  pom.Transaction_Date as 'PO_DATE',
	  pom.Supplier_ID,
	  CONVERT(VARCHAR(50),sepm2.Employee_ID) AS Prepared_By,
	  sepm.First_Name + '' + ISNULL(sepm.Middle_Name,'') + '' + sepm.Last_Name AS Sent_To , 
	  psam.Sent_To AS LastSentTo
from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO psam
inner join PURCHASE_ORDER_MASTER pom on pom.Purchase_Order_ID = psam.Transaction_ID
inner join SETUP_EMPLOYEE_PERSONAL_MASTER sepm on psam.Sent_To = sepm.Employee_ID
inner join SETUP_EMPLOYEE_PERSONAL_MASTER sepm2 on pom.Prepared_By_ID = sepm2.User_ID
where 

pom.Transaction_ID = @TransactionID
       
AND psam.System_Activity_ID = (
                                                       SELECT Max(System_Activity_ID) 
                                                       FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO                                                               
                                                       where pom.Purchase_Order_ID = Transaction_ID                                           
                                                              AND Form_ID=82
                                                              And ActivityType_ID <> 18
                                                       GROUP BY Transaction_ID
                                                )
and pom.Status_ID = 1
and pom.Transaction_ID not in (
                                         select POSD.Source_Transaction_ID from PURCHASE_ORDER_SOURCE_DETAIL POSD
                                         inner join PURCHASE_ORDER_MASTER POM
                                         on POM.Purchase_Order_ID = POSD.Purchase_Order_ID
)

order by pom.Transaction_ID
END

END