IF OBJECTPROPERTY(OBJECT_ID('SP_GET_COM_CONFIG_VALUE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_COM_CONFIG_VALUE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO

ZA = Zuhair Ali
AA = Azhar Ayub
MO = Muhammad Owais

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       26-09-2018       ZA			  Created. 
               
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_COM_CONFIG_VALUE] 
(
	 
	@Config_Parameter           VARCHAR(25)

)

AS

BEGIN --1
		
		SELECT Config_Value 
		FROM Com_Config
		WHERE 1=1
		AND Config_Paramater = @Config_Parameter
END --1