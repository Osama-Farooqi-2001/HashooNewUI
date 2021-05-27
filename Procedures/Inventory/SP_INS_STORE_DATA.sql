IF OBJECTPROPERTY(OBJECT_ID('SP_INS_STORE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_INS_STORE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert Store Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        11-12-2017       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_INS_STORE_DATA]

	@Warehouse_Name		varchar(250)
,	@Address1			varchar(250)
,	@Address2			varchar(250)
,	@Address3			varchar(250)
,	@Phone_No			varchar(25)
,	@Fax_no				varchar(25)
,	@Category_ID		varchar(max)
,	@User				varchar(50)
,	@BranchId			int
,	@IsActive			bit

AS
BEGIN
DECLARE 
	@IDENT INT
,	@tState nvarchar(Max)
,	@Count INT
		DECLARE @CategoryTable TABLE
		(
			iSNo				int IDENTITY(1,1)
		,	CategoryId			int
		)

		SELECT @Count = COUNT(Warehouse_ID) 
		FROM setup_warehouse_master 
		WHERE 1=1
		AND Warehouse_Name = @Warehouse_Name 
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

						INSERT INTO setup_warehouse_master
						(
							Warehouse_Name
						,	Branch_Id
						,	Make_Id
						,	Make_Date
						,	Address1
						,	Address2
						,	Address3
						,	Phone_No
						,	Fax_no
						,	IsActive
						)

						VALUES
						(
							@Warehouse_Name
						,	@BranchId
						,	@User
						,	GETDATE()
						,	@Address1
						,	@Address2
						,	@Address3
						,	@Phone_No
						,	@Fax_no
						,	@IsActive
						)

						SET @IDENT = @@IDENTITY


						INSERT INTO SETUP_WAREHOUSE_DETAIL
						(
							Warehouse_ID
						,	Category_ID
						,	Created_Date
						,	Created_By
						,	Is_Active
						)
	
						SELECT 
							@IDENT
						,	CategoryId
						,	GETDATE()
						,	@User
						,	@IsActive 
	
						FROM @CategoryTable
	

	COMMIT TRANSACTION	

		SELECT @IDENT									 
END
		
END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH

END --1