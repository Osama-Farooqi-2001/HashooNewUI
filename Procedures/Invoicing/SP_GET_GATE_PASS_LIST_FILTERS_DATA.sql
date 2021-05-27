IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GATE_PASS_LIST_FILTERS_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GATE_PASS_LIST_FILTERS_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure For getting filters data of gate pass list.
AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-07-2018       ZA			  Created.
           
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GATE_PASS_LIST_FILTERS_DATA]
@OriginType VARCHAR(2),
@User_ID nvarchar(50)
AS
BEGIN

		DECLARE @Property_ID INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID)

		SELECT 
		Gatepass_ID AS ID
	,	Transaction_ID FROM Gatepass_Master
		WHERE 1=1
		AND Is_Active = 1
		AND Property_ID = @Property_ID
		ORDER BY 2

		SELECT DISTINCT gpd.Item_ID, ism.Name AS Item_Name 
		FROM INVENTORY_setup_item_master ism
		INNER JOIN Gatepass_Item_Detail gpd ON gpd.Item_ID = ism.Item_ID
		INNER JOIN Gatepass_Master GPM ON GPM.Gatepass_ID = gpd.Gatepass_ID
		WHERE 1=1
		AND ism.Is_Active = 1
		AND GPM.Property_ID = @Property_ID
		ORDER BY 2

		SELECT DISTINCT SEPM.User_ID, SEPM.First_Name + ' ' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name AS Name
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN Gatepass_Master GPM ON GPM.Created_By_ID = SEPM.Employee_ID
		WHERE 1=1
		AND GPM.Is_Active = 1
		AND SEPM.IsActive = 1
		AND SEPM.Branch_Id = @Property_ID
		AND GPM.Property_ID = @Property_ID
		ORDER BY 2

		IF @OriginType = 'E'
		BEGIN
			SELECT SEPM.User_ID,Employee_ID AS ID,First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name AS Name
			FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
			WHERE IsActive = 1
			AND SEPM.Branch_Id = @Property_ID
			ORDER BY 2
		END
		ELSE IF @OriginType = 'D'
		BEGIN
			SELECT Department_ID AS ID,Name AS Name 
			FROM SETUP_DEPARTMENT_MASTER
			WHERE IsActive = 1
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
			FROM setup_Branch_master  

			UNION

			SELECT
			Branch_ID AS id
		,	Branch_Name AS name 
			FROM [HHL].[dbo].setup_Branch_master  
			ORDER BY 2
		END
END
