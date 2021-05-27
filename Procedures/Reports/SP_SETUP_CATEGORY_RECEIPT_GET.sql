IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CATEGORY_RECEIPT_GET'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CATEGORY_RECEIPT_GET
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Store Data.

MO = Muhammad Owais


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        03-01-2019       MO	Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_SETUP_CATEGORY_RECEIPT_GET]
AS
BEGIN

SELECT DISTINCT SCM.Category_ID, SCM.Category_Name FROM SETUP_CATEGORY_MASTER SCM
INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Category_ID = SCM.Category_ID
WHERE 1 = 1
	  AND ISIM.Is_Active = 1
ORDER BY 2
END