IF OBJECTPROPERTY(OBJECT_ID('SP_GET_PO_KPI_REPORT_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_PO_KPI_REPORT_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Getting PO KPI Report Data.

MO = MUHAMMAD OWAIS


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        20-12-2019       MO	Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_PO_KPI_REPORT_DATA]
		@Property		NVARCHAR(25)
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
AND Form_Id = 352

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

			, DATA AS (		 SELECT DISTINCT
							 SBM.Branch_Name
							,SD.Purchase_Order_ID
							,SD.Transaction_ID AS PO_ID
							,sm.AMR_Type_Name PO_Type
							,CASE WHEN SD.Is_Catalogue = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END 'Catalogue/NonCatalogue'
							,SD.Prepared_By_ID
							,SD.Prepared_Date AS  PO_Date
							,DATEDIFF(DAY,SD.Prepared_Date, LAPP.LastApprovedDate) AS [PO Life Cycle Days]
							,DATEDIFF(DAY,AMR.Prepared_Date, LAPP.LastApprovedDate) AS [PR PO Life Cycle Days]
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
							,DATEDIFF(DAY, SD.Prepared_Date, SD.Approved1_Date)		AS First_Approval
							,DATEDIFF(DAY, SD.Approved1_Date, SD.Approved2_Date)	AS Second_Approval
							,DATEDIFF(DAY, SD.Approved2_Date, SD.Approved3_Date)	AS Third_Approval
							,DATEDIFF(DAY, SD.Approved3_Date, SD.Approved4_Date)	AS Fourth_Approval
							,DATEDIFF(DAY, SD.Approved4_Date, SD.Approved5_Date)	AS Fifth_Approval
							,ISNULL((Select User_ID as UserId 
							 FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] sepm
							 INNER JOIN ERPMembership.dbo.aspnet_CustomProfile ss ON ss.UserName = sepm.User_ID AND ss.User_Type = 'E'
							 WHERE [Employee_ID] = PSAM.[Sent_To] AND SD.Is_last_Approval <> 1) ,ISNULL(SSM.user_id,(SELECT User_ID as UserId  FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE [Employee_ID] = PSAM.[Sent_To]) )) AS Sent_To
							,PSAM.System_Activity_ID AS System_Activity_ID
							FROM PURCHASE_ORDER_MASTER SD
							INNER JOIN SETUP_AMR_TYPE_MASTER SM on SD.AMR_Type_ID = SM.AMR_Type_ID
							INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO PSAM ON PSAM.Transaction_ID = SD.Purchase_Order_ID AND Form_ID = 82
							--LEFT JOIN  PURCHASE_ORDER_SUPPLIER_DETAILS SSM ON SD.Supplier_ID = SSM.Supplier_ID 
							LEFT JOIN  setup_supplier_master SSM ON SD.Supplier_ID = SSM.Supplier_ID
							INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = SD.Branch_ID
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

					,	PRANDPO AS (SELECT MAX(SO.System_Activity_ID) AS System_Activity_ID 
						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO SO 
						INNER JOIN PURCHASE_ORDER_MASTER d ON SO.Transaction_ID = d.Purchase_Order_ID AND Form_ID = 82
						WHERE 1=1
						GROUP BY Purchase_Order_ID
						)
					
					,GetData as(select COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize FROM data dt INNER JOIN PRANDPO d ON dt.System_Activity_ID = d.System_Activity_ID ) 
					SELECT * FROM DATA dd
					INNER JOIN PRANDPO d ON dd.System_Activity_ID = d.System_Activity_ID
					CROSS JOIN GetData ORDER BY dd.PO_ID OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);
END