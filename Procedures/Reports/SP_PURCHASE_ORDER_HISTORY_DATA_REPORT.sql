IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_ORDER_HISTORY_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_ORDER_HISTORY_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Purchase Request Master Report Data.

ZA = Zuhair Ali
NJ = Nadman Jadi


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       02-10-2018       NJ			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PURCHASE_ORDER_HISTORY_DATA_REPORT]

	@Prepared_By			NVARCHAR(100)
,	@From_Date				DATETIME = NULL
,	@To_Date				DATETIME = NULL	
--,	@Branch_ID				int

AS
BEGIN

	IF @From_Date IS NULL OR @From_Date = ''
	BEGIN
		SELECT @From_Date = '1/1/1990'
	END

	IF @To_Date IS NULL OR @To_Date =''
	BEGIN
		SELECT @To_Date = '1/1/2999'
	END 

	SELECT

	POM.TRANSACTION_ID,
	BM.Branch_Name AS Branch_Name,
	POM.Total_Amount AS Amount,
	(CASE WHEN POM.Status_ID = 1 THEN 'Approved' ELSE 'Disapproved' END) AS Status_ID,
	PSAM.SEND_DATE AS Approval_Date,
	POM.Purchase_Order_ID,
	EPM.First_Name + CASE WHEN EPM.Middle_Name = '' OR EPM.Middle_Name IS NULL THEN ' ' ELSE + EPM.Middle_Name END + EPM.Last_Name AS Approval_Name
		
	FROM PURCHASE_ORDER_MASTER POM

	LEFT OUTER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM
	ON PSAM.TRANSACTION_ID = POM.Purchase_Order_ID

	LEFT OUTER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM
	ON EPM.User_ID = PSAM.User_ID

	LEFT OUTER JOIN SETUP_BRANCH_MASTER BM
	ON POM.Branch_ID = BM.Branch_ID

WHERE ( 
			PSAM.User_ID = @Prepared_By
AND
			(	POM.Approved1_By_ID = @Prepared_By
				OR POM.Approved2_By_ID = @Prepared_By 
				OR POM.Approved3_By_ID = @Prepared_By
				OR POM.Approved4_By_ID = @Prepared_By
				OR POM.Approved5_By_ID = @Prepared_By
			)
	)
--AND (POM.Prepared_By_ID = @Prepared_By OR @Prepared_By = '' OR @Prepared_By IS NULL)		
AND (POM.Prepared_Date BETWEEN CONVERT(VARCHAR,@From_Date) AND DATEADD(DAY,1,CONVERT(VARCHAR,@To_Date)))
--AND (POM.Branch_ID = @Branch_ID OR @Branch_ID = '-1')

AND PSAM.ActivityType_ID IN (
									SELECT  MAX(ActivityType_ID)
									FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO
									WHERE 1=1 
									AND POM.Purchase_Order_ID  = Transaction_ID									
									AND Form_ID = 82 
									AND User_ID = @Prepared_By
							)

ORDER BY PSAM.SEND_DATE DESC	
		
END

GO