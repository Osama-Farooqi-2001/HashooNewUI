IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PR_KPI_REPORT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PR_KPI_REPORT_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Getting PR KPI Report Data.

MO = MUHAMMAD OWAIS


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        20-12-2019       MO	Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PR_KPI_REPORT_DATA]
		@Property		BIGINT
,		@FromDate		DATETIME = NULL
,		@ToDate			DATETIME = NULL
,		@StartRecord	INT
,		@CatNonCat		INT
AS 

BEGIN

DECLARE @PageSize   int

SELECT 
	@PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = 351

					IF @FromDate IS NULL OR @FromDate = ''
					BEGIN
						SELECT @FromDate = '1/1/1990'
					END

					IF @ToDate IS NULL OR @ToDate =''
					BEGIN
						SELECT @ToDate = '1/1/2999'
					END 

			;WITH DATA AS (SELECT DISTINCT
					 SBM.Branch_Name
					,Administrative_Material_Requisition_ID 
					,SD.Transaction_ID as PR_ID					
					,SM.AMR_Type_Name PR_Type
					,CASE WHEN SD.Is_Catalog = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END 'Catalogue/NonCatalogue'
					,Prepared_By_ID
					,Prepared_Date as PR_Date
					,Approved1_By_ID
					,Approved1_Date	
					,Approved2_By_ID
					,Approved2_Date	
					,Approved3_By_ID
					,Approved3_Date	
					,Approved4_By_ID
					,Approved4_Date	
					,Approved5_By_ID
					,Approved5_Date	
					,Approved6_By_ID
					,Approved6_Date	
					,Approved7_By_ID
					,Approved7_Date	
					,Approved8_By_ID
					,Approved8_Date	
					,Approved9_By_ID
					,Approved9_Date
					,Approved10_By_ID
					,Approved10_Date
					,DATEDIFF(DAY, Prepared_Date, Approved1_Date) AS First_Approval
					,DATEDIFF(DAY, Approved1_Date, Approved2_Date) AS Second_Approval
					,DATEDIFF(DAY, Approved2_Date, Approved3_Date) AS Third_Approval
					,DATEDIFF(DAY, Approved3_Date, Approved4_Date) AS Fourth_Approval
					,DATEDIFF(DAY, Approved4_Date, Approved5_Date) AS Fifth_Approval
					,DATEDIFF(DAY, Approved5_Date, Approved6_Date) AS Six_Approval
					,DATEDIFF(DAY, Approved6_Date, Approved7_Date) AS Seven_Approval
					,DATEDIFF(DAY, Approved7_Date, Approved8_Date) AS Eight_Approval
					,DATEDIFF(DAY, Approved8_Date, Approved9_Date) AS Ninth_Approval
					,DATEDIFF(DAY, Approved9_Date, Approved10_Date) AS Tenth_Approval
					,SEPM.User_ID AS Sent_To
					,PSAM.System_Activity_ID AS System_Activity_ID
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER SD
					INNER JOIN SETUP_AMR_TYPE_MASTER SM ON SD.AMR_Type_ID = SM.AMR_Type_ID
					INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR PSAM ON SD.Administrative_Material_Requisition_ID = PSAM.Transaction_ID AND Form_ID = 102
					INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = PSAM.Sent_To
					INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.branch_id = sd.branchid
					WHERE 1=1
						  AND Status_ID <> 3
						  AND (SD.BranchID = @Property OR @Property = -1)
						  AND (CONVERT(DATE, SD.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
						  AND (SD.Is_Catalog = @CatNonCat OR @CatNonCat = -1)
					)

					,	PRANDPO AS (SELECT MAX(SO.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR SO 
						INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER d ON SO.Transaction_ID = d.Administrative_Material_Requisition_ID AND Form_ID = 102
						WHERE 1=1
						GROUP BY Administrative_Material_Requisition_ID
						)

					,GetData as(select COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize FROM data dt INNER JOIN PRANDPO d ON dt.System_Activity_ID = d.System_Activity_ID)
					SELECT * FROM DATA dd
					INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
					CROSS JOIN GetData ORDER BY dd.PR_ID OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);
END