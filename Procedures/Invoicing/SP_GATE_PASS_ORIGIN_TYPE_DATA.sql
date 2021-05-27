IF OBJECTPROPERTY(OBJECT_ID('SP_GATE_PASS_ORIGIN_TYPE_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_GATE_PASS_ORIGIN_TYPE_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/*
*******************************************************************************

-- Description / Purpose: -- Create procedure to Get Gate Pass Origin Type Data.
AA = Azhar Ayub
ZA = Zuhair Ali
OJ = Owais Jawed

<ChangeLog>

Change No:   Date:          Author:			Description:                          
_________    ___________    _______		_____________________________________
   001       18-07-2018       ZA			  Created.
           
</ChangeLog>

*******************************************************************************
*/

CREATE PROCEDURE [dbo].[SP_GATE_PASS_ORIGIN_TYPE_DATA] 
(	 
	 @Origin_Type varchar(2)
)
AS
BEGIN
        DECLARE @tState nvarchar(250)
		
		BEGIN TRY
		  BEGIN
				IF @Origin_Type = 'E'
				BEGIN
						SELECT 
						EMP.Employee_ID id
					,	CASE WHEN EMP.Middle_Name IS NULL THEN EMP.First_Name + '' + EMP.Last_Name ELSE EMP.First_Name + ' ' + EMP.Middle_Name + ' ' + EMP.Last_Name END AS name 
						FROM SETUP_EMPLOYEE_PERSONAL_MASTER AS EMP  
						ORDER BY 2
				 END
				 ELSE IF @Origin_Type = 'S'
				 BEGIN
						SELECT 
						Supplier_ID AS id
					,	supplier_Name AS name 
						FROM setup_supplier_master  
						ORDER BY 2
				 END
				 ELSE IF @Origin_Type = 'D'
				 BEGIN
						SELECT 
						department_ID AS id
					,	Name AS name 
						FROM setup_department_master  
						ORDER BY 2
				 END
				 ELSE IF @Origin_Type = 'B'
				 BEGIN
						SELECT 
						Branch_ID AS id
					,	Branch_Name AS name 
						FROM setup_Branch_master  

						UNION

						SELECT
						Branch_ID AS id
					,	Branch_Name AS name 
						FROM [HHL].[dbo].setup_Branch_master  
						ORDER BY 2
				 END
				 ELSE IF @Origin_Type = 'W'
				 BEGIN
						SELECT 
						Warehouse_ID AS id
					,	Warehouse_Name AS name 
						FROM setup_warehouse_master 
						ORDER BY 2
				 END
				 ELSE IF @Origin_Type = ''
				 BEGIN
						SELECT
						'' AS id
					,	'' AS name
				 END
			END	
		END TRY

		BEGIN CATCH
				SET @tState = ERROR_MESSAGE()
				SELECT @tState		
				ROLLBACK TRANSACTION
		END CATCH
END