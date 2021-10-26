IF OBJECTPROPERTY(OBJECT_ID('SP_BPO_GET_BRANCHES'), N'IsProcedure') = 1
DROP PROCEDURE SP_BPO_GET_BRANCHES
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- 
AA = Azhar Ayub
ZA = Zuhair Ali

<ChangeLog>
Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       19-06-2021      ZA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_BPO_GET_BRANCHES] 
 
 @CompanyId int,
 @Employee_ID INT,
 @User_Type NVARCHAR(1) 

AS 

		DECLARE @Branch_ID INT = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE 1=1 AND Employee_ID = @Employee_ID)		

		IF @User_Type = 'E'
		BEGIN

			IF @Branch_ID = 1
			BEGIN
				SELECT 
				Branch_ID
			,	Branch_Name 
				FROM SETUP_BRANCH_MASTER
				WHERE 1=1
				AND IsActive = 1
				ORDER BY 2
			END
		
			ELSE

			BEGIN --*BEGIN* Else of Branch ID

			--	IF @Operation_Mode = 'Edit'
			--	BEGIN -- *BEGIN* IF of Opeation Mode

			--		IF @BPO_ID <> ''
			--		BEGIN --*BEGIN* IF of BPO ID

			--			IF EXISTS(	
						
			--			SELECT BPO_ID						
			--			FROM BLANKET_PURCHASE_ORDER_MASTER
			--			WHERE 1=1
			--			AND Created_By			=	@dv_Created_By	
			--			AND Transaction_ID		=	@BPO_ID
			--			AND Approved1_By			IS NULL		   
			--			AND Approved1_By_Date		IS NULL

			--		  )
			--		  BEGIN --*BEGIN* IF EXISTS


			--				SELECT 
			--				Branch_ID
			--			,	Branch_Name 
			--				FROM SETUP_BRANCH_MASTER
			--				WHERE 1=1
			--				AND IsActive = 1
			--				AND Branch_ID = @Branch_ID
			--				ORDER BY 2



			--		  END -- *END* IF EXISTS

			--		  ELSE

			--		  BEGIN --*BEGIN* Else of IF EXISTS


			--		  		SELECT 
			--				Branch_ID
			--			,	Branch_Name 
			--				FROM SETUP_BRANCH_MASTER
			--				WHERE 1=1
			--				AND IsActive = 1
			--				ORDER BY 2

			--			--	SELECT 
			--			--	Branch_ID
			--			--,	Branch_Name 
			--			--	FROM SETUP_BRANCH_MASTER
			--			--	WHERE 1=1
			--			--	AND IsActive = 1
			--			--	AND Branch_ID = @Branch_ID
			--			--	ORDER BY 2

			--		  END --*END* Else of IF EXISTS

			--		END -- *END* IF of BPO ID

			--	END -- *END* IF of Opeation Mode

			--	ELSE 

			--	BEGIN -- *BEGIN* ELSE of Opeation Mode

			--	SELECT 
			--	Branch_ID
			--,	Branch_Name 
			--	FROM SETUP_BRANCH_MASTER
			--	WHERE 1=1
			--	AND IsActive = 1
			--	AND Branch_ID = @Branch_ID
			--	ORDER BY 2
			--	END -- *END* ELSE of Opeation Mode

			SELECT 
				Branch_ID
			,	Branch_Name 
				FROM SETUP_BRANCH_MASTER
				WHERE 1=1
				AND IsActive = 1
				AND Branch_ID = @Branch_ID
				ORDER BY 2

			END --*END* Else of Branch ID

							

		END

		ELSE IF @User_Type = 'S'
		BEGIN
			SELECT 
			Branch_ID
		,	Branch_Name 
			FROM SETUP_BRANCH_MASTER
			WHERE 1=1
			AND IsActive = 1
			ORDER BY 2			
		END

		SELECT DISTINCT
		BPO_ID				=		0,
		Property_ID			=		SBM.Branch_ID,
		IsActive			=		(CASE WHEN SCM.Is_Active = 1 THEN 'Yes' ELSE 'No' END),
		Branch_Name			=		sbm.Branch_Name,
		Flag				=		1
		FROM BLANKET_PURCHASE_ORDER_BRANCH_MAPPING SCM
		INNER JOIN SETUP_BRANCH_MASTER SBM ON sbm.Branch_ID = SCM.Property_ID
		WHERE 1=1		
		AND SBM.IsActive = 1
		AND SBM.Branch_ID = @Branch_ID		
		ORDER BY Branch_Name