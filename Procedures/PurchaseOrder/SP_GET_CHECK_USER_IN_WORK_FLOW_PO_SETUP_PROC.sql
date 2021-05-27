IF OBJECTPROPERTY(object_id('SP_GET_CHECK_USER_IN_WORK_FLOW_PO_SETUP'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_CHECK_USER_IN_WORK_FLOW_PO_SETUP
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
AA = Azhar Ayub


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_CHECK_USER_IN_WORK_FLOW_PO_SETUP]
	  @p_Branch_ID             INT
	 ,@p_Iscatalogue           BIT 
	 ,@p_Isbudgeted            BIT
	 ,@p_Expenditure_type_id   INT 
	 ,@p_Amr_Type_ID           INT
	 ,@p_Employee_ID           INT
	 ,@p_Prepared_By_ID        nvarchar(max)
	 ,@p_PR_ID                 INT
AS
BEGIN
DECLARE @Count int,@Count2 int

						   SELECT @Count=Count(*)  
				             FROM SETUP_POAPPROVAL_HIERARCHY  ss
						   LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER sepm ON sepm.F_Code = ss.F_Code
						    WHERE 1=1
						   AND Branch_Id			= @p_Branch_ID
						   AND ss.IsCatalogue			= @p_Iscatalogue
						   AND ss.IsBudgeted			= @p_Isbudgeted
						   AND Expenditure_Type_ID	= @p_Expenditure_type_id 
						   AND AMR_Type_ID			= @p_Amr_Type_ID
						   AND ISNULL(sepm.Employee_ID,0)		= @p_Employee_ID

						   SELECT @Count as CheckValueinPRSetup
			
			
			IF EXISTS(SELECT *
						FROM PURCHASE_ORDER_MASTER
						Where 1=1
						and Prepared_By_ID = @p_Prepared_By_ID	
						AND Purchase_Order_ID = @p_PR_ID
						AND Approved1_By_ID IS NULL		   
						AND Approved1_Date  IS NULL  )
                   BEGIN
					 SET @Count2  = 1
					 SELECT @Count2 as forupdate
					 END 
			 ELSE

			 BEGIN
				SET   @Count2 = 0
				SELECT @Count2 as forupdate 
				END

END