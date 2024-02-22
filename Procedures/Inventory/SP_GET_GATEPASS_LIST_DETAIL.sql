IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GATEPASS_LIST_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GATEPASS_LIST_DETAIL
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
	ISNULL(GID.Item_ID, GPA.SubArticleId)				AS		Item_ID
,	ISNULL(INV.Name, GPA.SubArticleName)				AS		[Item/Article Name]
,	ISNULL(GID.Description,'')							AS		[Description]
,	CONVERT(DECIMAL(18,2), ISNULL(Quantity,0.00))		AS		[Quantity]
,   CASE WHEN GPM.Is_Returnable = 1 THEN CONVERT(DECIMAL(18,2),ISNULL(GID.Pre_Receive_Quantity,0.00)) ELSE 0.00 END	AS ReceivedQuantity
,   CASE WHEN GPM.Is_Returnable = 1 THEN CONVERT(DECIMAL(18,2),ISNULL(GID.ReceivedQuantity,0.00)) ELSE 0.00 END AS ReceiveQuantity													 
,	CASE WHEN GPM.Is_Returnable = 1 THEN CONVERT(DECIMAL(18,2), GID.Quantity) - CONVERT(DECIMAL(18,2),ISNULL(GID.Pre_Receive_Quantity,0)) ELSE 0.00 END AS BalanceQuantity
,	ISNULL(INV.Measurement_Type,GPA.SubUoM)				AS		UOM
	FROM Gatepass_Item_Detail GID
	INNER JOIN Gatepass_Master GPM ON GPM.Gatepass_ID = GID.Gatepass_ID
	LEFT JOIN INVENTORY_setup_item_master INV ON INV.Item_ID= GID.Item_ID
	LEFT JOIN GatePassArticles GPA ON GPA.SubArticleId = GID.Item_ID
	WHERE 1=1
	AND GID.Gatepass_ID = @GatePass_ID

END