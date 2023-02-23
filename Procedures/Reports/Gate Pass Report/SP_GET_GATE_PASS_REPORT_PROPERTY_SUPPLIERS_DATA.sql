IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GATE_PASS_REPORT_PROPERTY_SUPPLIERS_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GATE_PASS_REPORT_PROPERTY_SUPPLIERS_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass Report Property & Suppliers Data By Required Type/Issue Type Value.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-03-2020       ZA			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GATE_PASS_REPORT_PROPERTY_SUPPLIERS_DATA]

@Required_Type	VARCHAR(2),
@User_ID		VARCHAR(50)

AS

BEGIN

	DECLARE @Branch_ID INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @User_ID)

	IF @Required_Type = 'S'
	BEGIN

		SELECT DISTINCT
		SSM.Supplier_ID AS ID
	,	Supplier_Name AS Name 
		FROM setup_supplier_master SSM
		INNER JOIN Gatepass_Master GPM ON GPM.Issue_To_ID = SSM.Supplier_ID AND GPM.Issue_Type = 'S'
		WHERE 1=1
		AND SSM.IsActive = 1
		AND GPM.Property_ID = @Branch_ID
		ORDER BY Supplier_Name

		SELECT DISTINCT
		ISIM.Item_ID
	,	ISIM.Name
		FROM Gatepass_Master GPM
		INNER JOIN Gatepass_Item_Detail GPID ON GPID.Gatepass_ID = GPM.Gatepass_ID
		INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = GPID.Item_ID AND ISIM.Is_Active = 1
		WHERE 1=1
		AND GPM.Property_ID = @Branch_ID

	END
	
	IF @Required_Type = 'B'
	BEGIN

		SELECT 
		Branch_ID AS ID
	,	Branch_Name AS Name  
		FROM [PSL].[dbo].[SETUP_BRANCH_MASTER]
		WHERE 1=1
		AND IsActive = 1

		UNION

		SELECT 
		Branch_ID AS ID
	,	Branch_Name AS Name  
		FROM [HHL].[dbo].[SETUP_BRANCH_MASTER]
		WHERE 1=1
		AND IsActive = 1
		ORDER BY Branch_Name


		SELECT DISTINCT
		ISIM.Item_ID
	,	ISIM.Name
		FROM Gatepass_Master GPM
		INNER JOIN Gatepass_Item_Detail GPID ON GPID.Gatepass_ID = GPM.Gatepass_ID
		INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = GPID.Item_ID AND ISIM.Is_Active = 1
		WHERE 1=1
		AND GPM.Property_ID = @Branch_ID

	END
	IF @Required_Type = 'O'
	BEGIN

		SELECT DISTINCT
		sgodm.Gatepass_Other_Detail_ID AS ID
	,	sgodm.Gatepass_Other_Detail AS Name 
		FROM SETUP_GATEPASS_OTHER_DETAIL_MASTER sgodm
		INNER JOIN Gatepass_Master GPM ON GPM.Issue_To_ID = sgodm.Gatepass_Other_Detail_ID AND GPM.Issue_Type = 'O'
		WHERE 1=1
		AND sgodm.Is_Active = 1
		AND GPM.Property_ID = @Branch_ID
		ORDER BY Gatepass_Other_Detail

	END
	
END
