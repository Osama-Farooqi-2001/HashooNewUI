IF OBJECTPROPERTY(OBJECT_ID('SP_FX_LOGS_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_FX_LOGS_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: --

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______			_____________________________________
   001       19-02-2024      ZA				Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_FX_LOGS_INSERT]
(	
	@LogId						BIGINT,
	@MonthDate					NVARCHAR(25),
	@JsonRequest				NVARCHAR(MAX),
	@CreatedBy					NVARCHAR(60),
	@StatusCode					NVARCHAR(MAX),
	@PropertyId					BIGINT,
	@ResponseMessage			NVARCHAR(MAX)
)
AS
BEGIN --1
	
	SET NOCOUNT ON
	
	DECLARE @tState NVARCHAR(MAX)

	BEGIN TRY
	  
		BEGIN
	
		BEGIN TRANSACTION

			INSERT INTO FxFinanceLogs
			(

				Logdate
			,	Statuscode
			,	Requestbody
			,	Responsemessage
			,	Lastprocess
			,	Failureattempt
			,	IsDirty
			,	PropertyId
			,	MonthDate
			,	CreatedBy
			,	ParentId

			)
			VALUES
			(
				GETDATE()
			,	@StatusCode
			,	@JsonRequest
			,	@ResponseMessage
			,	GETDATE()
			,	0
			,	1
			,	@PropertyId
			,	@MonthDate
			,	@CreatedBy
			,	@LogId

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