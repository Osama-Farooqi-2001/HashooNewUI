IF OBJECTPROPERTY(object_id('SP_GET_GATEPASS_LIST_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE [SP_GET_GATEPASS_LIST_DETAIL]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       10-19-2017      AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GATEPASS_LIST_DETAIL]
(
   @GatePass_ID as bigint
  
)
AS
BEGIN
 
	SELECT 
	ISNULL(GID.Item_ID, GPA.SubArticleId) AS Item_ID
,	ISNULL(INV.Name, GPA.SubArticleName) as Description
,	Quantity
,	ISNULL(INV.Measurement_Type,GPA.SubUoM) AS UOM
	FROM Gatepass_Item_Detail GID
	LEFT JOIN INVENTORY_setup_item_master INV ON INV.Item_ID= GID.Item_ID
	LEFT JOIN GatePassArticles GPA ON GPA.SubArticleId = GID.Item_ID
	WHERE 1=1
	AND Gatepass_ID = @GatePass_ID

END