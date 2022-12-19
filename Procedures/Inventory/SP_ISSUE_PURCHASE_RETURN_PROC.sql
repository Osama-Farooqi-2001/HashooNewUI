IF OBJECTPROPERTY(OBJECT_ID('SP_ISSUE_PURCHASE_RETURN'), N'IsProcedure') = 1
DROP PROCEDURE SP_ISSUE_PURCHASE_RETURN
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Issue Master Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       04-01-2018       ZA			Script Added.
                
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_ISSUE_PURCHASE_RETURN](
 @Branch_ID            int
)
	 
AS 
BEGIN

  SELECT Supplier_ID as Depart_ID ,Supplier_Name as Depart_Name -- name use for webthod
  FROM setup_supplier_master
  WHERE 1=1
  AND Supplier_ID in (select Origin_ID from RECEIPT_MASTER where Branch_ID = @Branch_ID and Origin_Type='S')
  ORDER  BY 2

END
	  
 



