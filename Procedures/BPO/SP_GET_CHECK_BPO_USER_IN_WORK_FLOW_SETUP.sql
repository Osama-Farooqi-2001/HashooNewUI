IF OBJECTPROPERTY(OBJECT_ID('SP_GET_CHECK_BPO_USER_IN_WORK_FLOW_SETUP'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_CHECK_BPO_USER_IN_WORK_FLOW_SETUP
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:		Description:                          
_________    ___________    _______		_____________________________________
  001        17-04-2021       ZA		Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_CHECK_BPO_USER_IN_WORK_FLOW_SETUP]

		@p_Employee_ID				INT
	 ,	@p_Prepared_By_ID			NVARCHAR(MAX)
	 ,	@p_BPO_ID					INT

AS

BEGIN

DECLARE @Count	INT
,		@Count2 INT
,		@p_Branch_ID INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID = @p_Employee_ID)

						   SELECT @Count = Count(*)  
				           FROM BLANKET_PURCHASE_ORDER_WORKFLOW ss
						   LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER sepm ON sepm.F_Code = ss.F_Code
						   WHERE 1=1
						   AND Branch_Id						= @p_Branch_ID
						   AND ISNULL(sepm.Employee_ID,0)		= @p_Employee_ID
						   SELECT @Count as CheckValueinBPOSetup
			
			
			IF EXISTS(	
						
						SELECT BPO_ID						
						FROM BLANKET_PURCHASE_ORDER_MASTER
						WHERE 1=1
						AND Created_By = @p_Prepared_By_ID	
						AND BPO_ID = @p_BPO_ID
						AND Approved1_By		IS NULL		   
						AND Approved1_By_Date	IS NULL  
					  )

                   BEGIN

					SET @Count2  = 1
					SELECT @Count2 AS forupdate
					END 

				   ELSE

					BEGIN

					SET   @Count2 = 0
					SELECT @Count2 AS forupdate 
					
					END

END