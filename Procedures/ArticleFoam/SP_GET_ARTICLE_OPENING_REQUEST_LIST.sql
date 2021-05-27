IF OBJECTPROPERTY(OBJECT_ID('SP_GET_ARTICLE_OPENING_REQUEST_LIST'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ARTICLE_OPENING_REQUEST_LIST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_ARTICLE_OPENING_REQUEST_LIST]
		@Status				NVARCHAR(1)= ''
,		@Property_ID		NVARCHAR(25)
,		@Article_Opening_ID NVARCHAR(25)
,		@Department	        NVARCHAR(25)
,		@UserName			NVARCHAR(50)
,		@From_Date			DATETIME = NULL
,		@To_Date			DATETIME = NULL
,		@StartRecord		INT
,		@Active				NVARCHAR(25)
AS 
BEGIN

DECLARE @PageSize   int
,		@Employee_ID varchar(50)


SELECT @Employee_ID = Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @UserName

SELECT 
	@PageSize = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = 336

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
											 ,		(SELECT SEPM.User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To_UserName
											 ,      (SELECT SEPM.First_Name + ' ' + ISNULL(SEPM.Middle_Name,' ') + ' ' + SEPM.Last_Name FROM SETUP_EMPLOYEE_PERSONAL_MASTER SEPM WHERE SEPM.Employee_ID = PSAM.Sent_To) AS Sent_To
											 ,      CASE WHEN AOM.IsActive =  1 THEN 'Yes' Else 'No' End as Status_Name
					 
													FROM ARTICLE_OPENING_MASTER AOM
													INNER JOIN ARTICLE_OPENING_DETAIL AOD ON AOD.Article_Request_ID = AOM.Article_Request_ID
													INNER JOIN SETUP_BRANCH_MASTER SBM    ON SBM.Branch_ID = AOM.Property_ID
													INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON AOM.Prepared_By = SEPM.Employee_ID
													INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.Employee_ID = SEPM.Employee_ID  
													LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
													INNER JOIN SETUP_CATEGORY_MASTER SCM ON SCM.Category_ID = AOD.Over_Group_ID
													INNER JOIN PROCUREMENT_SYSTEM_ACTIVITIES_MASTER PSAM ON PSAM.Transaction_ID = AOM.Article_Request_ID AND Form_ID = 335
													WHERE 1=1
													AND PSAM.System_Activity_ID = (
																						SELECT Max(System_Activity_ID) 
																						FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER                                                                   
																						WHERE AOM.Article_Request_ID = Transaction_ID                                             
																						AND Form_ID = 335
																						AND ActivityType_ID <> 18
																						GROUP BY Transaction_ID
																					)						
													AND (AOM.Property_ID = @Property_ID OR @Property_ID = '-1')
													AND (AOM.Transaction_ID LIKE '%' + @Article_Opening_ID + '%' OR @Article_Opening_ID = '-1')
													AND (AOM.Prepared_Date BETWEEN CONVERT(VARCHAR,@From_Date) AND DATEADD(DAY,1,CONVERT(VARCHAR,@To_Date)))
													AND (AOM.Department_ID = @Department OR @Department = '-1')
													AND (
														(@Status = '1' AND PSAM.Sent_To = @Employee_ID AND AOM.IsActive = 1 AND ISNULL(AOM.IsApproved_4,0) <> 1 and ISNULL(LastApproved,0) = 0)
														OR 
														(@Status = '2' AND ISNULL(AOM.IsApproved_4,0) <> 1 AND AOM.Prepared_By = @Employee_ID AND PSAM.Sent_To <> @Employee_ID  AND AOM.IsActive = 1 AND psam.Transaction_ID = AOM.Article_Request_ID)
														OR
														(@Status = '3' AND AOM.Prepared_By = @Employee_ID AND AOM.IsActive = 1 	AND ISNULL(AOM.IsApproved_4,0) = 1)
														OR
														(@Status = '4' AND AOM.IsActive = 0 AND AOM.Prepared_By = @Employee_ID)
														)
														)
													,GetData as(select COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX),@pageSize)) AS PageSize FROM data ) 
													SELECT * FROM DATA dd 
													CROSS JOIN GetData 
													ORDER BY dd.Transaction_ID OFFSET @StartRecord ROWS FETCH NEXT @pageSize ROWS ONLY OPTION (RECOMPILE);
END