IF OBJECTPROPERTY(object_id('SP_GET_EXPENSE_TYPE_ISSUE_NOTE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_EXPENSE_TYPE_ISSUE_NOTE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       29-01-2018      ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GET_EXPENSE_TYPE_ISSUE_NOTE] (
@OriginID       int,
@Origin_Type	varchar(1)
)

AS
    	
	SELECT
	Expenditure_Type_ID,Expenditure_Type_Name
	from	SETUP_EXPENDITURE_TYPE
	WHERE 1=1
	 
IF @Origin_Type = 'D'
BEGIN
	 SELECT ISNULL(Is_Project,0) as Project
	 FROM SETUP_DEPARTMENT_MASTER
	 where Department_ID = @OriginID
END

ELSE IF @Origin_Type = 'S'
BEGIN
	 SELECT 0 as Project
END

ELSE IF @Origin_Type = 'B'
BEGIN
	 SELECT 0 as Project
END

ELSE IF @Origin_Type = 'E'
BEGIN
	 SELECT 0 as Project
END