USE [PSL]
GO

/****** Object:  StoredProcedure [dbo].[SP_GET_MC_KPI_REPORT_EXCEL_DATA]    Script Date: 9/13/2024 3:11:16 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Reshma>
-- Create date: <Create Date,3-9-2024,>
-- Description:	<Description,Create Date,To get MC KPI Report Data int Excel file,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_GET_MC_KPI_REPORT_EXCEL_DATA] 
	-- Add the parameters for the stored procedure here
	  @Property		BIGINT
,		@FromDate		DATETIME = NULL
,		@ToDate			DATETIME = NULL

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	
					IF @FromDate IS NULL OR @FromDate = ''
					BEGIN
						SELECT @FromDate = '1/1/1990'
					END

					IF @ToDate IS NULL OR @ToDate =''
					BEGIN
						SELECT @ToDate = '1/1/2999'
					END 

					;WITH CTELastApprovedDate AS (

									  SELECT MC.BPO_ID, ISNULL(Last_Approved_Date,ISNULL(Approved4_By_Date,ISNULL(Approved3_By_Date,Approved2_By_Date))) AS LastApprovedDate
									  FROM BLANKET_PURCHASE_ORDER_MASTER MC
									  WHERE 1=1
									  --AND Status_ID <> 3
									  AND (MC.Is_Last_Approved = 1)
									  AND (MC.Branch_ID = 1 OR 1 = -1)
									  AND (CONVERT(DATE, MC.Created_Date) BETWEEN CONVERT(DATE,'2023-07-01') AND CONVERT(DATE,'2024-06-30'))
									  --AND (MC.Is_Catalogue = 1 OR 1 = -1)

									  ),

									  systemactivty as ( select min(System_Activity_ID) as System_Activity_ID,Sent_To,Transaction_ID,min(Send_Date) Send_Date
															 from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO
															 
															 where Sent_To_Type = 'S'
															 --and Transaction_ID=  1368
															 group by Sent_To,Transaction_ID 
														 )

									,getfirstapproval as (	select min(System_Activity_ID) as System_Activity_ID, Transaction_ID,MIN(Send_Date) Approval1
															from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO
															where Sent_To_Type = 'E'
															and Reason_ID  =2
															  --and Transaction_ID=  1368
															GROUP BY Transaction_ID
														 )

									,getsecondapproval as (	select min(System_Activity_ID) as System_Activity_ID, Transaction_ID,MIN(Send_Date) Approval2
																from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO
																where Sent_To_Type = 'E'
																and Reason_ID  =3 
																-- and Transaction_ID=  1368
																GROUP BY Transaction_ID
														 )	 
									,getthirdapproval as (	select min(System_Activity_ID) as System_Activity_ID, Transaction_ID,MIN(Send_Date) Approval3
																from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO
																where 1=1--Sent_To_Type = 'E'
																and Reason_ID  =4 
																 --and Transaction_ID=  1368
																GROUP BY Transaction_ID
														 )
									  , DATA AS(
													SELECT sbm.Branch_Name as Property,
													SD.Transaction_ID AS [MC ID]
													,SD.Subject
													,ISNULL(CM.Category_Name, ' ') AS Category
													--,SDM.Name AS [Required for Department]
													--,CASE WHEN SD.Is_Catalogue = 1 THEN 'Catalogue' ELSE 'Non-Catalogue' END AS 'Catalogue/NonCatalogue'
													,SD.Created_By AS [Prepared By]
													,FORMAT(SD.Created_Date, 'dd/MM/yyyy') AS  [MC Date]
													,DATEDIFF(DAY,SD.Created_Date, dd.Send_Date) AS [MC Life Cycle Days]
                                                

													,mm.User_ID AS [Approved1 By]
													,FORMAT(c.Approval1, 'dd/MM/yyyy')       AS [Approved1 Date]
													,DATEDIFF(DAY, SD.Created_Date, c.Approval1) AS [First Approval]



													,mm1.User_ID AS [Approved2 By]
													,FORMAT(a.Approval2 , 'dd/MM/yyyy')       AS [Approved2 Date]
													,DATEDIFF(DAY, c.Approval1, a.Approval2) AS [Second Approval]



													,mm2.User_ID AS [Approved3 By]
													,FORMAT(aa.Approval3, 'dd/MM/yyyy')       AS [Approved3 Date] 
													,DATEDIFF(DAY, a.Approval2, aa.Approval3) AS [Third Approval]



													,SD.Approved4_By AS [Approved4 By]
													,FORMAT(SD.Approved4_By_Date, 'dd/MM/yyyy')        AS [Approved4 Date]
													,DATEDIFF(DAY, aa.Approval3, SD.Approved4_By_Date) AS [Fourth Approval]

											 
													,FORMAT(SD.Supplier_Acceptance_Date, 'dd/MM/yyyy')      AS [Supplier Acceptance Date]
													,DATEDIFF(DAY, SD.Approved4_By_Date, SD.Supplier_Acceptance_Date) AS [Supplier FiFth Approval]
													
													 ,sd.BPO_ID
                                                 
													FROM BLANKET_PURCHASE_ORDER_MASTER SD                                       
													INNER JOIN setup_branch_master sbm  on sbm.branch_id = sd.branch_id
													LEFT JOIN SETUP_CATEGORY_MASTER CM ON CM.Category_ID = SD.OverGroup_Category_ID
													LEFT JOIN CTELastApprovedDate LAPP ON LAPP.BPO_ID = SD.BPO_ID
													left join systemactivty dd on dd.Transaction_ID = sd.BPO_ID
													
													LEFT JOIN getfirstapproval c on c.Transaction_ID = sd.BPO_ID
													left join PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO mm on mm.System_Activity_ID = c.System_Activity_ID
													 
													left join getsecondapproval a on a.Transaction_ID = sd.BPO_ID
													left join PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO mm1 on mm1.System_Activity_ID = a.System_Activity_ID
													
													left join getthirdapproval aa on aa.Transaction_ID = sd.BPO_ID
													left join PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_BPO mm2 on mm2.System_Activity_ID = aa.System_Activity_ID
													
													WHERE 1=1
													 
													--AND (AMR.Status_ID <> 3)
													AND (SD.Branch_ID = @Property OR @Property = -1)
													AND (CONVERT(DATE, SD.Created_Date) BETWEEN CONVERT(DATE,@FromDate) AND CONVERT(DATE,@ToDate))
													--AND (SD.Is_Catalogue = 1 OR 1 = -1)
													)	
													SELECT f.*,sum(Quantity *  Unit_Price) As TotalValue FROM DATA f
											 inner join BLANKET_PURCHASE_ORDER_ITEM_DETAIL bpoid on bpoid.BPO_ID
											 = f.BPO_ID
											 where 1=1-- [PO ID] = 'PSLMC2324000002'

											 GROUP BY Property,Category,[Prepared By],[MC Date]
											 ,[MC Life Cycle Days],[Approved1 By],[Approved1 Date]
											 ,[First Approval],[Approved2 By],[Approved2 Date],[Second Approval]
											 ,[Approved3 By],[Approved3 Date],[Third Approval],[Approved4 By]
											 ,[Approved4 Date],[Fourth Approval],  [Supplier Acceptance Date],[Supplier FiFth Approval]
											 ,f.BPO_ID,[MC ID],Subject
											 ORDER BY Property

END
GO


