IF OBJECTPROPERTY(OBJECT_ID('SP_PO_UPDATE_STATUSCANCEL'), N'IsProcedure') = 1
DROP PROCEDURE SP_PO_UPDATE_STATUSCANCEL
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Update PO Cancel Status.

ZA = Zuhair Ali


<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       27-07-2018      ZA			  Created.                
     
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_PO_UPDATE_STATUSCANCEL] 
	@User_Id varchar(55)
,	@PO_ID int
,   @Approved1_By_ID			varchar(50) = NULL,
	@Approved1_Date				datetime = NULL,
	@Approved1_Comment			varchar(255) = NULL,
	@IsApproved1Approved		bit = NULL,
	@Approved2_By_ID			varchar(50) = NULL,
	@Approved2_Date				datetime = NULL,
	@Approved2_Commit_Date		datetime = NULL,
	@Approved2_Comment			varchar(255) = NULL,
	@IsApproved2Approved		BIT = NULL,
	@Approved3_By_ID			varchar(50) = NULL,
	@Approved3_Date				datetime = NULL,
	@Approved3_Comment			varchar(255) = NULL,
	@IsApproved3Approved		BIT = NULL,
	@Approved4_By_ID			varchar(50) = NULL,
	@Approved4_Date				datetime = NULL,
	@Approved4_Comment			varchar(255) = NULL,
	@IsApproved4Approved		BIT = NULL,
	@Approved5_By_ID			varchar(50) = NULL,
	@Approved5_Date				datetime = NULL,
	@Approved5_Comment			varchar(255) = NULL,
	@p_IsApproved5Approved		BIT = NULL ,
	@Sent_Comments              Nvarchar(255) null,

	@Approved6_By_ID															VARCHAR(50) = NULL,
	@Approved6_Date																DATETIME = NULL,	
	@IsApproved6Approved														BIT = NULL,

	@Approved7_By_ID															VARCHAR(50) = NULL,
	@Approved7_Date																DATETIME = NULL,	
	@IsApproved7Approved														BIT = NULL,

	@Approved8_By_ID															VARCHAR(50) = NULL,
	@Approved8_Date																DATETIME = NULL,	
	@IsApproved8Approved														BIT = NULL,

	@Approved9_By_ID															VARCHAR(50) = NULL,
	@Approved9_Date																DATETIME = NULL,	
	@IsApproved9Approved														BIT = NULL,

	@Approved10_By_ID															VARCHAR(50) = NULL,
	@Approved10_Date															DATETIME = NULL,	
	@IsApproved10Approved														BIT = NULL,

	@Approved11_By_ID															VARCHAR(50) = NULL,
	@Approved11_Date															DATETIME = NULL,	
	@IsApproved11Approved														BIT = NULL,

	@Approved12_By_ID															VARCHAR(50) = NULL,
	@Approved12_Date															DATETIME = NULL,	
	@IsApproved12Approved														BIT = NULL

AS
    	DECLARE @EmployeeID int
		,       @Pre_User_ID Nvarchar(255)
		SELECT @Pre_User_ID = Prepared_By_ID
		FROM PURCHASE_ORDER_MASTER
		WHERE 1=1
		AND Purchase_Order_ID = @PO_ID

		SELECT @EmployeeID= Employee_ID
		FROM SETUP_EMPLOYEE_PERSONAL_MASTER
		where User_ID = @User_Id


