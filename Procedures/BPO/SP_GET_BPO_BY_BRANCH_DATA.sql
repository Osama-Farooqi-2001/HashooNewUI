IF OBJECTPROPERTY(OBJECT_ID('SP_GET_BPO_BY_BRANCH_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BPO_BY_BRANCH_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for getting selected branch preparedby Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       25-05-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_BPO_BY_BRANCH_DATA]
	
	@Branch_ID INT

AS

BEGIN

		SELECT DISTINCT SEPM.Employee_ID, SEPM.First_Name + '' + CASE WHEN SEPM.Middle_Name IS NULL OR SEPM.Middle_Name = '' THEN ' ' ELSE SEPM.Middle_Name END + '' + SEPM.Last_Name AS Employee_Name, SEPM.User_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM
		INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPOM ON BPOM.Created_By = SEPM.User_ID
		WHERE 1 = 1
		AND (SEPM.Branch_Id = @Branch_ID OR @Branch_ID = -1)
		ORDER BY Employee_Name

		SELECT DISTINCT BPOID.Item_ID, I.Name 
		FROM INVENTORY_setup_item_master I
		INNER JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID ON BPOID.Item_ID = I.Item_ID
		INNER JOIN BLANKET_PURCHASE_ORDER_MASTER BPOM ON BPOM.BPO_ID = BPOID.BPO_ID
		WHERE 1=1
		AND (BPOM.Branch_Id = @Branch_ID OR @Branch_ID = -1)
		ORDER BY Name
END