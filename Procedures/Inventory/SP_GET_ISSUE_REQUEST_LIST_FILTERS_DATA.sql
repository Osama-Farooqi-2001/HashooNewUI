IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ISSUE_REQUEST_LIST_FILTERS_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ISSUE_REQUEST_LIST_FILTERS_DATA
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
   001       24-06-2018       ZA			  Created.
           
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_ISSUE_REQUEST_LIST_FILTERS_DATA]
@OriginType VARCHAR(1)
AS
BEGIN
	SELECT Issue_Request_ID AS ID, Transaction_ID FROM mrr_master
	ORDER BY 2

	SELECT ism.Item_ID, ism.Name AS Item_Name 
	FROM INVENTORY_setup_item_master ism
	WHERE Is_Active = 1
	ORDER BY 2

	SELECT User_ID,First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name AS Name
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER 
	WHERE IsActive = 1
	ORDER BY 2

	IF @OriginType = 'E'
	BEGIN
		SELECT Employee_ID AS ID,First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name AS Name
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		WHERE IsActive = 1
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
		ORDER BY 2
	END
END
