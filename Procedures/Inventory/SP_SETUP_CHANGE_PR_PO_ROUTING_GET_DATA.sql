IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_PR_PO_ROUTING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_PR_PO_ROUTING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PR Routing Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-03-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_PR_PO_ROUTING_GET_DATA] 
@Last_Sent_To bigint,
@Type varchar(10) = ''
AS
BEGIN
IF @Type = 'PR'
BEGIN
	;WITH PRIDS AS (

		SELECT 
		AMRM.Transaction_ID AS 'PR_ID'
	,	AMRM.Administrative_Material_Requisition_ID AS 'AMRID'
	,	AMRM.Comment As Subject
	,   (SELECT Branch_Name FROM SETUP_BRANCH_MASTER SBM WHERE amrm.BranchID = Branch_ID AND SBM.IsActive = 1) AS Branch
	,   AMRM.BranchID AS Branch_ID
	,   (SELECT Name FROM SETUP_DEPARTMENT_MASTER SDM WHERE amrm.Department_ID = Department_ID AND SDM.IsActive = 1) AS Department
	,   AMRM.Department_ID AS Department_ID
	,   IIF(amrm.Is_Budgeted = 1, 'Yes', 'No') AS Budgeted
	,   (SELECT AMR_Type_Name FROM SETUP_AMR_TYPE_MASTER WHERE AMR_Type_ID = amrm.AMR_Type_ID) AS PR_Type
	,   IIF(amrm.Is_Catalog = 1, 'Yes', 'No') AS Catalogue
	,   (SELECT Expenditure_Type_Name FROM SETUP_EXPENDITURE_TYPE WHERE amrm.Expenditure_Type_ID = Expenditure_Type_ID) AS Expense_Type
	,   AMRM.Total_Price AS Total_Price
	,	AMRM.Transaction_Date AS 'PR_DATE'
	,   CONVERT(VARCHAR(50),sepm2.Employee_ID) AS Prepared_By
	,	SEPM.First_Name + '' + ISNULL(SEPM.Middle_Name,'') + '' + SEPM.Last_Name AS Sent_To 
	,	PSAM.Sent_To AS LastSentTo
	,	AMRR.Reason_Name
	,	AMRR.Reason_ID
	,	PSAM.System_Activity_ID
		FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM
		INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Administrative_Material_Requisition_ID = CAST(PSAM.Transaction_ID AS BIGINT) AND PSAM.Form_ID = 102 AND PSAM.Sent_To = @Last_Sent_To
		INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON PSAM.Sent_To = SEPM.Employee_ID
		inner join SETUP_EMPLOYEE_PERSONAL_MASTER sepm2 on amrm.Prepared_By_ID = sepm2.User_ID
		LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
		WHERE 1=1
       
		AND PSAM.Sent_To = @Last_Sent_To

		AND AMRM.Status_ID = 1

		AND ISNULL(PSAM.Sent_To_Type,'E') = 'E'

		AND ISNULL(AMRM.Is_Closed,0) = 0

		and	ISNULL(AMRM.Is_last_Approval,0)=0

		AND AMRM.Transaction_ID NOT IN (
											 SELECT 
											 POSD.Source_Transaction_ID 
											 FROM PURCHASE_ORDER_SOURCE_DETAIL POSD
											 INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POSD.Purchase_Order_ID
											 AND POM.Status_ID <> 3
										)
		)
,		SystemIDS AS 
		(
												SELECT Max(System_Activity_ID) AS System_Activity_ID
												FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM
												INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Administrative_Material_Requisition_ID = PSAM.Transaction_ID
												WHERE 1=1
												AND AMRM.Administrative_Material_Requisition_ID = PSAM.Transaction_ID                                           
												AND Form_ID = 102
												AND ActivityType_ID <> 18
												GROUP BY PSAM.Transaction_ID

		)

		SELECT
		PR_ID
	,	AMRID
	,	Subject
	,	Branch
	,	Branch_ID
	,	Department
	,	Department_ID
	,	Budgeted
	,	PR_Type
	,	Catalogue
	,	Expense_Type
	,	Total_Price
	,	PR_DATE
	,	Prepared_By
	,	Sent_To
	,	LastSentTo
	,	Reason_ID
	,	Reason_Name
		FROM PRIDS PRI
		INNER JOIN SystemIDS SI ON SI.System_Activity_ID = PRI.System_Activity_ID
		ORDER BY PRI.PR_ID, PRI.Reason_Name
