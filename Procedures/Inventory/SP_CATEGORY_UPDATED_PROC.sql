IF OBJECTPROPERTY(object_id('SP_CATEGORY_UPDATED'), N'IsProcedure') = 1
DROP PROCEDURE [SP_CATEGORY_UPDATED]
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
   001       10-19-2017      AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_CATEGORY_UPDATED]
(
	@Root_Level_Category_ID			bigint,
	@Category_Name			        Nvarchar(100),
	@Make_ID		                Nvarchar(20),
	@COA_ID                         NVarchar(30),
	@CategoryID                     bigint,
	@COAExpense                      NVarchar(30)
)	
AS 
BEGIN
    
	UPDATE [SETUP_CATEGORY_MASTER]
		SET [Root_Category_ID] = @Root_Level_Category_ID
		,   [Category_Name]    = @Category_Name
		,   [Edit_By]          = @Make_ID
		,   [COA_ID]           = @COA_ID
		,   [COAExpense]       = @COAExpense
	WHERE 1=1
	AND Category_ID = @CategoryID
	 
END

