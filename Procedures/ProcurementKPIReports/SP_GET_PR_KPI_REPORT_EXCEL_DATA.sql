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

			,	DATA AS (

			        SELECT DISTINCT
					sbm.Branch_Name as Property,
					SD.Transaction_ID AS [PR ID]
					,SM.AMR_Type_Name AS [PR Type]
					,SDM.Name AS [Required for Department]
					,CASE WHEN SD.Is_Catalog = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END 'Catalogue/NonCatalogue'					
					,SD.Prepared_By_ID AS [Prepared By]
					,FORMAT(SD.Prepared_Date, 'dd/MM/yyyy hh:mm tt') AS [PR Date]
					,DATEDIFF(DAY,SD.Prepared_Date, LAPP.LastApprovedDate) AS [PR Life Cycle Days]
					,DATEDIFF(DAY,LAPP.LastApprovedDate, POM.Prepared_Date) AS [PR Till PO Days]
					,SD.Approved1_By_ID AS [Approved1 By]					
					,FORMAT(SD.Approved1_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved1 Date]
					,DATEDIFF(DAY, SD.Prepared_Date, SD.Approved1_Date) AS [First Approval]

					,SD.Approved2_By_ID AS [Approved2 By]
					,FORMAT(SD.Approved2_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved2 Date]
					,DATEDIFF(DAY, SD.Approved1_Date, SD.Approved2_Date) AS [Second Approval]

					,SD.Approved3_By_ID AS [Approved3 By]
					,FORMAT(SD.Approved3_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved3 Date]
					,DATEDIFF(DAY, SD.Approved2_Date, SD.Approved3_Date) AS [Third Approval]

					,SD.Approved4_By_ID AS [Approved4 By]
					,FORMAT(SD.Approved4_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved4 Date]
					,DATEDIFF(DAY, SD.Approved3_Date, SD.Approved4_Date) AS [Fourth Approval]

					,SD.Approved5_By_ID AS [Approved5 By]
					,FORMAT(SD.Approved5_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved5 Date]
					,DATEDIFF(DAY, SD.Approved4_Date, SD.Approved5_Date) AS [Fifth Approval]

					,Approved6_By_ID AS [Approved6 By]
					,FORMAT(Approved6_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved6 Date]
					,DATEDIFF(DAY, SD.Approved5_Date, Approved6_Date) AS [Sixth Approval]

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

					SELECT * FROM DATA
					ORDER BY Property,[PR ID]
END