END
ELSE IF @Type = 'PO'
BEGIN
;WITH POIDS AS 
(

	SELECT 
	pom.Transaction_ID AS 'PO_ID'
,	pom.Purchase_Order_ID AS 'POID',
	pom.Comment As Subject,
	  (SELECT Branch_Name FROM SETUP_BRANCH_MASTER SBM WHERE pom.Branch_ID = SBM.Branch_ID AND SBM.IsActive = 1) AS Branch,
	  pom.Branch_ID AS Branch_ID,
	  (SELECT Name FROM SETUP_DEPARTMENT_MASTER SDM WHERE pom.PR_Department_ID = SDM.Department_ID AND SDM.IsActive = 1) AS Department,
	  pom.PR_Department_ID AS Department_ID,
	  IIF(pom.Is_Budgeted = 1, 'Yes', 'No') AS Budgeted,
	  (SELECT AMR_Type_Name FROM SETUP_AMR_TYPE_MASTER WHERE AMR_Type_ID = pom.AMR_Type_ID) AS PR_Type,
	  IIF(pom.Is_Catalogue = 1, 'Yes', 'No') AS Catalogue,
	  (SELECT Expenditure_Type_Name FROM SETUP_EXPENDITURE_TYPE WHERE pom.Expenditure_Type_ID = Expenditure_Type_ID) AS Expense_Type,
	  pom.Total_Amount AS Total_Price,
	  pom.Transaction_Date as 'PO_DATE',
	  pom.Supplier_ID,
	  CONVERT(VARCHAR(50),sepm2.Employee_ID) AS Prepared_By,
	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Sent_To
,	psam.Sent_To AS LastSentTo
,	AMRR.Reason_Name
,	AMRR.Reason_ID
,	PSAM.System_Activity_ID

	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM
	INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = convert(bigint,PSAM.Transaction_ID) AND PSAM.Form_ID = 82 AND PSAM.Sent_To = @Last_Sent_To
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON PSAM.Sent_To = SEPM.Employee_ID
	inner join SETUP_EMPLOYEE_PERSONAL_MASTER sepm2 on pom.Prepared_By_ID = sepm2.User_ID
	LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
	WHERE 1=1
	AND PSAM.Sent_To = @Last_Sent_To
	AND PSAM.Sent_To_Type = 'E'
	AND POM.Status_ID = 1
	AND ISNULL(POM.Is_last_Approval,0) =0
	AND ISNULL(POM.Is_Closed,0) = 0
	and pom.Purchase_Order_ID not in (
                                         select  RSD.PO_ID from RECEIPT_SOURCE_DETAIL RSD
                                         inner join RECEIPT_MASTER RM
                                         on RM.Receipt_Master_ID = RSD.Receipt_Master_ID
										 where RM.Branch_ID=POM.Branch_ID AND RM.Checked_By is not null
									)
)


, SystemActivityIDS AS  (

														SELECT MAX(System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM 
														INNER JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = PSAM.Transaction_ID
														WHERE POM.Purchase_Order_ID = PSAM.Transaction_ID                                           
                                                              AND Form_ID=82
                                                              AND ActivityType_ID <> 18
															AND ISNULL(POM.Is_Closed,0) = 0
														GROUP BY PSAM.Transaction_ID
                                               
						)

	SELECT 
	PO_ID
,	POID
,	Subject
,	Branch
,	Branch_ID
,	Department
,	Department_ID
,	Budgeted
,	PR_Type
,	Catalogue
,	Expense_Type
,	Total_Price
,	PO_DATE
,	Supplier_ID
,	Prepared_By
,	Sent_To
,	LastSentTo
,	Reason_Name
,	Reason_ID
	FROM POIDS PO
	INNER JOIN SystemActivityIDS  SI ON SI.System_Activity_ID = PO.System_Activity_ID
	ORDER BY PO.PO_ID
END
END