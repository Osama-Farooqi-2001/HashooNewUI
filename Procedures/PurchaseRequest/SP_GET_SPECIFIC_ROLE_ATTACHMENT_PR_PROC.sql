IF OBJECTPROPERTY(object_id('SP_GET_SPECIFIC_ROLE_ATTACHMENT_PR'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SPECIFIC_ROLE_ATTACHMENT_PR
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


CREATE PROCEDURE [dbo].[SP_GET_SPECIFIC_ROLE_ATTACHMENT_PR](
   
  @Administrative_Material_Requisition_ID   INT 
  
)
 
AS
DECLARE @BranchType nvarchar(100)
,       @Count int
  BEGIN --1
           	SELECT			
				ROW_NUMBER() OVER (ORDER BY AMR_Attachment_Detail_ID)  as AMR_Attachment_Detail_ID
			,	'' AS Administrative_Material_Requisition_ID
			,	AMRAD.AMR_Attachment_Type_ID
			,	SATM.AMR_Attachment_Type_Name
			,	Attachment
			,	'' AS Transaction_ID
			,	Attachment_Ref_No
				FROM [ADMINISTRATIVE_MATERIAL_REQUISITION_ATTACHMENT_DETAIL] AMRAD
				Inner Join [SETUP_AMR_Attachment_TYPE_MASTER] SATM 
				ON SATM.AMR_Attachment_Type_ID=AMRAD.AMR_Attachment_Type_ID
				WHERE AMRAD.Administrative_Material_Requisition_ID = @Administrative_Material_Requisition_ID
   END --1