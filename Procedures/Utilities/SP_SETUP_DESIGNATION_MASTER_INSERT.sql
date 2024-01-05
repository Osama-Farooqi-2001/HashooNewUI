IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_DESIGNATION_MASTER_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_DESIGNATION_MASTER_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get GP Routing Data.

HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       01-04-2024       HA			  Created.                  

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_SETUP_DESIGNATION_MASTER_INSERT] 

@Designation NVARCHAR(MAX),
@CreatedBy nvarchar(60)

AS
BEGIN
DECLARE @FCODE INT
SELECT @FCODE = MAX(F_Code) FROM SETUP_FUNCTIONAL_TITLE_MASTER SET @FCODE = @FCODE + 1
IF NOT EXISTS (SELECT Designation FROM SETUP_FUNCTIONAL_TITLE_MASTER
WHERE Designation = @Designation) 
BEGIN
INSERT INTO SETUP_FUNCTIONAL_TITLE_MASTER (
	F_Code
,	Designation
,	F_Level
,	IsActive
,	Created_By
,	Created_Date
)

VALUES (
	@FCODE
,	@Designation
,	1
,	1
,	@CreatedBy
,	GETDATE()
)
END
else
Begin
	RAISERROR('Designation already exists..',16,1)
end
END




