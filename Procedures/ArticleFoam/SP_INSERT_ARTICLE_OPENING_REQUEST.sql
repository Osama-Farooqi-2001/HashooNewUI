IF OBJECTPROPERTY(OBJECT_ID('SP_INSERT_ARTICLE_OPENING_REQUEST'), N'IsProcedure') = 1
DROP PROCEDURE SP_INSERT_ARTICLE_OPENING_REQUEST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert Article Opening Data.

MO = MUHAMMAD OWAIS


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        26-02-2019       MO	Created.                  
_________    ___________    _______ _____________________________________
  002        15-04-2019       MO     Update and add store item.  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_INSERT_ARTICLE_OPENING_REQUEST]

	@Property_ID					INT
,	@Department_ID					INT
,	@Effective_Date					DATETIME
,	@Make_ID						INT
,	@Sent_To						INT
,	@Article_Opening_Detail			ARTICLE_OPENING_DETAIL readonly
AS

	BEGIN --1

		SET NOCOUNT ON
			DECLARE @IdentityID NVARCHAR(MAX)
			,       @tState NVARCHAR(Max)
			,       @TransactionID NVARCHAR(Max)
			,       @FiscalYear VARCHAR(10)
			,		@Prefix VARCHAR(5) 

		BEGIN TRY
		 BEGIN
		  BEGIN Transaction
		   
			  BEGIN 
					INSERT INTO [ARTICLE_OPENING_MASTER]
					(
						Transaction_ID
					   ,Property_ID
					   ,Department_ID
					   ,Effective_Date
					   ,Prepared_By
					   ,Prepared_Date
					   ,IsActive
					)
					VALUES
					(
						'AR'
					   ,@Property_ID
					   ,@Department_ID
					   ,@Effective_Date
					   ,@Make_ID
					   ,GETDATE()
					   ,1
					)
				    
					Set @IdentityID = @@identity

			  END

			  BEGIN
				   INSERT INTO ARTICLE_OPENING_DETAIL
				   (
					Article_Request_ID
				   ,Article_Name
				   ,Description
				   ,Over_Group_ID
				   ,Major_Group_ID
				   ,Item_Group_ID
				   ,Unit_Of_Measurement
				   ,Expense_Type
				   ,Item_Type
				   ,Perishable
				   ,Most_Frequent
				   ,Serialized
				   ,Is_Store_Item
				   )

				SELECT 
				    @IdentityID
				   ,upper(Article_Name)
				   ,UPPER(Description)
				   ,Over_Group_ID
				   ,Major_Group_ID
				   ,Item_Group_ID
				   ,Unit_Of_Measurement
				   ,Expense_Type
				   ,Item_Type
				   ,CASE WHEN Perishable = 'Yes' THEN 1 ELSE 0 END
				   ,CASE WHEN Most_Frequent = 'Yes' THEN 1 ELSE 0 END
				   ,CASE WHEN Serialized = 'Yes' THEN 1 ELSE 0 END
				   ,CASE WHEN Is_Store_Item = 'Yes' THEN 1 ELSE 0 END
		       FROM @Article_Opening_Detail
			  END

			  
					UPDATE [ARTICLE_OPENING_MASTER]
					SET Transaction_ID = 'AR' + @IdentityID
					WHERE 1=1
					and Article_Request_ID = @IdentityID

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