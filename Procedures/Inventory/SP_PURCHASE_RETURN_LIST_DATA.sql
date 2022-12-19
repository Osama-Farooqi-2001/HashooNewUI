IF OBJECTPROPERTY(OBJECT_ID('SP_PURCHASE_RETURN_LIST_DATA'), N'IsProcedure') = 1
DROP PROCEDURE SP_PURCHASE_RETURN_LIST_DATA
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- [SP_ISSUE_LIST_DATA] 1,10000,'1',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'shahnawaz.raza',NULL,NULL,null,NULL,NULL
CREATE PROCEDURE [dbo].[SP_PURCHASE_RETURN_LIST_DATA]
(	
	 @startRowIndex int,
	 @pageSize int,
	 @Status varchar(1)='' 
	,@Transaction_ID Varchar(20)=''
	,@OriginType varchar(1)=''
	,@OriginID bigint
	,@From_Site_ID bigint
	,@External_Ref_No2 varchar(20)=''
	,@CRCCode varchar(20) = ''
	,@Document_ID bigint
	,@Warehouse_ID bigint
	,@Service_ID bigint
	,@Purpose_ID bigint
	,@External_Ref_No1 varchar(20)='' 
	,@UserName varchar(100)
	,@FromDate smalldatetime=null
	,@ToDate smalldatetime=null
	,@PreparedByID varchar(20)=''
	,@Item varchar(50) = NULL
	,@Projection_Code varchar(50)=null
)
AS	
BEGIN

DECLARE @SQL varchar(MAX)
DECLARE @SQLTABLE varchar(50)
DECLARE @SQLWHERE varchar(MAX)
DECLARE @SQLFORRECORD varchar(MAX)
DECLARE @SQLFORTOTAL varchar(MAX)
,  @Employee_ID int
SET @SQLTABLE=''

 
 SELECT @Employee_ID = Employee_ID
 FROM SETUP_EMPLOYEE_PERSONAL_MASTER
 WHERE 1=1
 AND User_ID = @UserName
 
IF @From_Site_ID is not NULL Or (@Item <> '' And @Item is Not Null)
BEGIN
	SET @SQLTABLE = ' , Issue_Detail sd '
END 

