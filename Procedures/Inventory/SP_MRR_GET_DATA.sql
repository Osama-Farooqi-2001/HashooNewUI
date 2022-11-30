IF OBJECTPROPERTY(OBJECT_ID('SP_MRR_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_MRR_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/****** Object:  StoredProcedure [dbo].[SP_GET_ISSUE_REQUEST_LIST_DATA]    Script Date: 6/11/2018 1:26:19 PM ******/
 
--SP_MRR_GET_DATA 1
-- =============================================
-- Author:		<Author,Muhammad Owais>
-- Create date: <Create Date,12-06-2018>
-- Description:	<Description,For getting data of issue request>
-- =============================================

--SP_MRR_GET_DATA 95151

CREATE PROCEDURE [dbo].[SP_MRR_GET_DATA]
@Issue_Request_ID bigint
AS
BEGIN

DECLARE @StoreID int ,
		@MRRDate datetime
		,@Quantity decimal(18,2),@TotalValue decimal(18,2)
	SELECT @StoreID = Store_ID, @MRRDate = Material_Required_Date FROM mrr_master 
	WHERE 1 = 1
		  AND Issue_Request_ID = @Issue_Request_ID


	SELECT 
		  Issue_Request_ID,
		  mm.Transaction_ID,
		  (
			SELECT Branch_Name 
			FROM SETUP_BRANCH_MASTER 
			WHERE Branch_ID = mm.Property_ID
		  ) AS Property_Name,
		  mm.Property_ID,
		  (
			SELECT Name
			FROM SETUP_DEPARTMENT_MASTER
			WHERE Department_ID = Requested_By_Department
		  ) AS Requested_By_Department_Name,
		  Requested_By_Department,
		  MRR_Date,
		  Material_Required_Date AS MR_Date,
		  Required_For_Type,
		 CASE	WHEN mm.Required_For_Type = 'D' THEN (SELECT Name FROM SETUP_DEPARTMENT_MASTER WHERE Department_ID = Required_For_ID)
				WHEN mm.Required_For_Type = 'S' THEN (SSM.Supplier_Name)														 
				WHEN mm.Required_For_Type = 'B'  THEN (ISNULL(PSL.Branch_Name,HHL.Branch_Name))
				WHEN mm.Required_For_Type = 'E' THEN (SELECT (First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name) FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID = Required_For_ID)
			   END AS Required_For,
		  Required_For_ID,
		  Store_ID,
		  mm.Make_ID,
		  (
			SELECT (First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name) 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE User_ID = mm.Make_ID 
		  ) AS Make_Name,
		  (
			SELECT Employee_ID 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE User_ID = mm.Make_ID 
		  ) AS Make_Emp_ID,
		  mm.Make_Date,
		  Checked_By,
		  (
			SELECT (First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name) 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE User_ID = Checked_By 
		  ) AS Checked_Name,
		  Checked_Date,
		  Approved_By,
		  (
			SELECT (First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name) 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE User_ID = Approved_By 
		  ) AS Approved_Name,
		  Approved_Date,
		  mm.Approved2_By,
		  (
			SELECT (First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name) 
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER
			WHERE User_ID = mm.Approved2_By 
		  ) AS Approved2_Name,
		  mm.Approved2_Date
		  ,Designation_Approval_1 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = Checked_By )
		  ,Designation_Approval_2 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = Approved_By )
	      ,Designation_Approval_3 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER epm ON ssm.Employee_ID = epm.Employee_ID WHERE 1=1 AND epm.User_ID = mm.Approved2_By )
		  ,Is_LastApproval
		  ,Is_Closed
		  ,'' AS Req_Department_Name
--		  ,sdm.Name Req_Department_Name
		  ,mm.Comments as Master_Comments
		  ,mm.Meal_Period_ID
		  ,mm.Meal_Type_ID
		  ,Status_ID = CASE WHEN mm.IsActive = 1 THEN 'Active' Else 'Cancelled' End
    FROM mrr_master mm
	--LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm						ON		sepm.Employee_ID		=		mm.Required_For_ID
	--LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER secm						ON		secm.Employee_ID		=		sepm.Employee_ID
	--LEFT JOIN SETUP_DEPARTMENT_MASTER sdm								ON		sdm.Department_ID		=		secm.Department_Id
	LEFT OUTER JOIN setup_supplier_master SSM							ON		SSM.Supplier_ID			=		mm.Required_For_ID		AND		mm.Required_For_Type = 'S'
	LEFT OUTER JOIN [PSL].dbo.SETUP_BRANCH_MASTER PSL					ON		PSL.Branch_ID			=		mm.Required_For_ID		AND		mm.Required_For_Type = 'B'
	LEFT OUTER JOIN [HHL].dbo.SETUP_BRANCH_MASTER HHL					ON		HHL.Branch_ID			=		mm.Required_For_ID		AND		mm.Required_For_Type = 'B'
	WHERE Issue_Request_ID = @Issue_Request_ID

	select @Quantity =  sum(Quantity),
		@TotalValue =	SUM(Quantity *  Unit_Price)
	from mrr_detail
	where 1=1
	and Issue_Request_ID = @Issue_Request_ID

	SELECT
		  ROW_NUMBER() OVER(ORDER BY ISIM.Item_ID) AS SNO,
		  ISIM.Item_ID,
		  Name AS Item_Name,
		  CAST(MRRD.Quantity AS DECIMAL(18,2)) AS Quantity,
		  MRRD.Unit_Price,
		  (MRRD.Quantity * MRRD.Unit_Price) AS Total_Price,
		  ISIM.Description,
		  CONVERT(VARCHAR(10),dbo.GET_ITEM_OB_QUANTITY(ISIM.Item_ID, 1, 'O', @StoreID , Getdate())) AS StockQty,
		  @Quantity TotalQty
		  ,@TotalValue totalValue,
		  ISIM.Measurement_Type,
		CASE WHEN ISIM.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END AS [StockNonStock],
		CASE WHEN ISIM.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END AS Serialized,
		CASE WHEN ISIM.IsPerishable = 1 THEN 'Yes' ELSE 'No' END AS Perishable		  
	FROM mrr_detail MRRD
	INNER JOIN INVENTORY_setup_item_master ISIM
	ON ISIM.Item_ID = MRRD.Item_ID
	WHERE Issue_Request_ID = @Issue_Request_ID
	ORDER BY ISIM.Name

	SELECT
		psam.User_ID ,
		sepm.User_ID as [Sent_To],
		CONVERT(datetime,[Send_Date],103) as [Sent_Date],
		[Sent_Comments]
	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_IR psam
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = psam.Sent_To 
	WHERE
		[Transaction_ID] = @Issue_Request_ID
		AND [Form_ID] = 159
		 And ActivityType_ID <> 18
	ORDER By Send_Date
	 
END
