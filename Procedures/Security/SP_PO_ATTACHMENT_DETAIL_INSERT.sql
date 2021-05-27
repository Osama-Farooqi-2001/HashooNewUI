IF OBJECTPROPERTY(OBJECT_ID('SP_PO_ATTACHMENT_DETAIL_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PO_ATTACHMENT_DETAIL_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert PO Attachment Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-03-2018       ZA			  Script Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PO_ATTACHMENT_DETAIL_INSERT] 
	
	(@Purchase_Order_ID bigint,
	 @PO_Attachment_Type_ID bigint,	
	 @Attachment varchar(100),
	 @Attachment_Ref_No varchar(50),	     				 		
	 @Transaction_ID varchar(20))	     				 		

AS 
SET NOCOUNT ON
DECLARE @ADID as bigint 

INSERT INTO PURCHASE_ORDER_ATTACHMENT_DETAIL
	([Purchase_Order_ID],
	 [PO_Attachment_Type_ID],	
	 [Attachment],
	 [Attachment_Ref_No])	     				 		
VALUES 
	(@Purchase_Order_ID,
	 @PO_Attachment_Type_ID,	
	 @Attachment,
	 @Attachment_Ref_No)	     				 		

SELECT  @ADID = SCOPE_IDENTITY();

UPDATE PURCHASE_ORDER_ATTACHMENT_DETAIL
SET Attachment=(@Transaction_ID+'-'+CONVERT(varchar,@ADID)+'-'+@Attachment)
WHERE PO_Attachment_Detail_ID=@ADID