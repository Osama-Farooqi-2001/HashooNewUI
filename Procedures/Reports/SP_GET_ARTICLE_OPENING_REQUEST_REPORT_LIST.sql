IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ARTICLE_OPENING_REQUEST_REPORT_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ARTICLE_OPENING_REQUEST_REPORT_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure for Payment advice startup data.

HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-08-2022       HA			Updated. -> task 447 -> Pending Action filter in AR Report                 
 
</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GET_ARTICLE_OPENING_REQUEST_REPORT_LIST]
		@Property_ID		NVARCHAR(25)
,		@Article_Opening_ID NVARCHAR(25)
,		@Department	        NVARCHAR(25)
,		@UserName			NVARCHAR(50)
,		@From_Date			DATETIME = NULL
,		@To_Date			DATETIME = NULL
,		@Over_Group			NVARCHAR(25)
,		@Last_Approved		NVARCHAR(25)
,		@StartRecord		INT
,		@Active				NVARCHAR(25)
,		@PendingAction		NVARCHAR(25)
AS 
BEGIN

DECLARE @PageSize   int
,		@Employee_ID varchar(50)


SELECT @Employee_ID = Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @UserName

SELECT 
  @PageSize	= Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = 337

					IF @From_Date IS NULL OR @From_Date = ''
					BEGIN
						SELECT @From_Date = '1/1/1990'
					END

					IF @To_Date IS NULL OR @To_Date =''
					BEGIN
						SELECT @To_Date = '1/1/2999'
					END

					;WITH DATA AS(
											 SELECT DISTINCT 
													AOM.Article_Request_ID 
											 ,		AOM.Transaction_ID
											 ,      sbm.Branch_Name
											 ,      AOM.Prepared_Date AS Prepared_Date
											 ,		SEPM.User_ID AS Prepared_By
											 ,		SDM.Name AS Department
											 ,		SCM.Category_Name AS Over_Group
											 ,		SCM2.Category_Name AS Major_Group
											 ,		SCM3.Category_Name AS Item_Group
											 ,		AOD.Article_Name
											 ,		AOD.Description
											 ,		MT.Measurment_Type_Name AS UoM
											 ,		SETT.Expenditure_Type_Name AS Exp_Type
											 ,		AOD.Item_Type
											 ,		CASE WHEN AOD.Perishable = 1 THEN 'Yes' Else 'No' End AS Perishable
											 ,		CASE WHEN AOD.Most_Frequent = 1 THEN 'Yes' Else 'No' End AS Most_Frequent
											 ,		CASE WHEN AOD.Serialized = 1 THEN 'Yes' Else 'No' End AS Serialized
											 ,		CASE WHEN AOD.Is_Store_Item = 1 THEN 'Yes' Else 'No' End AS Stock_Item
											 ,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
											 ,      (SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
											 ,		PSAM.Send_Date AS Send_Date
											 ,      CASE WHEN AOM.IsActive =  1 THEN 'Yes' Else 'No' End as Status_Name
											 ,      CASE WHEN AOM.LastApproved =  1 THEN 'Yes' Else 'No' End as Last_Approval
											 ,		AMRR.Reason_Name AS Pending_Action
											 ,		PSAM.System_Activity_ID

													FROM ARTICLE_OPENING_MASTER AOM
													INNER JOIN ARTICLE_OPENING_DETAIL AOD ON AOD.Article_Request_ID = AOM.Article_Request_ID
													INNER JOIN SETUP_BRANCH_MASTER SBM    ON SBM.Branch_ID = AOM.Property_ID
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON AOM.Prepared_By = SEPM.Employee_ID
													INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.Employee_ID = SEPM.Employee_ID  
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
													INNER JOIN SETUP_ITEM_MEASURMENT_TYPE MT ON MT.Measurment_Type_ID = AOD.Unit_Of_Measurement
													INNER JOIN SETUP_EXPENDITURE_TYPE SETT ON SETT.Expenditure_Type_ID = AOD.Expense_Type
													INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = AOD.Over_Group_ID
													INNER JOIN SETUP_CATEGORY_MASTER SCM2 ON SCM2.Category_ID = AOD.Major_Group_ID
													INNER JOIN SETUP_CATEGORY_MASTER SCM3 ON SCM3.Category_ID = AOD.Item_Group_ID
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM ON PSAM.Transaction_ID = AOM.Article_Request_ID AND Form_ID = 335
													LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON PSAM.Reason_ID = AMRR.Reason_ID
													WHERE 1=1
													
													AND (AOM.Property_ID = @Property_ID OR @Property_ID = '-1')
													AND (AOM.Transaction_ID LIKE '%' + @Article_Opening_ID + '%' OR @Article_Opening_ID = '-1')
													AND (AOM.Prepared_Date BETWEEN CONVERT(VARCHAR,@From_Date) AND CONVERT(VARCHAR,@To_Date))
													AND (AOD.Over_Group_ID = @Over_Group OR @Over_Group = '-1')
													AND (AOM.Department_ID = @Department OR @Department = '-1')
													AND (CAST(ISNULL(AOM.IsActive,0) AS NVARCHAR) = @Active OR @Active = '-1')
													AND (CAST(ISNULL(AOM.LastApproved,0) AS NVARCHAR) = @Last_Approved OR @Last_Approved = '-1')
													AND (CAST(ISNULL(AMRR.Reason_ID,0) AS NVARCHAR) = @PendingAction OR @PendingAction = '-1')
													)
									
									,	ARR AS		(	
														
														SELECT Max(so.System_Activity_ID) AS System_Activity_ID 
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER so 
														INNER JOIN ARTICLE_OPENING_MASTER d
														ON so.Transaction_ID = d.Article_Request_ID 
														AND Form_ID = 335 
														GROUP BY d.Article_Request_ID
														
													)
													
									,	GetData AS(
															SELECT COUNT(*) AS Count
														,(	SELECT CONVERT(VARCHAR(MAX), @PageSize)) AS PageSize 
														
															FROM data dt 
															INNER JOIN	ARR d ON dt.System_Activity_ID = d.System_Activity_ID
														
												  ) 

													SELECT * FROM DATA dd 
													CROSS JOIN GetData 
													INNER JOIN ARR d ON dd.System_Activity_ID = d.System_Activity_ID
													ORDER BY dd.Transaction_ID OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);
END