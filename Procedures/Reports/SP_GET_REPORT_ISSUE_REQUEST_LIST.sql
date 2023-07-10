IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_ISSUE_REQUEST_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_ISSUE_REQUEST_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_ISSUE_REQUEST_LIST]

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
,		@LastSentTo			NVARCHAR(25)
,		@ShowItems			BIT
,		@Closed				NVARCHAR(25)
,		@Pending_Action		NVARCHAR(25)
,		@Meal_Period		NVARCHAR(25)
,		@Status				NVARCHAR(3)
,		@Stock				NVARCHAR(5)
,		@ExpType			NVARCHAR(5)
,		@MajorGroupCategory	NVARCHAR(5)

WITH RECOMPILE

AS 
BEGIN

DECLARE @PageSize   int

SELECT 
	@PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = 330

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
													MRR.Issue_Request_ID 
											 ,		MRR.Transaction_ID
											 ,      sbm.Branch_Name
											 ,      MRR.Make_Date AS Prepared_Date
											 ,		MRR.Make_ID AS Prepared_By
											 ,		CASE WHEN MRR.Required_For_Type = 'D' THEN (SDM2.Name)
														 WHEN MRR.Required_For_Type = 'S' THEN (SSM.Supplier_Name)
														 WHEN MRR.Required_For_Type = 'E'  THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name)
														 WHEN MRR.Required_For_Type = 'B'  THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
													END AS [Required_For]
											 ,		MPM.Meal_Period Segment
											 ,		MP.Meal_Type Meal_Type
											 ,		SDM.Department_ID
											 ,		SDM.Name AS Department
											 ,		SWM.Warehouse_ID
											 ,		SWM.Warehouse_Name AS Store
											 ,		SCMM.Category_Name AS MajorGroup
											 ,		SCM.Category_Name AS Category
											 ,		AMRR.Reason_Name AS [Pending Action]
											 ,      INV.Item_ID
											 ,      INV.Name AS Item
											 ,      CONVERT(DECIMAL(18,2), MRRD.Quantity) AS Req_Qty
											 ,      INV.Measurement_Type AS UoM
											 ,		MRRD.Modified_By [Last Modified By]
											 ,		MRRD.Modified_Date [Last Modified Date]
											 ,		ISNULL(MRRD.Justification,'') AS [Reason/Justification]
											 ,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
											 ,      (SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
											 ,      CASE WHEN MRR.Is_LastApproval = 1 THEN 'Yes' ELSE 'No' ENd as Last_Aproved
											 ,      CASE WHEN MRR.IsActive =  1 THEN 'Active' Else 'Cancelled' End as Status_Name
											 ,		CASE WHEN MRR.Is_Closed = 1 THEN 'Yes' ELSE 'No' ENd as Closed
											 ,		CASE WHEN inv.Is_Store_Item = 1 THEN 'Stock' ELSE 'Non-Stock' END AS Stock
											 ,		SETT.Expenditure_Type_Name
											 ,		CONVERT(DECIMAL(18,2), MRRD.Unit_Price) AS Unit_Price
											 ,		CONVERT(DECIMAL(18,2), (MRRD.Unit_Price * MRRD.Quantity)) AS Total_Price
											 ,		IM.Transaction_ID AS Issue_Note_ID
											 ,		PSAM.System_Activity_ID
											 ,		MRR.Material_Required_Date AS Required_Date
					 
													FROM mrr_master MRR (NOLOCK)
													LEFT JOIN mrr_detail MRRD	(NOLOCK)												ON			MRRD.Issue_Request_ID			=			MRR.Issue_Request_ID
													LEFT JOIN ISSUE_MASTER IM		(NOLOCK)											ON			IM.External_Ref_No1				=			MRR.Transaction_ID AND IM.Is_Active = 1 AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
													INNER JOIN SETUP_BRANCH_MASTER SBM	(NOLOCK)										ON			SBM.Branch_ID					=			MRR.Property_ID
													INNER JOIN setup_warehouse_master SWM	(NOLOCK)									ON			SWM.Warehouse_ID				=			MRR.Store_ID
													LEFT OUTER JOIN INVENTORY_setup_item_master INV		(NOLOCK)						ON			INV.item_id						=			MRRD.item_id
													LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT		(NOLOCK)							ON			SETT.Expenditure_Type_ID		=			inv.Expenditure_Type_ID
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM	(NOLOCK)							ON			MRR.Make_ID						=			SEPM.User_ID
													INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2		(NOLOCK)						ON			SECM2.Employee_ID				=			SEPM.Employee_ID  
													LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2	(NOLOCK)					ON			SEPM2.Employee_ID				=			MRR.Required_For_ID AND MRR.Required_For_Type = 'E'
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM2 (NOLOCK)								ON			SDM2.Department_ID				=			MRR.Required_For_ID AND MRR.Required_For_Type = 'D'
													LEFT OUTER JOIN setup_supplier_master SSM		(NOLOCK)							ON			SSM.Supplier_ID					=			MRR.Required_For_ID AND MRR.Required_For_Type = 'S'
													LEFT OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL	(NOLOCK)						ON			PSL.Branch_ID					=			MRR.Required_For_ID AND MRR.Required_For_Type = 'B'
													LEFT OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL (NOLOCK)							ON			HHL.Branch_ID					=			MRR.Required_For_ID AND MRR.Required_For_Type = 'B'
													LEFT OUTER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM		(NOLOCK)					ON			SECM.Employee_ID				=			SEPM2.Employee_ID
													LEFT OUTER JOIN Meal_Period_Master MPM	(NOLOCK)									ON			MPM.Meal_Period_ID				=			MRR.Meal_Period_ID
													LEFT OUTER JOIN Meal_Type MP	(NOLOCK)											ON			MP.Meal_Type_ID					=			MRR.Meal_Type_ID 													
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM		(NOLOCK)							ON			SDM.Department_ID				=			SECM2.Department_Id
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR PSAM		(NOLOCK)				ON			PSAM.Transaction_ID				=			MRR.Issue_Request_ID AND Form_ID = 159
													LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR (NOLOCK)			ON			PSAM.Reason_ID					=			AMRR.Reason_ID 
													INNER JOIN SETUP_CATEGORY_MASTER SCM				(NOLOCK)						ON			SCM.Category_ID					=			INV.Category_ID
													INNER JOIN SETUP_CATEGORY_MASTER SCMM			(NOLOCK)							ON			SCMM.Category_ID				=			SCM.Root_Category_ID
													WHERE 1=1
                        							
													AND (MRR.Property_ID = @Property_ID OR @Property_ID = '-1')
													AND (MRR.Transaction_ID LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1')
													AND (CONVERT(date,MRR.Make_Date) BETWEEN CONVERT(date,@From_Date) AND CONVERT(date,@To_Date))
													AND (MRR.Required_For_ID = @Request_By_Depart OR @Request_By_Depart = '-1')
													AND (PSAM.Sent_To = @LastSentTo OR @LastSentTo = '' OR @LastSentTo IS NULL)
													AND ((MRR.Required_For_ID = CASE 
																					 WHEN @Required_For = 'D' THEN (SDM2.Department_ID)
																					 WHEN @Required_For = 'E' THEN (SEPM2.Employee_ID)
																					 WHEN @Required_For = 'S' THEN (SSM.Supplier_ID)
																					 WHEN @Required_For = 'B' THEN (ISNULL(PSL.Branch_ID,HHL.Branch_ID)) END) OR @Required_For = '-1')
													AND (MRR.Store_ID = @Store OR @Store = '-1')
													AND (MRRD.Item_ID = @Item OR @Item = '-1')
													AND (CONVERT(NVARCHAR, MRR.Is_LastApproval) = @LastApproved OR @LastApproved = '-1')													
													AND (ISNULL(CONVERT(NVARCHAR, MRR.Is_Closed), 0) = @Closed OR @Closed = '-1')
													AND (AMRR.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
													AND (MPM.Meal_Period_ID = @Meal_Period OR @Meal_Period = '-1')
													AND (MRR.IsActive = @Status OR @Status = '-1')
													AND (CONVERT(NVARCHAR, ISNULL(inv.Is_Store_Item, 0)) = @Stock OR @Stock = '-1')
													AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')
													AND (SCMM.Category_ID = @MajorGroupCategory OR @MajorGroupCategory = '-1'))

										,	IR AS (		
														SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR so (NOLOCK)
														INNER JOIN mrr_master d (NOLOCK) ON so.Transaction_ID = d.Issue_Request_ID 
														AND Form_ID = 159 
														AND (d.Property_ID = @Property_ID OR @Property_ID = '-1')
														AND (d.Transaction_ID LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1')
														AND (CONVERT(date,d.Make_Date) BETWEEN CONVERT(date,@From_Date) AND CONVERT(date,@To_Date))
														AND (d.Required_For_ID = @Request_By_Depart OR @Request_By_Depart = '-1')
														AND (d.Store_ID = @Store OR @Store = '-1')
														AND (CONVERT(NVARCHAR, d.Is_LastApproval) = @LastApproved OR @LastApproved = '-1')													
														AND (ISNULL(CONVERT(NVARCHAR, d.Is_Closed), 0) = @Closed OR @Closed = '-1')
														AND (d.IsActive = @Status OR @Status = '-1')

														GROUP BY Issue_Request_ID
													)

													
										--,	GetData as(
										--					select COUNT(*) AS Count
										--				,(	SELECT CONVERT(VARCHAR(MAX), @PageSize)) AS PageSize 
														
										--					FROM data dt 
										--					INNER JOIN	IR d ON dt.System_Activity_ID = d.System_Activity_ID
														
										--				)   
														
												SELECT * FROM 
												DATA dd 
												--CROSS JOIN GetData 
												INNER JOIN IR d ON dd.System_Activity_ID = d.System_Activity_ID OPTION (RECOMPILE);
												--ORDER BY dd.Transaction_ID, dd.item OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY 
						END
						ELSE
						BEGIN
							;WITH DATA AS(
													SELECT DISTINCT 
													MRR.Issue_Request_ID 
											 ,		MRR.Transaction_ID
											 ,      sbm.Branch_Name
											 ,      MRR.Make_Date AS Prepared_Date
											 ,		MRR.Make_ID AS Prepared_By
											 ,		CASE WHEN MRR.Required_For_Type = 'D' THEN (SDM2.Name)
														 WHEN MRR.Required_For_Type = 'S' THEN (SSM.Supplier_Name)
														 WHEN MRR.Required_For_Type = 'E'  THEN (SEPM2.First_Name + ' ' + SEPM2.Last_Name) 
														 WHEN MRR.Required_For_Type = 'B'  THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
													END AS [Required_For]
											 ,		MPM.Meal_Period Segment
											 ,		MP.Meal_Type Meal_Type
											 ,		SDM.Department_ID
											 ,		SDM.Name AS Department
											 ,		SWM.Warehouse_ID
											 ,		SWM.Warehouse_Name AS Store
											 ,		'' AS MajorGroup
											 ,		'' AS Category
											 ,		AMRR.Reason_Name AS [Pending Action]
											 ,      '' AS Item_ID
											 ,      '' AS Item
											 ,      CONVERT(DECIMAL(18,2), 0) AS Req_Qty
											 ,      '' AS UoM
											 ,		'' [Last Modified By]
											 ,		'' [Last Modified Date]
											 ,		'' AS [Reason/Justification]
											 ,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
											 ,      (SELECT CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
											 ,      CASE WHEN MRR.Is_LastApproval = 1 THEN 'Yes' ELSE 'No' ENd as Last_Aproved
											 ,      CASE WHEN MRR.IsActive =  1 THEN 'Active' Else 'Cancelled' End as Status_Name
											 ,		CASE WHEN MRR.Is_Closed = 1 THEN 'Yes' ELSE 'No' ENd as Closed
											 ,		'' AS Stock
											 ,		'' Expenditure_Type_Name
											 ,		CONVERT(DECIMAL(18,2), 0) AS Unit_Price
											 ,		CONVERT(DECIMAL(18,2), 0) AS Total_Price
											 ,		IM.Transaction_ID AS Issue_Note_ID
											 ,		PSAM.System_Activity_ID
											 ,		MRR.Material_Required_Date AS Required_Date
													FROM mrr_master MRR
													
													LEFT JOIN ISSUE_MASTER IM	(NOLOCK)										ON IM.External_Ref_No1 = MRR.Transaction_ID AND IM.Is_Active = 1 AND (IM.Checked_By <> '' OR IM.Checked_By IS NOT NULL)
													INNER JOIN SETUP_BRANCH_MASTER SBM	(NOLOCK)								ON SBM.Branch_ID = MRR.Property_ID
													INNER JOIN setup_warehouse_master SWM	(NOLOCK)							ON SWM.Warehouse_ID = MRR.Store_ID																									
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM	(NOLOCK)					ON MRR.Make_ID = SEPM.User_ID
													INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2	(NOLOCK)					ON SECM2.Employee_ID = SEPM.Employee_ID
													LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 (NOLOCK)				ON SEPM2.Employee_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'E'
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM2	(NOLOCK)					ON SDM2.Department_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'D'
													LEFT OUTER JOIN setup_supplier_master SSM	(NOLOCK)						ON SSM.Supplier_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'S'
													LEFT OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL (NOLOCK)					ON PSL.Branch_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'B'
													LEFT OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL	(NOLOCK)				ON HHL.Branch_ID = MRR.Required_For_ID AND MRR.Required_For_Type = 'B'
													LEFT OUTER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM	(NOLOCK)				ON SECM.Employee_ID = SEPM2.Employee_ID
													LEFT OUTER JOIN Meal_Period_Master MPM				(NOLOCK)				ON MPM.Meal_Period_ID = MRR.Meal_Period_ID
													LEFT OUTER JOIN Meal_Type MP						(NOLOCK)				ON MP.Meal_Type_ID = MRR.Meal_Type_ID 
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM			(NOLOCK)				ON SDM.Department_ID = SECM2.Department_Id
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR PSAM (NOLOCK)			ON PSAM.Transaction_ID = MRR.Issue_Request_ID AND Form_ID = 159
													LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR (NOLOCK) ON PSAM.Reason_ID = AMRR.Reason_ID													
													WHERE 1=1
                        				
													AND (MRR.Property_ID = @Property_ID OR @Property_ID = '-1')
													AND (MRR.Transaction_ID LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1')
													AND (CONVERT(date,MRR.Make_Date) BETWEEN CONVERT(date,@From_Date) AND CONVERT(date,@To_Date))
													AND (MRR.Required_For_ID = @Request_By_Depart OR @Request_By_Depart = '-1')
													AND (PSAM.Sent_To = @LastSentTo OR @LastSentTo = '' OR @LastSentTo IS NULL)
													AND ((MRR.Required_For_ID = CASE 
																					 WHEN @Required_For = 'D' THEN (SDM2.Department_ID)
																					 WHEN @Required_For = 'E' THEN (SEPM2.Employee_ID)
																					 WHEN @Required_For = 'S' THEN (SSM.Supplier_ID)
																					 WHEN @Required_For = 'B' THEN (ISNULL(PSL.Branch_ID,HHL.Branch_ID)) END) OR @Required_For = '-1')
													AND (MRR.Store_ID = @Store OR @Store = '-1')
													AND (CONVERT(NVARCHAR, MRR.Is_LastApproval) = @LastApproved OR @LastApproved = '-1')													
													AND (ISNULL(CONVERT(NVARCHAR, MRR.Is_Closed), 0) = @Closed OR @Closed = '-1')
													AND (AMRR.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
													AND (MPM.Meal_Period_ID = @Meal_Period OR @Meal_Period = '-1')
													AND (MRR.IsActive = @Status OR @Status = '-1')													)

										,	IR AS (		
														SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR so (NOLOCK)
														INNER JOIN mrr_master d (NOLOCK) ON so.Transaction_ID = d.Issue_Request_ID 
														AND Form_ID = 159 
														AND (d.Property_ID = @Property_ID OR @Property_ID = '-1')
														AND (d.Transaction_ID LIKE '%' + @Issue_Request_ID + '%' OR @Issue_Request_ID = '-1')
														AND (CONVERT(date,d.Make_Date) BETWEEN CONVERT(date,@From_Date) AND CONVERT(date,@To_Date))
														AND (d.Required_For_ID = @Request_By_Depart OR @Request_By_Depart = '-1')
														AND (d.Store_ID = @Store OR @Store = '-1')
														AND (CONVERT(NVARCHAR, d.Is_LastApproval) = @LastApproved OR @LastApproved = '-1')													
														AND (ISNULL(CONVERT(NVARCHAR, d.Is_Closed), 0) = @Closed OR @Closed = '-1')
														AND (d.IsActive = @Status OR @Status = '-1')
														GROUP BY Issue_Request_ID
												
												  )

													
										--,	GetData AS(
										--					SELECT COUNT(*) AS Count
										--				,(	SELECT CONVERT(VARCHAR(MAX), @PageSize)) AS PageSize 
														
										--					FROM data dt 
										--					INNER JOIN	IR d ON dt.System_Activity_ID = d.System_Activity_ID
														
										--				)   
														
														SELECT * 
														FROM DATA dd 
														--CROSS JOIN GetData 
														INNER JOIN IR d ON dd.System_Activity_ID = d.System_Activity_ID OPTION (RECOMPILE);
														--ORDER BY dd.Transaction_ID OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);
						END

					
END