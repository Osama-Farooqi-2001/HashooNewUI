IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_GATE_PASS_LIST_EXCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_GATE_PASS_LIST_EXCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_GATE_PASS_LIST_EXCEL]
		@Property_ID			BIGINT
,		@Form_ID				INT
,		@Transaction_ID			NVARCHAR(25)
,		@Department_ID			INT
,		@Issue_Type				VARCHAR(2)
,		@Issue_To				NVARCHAR(15)
,		@Item					NVARCHAR(25)
,		@From_Date				DATETIME = NULL
,		@To_Date				DATETIME = NULL 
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
													 
											  		GPM.Transaction_ID 'Gate Pass ID'
											 ,      SBM.Branch_Name    'Property'
											 ,		SDM.Name AS Department
											 ,		GPM.Gatepass_Instructions 'Gate Pass Instructions'
											 ,		CASE WHEN GPM.Is_Returnable = 1 THEN 'Returnable' ELSE 'Non-Returnable' END AS 'Return Type'
											 ,		CASE WHEN GPM.Issue_Type = 'O' THEN 'Other' WHEN GPM.Issue_Type = 'B' THEN 'Property' ELSE 'Supplier' END AS 'Issue Type'
											 ,		CASE 
														 WHEN GPM.Issue_Type = 'S' THEN (SSM.Supplier_Name)														 
														 WHEN GPM.Issue_Type = 'B'  THEN (PSL.Branch_Name)
														 WHEN GPM.Issue_Type = 'O'  THEN (sgodm.Gatepass_Other_Detail)
													END AS 'Issue To'
											
											 ,		GPRM.Gatepass_Reason AS Reason

											 ,      ISNULL(INV.Item_ID,GPA.SubArticleId) 'Article ID'
											 ,      ISNULL(INV.Name,GPA.SubArticleName) AS  'Item / Article Name'
											 ,		ISNULL(GPID.Description,'') AS 'Description'
											 ,      CONVERT(DECIMAL(18,2), GPID.Quantity) AS 'Original Quantity'
											 ,		CONVERT(DECIMAL(18,2), ISNULL(GPIDH.Quantity,0.00)) AS 'Check-Out Quantity'
											 ,		CONVERT(DECIMAL(18,2), ISNULL(GPID.Pre_Receive_Quantity,0.00)) AS 'Check-In Quantity'											 
											 ,		CONVERT(INT, ISNULL(GPID.Quantity,0.00)) - CONVERT(INT, ISNULL(GPID.Pre_Receive_Quantity,0.00)) AS 'Balance Quantity'
											 ,      ISNULL(INV.Measurement_Type,GPA.SubUoM) AS UoM
											 ,      FORMAT(gpm.Expected_Return_Date, 'dd/MM/yyyy') as 'Expected Return Date'
											 ,      FORMAT(gpm.Actual_Return_Date, 'dd/MM/yyyy') as 'Actual Return Date'
											 ,		CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS 'Prepared By'
											 ,      FORMAT(GPM.Gatepass_Date, 'dd/MM/yyyy') AS  'Prepared Date' 
											 --,      (SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS 'Sent To'
											 ,		AMRR.Reason_Name as 'Pending Action'
											  ,		STUFF((SELECT ',' +  SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,'') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM  WHERE SEPM.Employee_ID in 
																(SELECT Sent_To 
																FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER so 
																INNER JOIN Gatepass_Master d ON so.Transaction_ID = d.Gatepass_ID AND  so.Transaction_ID=GPM.Gatepass_ID
																AND Form_ID = 322 
																AND ActivityType_ID = (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 ORDER BY System_Activity_ID DESC)
																AND System_Activity_ID > isnull((select top 1 System_Activity_ID from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 and ActivityType_ID <> (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322	ORDER BY System_Activity_ID DESC) ORDER BY System_Activity_ID DESC),0))
																			FOR XML PATH('')), 1, 1, '') 'Sent To'
											 ,      CASE WHEN GPM.Is_Active =  1 THEN 'Active' Else 'Cancelled' End as 'Status'
											 ,		CASE WHEN GPM.Is_Closed = 1 THEN 'Yes' ELSE 'No' ENd as Closed
											 ,		CASE WHEN GPM.Last_Approved = 1 THEN 'Yes' ELSE 'No' ENd as 'Final Approved'
											 --,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
											
											 
											 
											 ,		PSAM.System_Activity_ID 

													FROM Gatepass_Master GPM
													LEFT JOIN Gatepass_Item_Detail GPID										ON		GPID.Gatepass_ID		= GPM.Gatepass_ID													
													LEFT JOIN SETUP_BRANCH_MASTER SBM										ON		SBM.Branch_ID			= GPM.Property_ID													
													LEFT OUTER JOIN INVENTORY_setup_item_master INV							ON		INV.Item_ID				= GPID.Item_ID													
													LEFT JOIN GatePassArticles GPA											ON		GPA.SubArticleId		= GPID.Item_ID
													LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM							ON		GPM.Created_By_ID		= SEPM.Employee_ID
													LEFT OUTER JOIN setup_supplier_master SSM								ON		SSM.Supplier_ID			= GPM.Issue_To_ID AND GPM.Issue_Type = 'S'
													LEFT OUTER JOIN dbo.SETUP_BRANCH_MASTER PSL								ON		PSL.Branch_ID			= GPM.Issue_To_ID AND GPM.Issue_Type = 'B'
													LEFT OUTER JOIN Gatepass_Item_Detail_History GPIDH						ON		GPIDH.Gatepass_ID		= GPM.Gatepass_ID AND GPIDH.Item_ID = GPID.Item_ID AND GPIDH.IsCheckOutUpdate = 1
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM								ON		SDM.Department_ID		= GPM.Department_ID
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM					ON		PSAM.Transaction_ID		= GPM.Gatepass_ID AND Form_ID = 322
													LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR	ON		PSAM.Reason_ID = AMRR.Reason_ID 
													LEFT JOIN Setup_Gatepass_Reason_Master GPRM								ON		GPM.Gatepass_Reason_ID			= GPRM.Gatepass_Reason_ID 
													LEFT OUTER JOIN SETUP_GATEPASS_OTHER_DETAIL_MASTER  sgodm				ON		sgodm.Gatepass_Other_Detail_ID=GPM.Issue_To_ID AND GPM.Issue_Type = 'O'
													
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

													
										select [Gate Pass ID],Property,Department, [Gate Pass Instructions],[Return Type]
										,[Issue Type],[Issue To],Reason,[Article ID],	[Item / Article Name], [Description]
										,[Original Quantity],[Check-Out Quantity],[Check-In Quantity],[Balance Quantity],UoM,[Expected Return Date],[Actual Return Date],[Prepared By]
										,[Prepared Date],[Pending Action]
										,[Sent To],Status,Closed,[Final Approved]
										
										
										
										from DATA d
										INNER JOIN GatePass gp ON gp.System_Activity_ID = d.System_Activity_ID
										Order by 1
						END
						ELSE
						BEGIN
							;WITH DATA AS(
											SELECT DISTINCT 
														GPM.Transaction_ID 'Gate Pass ID'
											 ,      SBM.Branch_Name    'Property'
											 ,		SDM.Name AS Department
											 ,		GPM.Gatepass_Instructions 'Gate Pass Instructions'
											 ,		CASE WHEN GPM.Is_Returnable = 1 THEN 'Returnable' ELSE 'Non-Returnable' END AS 'Return Type'
											 ,		CASE WHEN GPM.Issue_Type = 'O' THEN 'Other' WHEN GPM.Issue_Type = 'B' THEN 'Property' ELSE 'Supplier' END AS 'Issue Type'
											 ,		CASE 
														 WHEN GPM.Issue_Type = 'S' THEN (SSM.Supplier_Name)														 
														 WHEN GPM.Issue_Type = 'B'  THEN (PSL.Branch_Name)
														 WHEN GPM.Issue_Type = 'O'  THEN (sgodm.Gatepass_Other_Detail)
													END AS 'Issue To'
											
											 		
											 ,		GPRM.Gatepass_Reason AS Reason

											 ,      FORMAT(gpm.Expected_Return_Date, 'dd/MM/yyyy') as 'Expected Return Date'
											 ,		FORMAT(gpm.Actual_Return_Date, 'dd/MM/yyyy') as 'Actual Return Date'
											 ,		CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS 'Prepared By'
											 ,      FORMAT(GPM.Gatepass_Date, 'dd/MM/yyyy') AS  'Prepared Date' 
											
											 ,		AMRR.Reason_Name as 'Pending Action'
											  --,      (SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS 'Sent To' 
											  ,		STUFF((SELECT ',' +  SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,'') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM  WHERE SEPM.Employee_ID in 
																(SELECT Sent_To 
																FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER so 
																INNER JOIN Gatepass_Master d ON so.Transaction_ID = d.Gatepass_ID AND  so.Transaction_ID=GPM.Gatepass_ID
																AND Form_ID = 322 
																AND ActivityType_ID = (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 ORDER BY System_Activity_ID DESC)
																AND System_Activity_ID > isnull((select top 1 System_Activity_ID from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322 and ActivityType_ID <> (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =d.Gatepass_ID AND Form_ID = 322	ORDER BY System_Activity_ID DESC) ORDER BY System_Activity_ID DESC),0))
																			FOR XML PATH('')), 1, 1, '') 'Sent To'
											 ,      CASE WHEN GPM.Is_Active =  1 THEN 'Active' Else 'Cancelled' End as 'Status'
											 ,		CASE WHEN GPM.Is_Closed = 1 THEN 'Yes' ELSE 'No' ENd as Closed 
											 ,		CASE WHEN GPM.Last_Approved = 1 THEN 'Yes' ELSE 'No' ENd as 'Final Approved'
											 
											 ,		PSAM.System_Activity_ID 

													FROM Gatepass_Master GPM
													
													LEFT JOIN SETUP_BRANCH_MASTER SBM									ON		SBM.Branch_ID			= GPM.Property_ID													
													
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

													
										select [Gate Pass ID],Property,Department,[Gate Pass Instructions],[Return Type]
										,[Issue Type],[Issue To],Reason ,[Expected Return Date],[Actual Return Date],[Prepared By]
										,[Prepared Date],[Pending Action]
										,[Sent To],Status,Closed,[Final Approved] from DATA d
										INNER JOIN GatePass gp ON gp.System_Activity_ID = d.System_Activity_ID
										Order by 1
						END

					
END