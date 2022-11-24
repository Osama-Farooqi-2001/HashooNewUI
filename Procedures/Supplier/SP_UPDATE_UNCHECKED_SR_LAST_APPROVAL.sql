IF OBJECTPROPERTY(OBJECT_ID('SP_UPDATE_UNCHECKED_SR_LAST_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPDATE_UNCHECKED_SR_LAST_APPROVAL 
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Last Approval of Supplier Request

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       15-08-2022       ZA			  Created.                  

</ChangeLog>
*******************************************************************************
*/


CREATE PROCEDURE [dbo].[SP_UPDATE_UNCHECKED_SR_LAST_APPROVAL]
(

  @p_Supplier_Request_Master_ID             INT
  
)
 
AS
   BEGIN --1
	 UPDATE supplier_Request_master
	 SET	Is_Last_Approval = 0
	 ,		Last_Approved_Date = NULL
	 
	 ,		Approved1_By = NULL
	 ,		Approved1_Date = NULL
	 ,		IsApproved_1 = NULL

	 ,		Approved2_By = NULL
	 ,		Approved2_Date = NULL
	 ,		IsApproved_2 = NULL

	 ,		Approved3_By = NULL
	 ,		Approved3_Date = NULL
	 ,		IsApproved_3 = NULL

	 ,		Approved4_By = NULL
	 ,		Approved4_Date = NULL
	 ,		IsApproved_4 = NULL

	 ,		Approved5_By = NULL
	 ,		Approved5_Date = NULL
	 ,		IsApproved_5 = NULL

	 ,		Approved6_By = NULL
	 ,		Approved6_Date = NULL
	 ,		IsApproved_6 = NULL
			
			WHERE 1=1
			AND Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID

   END --1