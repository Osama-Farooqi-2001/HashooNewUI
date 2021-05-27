IF OBJECTPROPERTY(OBJECT_ID('SP_DASHBOARD_AMR_LIST_MY_PO_APPROVAL_AND_DISAPPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_DASHBOARD_AMR_LIST_MY_PO_APPROVAL_AND_DISAPPROVAL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get PO Approval History Data.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        05-06-2018       ZA		Created.               

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DASHBOARD_AMR_LIST_MY_PO_APPROVAL_AND_DISAPPROVAL]

@USERID VARCHAR(40)

AS

;WITH DATA AS (


	SELECT DISTINCT
	
	POM.TRANSACTION_ID,
	BM.Branch_Name AS Branch_Name,
	POM.Total_Amount AS Amount,
	(CASE WHEN POM.Status_ID = 1 THEN 'Approved' ELSE 'Disapproved' END) AS Status_ID,
	PSAM.SEND_DATE AS Approval_Date,
	PSAM.System_Activity_ID
		
FROM PURCHASE_ORDER_MASTER POM

LEFT OUTER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM
ON PSAM.TRANSACTION_ID = POM.Purchase_Order_ID

LEFT OUTER JOIN SETUP_BRANCH_MASTER BM
ON POM.Branch_ID = BM.Branch_ID

WHERE ( 
PSAM.User_ID = @USERID
AND
			(	POM.Approved1_By_ID = @USERID
				OR POM.Approved2_By_ID = @USERID 
				OR POM.Approved3_By_ID = @USERID
				OR POM.Approved4_By_ID = @USERID
				OR POM.Approved5_By_ID = @USERID
			)


	)

--AND PSAM.ActivityType_ID IN (
--									SELECT  ActivityType_ID
--									FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER 
--									WHERE 1=1 
--									AND POM.Purchase_Order_ID  = Transaction_ID									
--									AND Form_ID = 82 
--									AND User_ID = @USERID
--							)
)
	,POAPPROVALHISTORY AS	(	
								SELECT MAX(so.System_Activity_ID) AS System_Activity_ID_PSAM
								FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO so 
								INNER JOIN PURCHASE_ORDER_MASTER d ON d.Purchase_Order_ID = so.Transaction_ID 
								AND so.Form_ID					=		82
								GROUP BY d.Purchase_Order_ID
							)

	,GetDatabySno AS		(	
								SELECT ROW_NUMBER() OVER (ORDER BY dd.TRANSACTION_ID ASC) AS SNO,dd.*
								FROM data dd
								INNER JOIN POAPPROVALHISTORY d ON dd.System_Activity_ID = d.System_Activity_ID_PSAM
							 )
 
					SELECT TOP(15) *
					FROM GetDatabySno
					ORDER BY SNO DESC