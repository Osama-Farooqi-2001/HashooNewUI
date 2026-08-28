Imports Security.SecurityBOL
Imports System.Data.SqlTypes
Imports Modules.Common
Imports System.Data
Imports System.Web
Imports System.Linq
Imports System.Web.Services
Imports HRMS.Data.BLL
Imports HRMS.Data
Imports HumanResource.HumanResourceBOL
Imports System.IO

Partial Class MasterSupplierSetup
    Inherits System.Web.UI.Page

#Region "Declaration"

    Dim _objData As SupplierBusinessObject
    Dim objUser As MembershipUser
    Dim objProfile As ProfileCommon
    Dim objEmployee As New BOMembership

    Dim DetailSerialCount As Integer
    Dim FormID As Integer = 25
    Dim CompanyName As String

    Dim PendingActionEmail As String = String.Empty
    Dim RoutingReason As Integer
    Dim Routing As String = String.Empty

    Dim EmailSentToName As String = String.Empty
    Dim EmailRole As String = String.Empty
    Dim Activity_Type_ID As Integer

    Dim LastApprovedText As String = "A Supplier Request has been finally approved and requested supplier has been incorporated. Details are as follows:" ''sent To Approval     
    Dim ApprovalActionTxt As String = "A Supplier Request is pending in your bucket for necessary approval. Details are as follows:" ''sent To Approval     
    Dim Sentbackfromapprovalauthority As String = "Your Supplier Request has been sent back by approval authority for necessary action. Details are as follows:" '' Sent Back From Approval Authority
    Dim Disapprovedfromapprovalauthorit As String = "Your Supplier Request has been disapproved and cancelled by approval authority. Details are as follows:" '' DisApproved  From Approval Authority    

#End Region

