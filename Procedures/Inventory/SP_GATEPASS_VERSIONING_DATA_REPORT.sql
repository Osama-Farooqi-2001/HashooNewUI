IF OBJECTPROPERTY(OBJECT_ID('SP_GATEPASS_VERSIONING_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATEPASS_VERSIONING_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to GP Versioning Report Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-10-2023       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GATEPASS_VERSIONING_DATA_REPORT]

	@TransactionId			NVARCHAR(50)

AS
BEGIN


	;WITH DATA AS
	(
		SELECT
		MRDH.Item_ID AS [Article ID]
	,	INV.Name AS [Item / Article Name]
	,	MRDH.Description AS [Description]
	,	ISNULL(MRDH.Quantity,0.00) AS Quantity
	,	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS [Last Modified By]
	,	MRDH.ModifiedDate AS [Last Modified Date]
	,	MRDH.Justification AS [Reason/Justification]
		FROM 

		Gatepass_Item_Detail_History MRDH
		
		INNER JOIN	Gatepass_Master mrr ON MRDH.Gatepass_ID = mrr.Gatepass_ID
		INNER JOIN	INVENTORY_setup_item_master INV ON INV.Item_ID = MRDH.Item_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON MRDH.ModifiedBy = SEPM.Employee_ID

		WHERE 1=1

		AND (mrr.Transaction_ID LIKE '%'+@TransactionId+'%' OR @TransactionId = '-1' OR @TransactionId IS NULL)

		)

		SELECT * 
		FROM DATA dd 
						
		ORDER BY [Item / Article Name] ASC

END