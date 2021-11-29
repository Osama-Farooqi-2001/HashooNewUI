IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_ISSUE_REQUEST_LIST_EXCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_ISSUE_REQUEST_LIST_EXCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_ISSUE_REQUEST_LIST_EXCEL]

		@Property_ID		NVARCHAR(25)
,		@Issue_Request_ID   NVARCHAR(25)
,		@Request_By_Depart	NVARCHAR(25)
,		@Required_For		NVARCHAR(25)
,		@Store				NVARCHAR(25)
,		@Item				NVARCHAR(25)
,		@Category_ID		NVARCHAR(25)
,		@LastApproved		NVARCHAR(25)
,		@From_Date			DATETIME = NULL
,		@To_Date			DATETIME = NULL
,		@ShowItems			BIT
,		@LastSentTo			NVARCHAR(25)
,		@Closed				NVARCHAR(25)
,		@Pending_Action		NVARCHAR(25)
,		@Meal_Period		NVARCHAR(25)
,		@Status				NVARCHAR(3)
,		@Stock				NVARCHAR(5)
,		@ExpType			NVARCHAR(5)
,		@MajorGroupCategory	NVARCHAR(5)

AS 
BEGIN

					IF @From_Date IS NULL OR @From_Date = ''
					BEGIN
						SELECT @From_Date = '1/1/1990'
					END

					IF @To_Date IS NULL OR @To_Date =''
					BEGIN
						SELECT @To_Date = '1/1/2999'
					END
					 
					IF @ShowItems = 1
						BEGIN
							 ;WITH DATA AS(
													SELECT  
					 								MRR.Transaction_ID AS [IR ID]
											 ,		IM.Transaction_ID AS [Issue Note ID]
											 ,      sbm.Branch_Name AS Property
											 ,		CASE WHEN MRR.Required_For_Type = 'D' THEN (SDM2.Name)
														 WHEN MRR.Required_For_Type = 'S' THEN (SSM.Supplier_Name)
														 WHEN MRR.Required_For_Type = 'E'  THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) 
														 WHEN MRR.Required_For_Type = 'B'  THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
													END AS [Required For]
													,      FORMAT(MRR.Material_Required_Date, 'dd/MM/yyyy') AS [Required Date]
											 ,		MPM.Meal_Period Segment
											 ,		MP.Meal_Type [Sub Segment]
											 ,		SCMM.Category_Name AS [Major Group]
											 ,		dbo.GET_ROOT_CATEGORY_ISSUE_REQUEST_REPORT(INV.Category_ID) AS [Item Group]
											 ,      INV.Item_ID AS [Article ID]
											 ,      INV.Name AS [Item / Article Name]
											 ,      CAST(MRRD.Quantity AS DECIMAL(18,2)) AS [Quantity]
											 ,      INV.Measurement_Type AS [UoM]
											 ,		MRRD.Unit_Price AS [Unit Price]
											 ,		(MRRD.Unit_Price * MRRD.Quantity) AS [Total Price]
											 ,		SWM.Warehouse_Name AS [Store]
											 
											 ,		MRR.Make_ID AS [Prepared By]
											 ,      FORMAT(MRR.Make_Date, 'dd/MM/yyyy') AS [Prepared Date]
											 ,      (SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Sent To]
											 ,		AMRR.Reason_Name AS [Pending Action]
											 ,      CASE WHEN MRR.Is_LastApproval = 1 THEN 'Yes' ELSE 'No' ENd as [Last Aproved]
											 ,		CASE WHEN MRR.Is_Closed = 1 THEN 'Yes' ELSE 'No' ENd as [Closed]
											 ,      CASE WHEN MRR.IsActive =  1 THEN 'Active' Else 'Cancelled' End as [Status]
											 ,		PSAM.System_Activity_ID
					 
													FROM mrr_master MRR
													LEFT JOIN mrr_detail MRRD								ON MRRD.Issue_Request_ID = MRR.Issue_Request_ID
													LEFT JOIN ISSUE_MASTER IM								ON IM.External_Ref_No1 = MRR.Transaction_ID AND IM.Is_Active = 1 AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
													INNER JOIN SETUP_BRANCH_MASTER SBM						ON SBM.Branch_ID = MRR.Property_ID
													INNER JOIN setup_warehouse_master SWM					ON SWM.Warehouse_ID = MRR.Store_ID
													LEFT OUTER JOIN INVENTORY_setup_item_master INV			ON INV.item_id= MRRD.item_id
													LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT				ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM			ON MRR.Make_ID = SEPM.User_ID
													INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2			ON SECM2.Employee_ID = SEPM.Employee_ID 
													LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2	ON SEPM2.Employee_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'E'
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM2			ON SDM2.Department_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'D'
													LEFT OUTER JOIN setup_supplier_master SSM				ON SSM.Supplier_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'S'
													LEFT OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL		ON PSL.Branch_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'B'
													LEFT OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL		ON HHL.Branch_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'B'
													LEFT OUTER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM		ON SECM.Employee_ID = SEPM2.Employee_ID
													LEFT OUTER JOIN Meal_Period_Master MPM					ON MPM.Meal_Period_ID = MRR.Meal_Period_ID
													LEFT OUTER JOIN Meal_Type MP							ON MP.Meal_Type_ID = MRR.Meal_Type_ID 
													--LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR PSAM	ON PSAM.Transaction_ID = MRR.Issue_Request_ID AND Form_ID = 159
													LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
													INNER JOIN SETUP_CATEGORY_MASTER SCM					ON SCM.Category_ID = INV.Category_ID
													INNER JOIN SETUP_CATEGORY_MASTER SCMM					ON SCMM.Category_ID = SCM.Root_Category_ID
													WHERE 1=1
						
													AND (MRR.Property_ID = @Property_ID OR @Property_ID = '-1')
													AND (MRR.Transaction_ID LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1')
													AND (PSAM.Sent_To = @LastSentTo OR @LastSentTo = '' OR @LastSentTo IS NULL)
													AND (CONVERT(DATE, MRR.Make_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
													AND (MRR.Required_For_ID = @Request_By_Depart OR @Request_By_Depart = '-1')
													AND ((MRR.Required_For_ID = CASE WHEN @Required_For = 'D' THEN (SDM2.Department_ID)
																					 WHEN @Required_For = 'S' THEN (SSM.Supplier_ID)
																					 WHEN @Required_For = 'B' THEN (ISNULL(PSL.Branch_ID,HHL.Branch_ID))
																					 WHEN @Required_For = 'E'  THEN (SEPM2.Employee_ID) END) OR @Required_For = '-1')
													AND (MRR.Store_ID = @Store OR @Store = '-1')
													AND (MRRD.Item_ID = @Item OR @Item = '-1')
													AND (CAST(MRR.Is_LastApproval AS NVARCHAR) = @LastApproved OR @LastApproved = '-1')
													AND (MRRD.Item_ID IN (SELECT ITEM_ID FROM INVENTORY_setup_item_master WHERE CATEGORY_ID IN (SELECT CATEGORY_ID FROM dbo.GET_ITEM_CATEGORY_ALL(CAST(@Category_ID AS BIGINT)))) OR @Category_ID = '-1')
													AND (ISNULL(CAST(MRR.Is_Closed AS NVARCHAR), 0) = @Closed OR @Closed = '-1')
													AND (AMRR.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
													AND (MPM.Meal_Period_ID = @Meal_Period OR @Meal_Period = '-1')
													AND (MRR.IsActive = @Status OR @Status = '-1')
													AND (CAST(ISNULL(inv.Is_Store_Item, 0) AS NVARCHAR) = @Stock OR @Stock = '-1')
													AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')
													AND (SCMM.Category_ID = @MajorGroupCategory OR @MajorGroupCategory = '-1'))

										,	IR AS (		SELECT Max(so.System_Activity_ID) AS System_Activity_ID
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR so 
														INNER JOIN mrr_master d
														ON so.Transaction_ID = d.Issue_Request_ID 
														AND Form_ID = 159 
														GROUP BY Issue_Request_ID)

													SELECT * FROM DATA dd
													INNER JOIN IR d ON dd.System_Activity_ID = d.System_Activity_ID
													ORDER BY [IR ID], [Item / Article Name]
						END
						ELSE
						BEGIN
							 ;WITH DATA AS(
											SELECT DISTINCT 
					 								MRR.Transaction_ID AS [IR ID]
											 ,		IM.Transaction_ID AS [Issue Note ID]
											 ,      sbm.Branch_Name AS Property
											 ,		CASE WHEN MRR.Required_For_Type = 'D' THEN (SDM2.Name)
														 WHEN MRR.Required_For_Type = 'S' THEN (SSM.Supplier_Name)
														 WHEN MRR.Required_For_Type = 'E'  THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) 
														 WHEN MRR.Required_For_Type = 'B'  THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
													END AS [Required For]
													,      FORMAT(MRR.Material_Required_Date, 'dd/MM/yyyy') AS [Required Date]
											 ,		MPM.Meal_Period Segment
											 ,		MP.Meal_Type [Sub Segment]
											 ,		'' AS [Major Group]
											 ,		'' AS [Item Group]
											 ,      '' AS [Article ID]
											 ,      '' AS [Item / Article Name]
											 ,      CAST(0 AS DECIMAL(18,2)) AS [Quantity]
											 ,      '' AS [UoM]
											 ,		CAST(0 AS DECIMAL(18,2)) AS [Unit Price]
											 ,		CAST(0 AS DECIMAL(18,2)) AS [Total Price]
											 ,		SWM.Warehouse_Name AS [Store]
											 
											 ,		MRR.Make_ID AS [Prepared By]
											 ,      FORMAT(MRR.Make_Date, 'dd/MM/yyyy') AS [Prepared Date]
											 ,      (SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Sent To]
											 ,		AMRR.Reason_Name AS [Pending Action]
											 ,      CASE WHEN MRR.Is_LastApproval = 1 THEN 'Yes' ELSE 'No' ENd as [Last Aproved]
											 ,		CASE WHEN MRR.Is_Closed = 1 THEN 'Yes' ELSE 'No' ENd as [Closed]
											 ,      CASE WHEN MRR.IsActive =  1 THEN 'Active' Else 'Cancelled' End as [Status]
											 ,		PSAM.System_Activity_ID

													FROM mrr_master MRR
													
													LEFT JOIN ISSUE_MASTER IM								ON IM.External_Ref_No1 = MRR.Transaction_ID AND IM.Is_Active = 1 AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
													INNER JOIN SETUP_BRANCH_MASTER SBM						ON SBM.Branch_ID = MRR.Property_ID
													INNER JOIN setup_warehouse_master SWM					ON SWM.Warehouse_ID = MRR.Store_ID													
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM			ON MRR.Make_ID = SEPM.User_ID
													INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2			ON SECM2.Employee_ID = SEPM.Employee_ID  
													LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2	ON SEPM2.Employee_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'E'
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM2			ON SDM2.Department_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'D'
													LEFT OUTER JOIN setup_supplier_master SSM				ON SSM.Supplier_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'S'
													LEFT OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL		ON PSL.Branch_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'B'
													LEFT OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL		ON HHL.Branch_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'B'
													LEFT OUTER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM		ON SECM.Employee_ID = SEPM2.Employee_ID
													LEFT OUTER JOIN Meal_Period_Master MPM					ON MPM.Meal_Period_ID = MRR.Meal_Period_ID
													LEFT OUTER JOIN Meal_Type MP							ON MP.Meal_Type_ID = MRR.Meal_Type_ID 
													--LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR PSAM	ON PSAM.Transaction_ID = MRR.Issue_Request_ID AND Form_ID = 159
													LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
													WHERE 1=1
                        						
													AND (MRR.Property_ID = @Property_ID OR @Property_ID = '-1')
													AND (MRR.Transaction_ID LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1')
													AND (PSAM.Sent_To = @LastSentTo OR @LastSentTo = '' OR @LastSentTo IS NULL)
													AND (CONVERT(DATE, MRR.Make_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
													AND (MRR.Required_For_ID = @Request_By_Depart OR @Request_By_Depart = '-1')
													AND ((MRR.Required_For_ID = CASE WHEN @Required_For = 'D' THEN (SDM2.Department_ID)
																					 WHEN @Required_For = 'S' THEN (SSM.Supplier_ID)
																					 WHEN @Required_For = 'B' THEN (ISNULL(PSL.Branch_ID,HHL.Branch_ID))
																					 WHEN @Required_For = 'E'  THEN (SEPM2.Employee_ID) END) OR @Required_For = '-1')
													AND (MRR.Store_ID = @Store OR @Store = '-1')													
													AND (CAST(MRR.Is_LastApproval AS NVARCHAR) = @LastApproved OR @LastApproved = '-1')													
													AND (ISNULL(CAST(MRR.Is_Closed AS NVARCHAR), 0) = @Closed OR @Closed = '-1')
													AND (AMRR.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
													AND (MPM.Meal_Period_ID = @Meal_Period OR @Meal_Period = '-1')
													AND (MRR.IsActive = @Status OR @Status = '-1'))

										,	IR AS (		SELECT Max(so.System_Activity_ID) AS System_Activity_ID
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR so 
														INNER JOIN mrr_master d
														ON so.Transaction_ID = d.Issue_Request_ID 
														AND Form_ID = 159 
														GROUP BY Issue_Request_ID)

													SELECT * FROM DATA dd
													INNER JOIN IR d ON dd.System_Activity_ID = d.System_Activity_ID
													ORDER BY [IR ID]
						END

					
END