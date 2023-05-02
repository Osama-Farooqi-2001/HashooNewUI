USE [PSL]
GO
/****** Object:  StoredProcedure [dbo].[SP_SETUP_CHANGE_USER_PASSWORD_UPDATE]    Script Date: 2/28/2018 4:05:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[SP_SETUP_CHANGE_USER_PASSWORD_UPDATE]
(	 @User_ID 			[varchar](100) = NULL, 
	 @Current_Password 	[binary](16) = NULL, 
	 @New_Password 		[binary](16) = NULL, 
	 @Modified_By_ID 	[varchar](100) = NULL,
	 @Modified_Date 	[datetime] = NULL
) 
	 
AS 
SET NOCOUNT ON

--disabled temporarily for CMS login issue
--IF NOT EXISTS (SELECT [User_ID] FROM SETUP_Employee_Personal_MASTER
--		 Where IsActive=1 And [User_ID] = @User_ID And [Password] = @Current_Password)
		 
--BEGIN
--	SELECT '1' 
--END
--ELSE
BEGIN

		UPDATE [SETUP_EMPLOYEE_PERSONAL_MASTER] 
		SET  [Password]			= @New_Password
			 --[Modified_By_ID]	= @Modified_By_ID,
			 --[Modified_Date]	= @Modified_Date
		WHERE 
			 [User_ID]	 = @User_ID

		UPDATE ERPMembership.dbo.aspnet_Membership SET 
		LastPasswordChangedDate = @Modified_Date
		WHERE UserId = (
						  SELECT UserId FROM ERPMembership.dbo.aspnet_CustomProfile
						  WHERE UserName = @User_ID
						)


		
		UPDATE ERPMembership.dbo.aspnet_Membership SET 
		Is_Pass_Reset = 0
		WHERE UserId = (
						  SELECT UserId FROM ERPMembership.dbo.aspnet_CustomProfile
						  WHERE UserName = @User_ID
						)

		--BEGIN
 
		--	EXEC sp_execute_remote @data_source_name  = N'ERPMembershipRemoteReferenceData', 
		--	@stmt = N'SP_SETUP_CHANGE_USER_PASSWORD_UPDATE_REMOTE @User_ID', 
		--	@params = N'@User_ID varchar(100)',
		--	@User_ID = @User_ID

		--END
END



