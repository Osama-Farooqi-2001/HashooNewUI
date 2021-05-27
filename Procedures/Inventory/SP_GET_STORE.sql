IF OBJECTPROPERTY(OBJECT_ID('SP_GET_STORE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_STORE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Store.
ZA = Zuhair Ali


<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       29-06-2018       ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_STORE]
 @Branch_Id int
AS
	BEGIN --1
		 
				SELECT
				Warehouse_ID	
			,	Warehouse_Name
				
				FROM  setup_warehouse_master
				WHERE Branch_Id = @Branch_Id
				ORDER BY Warehouse_Name
END --1