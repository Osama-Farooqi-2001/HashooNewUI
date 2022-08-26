-- ================================================
-- Template generated from Template Explorer using:
-- Create Scalar Function (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the function.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create function to show Cer Type Text
HA = Hussain Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       16-08-2022       HA			  Created.
</ChangeLog>
*******************************************************************************
*/
CREATE FUNCTION GetCERTypeText
(
	-- Add the parameters for the function here
	@CerType int
)
RETURNS varchar(30)
AS
BEGIN
	-- Declare the return variable here
	DECLARE @ResultVar varchar(30)

	-- Add the T-SQL statements to compute the return value here
	set @ResultVar=(select AMR_SUB_Type_Name from SETUP_AMR_SUB_TYPE_MASTER where AMR_SUB_Type_ID=@CerType)
	-- Return the result of the function
	RETURN isnull(@ResultVar,'')

END
GO
