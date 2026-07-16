USE [PSL]
GO

/****** Object:  StoredProcedure [dbo].[SP_GET_WAREHOUSE_DATA_BY_PROPERTY_ID]    Script Date: 9/13/2024 3:19:00 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


/*

*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Warehouse Data on Based of Property ID.

MO = Muhammad Owais
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       09-04-2020       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_WAREHOUSE_DATA_BY_PROPERTY_ID] 
	@Property_ID INT
AS

	BEGIN
 
		  SELECT Warehouse_ID ,Warehouse_Name 
		  FROM setup_warehouse_master 
		  WHERE 1 = 1 
				AND Branch_ID = @Property_ID
				AND IsActive = 1
		  ORDER BY 2 
	END
GO


