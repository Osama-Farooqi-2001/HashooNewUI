IF OBJECTPROPERTY(object_id('SP_GET_PR_LAST_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PR_LAST_APPROVAL 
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


CREATE PROCEDURE [dbo].[SP_GET_PR_LAST_APPROVAL](
  @p_PR_ID             INT
  
)
 
AS
   BEGIN --1
     SELECT Is_last_Approval AS last_Approval
	 FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER
	 WHERE 1=1
	 AND Administrative_Material_Requisition_ID = @p_PR_ID

   END --1

  