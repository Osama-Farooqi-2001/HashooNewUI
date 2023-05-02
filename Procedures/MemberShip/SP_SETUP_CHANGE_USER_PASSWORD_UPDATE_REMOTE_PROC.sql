/****** Object:  StoredProcedure [dbo].[SP_SETUP_CHANGE_USER_PASSWORD_UPDATE]    Script Date: 2/28/2018 4:05:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Alter PROCEDURE [dbo].[SP_SETUP_CHANGE_USER_PASSWORD_UPDATE_REMOTE]
(	 @User_ID 			[varchar](100) = NULL 
	  
) 
	 
AS 
SET NOCOUNT ON

 
BEGIN

	 

	UPDATE dbo.aspnet_Membership SET 
	Is_Pass_Reset = 0
	WHERE UserId = (
					  SELECT UserId FROM dbo.aspnet_CustomProfile
					  WHERE UserName = @User_ID
					)

END



