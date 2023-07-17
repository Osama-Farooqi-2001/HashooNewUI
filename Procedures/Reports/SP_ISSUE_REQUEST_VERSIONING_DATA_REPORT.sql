IF OBJECTPROPERTY(OBJECT_ID('SP_ISSUE_REQUEST_VERSIONING_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_REQUEST_VERSIONING_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to IR Versioning Report Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       09-06-2023       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ISSUE_REQUEST_VERSIONING_DATA_REPORT]

	@IRTransactionID			NVARCHAR(50)

AS
BEGIN


	;WITH DATA AS
	(
		SELECT
		MRDH.Item_ID AS [Article ID]
	,	INV.Name AS [Item / Article Name]
	,	MRDH.Description AS [Description]
	,	ISNULL(MRDH.Quantity,0.00) AS Quantity
	,	ISNULL(MRDH.Unit_Price,0.00) AS [Unit Price]
	,	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS [Last Modified By]
	,	MRDH.Modified_Date AS [Last Modified Date]
	,	MRDH.Justification AS [Reason/Justification]
		FROM 

		mrr_detail_history MRDH
		
		INNER JOIN	mrr_master mrr ON MRDH.Issue_Request_ID = mrr.Issue_Request_ID
		INNER JOIN	INVENTORY_setup_item_master INV ON INV.Item_ID = MRDH.Item_ID
		INNER JOIN	SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON MRDH.Modified_By = SEPM.User_ID

		WHERE 1=1

		AND (mrr.Transaction_ID LIKE '%'+@IRTransactionID+'%' OR @IRTransactionID = '-1' OR @IRTransactionID IS NULL)

		)


		SELECT * 
		FROM DATA dd 
						
		ORDER BY [Item / Article Name] ASC

END