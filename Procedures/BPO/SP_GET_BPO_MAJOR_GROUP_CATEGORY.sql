IF OBJECTPROPERTY(OBJECT_ID('SP_GET_BPO_MAJOR_GROUP_CATEGORY'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_BPO_MAJOR_GROUP_CATEGORY
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Major Group Categories.
AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       30-03-2021       ZA			  Created.     
   
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_BPO_MAJOR_GROUP_CATEGORY]
(
	@p_Overgroup_ID		INT
)
 
AS
	BEGIN --1

	SELECT Category_ID		=	Category_ID
	,      Category_Code	=	Category_Code
	,      Category_Name	=	Category_Name  
	FROM SETUP_CATEGORY_MASTER	 
	WHERE 1=1
	AND Category_ID IN (SELECT Category_ID FROM SETUP_CATEGORY_MASTER WHERE 1=1 AND Root_Category_ID = @p_OverGroup_ID)
	ORDER BY Category_Name
   
END --1