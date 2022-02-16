IF OBJECTPROPERTY(OBJECT_ID('SETUP_PURCHASE_CONSUMPTION_JV_POSTING_GET'), N'IsProcedure') = 1
DROP PROCEDURE SETUP_PURCHASE_CONSUMPTION_JV_POSTING_GET
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- For created category master data

AA = Azhar Ayub

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001       13-02-2020       AA			Created.

</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SETUP_PURCHASE_CONSUMPTION_JV_POSTING_GET]
(
	@Branchid int,
	@Fromdate	AS Datetime,
	@Todate as Datetime,
	@Supplier_ID INT
)
AS
BEGIN

WITH GetALLDATA as (SELECT rm.Transaction_ID
							
						, format(cast(rm.Receipt_Date  as datetime),'dd/MM/yyyy hh:mm:tt') as Receipt_Date
						,ssm.Supplier_Name
						,sem.Warehouse_Name
						,'' as Issue_Type
						,CASE WHEN ISNULL(RM.Is_IDs_Posted,0) = 1 THEN 'Posted' ELSE 'Un-Posted' END AS posted_in_gl 
						,0 as Ordering
					FROM RECEIPT_MASTER RM
					INNER JOIN setup_supplier_master SSM on SSM.Supplier_ID = RM.Origin_ID and rm.Origin_Type = 'S'
					INNER JOIN setup_warehouse_master sem ON sem.Warehouse_ID=  rm.Warehouse_ID
					WHERE  1=1
					and RM.Branch_ID=@Branchid  
					and Convert(date,Receipt_Date) between Convert(date,@todate) and Convert(date,@todate)
					--and ISNULL(RM.Posted_In_GL,0) = 0
					and rm.Is_Active= 1
					AND (RM.Origin_ID = @Supplier_ID OR @Supplier_ID = -1)
					and rm.Is_Closed= 1
					and (rm.Approved2_By IS NOT NULL AND  rm.Approved2_By <> '')

					UNION ALL

					Select IM.Transaction_ID,
						 format(cast(IM.Issue_Date  as datetime),'dd/MM/yyyy hh:mm:tt') as Receipt_Date
						 ,ISNULL(sdm.Name,'') Issue_To_Department
						 ,swm.Warehouse_Name
						 ,CASE WHEN im.Document_ID= 3 THEN 'Issuance' ELSE 'Transfer' END as Issue_Type
						 ,CASE WHEN ISNULL(im.Is_IDs_Posted,0) = 1 THEN 'Posted' ELSE 'Un-Posted' END AS posted_in_gl
						 ,1 as Ordering
					from ISSUE_MASTER IM
					INNER JOIN SETUP_DEPARTMENT_MASTER sdm ON sdm.Department_ID= IM.Issue_ID 
					INNER JOIN setup_warehouse_master swm ON swm.Warehouse_ID = im.Warehouse_ID
					where 1=1
					 AND IM.Issue_Type = 'D'
					AND IM.Branch_ID=@Branchid  
					and Convert(date,Issue_Date) between Convert(date,@todate) and Convert(date,@todate)
					AND (Checked_By IS NOT NULL AND Checked_By <> '')
					AND Im.Is_Active= 1
					--AND ISNULL(im.Posted_In_GL,0) = 0
					)
 
 select *
 from GetALLDATA 
Order by Ordering,Receipt_Date 
END
