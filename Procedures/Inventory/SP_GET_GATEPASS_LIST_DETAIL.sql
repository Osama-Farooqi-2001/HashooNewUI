IF OBJECTPROPERTY(object_id('SP_GET_GATEPASS_LIST_DETAIL'), N'IsProcedure') = 1
DROP PROCEDURE [SP_GET_GATEPASS_LIST_DETAIL]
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
   001       10-19-2017      AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GATEPASS_LIST_DETAIL]
(
   @GatePass_ID as bigint
  
)
AS
BEGIN
 



 Select GID.Item_ID,INV.Name as Description,Quantity,INV.Measurement_Type AS UOM
 from Gatepass_Item_Detail GID
 INNER JOIN INVENTORY_setup_item_master INV ON INV.Item_ID= GID.Item_ID
 WHERE 1=1
 and Gatepass_ID = @GatePass_ID
END




