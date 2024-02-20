IF OBJECTPROPERTY(object_id('SP_GET_GATEPASS_MASTER_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE [SP_GET_GATEPASS_MASTER_REPORT]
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
   001       10-19-2017      AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GATEPASS_MASTER_REPORT]
(
   @GatePass_ID as bigint
  
)
AS
BEGIN
Declare @Property_ID int,@Is_Returnable int,@IssueType char(2),@LastApprovalNumber int,@SecondLastApprovalNumber int, @CurrentUserLoggedInReason VARCHAR(25)
select @Property_ID = Property_ID,@Is_Returnable=Is_Returnable,@IssueType=Issue_Type from Gatepass_Master where Gatepass_ID=  @GatePass_ID
select @LastApprovalNumber=Approval_Sequence,@SecondLastApprovalNumber=(Approval_Sequence-1) from Gatepass_Workflow_Setup where Is_Active=1 and Is_Last_Approval=1 and Property_ID=@Property_ID and Is_Returnable=@Is_Returnable and Issue_Type=@IssueType


SELECT	TOP 1 	@CurrentUserLoggedInReason							= (AMRR.Reason_Name)
				FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psm 
				INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSM.Reason_ID
				INNER JOIN Gatepass_Master d on psm.Transaction_ID	= d.Gatepass_ID 
				AND d.Gatepass_ID									=	@Gatepass_ID 				
				WHERE psm.Form_ID									=	322
				ORDER BY System_Activity_ID DESC

;with GetllEmployee as (select user_id,Employee_ID from SETUP_EMPLOYEE_PERSONAL_MASTER where Branch_Id=  @Property_ID and IsActive= 1)
 select gm.Transaction_ID
 ,      Gatepass_Date
 ,		FORMAT(gm.Created_Date,'dd/MM/yyyy hh:mm tt') AS PreparedDate
 ,      sdm.Name as DepartmentName
 ,      sbm.Branch_Name as Property
 ,      sgrm.Gatepass_Reason
 ,      CASE WHEN gm.Is_Returnable = 1 THEN 'Yes' ELSE 'No' END  as Is_Returnable
 ,		CASE WHEN gm.Issue_Type = 'O' THEN 'Other' WHEN gm.Issue_Type = 'B' THEN 'Property' ELSE 'Supplier' END AS IssueType
 ,      CASE WHEN gm.Issue_Type= 'O' THEN  sgodm.Gatepass_Other_Detail WHEN gm.Issue_Type= 'B' THEN  sbmmPSL.Branch_Name ELSE  ssm.Supplier_Name END as IssueTO
 ,      CASE WHEN gm.Is_Active = 1 THEN 'Yes' Else 'No' end as  Is_Active
 ,      CASE WHEN gm.Is_Closed = 1 THEN 'Yes' Else 'No' end as  Is_Closed
 ,		gm.Expected_Return_Date
 ,		gm.Actual_Return_Date
 ,		gm.Gatepass_Instructions
 ,      f.User_ID 
		+ ( CASE WHEN ((@Is_Returnable=0 and @LastApprovalNumber=1) or (@Is_Returnable=1 and @SecondLastApprovalNumber=1)) then ' (check-out) ' when (@Is_Returnable=1 and @LastApprovalNumber=1) then ' (check-in) ' else '' end) 
		as ApprovedOne
 ,      gm.Approval1_Date
 ,      f1.User_ID  
		+ ( CASE WHEN ((@Is_Returnable=0 and @LastApprovalNumber=2) or (@Is_Returnable=1 and @SecondLastApprovalNumber=2)) then ' (check-out) ' when (@Is_Returnable=1 and @LastApprovalNumber=2) then ' (check-in) ' else '' end) 
		as ApprovedTwo
 ,      gm.Approval2_Date
 ,      f2.User_ID  
		+ ( CASE WHEN ((@Is_Returnable=0 and @LastApprovalNumber=3) or (@Is_Returnable=1 and @SecondLastApprovalNumber=3)) then ' (check-out) ' when (@Is_Returnable=1 and @LastApprovalNumber=3) then ' (check-in) ' else '' end) 
		as ApprovedThree
 ,      gm.Approval3_Date
 ,      f3.User_ID  
		+ ( CASE WHEN ((@Is_Returnable=0 and @LastApprovalNumber=4) or (@Is_Returnable=1 and @SecondLastApprovalNumber=4)) then ' (check-out) ' when (@Is_Returnable=1 and @LastApprovalNumber=4) then ' (check-in) ' else '' end) 
		as ApprovedFour
 ,      gm.Approval4_Date
 ,      f4.User_ID  
		+ ( CASE WHEN ((@Is_Returnable=0 and @LastApprovalNumber=5) or (@Is_Returnable=1 and @SecondLastApprovalNumber=5)) then ' (check-out) ' when (@Is_Returnable=1 and @LastApprovalNumber=5) then ' (check-in) ' else '' end) 
		as ApprovedFive
 ,      gm.Approval5_Date
 ,      f5.User_ID  
		+ ( CASE WHEN ((@Is_Returnable=0 and @LastApprovalNumber=6) or (@Is_Returnable=1 and @SecondLastApprovalNumber=6)) then ' (check-out) ' when (@Is_Returnable=1 and @LastApprovalNumber=6) then ' (check-in) ' else '' end) 
		as ApprovedSix
 ,      gm.Approval6_Date
 ,      f6.User_ID  
		+ ( CASE WHEN ((@Is_Returnable=0 and @LastApprovalNumber=7) or (@Is_Returnable=1 and @SecondLastApprovalNumber=7)) then ' (check-out) ' when (@Is_Returnable=1 and @LastApprovalNumber=7) then ' (check-in) ' else '' end) 
		as ApprovedSeven
 ,      gm.Approval7_Date
 ,      f7.User_ID  
		+ ( CASE WHEN ((@Is_Returnable=0 and @LastApprovalNumber=8) or (@Is_Returnable=1 and @SecondLastApprovalNumber=8)) then ' (check-out) ' when (@Is_Returnable=1 and @LastApprovalNumber=8) then ' (check-in) ' else '' end) 
		as ApprovedEight
 ,      gm.Approval8_Date
 ,      f8.User_ID  
		+ ( CASE WHEN ((@Is_Returnable=0 and @LastApprovalNumber=9) or (@Is_Returnable=1 and @SecondLastApprovalNumber=9)) then ' (check-out) ' when (@Is_Returnable=1 and @LastApprovalNumber=9) then ' (check-in) ' else '' end) 
		as ApprovedNine
 ,      gm.Approval9_Date
 ,      f9.User_ID  
		+ ( CASE WHEN ((@Is_Returnable=0 and @LastApprovalNumber=10) or (@Is_Returnable=1 and @SecondLastApprovalNumber=10)) then ' (check-out) ' when (@Is_Returnable=1 and @LastApprovalNumber=10) then ' (check-in) ' else '' end) 
		as ApprovedTen
 ,      gm.Approval10_Date
 ,		@CurrentUserLoggedInReason AS ReasonName
 from Gatepass_Master gm
	INNER JOIN SETUP_DEPARTMENT_MASTER sdm On sdm.Department_ID				= gm.Department_ID
	INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID						= gm.Property_ID
	INNER JOIN Setup_Gatepass_Reason_Master sgrm on sgrm.Gatepass_Reason_ID = gm.Gatepass_Reason_ID
	LEFT join setup_supplier_master ssm on ssm.Supplier_ID					= gm.Issue_To_ID AND gm.Issue_Type = 'S'
	LEFT JOIN SETUP_BRANCH_MASTER sbmmPSL on sbmmPSL.Branch_ID				= gm.Issue_To_ID AND gm.Issue_Type = 'B'
	LEFT JOIN GetllEmployee f ON f.Employee_ID								= gm.Approval1_By_ID AND gm.Approval1_By_ID is not null
	LEFT JOIN GetllEmployee f1 ON f1.Employee_ID							= gm.Approval2_By_ID AND gm.Approval2_By_ID is not null
	LEFT JOIN GetllEmployee f2 ON f2.Employee_ID							= gm.Approval3_By_ID AND gm.Approval3_By_ID is not null
	LEFT JOIN GetllEmployee f3 ON f3.Employee_ID							= gm.Approval4_By_ID AND gm.Approval4_By_ID is not null
	LEFT JOIN GetllEmployee f4 ON f4.Employee_ID							= gm.Approval5_By_ID AND gm.Approval5_By_ID is not null
	LEFT JOIN GetllEmployee f5 ON f5.Employee_ID							= gm.Approval6_By_ID AND gm.Approval6_By_ID is not null
	LEFT JOIN GetllEmployee f6 ON f6.Employee_ID							= gm.Approval7_By_ID AND gm.Approval7_By_ID is not null
	LEFT JOIN GetllEmployee f7 ON f7.Employee_ID							= gm.Approval8_By_ID AND gm.Approval8_By_ID is not null
	LEFT JOIN GetllEmployee f8 ON f8.Employee_ID							= gm.Approval9_By_ID AND gm.Approval9_By_ID is not null
	LEFT JOIN GetllEmployee f9 ON f9.Employee_ID							= gm.Approval10_By_ID AND gm.Approval10_By_ID is not null
	LEFT OUTER JOIN SETUP_GATEPASS_OTHER_DETAIL_MASTER  sgodm ON sgodm.Gatepass_Other_Detail_ID=gm.Issue_To_ID AND gm.Issue_Type = 'O'
 WHERE 1=1
 and Gatepass_ID=  @GatePass_ID


	SELECT 
	ISNULL(GID.Item_ID, GPA.SubArticleId)				AS		Item_ID
,	ISNULL(INV.Name, GPA.SubArticleName)				AS		[Item/Article Name]
,	ISNULL(GID.Description,'')							AS		[Description]
,	CONVERT(DECIMAL(18,2), ISNULL(Quantity,0.00))		AS		[Quantity]
,   CASE WHEN GPM.Is_Returnable = 1 THEN CONVERT(DECIMAL(18,2),ISNULL(GID.Pre_Receive_Quantity,0.00)) ELSE 0.00 END	AS ReceivedQuantity
,   CASE WHEN GPM.Is_Returnable = 1 THEN CONVERT(DECIMAL(18,2),ISNULL(GID.ReceivedQuantity,0.00)) ELSE 0.00 END AS ReceiveQuantity													 
,	CASE WHEN GPM.Is_Returnable = 1 THEN CONVERT(DECIMAL(18,2), GID.Quantity) - CONVERT(DECIMAL(18,2),ISNULL(GID.Pre_Receive_Quantity,0)) ELSE 0.00 END AS BalanceQuantity
,	ISNULL(INV.Measurement_Type,GPA.SubUoM)				AS		UOM
	FROM Gatepass_Item_Detail GID
	INNER JOIN Gatepass_Master GPM ON GPM.Gatepass_ID = GID.Gatepass_ID
	LEFT JOIN INVENTORY_setup_item_master INV ON INV.Item_ID= GID.Item_ID
	LEFT JOIN GatePassArticles GPA ON GPA.SubArticleId = GID.Item_ID
	WHERE 1=1
	AND GID.Gatepass_ID = @GatePass_ID

 select im.Transaction_ID,sdm.Name as DepartmentNmae
 from Gatepass_Source_Detail gsd
 LEFT JOIN ISSUE_MASTER im ON im.Transaction_ID = gsd.Issue_ID
 LEFT JOIN SETUP_DEPARTMENT_MASTER	sdm on sdm.Department_ID=  im.Issue_ID
 where 1=1
 and Gatepass_ID = @GatePass_ID
END