#Region "Procedure"

    Protected Sub RemoveSession() '' Remove All Session Value into All Session Variable

        Session(txtTransactionID.Text.Trim + "SupplierDetailTable") = Nothing
        Session("Provinces") = Nothing
        Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable") = Nothing

    End Sub
    Protected Sub SendSupplierCredentialsEmail(ByVal ContactPerson As String, ByVal SupplierName As String, ByVal TempPassword As String)
        Try
            Dim statements(12) As String
            Dim objProfile As UserProfileProperties
            objProfile = UserProfileInfo.ProfileObject(User_IDTextBox.Text)

            Dim Subject As String = "P2P - Supplier Registration"

            statements(0) = "Respected User Mr./Ms. " + ContactPerson + ","
            statements(1) = "Greetings from Tejari Pakistan !"
            statements(2) = "It is to inform your kind self that Tejari Pakistan has implemented Procure to Pay (P2P) System for Hashoo Group of Hotels and " + SupplierName + ", will now be receiving online Purchase Orders and Master Catalogues from Hashoo Group Purchase Department to mark acknowledgment through Supplier Portal of its P2P System by following the instructions mentioned in attached user guide. Please find below URL along with User Name and Temporary Password for your ready reference. It is requested to please change your password after first login."
            statements(3) = "Username: "
            statements(4) = objProfile.UserName
            statements(5) = "Password: "
            statements(6) = TempPassword
            statements(7) = "URL: "
            statements(8) = System.Configuration.ConfigurationManager.AppSettings("DashboardLink")
            statements(9) = "This is a system generated password, you must change your password after login."

            Try
                Dim EmailFormating As EmailFormating = New EmailFormating
                EmailFormating.SendSupplierEmailWithAttachment(objProfile.Email, Subject, statements, 14)
            Catch ex As Exception
                Me.lblError.Text = " error while sending an email : " & ex.Message
                showHideAllButtons(True)
                Exit Sub
            End Try

        Catch ex As Exception
            Me.lblError.Text = " error while making email construction  : " & ex.Message
            showHideAllButtons(True)
            Exit Sub
        End Try
    End Sub

    Protected Function CheckApprovalHierarchy(ByVal Approval_Req_Type As String) As Boolean
        Dim ReturnedValue As Boolean

        If (txthdnApprovalSequence.Text = "Approval1") Then

            If btnApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_2()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval2") Then

            If btnApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_2()
                Return ReturnedValue
            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval3") Then

            If btnApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_2()
                Return ReturnedValue

            End If
        ElseIf (txthdnApprovalSequence.Text = "Approval4") Then

            If btnApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_1()
                Return ReturnedValue
            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_3()
                Return ReturnedValue
            ElseIf btnSentBack.Text = txtApprovals.Text Then

                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_2()
                Return ReturnedValue
            End If
        ElseIf (txthdnApprovalSequence.Text = "Approval5") Then

            If btnApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval5_ddlIsApproved5_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval5_ddlIsApproved5_SelectedValue_3()
                Return ReturnedValue
            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval5_ddlIsApproved5_SelectedValue_2()
                Return ReturnedValue

            End If
        ElseIf (txthdnApprovalSequence.Text = "Approval6") Then

            If btnApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval6_ddlIsApproved6_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval6_ddlIsApproved6_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval6_ddlIsApproved6_SelectedValue_2()
                Return ReturnedValue

            End If
        End If
        Return True
    End Function
    Protected Sub LoadSignatories()

        If UtilityMethods.IsRightAllowed(Session("UserRights"), FormID, "CanEdit") And Request.QueryString("SentTo") = User.Identity.Name Then

            Me.ddlModifiedBy.Items.Clear()
            Me.ddlModifiedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
            Me.txtModifiedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
            Me.ddlModifiedBy.Enabled = True
        End If

        Dim rst As Result = _objData.GetExistsUserInApprovalWorkflowSetup(lbl_Property_ID.Text, AppUtility.GetEmployeeID, ViewState("SUPLID"), User.Identity.Name)
        If chkIsActive.Checked = True Then

            If (rst.ResultSet.Tables(0).Rows.Count = 0) Then
                Response.Write("<Script Language=JavaScript>alert('You aren't allowed to approve a Supplier Request.')</Script>")
                Response.Write("<Script Language=JavaScript>window.location.href='../../default4.aspx'</Script>")
                Return
            End If

            If Me.ddlApproved1By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), FormID, "CanApprove1") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_1()
            ElseIf Me.ddlApproved2By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), FormID, "CanApprove2") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinSupplierSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_2()
            ElseIf Me.ddlApproved3By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), FormID, "CanApprove3") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinSupplierSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_3()
            ElseIf Me.ddlApproved4By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), FormID, "CanApprove4") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinSupplierSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_4()
            ElseIf Me.ddlApproved5By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), FormID, "CanApprove5") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinSupplierSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_5()
            ElseIf Me.ddlApproved6By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), FormID, "CanApprove6") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinSupplierSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_6()
            Else
                btnSave.Visible = False
                Return
            End If

        ElseIf chkIsActive.Checked = True Then
            If UtilityMethods.IsRightAllowed(Session("UserRights"), FormID, "CanChangeStatus") Then
                Me.SetControlsEnableStatus(False)
            Else
                Me.SetControlsEnableStatus(False)
            End If
        Else
            Me.SetControlsEnableStatus(False)
            btnSave.Visible = False
        End If
    End Sub

    <WebMethod()> _
    Public Shared Function checkusernameavailability(ByVal strUserName As String) As String
        Return System.Web.Security.Membership.GetUser(strUserName) Is Nothing
    End Function

    Private Sub LoadSupplierData(ByVal ds As DataSet)

        If ds.Tables(0).Rows.Count > 0 Then

            Dim values As List(Of String) = New List(Of String)()

            lbl_Current_Reason_ID.Text = ds.Tables(4).Rows(0)("Reason_ID")
            ''ViewState("SUPLID") = ds.Tables(0).Rows(0)("Supplier_ID")
            ViewState("SUPLID") = ds.Tables(0).Rows(0)("Supplier_Request_Master_ID")
            Me.txtVersion.Text = ds.Tables(0).Rows(0)("Versioning")

            If (Me.txtVersion.Text > 0) Then
                txtVersion.Visible = True
                lblVersion.Visible = True
            Else
                txtVersion.Visible = False
                lblVersion.Visible = False
            End If

            Me.txtTransactionID.Text = ds.Tables(0).Rows(0)("Transaction_ID")
            Me.txtTransactionDate.Text = Format(ds.Tables(0).Rows(0)("Transaction_Date"), "dd/MM/yyyy")
            Me.chkIsActive.Checked = ds.Tables(0).Rows(0)("IsActive")

            Me.txtJaggaerCode.Text = ds.Tables(0).Rows(0)("Jaggaer_Code")
            Me.User_IDTextBox.Text = ds.Tables(0).Rows(0)("User_ID")
            Me.IsthislastApproval.Checked = ds.Tables(0).Rows(0)("Is_last_Approval")

            Me.Prepare_By_Employee_ID.Text = ds.Tables(0).Rows(0)("Prepared_ID")
            Me.ddlVendorCategoryID.SelectedValue = ds.Tables(0).Rows(0)("Vendor_Category_ID")
            Me.txtSupplierName.Text = ds.Tables(0).Rows(0)("Supplier_Name")

            Me.txtContactPerson1.Text = ds.Tables(0).Rows(0)("Contact_Person")
            Me.txtContactPerson2.Text = ds.Tables(0).Rows(0)("Backup_Contact")
            Me.txtDesignation.Text = ds.Tables(0).Rows(0)("Designation")

            Me.txtAddress1.Text = ds.Tables(0).Rows(0)("Address1")
            Me.txtAddress2.Text = ds.Tables(0).Rows(0)("Address2")
            Me.txtAddress3.Text = ds.Tables(0).Rows(0)("Address3")

            Me.txtCNICNo.Text = ds.Tables(0).Rows(0)("CNIC_No")
            Me.ddlCountry.SelectedValue = ds.Tables(0).Rows(0)("Country_Id")
            Me.ddlCity.SelectedValue = ds.Tables(0).Rows(0)("City_ID")

            Me.txtPhoneNo.Text = ds.Tables(0).Rows(0)("Phone_No")
            Me.txtMobileNo.Text = ds.Tables(0).Rows(0)("Mobile_No")

            splitPhoneNumber()
            splitMobNumber()

            Me.txtFaxNo.Text = ds.Tables(0).Rows(0)("Fax_No")

            Me.ddlState.SelectedValue = ds.Tables(0).Rows(0)("State_Id")
            Me.txtCountryCode.Text = ds.Tables(0).Rows(0)("Country_Code")
            Me.txtPostalCode.Text = ds.Tables(0).Rows(0)("Postal_Code")

            Me.txtURL.Text = ds.Tables(0).Rows(0)("URL")
            Me.txtEmail.Text = ds.Tables(0).Rows(0)("Email")
            Me.txtSecondaryEmail.Text = ds.Tables(0).Rows(0)("Secondary_Email")

            Me.txtNTRNo.Text = ds.Tables(0).Rows(0)("NTR_No")

            splitNTNNumber()

            Me.txtSalesTaxNo.Text = ds.Tables(0).Rows(0)("Sales_Tax_No")
            Me.txtTECertificateNo.Text = ds.Tables(0).Rows(0)("Tax_Exempt_Certificate_No")

            Me.txtTEExpiryDate.Text = Format(ds.Tables(0).Rows(0)("Tax_Exempt_Expiry_Date"), "dd/MM/yyyy")
            Me.chkTaxExempt.Checked = Convert.ToBoolean(ds.Tables(0).Rows(0)("Tax_Exempt"))
            Me.txtSupplierID.Text = ds.Tables(0).Rows(0)("Supplier_ID")
            Me.txtSupplierRequestMasterID.Text = ds.Tables(0).Rows(0)("Supplier_Request_Master_ID")

            Me.ddlResgistrationStatusID.SelectedValue = ds.Tables(0).Rows(0)("Registration_Status_ID")
            Me.ddlVendorTypeID.SelectedValue = ds.Tables(0).Rows(0)("Vendor_Type_ID")
            Me.CredittermList.SelectedValue = ds.Tables(0).Rows(0)("Credit_Term_ID")

            Me.ddlBank.SelectedValue = ds.Tables(0).Rows(0)("Bank_Id")
            Me.txtBranchCode.Text = ds.Tables(0).Rows(0)("Branch_Code")
            Me.txtBranch_Name.Text = ds.Tables(0).Rows(0)("Branch_Name")

            Me.txtAccountNumber.Text = ds.Tables(0).Rows(0)("Account_Number")
            Me.txtBranchAddress.Text = ds.Tables(0).Rows(0)("Branch_Address")
            Me.txtBranchNo.Text = ds.Tables(0).Rows(0)("Branch_Contact_No")

            Me.ddlBranchCity.SelectedValue = ds.Tables(0).Rows(0)("Bank_City_Id")
            Me.txtIBAN.Text = ds.Tables(0).Rows(0)("IBAN")
            Me.ValidityDate.Text = Format(ds.Tables(0).Rows(0)("Validity_Date"), "dd/MM/yyyy")

            Me.DropDownListBusinessNature.SelectedValue = ds.Tables(0).Rows(0)("Business_Nature_ID")

            Me.DropDownListSupplierOverGroup.SelectedValue = ds.Tables(0).Rows(0)("SupplierOverGroupID")

            Me.ddlNTNStatus.SelectedValue = ds.Tables(0).Rows(0)("NTN_Status")
            Me.ddlSTNStatus.SelectedValue = ds.Tables(0).Rows(0)("STN_Status")


            If Not IsDBNull(ds.Tables(0).Rows(0)("Make_ID")) Then

                ViewState("Prepared_ID") = ds.Tables(0).Rows(0)("Make_ID")
                ViewState("PreparedByID") = ds.Tables(0).Rows(0)("Make_ID")
                Me.ddlPreparedBy.Items.Clear()
                Me.ddlPreparedBy.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Prepared_EMP_Name"), ds.Tables(0).Rows(0)("Make_ID")))
                Me.txtPreparedDate.Text = Format(ds.Tables(0).Rows(0)("Prepared_Date"), "dd/MM/yyyy hh:mm tt")

            End If

            If (Not IsDBNull(ds.Tables(0).Rows(0)("Edit_By"))) Then
                If (Not ds.Tables(0).Rows(0)("Edit_By") = String.Empty) Then
                    Me.ddlModifiedBy.Items.Clear()
                    Me.ddlModifiedBy.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Modified_Emp_Name"), ds.Tables(0).Rows(0)("Edit_By")))
                    Me.txtModifiedDate.Text = Format(ds.Tables(0).Rows(0)("Edit_Date"), "dd/MM/yyyy hh:mm tt")
                End If

            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved1_By")) Then
                Me.ddlApproved1By.Items.Clear()
                Me.ddlApproved1By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved1_EMP_Name"), ds.Tables(0).Rows(0)("Approved1_By")))
                Me.txtApproved1Date.Text = Format(ds.Tables(0).Rows(0)("Approved1_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproved1.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved_1"), "", IIf(ds.Tables(0).Rows(0)("IsApproved_1").ToString = "True", 1, 0))
                Me.ddlApproved1By.Visible = True
                Me.txtApproved1Date.Visible = True
                Me.ddlIsApproved1.Visible = True
                Me.lblApprovedBy1.Visible = True
                Me.lblApprovedBy1.Text = "Approval 1 By " + ds.Tables(0).Rows(0)("Designation_Approval_1")
            Else
                Me.lblApprovedBy1.Text = "Approval 1 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved2_By")) Then
                Me.ddlApproved2By.Items.Clear()
                Me.ddlApproved2By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved2_EMP_Name"), ds.Tables(0).Rows(0)("Approved2_By")))
                Me.txtApproved2Date.Text = Format(ds.Tables(0).Rows(0)("Approved2_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval2.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved_2"), "", IIf(ds.Tables(0).Rows(0)("IsApproved_2").ToString = "True", 1, 0))
                Me.ddlApproved2By.Visible = True
                Me.txtApproved2Date.Visible = True
                Me.ddlIsddlApproval2.Visible = True
                Me.lblApproval2Df.Visible = True
                Me.lblApproval2Df.Text = "Approval 2 By " + ds.Tables(0).Rows(0)("Designation_Approval_2")
            Else
                Me.lblApproval2Df.Text = "Approval 2 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved3_By")) Then
                Me.ddlApproved3By.Items.Clear()
                Me.ddlApproved3By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved3_EMP_Name"), ds.Tables(0).Rows(0)("Approved3_By")))
                Me.txtApproved3Date.Text = Format(ds.Tables(0).Rows(0)("Approved3_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval3.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved_3"), "", IIf(ds.Tables(0).Rows(0)("IsApproved_3").ToString = "True", 1, 0))
                Me.ddlApproved3By.Visible = True
                Me.txtApproved3Date.Visible = True
                Me.ddlIsddlApproval3.Visible = True
                Me.lblApproval3GM.Visible = True
                Me.lblApproval3GM.Text = "Approval 3 By " + ds.Tables(0).Rows(0)("Designation_Approval_3")
            Else
                Me.lblApproval3GM.Text = "Approval 3 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved4_By")) Then
                Me.ddlApproved4By.Items.Clear()
                Me.ddlApproved4By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved4_EMP_Name"), ds.Tables(0).Rows(0)("Approved4_By")))
                Me.txtApproved4Date.Text = Format(ds.Tables(0).Rows(0)("Approved4_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval4.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved_4"), "", IIf(ds.Tables(0).Rows(0)("IsApproved_4").ToString = "True", 1, 0))
                Me.ddlApproved4By.Visible = True
                Me.txtApproved4Date.Visible = True
                Me.ddlIsddlApproval4.Visible = True
                Me.lblApproval4DFOPS.Visible = True
                Me.lblApproval4DFOPS.Text = "Approval 4 By " + ds.Tables(0).Rows(0)("Designation_Approval_4")
            Else
                Me.lblApproval4DFOPS.Text = "Approval 4 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved5_By")) Then
                Me.ddlApproved5By.Items.Clear()
                Me.ddlApproved5By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved5_EMP_Name"), ds.Tables(0).Rows(0)("Approved5_By")))
                Me.txtApproved5Date.Text = Format(ds.Tables(0).Rows(0)("Approved5_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval5.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved_5"), "", IIf(ds.Tables(0).Rows(0)("IsApproved_5").ToString = "True", 1, 0))
                Me.ddlApproved5By.Visible = True
                Me.txtApproved5Date.Visible = True
                Me.ddlIsddlApproval5.Visible = True
                Me.lblApproval5CorpHOD.Visible = True
                Me.lblApproval5CorpHOD.Text = "Approval 5 By " + ds.Tables(0).Rows(0)("Designation_Approval_5")
            Else
                Me.lblApproval5CorpHOD.Text = "Approval 5 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved6_By")) Then
                Me.ddlApproved6By.Items.Clear()
                Me.ddlApproved6By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved6_EMP_Name"), ds.Tables(0).Rows(0)("Approved6_By")))
                Me.txtApproved6Date.Text = Format(ds.Tables(0).Rows(0)("Approved6_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval6.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved_6"), "", IIf(ds.Tables(0).Rows(0)("IsApproved_6").ToString = "True", 1, 0))
                Me.ddlApproved6By.Visible = True
                Me.txtApproved6Date.Visible = True
                Me.ddlIsddlApproval6.Visible = True
                Me.lblApproval6VPOPS.Visible = True
                Me.lblApproval6VPOPS.Text = "Approval 6 By " + ds.Tables(0).Rows(0)("Designation_Approval_6")
            Else
                Me.lblApproval6VPOPS.Text = "Approval 6 By " + AppUtility.GetEmployeeDesignation()
            End If

            If ds.Tables(1).Rows.Count > 0 Then

                Me.gvForwardSummary.Visible = True
                Me.gvForwardSummary.DataSource = ds.Tables(1)
                Me.gvForwardSummary.DataBind()

            End If

            Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable") = CreateSupplierAttachmentDetailTable()

            Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable") = ds.Tables(2)

            Me.LoadSupplierAttachmentDetail(CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable))

            Session(txtTransactionID.Text.Trim + "DistributorDetailTable") = CreateDistributorDetailTable()
            Session(txtTransactionID.Text.Trim + "DistributorDetailTable") = ds.Tables(3)
            LoadDistributorDetail(CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable))

            If UtilityMethods.IsRightAllowed(Session("UserRights"), FormID, "CanEdit") And User.Identity.Name = Me.ddlPreparedBy.SelectedValue And Me.ddlApproved1By.Items.Count = 0 And Request.QueryString("SentTo") = User.Identity.Name Then

                Me.gvAttachmentDetail.ShowFooter = True
                'HA show / Hide File upload control
                If (Not gvAttachmentDetail.FooterRow Is Nothing) Then
                    Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
                    Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
                    fuAttachment.Visible = True
                    txtAttachmentRefNo.Visible = True
                End If
                '-----------------------------
                Me.gvDistributor.ShowFooter = True
            Else
                Me.gvAttachmentDetail.ShowFooter = False
                'HA show / Hide File upload control
                If (Not gvAttachmentDetail.FooterRow Is Nothing) Then
                    Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
                    Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
                    fuAttachment.Visible = False
                    txtAttachmentRefNo.Visible = False
                End If
                '-----------------------------
                Me.gvDistributor.ShowFooter = False
            End If

            For Value As Integer = 0 To ds.Tables(5).Rows.Count - 1

                If ((Convert.ToBoolean(ds.Tables(5).Rows(Value)(4)) = True) AndAlso (Convert.ToString(ds.Tables(5).Rows(Value)(2)) = "Yes")) Then
                    cblBranch.Items(Value).Selected = True
                    Dim BranchName = ds.Tables(5).Rows(Value)(3).ToString
                    values.Add(BranchName.ToString)
                Else
                    cblBranch.Items(Value).Selected = False
                    '' Value = (Value + 1)
                End If
            Next

            txtBranch.Text = String.Join(",", values.ToArray)

            Dim rstCheckinWorkflow = _objData.GetExistsUserInApprovalWorkflowSetup(lbl_Property_ID.Text, AppUtility.GetEmployeeID, ViewState("SUPLID"), User.Identity.Name)

            If (User.Identity.Name = Me.ddlPreparedBy.SelectedValue And rstCheckinWorkflow.ResultSet.Tables(1).Rows(0)("forupdate") = 1 And Request.QueryString("SentTo") = User.Identity.Name) Then

                If Me.IsthislastApproval.Checked = True Then

                    Me.SetControlsEnableStatus(False)
                    Me.SetSignatoriesEnableStatus(False)

                ElseIf Me.IsthislastApproval.Checked = False Then

                    Me.SetControlsEnableStatus(True)
                    Me.SetSignatoriesEnableStatus(True)

                End If
            Else

                Me.SetControlsEnableStatus(False)
                Me.SetSignatoriesEnableStatus(False)

            End If

            If User.Identity.Name = ViewState("PreparedByID").ToString And ds.Tables(0).Rows(0)("IsSupplierApproved").ToString() = "False" And IsthislastApproval.Checked = False And Request.QueryString("SentTo") = User.Identity.Name Then
                txtSupplierName.Enabled = True
            Else
                txtSupplierName.Enabled = False
            End If


            If User.Identity.Name = ViewState("PreparedByID").ToString And ds.Tables(0).Rows(0)("IsSupplierApproved").ToString() = "False" And IsthislastApproval.Checked = False And Request.QueryString("SentTo") = User.Identity.Name Then
                txtNTRNo.Enabled = True
                txtNTRNo1.Enabled = True
                txtNTRNo2.Enabled = True
            Else
                txtNTRNo.Enabled = False
                txtNTRNo1.Enabled = False
                txtNTRNo2.Enabled = False
            End If


            If User.Identity.Name = ViewState("PreparedByID").ToString And ds.Tables(0).Rows(0)("IsSupplierApproved").ToString() = "False" And IsthislastApproval.Checked = False And Request.QueryString("SentTo") = User.Identity.Name Then
                User_IDTextBox.Enabled = True
            Else
                User_IDTextBox.Enabled = False
            End If

            If User.Identity.Name = ViewState("PreparedByID").ToString And ds.Tables(0).Rows(0)("IsSupplierApproved").ToString() = "False" And IsthislastApproval.Checked = False And Request.QueryString("SentTo") = User.Identity.Name Then
                txtCNICNo.Enabled = True
            Else
                txtCNICNo.Enabled = False
            End If

            Me.lblError.Text = ""

        Else

            Me.lblError.Visible = True
            Me.lblError.Text = "The record couldn't be fetched."
            showHideAllButtons(True)
            Exit Sub

        End If

    End Sub

    Private Sub LoadData()
        Try
            lblError.Text = String.Empty
            Dim rst As New Result
            rst = _objData.SelectAllRecord(Convert.ToInt32(ViewState("startRowIndex")), FormID, txtFind.Text.Trim, IIf(SearchFilterSupplierOverGroup.SelectedValue = "", -1, SearchFilterSupplierOverGroup.SelectedValue))
            If rst.IsSuccessful = True Then

                btnFirst.Visible = True
                btnPrevious.Visible = True
                btnNext.Visible = True
                btnLast.Visible = True
                lblCurrentPage.Visible = True
                lbltotalPages.Visible = True
                lblPageText1.Visible = True
                lblPageText2.Visible = True
                ViewState("TotalRows") = rst.ResultSet.Tables(1).Rows(0)(0)
                rst.ResultSet.Tables(1).Rows.Clear()
                ViewState("Page") = rst.ResultSet.Tables(2).Rows(0)(0)
                rst.ResultSet.Tables(2).Rows.Clear()
                If (Convert.ToInt32(ViewState("currentPageNumber")) = 0) Then
                    ViewState("currentPageNumber") = 1
                End If

                setPages()
                GridView1.DataSource = rst.ResultSet.Tables(0)
                GridView1.DataBind()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try
    End Sub

    Protected Function GetMDYDate(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    End Function

    Private Sub PopulateBusinessObject(ByVal SUPPBO As SupplierBusinessObject)

        SUPPBO.TransactionDate = GetMDYDate(Me.txtTransactionDate.Text.Trim)

        If Request.QueryString("OperationMode") = "Add" Then
            SUPPBO.CreatedByID = Me.ddlPreparedBy.SelectedValue
        End If

        If Request.QueryString("OperationMode") = "Edit" Then
            SUPPBO.SupplierID = ViewState("AMRID")
            SUPPBO.TransactionID = Me.txtTransactionID.Text.Trim

            If Me.ddlModifiedBy.Items.Count > 0 Then
                SUPPBO.ModifiedByID = Me.ddlModifiedBy.SelectedValue
            End If

            SUPPBO.ApprovalSequence = ApprovalSequence_1.Text.Trim

            If (txthdnApprovalSequence.Text = "Approval1") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproved1.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproved1.SelectedValue = 2

                ElseIf btnDisApproved.Text = txtApprovals.Text Then

                    ddlIsApproved1.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval2") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval2.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval2.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval2.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval3") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval3.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval3.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval3.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval4") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval4.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval4.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval4.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval5") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval5.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval5.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval5.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval6") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval6.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval6.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval6.SelectedValue = 0
                End If
            End If

            If ddlIsApproved1.SelectedValue <> "" Then
                If ddlIsApproved1.Enabled = True Then
                    SUPPBO.Approved1ByID = Me.ddlApproved1By.SelectedValue
                    SUPPBO.Approved1Date = GetMDYDate(Me.txtApproved1Date.Text)
                    SUPPBO.IsApproved1Approved = IIf(ddlIsApproved1.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproved1.Enabled = False And ddlApproved1By.Enabled = False Then
                    SUPPBO.Approved1ByID = Me.ddlApproved1By.SelectedValue
                    SUPPBO.Approved1Date = GetMDYDate(txtApproved1Date.Text)
                    SUPPBO.IsApproved1Approved = IIf(Me.ddlIsApproved1.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval2.SelectedValue <> "" Then
                If ddlIsddlApproval2.Enabled = True Then
                    SUPPBO.Approved2ByID = Me.ddlApproved2By.SelectedValue
                    SUPPBO.Approved2Date = GetMDYDate(Me.txtApproved2Date.Text)
                    SUPPBO.IsApproved2Approved = IIf(ddlIsddlApproval2.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval2.Enabled = False And ddlApproved2By.Enabled = False Then
                    SUPPBO.Approved2ByID = Me.ddlApproved2By.SelectedValue
                    SUPPBO.Approved2Date = GetMDYDate(txtApproved2Date.Text)
                    SUPPBO.IsApproved2Approved = IIf(Me.ddlIsddlApproval2.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval3.SelectedValue <> "" Then
                If ddlIsddlApproval3.Enabled = True Then
                    SUPPBO.Approved3ByID = Me.ddlApproved3By.SelectedValue
                    SUPPBO.Approved3Date = GetMDYDate(Me.txtApproved3Date.Text)
                    SUPPBO.IsApproved3Approved = IIf(ddlIsddlApproval3.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval3.Enabled = False And ddlApproved3By.Enabled = False Then
                    SUPPBO.Approved3ByID = Me.ddlApproved3By.SelectedValue
                    SUPPBO.Approved3Date = GetMDYDate(txtApproved3Date.Text)
                    SUPPBO.IsApproved3Approved = IIf(Me.ddlIsddlApproval3.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval4.SelectedValue <> "" Then
                If ddlIsddlApproval4.Enabled = True Then
                    SUPPBO.Approved4ByID = Me.ddlApproved4By.SelectedValue
                    SUPPBO.Approved4Date = GetMDYDate(Me.txtApproved4Date.Text)
                    SUPPBO.IsApproved4Approved = IIf(ddlIsddlApproval4.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval4.Enabled = False And ddlApproved4By.Enabled = False Then
                    SUPPBO.Approved4ByID = Me.ddlApproved4By.SelectedValue
                    SUPPBO.Approved4Date = GetMDYDate(txtApproved4Date.Text)
                    SUPPBO.IsApproved4Approved = IIf(Me.ddlIsddlApproval4.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval5.SelectedValue <> "" Then
                If ddlIsddlApproval5.Enabled = True Then
                    SUPPBO.Approved5ByID = Me.ddlApproved5By.SelectedValue
                    SUPPBO.Approved5Date = GetMDYDate(Me.txtApproved5Date.Text)
                    SUPPBO.IsApproved5Approved = IIf(ddlIsddlApproval5.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval5.Enabled = False And ddlApproved5By.Enabled = False Then
                    SUPPBO.Approved5ByID = Me.ddlApproved5By.SelectedValue
                    SUPPBO.Approved5Date = GetMDYDate(txtApproved5Date.Text)
                    SUPPBO.IsApproved5Approved = IIf(Me.ddlIsddlApproval5.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval6.SelectedValue <> "" Then
                If ddlIsddlApproval6.Enabled = True Then
                    SUPPBO.Approved6ByID = Me.ddlApproved6By.SelectedValue
                    SUPPBO.Approved6Date = GetMDYDate(Me.txtApproved6Date.Text)
                    SUPPBO.IsApproved6Approved = IIf(ddlIsddlApproval6.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval6.Enabled = False And ddlApproved6By.Enabled = False Then
                    SUPPBO.Approved6ByID = Me.ddlApproved6By.SelectedValue
                    SUPPBO.Approved6Date = GetMDYDate(txtApproved6Date.Text)
                    SUPPBO.IsApproved6Approved = IIf(Me.ddlIsddlApproval6.SelectedValue = 1, 1, 0)
                End If
            End If

        End If
    End Sub

    Function SendEmailToAllApproval(ByVal ToEmail As String, TransactionID As String, ByVal ActionText As String, ByVal SupplierName As String, ByVal subject As String, ByVal txtProperty As String, ByVal RoutedName As String, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim MailBody(16) As String
            MailBody(0) = ActionText
            MailBody(1) = "Transaction No."
            MailBody(2) = TransactionID

            MailBody(3) = "Supplier Name"
            MailBody(4) = SupplierName

            MailBody(5) = "Corporate Office/Property: "
            MailBody(6) = txtProperty

            MailBody(7) = "Routed to: "
            MailBody(8) = RoutedName

            MailBody(9) = "Comment: "
            MailBody(10) = Me.txtSendingReason.Text

            MailBody(11) = "Send By: "
            MailBody(12) = User.Identity.Name
            MailBody(13) = "Pending Action: "
            MailBody(14) = PendingActionEmail

            MailBody(15) = "Please click following link to view details of your Supplier Request:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            MailBody(16) = CompanyName

            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 13, CcEmail)

            Return 1

        Catch ex As Exception
            Return 0
        End Try
    End Function

    Private Sub sendMail(ByVal TransactionID As String, ByVal Supplier_Name As String, ByVal txtProperty As String, ByVal Request_Type As String, ByVal ApprovalAction As String, ByVal LastApproval As Boolean)
        Try

            Dim Prefix As String = TransactionID.Substring(0, 3)

            If (Prefix = "PSL") Then
                CompanyName = "Pakistan Services Limited"
            Else
                CompanyName = "Hashwani Hotels Limited"
            End If

            Dim IsSuccessfull As Integer
            Dim RoutedName As String

            Dim EmailAddress, CcEmail, Subject As String
            CcEmail = ""

            Dim PR_Type As String = TransactionID.Substring(3, 2)

            Dim RequestId As Integer
            If String.IsNullOrWhiteSpace(txtSupplierRequestMasterID.Text) Then
                RequestId = 0
            Else
                RequestId = Convert.ToInt32(txtSupplierRequestMasterID.Text)
            End If

            Dim rst As Result = _objData.GetEmailtable(Me.txtSendTo.Text, Prepare_By_Employee_ID.Text, RequestId, lbl_Property_ID.Text, txtTransactionID.Text.Trim)

            If rst.ResultSet.Tables(0).Rows.Count = 0 Then

                Me.lblError.Visible = True
                Me.lblError.Text = "Email Address is not exist."
                showHideAllButtons(True)
                Exit Sub

            ElseIf (LastApproval = False) Then

                EmailAddress = rst.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto

            Else

                If rst.ResultSet.Tables(1).Rows.Count = 0 Then
                    Me.lblError.Visible = True
                    Me.lblError.Text = "Email Address is not exist."
                    showHideAllButtons(True)
                    Exit Sub
                End If

                EmailAddress = rst.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto
                CcEmail = rst.ResultSet.Tables(1).Rows(0)(0).ToString()

            End If

            TransactionID = TransactionID

            Subject = Prefix & "-P2P-" & TransactionID

            Me.lblError.Text = ""

            IsSuccessfull = SendEmailToAllApproval(EmailAddress, TransactionID, ApprovalAction, Supplier_Name, Subject, txtProperty, RoutedName, CcEmail)

            If IsSuccessfull = 1 Then
                _objData.InsertEmailLogs(FormID, TransactionID, AppUtility.GetEmployeeID, EmailAddress, "E", "E")
            End If

        Catch ex As Exception

            Me.lblError.Text = "SMTP problem , email is not sent!"
            showHideAllButtons(True)
        End Try

    End Sub

    Public Function CreateSupplierAttachmentDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("Supplier_Attachment_Id")
        dt.Columns.Add("Supplier_Id")
        dt.Columns.Add("Supplier_Attachment_Type_Id")
        dt.Columns.Add("Supplier_Attachment_Type_Name")
        dt.Columns.Add("Attachment")
        dt.Columns.Add("Attachment_Ref_No")

        Return dt

    End Function

    Private Sub SetSignatoriesEnableStatus(ByVal status As Boolean)

        Me.ddlPreparedBy.Enabled = status
        Me.txtPreparedDate.ReadOnly = True

        Me.ddlModifiedBy.Enabled = status
        Me.txtModifiedDate.ReadOnly = True

        Me.ddlStatusChangedBy.Enabled = status
        Me.txtStatusChangedDate.ReadOnly = True

        Me.ddlApproved1By.Enabled = status
        Me.txtApproved1Date.ReadOnly = True
        Me.ddlIsApproved1.Enabled = status

        Me.ddlApproved2By.Enabled = status
        Me.txtApproved2Date.ReadOnly = True
        Me.ddlIsddlApproval2.Enabled = status

        Me.ddlApproved3By.Enabled = status
        Me.txtApproved3Date.ReadOnly = True
        Me.ddlIsddlApproval3.Enabled = status

        Me.ddlApproved4By.Enabled = status
        Me.txtApproved4Date.ReadOnly = True
        Me.ddlIsddlApproval4.Enabled = status

        Me.ddlApproved5By.Enabled = status
        Me.txtApproved5Date.ReadOnly = True
        Me.ddlIsddlApproval5.Enabled = status

        Me.ddlApproved6By.Enabled = status
        Me.txtApproved6Date.ReadOnly = True
        Me.ddlIsddlApproval6.Enabled = status

    End Sub
    Private Sub SetControlsEnableStatus(ByVal Status As Boolean)

        Me.txtSupplierID.Enabled = Status
        Me.txtBranch.Enabled = Status
        Me.txtSupplierRequestMasterID.Enabled = Status
        Me.txtSupplierName.Enabled = Status
        Me.txtContactPerson1.Enabled = Status
        Me.txtContactPerson2.Enabled = Status
        Me.txtDesignation.Enabled = Status
        Me.txtCNICNo.Enabled = Status
        Me.txtAddress1.Enabled = Status
        Me.txtAddress2.Enabled = Status
        Me.txtAddress3.Enabled = Status
        Me.ddlCity.Enabled = Status
        Me.txtPhoneNo.Enabled = Status
        Me.txtPhoneNo1.Enabled = Status
        Me.txtPhoneNo2.Enabled = Status
        Me.txtFaxNo.Enabled = Status
        Me.txtMobileNo.Enabled = Status
        Me.txtMobileNo1.Enabled = Status
        Me.txtMobileNo2.Enabled = Status
        Me.txtEmail.Enabled = Status
        Me.txtPostalCode.Enabled = Status
        Me.txtURL.Enabled = Status
        Me.txtNTRNo.Enabled = Status
        Me.txtNTRNo1.Enabled = Status
        Me.txtNTRNo2.Enabled = Status
        Me.txtSalesTaxNo.Enabled = Status
        Me.DropDownListBusinessNature.Enabled = Status

        Me.DropDownListSupplierOverGroup.Enabled = Status

        Me.ddlNTNStatus.Enabled = Status
        Me.ddlSTNStatus.Enabled = Status

        Me.ddlSupplierType.Enabled = Status
        Me.txtTECertificateNo.Enabled = Status
        Me.txtTEExpiryDate.Enabled = Status
        Me.chkTaxExempt.Enabled = Status
        Me.ddlVendorCategoryID.Enabled = Status
        Me.ddlVendorTypeID.Enabled = Status
        Me.ddlResgistrationStatusID.Enabled = Status
        Me.ValidityDate.Enabled = Status
        Me.User_IDTextBox.Enabled = Status
        Me.CredittermList.Enabled = Status
        Me.txtPassword.Enabled = Status
        Me.txtConfirmPassword.Enabled = Status
        Me.btnSave.Visible = Status
        Me.btnReset.Visible = Status
        Me.txtJaggaerCode.Enabled = Status
        Me.ddlCountry.Enabled = Status
        Me.ddlState.Enabled = Status
        Me.txtSecondaryEmail.Enabled = Status
        Me.txtCountryCode.Enabled = Status
        Me.imgTEExpiryDate.Visible = Status
        Me.ValidityDateImage.Visible = Status
        Me.ddlBank.Enabled = Status
        Me.txtBranch_Name.Enabled = Status
        Me.txtBranchCode.Enabled = Status
        Me.txtBranchAddress.Enabled = Status
        Me.txtBranchNo.Enabled = Status
        Me.lblAddDistributor.Visible = Status
        Me.txtDistributorSearch.Visible = Status
        Me.btnSearchDistributor.Visible = Status
        Me.txtAccountNumber.Enabled = Status
        Me.txtIBAN.Enabled = Status
        Me.ddlBranchCity.Enabled = Status
        Me.gvAttachmentDetail.ShowFooter = Status
        'HA show / Hide File upload control
        If (Not gvAttachmentDetail.FooterRow Is Nothing) Then
            Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
            Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
            fuAttachment.Visible = Status
            txtAttachmentRefNo.Visible = Status
        End If
        '-----------------------------

    End Sub

    Public Sub LoadSupplierAttachmentDetail(ByVal dtSupplierAttachment As DataTable)

        Me.gvAttachmentDetail.Visible = True

        If dtSupplierAttachment.Rows.Count = 0 Then

            DetailSerialCount = dtSupplierAttachment.Rows.Count
            dtSupplierAttachment.Rows.Add(dtSupplierAttachment.NewRow()) '; // add empty row
            Me.gvAttachmentDetail.DataSource = dtSupplierAttachment
            Me.gvAttachmentDetail.DataBind()
            Me.gvAttachmentDetail.Rows(0).Visible = False
            Me.gvAttachmentDetail.Rows(0).Controls.Clear()
            Me.gvAttachmentDetail.Rows(0).Cells.Clear()

        Else
            Me.gvAttachmentDetail.DataSource = dtSupplierAttachment
            Me.gvAttachmentDetail.DataBind()

        End If

        ViewState("SupplierAttachmentId") = dtSupplierAttachment.Rows(dtSupplierAttachment.Rows.Count - 1)("Supplier_Attachment_Id")

        If ViewState("SupplierAttachmentId").ToString() = "" Then
            ViewState("SupplierAttachmentId") = 0
        End If

    End Sub

    Public Function fillddlSupplierAttachmentTypes() As DataTable

        Return CType(Session("SupplierAttachmentTypeTable"), DataTable)

    End Function

    Private Sub LoadStartupData()

        Dim rst As New Result
        rst = _objData.GetStartupData(User.Identity.Name)

        ddlResgistrationStatusID.DataSource = rst.ResultSet.Tables(0)
        ddlResgistrationStatusID.DataTextField = "Registration_Status_Name"
        ddlResgistrationStatusID.DataValueField = "Registration_Status_ID"
        ddlResgistrationStatusID.DataBind()
        ddlResgistrationStatusID.Items.Insert(0, New ListItem("-- Select --", "-1"))

        ddlVendorCategoryID.DataSource = rst.ResultSet.Tables(1)
        ddlVendorCategoryID.DataTextField = "Vendor_Category_Name"
        ddlVendorCategoryID.DataValueField = "Vendor_Category_ID"
        ddlVendorCategoryID.DataBind()
        ddlVendorCategoryID.Items.Insert(0, New ListItem("-- Select --", "-1"))

        ddlVendorTypeID.DataSource = rst.ResultSet.Tables(2)
        ddlVendorTypeID.DataTextField = "Vendor_Type_Name"
        ddlVendorTypeID.DataValueField = "Vendor_Type_ID"
        ddlVendorTypeID.DataBind()
        ddlVendorTypeID.Items.Insert(0, New ListItem("-- Select --", "-1"))

        Session("Provinces") = rst.ResultSet.Tables(3)

        imgImage.ImageUrl() = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & "default.png"

        HttpContext.Current.Session("Distrubutors") = rst.ResultSet.Tables(4)

        Session("SupplierAttachmentTypeTable") = rst.ResultSet.Tables(5)

        ddlBank.DataSource = rst.ResultSet.Tables(6)
        ddlBank.DataTextField = "Bank_Name"
        ddlBank.DataValueField = "Bank_Id"
        ddlBank.DataBind()
        ddlBank.Items.Insert(0, New ListItem("-- Select --", "-1"))

        ddlCountry.DataSource = rst.ResultSet.Tables(7)
        ddlCountry.DataTextField = "Country_Name"
        ddlCountry.DataValueField = "Country_ID"
        ddlCountry.DataBind()
        ddlCountry.Items.Insert(0, New ListItem("-- Select --", "-1"))

        ddlCountry.SelectedValue = "1"

        filldllCreditterm()
        filldllBusinessNature()

        DropDownListSupplierOverGroup.DataSource = rst.ResultSet.Tables(9)
        DropDownListSupplierOverGroup.DataTextField = "Category_Name"
        DropDownListSupplierOverGroup.DataValueField = "Category_ID"
        DropDownListSupplierOverGroup.DataBind()
        DropDownListSupplierOverGroup.Items.Insert(0, New ListItem("-- Select --", "-1"))

        ddlNTNStatus.DataSource = rst.ResultSet.Tables(10)
        ddlNTNStatus.DataTextField = "Financial_Status_Name"
        ddlNTNStatus.DataValueField = "Financial_Status_ID"
        ddlNTNStatus.DataBind()
        ddlNTNStatus.Items.Insert(0, New ListItem("-- Select --", "-1"))

        ddlSTNStatus.DataSource = rst.ResultSet.Tables(11)
        ddlSTNStatus.DataTextField = "Financial_Status_Name"
        ddlSTNStatus.DataValueField = "Financial_Status_ID"
        ddlSTNStatus.DataBind()
        ddlSTNStatus.Items.Insert(0, New ListItem("-- Select --", "-1"))


        cblBranch.DataSource = rst.ResultSet.Tables(12)
        cblBranch.DataValueField = "Branch_ID"
        cblBranch.DataTextField = "Branch_Name"
        cblBranch.DataBind()


        SearchFilterSupplierOverGroup.DataSource = rst.ResultSet.Tables(9)
        SearchFilterSupplierOverGroup.DataTextField = "Category_Name"
        SearchFilterSupplierOverGroup.DataValueField = "Category_ID"
        SearchFilterSupplierOverGroup.DataBind()
        SearchFilterSupplierOverGroup.Items.Insert(0, New ListItem("-- All --", "-1"))


        fillddlStates()

        fillddlCity()

        fillddlBranchCity()

        fillddlCompany(0, "")
        Dim rstCompany As New Result
        rstCompany = _objData.SelectCompanyRecord(0, "")

        Dim values As List(Of String) = New List(Of String)()

        For Value As Integer = 0 To 0

            values.Add(rstCompany.ResultSet.Tables(0).Rows(Value).Item(1))
            cblCustomerList.Items(Value).Selected = True

        Next

        Dim str As String = String.Join(",", values.ToArray())
        txtCompany.Text = str

        lbl_Property_ID.Text = rst.ResultSet.Tables(8).Rows(0)(0)
        lbl_Property_Name.Text = rst.ResultSet.Tables(8).Rows(0)(1)

        If Request.QueryString("OperationMode") = "Edit" Then

            FillDistributorsDetails(CType(Request.QueryString("SUPPID"), Integer))

        End If

    End Sub

    Private Function UploadPictureInsert() As Boolean
        If FpEmployeePic.HasFile Then
            If FpEmployeePic.PostedFile.ContentLength <= 2000000000 Then

                Dim filename As String

                filename = User_IDTextBox.Text.Trim + Path.GetExtension(FpEmployeePic.PostedFile.FileName)
                _objData.SupplierLogo = filename
                Dim SaveLocation As String = Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & filename)
                FpEmployeePic.PostedFile.SaveAs(SaveLocation)
                'imgImage.ImageUrl() = SaveLocation
                Return True
            Else
                lblError.Text = "Supplier logo image size exceeds the limit of 2MB!"
                showHideAllButtons(True)
                Return False
            End If
        End If
        Return True
    End Function
    Private Function UploadPictureUpdate(OldImagePath As String) As Boolean


        If FpEmployeePic.HasFile Then
            If FpEmployeePic.PostedFile.ContentLength <= 2000000000 Then
                Dim filename As String
                filename = User_IDTextBox.Text.Trim + Path.GetExtension(FpEmployeePic.PostedFile.FileName)
                Dim savelocation As String = Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString())
                savelocation = savelocation & filename
                If (File.Exists(Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & filename)) And filename <> "default.png") Then
                    File.Delete(Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & (filename)))
                    _objData.SupplierLogo = filename
                    'Dim SaveLocation As String = Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString()) & filename
                    FpEmployeePic.PostedFile.SaveAs(savelocation)
                    Return True
                ElseIf (Not File.Exists(Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & FpEmployeePic.PostedFile.FileName)) And filename <> "default.png") Then

                    _objData.SupplierLogo = filename
                    'Dim SaveLocation As String = Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString()) & filename
                    FpEmployeePic.PostedFile.SaveAs(savelocation)
                    Return True

                ElseIf (filename = "default.png") Then
                    lblError.Visible = True
                    lblError.Text = "Default name is reserved for system use kindly rename the filename and try again."
                    showHideAllButtons(True)
                    Return False
                End If

            Else
                lblError.Text = "Supplier logo image size exceeds the limit of 2MB!"
                showHideAllButtons(True)
            End If
        Else
            Dim parts As String() = OldImagePath.Split(New Char() {"/"c})
            _objData.SupplierLogo = parts.LastOrDefault()
            Return True
        End If
        Return False
    End Function
    Private Sub fillddlCity()
        Try
            ddlCity.DataSource = _objData.SelectCityRecord()
            ddlCity.DataTextField = "City_Name"
            ddlCity.DataValueField = "City_ID"
            ddlCity.DataBind()
            ddlCity.Items.Insert(0, New ListItem("-- Select --", "-1"))
        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try
    End Sub

    Private Sub fillddlBranchCity()
        Try
            ddlBranchCity.DataSource = _objData.SelectBranchCityRecord()
            ddlBranchCity.DataTextField = "City_Name"
            ddlBranchCity.DataValueField = "City_ID"
            ddlBranchCity.DataBind()
            ddlBranchCity.Items.Insert(0, New ListItem("-- Select --", "-1"))
        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try
    End Sub

    Private Sub fillddlStates()
        Try
            ddlState.DataSource = _objData.SelectStatesRecord()
            ddlState.DataTextField = "State_Name"
            ddlState.DataValueField = "State_Id"
            ddlState.DataBind()
            ddlState.Items.Insert(0, New ListItem("-- Select --", "-1"))

        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try
    End Sub
    Public Sub fillddlCompany(Mode As Integer, Users As String)
        Try

            Dim rst As New Result
            rst = _objData.SelectCompanyRecord(Mode, Users)

            cblCustomerList.DataSource = rst.ResultSet.Tables(0)
            cblCustomerList.DataTextField = "CompanyName"
            cblCustomerList.DataValueField = "CompanyID"
            cblCustomerList.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try
    End Sub
    Public Sub filldllCreditterm()
        Try

            Dim rst As New Result
            rst = _objData.SelectCreditTermRecord()

            CredittermList.DataSource = rst.ResultSet.Tables(0)
            CredittermList.DataTextField = "CreditDays"
            CredittermList.DataValueField = "CreditTermID"
            CredittermList.DataBind()
            CredittermList.Items.Insert(0, New ListItem("-- Select --", "-1"))
        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try
    End Sub
    Public Sub filldllBusinessNature()
        Try

            Dim rst As New Result
            rst = _objData.GetSelectBusinessnatureSetup()

            DropDownListBusinessNature.DataSource = rst.ResultSet.Tables(0)
            DropDownListBusinessNature.DataTextField = "Business_Nature_Name"
            DropDownListBusinessNature.DataValueField = "Business_Nature_ID"
            DropDownListBusinessNature.DataBind()
            DropDownListBusinessNature.Items.Insert(0, New ListItem("-- Select --", "-1"))

            SearchFilterSupplierGroup.DataSource = rst.ResultSet.Tables(0)
            SearchFilterSupplierGroup.DataTextField = "Business_Nature_Name"
            SearchFilterSupplierGroup.DataValueField = "Business_Nature_ID"
            SearchFilterSupplierGroup.DataBind()
            SearchFilterSupplierGroup.Items.Insert(0, New ListItem("-- All --", "-1"))

        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try
    End Sub
    Public Function GetDate(ByVal strDate As String) As String
        If Not strDate = "" Then
            Dim d1 As String() = strDate.Split("/")
            Dim realDate As String
            realDate = d1(1) & "/" & d1(0) & "/" & d1(2)
            Return realDate
        End If
    End Function
    Public Function fillddlProvince() As DataTable
        Dim dt = CType(Session("Provinces"), DataTable)
        Return dt
    End Function
    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)
        Select Case (e.CommandName)
            Case "First"
                ViewState("currentPageNumber") = 1
                ViewState("startRowIndex") = 0
            Case "Previous"
                ViewState("currentPageNumber") = (Int32.Parse(lblCurrentPage.Text) - 1)
                ViewState("startRowIndex") = (Convert.ToInt32(ViewState("startRowIndex")) - Convert.ToInt32(ViewState("Page")))
            Case "Next"
                ViewState("currentPageNumber") = (Int32.Parse(lblCurrentPage.Text) + 1)
                ViewState("startRowIndex") = (Convert.ToInt32(ViewState("startRowIndex")) + Convert.ToInt32(ViewState("Page")))
            Case "Last"
                ViewState("startRowIndex") = (Convert.ToInt32(ViewState("Page")) _
                            * (Int32.Parse(lbltotalPages.Text) - 1))
                ViewState("currentPageNumber") = lbltotalPages.Text
        End Select

        LoadData()
    End Sub
    Private Function CalculateTotalPages(ByVal totalrows As Double) As Integer
        Return Convert.ToInt32(Math.Ceiling((totalrows / Convert.ToInt32(ViewState("Page")))))
    End Function
    Private Sub setPages()
        lbltotalPages.Text = ""
        lblCurrentPage.Text = ""
        Try
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState("TotalRows"))).ToString
            lblCurrentPage.Text = IIf(ViewState("currentPageNumber") = Nothing, "0", ViewState("currentPageNumber").ToString())

            If ((Int32.Parse(lblCurrentPage.Text) = 0) _
                        Or (Int32.Parse(lbltotalPages.Text) = 0)) Then
                Me.btnPrevious.Enabled = False
                Me.btnFirst.Enabled = False
                Me.btnNext.Enabled = False
                Me.btnLast.Enabled = False
            Else
                If (Convert.ToInt32(ViewState("currentPageNumber")) = 1) Then
                    Me.btnPrevious.Enabled = False
                    Me.btnFirst.Enabled = False
                    If (Integer.Parse(lbltotalPages.Text) > 0) Then
                        Me.btnNext.Enabled = True
                        Me.btnLast.Enabled = True
                    Else
                        Me.btnNext.Enabled = False
                        Me.btnLast.Enabled = False
                    End If

                Else
                    btnPrevious.Enabled = True
                    btnFirst.Enabled = True
                End If

                If (Convert.ToInt32(ViewState("currentPageNumber")) = Integer.Parse(lbltotalPages.Text)) Then
                    btnNext.Enabled = False
                    btnLast.Enabled = False
                Else
                    btnNext.Enabled = True
                    btnLast.Enabled = True
                End If

            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try

    End Sub
    Private Sub ClearFields()
        Me.txtSupplierID.Text = ""
        Me.txtSupplierRequestMasterID.Text = ""
        Me.User_IDTextBox.Text = ""
        Me.txtSupplierName.Text = ""
        Me.ddlCity.SelectedIndex = 0
        Me.txtContactPerson1.Text = ""
        Me.txtContactPerson2.Text = ""
        Me.txtDesignation.Text = ""
        Me.txtAddress1.Text = ""
        Me.txtAddress2.Text = ""
        Me.txtAddress3.Text = ""
        Me.txtPhoneNo.Text = ""
        Me.txtMobileNo.Text = ""
        Me.txtFaxNo.Text = ""
        Me.txtURL.Text = ""
        Me.txtEmail.Text = ""
        Me.txtSalesTaxNo.Text = ""
        Me.txtNTRNo.Text = ""
        Me.txtEmail.Text = ""
        Me.ddlSupplierType.SelectedIndex = 2
        Me.txtCNICNo.Text = ""
        Me.chkTaxExempt.Checked = False
        Me.txtTECertificateNo.Text = ""
        Me.txtTEExpiryDate.Text = ""
        Me.txtPostalCode.Text = ""
        Me.txtFind.Text = String.Empty
        Me.lblError.Text = ""
        Me.chkIsActive.Checked = True
        Me.ddlVendorTypeID.SelectedIndex = 0
        fillddlCompany(0, "")
        filldllBusinessNature()
        filldllCreditterm()
        ValidityDate.Text = ""
        imgImage.ImageUrl() = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & "default.png"
        'Me.FillgvDetails()
        Me.cpeSupplierDetails.Collapsed = True
        Me.cpeSupplierDetails.ClientState = "true"
        GridView1.DataSource = Nothing
        GridView1.DataBind()

        Session(txtTransactionID.Text.Trim + "DistributorDetailTable") = CreateDistributorDetailTable()
        LoadDistributorDetail(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"))

        btnSave.Text = "Save"
    End Sub

    Public Function CreateSupplierDetailTable() As DataTable
        Dim dt As DataTable = New DataTable()
        dt.Columns.Add("Supplier_Details_ID")
        dt.Columns.Add("Supplier_ID")
        dt.Columns.Add("Address")
        dt.Columns.Add("Phone")
        dt.Columns.Add("City")
        dt.Columns.Add("Province_ID")
        dt.Columns.Add("Province_Name")
        dt.Columns.Add("FED_Percentage")
        dt.Columns.Add("Sales_Tax_No")
        dt.Columns.Add("Created_By_ID")
        dt.Columns.Add("Created_Date")
        dt.Columns.Add("Modified_By_ID")
        dt.Columns.Add("Modified_Date")
        dt.Columns.Add("Is_Active")
        Return dt
    End Function
    Public Function CreateDistributorDetailTable() As DataTable
        Dim dt As DataTable = New DataTable()
        dt.Columns.Add("Distributor_ID")
        dt.Columns.Add("Distributor_Name")
        dt.Columns.Add("Phone")
        dt.Columns.Add("Contact_Person")
        dt.Columns.Add("Address")
        dt.Columns.Add("Is_Active")
        Return dt
    End Function
    Public Sub FillgvDetails(Optional SupplierID As Long = 0)
        If SupplierID = 0 Then
            Session(txtTransactionID.Text.Trim + "SupplierDetailTable") = CreateSupplierDetailTable()
            LoadSupplierDetail(CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable))

        Else
            Dim rst As Result = _objData.GetSupplierDetail(SupplierID)
            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                    Session(txtTransactionID.Text.Trim + "SupplierDetailTable") = CreateSupplierDetailTable()
                    LoadSupplierDetail(CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable))
                Else
                    Me.gvSupplier.Visible = True
                    Session(txtTransactionID.Text.Trim + "SupplierDetailTable") = rst.ResultSet.Tables(0)
                    Me.gvSupplier.DataSource = CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable)
                    Me.gvSupplier.DataBind()
                End If
            Else
                lblError.Text = rst.Message
                showHideAllButtons(True)
            End If
        End If
    End Sub

    Public Sub FillDistributorsDetails(Optional Supplier_ID As Long = 0)
        If Supplier_ID = 0 Then
            Session(txtTransactionID.Text.Trim + "DistributorDetailTable") = CreateDistributorDetailTable()
            LoadDistributorDetail(CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable))

        Else
            Dim rst As Result = _objData.GetDistributorDetail(Supplier_ID)
            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                    Session(txtTransactionID.Text.Trim + "DistributorDetailTable") = CreateDistributorDetailTable()
                    LoadDistributorDetail(CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable))
                Else
                    Me.gvSupplier.Visible = True
                    Session(txtTransactionID.Text.Trim + "DistributorDetailTable") = rst.ResultSet.Tables(0)
                    Me.gvDistributor.DataSource = CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable)
                    Me.gvDistributor.DataBind()
                End If
                HttpContext.Current.Session("Distrubutors") = rst.ResultSet.Tables(1)
                ViewState("DISTRIB") = rst.ResultSet.Tables(2).Rows(0)(0)
            Else
                lblError.Text = rst.Message
                showHideAllButtons(True)
            End If
        End If
    End Sub

    Public Sub LoadDistributorDetail(ByVal dtDistributorDetail As DataTable)

        Me.gvDistributor.Visible = True
        If dtDistributorDetail.Rows.Count = 0 Then
            dtDistributorDetail.Rows.Add(dtDistributorDetail.NewRow())
            Me.gvDistributor.DataSource = dtDistributorDetail
            Me.gvDistributor.DataBind()
            Me.gvDistributor.Rows(0).Visible = False
            Me.gvDistributor.Rows(0).Controls.Clear()
            Me.gvDistributor.Rows(0).Cells.Clear()
        Else
            Me.gvDistributor.DataSource = dtDistributorDetail
            Me.gvDistributor.DataBind()
        End If

        ViewState("DistributorDetailID") = dtDistributorDetail.Rows(dtDistributorDetail.Rows.Count - 1)("Distributor_ID")
        If String.IsNullOrEmpty(ViewState("DistributorDetailID").ToString()) Then
            ViewState("DistributorDetailID") = 0
        End If

    End Sub

    Public Sub LoadSupplierDetail(ByVal dtLoadCatalogItemDetail As DataTable)
        Me.gvSupplier.Visible = True
        If dtLoadCatalogItemDetail.Rows.Count = 0 Then
            dtLoadCatalogItemDetail.Rows.Add(dtLoadCatalogItemDetail.NewRow())
            Me.gvSupplier.DataSource = dtLoadCatalogItemDetail
            Me.gvSupplier.DataBind()
            Me.gvSupplier.Rows(0).Visible = False
            Me.gvSupplier.Rows(0).Controls.Clear()
            Me.gvSupplier.Rows(0).Cells.Clear()
        Else
            Me.gvSupplier.DataSource = dtLoadCatalogItemDetail
            Me.gvSupplier.DataBind()
        End If

        ViewState("SupplierDetailID") = dtLoadCatalogItemDetail.Rows(dtLoadCatalogItemDetail.Rows.Count - 1)("Supplier_Details_ID")
        If String.IsNullOrEmpty(ViewState("SupplierDetailID").ToString()) Then
            ViewState("SupplierDetailID") = 0
        End If
    End Sub

