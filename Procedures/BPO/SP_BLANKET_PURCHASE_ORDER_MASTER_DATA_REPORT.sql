IF OBJECTPROPERTY(OBJECT_ID('SP_BLANKET_PURCHASE_ORDER_MASTER_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_BLANKET_PURCHASE_ORDER_MASTER_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Blanket Purchase Order Master Report Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       25-05-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BLANKET_PURCHASE_ORDER_MASTER_DATA_REPORT]

	@Prepared_By			NVARCHAR(100)
,	@From_Date				DATETIME = NULL
,	@To_Date				DATETIME = NULL
,	@Effective_From			DATETIME = NULL
,	@Effective_To			DATETIME = NULL
,	@Validity_From			DATETIME = NULL
,	@Validity_To			DATETIME = NULL
,	@Branch_ID				NVARCHAR(25)
,	@LastApproval			NVARCHAR(25)
,	@Item_ID				NVARCHAR(25)
,	@Last_Sent_To			NVARCHAR(25)
,	@Pending_Action			NVARCHAR(25)
,	@Supplier_ID			NVARCHAR(25)
,	@Category_ID			NVARCHAR(25)
,	@Status_ID				NVARCHAR(5)
,	@BPO_ID					NVARCHAR(55)
,	@StartRecord			INT
,	@Show_Articles			BIT
,	@Form_ID				INT
,	@Branch_List			NVARCHAR(1000)

AS
BEGIN

DECLARE @PageSize   int

	SELECT @PageSize = Page_Size
	FROM SETUP_PAGING_MASTER
	WHERE 
	1 = 1
	AND Form_Id = @Form_ID

	DECLARE @BranchName TABLE
				(
						 iSNo               INT IDENTITY(1,1)
					,    iBranchesName		NVARCHAR(MAX)
				)
	DECLARE @BranchesList TABLE
				(
						 iSNo               INT IDENTITY(1,1)
					,    iBranchID			INT
				)

	BEGIN

			INSERT INTO @BranchName
				(
				iBranchesName
				)
			SELECT string 
			FROM Value_Split(@Branch_List, ',')
			WHERE LEN (STRING) > 0
			OPTION (MAXRECURSION 0)    

	END


	BEGIN

			INSERT INTO @BranchesList
			(
				iBranchID
			)
			SELECT 
				sbm.Branch_ID
				 
				FROM @BranchName bl
				INNER JOIN SETUP_BRANCH_MASTER sbm ON bl.iBranchesName = sbm.Branch_Name
	END

	IF @From_Date IS NULL OR @From_Date = ''
	BEGIN
		SELECT @From_Date = '1/1/1990'
	END

	IF @Effective_From IS NULL OR @Effective_From = ''
	BEGIN
		SELECT @Effective_From = '1/1/1990'
	END

	IF @Validity_From IS NULL OR @Validity_From = ''
	BEGIN
		SELECT @Validity_From = '1/1/1990'
	END

	IF @To_Date IS NULL OR @To_Date =''
	BEGIN
		SELECT @To_Date = '1/1/2999'
	END 

	IF @Effective_To IS NULL OR @Effective_To =''
	BEGIN
		SELECT @Effective_To = '1/1/2999'
	END

	IF @Validity_To IS NULL OR @Validity_To =''
	BEGIN
		SELECT @Validity_To = '1/1/2999'
	END

	IF	@Show_Articles = 1
	BEGIN
	
	;WITH DATA AS
	(
		SELECT
		BPO.Transaction_ID
	,	BPO.BPO_ID
	,	ISNULL(BPO.Parent_BPO_Ref,0) AS [Parent BPO Ref No.]
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS Prepared_By
	,	BPO.Created_Date
	,	SBM.Branch_Name
	,	SBMAP.Branch_Name AS [Prepared For]
	,	CASE WHEN BPO.Is_Last_Approved = 1 THEN 'Approved' ELSE 'Not Approved' END AS Is_last_Approval 
	,	ISNULL((
	
		Select sepm.First_Name + CASE WHEN sepm.Middle_Name IS NULL OR sepm.Middle_Name = '' THEN ' ' ELSE sepm.Middle_Name END + sepm.Last_Name as UserId 
	
		FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] sepm
		INNER JOIN ERPMembership.dbo.aspnet_CustomProfile ss ON ss.UserName = sepm.User_ID AND ss.User_Type = 'E'
		WHERE [Employee_ID] =PSAM.[Sent_To] AND BPO.Is_Last_Approved <> 1) ,
		
		ISNULL(SSM.Supplier_Name,(SELECT First_Name + CASE WHEN Middle_Name IS NULL OR Middle_Name = '' THEN ' ' ELSE Middle_Name END + Last_Name as UserId  FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE [Employee_ID] = PSAM.[Sent_To]) )) AS Sent_To
	--,	(SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
	,	(SELECT User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
	,	AMRR.Reason_Name
	,	SCM.Category_Name
	,	INV.Item_ID AS Article_ID
	,	BPOID.Description
	,	INV.Name AS Item
	,	INV.Measurement_Type
	,	BPOID.Quantity
	,	BPOID.Unit_Price
	,	BPOID.Total_Price
	,	BPOID.TAT_Days
	,	PSAM.System_Activity_ID	
	,	CASE WHEN BPO.Is_Active = 1 THEN 'Active' WHEN BPO.Is_Active = 0 THEN 'Cancelled' END AS Status_ID
	,	PSAM.Send_Date as Sent_To_Date
	,	PSAM.Sent_Comments AS [Comments/Justification]
	,	BPO.Effective_Date
	,	BPO.Validity_Date
	,	SSM.Supplier_Name
	,	ISNULL(SMDIST.Supplier_Name,'') AS Distributor
	
		FROM 

		BLANKET_PURCHASE_ORDER_MASTER BPO
		
		INNER JOIN	BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPO.BPO_ID = BPOID.BPO_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM ON SCM.Category_Id = BPO.OverGroup_Category_ID
		INNER JOIN	INVENTORY_setup_item_master INV ON INV.Item_ID = BPOID.Item_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBM ON BPO.Branch_ID = SBM.Branch_ID
		INNER JOIN	BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BBM ON BBM.BPO_ID = BPO.BPO_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBMAP ON SBMAP.Branch_ID = BBM.Property_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON BPO.Created_By = SEPM.User_ID
		LEFT JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM ON BPO.BPO_ID = PSAM.Transaction_ID AND Form_ID = 390
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		INNER JOIN	setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID
		LEFT JOIN	SUPPLIER_DISTRIBUTOR_MAPPING SMM ON SMM.Supplier_ID = SSM.Supplier_ID
		LEFT JOIN	setup_supplier_master SMDIST ON SMDIST.Supplier_ID = SMM.Distributor_ID

		WHERE 1=1

		AND (BPO.Created_By = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,BPO.Created_Date) BETWEEN CONVERT(VARCHAR,@From_Date) AND CONVERT(VARCHAR,@To_Date))
		AND (BPO.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CAST(ISNULL(BPO.Is_Last_Approved,0) AS NVARCHAR) = @LastApproval OR @LastApproval = '-1')
		AND (BPOID.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CAST(BPO.OverGroup_Category_ID AS NVARCHAR) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (CAST(BPO.Is_Active AS NVARCHAR) = @Status_ID OR @Status_ID = '-1')
		AND (BPO.Supplier_ID = @Supplier_ID OR @Supplier_ID = '-1')
		AND (BPO.Transaction_ID LIKE '%'+@BPO_ID+'%' OR @BPO_ID = '' OR @BPO_ID IS NULL)
		AND (CONVERT(DATE,BPO.Effective_Date) BETWEEN CONVERT(DATE,@Effective_From) AND CONVERT(DATE,@Effective_To))
		AND (CONVERT(DATE,BPO.Validity_Date) BETWEEN CONVERT(DATE,@Validity_From) AND CONVERT(DATE,@Validity_To))
		AND (BBM.Property_ID IN (SELECT iBranchID FROM @BranchesList) OR @Branch_List = '' OR @Branch_List IS NULL)
		)
		,	BPO AS (SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO so 
						INNER JOIN BLANKET_PURCHASE_ORDER_MASTER d ON so.Transaction_ID = d.BPO_ID 
						AND Form_ID = 390 
						GROUP BY BPO_ID )

		,	GetData as(
		
						select COUNT(*) AS Count
					,	(						
							SELECT CONVERT(VARCHAR(MAX),@PageSize)) AS PageSize 
							FROM data dt 
							INNER JOIN BPO d ON dt.System_Activity_ID = d.System_Activity_ID
						)
					
						SELECT * 
						FROM DATA dd 
						INNER JOIN BPO d ON dd.System_Activity_ID = d.System_Activity_ID
						CROSS JOIN GetData 
						ORDER BY dd.Transaction_ID ASC OFFSET @StartRecord ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);

	END

	ELSE
	BEGIN
	;WITH PropertyFor AS
	(
		SELECT DISTINCT BBM.Property_ID, BBM.BPO_ID
		FROM 

		BLANKET_PURCHASE_ORDER_MASTER BPO
		
		INNER JOIN	BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPO.BPO_ID = BPOID.BPO_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM ON SCM.Category_Id = BPO.OverGroup_Category_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBM ON BPO.Branch_ID = SBM.Branch_ID
		INNER JOIN	BLANKET_PURCHASE_ORDER_BRANCH_MAPPING BBM ON BBM.BPO_ID = BPO.BPO_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBMAP ON SBMAP.Branch_ID = BBM.Property_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON BPO.Created_By = SEPM.User_ID
		LEFT JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM ON BPO.BPO_ID = PSAM.Transaction_ID AND Form_ID = 390
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		INNER JOIN	setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID
		LEFT JOIN	SUPPLIER_DISTRIBUTOR_MAPPING SMM ON SMM.Supplier_ID = SSM.Supplier_ID
		LEFT JOIN	setup_supplier_master SMDIST ON SMDIST.Supplier_ID = SMM.Distributor_ID

		WHERE 1=1

		AND (BPO.Created_By = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,BPO.Created_Date) BETWEEN CONVERT(VARCHAR,@From_Date) AND CONVERT(VARCHAR,@To_Date))
		AND (BPO.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CAST(ISNULL(BPO.Is_Last_Approved,0) AS NVARCHAR) = @LastApproval OR @LastApproval = '-1')
		AND (BPOID.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CAST(BPO.OverGroup_Category_ID AS NVARCHAR) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (CAST(BPO.Is_Active AS NVARCHAR) = @Status_ID OR @Status_ID = '-1')
		AND (BPO.Supplier_ID = @Supplier_ID OR @Supplier_ID = '-1')
		AND (BPO.Transaction_ID LIKE '%'+@BPO_ID+'%' OR @BPO_ID = '' OR @BPO_ID IS NULL)
		AND (CONVERT(DATE,BPO.Effective_Date) BETWEEN CONVERT(DATE,@Effective_From) AND CONVERT(DATE,@Effective_To))
		AND (CONVERT(DATE,BPO.Validity_Date) BETWEEN CONVERT(DATE,@Validity_From) AND CONVERT(DATE,@Validity_To))
		AND (BBM.Property_ID IN (SELECT iBranchID FROM @BranchesList) OR @Branch_List = '' OR @Branch_List IS NULL)
	)

	, DATA AS
	(
		SELECT DISTINCT
		BPO.Transaction_ID
	,	BPO.BPO_ID
	,	ISNULL(BPO.Parent_BPO_Ref,'') AS [Parent BPO Ref No.]
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS Prepared_By
	,	BPO.Created_Date
	,	SBM.Branch_Name
	,	STRING_AGG(SBMAP.Branch_Name,'|') AS [Prepared For]
	,	CASE WHEN BPO.Is_Last_Approved= 1 THEN 'Approved' ELSE 'Not Approved' END AS Is_last_Approval 
	,	ISNULL((
	
		Select sepm.First_Name + CASE WHEN sepm.Middle_Name IS NULL OR sepm.Middle_Name = '' THEN ' ' ELSE sepm.Middle_Name END + sepm.Last_Name as UserId 
	
		FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] sepm
		INNER JOIN ERPMembership.dbo.aspnet_CustomProfile ss ON ss.UserName = sepm.User_ID AND ss.User_Type = 'E'
		WHERE [Employee_ID] =PSAM.[Sent_To] AND BPO.Is_Last_Approved <> 1) ,
		
		ISNULL(SSM.Supplier_Name,(SELECT First_Name + CASE WHEN Middle_Name IS NULL OR Middle_Name = '' THEN ' ' ELSE Middle_Name END + Last_Name as UserId  FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE [Employee_ID] = PSAM.[Sent_To]) )) AS Sent_To
	--,	(SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
	,	(SELECT User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
	,	AMRR.Reason_Name	
	,	SCM.Category_Name
	,	'' AS Article_ID
	,	'' AS Item	
	,	'' AS Measurement_Type
	,	'' AS [Description]
	,	0 AS Quantity
	,	0 AS Unit_Price	
	,	0 AS Total_Price
	,	0 AS TAT_Days
	,	PSAM.System_Activity_ID
	,	CASE WHEN BPO.Is_Active = 1 THEN 'Active' WHEN BPO.Is_Active = 0 THEN 'Cancelled' END AS Status_ID
	,	PSAM.Send_Date as Sent_To_Date
	,	CAST(PSAM.Sent_Comments AS NVARCHAR) AS [Comments/Justification]
	,	BPO.Effective_Date
	,	BPO.Validity_Date
	,	SSM.Supplier_Name
	,	STRING_AGG(ISNULL(SMDIST.Supplier_Name,''),'|') AS Distributor

		FROM 

		BLANKET_PURCHASE_ORDER_MASTER BPO
		
		INNER JOIN	BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPO.BPO_ID = BPOID.BPO_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM ON SCM.Category_Id = BPO.OverGroup_Category_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBM ON BPO.Branch_ID = SBM.Branch_ID
		INNER JOIN	PropertyFor BBM ON BBM.BPO_ID = BPO.BPO_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBMAP ON SBMAP.Branch_ID = BBM.Property_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON BPO.Created_By = SEPM.User_ID
		LEFT JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM ON BPO.BPO_ID = PSAM.Transaction_ID AND Form_ID = 390
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		INNER JOIN	setup_supplier_master SSM ON SSM.Supplier_ID = BPO.Supplier_ID
		LEFT JOIN	SUPPLIER_DISTRIBUTOR_MAPPING SMM ON SMM.Supplier_ID = SSM.Supplier_ID
		LEFT JOIN	setup_supplier_master SMDIST ON SMDIST.Supplier_ID = SMM.Distributor_ID

		WHERE 1=1

		AND (BPO.Created_By = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)
		AND (CONVERT(DATE,BPO.Created_Date) BETWEEN CONVERT(VARCHAR,@From_Date) AND CONVERT(VARCHAR,@To_Date))
		AND (BPO.Branch_ID = @Branch_ID OR @Branch_ID = '-1')
		AND (CAST(ISNULL(BPO.Is_Last_Approved,0) AS NVARCHAR) = @LastApproval OR @LastApproval = '-1')
		AND (BPOID.Item_ID = @Item_ID OR @Item_ID = '' OR @Item_ID IS NULL)
		AND (PSAM.Sent_To = @Last_Sent_To OR @Last_Sent_To = '' OR @Last_Sent_To IS NULL)
		AND (CAST(BPO.OverGroup_Category_ID AS NVARCHAR) = @Category_ID OR @Category_ID = '' OR @Category_ID IS NULL)
		AND (PSAM.Reason_ID = @Pending_Action OR @Pending_Action = '-1')
		AND (CAST(BPO.Is_Active AS NVARCHAR) = @Status_ID OR @Status_ID = '-1')
		AND (BPO.Supplier_ID = @Supplier_ID OR @Supplier_ID = '-1')
		AND (BPO.Transaction_ID LIKE '%'+@BPO_ID+'%' OR @BPO_ID = '' OR @BPO_ID IS NULL)
		AND (CONVERT(DATE,BPO.Effective_Date) BETWEEN CONVERT(DATE,@Effective_From) AND CONVERT(DATE,@Effective_To))
		AND (CONVERT(DATE,BPO.Validity_Date) BETWEEN CONVERT(DATE,@Validity_From) AND CONVERT(DATE,@Validity_To))
		AND (BBM.Property_ID IN (SELECT iBranchID FROM @BranchesList) OR @Branch_List = '' OR @Branch_List IS NULL)
		GROUP BY
		BPO.Transaction_ID
	,	SBM.Branch_Name
	,	BPO.BPO_ID
	,	SEPM.First_Name
	,	SEPM.Last_Name
	,	SEPM.Middle_Name
	,	BPO.Created_Date
	,	BPO.Is_Last_Approved
	,	PSAM.Sent_To
	,	AMRR.Reason_Name
	,	SCM.Category_Name
	,	PSAM.System_Activity_ID
	,	BPO.Is_Active
	,	PSAM.Send_Date
	,	BPO.Effective_Date
	,	BPO.Validity_Date
	,	SSM.Supplier_Name
	,	BPO.Parent_BPO_Ref
	,	CAST(PSAM.Sent_Comments AS NVARCHAR)
		)

		,	BPO AS (			SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO so 
								INNER JOIN BLANKET_PURCHASE_ORDER_MASTER d ON so.Transaction_ID = d.BPO_ID 
								AND Form_ID = 390 
								GROUP BY BPO_ID 
						)

		,	GetData as(	
							SELECT COUNT(*) AS Count
					,	(						
							SELECT CONVERT(VARCHAR(MAX),@PageSize)) AS PageSize 
							FROM data dt 
							INNER JOIN BPO d ON dt.System_Activity_ID = d.System_Activity_ID
						)
						SELECT * 
						FROM DATA dd 
						INNER JOIN BPO d ON dd.System_Activity_ID = d.System_Activity_ID
						CROSS JOIN GetData 
						ORDER BY dd.Transaction_ID ASC OFFSET @StartRecord ROWS FETCH NEXT @PageSize ROWS ONLY OPTION (RECOMPILE);

	END
END