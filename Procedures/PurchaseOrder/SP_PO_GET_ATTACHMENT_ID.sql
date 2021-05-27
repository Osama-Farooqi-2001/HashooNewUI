IF OBJECTPROPERTY(OBJECT_ID('SP_PO_GET_ATTACHMENT_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_PO_GET_ATTACHMENT_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PO Attachment Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-03-2018       ZA			  Script Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PO_GET_ATTACHMENT_ID] 
@POID bigint
AS
BEGIN
	select Max(PO_Attachment_Detail_ID) as AMR_Attachment_Detail_ID from PURCHASE_ORDER_ATTACHMENT_DETAIL AMRAD where AMRAD.Purchase_Order_ID = @POID
END

