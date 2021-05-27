IF OBJECTPROPERTY(object_id('SP_GET_ISSUE_SOURCE_VALIDATION'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ISSUE_SOURCE_VALIDATION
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


CREATE PROCEDURE [dbo].[SP_GET_ISSUE_SOURCE_VALIDATION] 
(  
  @login_User_ID     INT
 ,@Issue_Transaction_ID Nvarchar(Max)
)
 
AS
DECLARE @BranchType nvarchar(100)
,@Is_Closed  bit
,@Checked_By nvarchar(Max)
,@MRR_Transaction_ID NVARCHAR(50)
  BEGIN --1

  SELECT @Checked_By = Checked_By 
  FROM ISSUE_MASTER
  WHERE Transaction_ID = @Issue_Transaction_ID

  SELECT @MRR_Transaction_ID = External_Ref_No1 
  FROM ISSUE_MASTER
  WHERE Transaction_ID = @Issue_Transaction_ID

  IF @Issue_Transaction_ID = ''
  BEGIN
     WITH GetTransactionlastSentTo as (SELECT DISTINCT Max(System_Activity_ID) AS System_Activity_ID , Transaction_ID    
													   FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR 
													WHERE 1=1
													AND Form_ID = 159
													 Group BY Transaction_ID)

				  ,SentTO as (Select Sent_To,aa.Transaction_ID 
							   FROM GetTransactionlastSentTo aa 
							INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR   psam ON aa.System_Activity_ID	= psam.System_Activity_ID  AND Sent_To = @login_User_ID)
			



        SELECT DISTINCT mm.Issue_Request_ID
		,      mm.Transaction_ID
		,      sbm.Branch_Name
		,      sdm.Name
		,      mm.Make_ID
		,      mm.Make_Date
		,      sbm.Branch_ID
		,      swm.Warehouse_ID 
		,      swm.Warehouse_Name
		,      mm.Required_For_Type
		,	   mm.Meal_Period_ID
		,	   mm.Meal_Type_ID
		,      ISNULL(mm.Required_For_ID,ss.Department_ID) AS Required_For_ID
		,      CASE WHEN mm.Required_For_Type = 'S' THEN ssm.Supplier_Name 
					WHEN mm.Required_For_Type = 'E' THEN sepm.First_Name + ' ' + sepm.Last_Name
					WHEN mm.Required_For_Type = 'D' THEN sdm.Name 
					WHEN mm.Required_For_Type = 'B' THEN sbm.Branch_Name
					END
			   AS RequiredName
		--,      ISNULL(sepm.First_Name + ' ' + sepm.Last_Name,ss.name) AS RequiredName
		,      0 as Checked

		FROM mrr_master mm
		INNER JOIN mrr_detail md					   ON mm.issue_request_ID = md.issue_request_ID
		LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = mm.Required_For_ID and mm.Required_For_Type = 'E'
		LEFT JOIN SETUP_DEPARTMENT_MASTER ss           ON ss.Department_ID = mm.Required_For_ID and mm.Required_For_Type = 'D'
		LEFT JOIN setup_supplier_master ssm           ON ssm.Supplier_ID = mm.Required_For_ID and mm.Required_For_Type = 'S'
		LEFT JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL   ON PSL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
		LEFT JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL   ON HHL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
		LEFT JOIN SETUP_BRANCH_MASTER sbm             ON sbm.Branch_ID = mm.Property_ID
		LEFT JOIN SETUP_DEPARTMENT_MASTER sdm         ON sdm.Department_ID = mm.Requested_By_Department
		INNER JOIN SentTO  psam				          ON psam.Transaction_ID = mm.issue_request_ID	AND psam.Sent_To = @login_User_ID
		LEFT JOIN setup_warehouse_master  swm         ON swm.Warehouse_ID = mm.Store_ID
		LEFT JOIN SETUP_WAREHOUSE_DETAIL  swd         ON swd.Warehouse_ID = swm.Warehouse_ID
		
		WHERE 1=1
		AND ISNULL(Is_Closed,0) <> 1
		AND mm.Is_LastApproval = 1
		ORDER BY mm.Make_Date
   END

   
   ELSE IF (@Checked_By IS NOT NULL  AND @Checked_By <> '')
   BEGIN
   WITH GetTransactionlastSentTo as (SELECT DISTINCT Max(System_Activity_ID) AS System_Activity_ID , Transaction_ID    
													   FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR  
													WHERE 1=1
													AND Form_ID = 159
													 Group BY Transaction_ID)

				  ,SentTO as (Select Sent_To,aa.Transaction_ID 
							   FROM GetTransactionlastSentTo aa 
							INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR  psam ON aa.System_Activity_ID	= psam.System_Activity_ID  AND Sent_To = @login_User_ID)
			

			SELECT DISTINCT 
			   
			   mm.Issue_Request_ID
		,      mm.Transaction_ID
		,      sbm.Branch_Name
		,      sdm.Name
		,      mm.Make_ID
		,      mm.Make_Date
		,      sbm.Branch_ID
		,      swm.Warehouse_ID 
		,      swm.Warehouse_Name
		,      mm.Required_For_Type
		,      ISNULL(mm.Required_For_ID,ss.Department_ID) as Required_For_ID
		--,      ISNULL(sepm.First_Name + ' ' + sepm.Last_Name,ss.name) as RequiredName
		,      CASE WHEN mm.Required_For_Type = 'S' THEN ssm.Supplier_Name 
				WHEN mm.Required_For_Type = 'E' THEN sepm.First_Name + ' ' + sepm.Last_Name
				WHEN mm.Required_For_Type = 'D' THEN sdm.Name 
				WHEN mm.Required_For_Type = 'B' THEN sbm.Branch_Name
				END
				AS RequiredName
		,	   mm.Meal_Period_ID
		,	   mm.Meal_Type_ID
		,      1 as Checked
		FROM ISSUE_MASTER im
		INNER JOIN mrr_master mm                      ON mm.Transaction_ID = im.External_Ref_No1
		INNER JOIN mrr_detail md					   ON mm.issue_request_ID = md.issue_request_ID
		LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = mm.Required_For_ID and mm.Required_For_Type = 'E'
		LEFT JOIN SETUP_DEPARTMENT_MASTER ss           ON ss.Department_ID = mm.Required_For_ID and mm.Required_For_Type = 'D'
		LEFT JOIN setup_supplier_master ssm           ON ssm.Supplier_ID = mm.Required_For_ID and mm.Required_For_Type = 'S'
		LEFT JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL   ON PSL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
		LEFT JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL   ON HHL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
		LEFT JOIN SETUP_BRANCH_MASTER sbm             ON sbm.Branch_ID = mm.Property_ID
		LEFT JOIN SETUP_DEPARTMENT_MASTER sdm         ON sdm.Department_ID = mm.Requested_By_Department
		
		LEFT JOIN setup_warehouse_master  swm         ON swm.Warehouse_ID = mm.Store_ID
		LEFT JOIN SETUP_WAREHOUSE_DETAIL  swd         ON swd.Warehouse_ID = swm.Warehouse_ID
		
		WHERE 1=1
		AND im.Transaction_ID =  @Issue_Transaction_ID
		AND mm.Transaction_ID = @MRR_Transaction_ID
		--AND ISNULL(Is_Closed,0) <> 1
		 
		UNION ALL

        SELECT DISTINCT 
			   
			   mm.Issue_Request_ID
		,      mm.Transaction_ID
		,      sbm.Branch_Name
		,      sdm.Name
		,      mm.Make_ID
		,      mm.Make_Date
		,      sbm.Branch_ID
		,      swm.Warehouse_ID 
		,      swm.Warehouse_Name
		,      mm.Required_For_Type
		,      ISNULL(mm.Required_For_ID,ss.Department_ID) as Required_For_ID
		--,      ISNULL(sepm.First_Name + ' ' + sepm.Last_Name,ss.name) as RequiredName
		,      CASE WHEN mm.Required_For_Type = 'S' THEN ssm.Supplier_Name 
				WHEN mm.Required_For_Type = 'E' THEN sepm.First_Name + ' ' + sepm.Last_Name
				WHEN mm.Required_For_Type = 'D' THEN sdm.Name 
				WHEN mm.Required_For_Type = 'B' THEN sbm.Branch_Name
				END
				AS RequiredName
		,	   mm.Meal_Period_ID
		,	   mm.Meal_Type_ID
		,      0 as Checked
		FROM mrr_master mm
		INNER JOIN mrr_detail md					   ON mm.issue_request_ID = md.issue_request_ID
		LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = mm.Required_For_ID and mm.Required_For_Type = 'E'
		LEFT JOIN SETUP_DEPARTMENT_MASTER ss           ON ss.Department_ID = mm.Required_For_ID and mm.Required_For_Type = 'D'
		LEFT JOIN setup_supplier_master ssm           ON ssm.Supplier_ID = mm.Required_For_ID and mm.Required_For_Type = 'S'
		LEFT JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL   ON PSL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
		LEFT JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL   ON HHL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
		LEFT JOIN SETUP_BRANCH_MASTER sbm             ON sbm.Branch_ID = mm.Property_ID
		LEFT JOIN SETUP_DEPARTMENT_MASTER sdm         ON sdm.Department_ID = mm.Requested_By_Department
		INNER JOIN SentTO  psam				          ON psam.Transaction_ID = mm.issue_request_ID	AND psam.Sent_To = @login_User_ID
		LEFT JOIN setup_warehouse_master  swm         ON swm.Warehouse_ID = mm.Store_ID
		LEFT JOIN SETUP_WAREHOUSE_DETAIL  swd         ON swd.Warehouse_ID = swm.Warehouse_ID
		
		WHERE 1=1
	--	AND ISNULL(Is_Closed,0) <> 1
		AND mm.Transaction_ID = @MRR_Transaction_ID
		AND mm.Transaction_ID not in (SELECT distinct  mm.Transaction_ID
											FROM ISSUE_MASTER im
											INNER JOIN mrr_master mm                      ON mm.Transaction_ID = im.External_Ref_No1
											INNER JOIN mrr_detail md					   ON mm.issue_request_ID = md.issue_request_ID
											LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = mm.Required_For_ID and mm.Required_For_Type = 'E'
											LEFT JOIN SETUP_DEPARTMENT_MASTER ss           ON ss.Department_ID = mm.Required_For_ID and mm.Required_For_Type = 'D'
											LEFT JOIN setup_supplier_master ssm           ON ssm.Supplier_ID = mm.Required_For_ID and mm.Required_For_Type = 'S'
											LEFT JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL   ON PSL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
											LEFT JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL   ON HHL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
											LEFT JOIN SETUP_BRANCH_MASTER sbm             ON sbm.Branch_ID = mm.Property_ID
											LEFT JOIN SETUP_DEPARTMENT_MASTER sdm         ON sdm.Department_ID = mm.Requested_By_Department
		
											LEFT JOIN setup_warehouse_master  swm         ON swm.Warehouse_ID = mm.Store_ID
											LEFT JOIN SETUP_WAREHOUSE_DETAIL  swd         ON swd.Warehouse_ID = swm.Warehouse_ID
		
											WHERE 1=1
											AND im.Transaction_ID =  @Issue_Transaction_ID)
											--AND ISNULL(Is_Closed,0) <> 1)
		ORDER BY mm.Make_Date

   END

   BEGIN


    WITH GetTransactionlastSentTo as (SELECT DISTINCT Max(System_Activity_ID) AS System_Activity_ID , Transaction_ID    
													   FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR 
													WHERE 1=1
													AND Form_ID = 159
													 Group BY Transaction_ID)

				  ,SentTO as (Select Sent_To,aa.Transaction_ID 
							   FROM GetTransactionlastSentTo aa 
							INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR  psam ON aa.System_Activity_ID	= psam.System_Activity_ID  AND Sent_To = @login_User_ID)
			

			SELECT distinct mm.Issue_Request_ID
		,      mm.Transaction_ID
		,      sbm.Branch_Name
		,      sdm.Name
		,      mm.Make_ID
		,      mm.Make_Date
		,      sbm.Branch_ID
		,      swm.Warehouse_ID 
		,      swm.Warehouse_Name
		,      mm.Required_For_Type
		,	   mm.Meal_Period_ID
		,	   mm.Meal_Type_ID
		,      ISNULL(mm.Required_For_ID,ss.Department_ID) as Required_For_ID
		,      CASE WHEN mm.Required_For_Type = 'S' THEN ssm.Supplier_Name 
				WHEN mm.Required_For_Type = 'E' THEN sepm.First_Name + ' ' + sepm.Last_Name
				WHEN mm.Required_For_Type = 'D' THEN sdm.Name 
				WHEN mm.Required_For_Type = 'B' THEN sbm.Branch_Name
				END
				AS RequiredName
		--,      ISNULL(sepm.First_Name + ' ' + sepm.Last_Name,ss.name) as RequiredName
		,      1 as Checked
		FROM ISSUE_MASTER im
		INNER JOIN mrr_master mm                      ON mm.Transaction_ID = im.External_Ref_No1
		INNER JOIN mrr_detail md					   ON mm.issue_request_ID = md.issue_request_ID
		LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = mm.Required_For_ID and mm.Required_For_Type = 'E'
		LEFT JOIN SETUP_DEPARTMENT_MASTER ss           ON ss.Department_ID = mm.Required_For_ID and mm.Required_For_Type = 'D'
		LEFT JOIN setup_supplier_master ssm           ON ssm.Supplier_ID = mm.Required_For_ID and mm.Required_For_Type = 'S'
		LEFT JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL   ON PSL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
		LEFT JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL   ON HHL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
		LEFT JOIN SETUP_BRANCH_MASTER sbm             ON sbm.Branch_ID = mm.Property_ID
		LEFT JOIN SETUP_DEPARTMENT_MASTER sdm         ON sdm.Department_ID = mm.Requested_By_Department
		
		LEFT JOIN setup_warehouse_master  swm         ON swm.Warehouse_ID = mm.Store_ID
		LEFT JOIN SETUP_WAREHOUSE_DETAIL  swd         ON swd.Warehouse_ID = swm.Warehouse_ID
		
		WHERE 1=1
		AND im.Transaction_ID =  @Issue_Transaction_ID
		AND mm.Transaction_ID = @MRR_Transaction_ID
		AND ISNULL(Is_Closed,0) <> 1
		 
		UNION ALL

        SELECT DISTINCT 
			   mm.Issue_Request_ID
		,      mm.Transaction_ID
		,      sbm.Branch_Name
		,      sdm.Name
		,      mm.Make_ID
		,      mm.Make_Date
		,      sbm.Branch_ID
		,      swm.Warehouse_ID 
		,      swm.Warehouse_Name
		,      mm.Required_For_Type
		,	   mm.Meal_Period_ID
		,	   mm.Meal_Type_ID
		,      ISNULL(mm.Required_For_ID,ss.Department_ID) as Required_For_ID
		--,      ISNULL(sepm.First_Name + ' ' + sepm.Last_Name,ss.name) as RequiredName
		,      CASE WHEN mm.Required_For_Type = 'S' THEN ssm.Supplier_Name 
				WHEN mm.Required_For_Type = 'E' THEN sepm.First_Name + ' ' + sepm.Last_Name
				WHEN mm.Required_For_Type = 'D' THEN sdm.Name 
				WHEN mm.Required_For_Type = 'B' THEN sbm.Branch_Name
				END
				AS RequiredName
		,      0 as Checked

		FROM mrr_master mm
		INNER JOIN mrr_detail md					   ON mm.issue_request_ID = md.issue_request_ID
		LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = mm.Required_For_ID and mm.Required_For_Type = 'E'
		LEFT JOIN SETUP_DEPARTMENT_MASTER ss           ON ss.Department_ID = mm.Required_For_ID and mm.Required_For_Type = 'D'
		LEFT JOIN setup_supplier_master ssm           ON ssm.Supplier_ID = mm.Required_For_ID and mm.Required_For_Type = 'S'
		LEFT JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL   ON PSL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
		LEFT JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL   ON HHL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
		LEFT JOIN SETUP_BRANCH_MASTER sbm             ON sbm.Branch_ID = mm.Property_ID
		LEFT JOIN SETUP_DEPARTMENT_MASTER sdm         ON sdm.Department_ID = mm.Requested_By_Department
		INNER JOIN SentTO  psam				          ON psam.Transaction_ID = mm.issue_request_ID	AND psam.Sent_To = @login_User_ID
		LEFT JOIN setup_warehouse_master  swm         ON swm.Warehouse_ID = mm.Store_ID
		LEFT JOIN SETUP_WAREHOUSE_DETAIL  swd         ON swd.Warehouse_ID = swm.Warehouse_ID
		
		WHERE 1=1
		AND ISNULL(Is_Closed,0) <> 1
		AND mm.Transaction_ID = @MRR_Transaction_ID
		AND mm.Transaction_ID not in (SELECT distinct  mm.Transaction_ID
											FROM ISSUE_MASTER im
											INNER JOIN mrr_master mm                      ON mm.Transaction_ID = im.External_Ref_No1
											INNER JOIN mrr_detail md					   ON mm.issue_request_ID = md.issue_request_ID
											LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = mm.Required_For_ID and mm.Required_For_Type = 'E'
											LEFT JOIN SETUP_DEPARTMENT_MASTER ss           ON ss.Department_ID = mm.Required_For_ID and mm.Required_For_Type = 'D'
											LEFT JOIN setup_supplier_master ssm           ON ssm.Supplier_ID = mm.Required_For_ID and mm.Required_For_Type = 'S'
											LEFT JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL   ON PSL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
											LEFT JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL   ON HHL.Branch_ID = mm.Required_For_ID and mm.Required_For_Type = 'B'
											LEFT JOIN SETUP_BRANCH_MASTER sbm             ON sbm.Branch_ID = mm.Property_ID
											LEFT JOIN SETUP_DEPARTMENT_MASTER sdm         ON sdm.Department_ID = mm.Requested_By_Department
		
											LEFT JOIN setup_warehouse_master  swm         ON swm.Warehouse_ID = mm.Store_ID
											LEFT JOIN SETUP_WAREHOUSE_DETAIL  swd         ON swd.Warehouse_ID = swm.Warehouse_ID
		
											WHERE 1=1
											AND im.Transaction_ID =  @Issue_Transaction_ID
											AND ISNULL(Is_Closed,0) <> 1)
		ORDER BY mm.Make_Date


   END
   END --1