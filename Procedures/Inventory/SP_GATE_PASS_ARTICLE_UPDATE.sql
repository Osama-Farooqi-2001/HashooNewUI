IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_ARTICLE_UPDATE'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_ARTICLE_UPDATE
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Pass Article Update.
ZA = Zuhair Ali

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       16-10-2023       ZA			  Created.  
   
</ChangeLog>
*******************************************************************************
*/
CREATE PROCEDURE [dbo].[SP_GATE_PASS_ARTICLE_UPDATE] 
	(
		@SubArticleId				NVARCHAR(50)
	,	@PropertyId					BIGINT
	,	@MajorGroupId				INT
	,	@ItemGroupId				INT
	,	@RootArticleId				NVARCHAR(50)
	,	@SubArticleName				NVARCHAR(500)
	,	@SubUOM						NVARCHAR(50)
	,	@UnitPrice					NVARCHAR(50)
	,	@ModifiedBy					BIGINT
	,	@Active						BIT
	)

	AS
	BEGIN --1
		SET NOCOUNT ON
			DECLARE   @tState Nvarchar(Max)


		BEGIN TRY
		 BEGIN

			BEGIN TRANSACTION

				IF @Active = 1
				BEGIN
				
					IF EXISTS(

						SELECT TOP 1 (SubArticleId)
						FROM GatePassArticles
						WHERE 1=1
						AND SubArticleName = @SubArticleName
						AND PropertyId = @PropertyId
						AND MajorGroupId = @MajorGroupId
						AND ItemGroupId = @ItemGroupId
						AND IsActive = 1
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
			        
					UPDATE				GatePassArticles
					SET							
										SubArticleName		=		@SubArticleName
					,					SubUoM				=		@SubUOM
					,					UnitPrice			=		@UnitPrice
					,					ModifiedBy			=		@ModifiedBy
					,					ModifiedDate		=		GETDATE()
					,					IsActive			=		@Active
					WHERE				1=1
					AND					SubArticleId		=		@SubArticleId

					END-- END OF ELSE OF IF EXISTS
				END

				ELSE IF @Active = 0
				BEGIN
										UPDATE				GatePassArticles
					SET							
										SubArticleName		=		@SubArticleName
					,					SubUoM				=		@SubUOM
					,					UnitPrice			=		@UnitPrice
					,					ModifiedBy			=		@ModifiedBy
					,					ModifiedDate		=		GETDATE()
					,					IsActive			=		@Active
					WHERE				1=1
					AND					SubArticleId		=		@SubArticleId
				END
			COMMIT TRANSACTION
		
		END
			
		END TRY
	BEGIN CATCH
			SET @tState = ERROR_MESSAGE()
			SELECT @tState		
			ROLLBACK TRANSACTION
	END CATCH
END --1