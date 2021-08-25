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

					;WITH CTELastApprovedDate AS (

					SELECT PO.Purchase_Order_ID, ISNULL(Approved5_Date,ISNULL(Approved4_Date,ISNULL(Approved3_Date,Approved2_Date))) AS LastApprovedDate
					FROM PURCHASE_ORDER_MASTER PO
					WHERE 1=1
					AND Status_ID <> 3
					AND (PO.Is_last_Approval = 1)
					AND (PO.Branch_ID = @Property OR @Property = -1)
					AND (CONVERT(DATE, PO.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
					AND (PO.Is_Catalogue = @CatNonCat OR @CatNonCat = -1)

					)

			, DATA AS(

							SELECT sbm.Branch_Name as Property,
							 SD.Transaction_ID AS [PO ID]
							,sm.AMR_Type_Name [PO Type]
							,SDM.Name AS [Required for Department]
							,CASE WHEN SD.Is_Catalogue = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS 'Catalogue/NonCatalogue'
							,SD.Prepared_By_ID AS [Prepared By]
							,FORMAT(SD.Prepared_Date, 'dd/MM/yyyy hh:mm tt') AS  [PO Date]
							,DATEDIFF(DAY,SD.Prepared_Date, LAPP.LastApprovedDate) AS [PO Life Cycle Days]
							,DATEDIFF(DAY,AMR.Prepared_Date, LAPP.LastApprovedDate) AS [PR PO Life Cycle Days]
							,SD.Approved1_By_ID AS [Approved1 By]
							,FORMAT(SD.Approved1_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved1 Date]
							,DATEDIFF(DAY, SD.Prepared_Date, SD.Approved1_Date) AS [First Approval]

							,SD.Approved2_By_ID AS [Approved2 By]
							,FORMAT(SD.Approved2_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved2 Date]
							,DATEDIFF(DAY, SD.Approved1_Date, SD.Approved2_Date) AS [Second Approval]

							,SD.Approved3_By_ID AS [Approved3 By]
							,FORMAT(SD.Approved3_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved3 Date] 
							,DATEDIFF(DAY, SD.Prepared_Date, SD.Approved3_Date) AS [Third Approval]

							,SD.Approved4_By_ID AS [Approved4 By]
							,FORMAT(SD.Approved4_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved4 Date]
							,DATEDIFF(DAY, SD.Approved3_Date, SD.Approved4_Date) AS [Fourth Approval]

							,SD.Approved5_By_ID AS [Approved5 By]
							,FORMAT(SD.Approved5_Date, 'dd/MM/yyyy hh:mm tt')	AS [Approved5 Date]							
							,DATEDIFF(DAY, SD.Approved4_Date, SD.Approved5_Date) AS [Fifth Approval] 

							FROM PURCHASE_ORDER_MASTER SD
							INNER JOIN SETUP_AMR_TYPE_MASTER SM on SD.AMR_Type_ID = SM.AMR_Type_ID
							INNER JOIN setup_branch_master sbm  on sbm.branch_id = sd.branch_id
							INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SD.PR_Department_ID
							LEFT JOIN CTELastApprovedDate LAPP ON LAPP.Purchase_Order_ID = SD.Purchase_Order_ID
							LEFT JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Purchase_Order_ID = SD.Purchase_Order_ID
							LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMR ON AMR.Transaction_ID = POSD.Source_Transaction_ID
							WHERE 1=1

							AND (SD.Status_ID <> 3)
							AND (AMR.Status_ID <> 3)
							AND (SD.Branch_ID = @Property OR @Property = -1)
							AND (CONVERT(DATE, SD.Prepared_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
							AND (SD.Is_Catalogue = @CatNonCat OR @CatNonCat = -1)
								  
						)

						SELECT * FROM DATA
						ORDER BY Property,[PO ID]
END