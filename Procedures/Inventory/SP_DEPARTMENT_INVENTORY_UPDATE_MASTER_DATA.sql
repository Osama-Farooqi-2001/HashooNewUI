IF OBJECTPROPERTY(OBJECT_ID('SP_DEPARTMENT_INVENTORY_UPDATE_MASTER_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_DEPARTMENT_INVENTORY_UPDATE_MASTER_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure For updation of Departmental Inventory Master & Detail.
ZA = Zuhair Ali
MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        07-11-2019       ZA		Created.      
           
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_DEPARTMENT_INVENTORY_UPDATE_MASTER_DATA] 
(
	 @Stock_ID					BIGINT
	,@Department_ID				BIGINT
	,@Stock_Date				DATETIME
	,@Property_ID				BIGINT
	,@Is_Closed					BIT
	,@Employee_ID				BIGINT
	,@Comments					NVARCHAR(MAX)
	,@Session_ID				NVARCHAR(MAX)
)

AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @tState NVARCHAR(Max)

		BEGIN TRY
		 BEGIN
		   BEGIN TRANSACTION
		   
					UPDATE [DEPARTMENT_INVENTORY_STOCK_MASTER]
					SET
						Department_ID = @Department_ID,
						Stock_Date = @Stock_Date,
						Comments = @Comments,
						Is_Closed = @Is_Closed,
						Property_ID = @Property_ID,
						Modified_By_ID = @Employee_ID,
						Modified_Date = GETDATE(),
						Is_Active = 1

					WHERE 1=1
					AND Stock_ID = @Stock_ID					
			  			  
					DELETE FROM DEPARTMENT_INVENTORY_STOCK_DETAIL
					WHERE Stock_ID = @Stock_ID
			  
				    INSERT INTO DEPARTMENT_INVENTORY_STOCK_DETAIL(
					Stock_ID,
					Item_ID,
					Stock_Quantity,
					Unit_Price
					)

					SELECT 
						@Stock_ID,
						Item_ID,
						[Stock_Quantity],
						Unit_Price
				   FROM DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP
				   WHERE 1=1
				   AND Stock_ID = @Stock_ID
				   AND Stock_Quantity > 0

				   DELETE DEPARTMENT_INVENTORY_STOCK_DETAIL_TEMP
				   WHERE 1=1
				   AND Stock_ID = @Stock_ID
			 END
			 COMMIT TRANSACTION
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		ROLLBACK TRANSACTION
END CATCH
END --1