IF OBJECTPROPERTY(object_id('SP_GET_ORGIN_TYPE_ID'), N'IsProcedure') = 1
DROP PROCEDURE SP_GET_ORGIN_TYPE_ID
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_GET_ORGIN_TYPE_ID]
	 @OriginTypeID varchar(50) = null
	,@ID           varchar(100) = null
	,@Company_ID   int
	,@Property_ID  int
AS 

IF @OriginTypeID = 'E'

BEGIN
 SELECT EMP.Employee_ID id
 , CASE WHEN EMP.Middle_Name IS NULL  THEN EMP.First_Name +  ' ' + EMP.Last_Name ELSE EMP.First_Name +  ' ' + EMP.Middle_Name + ' ' + EMP.Last_Name END AS NAME
 ,SDM.Name AS 'Department'
 FROM SETUP_EMPLOYEE_PERSONAL_MASTER AS EMP
 INNER JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER mcu ON mcu.UserName = emp.User_ID and mcu.CompanyID = @Company_ID
 INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM ON SECM.Employee_ID = EMP.Employee_ID
 INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = SECM.Department_Id
 WHERE 1=1
 AND  EMP.IsActive = 1 
 AND  EMP.Branch_Id = @Property_ID
 ORDER BY 2
END

IF @OriginTypeID = 'S'
BEGIN
SELECT ssd.Supplier_ID id,supplier_Name name
FROM setup_supplier_master ssm
INNER JOIN setup_supplier_detail ssd ON ssm.Supplier_ID = ssd.Supplier_ID
INNER JOIN ERPMembership.dbo.MEMBERSHIP_COMPANIES_USER mcu ON mcu.UserName = ssd.User_ID and mcu.CompanyID = @Company_ID 
WHERE  IsActive=1
AND COA_ID <> ''
order by 2
END

IF @OriginTypeID = 'St'

BEGIN
SELECT Warehouse_ID id,Warehouse_Name name
FROM setup_warehouse_master
WHERE IsActive=1
--AND Branch_Id = @Property_ID --Changes by Owais
ORDER BY 2
END

IF @OriginTypeID = 'D'
BEGIN
SELECT Department_ID AS ID,Name 
FROM SETUP_DEPARTMENT_MASTER SDM
WHERE 1 = 1
	  AND SDM.IsActive = 1
ORDER BY 2 ASC
END