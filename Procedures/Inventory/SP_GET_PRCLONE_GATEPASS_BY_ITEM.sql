IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PRCLONE_GATEPASS_BY_ITEM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PRCLONE_GATEPASS_BY_ITEM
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
   001       12-12-2023       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_PRCLONE_GATEPASS_BY_ITEM]
(	
	@GPID			INT
)
 
AS
BEGIN --1

	SELECT

	GPM.Issue_Type AS Required_For_Type
,	CASE WHEN GPM.Issue_Type = 'S'
		 THEN (SELECT Supplier_Name FROM setup_supplier_master WHERE 1=1 AND Supplier_ID = (SELECT Issue_To_ID FROM Gatepass_Master WHERE Gatepass_ID = @GPID AND Issue_Type = 'S'))
	WHEN GPM.Issue_Type = 'O'
		 THEN (SELECT Gatepass_Other_Detail FROM SETUP_GATEPASS_OTHER_DETAIL_MASTER WHERE Gatepass_Other_Detail_ID = (SELECT Issue_To_ID FROM Gatepass_Master WHERE Gatepass_ID = @GPID AND Issue_Type = 'O'))
	WHEN GPM.Issue_Type = 'B'
		 THEN (SELECT Branch_Name FROM SETUP_BRANCH_MASTER WHERE 1=1 AND Branch_ID = (SELECT Issue_To_ID FROM Gatepass_Master WHERE Gatepass_ID = @GPID AND Issue_Type = 'B')) END Required_For_Name
,	GPM.Issue_To_ID
,	GPM.Expected_Return_Date
,	GPM.Is_Returnable
,	ISNULL(GPM.TotalAmount,0.00) AS TotalAmount
,	GPM.Gatepass_Instructions
,	SDM.Department_ID AS RequestForDepartmentId
,	SDM.Name AS RequestForDepartmentName
,	GPM.Gatepass_Reason_ID
,	GPRM.Gatepass_Reason
	FROM Gatepass_Master GPM
	INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = GPM.RequestForDepartment
	INNER JOIN SETUP_GATEPASS_REASON_MASTER GPRM ON GPRM.Gatepass_Reason_ID = GPM.Gatepass_Reason_ID
	WHERE 1=1
	AND GPM.Gatepass_ID = @GPID


 	SELECT
	ROW_NUMBER() OVER( ORDER BY MRID.Gatepass_Item_Detail_ID ASC) AS SNO
,	ISNULL(MRID.Item_ID, GPA.SubArticleId) AS Item_ID
,	ISNULL(ISIM.Name,GPA.SubArticleName) AS Item_Name
,	'' AS Serial_No
,	CONVERT(DECIMAL(18,2),MRID.Quantity) AS Quantity
,	CONVERT(DECIMAL(18,2),MRID.Quantity) AS IssueQuantity
,	0.00 AS Pre_Receive_Quantity
,	0.00 AS ReceivedQuantity
,	'False' AS Is_IN
,	'' AS IN_ID
,	ISNULL(MRID.Description,ISIM.Description) AS [Description]
,	0.00 AS Balance_Quantity
,	ISNULL(ISIM.Measurement_Type,GPA.SubUoM) AS Measurement_Type

	FROM Gatepass_Master MRM
	INNER JOIN Gatepass_Item_Detail MRID ON MRM.Gatepass_ID = MRID.Gatepass_ID
	LEFT JOIN INVENTORY_setup_item_master ISIM ON MRID.Item_ID = ISIM.Item_ID
	LEFT JOIN GatePassArticles GPA ON GPA.SubArticleId = MRID.Item_ID
	WHERE 1=1

	AND MRID.Gatepass_ID =  @GPID

END --1