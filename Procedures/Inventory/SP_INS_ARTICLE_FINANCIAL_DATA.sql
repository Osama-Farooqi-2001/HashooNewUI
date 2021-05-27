IF OBJECTPROPERTY(OBJECT_ID('SP_INS_ARTICLE_FINANCIAL_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_INS_ARTICLE_FINANCIAL_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Insert Article Financial Data.

ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        11-12-2017       ZA  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_INS_ARTICLE_FINANCIAL_DATA]

	@Warehouse_ID					varchar(25)
,	@ItemId							varchar(25)
,	@Make_ID						varchar(25)
,	@UnitPrice						int
,	@Status							int
,	@Item_Nature_ID					int
,	@CurrentBalanceID				int
,	@BalanceQuantity				int

AS
BEGIN

DECLARE @tState VARCHAR(100)

BEGIN TRY
	  BEGIN
		BEGIN Transaction

	INSERT INTO FINANCIAL_YEAR_BALANCE
	(
		Current_Balance_ID
	,	Item_ID
	,	Balance_Quantity
	,	Balance_Date
	,	Warehouse_ID
	,	Item_Nature_ID
	,	Status_ID
	,	Created_By_ID
	,	Created_Date
	,	Unit_Price
	)

	VALUES
	(
		@CurrentBalanceID
	,	@ItemId
	,	@BalanceQuantity
	,	GETDATE()
	,	@Warehouse_ID
	,	@Item_Nature_ID
	,	@Status
	,	@Make_ID
	,	GETDATE()
	,	@UnitPrice
	)	

	COMMIT TRANSACTION	

END
		
END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
	END CATCH


END --1