IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_LIST_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_LIST_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass List Data.

AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-07-2018       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GATE_PASS_LIST_DATA] 
(
    @startRowIndex int,
	@Page_Size int,
	@Form_ID int,
	@Transaction_ID NVARCHAR(20) = NULL,
	@Status varchar(30)=NULL,
	@From_Date datetime = NULL,
	@To_Date datetime = NULL,
	@UserID varchar(25) = NULL,
	@Is_Returnable varchar(5) = NULL,
	@Issue_Type varchar(2) = NULL,
	@Issue_To varchar(100) = NULL,
	@Item varchar(500) = NULL,
    @PreparedByID varchar(20) = NULL,
	@CheckInCheckOut INT
)
AS

DECLARE @EmployeeID INT
,		@SQL varchar(max)
,		@SQLSAEmp varchar(max)
,		@SQLWHERE varchar(max)
,		@PageSize INT


IF @From_Date IS NULL OR @From_Date = ''
	BEGIN
		SELECT @From_Date = '1/1/1990'
	END
	IF @To_Date IS NULL OR @To_Date =''
	BEGIN
		SELECT @To_Date = '1/1/2999'
	END 

	SELECT @EmployeeID = Employee_ID
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE 1=1
	AND User_ID = @UserID


	SELECT 
	@PageSize = Page_Size
	FROM SETUP_PAGING_MASTER
	WHERE 
	1 = 1
	AND Form_Id = 322
	
	IF @Status='1'
	BEGIN
		SET @SQLSAEmp = ' AND Sent_To=''' + CAST(@EmployeeID AS VARCHAR(MAX)) + ''' '
	END
	ELSE
	BEGIN
		SET @SQLSAEmp = ' '
	END

Set @SQL = 'WITH data AS (
		SELECT DISTINCT 
		GM.Gatepass_ID
	,	GM.Transaction_ID
	,	CASE WHEN GM.Issue_Type = ''S'' THEN ''Supplier'' WHEN GM.Issue_Type = ''O'' THEN ''Other'' ELSE ''Property'' END AS Issue_Type
	,	CASE WHEN GM.Is_Returnable = 1 THEN ''Returnable'' ELSE ''Non-Returnable'' END AS Is_Returnable
	,	GM.Gatepass_Date
	,	CASE WHEN GM.Is_Active = 1 THEN ''Active'' ELSE ''Cancelled'' END AS Is_Active
	,	CASE WHEN ISNULL(GM.Is_Closed,0) = 0 THEN ''No'' ELSE ''Yes'' END AS Is_Closed
	,	(SELECT CONCAT_WS('' '',First_Name,Middle_Name,Last_Name) as EMP_NAME FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] WHERE Employee_ID = GM.Created_By_ID) AS Created_By_ID
	,	GM.Created_Date
	,	SEPM.User_ID AS ''Sent_To''
	,	(CONCAT_WS('' '',SEPM.First_Name,SEPM.Middle_Name,SEPM.Last_Name)) AS Sent_To_Name
	,	Sent_By=(Select First_Name + '' '' +Last_Name as EMP_NAME 
				FROM [SETUP_EMPLOYEE_PERSONAL_MASTER]
				WHERE [USER_ID] = SA.[User_ID])
	,	SA.Send_Date
	,	AMRR.Reason_Name
	,	SA.System_Activity_ID
	,   CASE WHEN gm.Issue_Type= ''S'' THEN ssm.Supplier_Name  WHEN gm.Issue_Type= ''O'' THEN sgodm.Gatepass_Other_Detail ELSE ISNULL(sbmm.Branch_Name,sbmm1.Branch_Name) END as IssueTO
		 '
	
SET @SQLWHERE = 'FROM Gatepass_Master GM
		
		LEFT JOIN Gatepass_Item_Detail GPID ON GPID.Gatepass_ID = GM.Gatepass_ID
		LEFT OUTER JOIN dbo.PROCUREMENT_SYSTEM_ACTIVITIES_MASTER AS SA ON GM.Gatepass_ID = SA.Transaction_ID
		INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ROUTING_REASONS AMRR ON AMRR.Reason_ID = SA.Reason_ID
		LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = SA.Sent_To
		LEFT JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = GPID.Item_ID
		LEFT JOIN setup_supplier_master ssm on ssm.Supplier_ID					= gm.Issue_To_ID
	    LEFT JOIN PSL.dbo.SETUP_BRANCH_MASTER sbmm on sbmm.Branch_ID					= gm.Issue_To_ID
		LEFT JOIN HHL.dbo.SETUP_BRANCH_MASTER sbmm1 on sbmm1.Branch_ID					= gm.Issue_To_ID
		LEFT JOIN SETUP_GATEPASS_OTHER_DETAIL_MASTER  sgodm on sgodm.Gatepass_Other_Detail_ID=gm.Issue_To_ID
		WHERE 1=1			
			
		AND SA.Form_ID = 322	
			 
		AND SA.System_Activity_ID = (
										SELECT top 1 System_Activity_ID
										FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER psm										
										WHERE Transaction_ID =GM.Gatepass_ID							
										AND Form_ID = 322	
										AND ActivityType_ID <> 18
										AND ActivityType_ID = (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE Transaction_ID =GM.Gatepass_ID AND Form_ID = 322	AND ActivityType_ID <> 18 ORDER BY System_Activity_ID DESC)
										And System_Activity_ID > isnull((select top 1 System_Activity_ID from PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =GM.Gatepass_ID  AND Form_ID = 322	AND ActivityType_ID <> 18 and ActivityType_ID <> (SELECT top 1 ActivityType_ID FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER WHERE  Transaction_ID =GM.Gatepass_ID  AND Form_ID = 322	AND ActivityType_ID <> 18 ORDER BY System_Activity_ID DESC) ORDER BY System_Activity_ID DESC),0)
										'+@SQLSAEmp+'
										ORDER BY System_Activity_ID DESC
									) 
		
		'

									-- old condition for single approvar
									--'SA.System_Activity_ID = (
									--	SELECT Max(System_Activity_ID) 
									--	FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER										
									--	WHERE GM.Gatepass_ID = Transaction_ID							
									--		 AND Form_ID = 322	
									--		 AND ActivityType_ID <> 18
									--	GROUP BY Transaction_ID
									--)'


IF (@From_Date IS NOT NULL AND @From_Date <> '') AND (@To_Date IS NOT NULL AND @To_Date <> '')
	SET @SQLWHERE = @SQLWHERE + ' AND GM.Created_Date BETWEEN DATEADD(DAY,-1, ''' +CONVERT(VARCHAR,@From_Date) +''') AND DATEADD(DAY,1,'''+ CONVERT(VARCHAR,@To_Date) +''') '

IF (@Transaction_ID IS NOT NULL AND @Transaction_ID  <> '' AND @Transaction_ID  <> '0'  )
	--SET @SQLWHERE = @SQLWHERE + ' AND GM.Gatepass_ID LIKE ''%' + CONVERT(VARCHAR,@Transaction_ID) + '%'' '
	SET @SQLWHERE = @SQLWHERE + ' AND GM.Transaction_ID LIKE ''%' + CONVERT(NVARCHAR,@Transaction_ID) + '%'' '

IF (@Is_Returnable IS NOT NULL AND @Is_Returnable <>'' AND @Is_Returnable <> -1 )
	SET @SQLWHERE = @SQLWHERE + ' AND GM.Is_Returnable = ' + CONVERT(VARCHAR,@Is_Returnable) + ' '

IF (@Issue_Type  IS NOT NULL AND @Issue_Type <> '' AND @Issue_Type <> '0' )
	SET @SQLWHERE = @SQLWHERE + ' AND GM.Issue_Type LIKE ''%' + CONVERT(VARCHAR,@Issue_Type) + '%'' '

IF (@Item IS NOT NULL AND @Item <> '' AND @Item <> '-1')
	SET @SQLWHERE = @SQLWHERE + ' AND ISIM.Name = ''' + CONVERT(VARCHAR,@Item) + ''' '

IF (@CheckInCheckOut IS NOT NULL AND @CheckInCheckOut <> '' AND @CheckInCheckOut <> '-1')
	SET @SQLWHERE = @SQLWHERE + ' SA.Reason_ID = ''' + CONVERT(VARCHAR,@CheckInCheckOut) + ''' '

IF (@PreparedByID IS NOT NULL AND  @PreparedByID <> '' AND @PreparedByID <> -1)
	SET @SQLWHERE = @SQLWHERE + ' AND GM.Created_By_ID =''' + CONVERT(VARCHAR,@PreparedByID) + ''' '

IF @Status <> ''
BEGIN
	IF @Status='1'
	BEGIN
		SET @SQLWHERE = @SQLWHERE + ' AND ISNULL(GM.Is_Closed,0) <> 1 AND SA.Sent_To =''' + CAST(@EmployeeID AS VARCHAR(MAX)) + '''  AND GM.Is_Active = 1 '
	END
	ELSE IF @Status='2'			
	BEGIN
		SET @SQLWHERE = @SQLWHERE + ' AND ISNULL(GM.Is_Closed,0) <> 1 AND GM.Created_By_ID =''' + CAST(@EmployeeID AS VARCHAR(MAX)) + ''' AND SA.Sent_To <>''' + CAST(@EmployeeID AS VARCHAR(MAX)) + ''' AND GM.Is_Active = 1 AND SA.Transaction_ID = GM.Gatepass_ID '
	END
	ELSE IF @Status='3'
	BEGIN
		SET @SQLWHERE = @SQLWHERE + ' AND GM.Created_By_ID =''' + CAST(@EmployeeID AS VARCHAR(MAX)) + '''  AND GM.Is_Active = 1 AND ISNULL(GM.Is_Closed,0) = 1'
	END
	ELSE IF @Status='4'
	BEGIN
		SET @SQLWHERE = @SQLWHERE + ' AND ISNULL(GM.Is_Closed,0) <> 1 AND GM.Created_By_ID =''' + CAST(@EmployeeID AS VARCHAR(MAX)) + ''' AND GM.Is_Active = 0 '
	END
END		

SET @SQL = @SQL+ @SQLWHERE + ' )

, GPLIST AS     (	
					SELECT MAX(so.System_Activity_ID) AS System_Activity_ID_PSAM
					FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER so 
					INNER JOIN Gatepass_Master d ON d.Gatepass_ID = so.Transaction_ID 
					AND so.Form_ID					=		322
					--AND ISNULL(d.Is_Closed,0) <> 1
					AND d.Is_Active = 1
					--AND so.Sent_To =''' + CAST(@EmployeeID AS VARCHAR(MAX)) + '''
					'+@SQLSAEmp+'
					Group by d.Gatepass_ID
				)
,GetDatabySno AS (		SELECT dd.*
						FROM DATA dd						
						INNER JOIN GPLIST d ON dd.System_Activity_ID = d.System_Activity_ID_PSAM
				  )
 
,GetData AS		(	SELECT	COUNT(*) AS Count	
					,		(SELECT ' + CONVERT(VARCHAR(MAX),@PageSize) + ') AS PageSize
					FROM GetDatabySno
				) 

SELECT * FROM GetDatabySno dd 
CROSS JOIN GetData ORDER BY dd.Gatepass_ID OFFSET '+CONVERT(VARCHAR(MAX),@startRowIndex)+ ' ROWS FETCH NEXT '+ CONVERT(VARCHAR(MAX),@PageSize) +'ROWS ONLY OPTION (RECOMPILE); '


--SELECT * FROM GetData WHERE SNO BETWEEN ' + CONVERT(Varchar,@startRowIndex) + ' AND ' + CONVERT(Varchar,@startRowIndex+@Page_Size) + ' ORDER BY SNO'
EXEC(@SQL +';SELECT COUNT(*) ''Count'' '+ @SQLWHERE)
PRINT(@SQL +';SELECT COUNT(*) ''Count'' ' + @SQLWHERE)

-- SELECT * FROM DATA WHERE SNO BETWEEN ' + CONVERT(Varchar,@startRowIndex) + ' AND ' + CONVERT(Varchar,@startRowIndex+@pageSize) + ' ORDER BY SNO'
--EXEC(@SQL +';SELECT COUNT(*) ''Count'' '+ @SQLWHERE)
--PRINT(@SQL +';SELECT COUNT(*) ''Count'' ' + @SQLWHERE)