IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_GET_ITEM_DETAIL_ITEM_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_GET_ITEM_DETAIL_ITEM_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

Description / Purpose: 

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-03-2021       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_GET_ITEM_DETAIL_ITEM_ID]
(
	
	@p_ItemIDs					NVARCHAR(MAX) 
 ,	@p_BPO_ID					INT

)
 
AS
	BEGIN --1
	       DECLARE @CheckedValue int = 0,@COunt int
	
		   DECLARE @ItemsList TABLE
						(
								 iSNo               INT IDENTITY(1,1)
							,    iItemID            NVARCHAR(MAX)
						)
		

				INSERT INTO @ItemsList
                (
                iItemID
                )
				SELECT string 
                FROM Value_Split(@p_ItemIDs, ',')
				WHERE LEN (STRING) > 0
                OPTION (MAXRECURSION 0)   

	   --         IF EXISTS
				--		   (	
				--				SELECT 1
				--				FROM Inventory_setup_Item_master D
				--				WHERE 1=1
				--				AND D.Item_ID IN (SELECT iItemID FROM @ItemsList)
				--		   )
			   
				--	 BEGIN
				--	  SET @CheckedValue = 1
				--	 END
				--ELSE
				--	 BEGIN
				--	  SET @CheckedValue = 0
				--	 END
	    
		  BEGIN

		  		SELECT
					  		SNO						=	0
						,	BPO_Detail_ID			=	0
						,	Item_ID					=	scm.Item_ID
						,	Item_Name				=	scm.Name
						,	Measurement_Type		=	scm.Measurement_Type
						,	Description				=	scm.Description
						,	Expenditure_Type		=	see.Expenditure_Type_Name
						,	Stock_Item				=	CASE WHEN scm.Is_Store_Item = 1 THEN 'Stock' ELSE 'Direct' END					
						,	Is_Perishable			=	CASE WHEN scm.IsPerishable = 1 THEN 'Yes' ELSE 'No' END
						,	Is_Serialized			=	CASE WHEN scm.Is_Serialized = 1 THEN 'Yes' ELSE 'No' END						
						,	Unit_Price				=	ISNULL(BPOID.Unit_Price,0.00)
						,	TAT_Days				=	ISNULL(BPOID.TAT_Days,0.00)
						,	Is_Active				=	'Yes'
						FROM Inventory_setup_Item_master scm						
						LEFT JOIN SETUP_CATEGORY_MASTER scmm					ON		scmm.Category_ID			=	scm.Category_ID
						LEFT JOIN SETUP_EXPENDITURE_TYPE see					ON		see.Expenditure_Type_ID		=	scm.Expenditure_Type_ID
						LEFT JOIN BLANKET_PURCHASE_ORDER_ITEM_DETAIL BPOID		ON		BPOID.Item_ID = scm.Item_ID AND BPOID.BPO_ID = @p_BPO_ID						
						WHERE 1=1
				  
						AND scm.Item_ID IN (SELECT iItemID FROM @ItemsList)
						ORDER BY scm.Name
		  END

END --1