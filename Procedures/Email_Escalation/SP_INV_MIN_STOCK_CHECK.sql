IF OBJECTPROPERTY(OBJECT_ID('SP_INV_MIN_STOCK_CHECK'), N'IsProcedure') = 1
DROP PROCEDURE SP_INV_MIN_STOCK_CHECK
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_INV_MIN_STOCK_CHECK]
AS
BEGIN
Declare @Form_ID int, 
		@Hours int,
		@Subject NVARCHAR(255), 
		@Subject2 NVARCHAR(255), 
		@Body NVARCHAR(MAX),
		@Body2 NVARCHAR(MAX),
		@Table NVARCHAR(MAX),
		@err int, 
		@tot int,
		@Index int,
		@Item_ID NVARCHAR(20),
		@Item_Name NVARCHAR(500),
		@Stock_In_Hand DECIMAL(18,2), 
		@link nvarchar(max)
Set @link = ' <br> URL: <a href=http://p2p.hashoohotels.com/Inventory/Reports/ReOrderStockReport.aspx>http://p2p.hashoohotels.com/Inventory/Reports/ReOrderStockReport.aspx</a> <br> ' -- For Test

Declare @EmailTableReorderLevel table(
       SNO INTEGER IDENTITY(1,1),
       [Item_ID] NVARCHAR(20),
       [Item_Name] NVARCHAR(500),
	   Stock_in_hand DECIMAL(18, 2)
       )

SELECT 
	@Form_ID = Form_ID,
	@Subject = Subject, 
	@Body = Body, 
	@Hours = Hours
FROM EMAIL_ESCALATION_MASTER
Where Form_ID = 339 And Action = 'Warning'
  
Insert Into @EmailTableReorderLevel (Item_ID, Item_Name, Stock_in_hand)

		SELECT 
			  ISIM.Item_ID AS [Item ID],
			  ISIM.Name AS [Item Name],
			  dbo.GET_ITEM_OB_QUANTITY(ISIM.Item_ID,1,'O',Warehouse_ID,GETDATE()) AS [Stock In Hand]
			  FROM SETUP_ITEM_STOCK_LEVEL_MASTER SISL
			  INNER JOIN INVENTORY_setup_item_master ISIM ON ISIM.Item_ID = SISL.Item_ID
		WHERE 1 = 1
			  AND SISL.Minimum_Level >= dbo.GET_ITEM_OB_QUANTITY(ISIM.Item_ID,1,'O',Warehouse_ID,getdate())
			  AND SISL.Is_Active = 1
			  AND ISIM.Is_Active = 1
			  AND ISIM.Is_Store_Item = 1
		ORDER BY ISIM.Name
              
  SET @Table =  
	  N'
	  <style>
    td {border: solid black 1px}
    </style>
	<table style="width:100%; border:1px Solid">
  <tr>
    <th Style=border: 1px Solid;>Item ID</th>
    <th Style=border: 1px Solid;>Item Name</th>
    <th Style=border: 1px Solid;>Stock In Hand</th>
  </tr>'
	 + CAST((
        SELECT
		'<td align=center>' + Item_ID + '</td><td align=center>' + Item_Name + '</td><td align=center>' + CONVERT(NVARCHAR, Stock_in_hand) + '</td>'
  FROM @EmailTableReorderLevel
  WHERE 1 = 1
  FOR XML RAW('tr'), ELEMENTS
  ) AS NVARCHAR(MAX))
  + '</table>'
        
	SET @Table = Replace(@Table, '&lt;td align=center&gt;', '<td align=center>')
	SET @Table = Replace(@Table, '&lt;/td&gt;', '</td>')
Set @Subject2 = @Subject
        set @Body2 =  'Respected User, <br><br> ' + @Body + '<br><br>' + @Table  +'<br><br> Please click following link to view details of consumed stock items:<br>' + @link + '<br>For further assistance, you may also contact us at below support numbers. <br><br> Tejari Team <br><br><i>This is a system generated notification please do not respond to this message. </i><br><br> Tejari Helpline <br> Lahore: +92 42 36311 848 <br><br> Karachi: +92 21 32271 841–4 <br><br> Islamabad: +92 51 4573 238-41<br>  <br> Email: <a href="mailto:support.tejari@zahdangroup.com">support.tejari@zahdangroup.com</a>'
        --Print @Body2
		exec [msdb].[dbo].[sp_send_dbmail] @profile_name = 'HASHOO P2P', @recipients = 'owais.professional2011@gmail.com;mo.tejari@zahdangroup.com', @subject = @Subject2 , @body = @Body2 ,@body_format = 'HTML'
              
        SET @err = @@ERROR
        IF @err <> 0
        BEGIN
                RETURN
        END
END
