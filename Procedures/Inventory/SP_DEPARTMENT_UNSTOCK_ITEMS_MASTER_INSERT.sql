IF OBJECTPROPERTY(OBJECT_ID('SP_DEPARTMENT_UNSTOCK_ITEMS_MASTER_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_DEPARTMENT_UNSTOCK_ITEMS_MASTER_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Department Unstock Items Master Insert.

AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       11-05-2019       ZA			  Created.         
   
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DEPARTMENT_UNSTOCK_ITEMS_MASTER_INSERT] 
	(		
		@Department_ID					BIGINT,
		@Stock_Date						DATETIME,
		@Is_Closed						BIT,
		@Property_ID					BIGINT,
		@Prepared_By_ID					BIGINT,
		@Session_ID						NVARCHAR(50),
		@Comments						NVARCHAR(MAX)
	)

	AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID bigint
			,       @tState Nvarchar(Max)

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION
	  
			 BEGIN
				INSERT INTO [DEPARTMENT_INVENTORY_STOCK_MASTER]
					 (
						[Department_ID],
						[Stock_Date],
						[Is_Closed],
						[Comments],
						[Property_ID],
						[Prepared_By_ID],
						[Prepared_Date],
						[Is_Active]
					)
				  VALUES
						 (
							@Department_ID,
							@Stock_Date,
							@Is_Closed,
							@Comments,
							@Property_ID,
							@Prepared_By_ID,
							GETDATE(),
							1
						 )
			      END

				  SET @IdentityID = @@IDENTITY
				  
              BEGIN

				  INSERT INTO [DEPARTMENT_INVENTORY_STOCK_DETAIL]
						(
								[Stock_ID],
								[Item_ID],
								[Stock_Quantity],
								[Unit_Price]
						)

				  SELECT @IdentityID
				  ,      Item_ID
				  ,      ISNULL(Stock_Quantity,0)
				  ,      ISNULL(Unit_Price,0)
				  FROM DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP
				  WHERE 1=1
				  AND Session_ID = @Session_ID
				  AND Stock_Quantity > 0

				  DELETE DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP
				  WHERE 1=1
				  AND Session_ID = @Session_ID

			  END

			COMMIT TRANSACTION
				SELECT @IdentityID
			END	
		END TRY

	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH
END --1