DECLARE @PRIDList TABLE
				(
							iSNo				INT IDENTITY(1,1)
					,		iPRID				NVARCHAR(50)
					,		iPRNumericID		INT
				)

				DECLARE @CheckAnotherPO TABLE
				(
							iSNo				INT IDENTITY(1,1)
					,		iCheckPOID			INT
					,		iPRID				NVARCHAR(50)
					,		iNumericPRID		INT
				)

				DECLARE @EXISTSCHECKPO TABLE
				(
							iSNo												INT IDENTITY(1,1)
					,		iPRQuantity											DECIMAL(18,4)
					,		iAdministrative_Material_Requisition_ID				INT
					,		iPOQty												DECIMAL(18,4)
					,       iDiff												DECIMAL(18,4)
					,       iPOID												INT
					,		iStatusPR											NVARCHAR(50)
				)

				INSERT INTO @PRIDList
				(
					iPRID
				,	iPRNumericID
				)
				SELECT DISTINCT
				AMRM.Transaction_ID
			,	AMRM.Administrative_Material_Requisition_ID
				FROM ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID
				INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
				INNER JOIN  PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Source_Transaction_ID = AMRM.Transaction_ID
				WHERE 1=1
				AND AMRM.Status_ID= 1
				AND POSD.Purchase_Order_ID = @PO_ID

	
				IF EXISTS (
									SELECT
									POM.Purchase_Order_ID
								,	AMRM.Transaction_ID
								,	AMRM.Administrative_Material_Requisition_ID
									FROM PURCHASE_ORDER_MASTER POM
									INNER JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Purchase_Order_ID = POM.Purchase_Order_ID AND POM.Status_ID = 1
									LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Transaction_ID = POSD.Source_Transaction_ID
									WHERE 1=1
									AND POSD.Source_Transaction_ID IN (SELECT iPRID FROM @PRIDList)
	
									AND POM.Purchase_Order_ID <> @PO_ID

									UNION ALL

									SELECT
									POM.Purchase_Order_ID
								,	AMRM.Transaction_ID
								,	AMRM.Administrative_Material_Requisition_ID
									FROM PURCHASE_ORDER_MASTER POM
									INNER JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Purchase_Order_ID = POM.Purchase_Order_ID AND POM.Status_ID = 1
									LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Transaction_ID = POSD.Source_Transaction_ID
									WHERE 1=1
									AND POSD.Source_Transaction_ID IN (SELECT iPRID FROM @PRIDList)
									AND POM.Purchase_Order_ID = @PO_ID
									AND POSD.Source_Transaction_ID NOT IN (	
																			SELECT DISTINCT
																			POSD.Source_Transaction_ID
				
																			FROM PURCHASE_ORDER_MASTER POM
																			INNER JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Purchase_Order_ID = POM.Purchase_Order_ID AND POM.Status_ID = 1
															
																			WHERE 1=1
																			AND POSD.Source_Transaction_ID IN (SELECT iPRID FROM @PRIDList)
																			AND POM.Purchase_Order_ID <> @PO_ID
																		)
				)
				BEGIN
					INSERT INTO @CheckAnotherPO
					(
						iCheckPOID
					,	iPRID
					,	iNumericPRID
					)

					SELECT DISTINCT
					POM.Purchase_Order_ID
				,	AMRM.Transaction_ID
				,	AMRM.Administrative_Material_Requisition_ID
					FROM PURCHASE_ORDER_MASTER POM
					INNER JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Purchase_Order_ID = POM.Purchase_Order_ID AND POM.Status_ID = 1
					LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Transaction_ID = POSD.Source_Transaction_ID
					WHERE 1=1
					AND POSD.Source_Transaction_ID IN (SELECT iPRID FROM @PRIDList)
					AND POM.Purchase_Order_ID <> @PO_ID

					UNION ALL

					SELECT DISTINCT
					POM.Purchase_Order_ID
				,	AMRM.Transaction_ID
				,	AMRM.Administrative_Material_Requisition_ID
					FROM PURCHASE_ORDER_MASTER POM
					INNER JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Purchase_Order_ID = POM.Purchase_Order_ID AND POM.Status_ID =1
					LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Transaction_ID = POSD.Source_Transaction_ID
					WHERE 1=1
					AND POSD.Source_Transaction_ID IN (SELECT iPRID FROM @PRIDList)
					AND POM.Purchase_Order_ID = @PO_ID
					AND POSD.Source_Transaction_ID NOT IN (	
															SELECT DISTINCT
															POSD.Source_Transaction_ID
				
															FROM PURCHASE_ORDER_MASTER POM
															INNER JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Purchase_Order_ID = POM.Purchase_Order_ID AND POM.Status_ID = 1
															LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Transaction_ID = POSD.Source_Transaction_ID
															WHERE 1=1
															AND POSD.Source_Transaction_ID IN (SELECT iPRID FROM @PRIDList)
															AND POM.Purchase_Order_ID <> @PO_ID
														)
					;WITH GetCancelPO AS  (
															SELECT
												
															AMRM.Transaction_ID
														,	AMRM.Administrative_Material_Requisition_ID
														,   Sum(poid.Quantity) as POCancelqty
															FROM PURCHASE_ORDER_MASTER POM
															INNER JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Purchase_Order_ID = POM.Purchase_Order_ID AND POM.Status_ID = 3
															INNER JOIN PURCHASE_ORDER_ITEM_DETAIL POID ON POID.Purchase_Order_ID  = POM.Purchase_Order_ID 
															LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Transaction_ID = POSD.Source_Transaction_ID
															WHERE 1=1
															AND POSD.Source_Transaction_ID IN (SELECT iPRID FROM @PRIDList)
															AND POM.Purchase_Order_ID <> @PO_ID
															GROUP BY 
															AMRM.Transaction_ID
														,	AMRM.Administrative_Material_Requisition_ID
												) 
					, GetPRItemDetail AS (		
												SELECT DISTINCT
												(AMRID.Quantity) AS PRQuantity
											,	AMRM.Administrative_Material_Requisition_ID
											,	(poid.Quantity) AS POQty
											,	AMRID.Item_ID
											,	POID.Purchase_Order_ID
												FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM
												INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
												LEFT JOIN PURCHASE_ORDER_ITEM_DETAIL POID on POID.AMR_Item_Detail_ID = AMRID.AMR_Item_Detail_ID AND POID.Purchase_Order_ID <> @PO_ID
												WHERE 1=1
												AND AMRM.Administrative_Material_Requisition_ID IN			(	
																												SELECT iNumericPRID FROM @CheckAnotherPO
																											)
												AND POID.Purchase_Order_ID IN								(
																												SELECT iCheckPOID FROM @CheckAnotherPO
																									
																											)

												UNION ALL

												SELECT DISTINCT
												(AMRID.Quantity) AS PRQuantity
											,	AMRM.Administrative_Material_Requisition_ID
											,	(poid.Quantity) AS POQty
											,	AMRID.Item_ID
											,	POID.Purchase_Order_ID
												FROM ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM
												INNER JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL AMRID ON AMRM.Administrative_Material_Requisition_ID = AMRID.Administrative_Material_Requisition_ID
												LEFT JOIN PURCHASE_ORDER_ITEM_DETAIL POID on POID.AMR_Item_Detail_ID = AMRID.AMR_Item_Detail_ID AND POID.Purchase_Order_ID = @PO_ID
												WHERE 1=1
												AND POID.Purchase_Order_ID NOT IN (
																						SELECT DISTINCT
																						POM.Purchase_Order_ID
				
																						FROM PURCHASE_ORDER_MASTER POM
																						INNER JOIN PURCHASE_ORDER_SOURCE_DETAIL POSD ON POSD.Purchase_Order_ID = POM.Purchase_Order_ID AND POM.Status_ID = 1
																						LEFT JOIN ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER AMRM ON AMRM.Transaction_ID = POSD.Source_Transaction_ID
																						WHERE 1=1
																						AND POSD.Source_Transaction_ID IN (SELECT iPRID FROM @PRIDList)
	
																						AND POM.Purchase_Order_ID <> @PO_ID
																					)
												AND AMRM.Administrative_Material_Requisition_ID IN			(	
																												SELECT iNumericPRID FROM @CheckAnotherPO
																											)
												AND POID.Purchase_Order_ID IN								(
																												SELECT iCheckPOID FROM @CheckAnotherPO
																									
																											)																																						
										)


					INSERT INTO @EXISTSCHECKPO

					SELECT DISTINCT
					SUM(PRQuantity) AS PRQuantity
				,	Administrative_Material_Requisition_ID
				,	SUM(POQty) AS POQty
				,	SUM(PRQuantity) - SUM(POQty) AS Diff
				,	f.Purchase_Order_ID AS POID
				,	CASE WHEN SUM(PRQuantity) - SUM(POQty) = 0
					THEN 'PO in Process' ELSE 'Partial' END AS StatusPR
					FROM GetPRItemDetail f

					GROUP BY Administrative_Material_Requisition_ID, f.Purchase_Order_ID
										
				IF EXISTS (		SELECT  ff.*
								FROM @EXISTSCHECKPO ff
								WHERE iPOID <> @PO_ID
						  )

				BEGIN

					UPDATE df
					SET df.Reason_ID = CASE WHEN ff.iStatusPR = 'PO in Process' THEN 12 ELSE 29 END
					FROM @EXISTSCHECKPO ff	
					INNER JOIN  PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR df on df.Transaction_ID = ff.iAdministrative_Material_Requisition_ID
					WHERE 1=1
					AND System_Activity_ID IN (
																SELECT MAX(so.System_Activity_ID) AS System_Activity_ID
																FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR SO 
																WHERE 1=1
																AND SO.Transaction_ID IN (
																							SELECT iNumericPRID FROM @CheckAnotherPO
																							)
																GROUP BY SO.Transaction_ID

												)

				END

				ELSE

				BEGIN

							UPDATE PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR
							SET Reason_ID = 12
					
							WHERE 1=1
							AND System_Activity_ID IN (
														SELECT MAX(so.System_Activity_ID) AS System_Activity_ID
														FROM PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PR SO 
														WHERE 1=1
														AND SO.Transaction_ID IN (
																					SELECT iPRNumericID FROM @PRIDList
																					)
														GROUP BY SO.Transaction_ID

													)

				END 

				END

	UPDATE PURCHASE_ORDER_MASTER
	SET Status_ID = 3
	,	Modified_By_ID	=	@User_Id
	,	Modified_Date	=	GETDATE()
	,[Approved1_By_ID]		=	@Approved1_By_ID,
	[Approved1_Date]		=	@Approved1_Date,
	[Approved1_Comment]		=	@Approved1_Comment,
	[IsApproved1]			=	@IsApproved1Approved,
	[Approved2_By_ID]		=	@Approved2_By_ID,
	[Approved2_Date]		=	@Approved2_Date,
	[Approved2_Commit_Date] =	@Approved2_Commit_Date,
	[Approved2_Comment]		=	@Approved2_Comment,
	[IsApproved2]			=	@IsApproved2Approved,
	[Approved3_By_ID]		=	@Approved3_By_ID,
	[Approved3_Date]		=	@Approved3_Date,
	[Approved3_Comment]		=	@Approved3_Comment,
	[IsApproved3]			=	@IsApproved3Approved,
	[Approved4_By_ID]		=	@Approved4_By_ID,
	[Approved4_Date]		=	@Approved4_Date,
	[Approved4_Comment]		=	@Approved4_Comment, 
	[IsApproved4]			=	@IsApproved4Approved,
	[Approved5_By_ID]		=	@Approved5_By_ID,
	[Approved5_Date]		=	@Approved5_Date,
	[Approved5_Comment]		=	@Approved5_Comment, 
	[IsApproved5]			=	@p_IsApproved5Approved,

	[PO_Approved6_By_ID]		=			@Approved6_By_ID,
	[PO_Approved6_Date]			=			@Approved6_Date,
	[PO_IsApproved6]			=			@IsApproved6Approved,

	[PO_Approved7_By_ID]		=			@Approved7_By_ID,
	[PO_Approved7_Date]			=			@Approved7_Date,
	[PO_IsApproved7]			=			@IsApproved7Approved,
				
	[PO_Approved8_By_ID]		=			@Approved8_By_ID,
	[PO_Approved8_Date]			=			@Approved8_Date,
	[PO_IsApproved8]			=			@IsApproved8Approved,

	[PO_Approved9_By_ID]		=			@Approved9_By_ID,
	[PO_Approved9_Date]			=			@Approved9_Date,
	[PO_IsApproved9]			=			@IsApproved9Approved,

	[PO_Approved10_By_ID]		=			@Approved10_By_ID,
	[PO_Approved10_Date]		=			@Approved10_Date,
	[PO_IsApproved10]			=			@IsApproved10Approved,

	[PO_Approved11_By_ID]		=			@Approved11_By_ID,
	[PO_Approved11_Date]		=			@Approved11_Date,
	[PO_IsApproved11]			=			@IsApproved11Approved,

	[PO_Approved12_By_ID]		=			@Approved12_By_ID,
	[PO_Approved12_Date]		=			@Approved12_Date,
	[PO_IsApproved12]			=			@IsApproved12Approved
	WHERE 1=1
	AND Purchase_Order_ID = @PO_ID


	INSERT INTO PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_PO(
	User_ID
	,Transaction_ID
	,Form_ID
	,ActivityType_ID
	,Activity_Date
	,Sent_To
	,Send_Date
	,Sent_Comments
	,Reason_ID
	,Sent_To_Type
	)

	VALUES(@User_Id,@PO_ID,82,21,GetDate(),@EmployeeID,GetDate(),@Sent_Comments,14,'E')

	