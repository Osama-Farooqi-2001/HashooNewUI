IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PO_KPI_REPORT_EXCEL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PO_KPI_REPORT_EXCEL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Getting PO KPI Report Excel Data.

MO = MUHAMMAD OWAIS


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        20-12-2019       MO	Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PO_KPI_REPORT_EXCEL_DATA]
		@Property		NVARCHAR(25)
,		@FromDate		DATETIME = NULL
,		@ToDate			DATETIME = NULL
,		@CatNonCat		INT
AS 

BEGIN
					IF @FromDate IS NULL OR @FromDate = ''
					BEGIN
						SELECT @FromDate = '1/1/1990'
					END

					IF @ToDate IS NULL OR @ToDate =''
					BEGIN
						SELECT @ToDate = '1/1/2999'
					END 

							SELECT sbm.Branch_Name as Property,
							 Transaction_ID AS [PO ID]
							,sm.AMR_Type_Name [PO Type]
							,SDM.Name AS [Required for Department]
							,CASE WHEN SD.Is_Catalogue = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS 'Catalogue/NonCatalogue'
							,Prepared_By_ID AS [Prepared By]
							,FORMAT(Prepared_Date, 'dd/MM/yyyy hh:mm tt') AS  [PO Date]
							
							,Approved1_By_ID AS [Approved1 By]
							,FORMAT(Approved1_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved1 Date]
							,DATEDIFF(DAY, Prepared_Date, Approved1_Date) AS [First Approval]

							,Approved2_By_ID AS [Approved2 By]
							,FORMAT(Approved2_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved2 Date]
							,DATEDIFF(DAY, Approved1_Date, Approved2_Date) AS [Second Approval]

							,Approved3_By_ID AS [Approved3 By]
							,FORMAT(Approved3_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved3 Date] 
							,DATEDIFF(DAY, Prepared_Date, Approved3_Date) AS [Third Approval]

							,Approved4_By_ID AS [Approved4 By]
							,FORMAT(Approved4_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved4 Date]
							,DATEDIFF(DAY, Approved3_Date, Approved4_Date) AS [Fourth Approval]

							,Approved5_By_ID AS [Approved5 By]
							,FORMAT(Approved5_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved5 Date]							
							,DATEDIFF(DAY, Approved4_Date, Approved5_Date) AS [Fifth Approval] 

							FROM PURCHASE_ORDER_MASTER SD
							INNER JOIN SETUP_AMR_TYPE_MASTER SM on SD.AMR_Type_ID = SM.AMR_Type_ID
							INNER JOIN setup_branch_master sbm  on sbm.branch_id = sd.branch_id
							INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SD.PR_Department_ID
							WHERE 1=1
								  AND Status_ID <> 3
								  AND (SD.Branch_ID = @Property OR @Property = -1)
								  AND (CONVERT(DATE, SD.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
								  AND (SD.Is_Catalogue = @CatNonCat OR @CatNonCat = -1)
								  ORDER BY 1,SD.Transaction_ID
END