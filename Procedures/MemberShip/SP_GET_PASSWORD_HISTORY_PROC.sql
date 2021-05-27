USE [PSL]
GO
/****** Object:  StoredProcedure [dbo].[SP_GET_PASSWORD_HISTORY]    Script Date: 2/28/2018 4:02:12 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--SP_GET_PASSWORD_HISTORY 'mehjabeen.ayub'
ALTER PROCEDURE [dbo].[SP_GET_PASSWORD_HISTORY]
@user_ID varchar(50)
AS
BEGIN
	DECLARE @COUNT int
	SET @COUNT = (
					SELECT ISNULL
					(
						(SELECT top 1 1 FROM dbo.Password_History
						where userID = @user_ID), 0
					)
				  )

	IF @COUNT = 0
	SELECT '0'

	ELSE
	SELECT * FROM dbo.Password_History
	where userID = @user_ID
END



