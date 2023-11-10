IF OBJECTPROPERTY(OBJECT_ID('SP_HISTORY_GATE_PASS_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_HISTORY_GATE_PASS_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass Data.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       23-10-2023       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_HISTORY_GATE_PASS_DATA]

	@Gatepass_ID bigint
,	@Employee_ID int

AS

BEGIN
	

			--note please do not shuffle the sequence and let it same as user defined table type
			SELECT
			ROW_NUMBER() OVER(ORDER BY ISNULL(ISIM.Item_ID,GPA.SubArticleId)) AS SNO,
			ISNULL(ISIM.Item_ID,GPA.SubArticleId) AS Item_ID,
			ISNULL(Name,GPA.SubArticleName) AS Item_Name,
			GPID.Serial_No,
			CAST(GPID.Quantity AS INT) AS Quantity,
			CAST(GPID.IssueQuantity AS INT) AS IssueQuantity,
			GPID.Is_IN,
			GPID.IN_ID,
			GPID.Description,	
			ISNULL(ISIM.Measurement_Type,GPA.SubUoM) AS Measurement_Type
			FROM Gatepass_Item_Detail_History GPID
			LEFT JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = GPID.Item_ID
			LEFT JOIN GatePassArticles GPA ON GPA.SubArticleId = GPID.Item_ID	
			WHERE 1=1
			AND	Gatepass_ID = @Gatepass_ID			
			AND IsCheckOutUpdate = 1
	
END