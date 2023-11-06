

DECLARE	@return_value int

EXEC	@return_value = [dbo].[SP_GATE_PASS_LIST_DATA]
		@startRowIndex = 0,
		@Page_Size = 20,
		@Form_ID = 323,
		@Transaction_ID = NULL,
		@Status = N'1',
		@From_Date = NULL,
		@To_Date = NULL,
		@UserID = N'shaukat.mehmood',
		@Is_Returnable = NULL,
		@Issue_Type = N'0',
		@Item = NULL

SELECT	'Return Value' = @return_value

GO
