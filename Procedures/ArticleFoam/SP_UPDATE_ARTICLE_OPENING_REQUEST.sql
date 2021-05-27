IF OBJECTPROPERTY(OBJECT_ID('SP_UPDATE_ARTICLE_OPENING_REQUEST'), N'IsProcedure') = 1
DROP PROCEDURE SP_UPDATE_ARTICLE_OPENING_REQUEST
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update Article Opening Data.

MO = MUHAMMAD OWAIS


<ChangeLog>
Change No:   Date:          Author:      Description:                          
_________    ___________    _______ _____________________________________
  001        04-03-2019       MO     Created.  
_________    ___________    _______ _____________________________________
  002        15-04-2019       MO     Update and add store item.                

</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_UPDATE_ARTICLE_OPENING_REQUEST]

       @Article_Request_ID                      INT
,      @Approval1                                      INT
,      @Approval2                                      INT = NULL
,      @Approval3                                      INT = NULL
,      @Approval4                                      INT = NULL
,	   @Approval1Date								   DATETIME = NULL
,	   @Approval2Date								   DATETIME = NULL
,	   @Approval3Date								   DATETIME = NULL
,	   @Approval4Date								   DATETIME = NULL
,      @Last_Approved                                  BIT
,      @ModifiedBy_ID                                  INT
,      @UserID                                         NVARCHAR(100)
,      @Article_Opening_Detail                  ARTICLE_OPENING_DETAIL readonly
AS

       BEGIN --1

              SET NOCOUNT ON
                     DECLARE @tState NVARCHAR(Max)
                              ,@Item_ID NVARCHAR(10)
                              ,@final_Item_ID NVARCHAR(MAX)
                              ,@Index INT
                              ,@Count INT
                              ,@Item_Group_ID int
                              ,@Category_Code Nvarchar(Max)
                              ,@ITMID Nvarchar(Max)
                              ,@LENGHTCHECK int
							  ,@CountItem int
                     DECLARE @temp_table TABLE
                                                (
                                                 iSNO           int identity(1,1)
                                                ,iOver_Group	BIGINT
                                                ,iMajor_Group	BIGINT
                                                ,iItem_Group	BIGINT
                                                ,iArticle_Name	NVARCHAR(250)
                                                ,iDescription   NVARCHAR(MAX)
                                                ,iUOM           NVARCHAR(50)
                                                ,iExp_type      INT
                                                ,iItem_type		NVARCHAR(50)
                                                ,iPersihable	bit
                                                ,iMost_frequest bit
                                                ,iSerialized	bit
												,iStoreItem	bit
                                                )

              BEGIN TRY
              BEGIN
                BEGIN Transaction
				   
				     SELECT @CountItem= count(*) FROM @Article_Opening_Detail
                       BEGIN 

                                  UPDATE [ARTICLE_OPENING_MASTER]
                                  SET
                                  Approved1_By = @Approval1, 
                                  Approved1_Date = @Approval1Date,
                                  IsApproved_1 = IIF(@Approval1 IS NULL OR @Approval1 = '', NULL, 1),
                                  Approved2_By = @Approval2,
                                  Approved2_Date = @Approval2Date,
                                  IsApproved_2 = IIF(@Approval2 IS NULL OR @Approval2 = '', NULL, 1),
                                  Approved3_By = @Approval3,
                                  Approved3_Date = @Approval3Date,
                                  IsApproved_3 = IIF(@Approval3 IS NULL OR @Approval3 = '', NULL, 1),
                                  Approved4_By = @Approval4,
                                  Approved4_Date = @Approval4Date,
                                  IsApproved_4 = IIF(@Approval4 IS NULL OR @Approval4 = '', NULL, 1),
                                  LastApproved = @Last_Approved,
                                  Modified_By = @ModifiedBy_ID,
                                  Modified_Date = GETDATE()
                               WHERE Article_Request_ID = @Article_Request_ID
                       END

					   IF @CountItem >0 BEGIN
                        DELETE ARTICLE_OPENING_DETAIL
                           WHERE 1 = 1
                        AND Article_Request_ID = @Article_Request_ID
                       
                              INSERT INTO ARTICLE_OPENING_DETAIL
                              (
                               Article_Request_ID
                              ,Article_Name
                              ,Description
                              ,Over_Group_ID
                              ,Major_Group_ID
                              ,Item_Group_ID
                              ,Unit_Of_Measurement
                              ,Expense_Type
                              ,Item_Type
                              ,Perishable
                              ,Most_Frequent
                              ,Serialized
							  ,Is_Store_Item
                              )

                           SELECT 
                               @Article_Request_ID
                              ,UPPER(Article_Name)
                              ,UPPER(Description)
                              ,Over_Group_ID
                              ,Major_Group_ID
                              ,Item_Group_ID
                              ,Unit_Of_Measurement
                              ,Expense_Type
                              ,Item_Type
                              ,CASE WHEN Perishable = 'Yes' THEN 1 ELSE 0 END
                              ,CASE WHEN Most_Frequent = 'Yes' THEN 1 ELSE 0 END
                              ,CASE WHEN Serialized = 'Yes' THEN 1 ELSE 0 END
							  ,CASE WHEN Is_Store_Item = 'Yes' THEN 1 ELSE 0 END
                     FROM @Article_Opening_Detail
                       END
                       IF @Last_Approved = 1

                       BEGIN

                       INSERT INTO  @temp_table (
                                                 iOver_Group 
                                                ,iMajor_Group       
                                                ,iItem_Group 
                                                ,iArticle_Name
                                                ,iDescription
                                                ,iUOM               
                                                ,iExp_type          
                                                ,iItem_type  
                                                ,iPersihable 
                                                ,iMost_frequest 
                                                ,iSerialized 
												,iStoreItem)
                       
                       SELECT                     
                                                 Over_Group_ID      
                                                ,Major_Group_ID     
                                                ,Item_Group_ID  
                                                ,UPPER(Article_Name)                   
                                                ,UPPER(Description)      
                                                ,DO.Unit_Of_Measurement   
                                                ,Expense_Type       
                                                ,Item_Type 
                                                ,CASE WHEN Perishable = 'Yes' THEN 1 ELSE 0 END
												,CASE WHEN Most_Frequent = 'Yes' THEN 1 ELSE 0 END
												,CASE WHEN Serialized = 'Yes' THEN 1 ELSE 0 END
												,CASE WHEN Is_Store_Item = 'Yes' THEN 1 ELSE 0 END  
                       FROM @Article_Opening_Detail DO
                       
                       END
                        
                      
                       BEGIN
                       
                            SELECT @Count = count(*) FROM @temp_table
                           
                            SELECT @Index = 1
                     IF @Count > 0
                     BEGIN --2  
                        WHILE (@Index <= @Count)
                         BEGIN --1

                           
                                                   SELECT @Item_Group_ID = iItem_Group 
                                                      FROM @temp_table 
                                                   where iSNO  = @Index

                                                   
                                                   SELECT @Category_Code = Category_Code 
                                                     FROM SETUP_CATEGORY_MASTER 
                                                   where Category_ID = @Item_Group_ID

                                                   SELECT @LENGHTCHECK = LEN(SUBSTRING(MAX(Item_ID),10,10000)  + 1)
                                                      FROM INVENTORY_setup_item_master 
                                                   WHERE Category_ID = @Item_Group_ID

                                                   
                                                   SELECT @Item_ID = SUBSTRING(MAX(Item_ID),10,10000)  + 1
                                                      FROM INVENTORY_setup_item_master 
                                                   WHERE Category_ID = @Item_Group_ID

                                                   IF @LENGHTCHECK IS NULL 
                                                             BEGIN
                                                                 SET @final_Item_ID = @Category_Code +'-'+ '0001'
                                                                           
                                                              END
                                                       ELSE IF @LENGHTCHECK = 1
                                                            BEGIN
                                                                 SET @final_Item_ID = @Category_Code +'-'+ '000'+ @Item_ID
                                                                           
                                                             END

                                                       ELSE IF @LENGHTCHECK = 2
                                                            BEGIN
                                                                 SET @final_Item_ID = @Category_Code +'-'+ '00'+ @Item_ID
                                                                           
                                                            END

                                                       ELSE IF @LENGHTCHECK = 3
                                                            BEGIN
                                                                 SET @final_Item_ID = @Category_Code +'-'+ '0'+ @Item_ID
                                                                           
                                                              END
                                                       ELSE
                                                              BEGIN
                                                                 SET @final_Item_ID = @Category_Code +'-'+ @Item_ID
                                                                           
                                                              END
                                                   
                                                               
                                                       INSERT INTO INVENTORY_setup_item_master
                                                       (
                                                              Category_ID
                                                       ,      Item_ID
                                                       ,      Name
                                                       ,      Description
                                                       ,      Part_No
                                                       ,      Make_Id
                                                       ,      Make_Date
                                                       ,      Item_Type
                                                       ,      Minimum_Level
                                                       ,      Maximum_Level
                                                       ,      Reorder_Level
                                                       ,      Measurement_Type     
                                                       ,      Is_Active
                                                       ,      Item_Location
                                                       ,      Is_Serialized
                                                       ,      Expenditure_Type_ID
                                                       ,      ItemPic_url
                                                       ,      COA_Code
                                                       ,      Asset_Code
                                                       ,      Employee_Tagging
                                                       ,      Technical_Assessment_Required
                                                       ,      IsPerishable
                                                       ,      MostFrequentItems
													   ,	  Is_Store_Item  
                                                       )
                                                       SELECT         
                                                        iItem_Group
                                                       ,@final_Item_ID     
                                                       ,UPPER(iArticle_Name)
                                                       ,UPPER(iDescription)
                                                       ,''
                                                       ,@UserID
                                                       ,GETDATE()
                                                       ,iItem_type
                                                       ,NULL
                                                       ,NULL
                                                       ,NULL                                   
                                                       ,SIMT.Measurment_Type_Name
                                                       ,1
                                                       ,NULL
                                                       ,iSerialized
                                                       ,iExp_type
                                                       ,NULL
                                                       ,NULL
                                                       ,NULL
                                                       ,NULL
                                                       ,NULL 
                                                       ,iPersihable 
                                                       ,iMost_frequest
													   ,iStoreItem 
                                                       FROM
                                                       @temp_table DO
                                                       INNER JOIN SETUP_ITEM_MEASURMENT_TYPE SIMT ON SIMT.Measurment_Type_ID = DO.iUOM
                                                       where 1=1
                                                       AND iSNO=  @Index
													 
                            SET @Index = @Index + 1
                         END --1
                     END --2     

                            END
                        

                     Commit Transaction
                     END    
              END TRY
BEGIN CATCH
                     SET @tState = ERROR_MESSAGE()
                     SELECT @tState             
              Rollback Transaction
END CATCH
END --1
