<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master"
    AutoEventWireup="true" CodeFile="ManageRecipe.aspx.cs" Inherits="Recipe_ManageRecipe" Theme="Main" %>

<asp:Content ID="Content1" ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <div class="content-header">
        <p>Recipe Costing</p>
    </div>
    <asp:UpdatePanel ID="udpRecipeCosting" runat="server">
        <ContentTemplate>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>





            <table class="tbl-content">
                <tr>
                    <td class="tdRight">
                          
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton ID="lblndetail" runat="server" Visible="false" ValidationGroup="false" OnClick="lblndetail_Click">Recipe Print</asp:LinkButton>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                          
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton  ID="lbtnRef" runat="server" Visible="false" ValidationGroup="false" OnClick="lbtnRef_Click">Detail Print</asp:LinkButton>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                 <%--<tr>
                    <td>
                         <asp:Label ID="Label1" runat="server" text="Detail"></asp:Label>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton ID="lbtnref" runat="server" Visible="false" ValidationGroup="false" OnClick="lbtnRef_Click">Print </asp:LinkButton>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>--%>

                <tr>
                    <td colspan="4">
                        <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                                <asp:HiddenField ID="hdnRecipeID" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>

                    <asp:Label ID="lblAvgUnitPrice" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblBaseUnit" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblCostOfPercent" runat="server" Visible="false"></asp:Label>

                    <asp:Label ID="lblProperty_ID" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="LblDepartment_ID" runat="server" Visible="false"></asp:Label>

                    <td class="tdRight">
                        <asp:Label ID="lblPropertyID" runat="server" Text="Property"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="txtProperty_ID" runat="server"></asp:Label>
                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="txtDepartment" runat="server"></asp:Label>
                    </td>
                     
                </tr>
                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblRecipe" runat="server"> Recipe Title<span class="error">*</span> </asp:Label>
                    </td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtRecipe" runat="server" Width="110%"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvRecipe" runat="server" InitialValue="" ValidationGroup="Add" CssClass="error" ErrorMessage="Recipe is required."
                                    ControlToValidate="txtRecipe"></asp:RequiredFieldValidator>
                            </td>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <td class="tdRight">
                        <asp:Label ID="lblCUISINE" runat="server"> Recipe Cuisine <span class="error">*</span></asp:Label>
                    </td>
                    <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                        <ContentTemplate>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtCUISINE" runat="server" AutoPostBack="true"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="txtCUISINE_AutoCompleteExtender" runat="server"
                                    ServiceMethod="GetRecipeCuisenList" TargetControlID="txtCUISINE"
                                    CompletionListElementID="AutoCompleteMyElement2"
                                    CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true"
                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass"
                                    CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30"
                                    OnClientItemSelected="SelectedRecipeSuicenID"
                                    UseContextKey="true">
                                </asp:AutoCompleteExtender>
                                <asp:RequiredFieldValidator ID="rfvCUISINE" runat="server" ValidationGroup="Add" CssClass="error" ErrorMessage="Cuisen is required."
                                    ControlToValidate="txtCUISINE">*</asp:RequiredFieldValidator>
                                <asp:HiddenField ID="hdncusineID" runat="server" Value="" />
                                <div id="AutoCompleteMyElement2"></div>
                            </td>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                    <td class="tdRight">
                        <asp:Label ID="lblRecipecategory" runat="server">Recipe Category <span class="error">*</span></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlRecipeCategory" runat="server" AutoPostBack="true" Visible="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvRecipeCategory" runat="server" InitialValue="" ValidationGroup="Add" CssClass="error" ErrorMessage="Recipe category is required."
                            ControlToValidate="ddlRecipeCategory"></asp:RequiredFieldValidator>
                    </td>


                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblRecipeNo" runat="server">Recipe No. <span class="error">*</span></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtRecipeNo" runat="server" Enabled="false"></asp:TextBox>
                    </td>
                    <td class="tdRight">
                        <asp:Label ID="lblCalcNetWeight" runat="server" Text="">Calc. Net Weight <span class="error">*</span></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtCalcNetWeight" runat="server" ReadOnly="true" Enabled="false" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbCalcNetWeight" runat="server" TargetControlID="txtCalcNetWeight" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">
                        <asp:Label ID="lblSalePrice" runat="server" Text="Sale Price"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtSalePrice" runat="server" SkinID="small-textboxNumeric" OnTextChanged="txtSalePrice_TextChanged" AutoPostBack="true"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteSalePrice" runat="server" TargetControlID="txtSalePrice" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblRecipeGroup" runat="server" Text="">Recipe Group <span class="error">*</span></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlRecipeGroup" runat="server" AutoPostBack="true" Visible="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvRecipeGroup" runat="server" InitialValue="" ValidationGroup="Add" CssClass="error" ErrorMessage="Recipe group is required."
                            ControlToValidate="ddlRecipeGroup"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">
                        <asp:Label ID="lblCalWeightNet" runat="server" Text="Calc. Weight/Port."></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtCalWeightNet" runat="server" SkinID="small-textboxNumeric" Enabled="false"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteCalWeightNet" runat="server" TargetControlID="txtCalWeightNet" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lblCOS" runat="server" Text="COS"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtCos" runat="server" SkinID="small-textboxNumeric" Enabled="false"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteCos" runat="server" TargetControlID="txtCos" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lblNet" runat="server" Text="Net" Visible="false"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtNet" runat="server" Visible="false"></asp:TextBox>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblMajorGroup" runat="server" Text="Major Group"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtMajorGroup" runat="server"></asp:TextBox>

                        <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server"
                            ServiceMethod="GetMajorGroupList" TargetControlID="txtMajorGroup"
                            CompletionListElementID="AutoCompleteMyElement3"
                            CompletionInterval="0" EnableCaching="True"
                            MinimumPrefixLength="1" FirstRowSelected="true"
                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass"
                            CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30"
                            OnClientItemSelected="SelectedmajorGroupID"
                            UseContextKey="true">
                        </asp:AutoCompleteExtender>

                        <asp:HiddenField ID="hdnRecipeGroup" runat="server" Value="" />
                        <div id="AutoCompleteMyElement3"></div>

                    </td>
                    <td class="tdRight">
                        <asp:Label ID="lblProdLoss" runat="server" Text="Production Loss %"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtProductionLoss" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>
                        <%--<asp:FilteredTextBoxExtender ID="fteProductionloss" runat="server" TargetControlID="txtProductionLoss" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>--%>
                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lblCosPer" runat="server" Text="COS % "></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtCostPr" Enabled="false" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteCostperce" runat="server" TargetControlID="txtCostPr" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblReciptYield" runat="server" Text="">Recipe Yields <span class="error">*</span></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtRecipeYield" runat="server" SkinID="small-textboxNumeric" OnTextChanged="txtRecipeYield_TextChanged" AutoPostBack="true"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvRecipeYield" runat="server" ValidationGroup="Add" CssClass="error" ErrorMessage="Recipe Yields is required."
                            ControlToValidate="txtRecipeYield"></asp:RequiredFieldValidator>
                        <asp:FilteredTextBoxExtender ID="rfetxtRecipeYield" runat="server" TargetControlID="txtRecipeYield" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                    </td>


                    <td>
                        <asp:DropDownList ID="ddlUOM" runat="server" AutoPostBack="true" Visible="true" Width="80px" SkinID="WithOutJquery" OnSelectedIndexChanged="ddlUOM_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight"></td>

                    <td class="tdRight">
                        <asp:Label ID="lblCM" runat="server" Text="CM"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtCM" runat="server" SkinID="small-textboxNumeric" AutoPostBack="true" Enabled="false"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteCM" runat="server" TargetControlID="txtCM" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>

                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblPortionSize" runat="server" Text="Portion Size"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtPortionSize" runat="server" Enabled="false" SkinID="small-textboxNumeric" OnTextChanged="txtPortionSize_TextChanged" AutoPostBack="true"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftePortionSize" runat="server" TargetControlID="txtPortionSize" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                    </td>

                    <td>
                        <asp:DropDownList ID="ddlPortionSizeUOM" runat="server" AutoPostBack="true" Visible="true" Width="80px" SkinID="WithOutJquery" OnSelectedIndexChanged="ddlPortionSizeUOM_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="lblUnoMSize" runat="server" Visible="false"></asp:TextBox>
                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lblCmper" runat="server" Text="CM %"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtCmper" Enabled="false" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteCMPercent" runat="server" TargetControlID="txtCmper" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblNoofPortion" runat="server" Text="No. of Portions"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtnoofPortion" runat="server" Enabled="false" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftenoofPortion" runat="server" TargetControlID="txtnoofPortion" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">
                        <asp:Label ID="lblWeightPort" runat="server" Text="Weight/Port."></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtWeightPort" runat="server" ReadOnly="true" Enabled="false" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteWeightPort" runat="server" TargetControlID="txtWeightPort" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                    </td>

                    <td class="tdRight">Active
                    </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                    </td>
                </tr>

                <tr>

                    <td class="tdRight">
                        <asp:Label ID="lblProdArticle" runat="server" Text="Production Article" Visible="false"></asp:Label>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtProdArticle" runat="server" AutoPostBack="true" Visible="false"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server"
                            ServiceMethod="GetProdArticleList" TargetControlID="txtProdArticle"
                            CompletionListElementID="AutoCompleteMyElement4"
                            CompletionInterval="0" EnableCaching="True"
                            MinimumPrefixLength="1" FirstRowSelected="true"
                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass"
                            CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30"
                            OnClientItemSelected="SelectedProductionArticleID"
                            UseContextKey="true">
                        </asp:AutoCompleteExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="error" ErrorMessage="Cuisen is required."
                            ControlToValidate="txtProdArticle">*</asp:RequiredFieldValidator>
                        <asp:HiddenField ID="hdnProductItem_ID" runat="server" Value="" />
                        <div id="AutoCompleteMyElement4 "></div>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Instruction Steps
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox Width="278%" Height="180%" ID="txtCommentsMaster" runat="server" TextMode="MultiLine" Rows="2"></asp:TextBox>
                    </td>
                    <td>

                    </td>
                    <td>

                    </td>
                    <td class="tdRight">
                    </td>
                    
                    <td class="tdRight">

                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <asp:HyperLink ID="hypImgEmployee" runat="server" ToolTip="Blank user" Style="display: inline-block; border-radius: 3px; overflow: hidden;">
                                    <asp:Image
                                        ID="imgItem"
                                        ClientIDMode="Static"
                                        ImageUrl="~/Images/CatalogImgs/default.png"
                                        
                                        Style="height: 120px; width: 120px; border-width: 0px; margin:-2px 69px 1px 1px"
                                        runat="server" />
                                </asp:HyperLink>
                                <asp:Panel ID="PnPOPUPMain" runat="server" Style="position: relative;">
                                    <asp:FileUpload ID="FpEmployeePic" ToolTip="Provide JPG or PNG format." runat="server" Style="padding: 2px; position: relative; width: 120px; opacity: 0; z-index: 2;margin:0px 70px 0px 7px" onchange="preview(this);" />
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
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnSave" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>



                    <td class="tdLeft">
                        <asp:RadioButton ID="rdbArticle" Text="Article" runat="server" GroupName="A"
                            AutoPostBack="True" Visible="false" />
                        <asp:RadioButton ID="rdbrecipe" Text="Recipe" runat="server" GroupName="A"
                            AutoPostBack="True" Visible="false" />
                    </td>
                </tr>
            </table>

            <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                <ContentTemplate>
                    <ajaxToolkit:CollapsiblePanelExtender ID="CollapsiblePanelExtender1" runat="server"
                        CollapseControlID="pnlCollapsible_RecipeDetail" ExpandControlID="pnlCollapsible_RecipeDetail"
                        TargetControlID="pnlSourceDetail" ImageControlID="ImgSourceDetail" Enabled="true"
                        ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                    </ajaxToolkit:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_RecipeDetail" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="ImgSourceDetail" runat="server" ImageAlign="AbsMiddle" />
                            <span style="position: relative; left: 5px;">Ingredient Detail</span>
                            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnlSourceDetail" runat="server">
                        <div style="margin-bottom: 10px; height: 250px; overflow-y: scroll; overflow-x: hidden">
                            <table>
                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblItemGroup" Text="" runat="server">Item Group </asp:Label>
                                    </td>

                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtItemGroup" runat="server" AutoPostBack="true" OnTextChanged="txtItemGroup_TextChanged"></asp:TextBox>
                                        <asp:AutoCompleteExtender ID="AutoCompleteExtender3" runat="server"
                                            ServiceMethod="GetItemGroupList" TargetControlID="txtItemGroup"
                                            CompletionListElementID="AutoCompleteMyElement5"
                                            CompletionInterval="0" EnableCaching="True"
                                            MinimumPrefixLength="1" FirstRowSelected="true"
                                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass"
                                            CompletionListCssClass="CompletionListCssClass"
                                            CompletionSetCount="30"
                                            OnClientItemSelected="SelectedItemGroupID"
                                            UseContextKey="true">
                                        </asp:AutoCompleteExtender>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" CssClass="error" ErrorMessage="Cuisen is required."
                                            ControlToValidate="txtItemGroup">*</asp:RequiredFieldValidator>--%>
                                        <asp:HiddenField ID="hdnItemGroup" runat="server" Value="" />
                                        <div id="AutoCompleteMyElement5 "></div>
                                    </td>
                                    <td style="width: 10%"></td>
                                    <td class="tdLeft">
                                        <asp:Label ID="lblArticle" Text="" runat="server">Item / Article Name <span class="error">*</span></asp:Label>
                                    </td>

                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtArticalList" runat="server" AutoPostBack="true" OnTextChanged="txtArticalList_TextChanged"></asp:TextBox>
                                        <asp:Label ID="lblUnitOfMeasurement" runat="server"></asp:Label>
                                        <asp:AutoCompleteExtender ID="AutoCompleteMyElement6" runat="server"
                                            ServiceMethod="GetArticleList" TargetControlID="txtArticalList"
                                            CompletionListElementID="AutoCompleteMyElement6"
                                            CompletionInterval="0" EnableCaching="True"
                                            MinimumPrefixLength="1" FirstRowSelected="true"
                                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass"
                                            CompletionListCssClass="CompletionListCssClass"
                                            CompletionSetCount="30"
                                            OnClientItemSelected="SelectedArticleListID"
                                            UseContextKey="true">
                                        </asp:AutoCompleteExtender>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" CssClass="error" ErrorMessage="Cuisen is required."
                                            ControlToValidate="txtArticalList">*</asp:RequiredFieldValidator>
                                        <asp:HiddenField ID="hdnArticleLIst" runat="server" Value="" />
                                        <div id="AutoCompleteMyElement6 "></div>
                                    </td>

                                    <%--  <td>
                                        <asp:TextBox ID="txtDecArticle" TextMode="MultiLine" runat="server"></asp:TextBox>

                                    </td>--%>
                                </tr>
                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblQty" Text="" runat="server">POT Qty <span class="error">*</span></asp:Label>
                                    </td>

                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtPotQty" runat="server" SkinID="small-textboxNumeric" OnTextChanged="txtPotQty_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftbPOtQty" runat="server" TargetControlID="txtPotQty" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                                    </td>
                                    <td style="width: 15%"></td>
                                    <td class="tdRight">
                                        <asp:Label ID="lblStndPortion" Text="" runat="server">Stand. Portion <span class="error">*</span></asp:Label>
                                    </td>

                                    <td class="tdLeft">
                                        <asp:DropDownList ID="ddlStandPortion" AutoPostBack="true" runat="server" SkinID="WithOutJquery" Visible="true" OnSelectedIndexChanged="ddlStandPortion_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>

                                </tr>
                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblWeight" Text="Weight" runat="server"></asp:Label>
                                    </td>

                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtWeight" runat="server" SkinID="small-textboxNumeric" Enabled="false"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="drftxtWeight" runat="server" TargetControlID="txtWeight" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                                    </td>
                                    <td style="width: 10%"></td>
                                    <td class="tdRight">
                                        <asp:Label ID="lblCostOfSale" Text="COS" runat="server"></asp:Label>
                                    </td>
                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtCostFOSale" runat="server" SkinID="small-textboxNumeric" Enabled="false"></asp:TextBox>
                                        <asp:TextBox ID="txtSaleofCost" runat="server" SkinID="small-textboxNumeric" Enabled="false" Visible="false"></asp:TextBox>
                                    </td>
                                </tr>

                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblLoss" Text="Loss" runat="server"></asp:Label>
                                    </td>

                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtLoss" runat="server" SkinID="small-textboxNumeric" AutoPostBack="true" OnTextChanged="txtLoss_TextChanged"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftetxtLoss" runat="server" TargetControlID="txtLoss" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                                    </td>

                                    <td class="tdRight">
                                        <asp:TextBox ID="txtlossPercent" Visible="false" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>
                                        <%--<asp:FilteredTextBoxExtender ID="ftetxtlossPercent" runat="server" TargetControlID="txtlossPercent" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblActQty" Text="Actual Quantity" runat="server"></asp:Label>
                                    </td>
                                    <td class="tdLeft">

                                        <asp:TextBox ID="txtActualQty" runat="server" SkinID="small-textboxNumeric" Enabled="false"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftbtxtActualQty" runat="server" TargetControlID="txtActualQty" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>

                                    </td>

                                </tr>
                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblComment" Text="Comments" runat="server"></asp:Label>
                                    </td>
                                    <td class="tdLeft">
                                        <asp:TextBox ID="txtComments" Width="310%" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <table style="width: 100%">
                            <tr>
                                <td style="text-align: center;">

                                    <asp:Button ID="btnAddRecipe" AccessKey="S" ValidationGroup="ValidateCompany" runat="server"
                                        Text="Add" OnClick="btnAddRecipe_Click"></asp:Button>

                                </td>
                            </tr>
                        </table>

                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>

            <div class="gridscroll">
                <asp:GridView ID="gvRecipe" SkinID="WithOutPaging" DataKeyNames="Item_ID" AutoGenerateColumns="false"
                    EmptyDataText="No Data Found!" runat="server"
                    AllowPaging="false" AllowSorting="false" OnRowDeleting="gvRecipe_RowDeleting" Visible="true">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnDelItem" runat="server" CausesValidation="false" Text="Delete" CommandName="Delete"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Item_Group_Name" HeaderText="Item Group" />
                        <asp:BoundField DataField="Item_ID" HeaderText="Item ID" />
                        <asp:BoundField DataField="Item_Name" HeaderText="Item / Article Name" />
                        <asp:BoundField DataField="POT_Quantity" HeaderText="POT Quantity" />
                        <asp:BoundField DataField="UOM" HeaderText="Stand. Portion" />
                        <asp:BoundField DataField="Weight" HeaderText="Weight" />

                        <asp:BoundField DataField="Loss_Percentage" HeaderText="Loss" />
                        <asp:BoundField DataField="Actual_Quantity" HeaderText="Actual Quantity" />

                        <asp:BoundField DataField="BaseUnit" HeaderText="Base Unit" />
                        <asp:BoundField DataField="AvgUnitPrice" HeaderText="Avg Unit Price" />
                        <asp:BoundField DataField="Cost_of_Sale" HeaderText="COS" />
                        <asp:BoundField DataField="CostOfPercent" HeaderText="COS %" />

                    </Columns>
                </asp:GridView>
            </div>

            <table style="width: 100%">
                <tr>
                    <td style="text-align: center;">
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save"></asp:Button>
                        <%--<asp:Button ID="btnApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Approve" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>--%>
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />

        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">


        function SelectedProductionArticleID(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var hdnProductItem = document.getElementById('<% = hdnProductItem_ID.ClientID %>');
            hdnProductItem.value = evalue;
            var name = source._element.value.split('|');
            source._element.value = name[1].trim();
        }
        function SelectedRecipeSuicenID(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var hdnitemcode = document.getElementById('<% = hdncusineID.ClientID %>');
            hdnitemcode.value = evalue;
            var name = source._element.value.split('--');
            source._element.value = name[0].trim();
        }
        function SelectedmajorGroupID(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var hdnRecipeGroup = document.getElementById('<% = hdnRecipeGroup.ClientID %>');
            hdnRecipeGroup.value = evalue;
            var name = source._element.value.split('|');
            source._element.value = name[1].trim();
        }

        function SelectedItemGroupID(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var hdnitemcode = document.getElementById('<% = hdnItemGroup.ClientID %>');
            hdnitemcode.value = evalue.trim();
            var name = source._element.value.split('|');
            //hdnitemcode.value = name[0].trim();
            source._element.value = name[1].trim();
        }

        function SelectedArticleListID(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var hdnitemcode = document.getElementById('<% = hdnArticleLIst.ClientID %>');
            hdnitemcode.value = evalue;
            var name = source._element.value.split('|');
            source._element.value = name[1].trim();
        }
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


</asp:Content>
