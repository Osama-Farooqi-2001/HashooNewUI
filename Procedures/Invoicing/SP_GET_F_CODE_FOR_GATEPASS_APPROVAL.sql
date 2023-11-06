IF OBJECTPROPERTY(object_id('SP_GET_F_CODE_FOR_GATEPASS_APPROVAL'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_F_CODE_FOR_GATEPASS_APPROVAL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Functional Code For Gate Pass Approval.
AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-07-2018      ZA			  Created.     
                
</ChangeLog>

*******************************************************************************
*/

	
CREATE PROCEDURE [dbo].[SP_GET_F_CODE_FOR_GATEPASS_APPROVAL]
(
  @p_Form_ID            INT
 ,@p_Property_ID        INT 
 ,@p_Approval_Sequence  INT
 ,@GatePassID           nvarchar(100)
 ,@Is_Returnable		bit=null
 ,@Issue_Type			char(2)='-1'
 ,@EmployeeID			nvarchar(100)=null
)
 
AS

  BEGIN --1

   DECLARE @isHOD bit,@EmployeeHODID int, @FirsApproved INT, @FCode INT, @SecondLastApproval int,@ThirdLastApproval int,@isSecondLastApproval int=0, @isThirdLastApproval INT =0

			select top 1 @isHOD=Is_HOD from Gatepass_Workflow_Setup
			where Form_ID = @p_Form_ID
			AND Property_ID = @p_Property_ID
			AND Approval_Sequence = @p_Approval_Sequence
			AND Is_Active = 1
			AND (Is_Returnable = @Is_Returnable or @Is_Returnable is null)
			AND (Issue_Type = @Issue_Type or @Issue_Type='-1')
			order by Is_HOD desc
	
	IF (@Is_Returnable = 1)
	BEGIN

			SELECT @FCode = ECM.F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER ECM
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = ECM.Employee_ID
			WHERE EPM.User_ID = @EmployeeID

			(SELECT TOP 1  @FirsApproved = 
		
			CASE WHEN IsFirstApproved = 1 THEN F_Code ELSE 0 END 
			FROM Gatepass_Workflow_Setup
			
			WHERE 1=1			
			
			AND Property_ID = @p_Property_ID
			AND Is_Active = 1
			AND (Is_Returnable = 1)
			AND (Issue_Type = @Issue_Type or @Issue_Type='-1')
			AND IsFirstApproved = 1)

			SELECT TOP 1 
			@SecondLastApproval= (Approval_Sequence - 1)
		,	@ThirdLastApproval = @FirsApproved
			FROM Gatepass_Workflow_Setup
			
			WHERE 1=1			
			AND Form_ID = @p_Form_ID
			AND Property_ID = @p_Property_ID
			AND Is_Active = 1
			AND (Is_Returnable = 1)
			AND (Issue_Type = @Issue_Type or @Issue_Type='-1')
			AND Is_Last_Approval = 1

			IF(@SecondLastApproval=@p_Approval_Sequence)
			BEGIN
			SET @isSecondLastApproval=1
			END

			IF(@ThirdLastApproval=@FCode)
			BEGIN
			SET @isThirdLastApproval=1
			END
	END

	IF (@Is_Returnable = 0)
	BEGIN

			SELECT @FCode = ECM.F_Code FROM SETUP_EMPLOYEE_COMPANY_MASTER ECM
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPM ON EPM.Employee_ID = ECM.Employee_ID
			WHERE EPM.User_ID = @EmployeeID

			(SELECT TOP 1  @FirsApproved = 
		
			CASE WHEN IsFirstApproved = 1 THEN F_Code ELSE 0 END 
			FROM Gatepass_Workflow_Setup
			
			WHERE 1=1			
			
			AND Property_ID = @p_Property_ID
			AND Is_Active = 1
			AND (Is_Returnable = 1)
			AND (Issue_Type = @Issue_Type or @Issue_Type='-1')
			AND IsFirstApproved = 1)

			SELECT TOP 1 
			@SecondLastApproval= (Approval_Sequence - 1)
		,	@ThirdLastApproval = @FirsApproved
			FROM Gatepass_Workflow_Setup
			
			WHERE 1=1			
			AND Form_ID = @p_Form_ID
			AND Property_ID = @p_Property_ID
			AND Is_Active = 1
			AND (Is_Returnable = 0)
			AND (Issue_Type = @Issue_Type or @Issue_Type='-1')
			AND IsCheckOutUser = 1

			IF(@SecondLastApproval= @p_Approval_Sequence -1)
			BEGIN
			SET @isSecondLastApproval=1
			END

			IF(@ThirdLastApproval=@FCode)
			BEGIN
			SET @isThirdLastApproval=1
			END
	END

	if @isHOD=1
	begin 
		IF (@EmployeeID IS NULL OR @EmployeeID = '')
		BEGIN
		SELECT @EmployeeID =	(SELECT User_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID= (SELECT Created_By_ID FROM Gatepass_Master WHERE Transaction_ID=@GatePassID))
		END
		SELECT @EmployeeHODID=  secm.Root_Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER sepm
		INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER secm ON sepm.Employee_ID = secm.Employee_ID 
		WHERE 1=1
		AND sepm.User_ID =  @EmployeeID
		AND sepm.IsActive = 1

		select distinct
		SEPM.Employee_ID ,CONCAT_WS(' ',sepm.First_Name ,sepm.Middle_Name ,sepm.Last_Name) as Employee_Name,srah.Is_Last_Approval 
		,sdtm.Designation,sepm.Email,@isHOD as isHOD,@isSecondLastApproval AS isSecondLastApproval, @isThirdLastApproval AS isThirdLastApproval
		from SETUP_EMPLOYEE_COMPANY_MASTER SECM
		INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM on SEPM.Employee_ID = SECM.Employee_ID 
		INNER JOIN SETUP_FUNCTIONAL_TITLE_MASTER sdtm ON sdtm.F_Code = secm.F_Code
		INNER JOIN Gatepass_Workflow_Setup srah ON srah.Approval_Sequence =@p_Approval_Sequence and srah.Property_ID=@p_Property_ID and srah.Form_ID=@p_Form_ID
		WHERE SECM.Employee_ID = @EmployeeHODID
		AND isnull(SECM.Effective_Date,'') = (select isnull(MAX(Effective_Date),'') from SETUP_EMPLOYEE_COMPANY_MASTER where Employee_ID = SECM.Employee_ID)
		AND SEPM.IsActive = 1
		AND srah.Is_Active = 1
		AND (srah.Is_Returnable = @Is_Returnable or @Is_Returnable is null)
		AND (srah.Issue_Type = @Issue_Type or @Issue_Type='-1')
	end
	else -- non HOD case
	begin

          SELECT sepm.Employee_ID ,CONCAT_WS(' ',sepm.First_Name ,sepm.Middle_Name ,sepm.Last_Name) as Employee_Name,srah.Is_Last_Approval, ftm.Designation
		  ,sepm.Email,@isHOD as isHOD,@isSecondLastApproval as isSecondLastApproval, @isThirdLastApproval AS isThirdLastApproval
		  FROM Gatepass_Workflow_Setup srah
			LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER smcm ON smcm.F_Code = srah.F_Code
			INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm ON sepm.Employee_ID = smcm.Employee_ID AND sepm.Branch_Id = @p_Property_ID AND sepm.IsActive = 1
			LEFT JOIN SETUP_FUNCTIONAL_TITLE_MASTER ftm ON ftm.F_Code = smcm.F_Code AND ftm.IsActive = 1
		  WHERE 1=1
		  AND Form_ID = @p_Form_ID
		  AND Property_ID = @p_Property_ID
		  AND Approval_Sequence = @p_Approval_Sequence
		  AND Is_Active = 1
		  AND sepm.isactive = 1
		  AND (srah.Is_Returnable = @Is_Returnable or @Is_Returnable is null)
		  AND (srah.Issue_Type = @Issue_Type or @Issue_Type='-1')

		  select sepm.Email + ';' + sepm1.Email as InitiatorHODEmail
		  from Gatepass_Master gpm 
		  LEFT join SETUP_EMPLOYEE_PERSONAL_MASTER sepm on gpm.Created_By_ID = sepm.Employee_ID
		  LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER sepm1 on sepm1.Employee_ID=  gpm.Approval1_By_ID
		  where 1=1
		  and gpm.Transaction_ID=  @GatePassID
		  AND (gpm.Is_Returnable = @Is_Returnable or @Is_Returnable is null)
		  AND (gpm.Issue_Type = @Issue_Type or @Issue_Type='-1')
	end
   END --1