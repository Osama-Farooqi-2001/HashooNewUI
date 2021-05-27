IF OBJECTPROPERTY(OBJECT_ID('SP_ARTICLE_OPENING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ARTICLE_OPENING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Article Opening get data on load.

MO = MUHAMMAD OWAIS


<ChangeLog>
Change No:   Date:          Author:	 Description:                          
_________    ___________    _______  _____________________________________
  001        28-02-2019       MO	 Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ARTICLE_OPENING_GET_DATA]
@Article_Request_ID bigint
AS
BEGIN

	SELECT 
		  AOM.Article_Request_ID
		 ,AOM.Transaction_ID
		 ,SBM.Branch_Name AS Property
		 ,SBM.Branch_ID AS Property_ID
		 ,SDM.Department_ID AS Department_ID
		 ,SDM.Name AS Department
		 ,AOM.Effective_Date AS Effective_Date
		 ,SEPM.User_ID AS Make_User_ID
		 ,(SEPM.First_Name + ' ' + ISNULL(NULLIF (SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name) AS Make_Name
		 ,SEPM.Employee_ID AS Make_Emp_ID
		 ,AOM.Prepared_Date AS Make_Date
		 ,SEPM6.User_ID AS Modified_User_ID
		 ,(SEPM6.First_Name + ' ' + ISNULL(NULLIF (SEPM6.Middle_Name, '') + ' ', '') + '' + SEPM6.Last_Name) AS Modified_Name
		 ,SEPM6.Employee_ID AS Modified_Emp_ID
		 ,AOM.Modified_Date AS Modified_Date
		 ,SEPM2.Employee_ID AS Approved1_By_ID
		 ,(SEPM2.First_Name + ' ' + ISNULL(NULLIF (SEPM2.Middle_Name, '') + ' ', '') + '' + SEPM2.Last_Name) AS Approved1_By_Name
		 ,SEPM2.User_ID AS Approved1_By_User_ID
		 ,AOM.Approved1_Date AS Approved1_Date
		 ,SEPM3.Employee_ID AS Approved2_By_ID
		 ,(SEPM3.First_Name + ' ' + ISNULL(NULLIF (SEPM3.Middle_Name, '') + ' ', '') + '' + SEPM3.Last_Name) AS Approved2_By_Name
		 ,SEPM3.User_ID AS Approved2_By_User_ID
		 ,AOM.Approved2_Date AS Approved2_Date
		 ,SEPM4.Employee_ID AS Approved3_By_ID
		 ,(SEPM4.First_Name + ' ' + ISNULL(NULLIF (SEPM4.Middle_Name, '') + ' ', '') + '' + SEPM4.Last_Name) AS Approved3_By_Name
		 ,SEPM4.User_ID AS Approved3_By_User_ID
		 ,AOM.Approved3_Date AS Approved3_Date
		 ,SEPM5.Employee_ID AS Approved4_By_ID
		 ,(SEPM5.First_Name + ' ' + ISNULL(NULLIF (SEPM5.Middle_Name, '') + ' ', '') + '' + SEPM5.Last_Name) AS Approved4_By_Name
		 ,SEPM5.User_ID AS Approved4_By_User_ID
		 ,AOM.Approved4_Date AS Approved4_Date
		 ,ISNULL(AOM.LastApproved, 0) AS LastApproved
		 ,ISNULL(AOM.IsApproved_1, 0) AS IsApproved_1
		 ,ISNULL(AOM.IsApproved_2, 0) AS IsApproved_2
		 ,ISNULL(AOM.IsApproved_3, 0) AS IsApproved_3
		 ,ISNULL(AOM.IsApproved_4, 0) AS IsApproved_4
		 ,Designation_Approval_1 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									WHERE 1 = 1 AND SEPM2.Employee_ID = ssm.Employee_ID)
		 ,Designation_Approval_2 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									WHERE 1=1 AND SEPM3.Employee_ID = ssm.Employee_ID)
	     ,Designation_Approval_3 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									WHERE 1=1 AND SEPM4.Employee_ID = ssm.Employee_ID)
		 ,Designation_Approval_4 = (SELECT stm.Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER stm 
									INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ssm
									ON stm.F_Code = ssm.F_Code
									WHERE 1=1 AND SEPM5.Employee_ID = ssm.Employee_ID)
		 ,Active = AOM.IsActive
    FROM ARTICLE_OPENING_MASTER AOM
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = AOM.Prepared_By
	INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.Employee_ID = SEPM.Employee_ID
	LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM6 ON SEPM6.Employee_ID = AOM.Modified_By
	INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = AOM.Property_ID
	INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
	LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = AOM.Approved1_By
	LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM3 ON SEPM3.Employee_ID = AOM.Approved2_By
	LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM4 ON SEPM4.Employee_ID = AOM.Approved3_By
	LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM5 ON SEPM5.Employee_ID = AOM.Approved4_By
	WHERE   1 = 1
			AND AOM.Article_Request_ID = @Article_Request_ID
			
	SELECT
		Article_Request_Detail_ID AS UniqueID
	   ,SCMM.Category_ID AS Over_Group_ID
	   ,SCMM.Category_Name AS Over_Group
	   ,SCM.Category_ID AS Major_Group_ID
	   ,SCM.Category_Name AS Major_Group
	   ,CM.Category_ID AS Item_Group_ID
	   ,CM.Category_Name AS Item_Group
	   ,ISIM.Item_ID AS Item_ID
	   ,Article_Name
	   ,AOD.Description
	   ,SIMT.Measurment_Type_ID AS UoM_ID 
	   ,SIMT.Measurment_Type_Name AS UoM
	   ,SETT.Expenditure_Type_ID AS Exp_Type_ID
	   ,SETT.Expenditure_Type_Name AS Exp_Type
	   ,AOD.Item_Type AS Item_Type_ID
	   ,(CASE WHEN AOD.Item_Type = 'L' THEN 'Local' ELSE 'Imported' END) AS Item_Type
	   ,(CASE WHEN Perishable = 1 THEN 'Yes' ELSE 'No' END) AS Perishable
	   ,(CASE WHEN Most_Frequent = 1 THEN 'Yes' ELSE 'No' END) AS Most_Frequent
	   ,(CASE WHEN Serialized = 1 THEN 'Yes' ELSE 'No' END) AS Serialized
	   ,(CASE WHEN ISNULL(AOD.Is_Store_Item, 0) = 1 THEN 'Yes' ELSE 'No' END) AS Is_Store_Item  
	FROM ARTICLE_OPENING_DETAIL AOD
	INNER JOIN ARTICLE_OPENING_MASTER AOM ON AOM.Article_Request_ID = AOD.Article_Request_ID
	INNER JOIN SETUP_CATEGORY_MASTER SCMM ON SCMM.Category_ID = Over_Group_ID
	INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = Major_Group_ID
	INNER JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = Item_Group_ID
	LEFT OUTER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Category_ID = CM.Category_ID AND AOM.LastApproved = 1 AND AOD.Article_Name = ISIM.Name
	INNER JOIN SETUP_ITEM_MEASURMENT_TYPE SIMT ON SIMT.Measurment_Type_ID = AOD.Unit_Of_Measurement
	INNER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = AOD.Expense_Type
	WHERE 1 = 1
		  AND AOD.Article_Request_ID = @Article_Request_ID
		  ORDER BY Article_Name ASC


		  SELECT 
			PSAM.User_ID ,
			SEPM.User_ID AS [Sent_To],
			CONVERT(datetime,[Send_Date],103) AS [Sent_Date],
			[Sent_Comments]
			FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To 
			WHERE
			[Transaction_ID] = @Article_Request_ID
			AND [Form_ID] = 335
			And ActivityType_ID <> 18
		 ORDER By Send_Date
END
