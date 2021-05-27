
Public Class Connections

    'Private Shared _ConnectionString As String = String.Empty
    'Public Shared MASTER_SETUP As String = "MasterSetupConnectionString"
    'Public Shared GENERAL_LEDGER As String = "GLConnectionString"
    'Public Shared PMS As String = "PMSConnectionString"
    'Public Shared SALES_SURVEY As String = "SQLConnectionStringSurvey"
    'Public Shared Procurement As String = "ProcurementConnectionString"
    'Public Shared Invoicing As String = "InvoicingConnectionString"
    'Public Shared SECURITY As String = "PMSConnectionString"
    'Public Shared HUMAN_RESOURCE As String = "HRConnectionString"
    'Public Shared Inventory As String = "SQLConnectionStringInventory"
    'Shared Sub New()
    '    _ConnectionString = UserProfileInfo.GetProfile.ConnectionString
    'MASTER_SETUP = _ConnectionString
    'GENERAL_LEDGER = _ConnectionString
    'PMS = _ConnectionString
    'SALES_SURVEY = _ConnectionString
    'Procurement = _ConnectionString
    'Invoicing = _ConnectionString
    'SECURITY = _ConnectionString
    'HUMAN_RESOURCE = _ConnectionString
    'INVENTORY = _ConnectionString
    'End Sub

    Public Shared ReadOnly Property MASTER_SETUP() As String
        Get
            Return UserProfileInfo.GetProfile.ConnectionString
        End Get
    End Property

    Public Shared ReadOnly Property GENERAL_LEDGER() As String
        Get
            Return UserProfileInfo.GetProfile.ConnectionString
        End Get
    End Property
    Public Shared ReadOnly Property PMS() As String
        Get
            Return UserProfileInfo.GetProfile.ConnectionString
        End Get
    End Property
    Public Shared ReadOnly Property SALES_SURVEY() As String
        Get
            Return UserProfileInfo.GetProfile.ConnectionString
        End Get
    End Property
    Public Shared ReadOnly Property Procurement() As String
        Get
            Return UserProfileInfo.GetProfile.ConnectionString
        End Get
    End Property
    Public Shared ReadOnly Property Invoicing() As String
        Get
            Return UserProfileInfo.GetProfile.ConnectionString
        End Get
    End Property
    Public Shared ReadOnly Property SECURITY() As String
        Get
            Return UserProfileInfo.GetProfile.ConnectionString
        End Get
    End Property
    Public Shared ReadOnly Property HUMAN_RESOURCE() As String
        Get
            Return UserProfileInfo.GetProfile.ConnectionString
        End Get
    End Property
    Public Shared ReadOnly Property INVENTORY() As String
        Get
            Return UserProfileInfo.GetProfile.ConnectionString
        End Get
    End Property
    Public Shared ReadOnly Property CRM() As String
        Get
            Return UserProfileInfo.GetProfile.ConnectionString
        End Get
    End Property

End Class


