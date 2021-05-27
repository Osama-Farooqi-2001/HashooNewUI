IF OBJECTPROPERTY(OBJECT_ID('SP_MRR_CHEKC_VALIDATION_FOR_STORE_USER'), N'IsProcedure') = 1
DROP PROCEDURE SP_MRR_CHEKC_VALIDATION_FOR_STORE_USER
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to check validation for store user
MO = Muhammad Owais


<ChangeLog>
Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        24-01-2019       MO		Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_MRR_CHEKC_VALIDATION_FOR_STORE_USER]
	@MRR_ID	 varchar(50)
AS
BEGIN


		SELECT IM.Transaction_ID 
		FROM ISSUE_MASTER IM
		INNER JOIN ISSUE_DETAIL IDD ON IDD.Transaction_ID = IM.Transaction_ID
		WHERE 1 = 1
		AND IM.External_Ref_No1 = @MRR_ID
		AND IM.Is_Active = 1

		SELECT Issue_Request_ID
		FROM mrr_master
		WHERE 1 = 1
		AND IsActive = 1
		AND ISNULL(Is_Closed, 0) <> 1
		AND Transaction_ID = @MRR_ID

		SELECT ISNULL(Is_LastApproval,0) as Is_LastApproval
		FROM mrr_master
		WHERE 1=1
		AND Transaction_ID = @MRR_ID

		SELECT Issue_Request_ID
		FROM mrr_master
		WHERE 1 = 1
		AND IsActive = 1
		AND ISNULL(Is_Closed, 0) = 1
		AND Transaction_ID = @MRR_ID

		SELECT DISTINCT External_Ref_No1
		FROM ISSUE_MASTER mrr
		WHERE 1 = 1
		AND Is_Active = 1
		AND External_Ref_No1 = @MRR_ID

END