IF OBJECTPROPERTY(OBJECT_ID('SP_GET_REPORT_STORE_RETURN_LIST_EXCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_REPORT_STORE_RETURN_LIST_EXCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_REPORT_STORE_RETURN_LIST_EXCEL]

		@Property_ID		NVARCHAR(25)
,		@Receipt_ID			NVARCHAR(25)
,		@Receipt_Type		NVARCHAR(25)
,		@Inv_Generated		NVARCHAR(25)
,		@Store_ID			NVARCHAR(25)
,		@Origin_Type_ID		NVARCHAR(25)
,		@Origin				NVARCHAR(100)
,		@Purchase_Order_ID	NVARCHAR(50)
,		@Root_Category_ID	NVARCHAR(25)
,		@Item_ID			NVARCHAR(100)
,		@Serial_No			NVARCHAR(50)
,		@Last_Approved_ID	NVARCHAR(50)
,		@From_Date			DATETIME = NULL
,		@To_Date			DATETIME = NULL
,		@Pending_Action		NVARCHAR(25)
,		@ShowItems			BIT
,		@Stock				NVARCHAR(5)
,		@ExpType			NVARCHAR(5)
,		@Delivery_Status	NVARCHAR(20)
,		@Post				NVARCHAR(20)
,		@Status				NVARCHAR(5)
,		@IDsPosted			NVARCHAR(5)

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
					 					rm.Transaction_ID AS [Store Return ID]
								  
								 ,      sbm.Branch_Name AS Property
								 ,      DocumentTR_ID AS [Return Type]
								 
								 ,		CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Name FROM SETUP_DEPARTMENT_MASTER 
																	   WHERE Department_ID = rm.Origin_ID)
									   WHEN @Origin_Type_ID = 'S' THEN (SELECT Supplier_Name FROM setup_supplier_master
																	   WHERE Supplier_ID = rm.Origin_ID)
									   WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_Name FROM setup_warehouse_master
																		WHERE Warehouse_ID = rm.Origin_ID)
									   WHEN @Origin_Type_ID = 'E'  THEN (SELECT (First_Name + ' ' + Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																		WHERE Employee_ID = rm.Origin_ID) END
																		AS Origin
								  
								 ,      FORMAT(rm.Receipt_Date, 'dd/MM/yyyy hh:mm tt') AS [Return Date]
								 		 
								 ,      FORMAT(rm.Make_Date, 'dd/MM/yyyy') AS [Prepared Date]
								 ,		sepm.User_ID AS [Prepared By]
								 ,      (SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Sent To]
								 ,      swm.Warehouse_Name [Store]
								 ,      inv.Item_ID AS [Article ID]
								 ,      inv.Name AS [Item / Article Name]
										 
								 ,      CAST(rd.Quantity AS DECIMAL(18,2)) AS [Store Return Qty] 
								     
								 ,      rd.Measurement_type AS [UoM]
								        
								 ,      FORMAT(CAST(rd.Unit_Price AS DECIMAL(18,2)),'N2') AS [Unit Price]
								 ,      FORMAT(CAST(((rd.Quantity + ISNULL(rd.Tolerance_Quantity,0)) * rd.Unit_Price)  AS DECIMAL(18,2)),'N2') AS [Total Price]
								 		 
								 ,		CASE WHEN inv.Is_Store_Item = 1 THEN 'Stock' ELSE 'Non-Stock' END AS [Stock]
								 ,		SETT.Expenditure_Type_Name AS [Exp Type]
								 --,		CASE WHEN rd.Expiry_Date = '1/1/1990' THEN '' ELSE FORMAT(rd.Expiry_Date, 'dd/MM/yyyy') END AS [Expiry Date]
								 
								 --,		IIF(AMRR.Reason_Name = 'Approval 3', 'Receiving', AMRR.Reason_Name) AS [Pending Action]
								 ,      CASE WHEN rm.is_CLosed = 1 THEN 'Yes' ELSE 'No' ENd as [Closed]
								  
								 ,		PSAM.System_Activity_ID
								 ,      CASE WHEN (rm.posted_in_gl)=1
											  THEN 'Posted'
											  ELSE 'Un-Posted' END AS [MFF Post]
								 ,      CASE WHEN (rm.Is_IDs_Posted) = 1
											  THEN 'Posted'
											  ELSE 'Un-Posted' END AS [IDs Post]
						 
								 ,		CASE WHEN RM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS [Status]
										FROM RECEIPT_MASTER rm
										LEFT JOIN RECEIPT_DETAIL rd          ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
										
										INNER JOIN SETUP_BRANCH_MASTER sbm    ON sbm.Branch_ID = rm.Branch_ID
										INNER JOIN setup_warehouse_master swm ON swm.Warehouse_ID = rm.Warehouse_ID										
										
										LEFT JOIN INVENTORY_setup_item_master inv ON inv.item_id=rd.item_id
										LEFT OUTER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = inv.Expenditure_Type_ID
										INNER JOIN setup_employee_personal_master sepm ON sepm.Employee_ID = rm.Make_ID
										INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN PSAM ON psam.Transaction_ID = rm.Receipt_Master_ID AND Form_ID = 163
										LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
										LEFT JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = rm.Origin_ID
										
										WHERE 1=1
                        					
										AND (RM.Branch_ID = @Property_ID OR @Property_ID = '-1')
										AND (CAST(ISNULL(RM.Is_IDs_Posted,0) AS NVARCHAR) = @IDsPosted OR @IDsPosted = '-1')
										AND (CAST(ISNULL(RM.posted_in_gl,0) AS NVARCHAR) = @Post OR @Post = '-1')
										AND (CAST(ISNULL(RM.Is_Active,0) AS NVARCHAR) = @Status OR @Status = '-1')
										AND (RM.Transaction_ID LIKE '%' + @Receipt_ID + '%' OR  @Receipt_ID = '-1')							
										AND (RM.DocumentTR_ID = CASE WHEN @Receipt_Type = '1' THEN 'Purchase'
																	 WHEN @Receipt_Type = '4' THEN 'Store Return' 
																	 WHEN @Receipt_Type = '43' THEN 'Store Transfer'
																	 WHEN @Receipt_Type = '56' THEN 'Department Transfer' END OR @Receipt_Type = '-1')
										AND (RM.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
										AND (RM.Origin_Type = @Origin_Type_ID OR @Origin_Type_ID = '-1')
										AND (RM.Origin_ID = CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																	   WHERE Name = @Origin)
																 WHEN @Origin_Type_ID = 'S' THEN (SELECT Supplier_ID FROM setup_supplier_master
																	   WHERE Supplier_Name = @Origin)
															   WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_ID FROM setup_warehouse_master
																	   WHERE Warehouse_Name = @Origin)
															   WHEN @Origin_Type_ID = 'E'  THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																	   WHERE (First_Name + ' ' + Last_Name) = @Origin) END OR @Origin = '-1')
										
										AND (inv.Category_ID = @Root_Category_ID OR @Root_Category_ID = '-1')
										AND (inv.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
										
										AND (CAST(ISNULL(rm.is_CLosed,0) AS NVARCHAR) = @Last_Approved_ID OR @Last_Approved_ID = '-1')
										AND (CONVERT(DATE,rm.Receipt_Date) BETWEEN CONVERT(VARCHAR, @From_Date) AND CONVERT(VARCHAR, @To_Date))
										
										AND (AMRR.Reason_ID = @Pending_Action OR AMRR.Reason_ID = IIF(@Pending_Action = 22, 3, @Pending_Action) OR @Pending_Action = '-1')
										AND (CAST(ISNULL(inv.Is_Store_Item, 0) AS NVARCHAR) = @Stock OR @Stock = '-1')
										AND (SETT.Expenditure_Type_ID = @ExpType OR @ExpType = '-1')
											 )

										,	RECEIPT AS (SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN so 
														INNER JOIN RECEIPT_MASTER d
														ON so.Transaction_ID = d.Receipt_Master_ID 
														AND Form_ID = 163 
														GROUP BY Receipt_Master_ID)

										SELECT * FROM DATA dd
										INNER JOIN RECEIPT d ON dd.System_Activity_ID = d.System_Activity_ID
										WHERE 1=1
										   
										ORDER BY [Store Return ID]
						END
					ELSE
						BEGIN
						
						 

							;WITH DATA AS(
							 
										SELECT DISTINCT
										rm.Transaction_ID AS [Store Return ID]
								
								 ,      sbm.Branch_Name AS Property
								 ,      DocumentTR_ID AS [Receipt Type] 
								 ,		CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Name FROM SETUP_DEPARTMENT_MASTER 
																	   WHERE Department_ID = rm.Origin_ID)
										WHEN @Origin_Type_ID = 'S' THEN (SELECT Supplier_Name FROM setup_supplier_master
																	   WHERE Supplier_ID = rm.Origin_ID)
										WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_Name FROM setup_warehouse_master
																		WHERE Warehouse_ID = rm.Origin_ID)
										WHEN @Origin_Type_ID = 'E'  THEN (SELECT (First_Name + ' ' + Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																		WHERE Employee_ID = rm.Origin_ID) END
																		AS Origin
								 
								 ,      FORMAT(rm.Receipt_Date, 'dd/MM/yyyy hh:mm tt') AS [Return Date]
								  
								 ,		sepm.User_ID AS [Prepared By]
								 ,     (SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS [Sent To]
								 ,      swm.Warehouse_Name [Store]
								 ,      ''  AS [Article ID]
								 ,      '' AS [Item / Article Name]
								 
								     ,      rd.Measurement_type AS [UoM]
								
								 ,      CASE WHEN rm.is_CLosed = 1 THEN 'Yes' ELSE 'No' ENd  as [Closed]
								 
								 , 0 [Store Return Qty]
								 ,0 [Total Price]
								 , 0 [Unit Price]
								,		PSAM.System_Activity_ID
								,		CASE WHEN (rm.posted_in_gl)=1
											  THEN 'Posted'
											  ELSE 'Un-Posted' END AS [MFF Post]
								,		CASE WHEN (rm.Is_IDs_Posted) = 1
											  THEN 'Posted'
											  ELSE 'Un-Posted' END AS [IDs Post]
								  
								,		CASE WHEN RM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS [Status] 
										FROM RECEIPT_MASTER rm
										LEFT JOIN RECEIPT_DETAIL rd												ON rm.Receipt_Master_ID = rd.Receipt_Master_ID
										LEFT OUTER JOIN SALES_TAX_INVOICE_SOURCE_DETAIL STISD					ON STISD.Receipt_ID = rm.Receipt_Master_ID AND STISD.Source_Ref_ID = rd.Source_Transaction_ID
										LEFT OUTER JOIN SALES_TAX_INVOICE_MASTER STISM							ON STISM.Sales_Tax_Invoice_ID = STISD.Sales_Tax_Invoice_ID
										INNER JOIN SETUP_BRANCH_MASTER sbm										ON sbm.Branch_ID = rm.Branch_ID
										INNER JOIN setup_warehouse_master swm									ON swm.Warehouse_ID = rm.Warehouse_ID										
										
										INNER JOIN setup_employee_personal_master sepm							ON sepm.Employee_ID = rm.Make_ID
										INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN PSAM					ON psam.Transaction_ID = rm.Receipt_Master_ID AND Form_ID = 163
										LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR		ON PSAM.Reason_ID = AMRR.Reason_ID 
										LEFT JOIN SETUP_DEPARTMENT_MASTER SDM									ON SDM.Department_ID = rm.Origin_ID
									
										WHERE 1=1
						
										AND (rm.Branch_ID = @Property_ID OR @Property_ID = '-1')
										AND (rm.Transaction_ID LIKE '%' + @Receipt_ID + '%' OR  @Receipt_ID = '-1')
										AND (CAST(ISNULL(rm.Is_Active,0) AS NVARCHAR) = @Status OR @Status = '-1')
										AND (CAST(ISNULL(rm.Is_IDs_Posted,0) AS NVARCHAR) = @IDsPosted OR @IDsPosted = '-1')
										AND (CAST(ISNULL(rm.posted_in_gl,0) AS NVARCHAR) = @Post OR @Post = '-1')
										AND (rm.DocumentTR_ID = CASE WHEN @Receipt_Type = '1' THEN 'Purchase'
																	 WHEN @Receipt_Type = '4' THEN 'Store Return' 
																	 WHEN @Receipt_Type = '43' THEN 'Store Transfer'
																	 WHEN @Receipt_Type = '56' THEN 'Department Transfer' END OR @Receipt_Type = '-1')
										AND (rm.Warehouse_ID = @Store_ID OR @Store_ID = '-1')
										AND (rm.Origin_Type = @Origin_Type_ID OR @Origin_Type_ID = '-1')
										AND (rm.Origin_ID = CASE WHEN @Origin_Type_ID = 'D' THEN (SELECT Department_ID FROM SETUP_DEPARTMENT_MASTER 
																	   WHERE Name = @Origin)
																 WHEN @Origin_Type_ID = 'S' THEN (SELECT Supplier_ID FROM setup_supplier_master
																	   WHERE Supplier_Name = @Origin)
															   WHEN @Origin_Type_ID = 'St' THEN (SELECT Warehouse_ID FROM setup_warehouse_master
																	   WHERE Warehouse_Name = @Origin)
															   WHEN @Origin_Type_ID = 'E'  THEN (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER
																	   WHERE (First_Name + ' ' + Last_Name) = @Origin) END OR @Origin = '-1')
										
										AND (CAST(ISNULL(rm.is_CLosed,0) AS NVARCHAR) = @Last_Approved_ID OR @Last_Approved_ID = '-1')
										AND (CONVERT(DATE,rm.Receipt_Date) BETWEEN CONVERT(VARCHAR, @From_Date) AND CONVERT(VARCHAR, @To_Date))
										
										AND (AMRR.Reason_ID = @Pending_Action OR AMRR.Reason_ID = IIF(@Pending_Action = 22, 3, @Pending_Action) OR @Pending_Action = '-1')										
										
										 )
										
										,	RECEIPT AS (SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_RN so 
														INNER JOIN RECEIPT_MASTER d
														ON so.Transaction_ID = d.Receipt_Master_ID 
														AND Form_ID = 163 
														GROUP BY Receipt_Master_ID)
										
										SELECT * FROM DATA dd
										INNER JOIN RECEIPT d ON dd.System_Activity_ID = d.System_Activity_ID
										WHERE 1=1
										 
										ORDER BY  [Store Return ID]
						END
END