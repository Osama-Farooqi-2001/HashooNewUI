IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SETUP_CREDIT_TERM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SETUP_CREDIT_TERM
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

CREATE PROCEDURE [dbo].[SP_GET_SETUP_CREDIT_TERM]
 
AS
	BEGIN --1
		 
			  SELECT
			  CreditDays = CreaditDays
			  ,Description = Description
			  ,CreditTermID = CreditTermID
			  ,Created_By_ID = Created_By_ID
			  ,Created_Date = Created_Date
			  ,Modified_By_ID = Modified_By_ID
			  ,Modified_Date = Modified_Date
			  FROM  SETUP_CREDIT_TERMS
			  order by CreaditDays
   
END --1