IF OBJECTPROPERTY(OBJECT_ID('SP_GET_GATEPASS_ARTICLE_SETUP_GRIDVIEW_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_GATEPASS_ARTICLE_SETUP_GRIDVIEW_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass GridView Data.

ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       11-10-2023       ZA			  Created.      
               
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_GATEPASS_ARTICLE_SETUP_GRIDVIEW_DATA] 

		@ItemName			NVARCHAR(500)
,		@PropertyId			INT
,		@MajorGroupId		INT
,		@ItemGroupId		INT

AS

BEGIN

	SELECT
	GPA.GatePassArticleId --1
,	BM.Branch_Name AS [Property] --2
,	GPA.PropertyId AS [PropertyId] --3
,	MG.Category_Name AS [Major Group Category] --4
,	MG.Category_ID  AS [MajorGroupCategoryId] --5
,	IG.Category_Name AS [Item Group Category] --6
,	IG.Category_ID AS [ItemGroupCategoryId] --7
,	RootArticleId AS [Root Article Id] --8
,	ISM.Name AS [Root Article Name] --9
,	SubArticleId AS [Sub Article Id] --10
,	SubArticleName AS [Sub Article Name] --11
,	SubUoM AS [Sub UOM] --12
,	UnitPrice AS [Unit Price] --13
,	CONCAT_WS(' ', EPMCB.First_Name, EPMCB.Middle_Name, EPMCB.Last_Name) AS [Created By] --14
,	GPA.CreatedDate AS [Created Date] --15
,	CONCAT_WS(' ', EPMMB.First_Name, EPMMB.Middle_Name, EPMMB.Last_Name) AS [Modified By] --16
,	GPA.ModifiedDate AS [Modified Date] --17
,	CASE WHEN GPA.IsActive = 1 THEN 'Yes' Else 'No' END AS [Active] --18
	FROM GatePassArticles GPA
	INNER JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = GPA.RootArticleId
	INNER JOIN SETUP_BRANCH_MASTER BM ON BM.Branch_ID = GPA.PropertyId
	INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPMCB ON EPMCB.Employee_ID = GPA.CreatedBy
	LEFT JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EPMMB ON EPMMB.Employee_ID = GPA.ModifiedBy
	INNER JOIN SETUP_CATEGORY_MASTER MG ON MG.Category_ID = GPA.MajorGroupId
	INNER JOIN SETUP_CATEGORY_MASTER IG ON IG.Category_ID = GPA.ItemGroupId
	WHERE 1=1
	AND		(GPA.SubArticleName LIKE '%'+@ItemName+'%' OR @ItemName = '')
	AND		GPA.PropertyId = @PropertyId
	AND		(GPA.MajorGroupId = @MajorGroupId OR @MajorGroupId = 0)
	AND		(GPA.ItemGroupId = @ItemGroupId OR @ItemGroupId = 0)
END