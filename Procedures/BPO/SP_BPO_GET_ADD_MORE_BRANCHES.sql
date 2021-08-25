IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_GET_ADD_MORE_BRANCHES'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_GET_ADD_MORE_BRANCHES
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- 
AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       08-07-2021      ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_GET_ADD_MORE_BRANCHES] 
 
 @BPO_ID NVARCHAR(30)

AS 
		DECLARE @BPOID INT = (SELECT BPO_ID FROM BLANKET_PURCHASE_ORDER_MASTER WHERE Transaction_ID = @BPO_ID)

		DECLARE @CatalogueBranches TABLE
		(
			iSNo					INT IDENTITY(1,1)
		,	iCatalogueBranches		INT
		)

		INSERT INTO @CatalogueBranches
		(
			iCatalogueBranches
		)

		SELECT
		DISTINCT CBM.Branch_ID
		FROM SETUP_CATALOGUE_BRANCH_MAPPING CBM
		INNER JOIN SETUP_CATALOG_MASTER CM ON CM.Catalog_ID = CBM.Catalogue_ID
		WHERE 1=1
		AND CM.BPO_ID = @BPOID

		SELECT 
		Branch_ID
	,	Branch_Name 
		FROM SETUP_BRANCH_MASTER
		WHERE 1=1
		AND IsActive = 1
		AND Branch_ID NOT IN (SELECT iCatalogueBranches FROM @CatalogueBranches)
		ORDER BY 2			