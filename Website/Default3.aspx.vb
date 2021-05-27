Imports System.Web.Script.Services
Imports System.Web.Services
Imports SecurityCS.BAL
Imports System.Data.SqlClient
Imports System.Data
Imports iTextSharp.text
Imports Modules.Common

Partial Class Default3
    Inherits System.Web.UI.Page
#Region "Declaration"
    Public CVBO As CatalogViewBO
    Dim rst As Result
#End Region
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Response.Redirect(ConfigurationManager.AppSettings("DashboardNewLink").ToString())
    End Sub
    Public Shared Function getItems(categoryID As Int64) As DataTable
        Dim dt As New DataTable()
        Dim CVBO As CatalogViewBO = New CatalogViewBO()
        Dim rst As New Result()
        rst = CVBO.CatalogViewGETITEMS(categoryID, AppUtility.GetEmployeeID)
        Return rst.ResultSet.Tables(0)
    End Function

    <WebMethod> _
    <ScriptMethod(UseHttpGet:=True, ResponseFormat:=ResponseFormat.Json)> _
    Public Shared Function elist(catId As Integer) As List(Of items)
        Dim eve As New List(Of items)()
        eve = (From row In getItems(catId).Rows Select New items() With { _
             .Name = row("Name").ToString(), _
             .Description = row("Description").ToString(), _
             .ItemPic_url = row("ItemPic_url").ToString(), _
             .Unit_Price = "ID: " + row("Item_ID") + " / " + "PKR: " + String.Format(System.Globalization.CultureInfo.GetCultureInfo("de-DE"), "{0:0#}", row("Unit_Price")) _
        }).ToList()
        Return eve
    End Function
    '.Description = IIf(row("Description").ToString().Length > 47, row("Description").ToString().Substring(0, 47), row("Description").ToString()), _
End Class
Public Class items
    Public Property Name() As String
        Get
            Return m_Name
        End Get
        Set(value As String)
            m_Name = value
        End Set
    End Property
    Private m_Name As String
    Public Property Description() As String
        Get
            Return m_Description
        End Get
        Set(value As String)
            m_Description = value
        End Set
    End Property
    Private m_Description As String
    Public Property Unit_Price() As String
        Get
            Return m_Unit_Price
        End Get
        Set(value As String)
            m_Unit_Price = value
        End Set
    End Property
    Private m_Unit_Price As String
    Public Property ItemPic_url() As String
        Get
            Return m_ItemPic_url
        End Get
        Set(value As String)
            m_ItemPic_url = value
        End Set
    End Property
    Private m_ItemPic_url As String
End Class
