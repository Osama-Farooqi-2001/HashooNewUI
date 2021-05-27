IF OBJECTPROPERTY(object_id('SP_GET_CATEGORY_CODE'), N'IsProcedure') = 1
DROP PROCEDURE [SP_GET_CATEGORY_CODE]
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
   001       10-19-2017      AA			  Created.                  
</ChangeLog>
*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GET_CATEGORY_CODE]
(
   @Category_ID as bigint
)
AS
BEGIN
DECLARE @CategoryCode  Nvarchar(20)
IF @Category_ID = 0 
BEGIN
SELECT  @CategoryCode =   SUBSTRING(Max(Category_Code),2, 100) + 1
 FROM SETUP_CATEGORY_MASTER
WHERE 1=1
AND Root_Category_ID  = @Category_ID
SET @CategoryCode = '0' + @CategoryCode 
SELECT @CategoryCode as CategoryCode
END
ELSE
BEGIN
SELECT  @CategoryCode =  Max(Category_Code)       
 FROM SETUP_CATEGORY_MASTER
WHERE 1=1
AND Category_ID  = @Category_ID
SELECT @CategoryCode as CategoryCode
END
END




