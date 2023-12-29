IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CHANGE_AR_ROUTING_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CHANGE_AR_ROUTING_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get AR Routing Data.

ZA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-12-2023       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_CHANGE_AR_ROUTING_GET_DATA] 

@Last_Sent_To varchar(50) = null,
@AR_ID varchar(50) = null

AS
BEGIN
;WITH POIDS AS 
(

	SELECT 
	AOM.Transaction_ID AS 'AR_ID'
,	AOM.Article_Request_ID AS 'ARID',
isnull(SCM.Category_Name,'') AS OverGroup,
	  AOM.Prepared_Date as 'AR_DATE',
	  CONVERT(VARCHAR(50),SEPM2.Employee_ID) AS Prepared_By
,	CONCAT_WS(' ', SEPM.First_Name, SEPM.Middle_Name, SEPM.Last_Name) AS Sent_To
,	psam.Sent_To AS LastSentTo
,	AMRR.Reason_Name
,	AMRR.Reason_ID
,	PSAM.System_Activity_ID

	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM
	INNER JOIN Article_Opening_Master AOM ON AOM.Article_Request_ID = PSAM.Transaction_ID AND PSAM.Form_ID = 335
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON PSAM.Sent_To = SEPM.Employee_ID
	LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = PSAM.Reason_ID
INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM2 ON SEPM2.Employee_ID = AOM.Prepared_By
Left JOIN ARTICLE_OPENING_DETAIL AOD ON AOD.Article_Request_ID = AOM.Article_Request_ID
Left JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = AOD.Over_Group_ID	
	WHERE 1=1
	AND AOM.Transaction_ID = CASE WHEN ISNULL(@AR_ID, '') = '' THEN AOM.Transaction_ID ELSE @AR_ID END
       
	AND PSAM.Sent_To = CASE WHEN ISNULL(@Last_Sent_To, '') = '' THEN PSAM.Sent_To ELSE @Last_Sent_To END
	AND PSAM.Sent_To_Type = 'E'
	AND AOM.IsActive = 1
	AND (ISNULL(AOM.LastApproved,0)=0)

)


, SystemActivityIDS AS  (

														SELECT MAX(System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM 
														INNER JOIN Article_Opening_Master AOM ON AOM.Article_Request_ID = PSAM.Transaction_ID
														WHERE AOM.Article_Request_ID = PSAM.Transaction_ID                                           
                                                              AND Form_ID=335
                                                              AND ActivityType_ID <> 18
														GROUP BY PSAM.Transaction_ID
                                               
						)

	SELECT 
	PO.*
	FROM POIDS PO
	INNER JOIN SystemActivityIDS  SI ON SI.System_Activity_ID = PO.System_Activity_ID
	ORDER BY PO.AR_ID

END




