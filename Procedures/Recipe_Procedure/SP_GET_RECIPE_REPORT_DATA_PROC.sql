IF OBJECTPROPERTY(object_id('SP_GET_RECIPE_REPORT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_RECIPE_REPORT_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_GET_RECIPE_REPORT_DATA](
   @p_Property_ID          INT
  ,@from_Date              Datetime
  ,@ToDate                 Datetime
  ,@p_Category_ID          INT 
  
)
 
AS
 
  BEGIN --1
     SELECT scm.Category_Name Item_Group,sbm.Branch_Name as 'Property'
	 ,      sdm.Name Department_Name,rm.Net_Weight
	 FROM RECIPE_MASTER RM
	 INNER JOIN RECIPE_ITEM_DETAIL RID ON RM.Recipe_ID = RID.Recipe_ID
	 inner join INVENTORY_setup_item_master inv on inv.Item_ID = rid.Item_ID
	 inner join SETUP_CATEGORY_MASTER scm on scm.Category_ID=  inv.Category_ID
	 inner join SETUP_DEPARTMENT_MASTER sdm on sdm.Department_ID = rm.Department_ID
	 inner join SETUP_BRANCH_MASTER sbm on sbm.Branch_ID=  rm.Property_ID
	
	 WHERE 1=1
	 AND (RM.Property_ID  = @p_Property_ID OR @p_Property_ID = -1)
	 AND CONVERT(DATE, RM.Created_Date) BETWEEN CONVERT(DATE,@from_Date) AND CONVERT(DATE,@ToDate)
	 AND (inv.Category_ID  = @p_Category_ID OR @p_Category_ID = -1)

		    
   END --1