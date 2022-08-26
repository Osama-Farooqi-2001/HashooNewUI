IF OBJECTPROPERTY(OBJECT_ID('SP_AMR_SUB_TYPE_BY_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_AMR_SUB_TYPE_BY_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure CER Type DD values

HA = Hussain Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________         
   001		 12-08-2022       HA              created           
</ChangeLog>

*******************************************************************************
*/
create PROCEDURE [dbo].[SP_AMR_SUB_TYPE_BY_DATA] 
@AMRTypeID as int =8  -- by default get values for CER (8)
AS
BEGIN
			SELECT AMR.AMR_SUB_Type_ID,AMR.AMR_SUB_Type_Name
		    FROM SETUP_AMR_SUB_TYPE_MASTER AMR
			WHERE 1=1
			AND AMR_Type_ID = @AMRTypeID
			AND Is_Active=1
			ORDER BY AMR.AMR_SUB_Type_ID ASC
			 
END