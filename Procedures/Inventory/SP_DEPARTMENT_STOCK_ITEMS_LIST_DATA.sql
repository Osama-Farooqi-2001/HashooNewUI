IF OBJECTPROPERTY(OBJECT_ID('SP_DEPARTMENT_STOCK_ITEMS_LIST_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_DEPARTMENT_STOCK_ITEMS_LIST_DATA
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
   001       05-11-2019       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DEPARTMENT_STOCK_ITEMS_LIST_DATA] 
(
    @startRowIndex int,
	@Page_Size int,
	@Form_ID int,
	@From_Date datetime = NULL,
	@To_Date datetime = NULL,
	@UserID varchar(25) = NULL,
	@Department_ID varchar(20) = NULL,
	@Item nvarchar(25) = NULL,
    @PreparedByID varchar(20) = NULL,
	@Is_Closed nvarchar(50) = NULL
)
AS

DECLARE @EmployeeID INT
,		@PAGESIZE INT
,		@Property_ID INT

SELECT 
@PAGESIZE = Page_Size
FROM SETUP_PAGING_MASTER
WHERE 
1 = 1
AND Form_Id = @Form_ID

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

	SELECT @Property_ID = Branch_Id
	FROM SETUP_EMPLOYEE_PERSONAL_MASTER
	WHERE 1=1
	AND User_ID = @UserID

;WITH data AS 
	(
		
		SELECT DISTINCT
		DSM.Stock_ID
	,	SBM.Branch_Name
	,	SDM.Name
	,	DSM.Stock_Date
	,	CASE WHEN DSM.Is_Active = 1 THEN 'Active' ELSE 'Cancelled' END AS Is_Active
	,	CASE WHEN ISNULL(DSM.Is_Closed,0) = 0 THEN 'No' ELSE 'Yes' END AS Is_Closed
	,	(SELECT First_Name + CASE WHEN Middle_Name = '' THEN ' ' WHEN Middle_Name IS NULL THEN ' ' END + Last_Name as EMP_NAME FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] WHERE Employee_ID = DSM.Prepared_By_ID) AS Created_By_ID
	,	DSM.Prepared_Date	
	,	DSM.Comments	
		FROM DEPARTMENT_INVENTORY_STOCK_MASTER DSM
		INNER JOIN DEPARTMENT_INVENTORY_STOCK_DETAIL DSD ON DSD.Stock_ID = DSM.Stock_ID
		INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = DSM.Department_ID
		INNER JOIN SETUP_BRANCH_MASTER SBM ON SBM.Branch_ID = DSM.Property_ID
		INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM ON SEPM.Employee_ID = DSM.Prepared_By_ID
		
		WHERE 1=1			
		AND DSM.Property_ID = @Property_ID
		AND DSM.Is_Active = 1
		AND (DSM.Stock_Date BETWEEN CONVERT(VARCHAR,@From_Date) AND DATEADD(DAY,1,CONVERT(VARCHAR,@To_Date)))
		AND (DSM.Prepared_By_ID = @EmployeeID)
		AND (DSM.Department_ID = @Department_ID OR @Department_ID = '-1')
		AND (CAST(DSM.Is_Closed AS NVARCHAR(50)) = @Is_Closed OR @Is_Closed = '-1' OR @Is_Closed IS NULL)
		AND (DSD.Item_ID = @Item OR @Item = '' OR @Item IS NULL)
	),

--SELECT * FROM GetData WHERE SNO BETWEEN  CONVERT(Varchar,@startRowIndex)  AND CONVERT(Varchar,@startRowIndex+@Page_Size) ORDER BY SNO
--SELECT COUNT(*) 'Count'

GetData AS (select COUNT(*) AS Count,(SELECT CONVERT(VARCHAR(MAX),@PAGESIZE)) AS PageSize FROM data ) SELECT * FROM DATA dd CROSS JOIN GetData ORDER BY dd.Prepared_Date DESC OFFSET @startRowIndex ROWS FETCH NEXT @PAGESIZE ROWS ONLY OPTION (RECOMPILE);
