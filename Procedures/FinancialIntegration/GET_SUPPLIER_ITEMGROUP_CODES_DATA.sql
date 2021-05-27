IF OBJECTPROPERTY(OBJECT_ID('GET_SUPPLIER_ITEMGROUP_CODES_DATA'), N'IsProcedure') = 1
DROP PROCEDURE GET_SUPPLIER_ITEMGROUP_CODES_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- FOR CHECKING SUPPLIER & ITEM GROUP CODES.

AA = AZHAR AYOUB
ZU = ZUHAIR ALI

<ChangeLog>

Change No:		Date:          Author:		Description:                          
_________		___________    _______		_____________________________________
  001			12-09-2020       ZU			Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[GET_SUPPLIER_ITEMGROUP_CODES_DATA] 
(
	@Transaction_ID AS NVARCHAR(MAX)
)
AS
BEGIN

				DECLARE @Trunsaction_ID Table
				(
						iSNo               INT IDENTITY(1,1)
				,		iTrunsaction_ID    NVARCHAR(250)
					 
				)							 

				INSERT INTO @Trunsaction_ID
				(

				iTrunsaction_ID
						 
				)
				SELECT string
				FROM Value_Split(@Transaction_ID, ',')
				WHERE LEN (STRING) > 0
				OPTION (MAXRECURSION 0)

				SELECT STRING_AGG(SSM.Supplier_Name,', ') WITHIN GROUP (ORDER BY SSM.Supplier_Name) AS Supplier_Name
				FROM setup_supplier_master SSM
				 
				WHERE 1=1
				AND SSM.Supplier_ID IN (SELECT Origin_ID FROM RECEIPT_MASTER WHERE Origin_Type = 'S' AND Transaction_ID IN (SELECT iTrunsaction_ID FROM @Trunsaction_ID))
				AND (SSM.COA_ID IS NULL OR SSM.COA_ID = '')

				SELECT STRING_AGG(SDM.Name,', ') WITHIN GROUP (ORDER BY SDM.Name) AS Department_Name
				FROM SETUP_DEPARTMENT_MASTER SDM
			 
				WHERE 1=1
				AND SDM.Department_ID IN (SELECT Issue_ID FROM ISSUE_MASTER WHERE Issue_Type = 'D' AND Transaction_ID IN (SELECT iTrunsaction_ID FROM @Trunsaction_ID))
				AND (SDM.DeptCode IS NULL OR SDM.DeptCode = '')
END