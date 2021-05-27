IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PRCLONE_ISSUE_REQUEST_BY_ITEM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PRCLONE_ISSUE_REQUEST_BY_ITEM
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Search PR Clone By Item.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_PRCLONE_ISSUE_REQUEST_BY_ITEM]
(	
	@IR_ID INT
)
 
AS
BEGIN --1

	SELECT

	CONVERT(VARCHAR(40), MR.Material_Required_Date, 103) AS Material_Required_Date
,	MR.Required_For_Type
,	CASE WHEN MR.Required_For_Type = 'D'
		 THEN (SELECT Name FROM SETUP_DEPARTMENT_MASTER WHERE 1=1 AND Department_ID = (SELECT Required_For_ID FROM mrr_master WHERE Issue_Request_ID = @IR_ID AND Required_For_Type = 'D'))
	WHEN MR.Required_For_Type = 'E'
		 THEN (SELECT First_Name + ' ' + Middle_Name + ' ' + Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND Employee_ID = (SELECT Required_For_ID FROM mrr_master WHERE Issue_Request_ID = @IR_ID AND Required_For_Type = 'E')) END Required_For_Name
,	MR.Required_For_ID
,	MR.Meal_Period_ID
,	MR.Meal_Type_ID
,	MR.Comments

	FROM mrr_master MR
	
	WHERE 1=1
	AND MR.Issue_Request_ID = @IR_ID


 	SELECT
	ROW_NUMBER() OVER( ORDER BY MRID.ID ASC) AS SNO
,	MRID.ID
,	ISIM.Expenditure_Type_ID AS ItemType
,	MRID.Item_ID
,	ISIM.Name AS Item_Name
,	IMST.Measurment_Type_Name AS Measurement_Type
,	ISIM.Description
,	MRID.Quantity
,	0 AS StockQty

	FROM mrr_master MRM
	INNER JOIN mrr_detail MRID ON MRM.Issue_Request_ID = MRID.Issue_Request_ID

	--LEFT JOIN SETUP_CATEGORY_MASTER SCM ON amrm.Category_ID = SCM.Category_ID
	LEFT JOIN INVENTORY_setup_item_master ISIM ON MRID.Item_ID = ISIM.Item_ID
	LEFT JOIN SETUP_ITEM_MEASURMENT_TYPE IMST ON ISIM.Measurement_Type = IMST.Measurment_Type_Name
	LEFT JOIN SETUP_EXPENDITURE_TYPE ET ON ISIM.Expenditure_Type_ID = ET.Expenditure_Type_ID
	WHERE 1=1

	AND MRID.Issue_Request_ID =  @IR_ID

END --1