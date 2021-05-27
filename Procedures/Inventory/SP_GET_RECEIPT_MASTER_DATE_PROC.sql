IF OBJECTPROPERTY(object_id('SP_GET_RECEIPT_MASTER_DATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_RECEIPT_MASTER_DATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_RECEIPT_MASTER_DATE]
	 @_issDate DateTime
AS 
Select MAX(Receipt_Date) from Receipt_Master Where Is_Active = 1 And CONVERT(date, receipt_date) = @_issDate

  