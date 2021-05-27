<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" EnableEventValidation="true" ValidateRequest="true" ViewStateMode="Enabled"
    CodeFile="SetupItem.aspx.cs" Inherits="Inventory_Setups_SetupItem" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <script type="text/javascript">
        function preview(input) {
            if (input.files && input.files[0]) {
                let reader = new FileReader();

                reader.onload = function (e) {
                    $('#imgItem').attr('src', e.target.result);
                    console.log(e.target.result);

                }

                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>

    <asp:UpdatePanel ID="updtItem" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    Setup Item / Article
                </p>
            </div>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>
            <table class="tbl-content">
                <tr>
                    <td colspan="4">
                        <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Item Group Category <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlCategoryID" runat="server" OnSelectedIndexChanged="ddlCategoryID_SelectedIndexChanged" AutoPostBack="True" SkinID="Inventory"
                                    Width="250px">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvCategoryID" runat="server" CssClass="error" ValidationGroup="master" InitialValue=""
                                    ErrorMessage="Item Group Category is required." ControlToValidate="ddlCategoryID" EnableClientScript="False"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <td style="text-align: center" colspan="2" rowspan="6">
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <asp:HyperLink ID="hypImgEmployee" runat="server" ToolTip="Blank user" Style="display: inline-block; border-radius: 3px; overflow: hidden;">
                                                <asp:Image
                                                    ID="imgItem"
                                                    ClientIDMode="Static"
                                                    ImageUrl="~/Images/CatalogImgs/default.png"
                                                    OnClick="imbClearImage_Click"
                                                    Style="height: 120px; width: 120px; border-width: 0px;"
                                                    runat="server" />
                                            </asp:HyperLink>
                                           
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Panel ID="PnPOPUPMain" runat="server" Style="position: relative;">
                                                <asp:FileUpload ID="FpEmployeePic" ToolTip="Provide JPG or PNG format." runat="server" Style="padding: 2px; position: relative; width: 120px; opacity: 0; z-index: 2;" onchange="preview(this);" />
                                                <input type="button" value="Choose Image" style="position: absolute; width: 120px; left: 0; right: 0; margin: 0 auto; z-index: 0;">
                                                <asp:RegularExpressionValidator
                                                    ID="revEmployeePic"
                                                    runat="server"
                                                    ViewStateMode="Disabled"
                                                    ErrorMessage="Upload jpg and png files only."
                                                    ValidationExpression="^.+(.jpg|.png)$"
                                                    Style="color: Red; color: red; position: absolute; margin-left: 8px; display: inline; top: 28px; left: 0; visibility: hidden; right: 0;"
                                                    ControlToValidate="FpEmployeePic"
                                                    ValidationGroup="master"> </asp:RegularExpressionValidator>
                                            </asp:Panel>

                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnSave" />
                        </Triggers>
                    </asp:UpdatePanel>
                </tr>
                <tr>
                    <td class="tdRight">Fixed Asset Code &nbsp;
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtAssetCode" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Item ID <span class="error">*</span>
                    </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItemID" runat="server" MaxLength="50"></asp:TextBox>                                
                                <asp:RequiredFieldValidator ID="rfvItemID" runat="server" CssClass="error" ErrorMessage="Item ID is required."
                                    ControlToValidate="txtItemID" EnableClientScript="False" ValidationGroup="master">
                                </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Item / Article Name <span class="error">*</span>
                    </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItemName" runat="server" MaxLength="100"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvItemName" runat="server" ValidationGroup="master"
                                    CssClass="error" ErrorMessage="Item / Article Name is required." ControlToValidate="txtItemName"
                                    EnableClientScript="False">
                                </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight">Description
                    </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtDescription" runat="server" MaxLength="255"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Part No.
                    </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPartNo" runat="server" MaxLength="100"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td></td>
                    <td class="tdLeft">
                        <asp:Button Visible="false" ID="LnkBtnUploadPicture" runat="server" Style="outline: none;" Text="Upload Image"></asp:Button>
                        <asp:HiddenField ID="UploadImagePath" runat="server" />
                        <%--<asp:HiddenField ID="UploadImagePathEdit" runat="server" />--%>
                        <ajaxToolkit:ModalPopupExtender ID="MdPopupUploadPicture" BackgroundCssClass="modalBackground"
                            DropShadow="false" TargetControlID="LnkBtnUploadPicture" PopupControlID="PnPOPUPMain"
                            runat="server" CancelControlID="ImgClose">
                        </ajaxToolkit:ModalPopupExtender>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">UOM <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlMeasurementType" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvMeasurementType" ValidationGroup="master" Display="Dynamic" runat="server"
                                    SetFocusOnError="true" CssClass="error" ErrorMessage="Measurement Type is required."
                                    ControlToValidate="ddlMeasurementType" EnableClientScript="False"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Expenditure Type <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel355" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlExpenditureType" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvExpenseType" runat="server" ControlToValidate="ddlExpenditureType"
                                    ErrorMessage="Expenditure Type is required." CssClass="error" Display="Dynamic" ValidationGroup="master" EnableClientScript="False">
                                </asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Location
                    </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtlocation" runat="server" MaxLength="100"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Minimum Level
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel10" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMinimumLevel" runat="server" SkinID="small-textboxNumeric" MaxLength="5">0</asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtMinimumLevel"
                                    FilterType="Custom" ValidChars=".0123456789" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">COA Code
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="COA_Code" runat="server"></asp:TextBox>
                    </td>
                    <td class="tdRight">Maximum Level
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMaximumLevel" runat="server" MaxLength="5" SkinID="small-textboxNumeric">0
                                </asp:TextBox>
                                <asp:RegularExpressionValidator ID="revMaximumLevel" runat="server" ControlToValidate="txtMaximumLevel"
                                    CssClass="error" EnableClientScript="False" ErrorMessage="Only Numeric values allowed!"
                                    ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Custom"
                                    TargetControlID="txtMaximumLevel" ValidChars=".0123456789" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Reorder Level
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtReorderLevel" runat="server" MaxLength="5" SkinID="small-textboxNumeric">0</asp:TextBox>
                                <asp:RegularExpressionValidator ID="revReorderLevel" runat="server" ControlToValidate="txtReorderLevel"
                                    CssClass="error" EnableClientScript="False" ErrorMessage="Only Numeric values allowed!"
                                    ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Custom"
                                    TargetControlID="txtReorderLevel" ValidChars=".0123456789" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Item Type
                    </td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                            <ContentTemplate>
                                <asp:RadioButton ID="rbLocal" runat="server" Checked="True" CssClass="radio" GroupName="rbType"
                                    Text="Local" />
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rbImported" runat="server" CssClass="radio" GroupName="rbType"
                                    Text="Imported" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">Active
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:CheckBox ID="ckbIsActive" Checked="true" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Serialized
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel41" runat="server">
                            <ContentTemplate>
                                <asp:CheckBox ID="chkIsSerialized" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <tr style="display: none;">
                        <td class="tdRight">Employee Tagging
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkEmployeeTagging" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr>
                        <td class="tdRight">Technical Assessment Required
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="upTAR" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkTar" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdRight">Most Frequently Used
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkbx_mostfrequentitem" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdRight">Perishable
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkbx_IsPerishable" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdRight">Stock Item
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkStoreItem" Checked="true" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdCenter" colspan="4">
                            <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                                <ContentTemplate>
                                    <asp:ValidationSummary ID="vsSetupItem" runat="server" CssClass="error" ShowMessageBox="True"
                                        ShowSummary="false" Width="374px" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="master" OnClick="btnSave_Click" CssClass="Button"
                            Text="Save"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="Button" OnClick="btnReset_Click" Text="Reset"
                            CausesValidation="false"></asp:Button>

                    </td>
                </tr>
            </table>
            <table style="margin-left: 15px;">
                <tr>
                    <td class="tdRight">Item Group Category
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlCategoryFind" runat="server" SkinID="Inventory" Width="250px">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Item Name
                    </td>
                    <td>
                        <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                        <asp:Button ID="btnFind" AccessKey="F" runat="server" OnClick="btnFind_Click" CssClass="button" Text="View"></asp:Button>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <table>
        <tr>
            <td>
                <asp:Button ID="btnExport" Visible="false" runat="server" Text="Export"></asp:Button>
                <asp:Button ID="btnImport" Visible="false" runat="server" Text="Import"></asp:Button>
                <asp:FileUpload ID="fuCategory" Visible="false" runat="server" />
                <asp:HyperLink ID="HyperLink1" Visible="false" NavigateUrl="../InventoryCategoryDocs/ExcelFormatItem.xlsx"
                    Style="width: 25px; height: auto;" runat="server">Import Excel Template</asp:HyperLink>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">
                <asp:GridView SkinID="WithOutPaging" ID="GridView1" DataKeyNames="Item ID" AutoGenerateColumns="false"
                    OnDataBound="OnDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" AutoGenerateSelectButton="True"
                    EmptyDataText="No Data Found!" runat="server" Width="100%" AllowPaging="false" AllowSorting="False">
                    <Columns>
                        <asp:BoundField DataField="Category" HeaderText="Category" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                        <asp:BoundField DataField="AssetCode" HeaderText="Fixed Asset Code" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="Item Id" HeaderText="Item ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="Name" HeaderText="Item / Article Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                        <asp:BoundField DataField="Description" HeaderText="Description" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                        <asp:BoundField DataField="Part No." HeaderText="Part No." HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="Measurement Type" HeaderText="Units of Measurement" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="ExpenseName" HeaderText="Expenditure Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="Min Level" HeaderText="Minimum Level" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="Max Level" HeaderText="Maximum Level" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="Reorder Level" HeaderText="Reorder Level" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="Type" HeaderText="Item Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="Is_Serialized" HeaderText="Serialized" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />                        
                        <asp:BoundField DataField="MostFrequentItems" HeaderText="Most Frequently Used" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="IsPerishable" HeaderText="Perishable" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="Store_Item" HeaderText="Stock Item" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="Active" HeaderText="Active" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
            </div>

            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CommandName="First" OnCommand="ChangePage"
                    Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CommandName="Previous"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CommandName="Next" OnCommand="ChangePage"
                    Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CommandName="Last" OnCommand="ChangePage"
                    Visible="False" />
                <br />
                <br />
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
