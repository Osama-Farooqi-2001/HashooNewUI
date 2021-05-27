USE [HHL]
GO

DECLARE	@return_value int

EXEC	@return_value = [dbo].[SP_GATE_PASS_LIST_DATA]
		@startRowIndex = 0,
		@Page_Size = 20,
		@Form_ID = 323,
		@Transaction_ID = NULL,
		@Status = N'2',
		@From_Date = NULL,
		@To_Date = NULL,
		@UserID = N'mohammad.raheel',
		@Is_Returnable = N'-1',
		@Issue_Type = N'0',
		@Item = N'USB 8 GB KINGSTON'

SELECT	'Return Value' = @return_value

GO
