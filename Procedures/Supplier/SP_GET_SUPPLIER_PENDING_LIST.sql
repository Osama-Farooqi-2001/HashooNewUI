IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SUPPLIER_PENDING_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SUPPLIER_PENDING_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_SUPPLIER_PENDING_LIST]

		@Status				NVARCHAR(1)= ''
,		@Transaction_ID		NVARCHAR(50)
,		@Form_Id			INT
,		@Row_Index			INT
,		@User_ID			NVARCHAR(50)
,		@Supplier_Name		NVARCHAR(50)
,		@Property_Id		INT
,		@Company_Id			INT

AS 
BEGIN

DECLARE 
		@PageSize		INT
,		@Employee_ID	INT
,		@Branch_ID		INT

	
	SELECT @Branch_ID = Branch_Id 
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER 
	WHERE User_ID = @User_ID

	SELECT @Employee_ID = Employee_ID
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE 1=1
	AND User_ID = @User_ID

	SELECT 
	@PageSize = Page_Size
	FROM SETUP_PAGING_MASTER
	WHERE 
	1 = 1
	AND Form_Id = @Form_Id

					;WITH DATA AS(
											 SELECT DISTINCT 
													SSM.Supplier_Request_Master_ID
											 ,		SSM.Supplier_ID 
											 ,		SSM.Transaction_ID
											 ,      SSM.Make_Date AS Prepared_Date											 
											 ,		SEPM.User_ID AS Prepared_By
											 ,		SSM.User_ID
											 ,		SSM.NTR_No
											 ,		SSM.Sales_Tax_No
											 ,		SSM.Supplier_Name AS SupplierName											 
											 ,		ISNULL((SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To), SSD.User_ID) AS Sent_To_UserName
											 ,      ISNULL((SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To),SSM.Supplier_Name) AS Sent_To
											 ,      CASE WHEN SSM.IsActive =  1 THEN 'Yes' Else 'No' End AS [Status]
											 ,		AMRR.Reason_Name AS [Pending Action]
													FROM Supplier_Request_Master SSM
													LEFT OUTER JOIN [Supplier_Request_Detail] SSD								ON SSD.Supplier_Request_Master_ID = SSM.Supplier_Request_Master_ID																								
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM							ON SSM.Make_ID = SEPM.User_ID													
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST PSAM				ON PSAM.Supplier_Request_Master_ID = SSM.Supplier_Request_Master_ID AND Form_ID = 25													
													INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR		ON AMRR.Reason_ID = PSAM.Reason_ID
													WHERE 1=1
													AND PSAM.System_Activity_ID = (
																						SELECT MAX(System_Activity_ID) 
																						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_SUP_REQUEST                                                                   
																						WHERE SSM.Supplier_Request_Master_ID = Supplier_Request_Master_ID                                             
																						AND Form_ID = 25
																						AND ActivityType_ID <> 18
																						GROUP BY Supplier_Request_Master_ID
																					)						
													
													AND (SSM.Transaction_ID LIKE '%' + @Transaction_ID + '%' OR @Transaction_ID = '-1')		
													AND (SSM.Supplier_Name LIKE '%' + @Supplier_Name + '%' OR @Supplier_Name = '-1')		
													AND (SSM.Property_ID = @Property_Id OR @Property_Id = -1)	
													--AND (SSM.Company_ID = @Company_Id OR @Company_Id = -1)																					
													AND (
														(@Status = '1' AND PSAM.Sent_To = @Employee_ID AND SSM.IsActive = 1 AND PSAM.Supplier_Request_Master_ID = SSM.Supplier_Request_Master_ID AND ISNULL(SSM.Is_Last_Approval,0) = 0)
														OR
														(@Status = '2' AND SSM.Make_ID = @User_ID AND SSM.IsActive = 1 AND ISNULL(SSM.Is_Last_Approval,0) = 1)
														OR 
														(@Status = '3' AND SSM.Make_ID = @User_ID AND PSAM.Sent_To <> @Employee_ID  AND SSM.IsActive = 1 AND PSAM.Supplier_Request_Master_ID = SSM.Supplier_Request_Master_ID)														
														OR
														(@Status = '4' AND SSM.IsActive = 0 AND SSM.Make_ID = @User_ID)														
														)
														)
													,GetData as(select COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize FROM data ) 
													SELECT * FROM DATA dd 
													CROSS JOIN GetData 
													ORDER BY dd.Transaction_ID OFFSET @Row_Index ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);
END