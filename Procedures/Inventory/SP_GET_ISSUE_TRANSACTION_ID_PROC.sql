IF OBJECTPROPERTY(object_id('SP_GET_ISSUE_TRANSACTION_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ISSUE_TRANSACTION_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_ISSUE_TRANSACTION_ID]
	 @_Transaction_ID  nvarchar(Max)
AS 
Select Transaction_ID from Issue_master where Checked_Date Is Not NULL and Transaction_ID = @_Transaction_ID

  