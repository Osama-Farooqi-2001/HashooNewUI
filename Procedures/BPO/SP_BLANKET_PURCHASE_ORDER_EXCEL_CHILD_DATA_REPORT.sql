IF OBJECTPROPERTY(OBJECT_ID('SP_BLANKET_PURCHASE_ORDER_EXCEL_CHILD_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_BLANKET_PURCHASE_ORDER_EXCEL_CHILD_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Purchase Request Child Report Data.

ZA = ZUHAIR ALI


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-01-2022       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BLANKET_PURCHASE_ORDER_EXCEL_CHILD_DATA_REPORT]

	@MCTransaction_ID			NVARCHAR(50)
,	@Status						NVARCHAR(5)

AS
BEGIN

	;WITH DATA AS
	(
		SELECT
		SBM.Branch_Name AS [Property]
	,	BPO.Transaction_ID AS [Master Catalogue ID]
	,	BPO.Version AS [Version]
	,	ISNULL(BPO.Parent_BPO_Ref,'') AS [Parent Ref No.]	
	,	SBMAP.Branch_Name AS [Prepared For]
	,	BPO.Effective_Date AS [Effective Date]
	,	BPO.Validity_Date AS [Expiry Date]
	,	SSM.Supplier_Name AS [Supplier]
	,	ISNULL(SMDIST.Supplier_Name,'') AS Distributor
	,	SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name AS [Prepared By]
	,	BPO.Created_Date AS [Prepared Date]
	,	SCM.Category_Name AS [Over Group]
	,	INV.Item_ID AS [Article ID]
	,	INV.Name AS [Item / Article Name]
	,	BPOID.Description
	,	BPOID.Quantity
	,	BPOID.Unit_Price AS [Unit Price]
	,	BPOID.Total_Price AS [Total Price]
	,	INV.Measurement_Type AS [UoM]
	,	BPOID.TAT_Days AS [Delivery Lead Time (Days)]
	,	ISNULL((
	
		SELECT sepm.First_Name + CASE WHEN sepm.Middle_Name IS NULL OR sepm.Middle_Name = '' THEN ' ' ELSE sepm.Middle_Name END + sepm.Last_Name as UserId 
	
		FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] sepm
		INNER JOIN ERPMembership.dbo.aspnet_CustomProfile ss ON ss.UserName = sepm.User_ID AND ss.User_Type = 'E'
		WHERE [Employee_ID] =PSAM.[Sent_To] AND ISNULL(BPO.Is_Last_Approved,0) <> 1) ,
		
		ISNULL(SSM.Supplier_Name,(SELECT First_Name + CASE WHEN Middle_Name IS NULL OR Middle_Name = '' THEN ' ' ELSE Middle_Name END + Last_Name as UserId  FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE [Employee_ID] = PSAM.[Sent_To]) )) AS [Last Sent To]	
	,	PSAM.Sent_Comments AS [Comments/Justification]
	,	PSAM.Send_Date AS [Sent To Date]
	,	AMRR.Reason_Name AS [Pending Action]
	,	CASE WHEN BPO.Is_Last_Approved = 1 THEN 'Approved' ELSE 'Not Approved' END AS [Final Approval]
	,	CASE WHEN BPO.Is_Active = 1 THEN 'Active' WHEN BPO.Is_Active = 0 THEN 'Cancelled' END AS [Status]
	,	PSAM.System_Activity_ID	
	
		FROM 

		BLANKET_PURCHASE_ORDER_MASTER_HISTORY BPO
		
		INNER JOIN	BLANKET_PURCHASE_ORDER_ITEM_DETAIL_HISTORY BPOID ON BPO.BPO_History_ID = BPOID.BPO_History_ID
		LEFT JOIN	SETUP_CATEGORY_MASTER SCM ON SCM.Category_Id = BPO.OverGroup_Category_ID
		INNER JOIN	INVENTORY_setup_item_master INV ON INV.Item_ID = BPOID.Item_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBM ON BPO.Branch_ID = SBM.Branch_ID
		INNER JOIN	BLANKET_PURCHASE_ORDER_BRANCH_MAPPING_HISTORY BBM ON BBM.BPO_ID = BPO.BPO_ID
		INNER JOIN	SETUP_BRANCH_MASTER SBMAP ON SBMAP.Branch_ID = BBM.Property_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON BPO.Created_By = SEPM.User_ID
		LEFT JOIN	PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO PSAM ON BPO.BPO_ID = PSAM.Transaction_ID AND Form_ID = 390
		LEFT JOIN	ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID 
		INNER JOIN	BLANKET_PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = BPO.Supplier_ID AND SSM.BPO_ID = BPO.BPO_ID
		LEFT JOIN	SUPPLIER_DISTRIBUTOR_MAPPING SMM ON SMM.Supplier_ID = SSM.Supplier_ID
		LEFT JOIN	setup_supplier_master SMDIST ON SMDIST.Supplier_ID = SMM.Distributor_ID

		WHERE 1=1

		AND (BPO.Transaction_ID LIKE '%'+@MCTransaction_ID+'%' OR @MCTransaction_ID = '-1' OR @MCTransaction_ID IS NULL)
		AND (BPO.Is_Active = @Status OR @Status = '-1')

		)
		,	BPO AS (							
						SELECT MAX(so.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO so 
						INNER JOIN BLANKET_PURCHASE_ORDER_MASTER_HISTORY d ON so.Transaction_ID = d.BPO_ID 
						AND Form_ID = 390 
						GROUP BY BPO_ID 
					)
					
						SELECT * 
						FROM DATA dd 
						INNER JOIN BPO d ON dd.System_Activity_ID = d.System_Activity_ID
						ORDER BY dd.[Master Catalogue ID], dd.Version, dd.[Prepared For], dd.[Item / Article Name] ASC 

END