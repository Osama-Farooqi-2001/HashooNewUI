

DECLARE	@return_value int

EXEC	@return_value = [dbo].[SP_GATE_PASS_LIST_DATA]
		@startRowIndex = 2,
		@Page_Size = 20,
		@Form_ID = 323,
		@Transaction_ID = NULL,
		@Status = N'3',
		@From_Date = NULL,
		@To_Date = NULL,
		@UserID = N'iftikhar.ahmed',
		@Is_Returnable = NULL,
		@Issue_Type = N'0',
		@Item = NULL,
		@PreparedByID = NULL,
		@CheckInCheckOut = -1

SELECT	'Return Value' = @return_value

GO
