IF OBJECTPROPERTY(OBJECT_ID('SP_APPROVER_SUBSTITUTION_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_APPROVER_SUBSTITUTION_GET_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO.

HA = Hussain Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       09-12-2023      HA			  Created.

</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_APPROVER_SUBSTITUTION_GET_DATA]
(	
		@Branch_Id		bigint=-1
	,	@Date			DateTime = NULL
	,	@User_Id		bigint=-1
	
)

AS	

	--DECLARE @User_Branch_Id INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID = @p_Employee_ID)
		SELECT 
		SAS.Setup_Approver_Substitution_Id,
		SAS.Branch_Id,
		SAS.User_Id_From,
		SAS.User_Id_To,
		sbm.Branch_Name,
		SAS.Start_Date,
		SAS.End_Date,
		Is_Immediate	=		(CASE WHEN SAS.Is_Immediate = 1 THEN 'Yes' ELSE 'No' END),
		Is_Resigned		=		(CASE WHEN SAS.Is_Resigned = 1 THEN 'Yes' ELSE 'No' END),
		[From]				=		CONCAT_WS(' ', SEPM_From.First_Name, SEPM_From.Middle_Name, SEPM_From.Last_Name),
		[To]				=		CONCAT_WS(' ', SEPM_To.First_Name, SEPM_To.Middle_Name, SEPM_To.Last_Name),
		Is_Closed			=		(CASE WHEN SAS.Is_Closed = 1 THEN 'Yes' ELSE 'No' END) ,
		SAS.Created_By,
		SAS.Created_Date,
		SAS.Modified_By,
		SAS.Modified_Date,
		Is_Active			=		(CASE WHEN SAS.Is_Active = 1 THEN 'Yes' ELSE 'No' END)
		
		FROM SETUP_APPROVER_SUBSTITUTION SAS
		LEFT JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = SAS.Branch_Id
		LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM_To ON SAS.User_Id_To=SEPM_To.Employee_ID
		LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER SEPM_From ON SAS.User_Id_From=SEPM_From.Employee_ID
		WHERE 1=1
		AND (SAS.User_Id_From = @User_Id OR @User_Id = -1)
		AND ((@Date between SAS.Start_Date and SAS.End_Date) or @Date='')
		AND sbm.IsActive = 1
		AND SAS.Is_Closed = 0
		AND SAS.Is_Job_Run = 0
		AND (SAS.Branch_ID = @Branch_Id OR @Branch_ID = -1)

		ORDER BY Branch_Name
	
	