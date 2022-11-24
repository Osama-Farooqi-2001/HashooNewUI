IF OBJECTPROPERTY(OBJECT_ID('SP_GET_CHECK_USER_IN_SUPPLIER_WORK_FLOW_SETUP'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_CHECK_USER_IN_SUPPLIER_WORK_FLOW_SETUP
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Check User in Supplier Workflow.

ZA = Zuhair Ali
AA = Azhar Ayoub

<ChangeLog>

Change No:		  Date:          Author:		Description:                          
_________		___________		 _______	_____________________________________
  001			29-07-2022			ZA			Created.                  

</ChangeLog>

*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GET_CHECK_USER_IN_SUPPLIER_WORK_FLOW_SETUP]

		@p_Branch_ID             INT
	 ,	@p_Employee_ID           INT
	 ,	@p_Prepared_By_ID        NVARCHAR(MAX)
	 ,	@p_Supplier_Request_Master_ID           INT

AS
BEGIN
DECLARE @Count int,@Count2 int

						   SELECT @Count=Count(*)  
				           FROM SUP_SUPPLIER_APPROVALWORKFLOW  ss
						   LEFT JOIN SETUP_EMPLOYEE_COMPANY_MASTER sepm ON sepm.F_Code = ss.F_Code
						   WHERE 1=1
						   AND Property_Id						= @p_Branch_ID
						   AND ISNULL(sepm.Employee_ID,0)		= @p_Employee_ID

						   SELECT @Count as CheckValueinSupplierSetup
			
			
			IF EXISTS(SELECT *
						FROM Supplier_Request_Master
						Where 1=1
						and Make_ID = @p_Prepared_By_ID	
						AND Supplier_Request_Master_ID = @p_Supplier_Request_Master_ID
						AND Approved1_By IS NULL		   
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