IF OBJECTPROPERTY(OBJECT_ID('[SP_Post_Fx_Finance_DATA]'), N'IsProcedure') = 1
DROP PROCEDURE [SP_Post_Fx_Finance_DATA]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_Post_Fx_Finance_DATA]
@PropertyID Int
AS
BEGIN
 update SETUP_MONTHLY_CLOSING_MASTER set IsPosted=0  where 
 Property_id=@PropertyID and (MONTH(Closing_Month)=MONTH(getdate()) and YEAR(Closing_Month)=YEAR(getdate()))
END


