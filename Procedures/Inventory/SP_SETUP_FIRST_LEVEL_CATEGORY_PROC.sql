IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_FIRST_LEVEL_CATEGORY'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_FIRST_LEVEL_CATEGORY 
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Store Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        11-12-2017       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/
 -- SP_SETUP_CATEGORY_MASTER_GET 0
CREATE PROCEDURE [dbo].[SP_SETUP_FIRST_LEVEL_CATEGORY]
 
AS
BEGIN
 
 SELECT Category_ID ,Category_Name
 FROM SETUP_CATEGORY_MASTER
 WHERE 1=1
 AND Root_Category_ID = 0

END