SET @SQL =' WITH DATA AS (select distinct ROW_NUMBER() OVER (ORDER BY r.Transaction_ID desc ) SNO,
						r.Transaction_ID ''Transaction ID'',
						r.DocumentTR_ID ''DocumentTR_ID'',
						ISNULL(r.External_Ref_No1,rm.Transaction_ID) ''External_Ref_No1'',
						convert(varchar,r.Issue_Date,103) ''Date'',
						D.Description ''Document'',
						Issue_Type = CASE WHEN r.Issue_Type = ''E'' THEN ''Employee'' WHEN r.Issue_Type = ''S'' THEN ''Supplier'' WHEN r.Issue_Type = ''B'' THEN ''Branch'' WHEN r.Issue_Type = ''D'' THEN ''Department'' END,
						--dbo.GET_CUSTOMER_NAME (r.Issue_Type,r.Issue_ID) AS ID,
						SSM.Supplier_Name AS ID,
						whm.Warehouse_Name,
						r.External_Ref_No2 ''PHFRef'',
						--(ITO.First_Name + '' '' + ISNULL(NULLIF(ITO.Middle_Name, '''') + '' '', '''') + '''' + ITO.Last_Name) ''Issue_To'',
						CASE WHEN r.Issue_Type = ''D'' THEN (SDM.Name)
							 WHEN r.Issue_Type = ''S'' THEN (Supplier_Name)
							 WHEN r.Issue_Type = ''E''  THEN (ITO.First_Name + '' '' + ISNULL(NULLIF(ITO.Middle_Name, '''') + '' '', '''') + '''' + ITO.Last_Name) END AS ''Issue_To'',
						(u3.First_Name + '' '' + ISNULL(NULLIF(u3.Middle_Name, '''') + '' '', '''') + '''' + u3.Last_Name) ''Prepared By'',
						(u1.First_Name + '' '' + ISNULL(NULLIF(u1.Middle_Name, '''') + '' '', '''') + '''' + u1.Last_Name) ''Sent By'',
						(u2.First_Name + '' '' + ISNULL(NULLIF(u2.Middle_Name, '''') + '' '', '''') + '''' + u2.Last_Name) ''Sent To'',
						(u4.First_Name + '' '' + ISNULL(NULLIF(u4.Middle_Name, '''') + '' '', '''') + '''' + u4.Last_Name) ''Checked By'',
						r.Checked_Date AS ''Checked Date''
						,		SDM2.Name AS Department
						'

SET @SQLWHERE='from Issue_master r  
LEFT JOIN inventory_setup_form_master d ON d.Form_ID  = r.Document_ID
LEFT JOIN setup_warehouse_master whm ON whm.Warehouse_ID = r.Warehouse_ID
left join setup_employee_personal_master u1  on u1.User_ID = r.Make_ID
left join setup_employee_personal_master u2 on u2.User_ID = r.Make_ID 
left join setup_employee_personal_master u3 on u3.User_ID = r.Make_ID
left join setup_employee_personal_master u4 on u4.User_ID = r.Checked_By 
INNER JOIN SETUP_EMPLOYEE_COMPANY_MASTER SECM2 ON SECM2.Employee_ID = u3.Employee_ID
LEFT JOIN setup_employee_personal_master ITO ON ITO.Employee_ID = r.Issue_ID
LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM ON SDM.Department_ID = r.Issue_ID
LEFT OUTER JOIN SETUP_DEPARTMENT_MASTER SDM2 ON SDM2.Department_ID = SECM2.Department_Id
LEFT OUTER JOIN	ISSUE_MASTER_SUPPLIER_DETAILS SSM ON SSM.Supplier_ID = r.Issue_ID AND SSM.Transaction_ID = r.Transaction_ID
LEFT JOIN receipt_Master rm ON rm.receipt_master_id = r.receipt_master_id
--'+ @SQLTABLE +'  

where (r.Make_ID=u3.User_ID) 
and  (d.Form_ID=R.Document_ID) 
and (r.Sent_By=u1.User_ID) 
--and (r.Sent_To = (SELECT Employee_ID FROM Setup_employee_personal_Master where 1=1
--and user_id = u1.User_ID ))
  and (r.Make_ID = '''+ @UserName +'''  )
'

IF @Status <>''
BEGIN
	IF @Status='0'
		--SET @SQL = @SQL + ' And (isnull(Approved2_By,'''') = '''')   And r.Is_Active=1 '
		SET @SQLWHERE = @SQLWHERE + ' And r.Make_ID=''' + @UserName + '''  And r.Is_Active=1 '
		
	else IF @Status='2'
		SET @SQLWHERE = @SQLWHERE + ' And (isnull(r.Checked_By,'''') = '''')  And r.Make_ID=''' + @UserName + ''' And r.Sent_To <> ''' + @UserName + ''' And r.Is_Active=1 '
	ELSE IF @Status='1'
		SET @SQLWHERE = @SQLWHERE + ' And (isnull(r.Checked_By,'''') = '''') And r.Is_Active=1 And r.Make_ID=''' + @UserName + ''''  --And Sent_To=''' + @UserName + '''    '
	ELSE IF @Status='3'
		SET @SQLWHERE = @SQLWHERE + ' And isnull(r.Checked_By,'''') <> ''''  And r.Make_ID=''' + @UserName + ''' And r.Is_Active=1 '
	ELSE IF @Status='4'
		SET @SQLWHERE = @SQLWHERE + ' And r.Is_Active=0 '
END


IF @Transaction_ID <> ''
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' And r.Transaction_ID Like ''%' + @Transaction_ID + '%'' '
END

IF @OriginType <> '0'
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' And Issue_Type= ''' + @OriginType + ''' '
END

IF @OriginID is not NULL
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' And Issue_ID=''' + convert(varchar,@OriginID) + ''' '
END 

IF @From_Site_ID is not NULL
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' And r.Transaction_ID = sd.Transaction_ID And From_Site_ID=''' + convert(varchar,@From_Site_ID) + ''' '
END 

IF @Item <> '' And @Item is Not Null
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' And r.Transaction_ID = sd.Transaction_ID And sd.Item_ID =''' + @Item + ''' ' 
END

IF @External_Ref_No2 <> ''
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' And External_Ref_No2= ''' + @External_Ref_No2 + ''' '
END

IF @Document_ID is not NULL
BEGIN
	 SET @SQLWHERE = @SQLWHERE + ' And r.Document_ID = ' + CONVERT(VARCHAR,@Document_ID) +  ' '
END

IF @Warehouse_ID is not NULL
BEGIN
	 SET @SQLWHERE = @SQLWHERE + ' And Warehouse_ID = ''' + CONVERT(VARCHAR,@Warehouse_ID) +  ''' '
END

IF @External_Ref_No1 <> ''
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' And External_Ref_No1= ''' + @External_Ref_No1 + ''' '
END

IF @PreparedByID <> ''
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' And r.Make_ID= ''' + @PreparedByID + ''' '
END

IF @Projection_Code<>''
BEGIN
	SET @SQLWHERE = @SQLWHERE + ' And Projection_Code= ''' + @Projection_Code + ''' '
END

IF @FromDate is NOT NULL and @ToDate is not NULL 
 		 SET @SQLWHERE = @SQLWHERE + ' And r.Issue_Date between '''+ convert(varchar,@FromDate,106) + ''' and ''' + convert(varchar,dateadd(dd,1,@ToDate),106) + ''' '
ELSE IF @FromDate is NOT NULL
		SET @SQLWHERE = @SQLWHERE + ' And r.Issue_Date >= ''' + convert(varchar,@FromDate,106) + ''' '
ELSE IF @ToDate is NOT NULL
		SET @SQLWHERE = @SQLWHERE + ' And r.Issue_Date <= ''' + convert(varchar,@Todate,106) + ''' '

SET @SQL = @SQL+ @SQLWHERE + ') Select * From DATA WHERE SNO BETWEEN ' + CONVERT(Varchar,@startRowIndex) + ' AND ' + CONVERT(Varchar,@startRowIndex+@pageSize) + ' ORDER BY SNO'
EXEC (@SQL +';SELECT COUNT(*) ''Count'' '+ @SQLWHERE )
PRINT (@SQL +';SELECT COUNT(*) ''Count'' '+ @SQLWHERE )

END