IF OBJECTPROPERTY(object_id('SP_USER_INSERT_RECORD_BY_COMPUTER'), N'IsProcedure') = 1
DROP PROCEDURE SP_USER_INSERT_RECORD_BY_COMPUTER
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
--- exec SP_PURCHASE_ORDER_SOURCE_VALIDATION 'AMR141500028' 

CREATE PROCEDURE [dbo].[SP_USER_INSERT_RECORD_BY_COMPUTER] (
 @p_Employee_ID int
,@p_ComputerName Nvarchar(255)
,@p_Branch_id int
,@p_Is_Show_Editable bit
)
  
AS

IF NOT EXISTS(SELECT 1 FROM Setup_Get_Computer_Detail WHERE Branch_id = @p_Branch_id AND ComputerName = @p_ComputerName)
  
   INSERT INTO Setup_Get_Computer_Detail(
    Employee_ID
   ,ComputerName
   ,Branch_id
   ,Is_Show_Editable
   )

   Values(@p_Employee_ID,@p_ComputerName,@p_Branch_id,@p_Is_Show_Editable)