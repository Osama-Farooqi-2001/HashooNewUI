IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_CATEGORY_MASTER_GET_MAIN'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_CATEGORY_MASTER_GET_MAIN
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Store Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        11-12-2017       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/
 -- SP_SETUP_CATEGORY_MASTER_GET 0,0
CREATE PROCEDURE [dbo].[SP_SETUP_CATEGORY_MASTER_GET_MAIN]
(
 @Root_Category_ID as bigint
,@p_Category_ID      as bigInt
)
AS
BEGIN
--DECLARE @Root_Category_ID bigint
--SET @Root_Category_ID=0

DECLARE @lvl int, @line char(20)
DECLARE @Category_Name nvarchar(200),@Make_ID nvarchar(40),@Make_Date datetime,@Edit_Date datetime,@Edit_By nvarchar(40),@Category_Code varchar(50),@COA_ID varchar(30)
DECLARE @Category_ID BigInt,@PID Bigint,@COA_Expense_ID Nvarchar(100)


Declare @SNO int
SET @SNO=0
Declare @Categories Table (
			Category_ID BigInt,
			Category_Name nvarchar(200),
			Make_ID nvarchar(40),
			Make_Date datetime,
			Edit_Date datetime,
			Edit_By nvarchar(40),
			Category_Code varchar(50),
			Root_Category_ID BigInt,
			Depth int,
			SNO int,
			COA_ID varchar(30),
			COA_Expense_ID nvarchar(20)
	)

CREATE TABLE #stack (
						myid bigint, 
						lvl int,
						Category_Name nvarchar(200),
						Make_ID nvarchar(40),
						Make_Date datetime,
						Edit_Date datetime,
						Edit_By nvarchar(40),
						Category_Code varchar(50),
						Root_Category_ID bigint,
						COA_ID varchar(30),
						COAExpense VARCHAR(30)				
					)	--ALTERa tempory stack.
Create UNIQUE CLUSTERED INDEX 
idx_uc_myid
ON 
#stack(myid)

INSERT INTO #stack VALUES (@Root_Category_ID, 1,'','',getdate(),getdate(),'','',Null,'','')	--Insert current node to the stack.

SELECT @lvl = 1				
WHILE @lvl > 0					--From the top level going down.
BEGIN
	IF EXISTS (SELECT * FROM #stack WHERE lvl = @lvl)
	BEGIN
		 SELECT 
			@Root_Category_ID = myid,
			@Category_Name = Category_Name,
			@Make_ID = Make_ID,
			@Make_Date = Make_Date,
			@Edit_Date = Edit_Date,
			@Edit_By = Edit_By,
			@Category_Code = Category_Code,
			@COA_ID = COA_ID,
			@PID = Root_Category_ID,
			@COA_Expense_ID = COAExpense --Find the first node that matches current node's name.
	     FROM #stack
	     WHERE lvl = @lvl

	    
		if @PID=0
		BEGIN
			SET @SNO=@SNO+1
		END
		Insert Into @Categories(
								Category_ID,
								Category_Name,
								Make_ID,
								Make_Date,
								Edit_Date,
								Edit_By,
								Category_Code,
								Root_Category_ID,
								Depth,SNO,
								COA_ID,
								COA_Expense_ID
							   ) 
							   values
							   (
								@Root_Category_ID,
								@Category_Name,
								@Make_ID,
								@Make_Date,
								@Edit_Date,
								@Edit_By,
								@Category_Code,
								@PID,
								@lvl- 1,
								@SNO,
								@COA_ID,
								@COA_Expense_ID
								)		
		DELETE FROM #stack
	    WHERE lvl = @lvl
	    AND myid = @Root_Category_ID	--Remove the current node from the stack.

	    INSERT #stack		--Insert the childnodes of the current node into the stack.
	    SELECT Category_ID as myid,
		       @lvl + 1,
			   Category_Name,
			   Make_ID,
			   Make_Date,
			   Edit_Date,
			   Edit_By,
			   Category_Code,
			   Root_Category_ID,
			   COA_ID,
			   COAExpense
	    FROM setup_category_master
	    WHERE 1=1
		AND Root_Category_ID = @Root_Category_ID

	    IF @@ROWCOUNT > 0		--If the previous statement added one or more nodes, go down for its first child.
        SELECT @lvl = @lvl + 1	--If no nodes are added, check its brother nodes.

	END
	ELSE
		SELECT @lvl = @lvl - 1		--Back to the level immediately above.

END

DROP TABLE #stack

SELECT 
	C.SNO,
	C.Category_ID,
	C.Root_Category_ID,
	C.Depth,
	C.Category_Name,
	C.Make_ID,
	C.Make_Date,
	C.Edit_Date,
	C.Edit_By,
	C.COA_ID,
	Isnull(C.Category_Code,'')Category_Code,convert(varchar,Category_ID)+'|'+Category_Name+'|'+Isnull(Category_Code,'') as CategoryData,
	COA_Expense_ID
FROM @Categories C where C.Root_Category_ID is not NULL
AND Root_Category_ID IN (Select Category_ID from SETUP_CATEGORY_MASTER Where 1=1 AND (Root_Category_ID = @p_Category_ID OR @p_Category_ID = -1))

--UNION ALL

--SELECT 
--	C.SNO,
--	C.Category_ID,
--	C.Root_Category_ID,
--	C.Depth,
--	C.Category_Name,
--	C.Make_ID,
--	C.Make_Date,
--	C.Edit_Date,
--	C.Edit_By,
--	C.COA_ID,
--	Isnull(C.Category_Code,'')Category_Code,convert(varchar,Category_ID)+'|'+Category_Name+'|'+Isnull(Category_Code,'') as CategoryData,
--	COA_Expense_ID
--FROM @Categories C where C.Root_Category_ID is not NULL
--AND Category_ID IN (Select Category_ID from SETUP_CATEGORY_MASTER Where (Root_Category_ID = @p_Category_ID OR @p_Category_ID = -1))

ORDER BY Category_Code
--ORDER BY Category_Name
--SNO

--SELECT SNO,Depth,Category_ID,Root_Category_ID,Category_Name FROM 
--@Categories where Root_Category_ID is not NULL

--;WITH DATA AS (
--				SELECT 
--					SNO,
--					MAX(Depth)Depth 
--				FROM @Categories 
--where Root_Category_ID is not NULL
--Group BY SNO
--)
--SELECT 
--	C.Category_ID,
--	C.Root_Category_ID,
--	C.Depth,
--	C.Category_Name,
--	C.Make_ID,
--	C.Make_Date,
--	C.Edit_Date,
--	C.Edit_By,
--	isnull(C.Category_Code,'')Category_Code,convert(varchar,Category_ID)+'|'+Category_Name+'|'+Isnull(Category_Code,'') as CategoryData,
--	C.COA_ID,
--	COA_Expense_ID
--FROM @Categories C 
--JOIN Data D on C.SNO=D.SNO AND C.Depth=D.Depth
--WHERE 1=1
END