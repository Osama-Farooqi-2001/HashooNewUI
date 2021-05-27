IF OBJECTPROPERTY(object_id('SP_CHECK_VALID_PO_PARAMETERS'), N'IsProcedure') = 1
DROP PROCEDURE SP_CHECK_VALID_PO_PARAMETERS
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
--exec SP_CHECK_VALID_PO_PARAMETERS 'a,AMR%',null
CREATE PROCEDURE  [dbo].[SP_CHECK_VALID_PO_PARAMETERS] (
	 @p_Expense_Types    Nvarchar(Max)
	,@p_Budgeted         Nvarchar(Max)
	,@p_Catalogue        Nvarchar(Max)
	,@p_PRType           Nvarchar(Max)
	,@p_OverGroupCategory Nvarchar(Max))
AS
	BEGIN
	    DECLARE @Expense_Types Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iExpense_Type      Nvarchar(250)
					 
				)
       DECLARE @Budgeted Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iBudgeted          Nvarchar(250)
					 
				)
		DECLARE @Catalogue Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iCatalogue         Nvarchar(250)
					 
				)
		DECLARE @PRType Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iPRType            Nvarchar(250)
					 
				)

				DECLARE @OverGroupCategory Table
				(
						 iSNo               int IDENTITY(1,1)
					,    iOverGroupCategory            Nvarchar(250)
					 
				)
        DECLARE @tState nvarchar(250)
		
   BEGIN TRY
	  BEGIN
		BEGIN Transaction
		        
		 
		        BEGIN
				

				INSERT INTO @OverGroupCategory
                         (
                            iOverGroupCategory
						 
                         )
                        SELECT string
                            FROM Value_Split(@p_OverGroupCategory, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)   

			         INSERT INTO @Expense_Types
                         (
                            iExpense_Type
						 
                         )
                        SELECT string
                            FROM Value_Split(@p_Expense_Types, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)   

					  INSERT INTO @Budgeted
                         (
                            iBudgeted
						 
                         )
                        SELECT string
                            FROM Value_Split(@p_Budgeted, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)    

					  INSERT INTO @Catalogue
                         (
                            iCatalogue
						 
                         )
                        SELECT string
                            FROM Value_Split(@p_Catalogue, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)    

					   INSERT INTO @PRType
                         (
                            iPRType
						 
                         )
                        SELECT string
                            FROM Value_Split(@p_PRType, ',')
                        WHERE LEN (STRING) > 0
                            OPTION (MAXRECURSION 0)     

			     END
				 
				
			
			 SELECT DISTINCT iExpense_Type,iBudgeted,iCatalogue,iPRType,
			 Case WHEN iBudgeted = 'Budgeted' Then 1 Else 0  END as Is_Budgted ,
			 CASE WHEN iCatalogue = 'Catalogue' THen 1 Else 0 End as Is_Catalogue,
			 amm.AMR_Type_ID,
			 ext.Expenditure_Type_ID,
			 --0 as Category_ID
			 ISNULL(SCM.Category_ID,0) AS Category_ID
			 FROM  @Expense_Types et
			 INNER JOIN @Budgeted bud ON et.iSNo  = bud.iSNo   
			 INNER JOIN @Catalogue cat ON et.iSNo  = cat.iSNo   
			 INNER JOIN @PRType pt ON et.iSNo  = pt.iSNo   
			 LEFT JOIN @OverGroupCategory ss ON ss.iSNo = et.iSNo
			 LEFT JOIN SETUP_CATEGORY_MASTER scm ON scm.Category_Name = ss.iOverGroupCategory
			 --LEFT JOIN SETUP_CATEGORY_MASTER cm ON cm.Category_ID = scm.Category_ID
			 INNER JOIN SETUP_AMR_TYPE_MASTER  amm ON amm.AMR_Type_Name = pt.iPRType
			 INNER JOIN SETUP_EXPENDITURE_TYPE  ext ON ext.Expenditure_Type_Name = et.iExpense_Type
			Commit Transaction	

					 
			 
			END	
		END TRY
BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
		Rollback Transaction
	END CATCH
END --1