IF OBJECTPROPERTY(OBJECT_ID('SP_Post_Fx_Finance_STARTUP_DATA_REPORT'), N'IsProcedure') = 1
DROP PROCEDURE SP_Post_Fx_Finance_STARTUP_DATA_REPORT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_Post_Fx_Finance_STARTUP_DATA_REPORT] --'rabia.ashkar',1
@Userid varchar(50),
@companyid Int
AS
BEGIN
DEClARE @BranchID int 

		select @BranchID= Branch_Id from SETUP_EMPLOYEE_PERSONAL_MASTER where user_id = @Userid

		-- table 0
		select mcu.CompanyID,CompanyName
		from ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER mcu
		INNER JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES mc ON mc.CompanyID = mcu.CompanyID
		where UserName=  @Userid and mcu.CompanyID=@companyid

		-- table 1
		SELECT Branch_ID,Branch_Name
		FROM SETUP_BRANCH_MASTER
		WHERE 1=1
		AND Branch_ID = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1 = 1 AND User_ID = @Userid)
		AND IsActive= 1

		-- table 2
        SELECT Branch_ID , Branch_Name
		FROM SETUP_BRANCH_MASTER
		WHERE 1=1
		AND IsActive= 1
		Order by Branch_Name
		-- table 3

		select isnull((select top 1 Month_Closed as Month_Closed from SETUP_MONTHLY_CLOSING_MASTER where 
		Property_id=@BranchID 
		--and (MONTH(Closing_Month)=MONTH(getdate()) and YEAR(Closing_Month)=YEAR(getdate())) -- this month
		--and CONVERT(DATE,Closing_Month) BETWEEN '2022-12-01' AND '2022-12-31'
		and isposted is null  -- for this month 
		and Month_Closed=1
		and IsActive=1),0) as Month_Closed
	
END