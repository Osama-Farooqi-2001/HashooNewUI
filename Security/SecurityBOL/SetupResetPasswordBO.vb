Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class SetupResetPasswordBO

    Private SRPD As New SetupResetPasswordDO(Connections.Procurement)

    Public Function GetStartupData() As Result
        Return SRPD.GetStartupData()
    End Function

End Class
