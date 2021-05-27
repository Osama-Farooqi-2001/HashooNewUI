IF OBJECTPROPERTY(OBJECT_ID('SP_GET_STOCK_EXP_TYPE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_STOCK_EXP_TYPE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Exp Type for Stock Report Data.

MO = Muhammad Owais

<ChangeLog>
Change No:   Date:          Author:	Description:                          
_________    ___________    _______ _____________________________________
  001        14-11-2019       MO	Created.

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_STOCK_EXP_TYPE]
	
AS
BEGIN

SELECT  
		Expenditure_Type_ID
		,Expenditure_Type_Name
		FROM SETUP_EXPENDITURE_TYPE
		WHERE 1 = 1
END

