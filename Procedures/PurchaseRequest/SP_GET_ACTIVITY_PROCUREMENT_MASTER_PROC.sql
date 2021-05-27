IF OBJECTPROPERTY(object_id('SP_GET_ACTIVITY_PROCUREMENT_MASTER'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ACTIVITY_PROCUREMENT_MASTER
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
--exec SP_PURCHASE_ORDER_ITEM_DETAIL_SOURCE_DATA 'a,AMR%',null
CREATE PROCEDURE  [dbo].[SP_GET_ACTIVITY_PROCUREMENT_MASTER] (
	 @PR_ID				bigint
	,@Employee_ID		int
	)
AS
	BEGIN
	DECLARE @PreparedBYId nvarchar(255)
	,		@EmployeeId int
   SELECT @PreparedBYId = Prepared_By_ID FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER WHERE 1=1 AND Administrative_Material_Requisition_ID = @PR_ID
   SELECT @EmployeeId = Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND User_ID = @PreparedBYId
	  SELECT System_Activity_ID,User_ID,Transaction_ID,Form_ID,ActivityType_ID
	  FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR
	  WHERE Transaction_ID = @PR_ID
	  AND Form_ID = 102
	  AND Sent_To <> @EmployeeId
    END