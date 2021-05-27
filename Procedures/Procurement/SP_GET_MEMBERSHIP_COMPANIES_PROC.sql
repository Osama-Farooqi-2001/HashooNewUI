IF OBJECTPROPERTY(object_id('SP_GET_MEMBERSHIP_COMPANIES'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_MEMBERSHIP_COMPANIES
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

CREATE PROCEDURE [dbo].[SP_GET_MEMBERSHIP_COMPANIES](
@p_QueryMode int
,@p_UserID nvarchar(250)
)
 
AS
	BEGIN --1
		 IF @p_QueryMode = 0
		 BEGIN
			  SELECT 
			   CompanyID = CompanyID ,
			   CompanyName = CompanyName
			   
			  FROM  [ERPMembership].dbo.MEMBERSHIP_COMPANIES
		  END
        ELSE IF @p_QueryMode = 1
		BEGIN

		  SELECT 
			   CompanyID   = mc.CompanyID ,
			   CompanyName = CompanyName,
			   Mode        = 1
			   
			  FROM  [ERPMembership].dbo.MEMBERSHIP_COMPANIES mc
			  INNER JOIN [ERPMembership].dbo.MEMBERSHIP_COMPANIES_USER mcu ON mc.CompanyID = mcu.CompanyID
			  WHERE 1=1
			  AND mcu.UserName = @p_UserID

			  UNION ALL
			   SELECT 
			    CompanyID   = CompanyID ,
			    CompanyName = CompanyName,
			    Mode        = 0
			  FROM  [ERPMembership].dbo.MEMBERSHIP_COMPANIES
			  WHERE 1=1
			  AND CompanyID NOT IN ( SELECT CompanyID  
									   FROM [ERPMembership].dbo.MEMBERSHIP_COMPANIES_USER 
									 WHERE 1=1
									 AND UserName = @p_UserID)


		END

END --1