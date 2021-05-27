IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ISSUE_REQUEST_ORIGIN_TYPE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ISSUE_REQUEST_ORIGIN_TYPE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure For getting filters data of issue request list.
AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       14-12-2018       ZA			  Created.
           
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ISSUE_REQUEST_ORIGIN_TYPE_DATA]
	@OriginType VARCHAR(2)
,	@User_ID	VARCHAR(25)
AS
BEGIN

		SELECT DISTINCT SEPM.User_ID, SEPM.First_Name + ' ' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name AS Name
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN ISSUE_MASTER GPM ON GPM.Make_ID = SEPM.User_ID
		WHERE 1=1
		AND GPM.Is_Active = 1
		AND SEPM.IsActive = 1
		ORDER BY 2

		IF @OriginType = 'E'
		BEGIN

			SELECT SEPM.User_ID,Employee_ID AS ID,First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name AS Name
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
			WHERE IsActive = 1
			AND Branch_Id = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID)
			ORDER BY 2

		END
		ELSE IF @OriginType = 'D'
		BEGIN

			SELECT DISTINCT DM.Department_ID AS ID, Name AS Name 
			FROM SETUP_DEPARTMENT_MASTER DM
			INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER ECM ON ECM.Department_Id = DM.Department_ID
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = ECM.Employee_ID AND EPM.IsActive = 1
			WHERE DM.IsActive = 1
			AND EPM.Branch_Id = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID)
			ORDER BY 2 DESC

		END
		ELSE IF @OriginType = 'S'
		BEGIN

			SELECT 
			Supplier_ID AS id
		,	supplier_Name AS name 
			FROM setup_supplier_master  
			ORDER BY 2

		END
		ELSE IF @OriginType = 'B'
		BEGIN

			SELECT 
			Branch_ID AS id
		,	Branch_Name AS name 
			FROM [PSL].dbo.SETUP_BRANCH_MASTER  

			UNION

			SELECT
			Branch_ID AS id
		,	Branch_Name AS name 
			FROM [HHL].[dbo].SETUP_BRANCH_MASTER

			WHERE 1=1

			AND IsActive = 1

			ORDER BY 2
		END
END
