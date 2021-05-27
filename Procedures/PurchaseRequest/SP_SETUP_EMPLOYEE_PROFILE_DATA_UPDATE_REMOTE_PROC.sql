
/****** Object:  StoredProcedure [dbo].[SP_GET_COMPANY]    Script Date: 1/18/2018 10:10:50 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_SETUP_EMPLOYEE_PROFILE_DATA_UPDATE_REMOTE]
	 @IsLocked bit
	,@Email varchar(50)
	,@userID Nvarchar(250)
As
BEGIN
IF  (ISNULL(@userID ,'') <> '')
					  BEGIN 
							 UPDATE ERPMembership.dbo.aspnet_Membership 
							 set IsLockedOut  = @IsLocked,
								 Email = @Email,
								 LoweredEmail = @Email
							 WHERE UserId = (SELECT UserId FROM ERPMembership.dbo.aspnet_CustomProfile  AECP WHERE AECP.USERNAME = @userID)
                     
							 UPDATE ERPMembership.dbo.aspnet_CustomProfile
							 set Email = @Email
							 WHERE UserName = @userID
					  END
END