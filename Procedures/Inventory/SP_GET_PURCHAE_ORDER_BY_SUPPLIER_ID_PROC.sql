IF OBJECTPROPERTY(object_id('SP_GET_PURCHAE_ORDER_BY_SUPPLIER_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PURCHAE_ORDER_BY_SUPPLIER_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_PURCHAE_ORDER_BY_SUPPLIER_ID]
	(
	
		@Supplier_ID	int = null
	,	@Property_ID	int = null
	,	@User_ID		nvarchar(100) = null
	,	@Item_ID		nvarchar(100) = null
	
	)
	
AS 
BEGIN
 DECLARE @Branch_Type varchar(100)
 ,      @Head_office_ID Int
    SET @Head_office_ID = 1
    SELECT @Branch_Type = sbm.Branch_Type 
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER sepm
	INNER JOIN SETUP_BRANCH_MASTER  sbm ON sepm.Branch_Id = sbm.Branch_ID 
	WHERE 1=1
	AND User_ID = @User_ID
  
  IF @Branch_Type = 'Head Office'
  BEGIN
			SELECT DISTINCT 
			Transaction_ID   
	,		pom.Purchase_Order_ID
	,		sbm.Branch_ID
	,		sbm.Branch_Name
	,		0 as Checked
	,		SCM.Category_Name AS Category
	,		pom.Subject AS PO_Subject
	,		FORMAT(CAST(POM.Delivery_Date AS DATETIME), 'dd/MM/yyyy hh:mm tt') AS Delivery_Date
	,		SDM.Name AS Department_Name
			FROM PURCHASE_ORDER_MASTER pom
			INNER JOIN SETUP_BRANCH_MASTER  sbm ON pom.Branch_ID = sbm.Branch_ID
			INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID
			LEFT OUTER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = pom.over_Group_Category_ID
			INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = POM.PR_Department_ID
			WHERE 1=1
			AND Supplier_ID = @Supplier_ID
			AND Status_ID = 1
			AND IsSupplierApproved = 1
			AND ISNull(is_closed,0) <> 1
			AND sbm.Branch_ID = @Property_ID
			AND (POID.Item_ID = @Item_ID OR @Item_ID = NULL OR @Item_ID = '')
			ORDER BY POM.Transaction_ID
  END

 ELSE
 BEGIN
			SELECT DISTINCT 
			Transaction_ID 
	,		POM.Purchase_Order_ID
	,		sbm.Branch_ID
	,		sbm.Branch_Name
	,		0 as Checked
	,		SCM.Category_Name AS Category
	,		pom.Subject AS PO_Subject
	,		FORMAT(CAST(POM.Delivery_Date AS DATETIME), 'dd/MM/yyyy hh:mm tt') AS Delivery_Date
	,		SDM.Name AS Department_Name
			FROM PURCHASE_ORDER_MASTER pom
			INNER JOIN SETUP_BRANCH_MASTER  sbm ON pom.Branch_ID = sbm.Branch_ID
			INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID
			LEFT OUTER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = pom.over_Group_Category_ID
			INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = POM.PR_Department_ID
			WHERE 1=1
			AND Supplier_ID = @Supplier_ID
			AND Status_ID = 1
			AND IsSupplierApproved = 1
			AND ISNull(is_closed,0) <> 1
			AND sbm.Branch_ID = @Property_ID
			AND (POID.Item_ID = @Item_ID OR @Item_ID = NULL OR @Item_ID = '')
			

			UNION ALL

			SELECT DISTINCT 
			Transaction_ID 
	,		POM.Purchase_Order_ID
	,		sbm.Branch_ID
	,		sbm.Branch_Name
	,		0 as Checked
	,		SCM.Category_Name AS Category
	,		pom.Subject AS PO_Subject
	,		FORMAT(CAST(POM.Delivery_Date AS DATETIME), 'dd/MM/yyyy hh:mm tt') AS Delivery_Date
	,		SDM.Name AS Department_Name
			FROM PURCHASE_ORDER_MASTER pom
			INNER JOIN SETUP_BRANCH_MASTER  sbm ON pom.Branch_ID = sbm.Branch_ID
			INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID
			LEFT OUTER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = pom.over_Group_Category_ID
			INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = POM.PR_Department_ID
			WHERE 1=1
			AND Supplier_ID = @Supplier_ID
			AND Status_ID = 1
			AND IsSupplierApproved = 1
			AND ISNull(is_closed,0) <> 1
			AND sbm.Branch_ID = @Head_office_ID
			AND (POID.Item_ID = @Item_ID OR @Item_ID = NULL OR @Item_ID = '')
			ORDER BY POM.Transaction_ID

		 END

  			SELECT DISTINCT
				ISM.Item_ID
			,	ISM.Name AS Item_Name
			FROM PURCHASE_ORDER_MASTER POM
			INNER JOIN RECEIPT_SOURCE_DETAIL RSD ON RSD.PO_ID = POM.Purchase_Order_ID
			INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID = POM.Purchase_Order_ID AND POM.IsSupplierApproved = 1 AND POM.Status_ID = 1 AND POM.Branch_ID = @Property_ID
			INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = POID.Item_ID AND ISM.Is_Active = 1
			WHERE POM.Supplier_ID = @Supplier_ID
			AND ISNULL(Is_Closed,0) <> 1
			ORDER BY ISM.Name
END