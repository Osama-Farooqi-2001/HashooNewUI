IF OBJECTPROPERTY(OBJECT_ID('SP_UPD_STORE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPD_STORE_DATA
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

CREATE PROCEDURE [dbo].[SP_UPD_STORE_DATA]

	@Warehouse_Id		int
,	@Warehouse_Name		nvarchar(250)
,	@Address1			nvarchar(250)
,	@Address2			nvarchar(250)
,	@Address3			nvarchar(250)
,	@Phone_No			nvarchar(25)
,	@Fax_no				nvarchar(25)
,	@Category_ID		nvarchar(max)
,	@User				nvarchar(50)
,	@BranchId			int
,	@IsActive			bit
AS
BEGIN
DECLARE @Count INT
, @tState nvarchar(Max)

DECLARE @CategoryTable TABLE
(
	iSNo				int IDENTITY(1,1)
,	CategoryId			int
)


BEGIN TRY
	  BEGIN
		BEGIN Transaction

	INSERT INTO @CategoryTable
                         (
                            CategoryId
                         )
                        SELECT string 
                            FROM Value_Split(@Category_ID, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)

	
	UPDATE setup_warehouse_master

	SET

	Warehouse_Name			=		@Warehouse_Name
,	Branch_Id				=		@BranchId
,	Edit_By					=		@User
,	Edit_Date				=		GETDATE()
,	Address1				=		@Address1
,	Address2				=		@Address2
,	Address3				=		@Address3
,	Phone_No				=		@Phone_No
,	Fax_no					=		@Fax_no
,	IsActive				=		@IsActive
	WHERE 1=1

	AND Warehouse_ID		=		@Warehouse_Id

	DELETE SETUP_WAREHOUSE_DETAIL
	WHERE 1=1
	AND Warehouse_ID = @Warehouse_Id


	INSERT INTO SETUP_WAREHOUSE_DETAIL
	(
		Warehouse_ID
	,	Category_ID
	,	Created_Date
	,	Created_By
	,	Is_Active
	)
	
	SELECT 
		@Warehouse_Id
	,	CategoryId
	,	GETDATE()
	,	@User
	,	@IsActive 
	
	FROM @CategoryTable
	

	COMMIT TRANSACTION	

		SELECT @Warehouse_Id									 
END
		
END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1