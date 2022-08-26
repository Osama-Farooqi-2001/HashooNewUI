IF OBJECTPROPERTY(OBJECT_ID('SP_ISSUE_MASTER_ON_EDIT_STARTUP_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_MASTER_ON_EDIT_STARTUP_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get on Edit Issue Master Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       05-07-2022       ZA			Created.
                
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ISSUE_MASTER_ON_EDIT_STARTUP_DATA]
	@Transaction_ID Nvarchar(50)
AS 
	 
	 
	DECLARE @branch_ID int
	 
	SELECT @branch_ID = Branch_Id
	FROM ISSUE_MASTER
	where Transaction_ID = @Transaction_ID

	SELECT Distinct * 
	From INVENTORY_setup_form_master SFM
	WHERE SFM.Type = 5 and Is_Active=1
	order by 1

	Select Warehouse_ID id,Warehouse_Name name 
	from setup_warehouse_master
	where branch_id =  @branch_ID 
	order by 2 

 
SELECT [USER_ID],First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name AS EMP_Name
	FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
	WHERE IsActive=1 And USER_ID in (select distinct User_ID from SECURITY_EMPLOYEE_ROLES SER
	INNER JOIN SECURITY_ROLE_RIGHTS SRR
	ON SER.ROLE_ID = SRR.ROLE_ID
	INNER JOIN SECURITY_FORMS SFM 
	ON SRR.Form_ID=SFM.Form_ID and SFM.Form_Name = 'Issue'
	WHERE (Can_View=1 OR Can_Prepare_By =1 OR 
	Can_Change_Status_By=1 OR Can_Check_By=1 ))
	ORDER BY First_Name + ' ' + Last_Name ;
	
	
	Select N.Item_Nature as Item_Nature ,N.Item_Nature_ID as  Item_Nature_ID
	From SETUP_ITEM_NATURE_MASTER N

	SELECT 
	Meal_Period_ID,
	Meal_Period
	FROM Meal_Period_Master

	SELECT 
	Meal_Type_ID,
	Meal_Type
	FROM Meal_Type

	SELECT DISTINCT
	Name AS Depart_Name,
	sdm.Department_ID AS Depart_ID
	FROM SETUP_DEPARTMENT_MASTER sdm
	INNER JOIN ISSUE_MASTER IM ON im.Issue_ID=  sdm.Department_ID and im.Issue_Type= 'D'		
	WHERE 1 = 1
	AND sdm.IsActive = 1 
	AND IM.Branch_Id= @branch_ID
	ORDER BY Name

	SELECT Expenditure_Type_ID,Expenditure_Type_Name
	FROM SETUP_EXPENDITURE_TYPE

	SELECT distinct
	Supplier_ID AS ID,
	Supplier_Name AS Name
	FROM setup_supplier_master ssm
	inner join RECEIPT_MASTER rm on rm.Origin_ID = ssm.Supplier_ID
	WHERE 1=1
	AND IsActive = 1
	and rm.Branch_ID = @branch_ID
	AND User_ID IS NOT NULL
	ORDER BY Supplier_Name ASC

	SELECT 
	Branch_ID AS ID,
	Branch_Name AS Name
	FROM [HHL].dbo.SETUP_BRANCH_MASTER
	WHERE 1=1
	AND IsActive = 1

	UNION

	SELECT 
	Branch_ID AS ID,
	Branch_Name AS Name
	FROM [PSL].dbo.SETUP_BRANCH_MASTER
	WHERE 1=1
	AND IsActive = 1

	ORDER BY Branch_Name ASC

	SELECT @branch_ID AS Branch_Id
 
 	SELECT DISTINCT
	Name AS Depart_Name,
	sdm.Department_ID AS Depart_ID
	FROM SETUP_DEPARTMENT_MASTER sdm	
	WHERE 1 = 1
	AND sdm.IsActive = 1 
	ORDER BY Name

