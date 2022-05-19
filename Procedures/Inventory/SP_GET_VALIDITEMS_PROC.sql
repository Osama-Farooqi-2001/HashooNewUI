IF OBJECTPROPERTY(OBJECT_ID('SP_GET_VALIDITEMS'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_VALIDITEMS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       10-19-2017      AA			  Created.   
   002		 21-03-2018		 ZA			  Validity To Check Branch as Well.               

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_VALIDITEMS]
(

		@VALIDITYDATE DATETIME
	,	@ItemID NVARCHAR(MAX)
	,	@EffectiveDate DATETIME
	,	@Branch_Id NVARCHAR(MAX)
	,	@Supplier_ID BIGINT
	,	@BPO_ID	INT

)
 
AS 

	DECLARE @BranchesList TABLE
	(
			 iSNo               INT IDENTITY(1,1)
		,    iBranchesName		NVARCHAR(MAX)
	)

	DECLARE @ItemList TABLE
	(
			 iSNo               INT IDENTITY(1,1)
		,    iItemID			NVARCHAR(MAX)
	)

	BEGIN

		INSERT INTO @BranchesList
            (
            iBranchesName
            )
        SELECT string 
            FROM Value_Split(@Branch_Id, ',')
        WHERE LEN (STRING) > 0
            OPTION (MAXRECURSION 0)    

		INSERT INTO @ItemList
            (
            iItemID
            )
        SELECT string 
            FROM Value_Split(@ItemID, ',')
        WHERE LEN (STRING) > 0
            OPTION (MAXRECURSION 0)  

	END

  
     SELECT CM.Catalog_ID
	 FROM SETUP_CATALOG_MASTER CM
	 INNER JOIN SETUP_CATALOG_ITEM_DETAIL cmd ON CM.Catalog_ID = cmd.Catalog_ID AND CM.Is_Active = 1
	 INNER JOIN SETUP_CATALOGUE_BRANCH_MAPPING BM ON CM.Catalog_ID = BM.Catalogue_ID
	 WHERE 1=1
	 --AND (Effective_Date between @EffectiveDate and @VALIDITYDATE OR Validity_Date between @VALIDITYDATE AND @EffectiveDate)
	 AND (Effective_Date BETWEEN @EffectiveDate and @VALIDITYDATE OR Validity_Date between @EffectiveDate AND @VALIDITYDATE)
	 AND cmd.Item_ID IN (SELECT iItemID FROM @ItemList)
	 AND CM.Supplier_ID = @Supplier_ID 
	 AND CMD.ItemIsActive =1
	 AND BM.Branch_ID IN (SELECT sbm.Branch_ID FROM @BranchesList bl
	 INNER JOIN SETUP_BRANCH_MASTER sbm ON bl.iBranchesName = sbm.Branch_Name)