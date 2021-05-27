IF OBJECTPROPERTY(OBJECT_ID('SP_DEPARTMENT_UNSTOCK_ITEMS_DETAIL_TEMP_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_DEPARTMENT_UNSTOCK_ITEMS_DETAIL_TEMP_INSERT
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

CREATE PROCEDURE [dbo].[SP_DEPARTMENT_UNSTOCK_ITEMS_DETAIL_TEMP_INSERT] 
	(		
		@Issued_Qty						MONEY,
		@Opening_Balance				MONEY,
		@Item_ID						NVARCHAR(25),
		@Stock_Quantity					MONEY,
		@Unit_Price						MONEY,
		@Total_Amount					MONEY,
		@Session_ID						NVARCHAR(MAX),
		@Stock_ID						BIGINT
	)

	AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID bigint
			,       @tState Nvarchar(Max)

		BEGIN TRY
		 BEGIN --2
		   BEGIN TRANSACTION
	  
			 BEGIN --3
				
				IF EXISTS (SELECT Item_ID FROM DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP 
							WHERE 1=1
							AND Item_ID = @Item_ID
							AND Stock_ID = @Stock_ID
							AND Session_ID = @Session_ID)
				BEGIN
					
					UPDATE DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP
					SET Item_ID = @Item_ID
					,	Stock_Quantity = @Stock_Quantity
					,	Unit_Price = @Unit_Price
					,	Opening_Balance = @Opening_Balance
					,	Issued_Quantity = @Issued_Qty
					,	Total_Amount = @Total_Amount
					WHERE 1=1
					AND Item_ID = @Item_ID
					AND Stock_ID = @Stock_ID
					and Session_ID = @Session_ID
					

				END
				
				ELSE

				BEGIN

					INSERT INTO [DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP]
						(
								[Stock_ID],
								[Item_ID],
								[Opening_Balance],
								[Issued_Quantity],
								[Stock_Quantity],
								[Unit_Price],
								[Total_Amount],
								[Session_ID]
						)

					VALUES
						(
								@Stock_ID
						,		@Item_ID
						,		ISNULL(@Opening_Balance,0.00)
						,		ISNULL(@Issued_Qty,0.00)
						,		ISNULL(@Stock_Quantity,0.00)
						,		ISNULL(@Unit_Price,0.00)
						,		ISNULL(@Total_Amount,0.00)
						,		@Session_ID
						)
					
				END
			 END--3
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