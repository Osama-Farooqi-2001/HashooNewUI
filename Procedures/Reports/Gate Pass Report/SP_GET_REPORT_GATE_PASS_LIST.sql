IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_GATE_PASS_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_GATE_PASS_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_GATE_PASS_LIST]

		@Property_ID			BIGINT
,		@Form_ID				INT
,		@Transaction_ID			NVARCHAR(25)
,		@Department_ID			INT
,		@Issue_Type				VARCHAR(2)
,		@Issue_To				NVARCHAR(15)
,		@Item					NVARCHAR(25)
,		@From_Date				DATETIME = NULL
,		@To_Date				DATETIME = NULL
,		@startRowIndex			INT
,		@Show_Articles			INT
,		@Closed					VARCHAR(2)
,		@Reason					VARCHAR(2)
,		@Status					VARCHAR(2)
,		@Is_Returnable			VARCHAR(2) 
,		@Pending_Action			NVARCHAR(25)
,		@LastApproved			VARCHAR(2)
,		@ExpectedReturnDate		DATETIME = NULL
,		@ExpectedReturnToDate	DATETIME = NULL

AS 
BEGIN

DECLARE @PageSize INT

SELECT 
	@PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = @Form_ID

					IF @From_Date IS NULL OR @From_Date = ''
					BEGIN
						SELECT @From_Date = '1/1/1990'
					END

					IF @To_Date IS NULL OR @To_Date =''
					BEGIN
						SELECT @To_Date = '1/1/2999'
					END

					IF @ExpectedReturnDate IS NULL OR @ExpectedReturnDate = ''
					BEGIN
						SELECT @ExpectedReturnDate = '1/1/1990'
					END

					IF @ExpectedReturnToDate IS NULL OR @ExpectedReturnToDate = ''
					BEGIN
						SELECT @ExpectedReturnToDate = '1/1/2999'
					END

					IF @Show_Articles = 1
						BEGIN
							;WITH DATA AS(
													SELECT DISTINCT 
													GPM.Gatepass_ID 
											 ,		GPM.Transaction_ID
											 ,      SBM.Branch_Name
											 ,      GPM.Gatepass_Date AS Prepared_Date
											 ,		CASE WHEN GPM.Is_Returnable = 1 THEN 'Returnable' ELSE 'Non-Returnable' END AS Is_Returnable
											 ,		SEPM.First_Name + ' ' + SEPM.Middle_Name + ' ' + SEPM.Last_Name AS Prepared_By
											 ,		CASE 
														 WHEN GPM.Issue_Type = 'S'	THEN	(SSM.Supplier_Name)														 
														 WHEN GPM.Issue_Type = 'B'  THEN	(PSL.Branch_Name)
														 WHEN GPM.Issue_Type = 'O'  THEN	(sgodm.Gatepass_Other_Detail)
													END AS [Required_For]
											 ,		SDM.Name AS Department
											 ,		CASE WHEN GPM.Issue_Type = 'O' THEN 'Other' WHEN GPM.Issue_Type = 'B' THEN 'Property' ELSE 'Supplier' END AS Issue_Type
											 ,		GPRM.Gatepass_Reason AS Reason
											 ,      ISNULL(INV.Item_ID,GPA.SubArticleId) AS Item_ID
											 ,      ISNULL(INV.Name,GPA.SubArticleName) AS Item
											 ,		ISNULL(GPID.Description,'') AS Description
											 ,      CONVERT(DECIMAL(18,2),GPID.Quantity) AS GatePass_Qty
											 ,		CONVERT(DECIMAL(18,2),ISNULL(GPIDH.Quantity,0.00)) AS CheckOutQuantity
											 ,      CASE WHEN GPM.Is_Returnable = 1 THEN CONVERT(DECIMAL(18,2),ISNULL(GPID.Pre_Receive_Quantity,0.00)) ELSE 0.00 END AS ReceivedQuantity
											 ,      CASE WHEN GPM.Is_Returnable = 1 THEN CONVERT(DECIMAL(18,2),ISNULL(GPID.ReceivedQuantity,0.00)) ELSE 0.00 END AS ReceiveQuantity													 
											 ,		CASE WHEN GPM.Is_Returnable = 1 THEN CONVERT(DECIMAL(18,2), GPID.Quantity) - CONVERT(DECIMAL(18,2),ISNULL(GPID.Pre_Receive_Quantity,0)) ELSE 0.00 END AS BalanceQuantity
											 ,      ISNULL(INV.Measurement_Type,GPA.SubUoM) AS UoM
											 ,		STUFF((SELECT ',' +  SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM  WHERE SEPM.Employee_ID in 
																(SELECT Sent_To 
																FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER so 
																INNER JOIN Gatepass_Master d ON so.Transaction_ID = d.Gatepass_ID AND  so.Transaction_ID=GPM.Gatepass_ID
																AND Form_ID = 322 
																AND ActivityType_ID = (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 ORDER BY System_Activity_ID DESC)
																AND System_Activity_ID > ISNULL((select top 1 System_Activity_ID from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 and ActivityType_ID <> (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322	ORDER BY System_Activity_ID DESC) ORDER BY System_Activity_ID DESC),0))
																			FOR XML PATH('')), 1, 1, '') Sent_To_UserName
											 --,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
											 --,      (SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
											 ,		STUFF((SELECT ',' +  SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,'') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM  WHERE SEPM.Employee_ID in 
																(SELECT Sent_To 
																FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER so 
																INNER JOIN Gatepass_Master d ON so.Transaction_ID = d.Gatepass_ID AND  so.Transaction_ID=GPM.Gatepass_ID
																AND Form_ID = 322 
																AND ActivityType_ID = (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 ORDER BY System_Activity_ID DESC)
																AND System_Activity_ID > ISNULL((select top 1 System_Activity_ID from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 and ActivityType_ID <> (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322	ORDER BY System_Activity_ID DESC) ORDER BY System_Activity_ID DESC),0))
																			FOR XML PATH('')), 1, 1, '') Sent_To
											 ,      CASE WHEN GPM.Is_Active =  1 THEN 'Active' Else 'Cancelled' End as Status_Name
											 ,		CASE WHEN GPM.Is_Closed = 1 THEN 'Yes' ELSE 'No' ENd as Closed
											 ,		CASE WHEN GPM.Last_Approved = 1 THEN 'Yes' ELSE 'No' ENd as Last_Approved
											 ,		AMRR.Reason_Name
											 ,		PSAM.System_Activity_ID
					                         ,      GPM.Actual_Return_Date
											 ,      GPM.Expected_Return_Date
											 ,		GPM.Gatepass_Instructions
													FROM Gatepass_Master GPM
													LEFT JOIN Gatepass_Item_Detail GPID									ON		GPID.Gatepass_ID		= GPM.Gatepass_ID													
													LEFT JOIN SETUP_BRANCH_MASTER SBM									ON		SBM.Branch_ID			= GPM.Property_ID													
													LEFT OUTER JOIN INVENTORY_setup_item_master INV						ON		INV.Item_ID				= GPID.Item_ID													
													LEFT JOIN GatePassArticles GPA										ON		GPA.SubArticleId		= GPID.Item_ID
													LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM						ON		GPM.Created_By_ID		= SEPM.Employee_ID
													LEFT OUTER JOIN setup_supplier_master SSM							ON		SSM.Supplier_ID			= GPM.Issue_To_ID AND GPM.Issue_Type = 'S'
													LEFT OUTER JOIN dbo.SETUP_BRANCH_MASTER PSL							ON		PSL.Branch_ID			= GPM.Issue_To_ID AND GPM.Issue_Type = 'B'
													LEFT OUTER JOIN Gatepass_Item_Detail_History GPIDH					ON		GPIDH.Gatepass_ID		= GPM.Gatepass_ID AND GPIDH.Item_ID = GPID.Item_ID AND GPIDH.IsCheckOutUpdate = 1
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM							ON		SDM.Department_ID		= GPM.Department_ID
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM				ON		PSAM.Transaction_ID		= GPM.Gatepass_ID AND Form_ID = 322
													LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
													LEFT JOIN Setup_Gatepass_Reason_Master GPRM							ON		GPM.Gatepass_Reason_ID			= GPRM.Gatepass_Reason_ID 
													LEFT OUTER JOIN SETUP_GATEPASS_OTHER_DETAIL_MASTER  sgodm			ON		sgodm.Gatepass_Other_Detail_ID=GPM.Issue_To_ID AND GPM.Issue_Type = 'O'
													
													WHERE 1=1
                        							
													AND (GPM.Property_ID = @Property_ID OR @Property_ID = '-1')
													AND (GPM.Transaction_ID LIKE '%' + @Transaction_ID + '%' OR @Transaction_ID = '-1')
													AND (CONVERT(DATE,GPM.Gatepass_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
													AND (GPM.Issue_To_ID = @Issue_To OR @Issue_To = '-1')
													AND ((GPM.Issue_To_ID =			 CASE 
																					 WHEN @Issue_Type = 'S' THEN (SSM.Supplier_ID)
																					 WHEN @Issue_Type = 'B' THEN (PSL.Branch_ID)
																					 WHEN @Issue_Type = 'O' THEN sgodm.Gatepass_Other_Detail_ID
																					 END) OR @Issue_Type = '-1')
													AND (GPID.Item_ID = @Item OR @Item = '-1')																										
													AND (ISNULL(CAST(GPM.Is_Closed AS NVARCHAR), 0) = @Closed OR @Closed = '-1')
													AND (ISNULL(CAST(GPM.Last_Approved AS NVARCHAR), 0) = @LastApproved OR @LastApproved = '-1')
													AND (GPRM.Gatepass_Reason_ID = @Reason OR @Reason = '-1')
													AND (GPM.Is_Active = @Status OR @Status = '-1')
													AND (GPM.Department_ID = @Department_ID OR @Department_ID = '-1')
													AND (ISNULL(CAST(GPM.Is_Returnable AS NVARCHAR), 0) = @Is_Returnable OR @Is_Returnable = '-1')
													AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
													AND CONVERT(DATE,ISNULL(GPM.Expected_Return_Date,'1/1/1990')) >= CONVERT(DATE,@ExpectedReturnDate) AND CONVERT(DATE,ISNULL(GPM.Expected_Return_Date,'1/1/2999')) <= CONVERT(DATE,@ExpectedReturnToDate)
												  )

										,	GatePass AS (		
																SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
																FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER so 
																INNER JOIN Gatepass_Master d ON so.Transaction_ID = d.Gatepass_ID 
																AND Form_ID = 322 
																GROUP BY Gatepass_ID
														)

													
										,	GetData as(
															SELECT COUNT(*) AS Count
														,(	SELECT CONVERT(VARCHAR(MAX), @PageSize)) AS PageSize 
														
															FROM data dt 
															INNER JOIN	GatePass d ON dt.System_Activity_ID = d.System_Activity_ID
														
														)   
														
												SELECT * FROM 
												DATA dd 
												CROSS JOIN GetData 
												INNER JOIN GatePass d ON dd.System_Activity_ID = d.System_Activity_ID
												ORDER BY dd.Transaction_ID, dd.item 
												OFFSET @startRowIndex ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);
						END
						ELSE
						BEGIN
							;WITH DATA AS(
													SELECT DISTINCT 
													GPM.Gatepass_ID 
											 ,		GPM.Transaction_ID
											 ,      SBM.Branch_Name
											 ,      GPM.Gatepass_Date AS Prepared_Date
											 ,		CASE WHEN GPM.Is_Returnable = 1 THEN 'Returnable' ELSE 'Non-Returnable' END AS Is_Returnable
											 ,		SEPM.First_Name + ' ' + SEPM.Middle_Name + ' ' + SEPM.Last_Name AS Prepared_By
											 ,		CASE 
														 WHEN GPM.Issue_Type = 'S' THEN (SSM.Supplier_Name)														 
														 WHEN GPM.Issue_Type = 'B'  THEN (PSL.Branch_Name)
														 WHEN GPM.Issue_Type = 'O'  THEN (sgodm.Gatepass_Other_Detail)
													END AS [Required_For]
											 ,		SDM.Name AS Department
											 ,		CASE WHEN GPM.Issue_Type = 'O' THEN 'Other' WHEN GPM.Issue_Type = 'B' THEN 'Property' ELSE 'Supplier' END AS Issue_Type
											 ,		GPRM.Gatepass_Reason AS Reason
											 ,      '' AS Item_ID
											 ,      '' AS Item
											 ,		'' AS Description
											 ,      '' AS GatePass_Qty
											 ,		'' AS CheckOutQuantity
											 ,		'' AS ReceiveQuantity
											 ,		'' AS ReceivedQuantity
											 ,		'' AS BalanceQuantity
											 ,      '' AS UoM
											 ,		STUFF((SELECT ',' +  SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM  WHERE SEPM.Employee_ID in 
																(SELECT Sent_To 
																FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER so 
																INNER JOIN Gatepass_Master d ON so.Transaction_ID = d.Gatepass_ID AND  so.Transaction_ID=GPM.Gatepass_ID
																AND Form_ID = 322 
																AND ActivityType_ID = (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 ORDER BY System_Activity_ID DESC)
																AND System_Activity_ID > ISNULL((select top 1 System_Activity_ID from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 and ActivityType_ID <> (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322	ORDER BY System_Activity_ID DESC) ORDER BY System_Activity_ID DESC),0))
																			FOR XML PATH('')), 1, 1, '') Sent_To_UserName
											-- ,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
											 --,      (SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
											 ,		STUFF((SELECT ',' +  SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,'') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM  WHERE SEPM.Employee_ID in 
																(SELECT Sent_To 
																FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER so 
																INNER JOIN Gatepass_Master d ON so.Transaction_ID = d.Gatepass_ID AND  so.Transaction_ID=GPM.Gatepass_ID
																AND Form_ID = 322 
																AND ActivityType_ID = (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 ORDER BY System_Activity_ID DESC)
																AND System_Activity_ID > isnull((select top 1 System_Activity_ID from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 and ActivityType_ID <> (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322	ORDER BY System_Activity_ID DESC) ORDER BY System_Activity_ID DESC),0))
																			FOR XML PATH('')), 1, 1, '') Sent_To
											 ,      CASE WHEN GPM.Is_Active =  1 THEN 'Active' Else 'Cancelled' End as Status_Name
											 ,		CASE WHEN GPM.Is_Closed = 1 THEN 'Yes' ELSE 'No' ENd as Closed
											 ,		CASE WHEN GPM.Last_Approved = 1 THEN 'Yes' ELSE 'No' ENd as Last_Approved
											 ,		AMRR.Reason_Name
											 ,		PSAM.System_Activity_ID
											 ,      GPM.Actual_Return_Date
											 ,      GPM.Expected_Return_Date
											 ,		GPM.Gatepass_Instructions
													FROM Gatepass_Master GPM
													LEFT JOIN Gatepass_Item_Detail GPID									ON		GPID.Gatepass_ID		= GPM.Gatepass_ID													
													LEFT JOIN SETUP_BRANCH_MASTER SBM									ON		SBM.Branch_ID			= GPM.Property_ID													
													LEFT OUTER JOIN INVENTORY_setup_item_master INV						ON		INV.Item_ID				= GPID.Item_ID													
													LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM						ON		GPM.Created_By_ID		= SEPM.Employee_ID
													LEFT OUTER JOIN setup_supplier_master SSM							ON		SSM.Supplier_ID			= GPM.Issue_To_ID AND GPM.Issue_Type = 'S'
													LEFT OUTER JOIN SETUP_BRANCH_MASTER PSL								ON		PSL.Branch_ID			= GPM.Issue_To_ID AND GPM.Issue_Type = 'B'
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM							ON		SDM.Department_ID		= GPM.Department_ID
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM				ON		PSAM.Transaction_ID		= GPM.Gatepass_ID AND Form_ID = 322
													LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
													LEFT JOIN Setup_Gatepass_Reason_Master GPRM							ON		GPM.Gatepass_Reason_ID			= GPRM.Gatepass_Reason_ID 
													LEFT OUTER JOIN SETUP_GATEPASS_OTHER_DETAIL_MASTER  sgodm			ON		sgodm.Gatepass_Other_Detail_ID=GPM.Issue_To_ID AND GPM.Issue_Type = 'O'
													
													WHERE 1=1
                        							
													AND (GPM.Property_ID = @Property_ID OR @Property_ID = '-1')
													AND (GPM.Transaction_ID LIKE '%' + @Transaction_ID + '%' OR @Transaction_ID = '-1')
													AND (CONVERT(DATE,GPM.Gatepass_Date) BETWEEN CONVERT(DATE,@From_Date) AND CONVERT(DATE,@To_Date))
													AND (GPM.Issue_To_ID = @Issue_To OR @Issue_To = '-1')
													AND ((GPM.Issue_To_ID =			 CASE 
																					 WHEN @Issue_Type = 'S' THEN (SSM.Supplier_ID)
																					 WHEN @Issue_Type = 'B' THEN (PSL.Branch_ID)
																					 WHEN @Issue_Type = 'O' THEN sgodm.Gatepass_Other_Detail_ID
																					 END) OR @Issue_Type = '-1')
													AND (GPID.Item_ID = @Item OR @Item = '-1')																										
													AND (ISNULL(CAST(GPM.Is_Closed AS NVARCHAR), 0) = @Closed OR @Closed = '-1')
													AND (ISNULL(CAST(GPM.Last_Approved AS NVARCHAR), 0) = @LastApproved OR @LastApproved = '-1')
													AND (GPRM.Gatepass_Reason_ID = @Reason OR @Reason = '-1')
													AND (GPM.Is_Active = @Status OR @Status = '-1')
													AND (GPM.Department_ID = @Department_ID OR @Department_ID = '-1')
													AND (ISNULL(CAST(GPM.Is_Returnable AS NVARCHAR), 0) = @Is_Returnable OR @Is_Returnable = '-1')
													AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')												
													AND CONVERT(DATE,ISNULL(GPM.Expected_Return_Date,'1/1/1990')) >= CONVERT(DATE,@ExpectedReturnDate) AND CONVERT(DATE,ISNULL(GPM.Expected_Return_Date,'1/1/2999')) <= CONVERT(DATE,@ExpectedReturnToDate)
												
													)												  

										,	GatePass AS (		
																SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
																FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER so 
																INNER JOIN Gatepass_Master d ON so.Transaction_ID = d.Gatepass_ID 
																AND Form_ID = 322 
																GROUP BY Gatepass_ID
														)

													
										,	GetData as(
															SELECT COUNT(*) AS Count
														,(	SELECT CONVERT(VARCHAR(MAX), @PageSize)) AS PageSize 
														
															FROM data dt 
															INNER JOIN	GatePass d ON dt.System_Activity_ID = d.System_Activity_ID
														
														)   
														
												SELECT * FROM 
												DATA dd 
												CROSS JOIN GetData 
												INNER JOIN GatePass d ON dd.System_Activity_ID = d.System_Activity_ID
												ORDER BY dd.Transaction_ID
												OFFSET @startRowIndex ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);
						END

					
END