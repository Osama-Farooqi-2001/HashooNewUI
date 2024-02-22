IF OBJECTPROPERTY(OBJECT_ID('SP_SETUP_DESIGNATION_MASTER_GET_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_SETUP_DESIGNATION_MASTER_GET_DATA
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

CREATE PROCEDURE [dbo].[SP_SETUP_DESIGNATION_MASTER_GET_DATA] 
@Designation NVARCHAR(MAX)=null
AS
BEGIN

				SELECT
					ID,
					F_Code,
					Designation,
					(Case when IsActive=1 then 'Yes' else 'No' end) as Active,
					Created_By,
					Created_Date,
					Modified_By,
					Modified_Date
					FROM SETUP_FUNCTIONAL_TITLE_MASTER 
				  WHERE 1=1
				  AND (Designation Like '%' + @Designation + '%' or @Designation is null or @Designation='')
END




