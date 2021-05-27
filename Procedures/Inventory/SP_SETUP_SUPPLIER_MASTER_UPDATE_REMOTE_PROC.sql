IF OBJECTPROPERTY(object_id('SP_SETUP_SUPPLIER_MASTER_UPDATE_REMOTE'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_SUPPLIER_MASTER_UPDATE_REMOTE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/


Create PROCEDURE [dbo].[SP_SETUP_SUPPLIER_MASTER_UPDATE_REMOTE]
	( 
	 @p_CompanyIDs                  [Nvarchar](250) = null,
	 @User_ID                       [Nvarchar](250) = null
	  
	 )
AS
BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)
			
		    DECLARE @CompanyList Table
			(
					 iSNo               int IDENTITY(1,1)
				,    iCompanyName       Nvarchar(250)
			)
		 BEGIN TRY
		     BEGIN
		       BEGIN Transaction
			     BEGIN

			         INSERT INTO @CompanyList
                         (
                            iCompanyName
                         )
                        SELECT string 
                            FROM Value_Split(@p_CompanyIDs, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)    

			     END
				  BEGIN
					  DELETE dbo.MEMBERSHIP_COMPANIES_USER
					  WHERE 1=1
					  AND [UserName] = @User_ID
				  END
					 BEGIN
					 INSERT INTO dbo.MEMBERSHIP_COMPANIES_USER (       
													  CompanyID
													 ,UserName
													 )
												 SELECT mc.CompanyID,@User_ID
												 FROM @CompanyList cl
												 INNER JOIN dbo.MEMBERSHIP_COMPANIES mc ON cl.iCompanyName = mc.CompanyName
					 END

            Commit Transaction		
					SELECT @IdentityID
			    END	
		END TRY
	BEGIN CATCH
				SET @tState = ERROR_MESSAGE()
				SELECT @tState		
			Rollback Transaction
		END CATCH
	END --1