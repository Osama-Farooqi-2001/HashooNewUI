IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_GET_DATA_MAPPING'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_GET_DATA_MAPPING
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to insert PO.

AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       17-04-2021      ZA			  Created.

</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_GET_DATA_MAPPING]
(	
		@p_BPO_ID			INT
	,	@p_CompanyID		INT
	
)
AS	

	SELECT 
	BPO_ID				=		SCM.BPO_ID,
	Property_ID			=		SCM.Property_ID,
	IsActive			=		(CASE WHEN SCM.Is_Active = 1 THEN 'Yes' ELSE 'No' END) ,
	Branch_Name			=		sbm.Branch_Name,
	Flag				=		1
	FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING SCM
	INNER JOIN SETUP_BRANCH_MASTER sbm ON sbm.Branch_ID = SCM.Property_ID
	WHERE 1=1
	AND SCM.BPO_ID = @p_BPO_ID
	AND sbm.Company_ID = @p_CompanyID
	AND sbm.IsActive = 1
	  
	UNION ALL

	SELECT 
	BPO_ID				=	0,
	Property_ID			=	SCM.Branch_ID,
	IsActive            =	(CASE WHEN SCM.IsActive = 1 THEN 'Yes' ELSE 'No' END) ,
	Branch_Name         =	SCM.Branch_Name,
	Flag                =	0
	FROM SETUP_BRANCH_MASTER SCM
	WHERE 1=1
	AND SCM.IsActive =1 
	AND SCM.Company_ID = @p_CompanyID
	AND Branch_ID NOT IN (SELECT Property_ID FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING t WHERE 1=1 AND t.BPO_ID = @p_BPO_ID)

	ORDER BY Branch_Name