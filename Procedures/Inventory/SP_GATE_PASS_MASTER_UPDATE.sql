IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_MASTER_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_MASTER_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Pass Master Insert.
AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-07-2018       ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GATE_PASS_MASTER_UPDATE] 
	(
		@Gatepass_ID					BIGINT,
		@Is_Returnable					BIT,
		@Issue_Type						VARCHAR(2),
		@Issue_To_ID					BIGINT,
		@Reason_ID						BIGINT,
		@Modified_BY_ID					BIGINT,
		@ActualReturnDate               DATETIME = NULL,
		@ExpectedReturndate             DATETIME = NULL,
		@Gatepass_Instructions			nvarchar(1000),
		@Gatepass_Source_Detail			GATEPASS_SOURCE_DETAIL	READONLY,
		@Gatepass_Item_Detail			GATE_PASS_DETAIL		READONLY
	)

	AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE	@tState Nvarchar(Max)

		BEGIN TRY
		 BEGIN
		   BEGIN Transaction
		   -- update gate pass master
			 BEGIN
				Update [Gatepass_Master]
					 SET
						[Gatepass_Reason_ID]=@Reason_ID,
						[Is_Returnable]=@Is_Returnable,
						[Issue_Type]=@Issue_Type,
						[Issue_To_ID]=@Issue_To_ID,
						[Modified_By_ID]=@Modified_BY_ID,
						[Modified_Date]=GETDATE(),
						Actual_Return_Date=@ActualReturnDate,
						Expected_Return_Date=@ExpectedReturndate,
						Gatepass_Instructions=@Gatepass_Instructions
				where
				Gatepass_ID=@Gatepass_ID
			  END
			  -- update source detail
			  BEGIN
			  delete from Gatepass_Source_Detail where Gatepass_ID=@Gatepass_ID
				   INSERT INTO Gatepass_Source_Detail
				   (
				    [Gatepass_ID],
					[Issue_ID]
				   )
				   SELECT DISTINCT
				    @Gatepass_ID
				   ,Issue_Name
				   FROM @Gatepass_Source_Detail
				   where Issue_ID is not null
			  END
			  -- update item detail
              BEGIN
			  delete from [Gatepass_Item_Detail] where Gatepass_ID=@Gatepass_ID
			  INSERT INTO [Gatepass_Item_Detail]
					(
							[Gatepass_ID],
							[Item_ID],
							[Description],
							[Serial_No],
							[Quantity]
					)

			  SELECT @Gatepass_ID
			  ,      Item_ID
			  ,      Description
			  ,      Serial_No
			  ,      Quantity
			  FROM @Gatepass_Item_Detail
					
			  END

			COMMIT TRANSACTION

			SELECT @Gatepass_ID
						
			 
			END	
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1