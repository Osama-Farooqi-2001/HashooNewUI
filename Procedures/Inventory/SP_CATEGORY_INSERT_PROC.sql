IF OBJECTPROPERTY(object_id('SP_CATEGORY_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE [SP_CATEGORY_INSERT]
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

CREATE PROCEDURE [dbo].[SP_CATEGORY_INSERT]
(
	@Root_Level_Category_ID			bigint,
	@Category_Name			        Nvarchar(100),
	@Make_ID		                Nvarchar(20),
	@COA_ID                         NVarchar(30),
	@Category_Code                  NVarchar(50),
	@COAExpense                      NVarchar(30)
)	
AS 
BEGIN
    
	INSERT INTO [SETUP_CATEGORY_MASTER]
	(
		[Root_Category_ID],
		[Category_Name],
		[Make_ID],
		[Make_Date],
		[COA_ID],
		[Category_Code],
		[COAExpense]
	 
	)
	VALUES
	(
		@Root_Level_Category_ID,
		@Category_Name,
		@Make_ID,
		GetDate(),
		@COA_ID,
		@Category_Code ,
		@COAExpense
	)
END

