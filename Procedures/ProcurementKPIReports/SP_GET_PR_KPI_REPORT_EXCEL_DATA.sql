IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PR_KPI_REPORT_EXCEL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PR_KPI_REPORT_EXCEL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Getting PR KPI Report Excel Data.

MO = MUHAMMAD OWAIS


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        20-12-2019       MO	Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PR_KPI_REPORT_EXCEL_DATA]
		@Property		BIGINT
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

			        SELECT DISTINCT
					sbm.Branch_Name as Property,
					Transaction_ID AS [PR ID]
					,SM.AMR_Type_Name AS [PR Type]
					,SDM.Name AS [Required for Department]
					,CASE WHEN SD.Is_Catalog = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END 'Catalogue/NonCatalogue'					
					,Prepared_By_ID AS [Prepared By]
					,FORMAT(Prepared_Date, 'dd/MM/yyyy hh:mm tt') AS [PR Date]
					
					,Approved1_By_ID AS [Approved1 By]					
					,FORMAT(Approved1_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved1 Date]
					,DATEDIFF(DAY, Prepared_Date, Approved1_Date) AS [First Approval]

					,Approved2_By_ID AS [Approved2 By]
					,FORMAT(Approved2_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved2 Date]
					,DATEDIFF(DAY, Approved1_Date, Approved2_Date) AS [Second Approval]

					,Approved3_By_ID AS [Approved3 By]
					,FORMAT(Approved3_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved3 Date]
					,DATEDIFF(DAY, Approved2_Date, Approved3_Date) AS [Third Approval]

					,Approved4_By_ID AS [Approved4 By]
					,FORMAT(Approved4_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved4 Date]
					,DATEDIFF(DAY, Approved3_Date, Approved4_Date) AS [Fourth Approval]

					,Approved5_By_ID AS [Approved5 By]
					,FORMAT(Approved5_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved5 Date]
					,DATEDIFF(DAY, Approved4_Date, Approved5_Date) AS [Fifth Approval]

					,Approved6_By_ID AS [Approved6 By]
					,FORMAT(Approved6_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved6 Date]
					,DATEDIFF(DAY, Approved5_Date, Approved6_Date) AS [Sixth Approval]

					,Approved7_By_ID AS [Approved7 By]
					,FORMAT(Approved7_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved7 Date]
					,DATEDIFF(DAY, Approved6_Date, Approved7_Date) AS [Seventh Approval]

					,Approved8_By_ID AS [Approved8 By]
					,FORMAT(Approved8_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved8 Date]
					,DATEDIFF(DAY, Approved7_Date, Approved8_Date) AS [Eighth Approval]

					,Approved9_By_ID AS [Approved9 By]
					,FORMAT(Approved9_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved9 Date]
					,DATEDIFF(DAY, Approved8_Date, Approved9_Date) AS [Ninth Approval]

					,Approved10_By_ID AS [Approved10 By]
					,FORMAT(Approved10_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved10 Date]
					,DATEDIFF(DAY, Approved9_Date, Approved10_Date) AS [Tenth Approval]
					
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER SD
					INNER JOIN SETUP_AMR_TYPE_MASTER SM ON SD.AMR_Type_ID = SM.AMR_Type_ID
					INNER JOIN setup_branch_master sbm  on sbm.branch_id = sd.branchid
					INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SD.Request_For_Department_ID
					WHERE 1=1
						  AND Status_ID <> 3
						  AND (SD.BranchID = @Property OR @Property = -1)
						  AND (CONVERT(DATE, SD.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
						  AND (SD.Is_Catalog = @CatNonCat OR @CatNonCat = -1)
					ORDER BY 1,SD.Transaction_ID
END
