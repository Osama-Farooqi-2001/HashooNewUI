IF OBJECTPROPERTY(OBJECT_ID('SP_GET_BPO_LAST_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BPO_LAST_APPROVAL 
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:				Description:                          
_________    ___________    _______			_____________________________________
   001       19-04-2021       ZA				Created.                  

</ChangeLog>

*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_GET_BPO_LAST_APPROVAL]
(
  @p_BPO_ID            INT  
)
 
AS
   BEGIN --1

     SELECT ISNULL(Is_Last_Approved,0) AS last_Approval
	 FROM BLANKET_PURCHASE_ORDER_MASTER
	 WHERE 1=1
	 AND BPO_ID = @p_BPO_ID

   END --1