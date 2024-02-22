Public Enum Modules
    GeneralLedger = 1
    PMS = 1
    Procurement = 1
    Invoicing = 1
    Security = 1
    Inventory = 1
    HumanResource = 1
    CMS = 8
End Enum
Public Enum PaymentTerms As Integer
    Other = 13
    ADVPayment = 2
End Enum

Public Enum AMRTypeMaster As Integer
    CER = 8
    MarketList = 10
    Normal = 1
End Enum

Public Enum ExpenditureType As Integer
    CAPEX = 1
    OPEX = 2
End Enum

Public Enum Companies As Integer
    PSL = 1
    HHL = 2
End Enum

Public Enum SETUP_ACTIVITY_TYPES As Integer

    Prepared = 1
    Approved1 = 2
    Approved2 = 3
    Approved3 = 4
    Approved4 = 5
    Approved5 = 6
    Approved6 = 7
    Approved7 = 8
    Approved8 = 9
    Approved9 = 10
    Approved10 = 11
    Approved11 = 12
    Approved12 = 13
    Approved13 = 14
    RECEIVED = 15
    Updated = 16
    SentBacked = 17
    Viewed = 18
    Checked = 19
    NonBudgeted = 20
    Cancelled = 21
    Verified = 22
    LastApproved = 23
    POGenerated = 24
    SaveAsDraft = 25
    CheckIn = 26
    CheckedIn = 27
    PartialCheckIn = 28
    ManuallyClosed = 29
    ReadyforCheckout = 30
    Checkedout = 31
    GatePassApproved = 32
End Enum

Public Enum SETUP_DEPARTMENT_MASTER As Integer
    CostControl = 49
End Enum

Public Enum AMR_ROUTING_REASONS As Integer
    Approved1 = 1
    Approved2 = 2
    Approved3 = 3
    Approved4 = 4
    Approved5 = 5
    Approved6 = 6
    Approved7 = 7
    Approved8 = 8
    Approved9 = 18
    Approved10 = 19
    CancelledAR = 22
    CancelledIR = 20
    CancelledMasterCatalogue = 27
    CancelledPO = 14
    CancelledPR = 9
    CancelledSupplierRequest = 31
    DeclinedPO = 15
    Draft = 24
    ForDelivery = 13
    FullyGenerated = 30
    Issuance = 21
    MasterCatalogueAccepted = 25
    MasterCatalogueDeclined = 26
    Modification = 10
    OpenedAR = 23
    PartiallyGenerated = 29
    POAccepted = 16
    POCreated = 17
    POinProcess = 12
    Resubmit = 11
    SupplierApproval = 28
    Approval11 = 32
    Approval12 = 33
    Created = 34
    Cancelled = 35
    CheckIn = 36
    CheckedIn = 37
    PartialCheckIn = 38
    LastApproved = 39
    ManuallyClosed = 40
    ReadyforCheckout = 41
    Checkedout = 42
    GatePassApproved = 43
End Enum

Public Enum EnumGatePass As Integer

    Returnable = 1
    NonReturnable = 0

End Enum

Public Enum P2PRoles As Integer
    Administrator = 5
    Procurement = 18
    Supplier = 20
    PRInitiator = 21
    PR_POApproval = 22
    POInitiator = 23
    CustomerSupport = 24
    CostController = 25
    StoreUser = 26
    PaymentAdviceApproval = 27
    POInitiator_Approval = 28
    ReceiptInitiator = 29
    Reports = 30
    PA_COST_PRPOAPPROVAL = 31
    HO_PRInitiator = 32
    HO_PR_POApproval = 33
    HO_POInitiator = 34
    HO_Finance = 35
    ReceiptInitiator_StoreUser = 36
End Enum
