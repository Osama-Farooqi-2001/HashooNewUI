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

DECLARE @PageSize			INT

SELECT @PageSize = Page_Size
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

			;WITH CTELastApprovedDate AS (

					SELECT AMR.Administrative_Material_Requisition_ID,ISNULL(Approved10_Date,ISNULL(Approved9_Date,ISNULL(Approved8_Date,ISNULL(Approved7_Date,ISNULL(Approved6_Date,ISNULL(Approved5_Date,ISNULL(Approved6_Date,ISNULL(Approved5_Date,ISNULL(Approved4_Date,Approved3_Date))))))))) AS LastApprovedDate
					FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR
					WHERE 1=1
					AND Status_ID <> 3
					AND (AMR.Is_last_Approval = 1)
					AND (AMR.BranchID = @Property OR @Property = -1)
					AND (CONVERT(DATE, AMR.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (AMR.Is_Catalog = @CatNonCat OR @CatNonCat = -1)

					)

			,	DATA AS (SELECT DISTINCT
					 SBM.Branch_Name
					,SD.Administrative_Material_Requisition_ID 
					,SD.Transaction_ID as PR_ID					
					,SM.AMR_Type_Name PR_Type
					,CASE WHEN SD.Is_Catalog = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END 'Catalogue/NonCatalogue'
					,SD.Prepared_By_ID
					,SD.Prepared_Date as PR_Date
					,DATEDIFF(DAY,SD.Prepared_Date, LAPP.LastApprovedDate) AS [PR Life Cycle Days]
					,DATEDIFF(DAY,LAPP.LastApprovedDate, POM.Prepared_Date) AS [PR Till PO Days]
					,SD.Approved1_By_ID
					,SD.Approved1_Date	
					,SD.Approved2_By_ID
					,SD.Approved2_Date	
					,SD.Approved3_By_ID
					,SD.Approved3_Date	
					,SD.Approved4_By_ID
					,SD.Approved4_Date	
					,SD.Approved5_By_ID
					,SD.Approved5_Date	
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
					,DATEDIFF(DAY, SD.Prepared_Date, SD.Approved1_Date) AS First_Approval
					,DATEDIFF(DAY, SD.Approved1_Date, SD.Approved2_Date) AS Second_Approval
					,DATEDIFF(DAY, SD.Approved2_Date, SD.Approved3_Date) AS Third_Approval
					,DATEDIFF(DAY, SD.Approved3_Date, SD.Approved4_Date) AS Fourth_Approval
					,DATEDIFF(DAY, SD.Approved4_Date, SD.Approved5_Date) AS Fifth_Approval
					,DATEDIFF(DAY, SD.Approved5_Date, Approved6_Date) AS Six_Approval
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
					LEFT JOIN CTELastApprovedDate LAPP ON LAPP.Administrative_Material_Requisition_ID = SD.Administrative_Material_Requisition_ID
					LEFT JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Source_Transaction_ID = SD.Transaction_ID
					LEFT JOIN PURCHASE_ORDER_MASTER POM ON POM.Purchase_Order_ID = POSD.Purchase_Order_ID

					WHERE 1=1
						  AND (SD.Status_ID <> 3)
						  AND (POM.Status_ID <> 3)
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