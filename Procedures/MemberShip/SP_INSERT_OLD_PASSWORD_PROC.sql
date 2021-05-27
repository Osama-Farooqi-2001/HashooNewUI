USE [PSL]
GO
/****** Object:  StoredProcedure [dbo].[SP_INSERT_OLD_PASSWORD]    Script Date: 2/28/2018 4:11:33 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[SP_INSERT_OLD_PASSWORD]
@User_ID VARCHAR(50),
@Old_Password VARCHAR(128),
@Date DATETIME

AS
BEGIN
 
 
			EXEC sp_execute_remote @data_source_name  = N'ERPMembershipRemoteReferenceData', 
			@stmt = N'SP_INSERT_OLD_PASSWORD_REMOTE @User_ID,@Old_Password,@Date', 
			@params = N'@User_ID VARCHAR(50),@Old_Password VARCHAR(128),@Date DATETIME',
			@User_ID = @User_ID,@Old_Password = @Old_Password,@Date = @Date

		 
END


