IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_ARTICLE_INSERT'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_ARTICLE_INSERT
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Pass Article Insert.
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       11-10-2023       ZA			  Created.  
   
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GATE_PASS_ARTICLE_INSERT] 
	(
		@PropertyId					BIGINT
	,	@MajorGroupId				INT
	,	@ItemGroupId				INT
	,	@RootArticleId				NVARCHAR(50)
	,	@SubArticleName				NVARCHAR(500)
	,	@SubUOM						NVARCHAR(50)
	,	@UnitPrice					NVARCHAR(50)
	,	@CreatedBy					BIGINT
	,	@Active						BIT
	)

	AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE @IdentityID int
			,       @tState Nvarchar(Max)
			,		@Item_ID NVARCHAR(50)
            ,		@LENGHTCHECK INT			
			,		@final_Item_ID NVARCHAR(MAX)

		BEGIN TRY
		 BEGIN

			BEGIN TRANSACTION
					
					IF EXISTS(

						SELECT TOP 1 (SubArticleId)
						FROM GatePassArticles
						WHERE 1=1
						AND SubArticleName = @SubArticleName
						AND PropertyId = @PropertyId
						AND MajorGroupId = @MajorGroupId
						AND ItemGroupId = @ItemGroupId

					)

					BEGIN --IF EXISTS

						SELECT SubArticleId
						FROM GatePassArticles
						WHERE 1=1
						AND SubArticleName = @SubArticleName
						AND PropertyId = @PropertyId
						AND MajorGroupId = @MajorGroupId
						AND ItemGroupId = @ItemGroupId

					END --IF EXISTS

					ELSE -- ELSE OF IF EXISTS

					BEGIN --BEGIN OF ELSE OF IF EXISTS
						
					SELECT @LENGHTCHECK =	LEN(SUBSTRING(MAX(SubArticleId),15,10000) + 1)
											FROM GatePassArticles 
											WHERE RootArticleId = @RootArticleId

                    SELECT @Item_ID =		SUBSTRING(MAX(SubArticleId),15,10000)  + 1
											FROM GatePassArticles GPA
											LEFT JOIN INVENTORY_setup_item_master ISM ON ISM.Item_ID = GPA.RootArticleId
											WHERE RootArticleId = @RootArticleId

					IF @LENGHTCHECK IS NULL 
                    BEGIN
                                                   
							SET @final_Item_ID = @RootArticleId +'-'+ '0001'
                                                                           
                    END
                    ELSE IF @LENGHTCHECK = 1
                    BEGIN

                            SET @final_Item_ID = @RootArticleId +'-'+ '000'+ @Item_ID
                                                                           
                    END

					ELSE IF @LENGHTCHECK = 2
					BEGIN

							SET @final_Item_ID = @RootArticleId +'-'+ '00'+ @Item_ID
                                                                           
					END

                    ELSE IF @LENGHTCHECK = 3
                    BEGIN

                            SET @final_Item_ID = @RootArticleId +'-'+ '0'+ @Item_ID
                                                                           
                    END
                    ELSE
                    BEGIN

                            SET @final_Item_ID = @RootArticleId +'-'+ @Item_ID
                                                                           
                     END

					INSERT INTO GatePassArticles
					 (
						PropertyId
					,	MajorGroupId
					,	ItemGroupId
					,	RootArticleId
					,	SubArticleId
					,	SubArticleName
					,	SubUoM
					,	UnitPrice
					,	CreatedBy
					,	CreatedDate
					,	IsActive

					 )

					 VALUES
					 (
						@PropertyId
					,	@MajorGroupId
					,	@ItemGroupId
					,	@RootArticleId
					,	@final_Item_ID
					,	@SubArticleName
					,	@SubUOM
					,	@UnitPrice
					,	@CreatedBy
					,	GETDATE()
					,	@Active

					 )
                    
					SET @IdentityID = @@IDENTITY

					END -- END OF ELSE OF IF EXISTS

			COMMIT TRANSACTION

			SELECT @IdentityID
					
			END	
		END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
	END CATCH
END --1