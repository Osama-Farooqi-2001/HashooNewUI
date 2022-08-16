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
   001       16-08-2022       AA			  Created.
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
	if @CerType=1
	begin
	set @ResultVar='Normal'
	end
	else if @CerType=2
	begin
	set @ResultVar='Urgent'
	end 
	else if @CerType=3
	begin
	set @ResultVar='Emergency'
	end 
	else if @CerType=4
	begin
	set @ResultVar='EXPOST Facto'
	end 
	else
	begin
	set @ResultVar=' '
	end
	-- Return the result of the function
	RETURN @ResultVar

END
GO

