IF OBJECTPROPERTY(OBJECT_ID('SP_CHECK_VALID_SAME_DEPARTMENTS'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHECK_VALID_SAME_DEPARTMENTS
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to check validations of departments.
AA = Azhar Ayub
ZA = Zuhair Ali
MO = Muhammad Owais
MN = Muhammad Nadman

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       ZA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE  [dbo].[SP_CHECK_VALID_SAME_DEPARTMENTS] 
(
	@p_Transaction_IDs		NVARCHAR(MAX)
,	@p_Department_IDs		NVARCHAR(MAX)
)
AS
	BEGIN
	   
		DECLARE @Department Table
		(
				iSNo					int IDENTITY(1,1)
		,		iDepartmentID			int
					 
		)
		DECLARE @Transaction_IDs Table
		(
					iSNo					int IDENTITY(1,1)
			,		iTransactionID			varchar(25)
					 
		)		
	        
		DECLARE @tState nvarchar(250)

   BEGIN TRY
	  BEGIN
		BEGIN TRANSACTION
		        
		        BEGIN
				
						INSERT INTO @Department
						(
							iDepartmentID						 
						)

						SELECT string
						FROM Value_Split(@p_Department_IDs, ',')
						WHERE LEN (STRING) > 0
						OPTION (MAXRECURSION 0)

						INSERT INTO @Transaction_IDs
						(
							iTransactionID						 
						)
						
						SELECT string
						FROM Value_Split(@p_Transaction_IDs, ',')
						WHERE LEN (STRING) > 0
						OPTION (MAXRECURSION 0)
			     END
				 
			SELECT DISTINCT DPT.iDepartmentID
			FROM @Transaction_IDs AMR
			INNER JOIN @Department DPT ON AMR.iSNo = DPT.iSNo

			COMMIT TRANSACTION

			END	
		END TRY

BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
END CATCH

END --1