IF OBJECTPROPERTY(OBJECT_ID('SP_GET_CHECK_RECEIPT_PENDING_AT_COST_CONTROL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_CHECK_RECEIPT_PENDING_AT_COST_CONTROL

GO
SET ANSI_NULLS ON

GO
SET QUOTED_IDENTIFIER ON

GO

/*
*******************************************************************************

-- Description / Purpose: -- Create Procedure to Search PR Clone By Item.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       10-04-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_CHECK_RECEIPT_PENDING_AT_COST_CONTROL]
(
        @p_Property_ID					INT 
)
 
AS

BEGIN --1

	       SELECT Transaction_ID
			FROM RECEIPT_MASTER
			WHERE  Branch_ID=  @p_Property_ID
			AND (Checked_By <> '' AND Checked_By is not null)
			AND Is_Active= 1
			AND ISNULL(Is_Closed,0) <> 1

END --1