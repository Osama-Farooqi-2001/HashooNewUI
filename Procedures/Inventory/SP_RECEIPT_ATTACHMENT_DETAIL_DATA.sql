IF OBJECTPROPERTY(object_id('SP_RECEIPT_ATTACHMENT_DETAIL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_RECEIPT_ATTACHMENT_DETAIL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*

*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Receipt Attachment Detail Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       22-06-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_RECEIPT_ATTACHMENT_DETAIL_DATA] 
	@Request_Master_ID bigint 
AS
	SELECT 
				Receipt_Attachment_Detail_ID
		   ,	RAD.AMR_Attachment_Type_ID
		   ,	SATM.AMR_Attachment_Type_Name
		   ,	RAD.Attachment
		   ,	RAD.Attachment_Ref_No

	FROM [RECEIPT_ATTACHMENT_DETAIL] RAD

	INNER JOIN [SETUP_AMR_Attachment_TYPE_MASTER] SATM ON SATM.AMR_Attachment_Type_ID			=			RAD.AMR_Attachment_Type_ID

	WHERE RAD.Request_Master_ID = @Request_Master_ID
	
	ORDER BY SATM.AMR_Attachment_Type_Name