IF OBJECTPROPERTY(OBJECT_ID('SP_GET_BPO_PENDING_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BPO_PENDING_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_BPO_PENDING_LIST]
		@Status				NVARCHAR(1)= ''
,		@BPO_List_ID		NVARCHAR(50)
,		@UserName			NVARCHAR(50)
,		@StartRecord		INT
,		@SupplierName       NVARCHAR(50)

AS 
BEGIN

DECLARE 
		@PageSize		INT
,		@Employee_ID	INT
,		@Branch_ID		INT
,		@Supplier_ID	INT
,		@User_Type		VARCHAR(1)

SELECT @Branch_ID = Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @UserName


	BEGIN
	SELECT @User_Type=  User_Type 
	FROM ERPMembership.dbo.aspnet_CustomProfile
	WHERE 1=1
	AND UserName= @UserName
	END 

	IF @User_Type = 'E'
	BEGIN
	SELECT @Employee_ID = Employee_ID
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE 1=1
	AND User_ID = @UserName

	SELECT @Branch_ID = Branch_Id
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE User_ID = @UserName

	END

	ELSE
	BEGIN

	SELECT @Employee_ID = ssm.Supplier_ID
	FROM setup_supplier_master ssm
	INNER JOIN setup_supplier_detail ssd ON ssm.Supplier_ID = ssd.Supplier_ID
	WHERE 1=1
	AND	ssd.User_ID = @UserName

	SET @Branch_ID = -1

	END

SELECT 
@PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = 390

					;WITH DATA AS(
											 SELECT DISTINCT 
													BOM.BPO_ID 
											 ,		BOM.Transaction_ID
											 ,      sbm.Branch_Name
											 ,      BOM.Created_Date AS Prepared_Date
											 ,		BOM.Subject
											 ,		SEPM.User_ID AS Prepared_By											 
											 ,		SCM.Category_Name AS Over_Group
											 ,		CASE WHEN BOM.BPO_One_Time = 1 THEN 'Yes' ELSE 'No' END AS BPO_One_Time
											 ,		SSM.Supplier_Name											 
											 ,		BOM.Supplier_Acceptance_Date
											 ,		BOM.Parent_BPO_Ref
											 ,		ISNULL((SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To), SSD.User_ID) AS Sent_To_UserName
											 ,      ISNULL((SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To),SSM.Supplier_Name) AS Sent_To
											 ,      CASE WHEN BOM.Is_Active =  1 THEN 'Yes' Else 'No' End as Status_Name
											 ,		CASE WHEN BOM.Is_Distributor_Allowed = 1 THEN 'Yes' ELSE 'No' END AS Is_Distributor_Allowed
											 ,		CASE WHEN BOM.Date_Revision = 1 THEN 'Yes' ELSE 'No' END AS Is_Date_Revision
											 ,		AMRR.Reason_Name AS [Pending Action]
													FROM BLANKET_PURCHASE_ORDER_MASTER BOM
													INNER JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL BOD						ON BOD.BPO_ID = BOM.BPO_ID
													INNER JOIN setup_supplier_master SSM									ON SSM.Supplier_ID = BOM.Supplier_ID
													--INNER JOIN BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM					ON SSM.Supplier_ID = BOM.Supplier_ID
													INNER JOIN SETUP_BRANCH_MASTER SBM										ON SBM.Branch_ID = BOM.Branch_ID
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM							ON BOM.Created_By = SEPM.User_ID													
													INNER JOIN SETUP_CATEGORY_MASTER SCM									ON SCM.Category_ID = BOM.OverGroup_Category_ID
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM				ON PSAM.Transaction_ID = BOM.BPO_ID AND Form_ID = 390
													LEFT OUTER JOIN [setup_supplier_detail] SSD								ON SSD.[supplier_ID] = PSAM.[Sent_To]
													INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR		ON AMRR.Reason_ID = PSAM.Reason_ID
													WHERE 1=1
													AND PSAM.System_Activity_ID = (
																						SELECT MAX(System_Activity_ID) 
																						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO                                                                   
																						WHERE BOM.BPO_ID = Transaction_ID                                             
																						AND Form_ID = 390
																						AND ActivityType_ID <> 18
																						GROUP BY Transaction_ID
																					)						
													AND (BOM.Branch_ID = @Branch_ID OR @Branch_ID = -1)
													AND (BOM.Transaction_ID LIKE '%' + @BPO_List_ID + '%' OR @BPO_List_ID = '-1')
													AND (SSM.Supplier_Name LIKE '%' + @SupplierName + '%' OR @SupplierName = '-1')														
													AND (
														(@Status = '1' AND PSAM.Sent_To = @Employee_ID AND BOM.Is_Active = 1 AND PSAM.Transaction_ID = BOM.BPO_ID)
														OR 
														(@Status = '2' AND BOM.Created_By = @UserName AND PSAM.Sent_To <> @Employee_ID  AND BOM.Is_Active = 1 AND PSAM.Transaction_ID = BOM.BPO_ID)
														OR
														(@Status = '3' AND BOM.Created_By = @UserName AND BOM.Is_Active = 1 AND ISNULL(BOM.Supplier_Acceptance,0) = 1)
														OR
														(@Status = '4' AND BOM.Is_Active = 0 AND BOM.Created_By = @UserName)
														OR
														(@Status = '5' AND BOM.Is_Active = 1 AND PSAM.Sent_To = @Employee_ID AND ISNULL(PSAM.Sent_To_Type,'E') = 'S' AND ISNULL(BOM.Is_Last_Approved,0) = 1)
														OR
														(@Status = '6' AND BOM.Is_Active = 1 AND PSAM.Sent_To = @Employee_ID AND ISNULL(PSAM.Sent_To_Type,'E') = 'S' AND ISNULL(BOM.Is_Last_Approved,0) = 1)
														)
														)
													,GetData as(select COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize FROM data ) 
													SELECT * FROM DATA dd 
													CROSS JOIN GetData 
													ORDER BY dd.Transaction_ID OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);
END