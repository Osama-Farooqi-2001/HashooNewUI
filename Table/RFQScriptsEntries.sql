 select *
 from SECURITY_FORMS
Order by  1 desc
 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(362,'RFQ (Request For Quotation)','RFQ (Request For Quotation)',1,1,Getdate(),1)


	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(363,'RFQ Basic','RFQ Basic',1,1,Getdate(),1)


	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(364,'RFQ List','RFQ List',1,1,Getdate(),1)


	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(365,'RFQ Project','RFQ Project',1,1,Getdate(),1)


	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(366,'RFQ Project List','RFQ Project List',1,1,Getdate(),1)


	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(367,'RFQ Supplier Response','RFQ Supplier Response',1,1,Getdate(),1)

	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(368,'RFQ Response View','RFQ Response View',1,1,Getdate(),1)

	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(369,'Pending RFQ CS','Pending RFQ CS',1,1,Getdate(),1)

	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(370,'RFQ Approval Hierarchy','RFQ Approval Hierarchy',1,1,Getdate(),1)

	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(371,'Setup RFQ Terms','Setup RFQ Terms',1,1,Getdate(),1)

	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(372,'RFQ Comparative Statement','RFQ Comparative Statement',1,1,Getdate(),1)

	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(373,'RFQ Question Comparative','RFQ Question Comparative',1,1,Getdate(),1)

	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(374,'RFQ Activity Log Report','RFQ Activity Log Report',1,1,Getdate(),1)

	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(375,'RFQ Comparison Report','RFQ Comparison Report',1,1,Getdate(),1)

	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(376,'RFQ Item Report','RFQ Item Report',1,1,Getdate(),1)

	  

 --INSERT INTO security_forms ([Form_ID]
 --     ,[Form_Name]
 --     ,[Description]
 --     ,[Module_ID]
 
 --     ,[Created_By_ID]
 --     ,[Created_Date]
 
 --     ,[IsActive])
	--  Values(377,'RFQ Reports','RFQ Reports',1,1,Getdate(),1)

	

	--INSERT INTO SECURITY_MODULES_DETAIL(Form_ID,Module_ID
	--)
	--select Form_ID,1
	--from SECURITY_FORMS
	--where Form_ID > 361
	 
	update SECURITY_MODULES_DETAIL
	set Form_ID = SECURITY_FORMS.Form_ID,Module_ID= 1
	from SECURITY_FORMS
	where SECURITY_FORMS.Form_ID > 361

	select *
	from SECURITY_MODULES_DETAIL