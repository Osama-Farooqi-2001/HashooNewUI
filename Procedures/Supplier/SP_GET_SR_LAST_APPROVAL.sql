IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SR_LAST_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SR_LAST_APPROVAL 
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Last Approval of Supplier Request

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       06-08-2022       ZA			  Created.                  

</ChangeLog>
*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_GET_SR_LAST_APPROVAL]
(

  @p_SR_ID             INT
  
)
 
AS
   BEGIN --1

     SELECT Is_last_Approval AS last_Approval
	 FROM Supplier_Request_Master
	 WHERE 1=1
	 AND Supplier_Request_Master_ID = @p_SR_ID

   END --1