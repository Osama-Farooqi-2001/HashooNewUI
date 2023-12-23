IF OBJECTPROPERTY(OBJECT_ID('SP_GET_SEARCH_FILTER_GATEPASS_CLONE_BY_ITEM'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_SEARCH_FILTER_GATEPASS_CLONE_BY_ITEM
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Search PR Item By Item Name.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       20-10-2017       ZA			  Created.                  

</ChangeLog>

*******************************************************************************

*/

CREATE PROCEDURE [dbo].[SP_GET_SEARCH_FILTER_GATEPASS_CLONE_BY_ITEM]
(	
		@p_User_ID					NVARCHAR(60)
	,   @p_branch_ID				INT
	,	@p_Item_Name				NVARCHAR(100)
	,	@p_Item_ID					NVARCHAR(100)
)
 
AS
  BEGIN --1
   
	DECLARE		@ItemCategory_ID	INT
	,			@EmployeeId			INT = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = @p_User_ID)

	IF @p_Item_ID = ''
	BEGIN
		SET @p_Item_ID = '-1'
	END
	
	IF @p_Item_Name = '' 
	
	BEGIN
		SET @ItemCategory_ID = -1
	END
	
	ELSE
	
	BEGIN
		SELECT @ItemCategory_ID = ISM.Category_ID

		FROM INVENTORY_setup_item_master ISM
		WHERE 1=1
		AND		ISM.Name		=		@p_Item_Name
	END

	SELECT DISTINCT MR.Gatepass_ID
,	0 AS Status_ID
,	MR.Transaction_ID
,	MR.Gatepass_Instructions
,	CASE WHEN MR.Issue_Type = 'S' THEN 'Supplier' WHEN MR.Issue_Type = 'B' THEN 'Property' WHEN MR.Issue_Type = 'O' THEN 'Other' END AS IssueType
,	CASE WHEN MR.Is_Returnable = 1 THEN 'Returnable' ELSE 'Non-Returnable' END AS Returnable
,	GPRM.Gatepass_Reason

	FROM

	Gatepass_Master MR
	INNER JOIN Gatepass_Item_Detail ISM ON ISM.Gatepass_ID = MR.Gatepass_ID 
	LEFT JOIN INVENTORY_setup_item_master SM ON ISM.Item_ID = SM.Item_ID
	LEFT JOIN GatePassArticles GPA ON GPA.SubArticleId = ISM.Item_ID
	LEFT JOIN SETUP_GATEPASS_REASON_MASTER GPRM ON GPRM.Gatepass_Reason_ID = MR.Gatepass_Reason_ID

	WHERE 1=1

	AND		MR.Property_ID													=				@p_branch_ID	
	AND		(ISNULL(SM.Item_ID,GPA.SubArticleName)							=				@p_Item_ID				OR				@p_Item_ID = '-1')	
	AND		(MR.Created_By_ID = @EmployeeId)
END --1