#End Region

#Region "Events"
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            _objData = New SupplierBusinessObject

            If Not Page.IsPostBack Then

                Session("UserName") = User.Identity.Name
                ViewState("str") = ""

                If Session("SecurityUserRights") Is Nothing Then
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.GeneralLedger)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("SecurityUserRights") = rst.ResultSet.Tables(0)
                            Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                        Else
                            Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page.')</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If
                    End If
                End If

                If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanView") = True Then

                    If Request.QueryString("OperationMode") = "Add" Then

                        If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanPrepare") = True Then

                            txtVersion.Visible = False
                            lblVersion.Visible = False

                            Me.ddlPreparedBy.Items.Clear()
                            Me.ddlPreparedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
                            Me.txtPreparedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
                            Me.ddlPreparedBy.Enabled = True
                            Me.txtTransactionDate.Text = Format(DateTime.Now, "dd/MM/yyyy")

                            Me.btnSave.Enabled = True
                            Me.btnSaveasDraft.Enabled = True
                            Me.btnReset.Enabled = True

                            Me.SetControlsEnableStatus(True)
                            Me.SetSignatoriesEnableStatus(True)

                            LoadStartupData()

                            ViewState("startRowIndex") = 0
                            ViewState("currentPageNumber") = 0
                            ViewState("DISTRIB") = String.Empty

                            Dim rnd As New Random()
                            Me.txtTransactionID.Text = "newSP" + rnd.Next(1000, 99999999).ToString()

                            Session(txtTransactionID.Text.Trim + "SupplierDetailTable") = CreateSupplierDetailTable()
                            Me.LoadSupplierDetail(CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable))

                            Session(txtTransactionID.Text.Trim + "DistributorDetailTable") = CreateDistributorDetailTable()
                            Me.LoadDistributorDetail(CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable))

                            Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable") = CreateSupplierAttachmentDetailTable()
                            Me.LoadSupplierAttachmentDetail(CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable))

                        Else
                            Me.btnSave.Enabled = False
                            Me.btnSaveasDraft.Enabled = False
                            Me.btnReset.Enabled = False

                            Me.SetControlsEnableStatus(False)
                            Me.SetSignatoriesEnableStatus(False)
                        End If

                    End If

                    If Request.QueryString("OperationMode") = "Edit" And User.Identity.Name = Request.QueryString("SentTo") And Request.QueryString("PreparedBy") <> User.Identity.Name Then

                        Dim rst As New Result
                        Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri.ToString()   ''Request.Url.ToString()

                        txtTransactionID.Visible = True
                        lblTransaction_Id.Visible = True

                        gvAttachmentDetail.Columns(1).Visible = False
                        gvAttachmentDetail.Columns(2).Visible = False

                        LoadStartupData()

                        Dim rstSupplierLoadData As New Result
                        rstSupplierLoadData = _objData.LoadSupplierData(CType(Request.QueryString("SUPPID"), Integer))

                        If rstSupplierLoadData.IsSuccessful Then

                            LoadSupplierData(rstSupplierLoadData.ResultSet)

                            If Not ViewState("isForwardOnly") = 1 Then
                                LoadSignatories()
                            End If

                            If Request.QueryString("SentTo") <> ddlPreparedBy.SelectedValue Then
                                gvAttachmentDetail.Columns(0).Visible = False
                                gvDistributor.Columns(0).Visible = False
                                gvAttachmentDetail.ShowFooter = False
                                'HA show / Hide File upload control
                                If (Not gvAttachmentDetail.FooterRow Is Nothing) Then
                                    Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
                                    Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
                                    fuAttachment.Visible = False
                                    txtAttachmentRefNo.Visible = False
                                End If
                                '-----------------------------
                                gvDistributor.ShowFooter = False
                            End If

                            If Request.QueryString("SentTo") <> User.Identity.Name Then

                                btnSave.Visible = False
                                btnSaveasDraft.Visible = False

                            End If

                            Dim rstCheckinWorkflow = _objData.GetExistsUserInApprovalWorkflowSetup(lbl_Property_ID.Text, AppUtility.GetEmployeeID, ViewState("SUPLID"), User.Identity.Name)

                            If User.Identity.Name = ViewState("PreparedByID").ToString And IsthislastApproval.Checked = False And rstCheckinWorkflow.ResultSet.Tables(1).Rows(0)("forupdate") = 1 And Request.QueryString("SentTo") = User.Identity.Name Then

                                btnSave.Visible = True
                                btnSaveasDraft.Visible = True
                                btnApproved.Visible = False
                                btnDisApproved.Visible = False
                                btnSentBack.Visible = False
                                lblComment.Visible = True
                                lblCommentValidatorSign.Visible = True
                                txtSendingReason.Visible = True

                            ElseIf User.Identity.Name = ViewState("PreparedByID").ToString And IsthislastApproval.Checked = True And Request.QueryString("SentTo") = User.Identity.Name Then

                                lblComment.Visible = True
                                lblCommentValidatorSign.Visible = True
                                txtSendingReason.Visible = True
                                btnSave.Visible = False
                                btnSaveasDraft.Visible = False

                            ElseIf User.Identity.Name <> ViewState("PreparedByID").ToString And IsthislastApproval.Checked = True And Request.QueryString("SentTo") = User.Identity.Name Then

                                btnSave.Visible = False
                                btnSaveasDraft.Visible = False
                                lblComment.Visible = False
                                lblCommentValidatorSign.Visible = False
                                txtSendingReason.Visible = False

                            ElseIf User.Identity.Name <> ViewState("PreparedByID").ToString And IsthislastApproval.Checked = False And rstCheckinWorkflow.ResultSet.Tables(0).Rows(0)("CheckValueinSupplierSetup") <> 0 And Me.ApprovalSequence_1.Text = 1 And Request.QueryString("SentTo") = User.Identity.Name Then

                                btnSave.Visible = False
                                btnSaveasDraft.Visible = False
                                btnApproved.Visible = True
                                btnDisApproved.Visible = True
                                btnSentBack.Visible = True

                                lblComment.Visible = True
                                lblCommentValidatorSign.Visible = True
                                txtSendingReason.Visible = True

                            End If

                        End If

                    End If

                    If Request.QueryString("OperationMode") = "Edit" And User.Identity.Name = Request.QueryString("SentTo") And Request.QueryString("PreparedBy") = User.Identity.Name Then

                        Dim rst As New Result
                        Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri.ToString()   ''Request.Url.ToString()

                        txtTransactionID.Visible = True
                        lblTransaction_Id.Visible = True

                        gvAttachmentDetail.Columns(1).Visible = False
                        gvAttachmentDetail.Columns(2).Visible = False

                        LoadStartupData()

                        Dim rstSupplierLoadData As New Result
                        rstSupplierLoadData = _objData.LoadSupplierData(CType(Request.QueryString("SUPPID"), Integer))

                        If rstSupplierLoadData.IsSuccessful Then

                            LoadSupplierData(rstSupplierLoadData.ResultSet)

                            If Not ViewState("isForwardOnly") = 1 Then
                                LoadSignatories()
                            End If


                            If (Not chkIsActive.Checked) Then

                                Me.SetControlsEnableStatus(False)
                                Me.SetSignatoriesEnableStatus(False)

                                btnApproved.Visible = False
                                btnSentBack.Visible = False
                                btnDisApproved.Visible = False
                                btnSaveasDraft.Visible = False

                                btnReset.Visible = False
                                btnRevision.Visible = False

                                btnDisable.Text = "Activate Supplier"

                            End If

                            If (ddlPreparedBy.SelectedValue = User.Identity.Name And Me.IsthislastApproval.Checked = True And Request.QueryString("SentTo") = User.Identity.Name) Then

                                If (Not chkIsActive.Checked) Then

                                    Me.SetControlsEnableStatus(False)
                                    Me.SetSignatoriesEnableStatus(False)

                                    btnApproved.Visible = False
                                    btnSentBack.Visible = False
                                    btnDisApproved.Visible = False
                                    btnSaveasDraft.Visible = False

                                    btnReset.Visible = False
                                    btnRevision.Visible = False

                                    btnDisable.Text = "Activate Supplier"

                                Else

                                    Me.SetControlsEnableStatus(True)
                                    Me.SetSignatoriesEnableStatus(True)

                                    btnSave.Visible = False
                                    btnSaveasDraft.Visible = False
                                    btnApproved.Visible = False
                                    btnSentBack.Visible = False
                                    btnDisApproved.Visible = False

                                    User_IDTextBox.Enabled = False
                                    txtSupplierName.Enabled = False
                                    txtNTRNo.Enabled = False
                                    txtNTRNo1.Enabled = False
                                    txtNTRNo2.Enabled = False
                                    txtCNICNo.Enabled = False

                                    btnReset.Visible = True
                                    btnRevision.Visible = True

                                    updpnl_Signatories.Visible = False 'in case of revision do not show approval details

                                    ' code to show Active button
                                    ''btnDisable.Visible = True ''this functionality is not needed yet so commented by HA : 28-10-22

                                    gvSupplier.ShowFooter = False
                                End If
                            ElseIf (ddlPreparedBy.SelectedValue = User.Identity.Name And Me.IsthislastApproval.Checked = False And Request.QueryString("SentTo") = User.Identity.Name) Then
                                btnSave.Visible = True
                            End If

                        Else
                            Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page.')</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If

                    End If

                    If Request.QueryString("OperationMode") = "Edit" And User.Identity.Name <> Request.QueryString("SentTo") And Request.QueryString("PreparedBy") = User.Identity.Name Then

                        Dim rst As New Result
                        Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri.ToString()   ''Request.Url.ToString()

                        txtTransactionID.Visible = True
                        lblTransaction_Id.Visible = True

                        gvAttachmentDetail.Columns(1).Visible = False
                        gvAttachmentDetail.Columns(2).Visible = False

                        LoadStartupData()

                        Dim rstSupplierLoadData As New Result
                        rstSupplierLoadData = _objData.LoadSupplierData(CType(Request.QueryString("SUPPID"), Integer))

                        If rstSupplierLoadData.IsSuccessful Then

                            LoadSupplierData(rstSupplierLoadData.ResultSet)

                            If Not ViewState("isForwardOnly") = 1 Then
                                LoadSignatories()
                            End If

                            If (Not chkIsActive.Checked) Then

                                Me.SetControlsEnableStatus(False)
                                Me.SetSignatoriesEnableStatus(False)

                                btnApproved.Visible = False
                                btnSentBack.Visible = False
                                btnDisApproved.Visible = False
                                btnSaveasDraft.Visible = False

                                btnReset.Visible = False
                                btnRevision.Visible = False

                            End If

                            Dim rstCheckinWorkflow = _objData.GetExistsUserInApprovalWorkflowSetup(lbl_Property_ID.Text, AppUtility.GetEmployeeID, ViewState("SUPLID"), User.Identity.Name)

                            If (ddlPreparedBy.SelectedValue = User.Identity.Name And Me.IsthislastApproval.Checked = True And rstCheckinWorkflow.ResultSet.Tables(1).Rows(0)("forupdate") = 0 And Request.QueryString("SentTo") = User.Identity.Name) Then

                                If (Not chkIsActive.Checked) Then

                                    Me.SetControlsEnableStatus(False)
                                    Me.SetSignatoriesEnableStatus(False)

                                    btnApproved.Visible = False
                                    btnSentBack.Visible = False
                                    btnDisApproved.Visible = False
                                    btnSaveasDraft.Visible = False

                                    btnReset.Visible = False
                                    btnRevision.Visible = False

                                Else

                                    Me.SetControlsEnableStatus(True)
                                    Me.SetSignatoriesEnableStatus(True)

                                    btnSave.Visible = False
                                    btnSaveasDraft.Visible = False
                                    btnApproved.Visible = False
                                    btnSentBack.Visible = False
                                    btnDisApproved.Visible = False

                                    User_IDTextBox.Enabled = False
                                    txtSupplierName.Enabled = False
                                    txtNTRNo.Enabled = False
                                    txtNTRNo1.Enabled = False
                                    txtNTRNo2.Enabled = False
                                    txtCNICNo.Enabled = False

                                    btnReset.Visible = False
                                    btnRevision.Visible = False

                                    gvSupplier.ShowFooter = False
                                End If
                            Else
                                Me.SetControlsEnableStatus(False)
                                Me.SetSignatoriesEnableStatus(False)

                                btnApproved.Visible = False
                                btnSentBack.Visible = False
                                btnDisApproved.Visible = False
                                btnSaveasDraft.Visible = False

                                btnReset.Visible = False
                                btnRevision.Visible = False
                                gvAttachmentDetail.Columns(0).Visible = False
                                gvDistributor.Columns(0).Visible = False
                            End If

                        Else
                            Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page.')</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If

                    End If

                    If Request.QueryString("OperationMode") = "Edit" And User.Identity.Name <> Request.QueryString("SentTo") And Request.QueryString("PreparedBy") <> User.Identity.Name Then

                        Dim rst As New Result
                        Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri.ToString()   ''Request.Url.ToString()

                        txtTransactionID.Visible = True
                        lblTransaction_Id.Visible = True

                        gvAttachmentDetail.Columns(1).Visible = False
                        gvAttachmentDetail.Columns(2).Visible = False

                        LoadStartupData()

                        Dim rstSupplierLoadData As New Result
                        rstSupplierLoadData = _objData.LoadSupplierData(CType(Request.QueryString("SUPPID"), Integer))

                        If rstSupplierLoadData.IsSuccessful Then

                            LoadSupplierData(rstSupplierLoadData.ResultSet)

                            If Not ViewState("isForwardOnly") = 1 Then
                                LoadSignatories()
                            End If

                            If (Not chkIsActive.Checked) Then

                                Me.SetControlsEnableStatus(False)
                                Me.SetSignatoriesEnableStatus(False)

                                btnApproved.Visible = False
                                btnSentBack.Visible = False
                                btnDisApproved.Visible = False
                                btnSaveasDraft.Visible = False

                                btnReset.Visible = False
                                btnRevision.Visible = False

                            End If

                            Dim rstCheckinWorkflow = _objData.GetExistsUserInApprovalWorkflowSetup(lbl_Property_ID.Text, AppUtility.GetEmployeeID, ViewState("SUPLID"), User.Identity.Name)

                            If (ddlPreparedBy.SelectedValue = User.Identity.Name And Me.IsthislastApproval.Checked = True And rstCheckinWorkflow.ResultSet.Tables(1).Rows(0)("forupdate") = 0 And Request.QueryString("SentTo") = User.Identity.Name) Then

                                If (Not chkIsActive.Checked) Then

                                    Me.SetControlsEnableStatus(False)
                                    Me.SetSignatoriesEnableStatus(False)

                                    btnApproved.Visible = False
                                    btnSentBack.Visible = False
                                    btnDisApproved.Visible = False
                                    btnSaveasDraft.Visible = False

                                    btnReset.Visible = False
                                    btnRevision.Visible = False
                                Else

                                    Me.SetControlsEnableStatus(True)
                                    Me.SetSignatoriesEnableStatus(True)

                                    btnSave.Visible = False
                                    btnSaveasDraft.Visible = False
                                    btnApproved.Visible = False
                                    btnSentBack.Visible = False
                                    btnDisApproved.Visible = False

                                    User_IDTextBox.Enabled = False
                                    txtSupplierName.Enabled = False
                                    txtNTRNo.Enabled = False
                                    txtNTRNo1.Enabled = False
                                    txtNTRNo2.Enabled = False
                                    txtCNICNo.Enabled = False

                                    btnReset.Visible = False
                                    btnRevision.Visible = False

                                    gvSupplier.ShowFooter = False
                                End If
                            Else
                                Me.SetControlsEnableStatus(False)
                                Me.SetSignatoriesEnableStatus(False)

                                btnApproved.Visible = False
                                btnSentBack.Visible = False
                                btnDisApproved.Visible = False
                                btnSaveasDraft.Visible = False

                                btnReset.Visible = False
                                btnRevision.Visible = False
                            End If

                        Else
                            Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page.')</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If

                    End If

                End If

            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try
    End Sub
    Protected Sub hlAttachmentView_Click(sender As Object, e As EventArgs)
        Dim lnk = CType(sender, LinkButton)
        Dim filename = lnk.CommandArgument.ToString()
        '  Response.Clear()
        Response.ContentType = "application\octet-stream"
        Dim file As System.IO.FileInfo = New System.IO.FileInfo(filename)
        Response.AddHeader("Content-Disposition", "attachment; filename=" & file.Name)
        'Response.AddHeader("Content-Length", file.Length.ToString())
        Response.ContentType = "application/octet-stream"
        Response.WriteFile(file.FullName)
        Response.End()
        Response.Flush()
        ' Response.Flush()
    End Sub
    Protected Sub gvAttachmentDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvAttachmentDetail.RowCommand

        Dim fileName As String

        If e.CommandName.Equals("Add") Then

            'hdnAMRAttachment.Value = True

            Dim ddlSupplierAttachmentTypeAdd As DropDownList = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("ddlSupplierAttachmentTypeAdd"), DropDownList)
            Dim rfvAMRAttachmentType As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvAMRAttachmentTypeAdd"), RequiredFieldValidator)
            rfvAMRAttachmentType.Enabled = True

            Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
            Dim rfvAttachment As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvAttachmentAdd"), RequiredFieldValidator)
            rfvAttachment.Enabled = True

            Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString()

            If Page.IsValid = True Then
                lblError.Text = String.Empty
                If fuAttachment.HasFile Then
                    Dim filesize = fuAttachment.PostedFile.ContentLength
                    Dim LengthValue As Integer = ConfigurationManager.AppSettings("AttachmentLimits")
                    If filesize <= LengthValue Then
                        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable")
                        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                        path += IIf(companyid = 1, "PSL/SupplierAttachment", "HHL/SupplierAttachment")
                        If Me.gvAttachmentDetail.Rows(0).Visible = False Then
                            dt.Rows.Clear()
                        End If

                        Dim dr As DataRow = dt.NewRow()

                        dr("Supplier_Attachment_Id") = ViewState("SupplierAttachmentId") + 1
                        dr("Supplier_Attachment_Type_Id") = ddlSupplierAttachmentTypeAdd.SelectedValue
                        dr("Supplier_Attachment_Type_Name") = ddlSupplierAttachmentTypeAdd.SelectedItem.Text
                        dr("Attachment_Ref_No") = txtAttachmentRefNo.Text.Trim

                        If fuAttachment.HasFile Then
                            fileName = fuAttachment.FileName
                            If Request.QueryString("OperationMode") = "Edit" Then
                                fileName = String.Concat(txtTransactionID.Text.Trim & "-" & ViewState("SupplierAttachmentId") + 1 & "-" & fileName)
                            Else
                                fileName = String.Concat(ViewState("SupplierAttachmentId") + 1 & "-" & fileName)
                            End If
                            If Not Directory.Exists(path) Then
                                Directory.CreateDirectory(path)
                            End If
                            Dim SaveLocation As String = path & "\" & fileName
                            fuAttachment.PostedFile.SaveAs(SaveLocation)
                            ViewState("str") = ViewState("str") & "," & fileName
                            dr("Attachment") = fileName
                        End If
                        dt.Rows.Add(dr)
                        dt.AcceptChanges()

                        ViewState("SupplierAttachmentId") = ViewState("SupplierAttachmentId") + 1
                        Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable") = dt

                        Me.gvAttachmentDetail.DataSource = dt
                        Me.gvAttachmentDetail.DataBind()
                        Me.lblError.Text = String.Empty
                    Else
                        Me.lblError.Text = "File size must be equals or less than 15MB"
                        showHideAllButtons(True)
                        Exit Sub
                    End If
                Else
                    lblError.Text = "Please select a file to upload."
                    showHideAllButtons(True)
                    '' Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>")
                    Exit Sub
                End If

            End If
        End If

    End Sub
    Protected Sub gvAttachmentDetail_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles gvAttachmentDetail.RowCancelingEdit
        Me.gvAttachmentDetail.ShowFooter = True
        'HA show / Hide File upload control
        If (Not gvAttachmentDetail.FooterRow Is Nothing) Then
            Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
            Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
            fuAttachment.Visible = True
            txtAttachmentRefNo.Visible = True
        End If
        '-----------------------------
        Me.gvAttachmentDetail.EditIndex = -1

    End Sub
    Protected Sub gvAttachmentDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvAttachmentDetail.RowDeleting

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable")
        Dim companyid = UserProfileInfo.GetProfile.CompanyID.ToString()
        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
        path += IIf(companyid = 1, "PSL/SupplierAttachment", "HHL/SupplierAttachment")

        Dim SaveLocation As String = path & "\" & dt.Rows(e.RowIndex)("Attachment").ToString()
        System.IO.File.Delete(SaveLocation)
        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable") = dt
        LoadSupplierAttachmentDetail(dt)

    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Dim _RetVal As Result
        Try
            showHideAllButtons(False)
            If Request.QueryString("OperationMode") = "Add" Then

                Page.Validate()

                If Page.IsValid = True Then

                    If CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString) Then
                        lblError.Text = "Please add a attachment to continue."
                        'btnSaveasDraft.Visible = False 'causing issue commented by HA reported by haris 8-11-22
                        showHideAllButtons(True)
                        Return
                    End If

                    If (getSupplier(Me.txtSupplierName.Text, Request.QueryString("OperationMode"), txtTransactionID.Text) = False) Then
                        lblError.Text = "Supplier already exists."
                        showHideAllButtons(True)
                        Exit Sub
                    End If

                    If (Me.User_IDTextBox.Text <> String.Empty) Then
                        If (getSupplierUserId(Me.User_IDTextBox.Text, Request.QueryString("OperationMode"), txtTransactionID.Text)) = False Then
                            lblError.Text = "User ID already exists."
                            showHideAllButtons(True)
                            Exit Sub
                        End If
                    End If

                    PopulateBusinessObject(Me._objData)

                    ''Supplier Information
                    _objData.RequestForProperty = Me.txtBranch.Text.Trim()
                    _objData.Jaggaer_Code = Me.txtJaggaerCode.Text.Trim()
                    _objData.Companies = Me.txtCompany.Text

                    User_IDTextBox.Text = Regex.Replace(User_IDTextBox.Text.Trim, "\s+", "")
                    _objData.UserID = User_IDTextBox.Text.Trim

                    _objData.Vendor_Category_ID = IIf(ddlVendorCategoryID.SelectedValue = "-1", 0, ddlVendorCategoryID.SelectedValue)
                    _objData.SupplierType = IIf(ddlSupplierType.SelectedValue = "-1", 2, ddlSupplierType.SelectedValue)

                    _objData.SupplierName = Me.txtSupplierName.Text.Trim()
                    _objData.ContactPerson1 = Me.txtContactPerson1.Text.Trim()

                    _objData.ContactPerson2 = Me.txtContactPerson2.Text.Trim()
                    _objData.Designation = Me.txtDesignation.Text.Trim()

                    _objData.Address1 = Me.txtAddress1.Text.Trim()
                    _objData.Address2 = Me.txtAddress2.Text.Trim()

                    _objData.Address3 = Me.txtAddress3.Text.Trim()
                    _objData.CNICNo = Me.txtCNICNo.Text.Trim()

                    _objData.CountryId = Me.ddlCountry.SelectedValue
                    _objData.CityID = Me.ddlCity.SelectedValue

                    makeMobNumber()
                    makePhoneNumber()

                    _objData.PhoneNo = Me.txtPhoneNo.Text.Trim()
                    _objData.MobileNo = Me.txtMobileNo.Text.Trim()

                    _objData.FaxNo = Me.txtFaxNo.Text.Trim()
                    _objData.StateId = Me.ddlState.SelectedValue

                    _objData.CountryCode = Me.txtCountryCode.Text.Trim()
                    _objData.PostalCode = Me.txtPostalCode.Text.Trim()

                    _objData.BusinessNatureID = IIf(DropDownListBusinessNature.SelectedValue = "-1", 0, DropDownListBusinessNature.SelectedValue)
                    _objData.URL = Me.txtURL.Text

                    _objData.SupplierOverGroupID = IIf(DropDownListSupplierOverGroup.SelectedValue = "-1", 0, DropDownListSupplierOverGroup.SelectedValue)

                    _objData.NTN_Status = IIf(ddlNTNStatus.SelectedValue = "-1", 0, ddlNTNStatus.SelectedValue)
                    _objData.STN_Status = IIf(ddlSTNStatus.SelectedValue = "-1", 0, ddlSTNStatus.SelectedValue)

                    _objData.Property_ID = AppUtility.GetEmployeeBranchID
                    _objData.Company_ID = AppUtility.SelectedCompanyID

                    _objData.Email = Me.txtEmail.Text.Trim()
                    _objData.SecondaryEmail = Me.txtSecondaryEmail.Text.Trim()

                    makeNTNNumber()
                    ''Financial Information
                    _objData.NTRNo = Me.txtNTRNo.Text
                    _objData.SalesTaxNo = Me.txtSalesTaxNo.Text.Trim()


                    _objData.TaxExemptCertificateNo = Me.txtTECertificateNo.Text
                    If Me.txtTEExpiryDate.Text = "" Then
                        _objData.TaxExemptExpiryDate = Nothing  'SqlDateTime.Null
                    Else
                        _objData.TaxExemptExpiryDate = GetDate(Me.txtTEExpiryDate.Text)
                    End If

                    _objData.TaxExempt = IIf(Me.chkTaxExempt.Checked = True, 1, 0)
                    _objData.Registration_Status_ID = IIf(ddlResgistrationStatusID.SelectedValue = "-1", 0, ddlResgistrationStatusID.SelectedValue)

                    _objData.Vendor_Type_ID = IIf(ddlVendorTypeID.SelectedValue = "-1", 0, ddlVendorTypeID.SelectedValue)
                    _objData.CreditTermID = IIf(Me.CredittermList.SelectedValue = "-1", 0, Me.CredittermList.SelectedValue)

                    If Me.ValidityDate.Text = "" Then
                        _objData.ValidityDate = Nothing
                    Else
                        _objData.ValidityDate = GetDate(Me.ValidityDate.Text)
                    End If
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                    ''Banking Information
                    _objData.BankId = Me.ddlBank.SelectedValue
                    _objData.BranchName = Me.txtBranch_Name.Text.Trim()

                    _objData.Branch_Code = Me.txtBranchCode.Text.Trim()
                    _objData.Account_Number = Me.txtAccountNumber.Text.Trim()

                    _objData.Branch_Address = Me.txtBranchAddress.Text.Trim()
                    _objData.Branch_Contact_No = Me.txtBranchNo.Text.Trim()

                    _objData.BranchCityId = Me.ddlBranchCity.SelectedValue

                    _objData.IBAN = Me.txtIBAN.Text.Trim()

                    ''AuditFields

                    _objData.CreatedByID = User.Identity.Name.Trim()

                    ''Enable Save Mode
                    _objData.IsSaveMode = True
                    _objData.IsDraftMode = False

                    Dim rstCheckValidation = _objData.CheckValidations(_objData.NTRNo, _objData.CNICNo, Convert.ToString(Request.QueryString("OperationMode")), CType(Request.QueryString("SUPPID"), Integer), _objData.Email)

                    If rstCheckValidation.IsSuccessful And txtApprovals.Text <> "Send Back To Initiator" And txtApprovals.Text <> "Disapprove" Then

                        If rstCheckValidation.ResultSet.Tables(0).Rows.Count > 0 Then

                            If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "1" Then
                                lblError.Text = "Provided National Tax Number is already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                                showHideAllButtons(True)
                                Exit Sub
                            End If

                            If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "2" Then
                                lblError.Text = "Provided CNIC Number already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                                showHideAllButtons(True)
                                Exit Sub
                            End If

                            If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "3" Then
                                lblError.Text = "Provided Email already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                                showHideAllButtons(True)
                                Exit Sub
                            End If
                        End If

                    End If

                    _RetVal = _objData.InsertRecord(CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable))

                    If _RetVal.IsSuccessful Then

                        Dim rstNextLevelUser = _objData.GetApprovalSequenceAftertheApproval(lbl_Property_ID.Text, User.Identity.Name, 1, Convert.ToInt32(AppUtility.SelectedCompanyID))

                        If rstNextLevelUser.IsSuccessful Then

                            If rstNextLevelUser.ResultSet.Tables(0).Rows.Count > 0 Then

                                txtSendTo.Text = rstNextLevelUser.ResultSet.Tables(0).Rows(0)(0).ToString()
                                EmailSentToName = rstNextLevelUser.ResultSet.Tables(0).Rows(0)(1).ToString()
                                EmailRole = "Approval 1"
                                PendingActionEmail = "Approval 1"
                                Routing = "for Approval 1"
                                RoutingReason = 1
                                Activity_Type_ID = SETUP_ACTIVITY_TYPES.Prepared

                                Dim InsertProcurementActivitiesRecord = _objData.InsertProcurementSystemActivitiesRecord(User.Identity.Name, _RetVal.Identity, FormID, Activity_Type_ID, txtSendTo.Text, "Submitted : " + txtSendingReason.Text.Trim(), "E", RoutingReason)

                            Else
                                lblError.Text = "Next level approval authority of Supplier Request is not defined in SP Workflow Setup, please contact Helpdesk to proceed further."
                                showHideAllButtons(True)
                                Exit Sub
                            End If

                        End If

                        Dim rst2 As Result = _objData.GetSPTransactionID(_RetVal.Identity, "SP")
                        Dim strTransactionID As String
                        If rst2.IsSuccessful = True Then

                            strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                            Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                            path += IIf(companyid = 1, "PSL/SupplierAttachment", "HHL/SupplierAttachment")
                            Dim line As String = ViewState("str")
                            Dim arr As New List(Of String)
                            Dim i As Integer = 0
                            Dim attachmentdetailid As Integer = 0
                            For Each ExistingFileName In line.Split(",")
                                If ExistingFileName <> "" Then

                                    Dim NewfileName As String = String.Concat(strTransactionID & "-" & ExistingFileName)
                                    Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                    If TheFile.Exists Then
                                        File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                    End If
                                    i = i + 1

                                End If
                            Next

                        End If
                        sendMail(Convert.ToString(rst2.ResultSet.Tables(0).Rows(0)(0)), txtSupplierName.Text, lbl_Property_Name.Text, "C", ApprovalActionTxt, False)
                        RemoveSession()
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + Convert.ToString(rst2.ResultSet.Tables(0).Rows(0)(0)) + " has been saved successfully and sent to " + rstNextLevelUser.ResultSet.Tables(0).Rows(0)(1).ToString() + " " + Routing + ".'); window.location.href='../../default4.aspx'", True)
                        Display.Visible = False
                        DisplayApprovalButtons.Visible = False

                    End If
                Else
                    showHideAllButtons(True)
                End If
            End If


            If Request.QueryString("OperationMode") = "Edit" Then

                If (getSupplier(Me.txtSupplierName.Text, Request.QueryString("OperationMode"), txtTransactionID.Text) = False) Then
                    lblError.Text = "Supplier already exists."
                    showHideAllButtons(True)
                    Exit Sub
                End If

                If (Me.User_IDTextBox.Text <> String.Empty) Then
                    If (getSupplierUserId(Me.User_IDTextBox.Text, Request.QueryString("OperationMode"), txtTransactionID.Text)) = False Then
                        lblError.Text = "User ID already exists."
                        showHideAllButtons(True)
                        Exit Sub
                    End If
                End If

                Page.Validate()
                If Page.IsValid = True Or txtApprovals.Text = "Send Back To Initiator" Or txtApprovals.Text = "Disapprove" Then 'hide validation in case of sent back

                    Dim DualApprovalCheck As Result
                    DualApprovalCheck = _objData.DualApprovalCheck(txtTransactionID.Text, _objData.ApprovalSequence, lbl_Property_ID.Text, AppUtility.GetEmployeeID)

                    If DualApprovalCheck.ResultSet.Tables(0).Rows(0)("VAL").ToString() = "0" Then
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has already been approved.'); window.location.href='../../default4.aspx'", True)
                        btnSave.Visible = False
                        btnSaveasDraft.Visible = False
                        Return
                    End If

                    If CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString) Then
                        lblError.Text = "Please add a attachment to continue."
                        btnSaveasDraft.Visible = False
                        showHideAllButtons(True)
                        Return
                    End If

                    Dim rstCheckValidationEdit = _objData.CheckValidations(_objData.NTRNo, _objData.CNICNo, Convert.ToString(Request.QueryString("OperationMode")), CType(Request.QueryString("SUPPID"), Integer), _objData.Email)

                    If rstCheckValidationEdit.IsSuccessful And txtApprovals.Text <> "Send Back To Initiator" And txtApprovals.Text <> "Disapprove" Then

                        If rstCheckValidationEdit.ResultSet.Tables(0).Rows.Count > 0 Then

                            If rstCheckValidationEdit.ResultSet.Tables(0).Rows(0)("Result") = "1" Then
                                lblError.Text = "Provided National Tax Number is already associated with Supplier " + Convert.ToString(rstCheckValidationEdit.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                                showHideAllButtons(True)
                                Exit Sub
                            End If

                            If rstCheckValidationEdit.ResultSet.Tables(0).Rows(0)("Result") = "2" Then
                                lblError.Text = "Provided CNIC Number already associated with Supplier " + Convert.ToString(rstCheckValidationEdit.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                                showHideAllButtons(True)
                                Exit Sub
                            End If

                            If rstCheckValidationEdit.ResultSet.Tables(0).Rows(0)("Result") = "3" Then
                                lblError.Text = "Provided Email already associated with Supplier " + Convert.ToString(rstCheckValidationEdit.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                                showHideAllButtons(True)
                                Exit Sub
                            End If
                        End If

                    End If


                    PopulateBusinessObject(Me._objData)

                    ''Supplier Information
                    _objData.RequestForProperty = Me.txtBranch.Text.Trim()
                    _objData.SupplierRequestMasterID = Me.txtSupplierRequestMasterID.Text.Trim()
                    _objData.SupplierID = Me.txtSupplierID.Text.Trim()
                    _objData.TransactionID = Me.txtTransactionID.Text.Trim()
                    _objData.Jaggaer_Code = Me.txtJaggaerCode.Text.Trim()
                    _objData.Companies = Me.txtCompany.Text

                    User_IDTextBox.Text = Regex.Replace(User_IDTextBox.Text.Trim, "\s+", "")
                    _objData.UserID = User_IDTextBox.Text.Trim

                    _objData.Vendor_Category_ID = IIf(ddlVendorCategoryID.SelectedValue = "-1", 0, ddlVendorCategoryID.SelectedValue)
                    _objData.SupplierType = IIf(ddlSupplierType.SelectedValue = "-1", 2, ddlSupplierType.SelectedValue)

                    _objData.SupplierName = Me.txtSupplierName.Text.Trim()
                    _objData.ContactPerson1 = Me.txtContactPerson1.Text.Trim()

                    _objData.ContactPerson2 = Me.txtContactPerson2.Text.Trim()
                    _objData.Designation = Me.txtDesignation.Text.Trim()

                    _objData.Address1 = Me.txtAddress1.Text.Trim()
                    _objData.Address2 = Me.txtAddress2.Text.Trim()

                    _objData.Address3 = Me.txtAddress3.Text.Trim()
                    _objData.CNICNo = Me.txtCNICNo.Text.Trim()

                    _objData.CountryId = Me.ddlCountry.SelectedValue
                    _objData.CityID = Me.ddlCity.SelectedValue

                    makeMobNumber()
                    makePhoneNumber()

                    _objData.PhoneNo = Me.txtPhoneNo.Text.Trim()
                    _objData.MobileNo = Me.txtMobileNo.Text.Trim()

                    _objData.FaxNo = Me.txtFaxNo.Text.Trim()
                    _objData.StateId = Me.ddlState.SelectedValue

                    _objData.CountryCode = Me.txtCountryCode.Text.Trim()
                    _objData.PostalCode = Me.txtPostalCode.Text.Trim()

                    _objData.BusinessNatureID = IIf(DropDownListBusinessNature.SelectedValue = "-1", 0, DropDownListBusinessNature.SelectedValue)
                    _objData.URL = Me.txtURL.Text

                    _objData.SupplierOverGroupID = IIf(DropDownListSupplierOverGroup.SelectedValue = "-1", 0, DropDownListSupplierOverGroup.SelectedValue)

                    _objData.NTN_Status = IIf(ddlNTNStatus.SelectedValue = "-1", 0, ddlNTNStatus.SelectedValue)
                    _objData.STN_Status = IIf(ddlSTNStatus.SelectedValue = "-1", 0, ddlSTNStatus.SelectedValue)

                    _objData.Property_ID = AppUtility.GetEmployeeBranchID
                    _objData.Company_ID = AppUtility.SelectedCompanyID

                    _objData.Email = Me.txtEmail.Text.Trim()
                    _objData.SecondaryEmail = Me.txtSecondaryEmail.Text.Trim()

                    makeNTNNumber()
                    ''Financial Information
                    _objData.NTRNo = Me.txtNTRNo.Text
                    _objData.SalesTaxNo = Me.txtSalesTaxNo.Text.Trim()

                    _objData.TaxExemptCertificateNo = Me.txtTECertificateNo.Text

                    If Me.txtTEExpiryDate.Text = "" Then
                        _objData.TaxExemptExpiryDate = Nothing  'SqlDateTime.Null
                    Else
                        _objData.TaxExemptExpiryDate = GetDate(Me.txtTEExpiryDate.Text)
                    End If

                    _objData.TaxExempt = IIf(Me.chkTaxExempt.Checked = True, 1, 0)
                    _objData.Registration_Status_ID = IIf(ddlResgistrationStatusID.SelectedValue = "", 0, ddlResgistrationStatusID.SelectedValue)

                    _objData.Vendor_Type_ID = IIf(ddlVendorTypeID.SelectedValue = "-1", 0, ddlVendorTypeID.SelectedValue)
                    _objData.CreditTermID = IIf(Me.CredittermList.SelectedValue = "-1", 0, Me.CredittermList.SelectedValue)

                    If Me.ValidityDate.Text = "" Then
                        _objData.ValidityDate = Nothing
                    Else
                        _objData.ValidityDate = GetDate(Me.ValidityDate.Text)
                    End If
                    _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                    ''Banking Information
                    _objData.BankId = Me.ddlBank.SelectedValue
                    _objData.BranchName = Me.txtBranch_Name.Text.Trim()

                    _objData.Branch_Code = Me.txtBranchCode.Text.Trim()
                    _objData.Account_Number = Me.txtAccountNumber.Text.Trim()

                    _objData.Branch_Address = Me.txtBranchAddress.Text.Trim()
                    _objData.Branch_Contact_No = Me.txtBranchNo.Text.Trim()

                    _objData.BranchCityId = Me.ddlBranchCity.SelectedValue
                    _objData.IBAN = Me.txtIBAN.Text.Trim()

                    ''AuditFields

                    _objData.ModifiedByID = User.Identity.Name.Trim()

                    ''Enable Save Mode
                    _objData.IsSaveMode = True
                    _objData.IsDraftMode = False

                    Dim rstCheckValidation = _objData.CheckValidations(_objData.NTRNo, _objData.CNICNo, Convert.ToString(Request.QueryString("OperationMode")), CType(Request.QueryString("SUPPID"), Integer), _objData.Email)

                    If rstCheckValidation.IsSuccessful And txtApprovals.Text <> "Send Back To Initiator" And txtApprovals.Text <> "Disapprove" Then

                        If rstCheckValidation.ResultSet.Tables(0).Rows.Count > 0 Then

                            If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "1" Then
                                lblError.Text = "Provided National Tax Number is already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                                showHideAllButtons(True)
                                Exit Sub
                            End If

                            If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "2" Then
                                lblError.Text = "Provided CNIC Number already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                                showHideAllButtons(True)
                                Exit Sub
                            End If

                            If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "3" Then
                                lblError.Text = "Provided Email already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                                showHideAllButtons(True)
                                Exit Sub
                            End If
                        End If

                    End If

                    Dim rstCheckUserinWorkflow = _objData.GetExistsUserInApprovalWorkflowSetup(lbl_Property_ID.Text, AppUtility.GetEmployeeID, txtSupplierRequestMasterID.Text, User.Identity.Name)

                    If User.Identity.Name = ViewState("PreparedByID").ToString And rstCheckUserinWorkflow.ResultSet.Tables(1).Rows(0)("forupdate") = 1 And lbl_Current_Reason_ID.Text <> AMR_ROUTING_REASONS.Draft Then '' Resubmit by Initiator For Versioning

                        Dim rstNextLevelUser = _objData.GetApprovalSequenceAftertheApproval(lbl_Property_ID.Text, User.Identity.Name, 1, Convert.ToInt32(AppUtility.SelectedCompanyID))

                        If rstNextLevelUser.IsSuccessful Then

                            If rstNextLevelUser.ResultSet.Tables(0).Rows.Count > 0 Then

                                txtSendTo.Text = rstNextLevelUser.ResultSet.Tables(0).Rows(0)(0).ToString()
                                EmailSentToName = rstNextLevelUser.ResultSet.Tables(0).Rows(0)(1).ToString()
                                EmailRole = "Approval 1"
                                PendingActionEmail = "Approval 1"
                                Routing = "for Approval 1"
                                RoutingReason = 1
                                Activity_Type_ID = SETUP_ACTIVITY_TYPES.Prepared

                            Else
                                lblError.Text = "Next level approval authority of Supplier Request is not defined in SP Workflow Setup, please contact Helpdesk to proceed further."
                                showHideAllButtons(True)
                                Exit Sub
                            End If

                        End If

                        Dim rst2 As Result = _objData.GetSPTransactionID(_objData.SupplierRequestMasterID, "SP")
                        Dim strTransactionID As String
                        If rst2.IsSuccessful = True Then

                            strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                            Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                            path += IIf(companyid = 1, "PSL/SupplierAttachment", "HHL/SupplierAttachment")
                            Dim line As String = ViewState("str")
                            Dim arr As New List(Of String)
                            Dim i As Integer = 0
                            Dim attachmentdetailid As Integer = 0
                            For Each ExistingFileName In line.Split(",")
                                If ExistingFileName <> "" And Not ExistingFileName.Contains(strTransactionID) Then

                                    Dim NewfileName As String = String.Concat(strTransactionID & "-" & ExistingFileName)
                                    Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                    If TheFile.Exists Then
                                        File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                    End If
                                    i = i + 1

                                End If
                            Next

                        End If

                        Dim Revision = _objData.UpdateRecordVersion(CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable))

                        If Revision.IsSuccessful Then '' SP Update Creator

                            Dim InsertProcurementActivitiesRecord = _objData.InsertProcurementSystemActivitiesRecord(User.Identity.Name, txtSupplierRequestMasterID.Text.Trim(), FormID, Activity_Type_ID, txtSendTo.Text, "Version Update: " + txtSendingReason.Text.Trim(), "E", RoutingReason)

                            sendMail(txtTransactionID.Text.Trim(), txtSupplierName.Text, lbl_Property_Name.Text, "C", ApprovalActionTxt, False)
                            RemoveSession()

                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been revised successfully and sent to " + rstNextLevelUser.ResultSet.Tables(0).Rows(0)(1).ToString() + " " + Routing + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
                            Display.Visible = False
                            DisplayApprovalButtons.Visible = False

                            Return
                        Else
                            Me.lblError.Visible = True
                            Me.lblError.Text = Revision.Message
                            showHideAllButtons(True)
                            Return
                        End If

                    ElseIf User.Identity.Name = ViewState("PreparedByID").ToString And rstCheckUserinWorkflow.ResultSet.Tables(1).Rows(0)("forupdate") = 1 And lbl_Current_Reason_ID.Text = AMR_ROUTING_REASONS.Draft Then '' For Update While Saved As Draft

                        Dim rstNextLevelUser = _objData.GetApprovalSequenceAftertheApproval(lbl_Property_ID.Text, User.Identity.Name, 1, Convert.ToInt32(AppUtility.SelectedCompanyID))

                        If rstNextLevelUser.IsSuccessful Then

                            If rstNextLevelUser.ResultSet.Tables(0).Rows.Count > 0 Then

                                txtSendTo.Text = rstNextLevelUser.ResultSet.Tables(0).Rows(0)(0).ToString()
                                EmailSentToName = rstNextLevelUser.ResultSet.Tables(0).Rows(0)(1).ToString()
                                EmailRole = "Approval 1"
                                PendingActionEmail = "Approval 1"
                                Routing = "for Approval 1"
                                RoutingReason = 1
                                Activity_Type_ID = SETUP_ACTIVITY_TYPES.Prepared

                            Else
                                lblError.Text = "Next level approval authority of Supplier Request is not defined in SP Workflow Setup, please contact Helpdesk to proceed further."
                                showHideAllButtons(True)
                                Exit Sub
                            End If

                        End If

                        Dim rst2 As Result = _objData.GetSPTransactionID(_objData.SupplierRequestMasterID, "SP")
                        Dim strTransactionID As String
                        If rst2.IsSuccessful = True Then

                            strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                            Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                            path += IIf(companyid = 1, "PSL/SupplierAttachment", "HHL/SupplierAttachment")
                            Dim line As String = ViewState("str")
                            Dim arr As New List(Of String)
                            Dim i As Integer = 0
                            Dim attachmentdetailid As Integer = 0
                            For Each ExistingFileName In line.Split(",")
                                If ExistingFileName <> "" Then

                                    Dim NewfileName As String = String.Concat(strTransactionID & "-" & ExistingFileName)
                                    Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                    If TheFile.Exists Then
                                        File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                    End If
                                    i = i + 1

                                End If
                            Next

                        End If

                        Dim UpdateAsDraft = _objData.UpdateAsDraft(CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable))

                        If UpdateAsDraft.IsSuccessful Then '' SP Update Creator

                            Dim InsertProcurementActivitiesRecord = _objData.InsertProcurementSystemActivitiesRecord(User.Identity.Name, txtSupplierRequestMasterID.Text.Trim(), FormID, Activity_Type_ID, txtSendTo.Text, "Submit After Draft: " + txtSendingReason.Text.Trim(), "E", RoutingReason)

                            sendMail(txtTransactionID.Text.Trim(), txtSupplierName.Text, lbl_Property_Name.Text, "C", ApprovalActionTxt, False)
                            RemoveSession()

                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been updated successfully and sent to " + rstNextLevelUser.ResultSet.Tables(0).Rows(0)(1).ToString() + " " + Routing + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
                            Display.Visible = False
                            DisplayApprovalButtons.Visible = False

                            Return
                        Else
                            Me.lblError.Visible = True
                            Me.lblError.Text = UpdateAsDraft.Message
                            showHideAllButtons(True)
                            Return
                        End If

                    Else

                        Dim LastApproval As Boolean '' checking last approval

                        Dim rstNextLevelUser = _objData.GetApprovalSequenceAftertheApproval(lbl_Property_ID.Text, User.Identity.Name, (_objData.ApprovalSequence + 1), Convert.ToInt32(AppUtility.SelectedCompanyID))
                        Dim rstCheckLastApprovedUser = _objData.GetApprovalSequenceAftertheApproval(lbl_Property_ID.Text, User.Identity.Name, (_objData.ApprovalSequence), Convert.ToInt32(AppUtility.SelectedCompanyID))

                        If (rstCheckLastApprovedUser.ResultSet.Tables(0).Rows.Count > 0) Then
                            LastApproval = rstCheckLastApprovedUser.ResultSet.Tables(0).Rows(0)(2) '' Set Last Approval into current user
                        End If

                        If (rstNextLevelUser.ResultSet.Tables(0).Rows.Count = 0 And LastApproval = False And txtApprovals.Text <> "Send Back To Initiator" And txtApprovals.Text <> "Disapprove") Then '' Check condition for next level user ''Changes by Owais
                            lblError.Text = "Next level approval authority of Supplier Request is not defined in SP Workflow Setup, please contact Helpdesk to proceed further."
                            btnApproved.Visible = True
                            btnDisApproved.Visible = True
                            btnSentBack.Visible = True
                            btnSave.Visible = False
                            btnSaveasDraft.Visible = False
                            showHideAllButtons(True)
                            Exit Sub
                        End If

                        Dim Value As Boolean = CheckApprovalHierarchy(txthdnApprovalSequence.Text)

                        If (Value <> False) Then

                            Dim UpdateRecord = _objData.UpdateRecord()

                            If LastApproval = True Then
                                Dim UpdateLastApproved = _objData.UpdateLastApproved()
                            End If

                            Dim islastApproval = _objData.GetLastApproval(ViewState("SUPLID"))

                            If (islastApproval.ResultSet.Tables(0).Rows(0)(0) = True) Then

                                txtSendTo.Text = Prepare_By_Employee_ID.Text

                                Dim InsertProcurementActivitiesRecord = _objData.InsertProcurementSystemActivitiesRecord(User.Identity.Name, txtSupplierRequestMasterID.Text, FormID, Activity_Type_ID, txtSendTo.Text, "Last Approved: " + txtSendingReason.Text.Trim(), "E", RoutingReason)

                                objUser = Membership.GetUser(User_IDTextBox.Text)

                                If objUser Is Nothing Then

                                    Dim TempPassword As String
                                    TempPassword = System.Guid.NewGuid.ToString("N").Substring(0, 8)
                                    Dim Membershipinsertrecord As Boolean = CreateUser(User_IDTextBox.Text, TempPassword, txtSupplierName.Text, UserProfileInfo.GetProfile.CompanyID, chkIsActive.Checked, txtEmail.Text)

                                    Dim UpdateCompaniesRolesAssignment = _objData.UpdateCompaniesRolesAssignment()

                                    SendSupplierCredentialsEmail(txtContactPerson1.Text, txtSupplierName.Text, TempPassword)

                                End If

                                RemoveSession()

                                If objUser Is Nothing Then

                                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text + " has been finally approved and credential details have been emailed to the Supplier " + txtSupplierName.Text + "" + ".'); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
                                    sendMail(Convert.ToString(txtTransactionID.Text), txtSupplierName.Text, lbl_Property_Name.Text, "C", LastApprovedText, islastApproval.ResultSet.Tables(0).Rows(0)(0))

                                Else

                                    Dim UpdateMembershipRecord = _objData.UpdateMembershipRecord(User_IDTextBox.Text.Trim)
                                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text + " has been finally approved and details have been updated of the Supplier " + txtSupplierName.Text + "" + ".'); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
                                    sendMail(Convert.ToString(txtTransactionID.Text), txtSupplierName.Text, lbl_Property_Name.Text, "C", LastApprovedText, islastApproval.ResultSet.Tables(0).Rows(0)(0))

                                End If

                                Display.Visible = False
                                DisplayApprovalButtons.Visible = False

                            Else

                                txtSendTo.Text = rstNextLevelUser.ResultSet.Tables(0).Rows(0)(0)
                                Dim InsertProcurementActivitiesRecord = _objData.InsertProcurementSystemActivitiesRecord(User.Identity.Name, txtSupplierRequestMasterID.Text, FormID, Activity_Type_ID, txtSendTo.Text, "Approved: " + txtSendingReason.Text.Trim(), "E", RoutingReason)

                                RemoveSession()
                                sendMail(Convert.ToString(txtTransactionID.Text), txtSupplierName.Text, lbl_Property_Name.Text, "C", ApprovalActionTxt, islastApproval.ResultSet.Tables(0).Rows(0)(0))
                                IsthislastApproval.Checked = _objData.Is_Last_Approval

                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text + " has been saved successfully and sent to " + rstNextLevelUser.ResultSet.Tables(0).Rows(0)(1).ToString + "" + Routing + ".'); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
                                Display.Visible = False
                                DisplayApprovalButtons.Visible = False

                            End If

                        End If

                    End If

                Else
                    showHideAllButtons(True)
                End If
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        Finally

        End Try

    End Sub
    ' method to Active / Deactive the supplier
    Public Sub btnDisable_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDisable.Click
        If Request.QueryString("SUPPID") <> 0 And Not Request.QueryString("SUPPID") Is Nothing Then
            _objData.SupplierRequestMasterID = Request.QueryString("SUPPID")
            If btnDisable.Text = "Deactivate Supplier" Then
                _objData.ActiveDeactiveSupplier(False)
                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Deactivated Successfully.'); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Else
                _objData.ActiveDeactiveSupplier(True)
                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Activated Successfully.'); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            End If
        End If
    End Sub

    Private Sub SetMasterValidatorsEnableStatus(ByVal status As Boolean)
        Me.rfvPreparedBy.Enabled = status
        Me.rfvPreparedDate.Enabled = status
    End Sub
    Protected Sub btnSaveasDraft_Click(sender As Object, e As EventArgs)

        showHideAllButtons(False)
        If Request.QueryString("OperationMode") = "Add" Then

            Page.Validate()
            If Page.IsValid = True Then

                If CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString) Then
                    lblError.Text = "Please add a attachment to continue."
                    btnSaveasDraft.Visible = False
                    showHideAllButtons(True)
                    Return
                End If

                If (getSupplier(Me.txtSupplierName.Text, Request.QueryString("OperationMode"), txtTransactionID.Text) = False) Then
                    lblError.Text = "Supplier already exists."
                    showHideAllButtons(True)
                    Exit Sub
                End If

                If (Me.User_IDTextBox.Text <> String.Empty) Then
                    If (getSupplierUserId(Me.User_IDTextBox.Text, Request.QueryString("OperationMode"), txtTransactionID.Text)) = False Then
                        lblError.Text = "User ID already exists."
                        showHideAllButtons(True)
                        Exit Sub
                    End If
                End If

                'If (Me.User_IDTextBox.Text <> String.Empty) Then
                '    If Not Membership.GetUser(Me.User_IDTextBox.Text) Is Nothing Then
                '        lblError.Text = "User ID already exists."
                '        showHideAllButtons(True)
                '        Exit Sub
                '    End If
                'End If

                PopulateBusinessObject(Me._objData)

                ''Supplier Information
                _objData.RequestForProperty = Me.txtBranch.Text.Trim()
                _objData.Jaggaer_Code = Me.txtJaggaerCode.Text.Trim()
                _objData.Companies = Me.txtCompany.Text

                User_IDTextBox.Text = Regex.Replace(User_IDTextBox.Text.Trim, "\s+", "")
                _objData.UserID = User_IDTextBox.Text.Trim

                _objData.Vendor_Category_ID = IIf(ddlVendorCategoryID.SelectedValue = "-1", 0, ddlVendorCategoryID.SelectedValue)
                _objData.SupplierType = IIf(ddlSupplierType.SelectedValue = "-1", 2, ddlSupplierType.SelectedValue)

                _objData.SupplierName = Me.txtSupplierName.Text.Trim()
                _objData.ContactPerson1 = Me.txtContactPerson1.Text.Trim()

                _objData.ContactPerson2 = Me.txtContactPerson2.Text.Trim()
                _objData.Designation = Me.txtDesignation.Text.Trim()

                _objData.Address1 = Me.txtAddress1.Text.Trim()
                _objData.Address2 = Me.txtAddress2.Text.Trim()

                _objData.Address3 = Me.txtAddress3.Text.Trim()
                _objData.CNICNo = Me.txtCNICNo.Text.Trim()

                _objData.CountryId = Me.ddlCountry.SelectedValue
                _objData.CityID = Me.ddlCity.SelectedValue

                makeMobNumber()
                makePhoneNumber()

                _objData.PhoneNo = Me.txtPhoneNo.Text.Trim()
                _objData.MobileNo = Me.txtMobileNo.Text.Trim()

                _objData.FaxNo = Me.txtFaxNo.Text.Trim()
                _objData.StateId = Me.ddlState.SelectedValue

                _objData.CountryCode = Me.txtCountryCode.Text.Trim()
                _objData.PostalCode = Me.txtPostalCode.Text.Trim()

                _objData.BusinessNatureID = IIf(DropDownListBusinessNature.SelectedValue = "-1", 0, DropDownListBusinessNature.SelectedValue)
                _objData.URL = Me.txtURL.Text

                _objData.SupplierOverGroupID = IIf(DropDownListSupplierOverGroup.SelectedValue = "-1", 0, DropDownListSupplierOverGroup.SelectedValue)

                _objData.NTN_Status = IIf(ddlNTNStatus.SelectedValue = "-1", 0, ddlNTNStatus.SelectedValue)
                _objData.STN_Status = IIf(ddlSTNStatus.SelectedValue = "-1", 0, ddlSTNStatus.SelectedValue)

                _objData.Property_ID = AppUtility.GetEmployeeBranchID
                _objData.Company_ID = AppUtility.SelectedCompanyID

                _objData.Email = Me.txtEmail.Text.Trim()
                _objData.SecondaryEmail = Me.txtSecondaryEmail.Text.Trim()

                makeNTNNumber()
                ''Financial Information
                _objData.NTRNo = Me.txtNTRNo.Text
                _objData.SalesTaxNo = Me.txtSalesTaxNo.Text.Trim()


                _objData.TaxExemptCertificateNo = Me.txtTECertificateNo.Text
                If Me.txtTEExpiryDate.Text = "" Then
                    _objData.TaxExemptExpiryDate = Nothing  'SqlDateTime.Null
                Else
                    _objData.TaxExemptExpiryDate = GetDate(Me.txtTEExpiryDate.Text)
                End If

                _objData.TaxExempt = IIf(Me.chkTaxExempt.Checked = True, 1, 0)
                _objData.Registration_Status_ID = IIf(ddlResgistrationStatusID.SelectedValue = "-1", 0, ddlResgistrationStatusID.SelectedValue)

                _objData.Vendor_Type_ID = IIf(ddlVendorTypeID.SelectedValue = "-1", 0, ddlVendorTypeID.SelectedValue)
                _objData.CreditTermID = IIf(Me.CredittermList.SelectedValue = "-1", 0, Me.CredittermList.SelectedValue)

                If Me.ValidityDate.Text = "" Then
                    _objData.ValidityDate = Nothing
                Else
                    _objData.ValidityDate = GetDate(Me.ValidityDate.Text)
                End If
                _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                ''Banking Information
                _objData.BankId = Me.ddlBank.SelectedValue
                _objData.BranchName = Me.txtBranch_Name.Text.Trim()

                _objData.Branch_Code = Me.txtBranchCode.Text.Trim()
                _objData.Account_Number = Me.txtAccountNumber.Text.Trim()

                _objData.Branch_Address = Me.txtBranchAddress.Text.Trim()
                _objData.Branch_Contact_No = Me.txtBranchNo.Text.Trim()

                _objData.BranchCityId = Me.ddlBranchCity.SelectedValue
                _objData.IBAN = Me.txtIBAN.Text.Trim()

                ''AuditFields

                _objData.CreatedByID = User.Identity.Name.Trim()

                ''Enable Save Mode
                _objData.IsSaveMode = False
                _objData.IsDraftMode = True

                Dim rstCheckValidation = _objData.CheckValidations(_objData.NTRNo, _objData.CNICNo, Convert.ToString(Request.QueryString("OperationMode")), CType(Request.QueryString("SUPPID"), Integer), _objData.Email)

                If rstCheckValidation.IsSuccessful And txtApprovals.Text <> "Send Back To Initiator" And txtApprovals.Text <> "Disapprove" Then

                    If rstCheckValidation.ResultSet.Tables(0).Rows.Count > 0 Then

                        If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "1" Then
                            lblError.Text = "Provided National Tax Number is already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                            showHideAllButtons(True)
                            Exit Sub
                        End If

                        If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "2" Then
                            lblError.Text = "Provided CNIC Number already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                            showHideAllButtons(True)
                            Exit Sub
                        End If

                        If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "3" Then
                            lblError.Text = "Provided Email already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                            showHideAllButtons(True)
                            Exit Sub
                        End If
                    End If

                End If

                Dim _RetVal = _objData.InsertRecord(CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable))

                If _RetVal.IsSuccessful Then

                    RoutingReason = 24
                    Activity_Type_ID = SETUP_ACTIVITY_TYPES.SaveAsDraft

                    Dim InsertProcurementActivitiesRecord = _objData.InsertProcurementSystemActivitiesRecord(User.Identity.Name, _RetVal.Identity, FormID, Activity_Type_ID, Convert.ToInt32(AppUtility.GetEmployeeID), "Save as Draft: " + txtSendingReason.Text.Trim(), "E", RoutingReason)

                    Dim rst2 As Result = _objData.GetSPTransactionID(_RetVal.Identity, "SP")
                    Dim strTransactionID As String
                    If rst2.IsSuccessful = True Then

                        strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                        Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                        path += IIf(companyid = 1, "PSL/SupplierAttachment", "HHL/SupplierAttachment")
                        Dim line As String = ViewState("str")
                        Dim arr As New List(Of String)
                        Dim i As Integer = 0
                        Dim attachmentdetailid As Integer = 0
                        For Each ExistingFileName In line.Split(",")
                            If ExistingFileName <> "" Then

                                Dim NewfileName As String = String.Concat(strTransactionID & "-" & ExistingFileName)
                                Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                If TheFile.Exists Then
                                    File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                End If
                                i = i + 1

                            End If
                        Next

                    End If

                    RemoveSession()
                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + Convert.ToString(rst2.ResultSet.Tables(0).Rows(0)(0)) + " has been saved as draft successfully.'); window.location.href='/Supplier/Transaction/SupplierRequestList.aspx'", True)
                    Display.Visible = False
                    DisplayApprovalButtons.Visible = False

                End If
            Else
                showHideAllButtons(True)
            End If
        End If

        If Request.QueryString("OperationMode") = "Edit" Then

            Page.Validate()

            If Page.IsValid = True Then

                If CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString) Then
                    lblError.Text = "Please add a attachment to continue."
                    btnSaveasDraft.Visible = False
                    showHideAllButtons(True)
                    Return
                End If

                If (getSupplier(Me.txtSupplierName.Text, Request.QueryString("OperationMode"), txtTransactionID.Text) = False) Then
                    lblError.Text = "Supplier already exists."
                    showHideAllButtons(True)
                    Exit Sub
                End If

                If (Me.User_IDTextBox.Text <> String.Empty) Then
                    If (getSupplierUserId(Me.User_IDTextBox.Text, Request.QueryString("OperationMode"), txtTransactionID.Text)) = False Then
                        lblError.Text = "User ID already exists."
                        showHideAllButtons(True)
                        Exit Sub
                    End If
                End If

                PopulateBusinessObject(Me._objData)

                ''Supplier Information
                _objData.RequestForProperty = Me.txtBranch.Text.Trim()
                _objData.SupplierRequestMasterID = Me.txtSupplierRequestMasterID.Text.Trim()
                _objData.SupplierID = Me.txtSupplierID.Text.Trim()
                _objData.TransactionID = Me.txtTransactionID.Text.Trim()
                _objData.Jaggaer_Code = Me.txtJaggaerCode.Text.Trim()
                _objData.Companies = Me.txtCompany.Text

                User_IDTextBox.Text = Regex.Replace(User_IDTextBox.Text.Trim, "\s+", "")
                _objData.UserID = User_IDTextBox.Text.Trim

                _objData.Vendor_Category_ID = IIf(ddlVendorCategoryID.SelectedValue = "-1", 0, ddlVendorCategoryID.SelectedValue)
                _objData.SupplierType = IIf(ddlSupplierType.SelectedValue = "-1", 2, ddlSupplierType.SelectedValue)

                _objData.SupplierName = Me.txtSupplierName.Text.Trim()
                _objData.ContactPerson1 = Me.txtContactPerson1.Text.Trim()

                _objData.ContactPerson2 = Me.txtContactPerson2.Text.Trim()
                _objData.Designation = Me.txtDesignation.Text.Trim()

                _objData.Address1 = Me.txtAddress1.Text.Trim()
                _objData.Address2 = Me.txtAddress2.Text.Trim()

                _objData.Address3 = Me.txtAddress3.Text.Trim()
                _objData.CNICNo = Me.txtCNICNo.Text.Trim()

                _objData.CountryId = Me.ddlCountry.SelectedValue
                _objData.CityID = Me.ddlCity.SelectedValue

                makeMobNumber()
                makePhoneNumber()

                _objData.PhoneNo = Me.txtPhoneNo.Text.Trim()
                _objData.MobileNo = Me.txtMobileNo.Text.Trim()

                _objData.FaxNo = Me.txtFaxNo.Text.Trim()
                _objData.StateId = Me.ddlState.SelectedValue

                _objData.CountryCode = Me.txtCountryCode.Text.Trim()
                _objData.PostalCode = Me.txtPostalCode.Text.Trim()

                _objData.BusinessNatureID = IIf(DropDownListBusinessNature.SelectedValue = "-1", 0, DropDownListBusinessNature.SelectedValue)
                _objData.URL = Me.txtURL.Text

                _objData.SupplierOverGroupID = IIf(DropDownListSupplierOverGroup.SelectedValue = "-1", 0, DropDownListSupplierOverGroup.SelectedValue)

                _objData.NTN_Status = IIf(ddlNTNStatus.SelectedValue = "-1", 0, ddlNTNStatus.SelectedValue)
                _objData.STN_Status = IIf(ddlSTNStatus.SelectedValue = "-1", 0, ddlSTNStatus.SelectedValue)

                _objData.Property_ID = AppUtility.GetEmployeeBranchID
                _objData.Company_ID = AppUtility.SelectedCompanyID

                _objData.Email = Me.txtEmail.Text.Trim()
                _objData.SecondaryEmail = Me.txtSecondaryEmail.Text.Trim()

                makeNTNNumber()
                ''Financial Information
                _objData.NTRNo = Me.txtNTRNo.Text
                _objData.SalesTaxNo = Me.txtSalesTaxNo.Text.Trim()

                _objData.TaxExemptCertificateNo = Me.txtTECertificateNo.Text

                If Me.txtTEExpiryDate.Text = "" Then
                    _objData.TaxExemptExpiryDate = Nothing  'SqlDateTime.Null
                Else
                    _objData.TaxExemptExpiryDate = GetDate(Me.txtTEExpiryDate.Text)
                End If

                _objData.TaxExempt = IIf(Me.chkTaxExempt.Checked = True, 1, 0)
                _objData.Registration_Status_ID = IIf(ddlResgistrationStatusID.SelectedValue = "", 0, ddlResgistrationStatusID.SelectedValue)

                _objData.Vendor_Type_ID = IIf(ddlVendorTypeID.SelectedValue = "-1", 0, ddlVendorTypeID.SelectedValue)
                _objData.CreditTermID = IIf(Me.CredittermList.SelectedValue = "-1", 0, Me.CredittermList.SelectedValue)

                If Me.ValidityDate.Text = "" Then
                    _objData.ValidityDate = Nothing
                Else
                    _objData.ValidityDate = GetDate(Me.ValidityDate.Text)
                End If
                _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

                ''Banking Information
                _objData.BankId = Me.ddlBank.SelectedValue
                _objData.BranchName = Me.txtBranch_Name.Text.Trim()

                _objData.Branch_Code = Me.txtBranchCode.Text.Trim()
                _objData.Account_Number = Me.txtAccountNumber.Text.Trim()

                _objData.Branch_Address = Me.txtBranchAddress.Text.Trim()
                _objData.Branch_Contact_No = Me.txtBranchNo.Text.Trim()

                _objData.BranchCityId = Me.ddlBranchCity.SelectedValue
                _objData.IBAN = Me.txtIBAN.Text.Trim()

                ''AuditFields

                _objData.ModifiedByID = User.Identity.Name.Trim()

                ''Enable Save Mode
                _objData.IsSaveMode = False
                _objData.IsDraftMode = True

                Dim rstCheckValidation = _objData.CheckValidations(_objData.NTRNo, _objData.CNICNo, Convert.ToString(Request.QueryString("OperationMode")), CType(Request.QueryString("SUPPID"), Integer), _objData.Email)

                If rstCheckValidation.IsSuccessful And txtApprovals.Text <> "Send Back To Initiator" And txtApprovals.Text <> "Disapprove" Then

                    If rstCheckValidation.ResultSet.Tables(0).Rows.Count > 0 Then

                        If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "1" Then
                            lblError.Text = "Provided National Tax Number is already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                            showHideAllButtons(True)
                            Exit Sub
                        End If

                        If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "2" Then
                            lblError.Text = "Provided CNIC Number already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                            showHideAllButtons(True)
                            Exit Sub
                        End If

                        If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "3" Then
                            lblError.Text = "Provided Email already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                            showHideAllButtons(True)
                            Exit Sub
                        End If
                    End If

                End If

                Dim rstCheckUserinWorkflow = _objData.GetExistsUserInApprovalWorkflowSetup(lbl_Property_ID.Text, AppUtility.GetEmployeeID, txtSupplierRequestMasterID.Text, User.Identity.Name)

                If User.Identity.Name = ViewState("PreparedByID").ToString And rstCheckUserinWorkflow.ResultSet.Tables(1).Rows(0)("forupdate") = 1 Then '' Resubmit by Initiator For Versioning

                    Dim rst2 As Result = _objData.GetSPTransactionID(_objData.SupplierRequestMasterID, "SP")
                    Dim strTransactionID As String
                    If rst2.IsSuccessful = True Then

                        strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                        Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                        path += IIf(companyid = 1, "PSL/SupplierAttachment", "HHL/SupplierAttachment")
                        Dim line As String = ViewState("str")
                        Dim arr As New List(Of String)
                        Dim i As Integer = 0
                        Dim attachmentdetailid As Integer = 0
                        For Each ExistingFileName In line.Split(",")
                            If ExistingFileName <> "" Then

                                Dim NewfileName As String = String.Concat(strTransactionID & "-" & ExistingFileName)
                                Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                If TheFile.Exists Then
                                    File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                End If
                                i = i + 1

                            End If
                        Next

                    End If

                    Dim UpdateAsDraft = _objData.UpdateAsDraft(CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable))

                    If UpdateAsDraft.IsSuccessful Then '' SP Update Creator

                        RoutingReason = 24
                        Activity_Type_ID = SETUP_ACTIVITY_TYPES.SaveAsDraft

                        Dim InsertProcurementActivitiesRecord = _objData.InsertProcurementSystemActivitiesRecord(User.Identity.Name, txtSupplierRequestMasterID.Text.Trim(), FormID, Activity_Type_ID, Convert.ToInt32(AppUtility.GetEmployeeID), "Save as Draft: " + txtSendingReason.Text.Trim(), "E", RoutingReason)

                        RemoveSession()

                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + Convert.ToString(txtTransactionID.Text) + " has been saved as draft successfully.'); window.location.href='/Supplier/Transaction/SupplierRequestList.aspx'", True)
                        Display.Visible = False
                        DisplayApprovalButtons.Visible = False

                        Return
                    Else
                        Me.lblError.Visible = True
                        Me.lblError.Text = UpdateAsDraft.Message
                        showHideAllButtons(True)
                        Return
                    End If
                End If
            Else
                showHideAllButtons(True)
            End If
        End If
    End Sub
    Private Function getSupplier(ByVal _SupplierName As String, ByVal OperationMode As String, ByVal Transaction_Id As String) As Boolean
        Dim _myTable As Result
        Try
            _myTable = _objData.getSupplier(txtSupplierName.Text, OperationMode, Transaction_Id)
            If _myTable.ResultSet.Tables(0).Rows.Count > 0 Then
                Return False
            Else
                Return True
            End If
            Return False
        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try
    End Function

    Private Function getSupplierUserId(ByVal _SupplierUserId As String, ByVal OperationMode As String, ByVal Transaction_Id As String) As Boolean
        Dim _myTable As Result
        Try
            _myTable = _objData.getSupplierUserId(_SupplierUserId, OperationMode, Transaction_Id)
            If _myTable.ResultSet.Tables(0).Rows.Count > 0 Then
                Return False
            Else
                Return True
            End If
            Return False
        Catch ex As Exception
            lblError.Text = ex.ToString
            showHideAllButtons(True)
        End Try
    End Function
    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        Response.Redirect("MasterSupplierSetup.aspx?OperationMode=Add")
    End Sub
    Protected Sub btnFind_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        ViewState("startRowIndex") = 0
        ViewState("currentPageNumber") = 0
        LoadData()
    End Sub
    Protected Sub gvDistributor_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim dt As DataTable = CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable)
        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()
        Session(txtTransactionID.Text.Trim + "DistributorDetailTable") = dt
        ''setting the session value for the comma separated id's
        Dim ids As String = ""
        If dt.Rows.Count > 0 Then
            For index = 0 To dt.Rows.Count - 1
                ids += dt.Rows(index)("Distributor_ID").ToString()
                If Not index = dt.Rows.Count - 1 Then
                    ids += ","
                End If

            Next
        End If
        ViewState("DISTRIB") = ids
        Me.LoadDistributorDetail(dt)
    End Sub
    Protected Sub btnSearchItem_Click(sender As Object, e As EventArgs)

        If Not String.IsNullOrWhiteSpace(txtDistributorSearch.Text) Then

            lblError.Text = Nothing

            For Each gvr As GridViewRow In gvDistributor.Rows

                Dim lblDistributorID As Label = DirectCast(gvr.FindControl("lblDistributorID"), Label)

                If lblDistributorID.Text <> String.Empty Then
                    If ViewState("DISTRIB").ToString().Contains(hdnDistributorSearch.Value) Then
                        lblError.Text = "Distributor already exists."
                        showHideAllButtons(True)
                        Return
                    End If
                End If

                If Not String.IsNullOrWhiteSpace(lblDistributorID.Text) Then

                    ViewState("DISTRIB") += String.Concat(",", hdnDistributorSearch.Value)

                    Dim rst1 As Result = _objData.GET_SELECTED_DISTRIBUTOR_LIST(ViewState("DISTRIB"), txtSupplierRequestMasterID.Text)

                    txtDistributorSearch.Text = String.Empty
                    hdnDistributorSearch.Value = String.Empty

                    Session(txtTransactionID.Text.Trim + "DistributorDetailTable") = rst1.ResultSet.Tables(0)

                    LoadDistributorDetail(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"))
                    Exit For
                Else

                    ViewState("DISTRIB") += String.Concat(",", hdnDistributorSearch.Value)

                    Dim rst1 As Result = _objData.GET_SELECTED_DISTRIBUTOR_LIST(ViewState("DISTRIB"), txtSupplierRequestMasterID.Text)
                    Session(txtTransactionID.Text.Trim + "DistributorDetailTable") = rst1.ResultSet.Tables(0)
                    txtDistributorSearch.Text = String.Empty
                    hdnDistributorSearch.Value = String.Empty

                    LoadDistributorDetail(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"))

                    Exit For
                End If

            Next

        End If

    End Sub
    'Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged

    '    Dim rst As New Result

    '    btnSave.Text = "Update"
    '    Dim row As GridViewRow = GridView1.SelectedRow
    '    Me.txtSupplierID.Text = row.Cells(1).Text
    '    Me.txtSupplierName.Text = row.Cells(2).Text

    '    Me.txtContactPerson1.Text = row.Cells(3).Text.Trim
    '    Me.txtContactPerson2.Text = row.Cells(4).Text.Trim
    '    Me.txtDesignation.Text = row.Cells(5).Text.Trim
    '    Me.txtCNICNo.Text = row.Cells(6).Text.Trim

    '    Me.txtAddress1.Text = row.Cells(7).Text.Trim
    '    Me.txtAddress2.Text = row.Cells(8).Text.Trim
    '    Me.txtAddress3.Text = row.Cells(9).Text.Trim
    '    Me.ddlCity.SelectedValue = row.Cells(38).Text.Trim

    '    Me.txtPhoneNo.Text = row.Cells(13).Text.Trim
    '    Me.txtFaxNo.Text = row.Cells(14).Text.Trim
    '    Me.txtMobileNo.Text = row.Cells(15).Text.Trim
    '    Me.txtEmail.Text = row.Cells(16).Text.Trim
    '    Me.txtPostalCode.Text = row.Cells(17).Text.Trim

    '    Me.txtURL.Text = row.Cells(18).Text.Trim
    '    Me.txtNTRNo.Text = row.Cells(19).Text.Trim
    '    Me.txtSalesTaxNo.Text = row.Cells(20).Text.Trim

    '    Me.DropDownListBusinessNature.SelectedValue = row.Cells(36).Text.Trim ''end me
    '    Me.ddlSupplierType.SelectedValue = row.Cells(39).Text

    '    Me.chkTaxExempt.Checked = IIf(row.Cells(25).Text = "Yes", True, False)
    '    Me.txtTECertificateNo.Text = row.Cells(23).Text.Trim
    '    Me.txtTEExpiryDate.Text = row.Cells(24).Text.Trim

    '    Me.chkIsActive.Checked = IIf(row.Cells(33).Text = "Yes", True, False)

    '    Me.ddlVendorCategoryID.SelectedValue = IIf(row.Cells(40).Text.Trim() <> "0", row.Cells(40).Text.Trim, "")
    '    Me.ddlVendorTypeID.SelectedValue = IIf(row.Cells(39).Text.Trim() <> "0", row.Cells(39).Text.Trim, "") ''row.Cells(29).Text.Trim
    '    Me.ddlResgistrationStatusID.SelectedValue = IIf(row.Cells(37).Text.Trim() <> "0", row.Cells(37).Text.Trim, "") '' row.Cells(31).Text.Trim
    '    Me.User_IDTextBox.Text = row.Cells(31).Text.Trim.ToLower()
    '    Me.CredittermList.SelectedValue = IIf(row.Cells(35).Text.Trim() <> "0", row.Cells(35).Text.Trim, "") 'row.Cells(34).Text.Trim
    '    Me.ValidityDate.Text = String.Format("{0:yyyy-MM-dd}", row.Cells(30).Text.Trim)

    '    If String.IsNullOrWhiteSpace(User_IDTextBox.Text.Trim.ToLower()) Then

    '        User_IDTextBox.Enabled = True

    '        lblPassword.Visible = True
    '        lblConfirmPassword.Visible = True
    '        txtPassword.Visible = True
    '        txtConfirmPassword.Visible = True
    '        spnlblpassword.Visible = True
    '        spnconfirmpassword.Visible = True
    '    Else

    '        User_IDTextBox.Enabled = False

    '        lblPassword.Visible = False
    '        lblConfirmPassword.Visible = False
    '        txtPassword.Visible = False
    '        txtConfirmPassword.Visible = False
    '        spnlblpassword.Visible = False
    '        spnconfirmpassword.Visible = False
    '    End If

    '    rst = _objData.SelectCompanyRecord(1, row.Cells(31).Text.Trim)

    '    Dim values As List(Of String) = New List(Of String)()

    '    For Value As Integer = 0 To 1

    '        Dim a = rst.ResultSet.Tables(0).Rows(Value).Item(2)
    '        If a = 1 Then
    '            values.Add(rst.ResultSet.Tables(0).Rows(Value).Item(1))
    '            cblCustomerList.Items(Value).Selected = True
    '        Else
    '            cblCustomerList.Items(Value).Selected = False
    '        End If
    '    Next
    '    Dim str As String = String.Join(",", values.ToArray())
    '    txtCompany.Text = str


    '    If row.Cells(34).Text IsNot Nothing And row.Cells(34).Text <> "" Then
    '        If (File.Exists(Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & row.Cells(34).Text))) Then
    '            imgImage.ImageUrl() = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & row.Cells(33).Text
    '        Else
    '            imgImage.ImageUrl() = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & "default.png"
    '        End If
    '    Else
    '        imgImage.ImageUrl() = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & "default.png"
    '    End If
    '    Me.FillgvDetails(txtSupplierID.Text)
    '    Me.FillDistributorsDetails(txtSupplierID.Text)

    'End Sub
    Function CreateUser(ByVal UserID As String, ByVal Password As String, ByVal FullName As String, ByVal Email As String, ByVal CompanyID As Integer, ByVal IsActive As Boolean) As Boolean
        Dim newUser As MembershipUser = Nothing
        Try
            Dim myProfile As ProfileCommon
            Dim Status As MembershipCreateStatus
            Dim strRole As String = String.Empty
            newUser = Membership.CreateUser(UserID, Password, Email, Nothing, Nothing, IsActive, Status)
            If newUser Is Nothing Then
                'Error Registering User
                Me.lblError.Text = GetErrorMessage(Status)
                Me.lblError.ForeColor = System.Drawing.Color.Red
                Return False
            Else
                Roles.AddUserToRole(newUser.UserName, "EFinancial")
                Roles.AddUserToRole(newUser.UserName, "Procurement")
                Roles.AddUserToRole(newUser.UserName, "PMS")
                Roles.AddUserToRole(newUser.UserName, "Inventory")
                Roles.AddUserToRole(newUser.UserName, "Invoicing")
                Roles.AddUserToRole(newUser.UserName, "HRM")
                'Roles.AddUserToRole(newUser.UserName, "SAASAdmin")
                myProfile = CType(ProfileCommon.Create(newUser.UserName, True), ProfileCommon)
                'Default Membership Properties for All Users
                myProfile.Member.UserName = newUser.UserName
                myProfile.Member.RoleName = "EFinancial,Procurement,PMS,Inventory,Invoicing,HRM"
                myProfile.Member.IsActive = IsActive
                myProfile.Member.Email = Email
                myProfile.Member.User_Type = "E"
                'FOR ALL USERS
                myProfile.PersonalInfo.DisplayName = FullName
                myProfile.PersonalInfo.CompanyID = CompanyID
                myProfile.Save()
                Return True
            End If
        Catch exM As MembershipCreateUserException
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
            Return False
        Catch exP As Exception
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
            Return False
        End Try
    End Function
    Function CreateUserSupplier(ByVal UserID As String, ByVal Password As String, ByVal FullName As String, ByVal Email As String, ByVal CompanyID As Integer, ByVal IsActive As Boolean) As Boolean
        Dim newUser As MembershipUser = Nothing
        Try
            Dim myProfile As ProfileCommon
            Dim Status As MembershipCreateStatus
            Dim strRole As String = String.Empty
            newUser = Membership.CreateUser(UserID, Password, Email, Nothing, Nothing, IsActive, Status)
            If newUser Is Nothing Then
                'Error Registering User
                Me.lblError.Text = GetErrorMessage(Status)
                Me.lblError.ForeColor = System.Drawing.Color.Red
                Return False
            Else
                Roles.AddUserToRole(newUser.UserName, "EFinancial")
                Roles.AddUserToRole(newUser.UserName, "Procurement")
                Roles.AddUserToRole(newUser.UserName, "PMS")
                Roles.AddUserToRole(newUser.UserName, "Inventory")
                Roles.AddUserToRole(newUser.UserName, "Invoicing")
                Roles.AddUserToRole(newUser.UserName, "HRM")
                'Roles.AddUserToRole(newUser.UserName, "SAASAdmin")
                myProfile = CType(ProfileCommon.Create(newUser.UserName, True), ProfileCommon)
                'Default Membership Properties for All Users
                myProfile.Member.UserName = newUser.UserName
                myProfile.Member.RoleName = "EFinancial,Procurement,PMS,Inventory,Invoicing,HRM"
                myProfile.Member.IsActive = IsActive
                myProfile.Member.Email = Email
                myProfile.Member.User_Type = "S"
                'FOR ALL USERS
                myProfile.PersonalInfo.DisplayName = FullName
                myProfile.PersonalInfo.CompanyID = CompanyID
                myProfile.Save()
                Return True
            End If
        Catch exM As MembershipCreateUserException
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
            Return False
        Catch exP As Exception
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
            Return False
        End Try
    End Function
    Public Function GetErrorMessage(ByVal status As MembershipCreateStatus) As String
        Select Case status
            Case MembershipCreateStatus.DuplicateUserName
                Return "The User ID is already assigned, please enter a new User ID!"
            Case MembershipCreateStatus.DuplicateEmail
                Return "The Email Address is already assigned, please enter a new Email Address!"
            Case MembershipCreateStatus.InvalidPassword
                Return "The Password is invalid, please enter a valid password!"
            Case MembershipCreateStatus.InvalidEmail
                Return "The Email is invalid, please try again!"
            Case MembershipCreateStatus.InvalidAnswer
                Return "The password retrieval answer provided is invalid, please try again!"
            Case MembershipCreateStatus.InvalidQuestion
                Return "The password retrieval question provided is invalid, please try again!"
            Case MembershipCreateStatus.InvalidUserName
                Return "The User ID is invalid, please try again!"
            Case MembershipCreateStatus.ProviderError
                Return "The authentication provider returned an error. Please verify your entry and try again. If the problem persists, please contact your system administrator."
            Case MembershipCreateStatus.UserRejected
                Return "The user creation request has been canceled. Please verify your entry and try again. If the problem persists, please contact your system administrator."
            Case Else
                Return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator."
        End Select
    End Function
    Function CreateUser(ByVal UserID As String, ByVal Password As String, ByVal FullName As String, ByVal CompanyID As Integer, ByVal IsActive As Boolean, ByVal Email As String) As Boolean
        Dim newUser As MembershipUser = Nothing

        Dim myProfile As ProfileCommon
        Dim Status As MembershipCreateStatus
        Dim strRole As String = String.Empty

        newUser = Membership.CreateUser(UserID, Password, Email, Nothing, Nothing, IsActive, Status)
        If newUser Is Nothing Then
            'Error Registering User
            Me.lblError.Text = GetErrorMessage(Status)
            Me.lblError.ForeColor = System.Drawing.Color.Red
            Return False
        Else
            myProfile = CType(ProfileCommon.Create(newUser.UserName, True), ProfileCommon)
            'Default Membership Properties for All Users
            myProfile.Member.UserName = newUser.UserName
            myProfile.Member.RoleName = "Supplier"
            myProfile.Member.IsActive = IsActive
            myProfile.Member.Email = Email
            'FOR ALL USERS
            myProfile.PersonalInfo.DisplayName = FullName
            myProfile.PersonalInfo.CompanyID = CompanyID
            myProfile.Member.User_Type = "S"
            myProfile.Save()
            Return True
        End If

    End Function
    Protected Sub cblCustomerList_TextChanged(sender As Object, e As EventArgs)
        Dim values As List(Of String) = New List(Of String)()
        For crt = 0 To cblCustomerList.Items.Count - 1
            If cblCustomerList.Items(crt).Selected Then
                values.Add(cblCustomerList.Items(crt).Text)

            End If
        Next
        Dim str As String = String.Join(",", values.ToArray())
        txtCompany.Text = str
    End Sub
    Protected Sub gvSupplier_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        lblError.Text = String.Empty
        If e.CommandName.Equals("Add") Then
            Dim rfvAddress As RequiredFieldValidator = CType(Me.gvSupplier.FooterRow.FindControl("rfvAddress"), RequiredFieldValidator)
            rfvAddress.Enabled = True
            Dim rfvPhone As RequiredFieldValidator = CType(Me.gvSupplier.FooterRow.FindControl("rfvPhone"), RequiredFieldValidator)
            rfvPhone.Enabled = True
            Dim rfvCity As RequiredFieldValidator = CType(Me.gvSupplier.FooterRow.FindControl("rfvCity"), RequiredFieldValidator)
            rfvCity.Enabled = True
            Dim rfvProvince As RequiredFieldValidator = CType(Me.gvSupplier.FooterRow.FindControl("rfvProvince"), RequiredFieldValidator)
            rfvProvince.Enabled = True
            Dim rfvSalesTaxNo As RequiredFieldValidator = CType(Me.gvSupplier.FooterRow.FindControl("rfvSalesTaxNo"), RequiredFieldValidator)
            rfvSalesTaxNo.Enabled = True
            Dim txtAddress As TextBox = CType(Me.gvSupplier.FooterRow.FindControl("txtAddress"), TextBox)
            Dim txtPhone As TextBox = CType(Me.gvSupplier.FooterRow.FindControl("txtPhone"), TextBox)
            Dim txtCity As TextBox = CType(Me.gvSupplier.FooterRow.FindControl("txtCity"), TextBox)
            Dim ddlProvince As DropDownList = CType(Me.gvSupplier.FooterRow.FindControl("ddlProvince"), DropDownList)
            Dim txtSalesTaxNo As TextBox = CType(Me.gvSupplier.FooterRow.FindControl("txtSalesTaxNumber"), TextBox)
            Dim chkIsActive As CheckBox = CType(Me.gvSupplier.FooterRow.FindControl("chkIsActive"), CheckBox)

            Page.Validate("AddDetail")

            If Page.IsValid Then
                If gvSupplier.Rows.Count > 0 Then
                    Dim dt As DataTable = CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable)
                    If Me.gvSupplier.Rows(0).Visible = False Then
                        dt.Rows.Clear()
                    End If
                    Dim dr As DataRow = dt.NewRow()
                    dr("Supplier_ID") = txtSupplierID.Text
                    dr("Address") = txtAddress.Text
                    dr("Phone") = txtPhone.Text
                    dr("City") = txtCity.Text
                    dr("Province_ID") = ddlProvince.SelectedValue
                    dr("Province_Name") = ddlProvince.SelectedItem
                    dr("FED_Percentage") = Convert.ToDecimal(0)
                    dr("Sales_Tax_No") = txtSalesTaxNo.Text.ToString()
                    dr("Created_By_ID") = Convert.ToInt64(AppUtility.GetEmployeeID)
                    dr("Is_Active") = chkIsActive.Checked
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                    Session(txtTransactionID.Text.Trim + "SupplierDetailTable") = dt
                    gvSupplier.DataSource = dt
                    gvSupplier.DataBind()
                Else
                    lblError.Text = "Supplier delivery location details are required."
                End If
            End If
        End If
    End Sub
    Protected Sub gvSupplier_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        lblError.Text = String.Empty
        Dim editindex = e.RowIndex
        Dim rfvAddress As RequiredFieldValidator = CType(Me.gvSupplier.Rows(editindex).Cells(0).FindControl("rfvAddress2"), RequiredFieldValidator)
        rfvAddress.Enabled = True
        Dim rfvPhone As RequiredFieldValidator = CType(Me.gvSupplier.Rows(editindex).Cells(1).FindControl("rfvPhone2"), RequiredFieldValidator)
        rfvPhone.Enabled = True
        Dim rfvCity As RequiredFieldValidator = CType(Me.gvSupplier.Rows(editindex).Cells(2).FindControl("rfvCity2"), RequiredFieldValidator)
        rfvCity.Enabled = True
        Dim rfvProvince As RequiredFieldValidator = CType(Me.gvSupplier.Rows(editindex).Cells(3).FindControl("rfvProvince2"), RequiredFieldValidator)
        rfvProvince.Enabled = True
        Dim rfvSalesTaxNo2 As RequiredFieldValidator = CType(Me.gvSupplier.Rows(editindex).Cells(4).FindControl("rfvSalesTaxNo2"), RequiredFieldValidator)
        rfvSalesTaxNo2.Enabled = True

        Page.Validate("AddDetail")

        If Page.IsValid Then
            Dim updateindex = e.RowIndex
            Dim ddlProvince As DropDownList = TryCast(gvSupplier.Rows(updateindex).FindControl("ddlProvince"), DropDownList)
            Dim IsActive As Boolean = CType(Me.gvSupplier.Rows(updateindex).FindControl("chkIsActive2"), CheckBox).Checked
            If IsActive = False Then
                Dim rst As Result = _objData.CheckCatalogProvince(txtSupplierID.Text.ToString().Trim(), ddlProvince.SelectedValue.ToString().Trim())
                If rst.IsSuccessful And Not rst.ResultSet.Tables(0) Is Nothing And rst.ResultSet.Tables(0).Rows.Count > 0 Then
                    lblError.Visible = True
                    lblError.Text = "Please first remove the Province from Item Catalogue."
                    Exit Sub
                End If
            End If
            Dim dt As DataTable = CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable)

            dt.Rows(updateindex)("Address") = CType(Me.gvSupplier.Rows(updateindex).FindControl("txtAddress2"), TextBox).Text
            dt.Rows(updateindex)("Phone") = CType(Me.gvSupplier.Rows(updateindex).FindControl("txtPhone2"), TextBox).Text
            dt.Rows(updateindex)("City") = CType(Me.gvSupplier.Rows(updateindex).FindControl("txtCity2"), TextBox).Text
            dt.Rows(updateindex)("Province_ID") = ddlProvince.SelectedValue
            dt.Rows(updateindex)("Province_Name") = ddlProvince.SelectedItem
            dt.Rows(updateindex)("FED_Percentage") = Convert.ToDecimal(0)
            dt.Rows(updateindex)("Sales_Tax_No") = Convert.ToDecimal(CType(Me.gvSupplier.Rows(updateindex).FindControl("txtSalesTaxNumber2"), TextBox).Text.ToString())
            dt.Rows(updateindex)("Modified_By_ID") = Convert.ToInt64(AppUtility.GetEmployeeID)
            dt.Rows(updateindex)("Is_Active") = IsActive
            dt.AcceptChanges()
            Session(txtTransactionID.Text.Trim + "SupplierDetailTable") = dt
            Me.gvSupplier.EditIndex = -1
            Me.gvSupplier.DataSource = dt
            Me.gvSupplier.DataBind()
        End If
    End Sub
    Protected Sub gvSupplier_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        lblError.Text = String.Empty
        Dim dt As DataTable = CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable)
        Me.gvSupplier.EditIndex = -1
        Me.gvSupplier.DataSource = dt
        Me.gvSupplier.DataBind()
        Me.gvSupplier.FooterRow.Visible = True
    End Sub
    Protected Sub gvSupplier_RowEditing(sender As Object, e As GridViewEditEventArgs)
        lblError.Text = String.Empty
        Dim dt As DataTable = CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable)
        Dim editindex As Int32 = e.NewEditIndex
        Me.gvSupplier.EditIndex = editindex
        Me.gvSupplier.DataSource = dt
        Me.gvSupplier.DataBind()
        Dim ddlProvince As DropDownList = TryCast(gvSupplier.Rows(editindex).FindControl("ddlProvince"), DropDownList)
        ddlProvince.SelectedValue = dt.Rows(editindex)("Province_ID").ToString()

        ddlProvince.Enabled = False
        Me.gvSupplier.FooterRow.Visible = False
    End Sub
    Protected Sub btnRevision_Click(sender As Object, e As EventArgs)

        Page.Validate()

        showHideAllButtons(False)
        If Page.IsValid Then

            If CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString) Then
                lblError.Text = "Please add a attachment to continue."
                btnSaveasDraft.Visible = False
                showHideAllButtons(True)
                Return
            End If

            PopulateBusinessObject(Me._objData)

            ''Supplier Information
            _objData.RequestForProperty = Me.txtBranch.Text.Trim()
            _objData.SupplierRequestMasterID = Me.txtSupplierRequestMasterID.Text.Trim()
            _objData.SupplierID = Me.txtSupplierID.Text.Trim()
            _objData.TransactionID = Me.txtTransactionID.Text.Trim()
            _objData.Jaggaer_Code = Me.txtJaggaerCode.Text.Trim()
            _objData.Companies = Me.txtCompany.Text

            User_IDTextBox.Text = Regex.Replace(User_IDTextBox.Text.Trim, "\s+", "")
            _objData.UserID = User_IDTextBox.Text.Trim

            _objData.Vendor_Category_ID = IIf(ddlVendorCategoryID.SelectedValue = "-1", 0, ddlVendorCategoryID.SelectedValue)
            _objData.SupplierType = IIf(ddlSupplierType.SelectedValue = "-1", 2, ddlSupplierType.SelectedValue)

            _objData.SupplierName = Me.txtSupplierName.Text.Trim()
            _objData.ContactPerson1 = Me.txtContactPerson1.Text.Trim()

            _objData.ContactPerson2 = Me.txtContactPerson2.Text.Trim()
            _objData.Designation = Me.txtDesignation.Text.Trim()

            _objData.Address1 = Me.txtAddress1.Text.Trim()
            _objData.Address2 = Me.txtAddress2.Text.Trim()

            _objData.Address3 = Me.txtAddress3.Text.Trim()
            _objData.CNICNo = Me.txtCNICNo.Text.Trim()

            _objData.CountryId = Me.ddlCountry.SelectedValue
            _objData.CityID = Me.ddlCity.SelectedValue

            makeMobNumber()
            makePhoneNumber()

            _objData.PhoneNo = Me.txtPhoneNo.Text.Trim()
            _objData.MobileNo = Me.txtMobileNo.Text.Trim()

            _objData.FaxNo = Me.txtFaxNo.Text.Trim()
            _objData.StateId = Me.ddlState.SelectedValue

            _objData.CountryCode = Me.txtCountryCode.Text.Trim()
            _objData.PostalCode = Me.txtPostalCode.Text.Trim()

            _objData.BusinessNatureID = IIf(DropDownListBusinessNature.SelectedValue = "-1", 0, DropDownListBusinessNature.SelectedValue)
            _objData.URL = Me.txtURL.Text

            _objData.SupplierOverGroupID = IIf(DropDownListSupplierOverGroup.SelectedValue = "-1", 0, DropDownListSupplierOverGroup.SelectedValue)

            _objData.NTN_Status = IIf(ddlNTNStatus.SelectedValue = "-1", 0, ddlNTNStatus.SelectedValue)
            _objData.STN_Status = IIf(ddlSTNStatus.SelectedValue = "-1", 0, ddlSTNStatus.SelectedValue)

            _objData.Property_ID = AppUtility.GetEmployeeBranchID
            _objData.Company_ID = AppUtility.SelectedCompanyID

            _objData.Email = Me.txtEmail.Text.Trim()
            _objData.SecondaryEmail = Me.txtSecondaryEmail.Text.Trim()

            makeNTNNumber()
            ''Financial Information
            _objData.NTRNo = Me.txtNTRNo.Text
            _objData.SalesTaxNo = Me.txtSalesTaxNo.Text.Trim()

            _objData.TaxExemptCertificateNo = Me.txtTECertificateNo.Text

            If Me.txtTEExpiryDate.Text = "" Then
                _objData.TaxExemptExpiryDate = Nothing  'SqlDateTime.Null
            Else
                _objData.TaxExemptExpiryDate = GetDate(Me.txtTEExpiryDate.Text)
            End If

            _objData.TaxExempt = IIf(Me.chkTaxExempt.Checked = True, 1, 0)
            _objData.Registration_Status_ID = IIf(ddlResgistrationStatusID.SelectedValue = "", 0, ddlResgistrationStatusID.SelectedValue)

            _objData.Vendor_Type_ID = IIf(ddlVendorTypeID.SelectedValue = "-1", 0, ddlVendorTypeID.SelectedValue)
            _objData.CreditTermID = IIf(Me.CredittermList.SelectedValue = "-1", 0, Me.CredittermList.SelectedValue)

            If Me.ValidityDate.Text = "" Then
                _objData.ValidityDate = Nothing
            Else
                _objData.ValidityDate = GetDate(Me.ValidityDate.Text)
            End If
            _objData.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)

            ''Banking Information
            _objData.BankId = Me.ddlBank.SelectedValue
            _objData.BranchName = Me.txtBranch_Name.Text.Trim()

            _objData.Branch_Code = Me.txtBranchCode.Text.Trim()
            _objData.Account_Number = Me.txtAccountNumber.Text.Trim()

            _objData.Branch_Address = Me.txtBranchAddress.Text.Trim()
            _objData.Branch_Contact_No = Me.txtBranchNo.Text.Trim()

            _objData.BranchCityId = Me.ddlBranchCity.SelectedValue
            _objData.IBAN = Me.txtIBAN.Text.Trim()

            ''AuditFields

            _objData.ModifiedByID = User.Identity.Name.Trim()

            ''Enable Save Mode
            _objData.IsSaveMode = True
            _objData.IsDraftMode = False

            ' for duplication check
            Dim rstCheckValidation = _objData.CheckValidations(_objData.NTRNo, _objData.CNICNo, Convert.ToString(Request.QueryString("OperationMode")), CType(Request.QueryString("SUPPID"), Integer), _objData.Email)

            If rstCheckValidation.IsSuccessful And txtApprovals.Text <> "Send Back To Initiator" And txtApprovals.Text <> "Disapprove" Then

                If rstCheckValidation.ResultSet.Tables(0).Rows.Count > 0 Then

                    If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "1" Then
                        lblError.Text = "Provided National Tax Number is already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                        showHideAllButtons(True)
                        Exit Sub
                    End If

                    If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "2" Then
                        lblError.Text = "Provided CNIC Number already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                        showHideAllButtons(True)
                        Exit Sub
                    End If

                    If rstCheckValidation.ResultSet.Tables(0).Rows(0)("Result") = "3" Then
                        lblError.Text = "Provided Email already associated with Supplier " + Convert.ToString(rstCheckValidation.ResultSet.Tables(1).Rows(0)("Supplier_Name")) + ". Hence SR cannot be generated."
                        showHideAllButtons(True)
                        Exit Sub
                    End If
                End If

            End If

            Dim rstNextLevelUser = _objData.GetApprovalSequenceAftertheApproval(lbl_Property_ID.Text, User.Identity.Name, 1, Convert.ToInt32(AppUtility.SelectedCompanyID))

            If rstNextLevelUser.IsSuccessful Then

                If rstNextLevelUser.ResultSet.Tables(0).Rows.Count > 0 Then

                    txtSendTo.Text = rstNextLevelUser.ResultSet.Tables(0).Rows(0)(0).ToString()
                    EmailSentToName = rstNextLevelUser.ResultSet.Tables(0).Rows(0)(1).ToString()
                    EmailRole = "Approval 1"
                    PendingActionEmail = "Approval 1"
                    Routing = "for Approval 1"
                    RoutingReason = 1
                    Activity_Type_ID = SETUP_ACTIVITY_TYPES.Prepared

                Else
                    lblError.Text = "Next level approval authority of Supplier Request is not defined in SP Workflow Setup, please contact Helpdesk to proceed further."
                    showHideAllButtons(True)
                    Return
                End If

            End If

            Dim rst2 As Result = _objData.GetSPTransactionID(_objData.SupplierRequestMasterID, "SP")
            Dim strTransactionID As String
            If rst2.IsSuccessful = True Then

                strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                path += IIf(companyid = 1, "PSL/SupplierAttachment", "HHL/SupplierAttachment")
                Dim line As String = ViewState("str")
                Dim arr As New List(Of String)
                Dim i As Integer = 0
                Dim attachmentdetailid As Integer = 0
                For Each ExistingFileName In line.Split(",")
                    If ExistingFileName <> "" Then

                        Dim NewfileName As String = String.Concat(strTransactionID & "-" & ExistingFileName)
                        Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                        If TheFile.Exists Then
                            File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                        End If
                        i = i + 1

                    End If
                Next

            End If

            Dim Revision = _objData.UpdateRecordVersion(CType(Session(txtTransactionID.Text.Trim + "SupplierDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "DistributorDetailTable"), DataTable), CType(Session(txtTransactionID.Text.Trim + "SupplierAttachmentDetailTable"), DataTable))

            If Revision.IsSuccessful Then '' SP Update Creator

                Dim UnUpdateLastApproved = _objData.UpdateUnApprovedLastApproved()

                Dim InsertProcurementActivitiesRecord = _objData.InsertProcurementSystemActivitiesRecord(User.Identity.Name, txtSupplierRequestMasterID.Text.Trim(), FormID, Activity_Type_ID, txtSendTo.Text, "Revision: " + txtSendingReason.Text.Trim(), "E", RoutingReason)

                sendMail(txtTransactionID.Text.Trim(), txtSupplierName.Text, lbl_Property_Name.Text, "C", ApprovalActionTxt, False)
                RemoveSession()

                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been revised successfully and sent to " + rstNextLevelUser.ResultSet.Tables(0).Rows(0)(1).ToString() + " " + Routing + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
                Display.Visible = False
                DisplayApprovalButtons.Visible = False

                Return
            Else
                Me.lblError.Visible = True
                Me.lblError.Text = Revision.Message
                showHideAllButtons(True)
                Return
            End If

        Else
            showHideAllButtons(True)
        End If

    End Sub
    Protected Sub chkAll_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim isAllChecked As Boolean = True
        For Each item As ListItem In cblBranch.Items
            If (chkAll.Checked = False) Then
                isAllChecked = False
                txtBranch.Text = String.Empty
                Dim values As List(Of String) = New List(Of String)
                For Each cbitem As ListItem In cblBranch.Items
                    cbitem.Selected = chkAll.Checked
                    values.Add(cbitem.Text.Trim())
                Next
                Exit For
            ElseIf (chkAll.Checked = True) Then
                Dim values As List(Of String) = New List(Of String)
                For Each cbitem As ListItem In cblBranch.Items
                    cbitem.Selected = chkAll.Checked
                    values.Add(cbitem.Text.Trim())
                Next
                isAllChecked = True
                txtBranch.Text = String.Join(",", values.ToArray)
                Exit For
            End If

        Next
        chkAll.Checked = isAllChecked
    End Sub
    Protected Sub cblBranch_TextChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim isAllChecked As Boolean = True
        Dim values As List(Of String) = New List(Of String)
        For Each lst As ListItem In cblBranch.Items
            If (lst.Selected = True) Then
                values.Add(lst.Text)
            End If

            If (lst.Selected = False) Then
                isAllChecked = False
            End If

        Next
        txtBranch.Text = String.Join(",", values.ToArray)
        chkAll.Checked = isAllChecked

    End Sub

#End Region

#Region "Web Method"

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetDistrubutorsName(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable
        dt = Nothing

        Dim dv As DataView
        dv = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("Distrubutors"), DataTable)

        If (Not (dt) Is Nothing) Then

            dv = dt.Copy().DefaultView
            dv.RowFilter = "Supplier_Name LIKE '%" + prefixText + "%' "
            dv.Sort = "Supplier_Name ASC"

            Dim c As String = prefixText
            Dim index As Integer = 0

            For Each dvr As DataRowView In dv

                If (index <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Supplier_Request_Master_ID").ToString + " | " + dvr("Supplier_Name").ToString, dvr("Supplier_Request_Master_ID").ToString()))
                    index = (index + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

    End Function

#End Region

#Region "SP Work Flow Approval Settings"

    Protected Function Approval1_ddlIsApproved1_SelectedValue_1() As Boolean '' For First Approval

        txtSendTo.Text = User.Identity.Name
        Routing = " for Supplier Portal Approval 2"
        PendingActionEmail = "Approval 2"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Supplier Request"
        RoutingReason = 2
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Approved1
        ddlIsApproved1.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval1_ddlIsApproved1_SelectedValue_2() As Boolean '' For First Approval Sent to Initiator
        Dim rst As Result

        Routing = " Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        RoutingReason = 10
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.SentBacked
        ddlIsApproved1.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.SentBackForInitiator(Request.QueryString("SUPPID"), User.Identity.Name, ddlPreparedBy.SelectedValue, "Send Back to Initiator: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text, lbl_Property_ID.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False

        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If

    End Function
    Protected Function Approval1_ddlIsApproved1_SelectedValue_3() As Boolean '' For First Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        PendingActionEmail = "Cancelled SP"
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Cancelled
        ddlIsApproved1.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.UpdateStatusForCancelSupplier(Request.QueryString("SUPPID"), User.Identity.Name, "Disapproved: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text, lbl_Property_ID.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If
    End Function

    Protected Function Approval2_ddlIsApproved2_SelectedValue_1() As Boolean '' For Second Approval

        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Supplier Request"
        Routing = " for Supplier Portal Approval 3"
        PendingActionEmail = "Approval 3"
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Approved2
        RoutingReason = 3
        ddlIsddlApproval2.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval2_ddlIsApproved2_SelectedValue_2() As Boolean '' For Second Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = " Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        EmailRole = "Supplier Request"
        RoutingReason = 10
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.SentBacked
        ddlIsddlApproval2.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.SentBackForInitiator(Request.QueryString("SUPPID"), User.Identity.Name, ddlPreparedBy.SelectedValue, "Send Back to Initiator: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text, lbl_Property_ID.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If

    End Function
    Protected Function Approval2_ddlIsApproved2_SelectedValue_3() As Boolean '' For Second Approval Cancelled
        Dim rst As Result

        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Cancelled
        PendingActionEmail = "Cancelled SP"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        ddlIsddlApproval2.SelectedValue = "0"
        rst = Me._objData.UpdateStatusForCancelSupplier(Request.QueryString("SUPPID"), User.Identity.Name, "Disapproved: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text, lbl_Property_ID.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If
    End Function

    Protected Function Approval3_ddlIsApproved3_SelectedValue_1() As Boolean '' For Third Approval

        txtSendTo.Text = User.Identity.Name
        Routing = " for Supplier Portal Approval 4"
        PendingActionEmail = "Approval 4"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Supplier Request"
        RoutingReason = 4
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Approved3
        ddlIsddlApproval3.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval3_ddlIsApproved3_SelectedValue_2() As Boolean '' For Third Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = " Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        EmailRole = "Supplier Request"
        RoutingReason = 10
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.SentBacked
        ddlIsddlApproval2.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.SentBackForInitiator(Request.QueryString("SUPPID"), User.Identity.Name, ddlPreparedBy.SelectedValue, "Send Back to Initiator: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            RemoveSession()
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text.Trim(), lbl_Property_ID.Text, "U", Sentbackfromapprovalauthority, False)
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If

    End Function
    Protected Function Approval3_ddlIsApproved3_SelectedValue_3() As Boolean '' For Third Approval Cancelled
        Dim rst As Result

        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        PendingActionEmail = "Cancelled SP"
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Cancelled
        ddlIsddlApproval2.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.UpdateStatusForCancelSupplier(Request.QueryString("SUPPID"), User.Identity.Name, "Disapproved: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text.Trim(), lbl_Property_ID.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If
    End Function

    Protected Function Approval4_ddlIsApproved4_SelectedValue_1() As Boolean '' For Four Approval

        Routing = " for Supplier Portal Approval 5"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Supplier Request"
        RoutingReason = 5
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Approved4
        ddlIsddlApproval4.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval4_ddlIsApproved4_SelectedValue_2() As Boolean '' For Four Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = " Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        EmailRole = "Supplier Request"
        RoutingReason = 10
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.SentBacked
        ddlIsddlApproval4.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.SentBackForInitiator(Request.QueryString("SUPPID"), User.Identity.Name, ddlPreparedBy.SelectedValue, "Send Back to Initiator: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text.Trim(), lbl_Property_ID.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()

            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If

    End Function
    Protected Function Approval4_ddlIsApproved4_SelectedValue_3() As Boolean '' For Four Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Cancelled
        PendingActionEmail = "Cancelled SP"
        ddlIsddlApproval4.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.UpdateStatusForCancelSupplier(Request.QueryString("SUPPID"), User.Identity.Name, "Disapproved: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text.Trim(), lbl_Property_ID.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If
    End Function

    Protected Function Approval5_ddlIsApproved5_SelectedValue_1() As Boolean '' For Fifth Approval

        txtSendTo.Text = User.Identity.Name
        Routing = " for Supplier Portal Approval 6"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Supplier Request"
        RoutingReason = 6
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Approved5
        ddlIsddlApproval5.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval5_ddlIsApproved5_SelectedValue_2() As Boolean '' For Fifth Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = " Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Supplier Request"
        PendingActionEmail = "Modification"
        RoutingReason = 10
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.SentBacked
        ddlIsddlApproval5.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.SentBackForInitiator(Request.QueryString("SUPPID"), User.Identity.Name, ddlPreparedBy.SelectedValue, "Send Back to Initiator: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text.Trim(), lbl_Property_ID.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If

    End Function
    Protected Function Approval5_ddlIsApproved5_SelectedValue_3() As Boolean '' For Fifth Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Cancelled
        PendingActionEmail = "Cancelled SP"
        ddlIsddlApproval5.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.UpdateStatusForCancelSupplier(Request.QueryString("SUPPID"), User.Identity.Name, "Disapproved: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text.Trim(), lbl_Property_ID.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If
    End Function

    Protected Function Approval6_ddlIsApproved6_SelectedValue_1() As Boolean '' For six Approval

        txtSendTo.Text = User.Identity.Name
        Routing = " for Supplier Portal Approval 7"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Supplier Request"
        RoutingReason = 7
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Approved6
        ddlIsddlApproval6.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval6_ddlIsApproved6_SelectedValue_2() As Boolean '' For six Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = " Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Supplier Request"
        PendingActionEmail = "Modification"
        RoutingReason = 10
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.SentBacked
        ddlIsddlApproval6.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.SentBackForInitiator(Request.QueryString("SUPPID"), User.Identity.Name, ddlPreparedBy.SelectedValue, "Send Back to Initiator: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text.Trim(), lbl_Property_ID.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If

    End Function
    Protected Function Approval6_ddlIsApproved6_SelectedValue_3() As Boolean '' For six Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = SETUP_ACTIVITY_TYPES.Cancelled
        PendingActionEmail = "Cancelled SP"
        ddlIsddlApproval6.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me._objData.UpdateStatusForCancelSupplier(Request.QueryString("SUPPID"), User.Identity.Name, "Disapproved: " + txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtSupplierName.Text.Trim(), lbl_Property_ID.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Supplier Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../Supplier/Transaction/SupplierRequestList.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            showHideAllButtons(True)
            Return True
        End If
    End Function

#End Region

#Region "EnableNDisableApproval"

    Private Sub EnableNDisableApproval_1()
        Me.ddlApproved1By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved1Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved1By.Visible = True
        Me.ddlApproved1By.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlApproved1By.Visible = True

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproved1.Visible = False
        Else
            Me.ddlIsApproved1.Visible = True
        End If

        Me.ddlIsApproved1.Enabled = False
        Me.lblApprovedBy1.Visible = True
        Me.ApprovalSequence_1.Text = 1
        Me.txthdnApprovalSequence.Text = "Approval1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
    End Sub
    Private Sub EnableNDisableApproval_2()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval2.Visible = False
        Else
            Me.ddlIsddlApproval2.Visible = True
        End If

        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved2Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved2By.Visible = True
        Me.lblApproval2Df.Visible = True
        Me.ApprovalSequence_1.Text = 2
        Me.txthdnApprovalSequence.Text = "Approval2"
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False
    End Sub
    Private Sub EnableNDisableApproval_3()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval3.Visible = False
        Else
            Me.ddlIsddlApproval3.Visible = True
        End If

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved3Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ApprovalSequence_1.Text = 3
        Me.txthdnApprovalSequence.Text = "Approval3"

        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False
    End Sub
    Private Sub EnableNDisableApproval_4()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval4.Visible = False
        Else
            Me.ddlIsddlApproval4.Visible = True
        End If

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved4Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ApprovalSequence_1.Text = 4
        Me.txthdnApprovalSequence.Text = "Approval4"
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False
    End Sub
    Private Sub EnableNDisableApproval_5()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ddlIsddlApproval4.Visible = True
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval5.Visible = False
        Else
            Me.ddlIsddlApproval5.Visible = True
        End If

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved5Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5CorpHOD.Visible = True
        Me.ApprovalSequence_1.Text = 5
        Me.txthdnApprovalSequence.Text = "Approval5"
        Me.ddlIsddlApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False
    End Sub
    Private Sub EnableNDisableApproval_6()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ddlIsddlApproval4.Visible = True
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5CorpHOD.Visible = True
        Me.ddlIsddlApproval5.Visible = True
        Me.ddlIsddlApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval6.Visible = False
        Else
            Me.ddlIsddlApproval6.Visible = True
        End If

        Me.ddlApproved6By.Visible = True
        Me.ddlApproved6By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved6Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved6By.Enabled = False
        Me.lblApproval6VPOPS.Visible = True
        Me.ApprovalSequence_1.Text = 6
        Me.txthdnApprovalSequence.Text = "Approval6"
        Me.ddlIsddlApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False
    End Sub

#End Region

#Region "PhoneNumbersConversions"
    Sub makePhoneNumber()
        If Not String.IsNullOrEmpty(txtPhoneNo1.Text.Trim()) Then
            txtPhoneNo.Text = txtPhoneNo1.Text.Trim() + txtPhoneNo2.Text.Trim()
        Else
            txtPhoneNo.Text = ""
        End If
    End Sub
    Sub makeMobNumber()
        If Not String.IsNullOrEmpty(txtPhoneNo1.Text.Trim()) Then
            txtMobileNo.Text = txtMobileNo1.Text.Trim() + txtMobileNo2.Text.Trim()
        Else
            txtMobileNo.Text = ""
        End If
    End Sub
    Sub splitPhoneNumber()
        If Not String.IsNullOrEmpty(txtPhoneNo.Text.Trim()) Then
            If txtPhoneNo.Text.Trim().Length > 4 Then
                txtPhoneNo1.Text = txtPhoneNo.Text.Trim().Substring(0, 4)
                txtPhoneNo2.Text = txtPhoneNo.Text.Trim().Substring(4, txtPhoneNo.Text.Trim().Length - 4)
            Else
                txtPhoneNo1.Text = txtPhoneNo.Text.Trim()
            End If
        End If
    End Sub
    Sub splitMobNumber()
        If Not String.IsNullOrEmpty(txtMobileNo.Text.Trim()) Then
            If txtMobileNo.Text.Trim().Length > 4 Then
                txtMobileNo1.Text = txtMobileNo.Text.Trim().Substring(0, 4)
                txtMobileNo2.Text = txtMobileNo.Text.Trim().Substring(4, txtMobileNo.Text.Trim().Length - 4)
            Else
                txtMobileNo1.Text = txtMobileNo.Text.Trim()
            End If
        End If
    End Sub
    Sub makeNTNNumber()
        If Not String.IsNullOrEmpty(txtNTRNo1.Text.Trim()) Then
            txtNTRNo.Text = txtNTRNo1.Text.Trim() + txtNTRNo2.Text.Trim()
        Else
            txtNTRNo.Text = ""
        End If
    End Sub
    Sub splitNTNNumber()
        If Not String.IsNullOrEmpty(txtNTRNo.Text.Trim()) Then
            If txtNTRNo.Text.Trim().Length > 7 Then
                txtNTRNo1.Text = txtNTRNo.Text.Trim().Substring(0, 7)
                txtNTRNo2.Text = txtNTRNo.Text.Trim().Substring(7, 1)
            Else
                txtNTRNo1.Text = txtNTRNo.Text.Trim()
            End If
        End If
    End Sub
    Sub showHideAllButtons(ByVal status As Boolean)
        UpdatePanel36.Visible = status
    End Sub
#End Region

End Class
