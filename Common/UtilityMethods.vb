Imports Modules.Common.dsMembershipProfiles
Imports Modules.Common.dsMembershipProfilesTableAdapters

Public Class UtilityMethods
    Public Shared Function ValidatePinCode(ByVal UserName As String, ByVal PinCode As String) As Boolean
        Dim objCompany As New BOCompany
        Dim drCompany As VIEW_MEMBERSHIP_COMPANYRow
        drCompany = objCompany.GetCompanyByUser(UserName)
        If drCompany Is Nothing Then
            Return False
        End If
        If PinCode = drCompany.PinCode Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function GetConnectionStringByUserID(ByVal UserName As String) As String
        Dim objCompany As New BOCompany
        Dim drCompany As VIEW_MEMBERSHIP_COMPANYRow
        drCompany = objCompany.GetCompanyByUser(UserName)
        If drCompany Is Nothing Then
            Return Nothing
        Else
            Return drCompany.ConnectionString
        End If

    End Function

    Public Shared Function IsRightAllowed(ByVal dtRights As DataTable, ByVal formname As String, Optional ByVal groupTypeID As Integer = 0) As Boolean
        If dtRights Is Nothing Then
            Return False
        End If
        Dim dataRows() As DataRow
        If groupTypeID = 0 Then
            dataRows = dtRights.Select("Name='" + formname.ToString() + "'")
        Else
            dataRows = dtRights.Select("Name='" + formname.ToString() + "'  And Group_Type_ID=" + groupTypeID.ToString())
        End If
        If dataRows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function UserRightRow(ByVal dtRights As DataTable, ByVal formname As String, Optional ByVal groupTypeID As Integer = 0) As DataRow
        If dtRights Is Nothing Then
            Return Nothing
        End If
        Dim dataRows() As DataRow
        If groupTypeID = 0 Then
            dataRows = dtRights.Select("Name='" + formname.ToString() + "'")
        Else
            dataRows = dtRights.Select("Name='" + formname.ToString() + "'  And Group_Type_ID=" + groupTypeID.ToString())
        End If
        If dataRows.Count > 0 Then
            Return dataRows(0)
        Else
            Return Nothing
        End If
    End Function

    Public Shared Function IsRightAllowed(ByVal dtRights As DataTable, ByVal formID As Integer, Optional ByVal rightName As String = "") As Boolean
        If dtRights Is Nothing Then
            Return False
        End If
        Dim dataRows() As DataRow = dtRights.Select("Form_ID=" + formID.ToString())
        If rightName = "" Then
            If dataRows.Count > 0 Then
                Return True
            Else
                Return False
            End If
        End If
        Dim dr As DataRow

        Select Case rightName
            Case "CanView"
                For Each dr In dataRows
                    If dr("Can_View") = 1 Or dr("Can_View") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanPrepare"
                For Each dr In dataRows
                    If dr("Can_Prepare_By") = 1 Or dr("Can_Prepare_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanEdit"
                For Each dr In dataRows
                    If dr("Can_Edit") = 1 Or dr("Can_Edit") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanChangeStatus"
                For Each dr In dataRows
                    If dr("Can_Change_Status_By") = 1 Or dr("Can_Change_Status_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanCheck"
                For Each dr In dataRows
                    If dr("Can_Check_By") = 1 Or dr("Can_Check_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanDelete"
                For Each dr In dataRows
                    If dr("Can_Delete") = 1 Or dr("Can_Delete") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove1"
                For Each dr In dataRows
                    If dr("Can_Approve1_By") = 1 Or dr("Can_Approve1_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove2"
                For Each dr In dataRows
                    If dr("Can_Approve2_By") = 1 Or dr("Can_Approve2_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove3"
                For Each dr In dataRows
                    If dr("Can_Approve3_By") = 1 Or dr("Can_Approve3_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove4"
                For Each dr In dataRows
                    If dr("Can_Approve4_By") = 1 Or dr("Can_Approve4_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove5"
                For Each dr In dataRows
                    If dr("Can_Approve5_By") = 1 Or dr("Can_Approve5_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove6"
                For Each dr In dataRows
                    If dr("Can_Approve6_By") = 1 Or dr("Can_Approve6_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove7"
                For Each dr In dataRows
                    If dr("Can_Approve7_By") = 1 Or dr("Can_Approve7_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove8"
                For Each dr In dataRows
                    If dr("Can_Approve8_By") = 1 Or dr("Can_Approve8_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove9"
                For Each dr In dataRows
                    If dr("Can_Approve9_By") = 1 Or dr("Can_Approve9_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove10"
                For Each dr In dataRows
                    If dr("Can_Approve10_By") = 1 Or dr("Can_Approve10_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove11"
                For Each dr In dataRows
                    If dr("Can_Approve11_By") = 1 Or dr("Can_Approve11_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanApprove12"
                For Each dr In dataRows
                    If dr("Can_Approve12_By") = 1 Or dr("Can_Approve12_By") = True Then
                        Return True
                    End If
                Next
                Return False
            Case "CanApprove13"
                For Each dr In dataRows
                    If dr("Can_Approve13_By") = 1 Or dr("Can_Approve13_By") = True Then
                        Return True
                    End If
                Next
                Return False

            Case "CanReceive"
                For Each dr In dataRows
                    If dr("Can_Receive_By") = 1 Or dr("Can_Receive_By") = True Then
                        Return True
                    End If
                Next
                Return False
        End Select
    End Function

    Public Shared Function IsRightAllowed(ByVal dr As DataRow, ByVal rightName As String) As Boolean
        If dr Is Nothing Then
            Return False
        End If
        If rightName = "" Then
            Return False
        End If
        Select Case rightName
            Case "CanView"
                If dr("Can_View") = 1 Or dr("Can_View") = True Then
                    Return True
                End If
                Return False
            Case "CanPrepare"

                If dr("Can_Prepare_By") = 1 Or dr("Can_Prepare_By") = True Then
                    Return True
                End If

                Return False

            Case "CanEdit"

                If dr("Can_Edit") = 1 Or dr("Can_Edit") = True Then
                    Return True
                End If

                Return False

            Case "CanDelete"

                If dr("Can_Delete") = 1 Or dr("Can_Delete") = True Then
                    Return True
                End If

                Return False

            Case "CanChangeStatus"

                If dr("Can_Change_Status_By") = 1 Or dr("Can_Change_Status_By") = True Then
                    Return True
                End If

                Return False

            Case "CanCheck"

                If dr("Can_Check_By") = 1 Or dr("Can_Check_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove1"

                If dr("Can_Approve1_By") = 1 Or dr("Can_Approve1_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove2"

                If dr("Can_Approve2_By") = 1 Or dr("Can_Approve2_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove3"

                If dr("Can_Approve3_By") = 1 Or dr("Can_Approve3_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove4"

                If dr("Can_Approve4_By") = 1 Or dr("Can_Approve4_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove5"

                If dr("Can_Approve5_By") = 1 Or dr("Can_Approve5_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove6"

                If dr("Can_Approve6_By") = 1 Or dr("Can_Approve6_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove7"

                If dr("Can_Approve7_By") = 1 Or dr("Can_Approve7_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove8"

                If dr("Can_Approve8_By") = 1 Or dr("Can_Approve8_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove9"

                If dr("Can_Approve9_By") = 1 Or dr("Can_Approve9_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove10"

                If dr("Can_Approve10_By") = 1 Or dr("Can_Approve10_By") = True Then
                    Return True
                End If

                Return False

            Case "CanApprove11"

                If dr("Can_Approve11_By") = 1 Or dr("Can_Approve11_By") = True Then
                    Return True
                End If
                Return False

            Case "CanApprove12"

                If dr("Can_Approve12_By") = 1 Or dr("Can_Approve12_By") = True Then
                    Return True
                End If

                Return False
            Case "CanApprove13"

                If dr("Can_Approve13_By") = 1 Or dr("Can_Approve13_By") = True Then
                    Return True
                End If

                Return False

            Case "CanReceive"

                If dr("Can_Receive_By") = 1 Or dr("Can_Receive_By") = True Then
                    Return True
                End If

                Return False
        End Select
    End Function

    Public Shared Function GetMDYFormat(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Dim sp2() As String = sp(2).Split(" ")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    End Function

    Public Shared Function GetModuleType(ByVal ModuleType As String) As Modules
        Select Case ModuleType.ToLower
            Case "procurement"
                Return Modules.Procurement
            Case "inventory"
                Return Modules.Inventory
            Case "pms"
                Return Modules.PMS
            Case "efinancials"
                Return Modules.GeneralLedger
            Case "invoicing"
                Return Modules.Invoicing
            Case "security"
                Return Modules.Security
            Case "humanresource"
                Return Modules.HumanResource
        End Select
    End Function

    Public Shared Function GetModuleMasterPage(ByVal ModuleType As String) As String
        Select Case ModuleType.ToLower
            Case "procurement"
                Return "~/procurement/MasterPage.Master"
            Case "inventory"
                Return "~/inventory/MasterPage.Master"
            Case "pms"
                Return "~/pms/MasterPage.Master"
            Case "efinancials"
                Return "~/efinancials/MasterPage.Master"
            Case "invoicing"
                Return "~/invoicing/MasterPage.Master"
            Case "security"
                Return "~/procurement/MasterPage.Master"
            Case "humanresource"
                Return "~/HRM/MasterPage.Master"
        End Select
    End Function
End Class
