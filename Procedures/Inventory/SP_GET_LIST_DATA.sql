IF OBJECTPROPERTY(OBJECT_ID('SP_GET_LIST_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_LIST_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to get List Details
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        09-12-2017       ZA  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_LIST_DATA]
	@Filter		varchar(250)
AS
BEGIN

IF @Filter != NULL OR @Filter != ''
BEGIN

	SELECT 
	STWM.Warehouse_ID AS ID,
	STWM.Branch_Id,
	STBM.Branch_Name,
	STWM.Warehouse_Name,
	STWM.Address1,
	STWM.Address2,
	STWM.Address3,
	STWM.Phone_No,
	STWM.Fax_No,
	CASE WHEN Make_Id = '' THEN '' ELSE ISNULL((SELECT First_Name + ' ' + ISNULL(Middle_Name,' ') + ' ' + Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID =  STWM.Make_Id),'') END AS Make_Id,
	STWM.Make_Date,
	CASE WHEN Edit_By = '' THEN '' ELSE ISNULL((SELECT First_Name + ' ' + ISNULL(Middle_Name,' ') + ' ' + Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID =  STWM.Edit_By),'') END AS Edit_By,
	STWM.Edit_Date,
	CASE WHEN STWM.IsActive = 1 THEN 'Yes' ELSE 'No' END AS IsActive
	FROM setup_warehouse_master STWM
	LEFT JOIN SETUP_BRANCH_MASTER STBM ON STWM.Branch_Id = STBM.Branch_Id
	WHERE 1=1
	AND STWM.Warehouse_Name LIKE '%'+@Filter+'%'
	ORDER BY 2
END

ELSE

BEGIN

	SELECT 
	STWM.Warehouse_ID AS ID,
	STWM.Branch_Id,
	STBM.Branch_Name,
	STWM.Warehouse_Name,
	STWM.Address1,
	STWM.Address2,
	STWM.Address3,
	STWM.Phone_No,
	STWM.Fax_No,
	CASE WHEN Make_Id = '' THEN '' ELSE ISNULL((SELECT First_Name + ' ' + ISNULL(Middle_Name,' ') + ' ' + Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID =  STWM.Make_Id),'') END AS Make_Id,
	STWM.Make_Date,
	CASE WHEN Edit_By = '' THEN '' ELSE ISNULL((SELECT First_Name + ' ' + ISNULL(Middle_Name,' ') + ' ' + Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID =  STWM.Edit_By),'') END AS Edit_By,
	STWM.Edit_Date,
	CASE WHEN STWM.IsActive = 1 THEN 'Yes' ELSE 'No' END AS IsActive

	FROM setup_warehouse_master STWM
	LEFT JOIN SETUP_BRANCH_MASTER STBM ON STWM.Branch_Id = STBM.Branch_Id
END

END