<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RFQProjectList.aspx.cs"  Inherits="RFQ_Setups_RFQProject" EnableEventValidation="false" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Project List
        </p>
    </div>

      <table>
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="upError" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server"  CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
  </table>
    <br />
     <br />
     <br />
     <br />
    <table class="tbl-content" style="top:-78px;">
         <tr>
            <td class="tdRight" >
                Project Title
            </td>
            <td class="tdLeft" >
                <asp:UpdatePanel ID="upProjectTittle" runat="server" >
                    <ContentTemplate>
                        <asp:TextBox ID="txtProjectTitle" runat="server"  ></asp:TextBox>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table style="width: 100%; text-align: center; margin-top: -70px" >
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="UpButtons" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" CssClass="button"></asp:Button>
                        <asp:Button ID="btnCreateProject" AccessKey="S" runat="server" Text="Create" OnClick="btnCreateProject_Click" CssClass="button"></asp:Button>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <div>
       <asp:UpdatePanel ID="upGrid" runat="server" ChildrenAsTriggers="true">
            <ContentTemplate>
                <asp:GridView ID="gvList" SkinID="WithOutPaging" OnRowDataBound="gvList_RowDataBound" OnSelectedIndexChanged="gvList_SelectedIndexChanged"  AutoGenerateColumns="False" runat="server" EmptyDataText="No Data Found!">
                    <Columns>
                     <%-- <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                         <ItemTemplate>
    <%--                            <a href='<%# "RFQProject.aspx?OperationMode=Edit&ProjectID="+ Eval("Project_ID").ToString()%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Project_ID")%>);"
                                    target="_parent">View</a>--%>
                                  <%--<asp:LinkButton ID="lbView" OnCommand="lbView_Command" CommandArgument='<%# "" + DataBinder.Eval(Container.DataItem, "Project_ID").ToString() %>' 
                                                     runat="server" text='View' >
                                      </asp:LinkButton>--%>
                       <%--</ItemTemplate>--%>
                         <%--<HeaderStyle Wrap="False" />--%>
                            <%--<ItemStyle Wrap="False" />--%>
                 <%--</asp:TemplateField>--%>
                        <asp:BoundField HeaderText="Project ID" DataField="Project_ID" />
                        <asp:BoundField HeaderText="Project Title" DataField="Project_Title" />
                        <asp:BoundField HeaderText="Project Description" DataField="Project_Description" />
                        <asp:BoundField HeaderText="Active" DataField="Is_Active" />
                        <%--<asp:BoundField HeaderText="Created By ID" DataField="Created_By_ID" />--%>
                        <asp:BoundField HeaderText="Created By Name" DataField="Created_By_Name" />
                        <asp:BoundField HeaderText="Created Date" DataField="Created_Date"  />
                        <%--<asp:BoundField HeaderText="Modified By ID" DataField="Modified_By_ID" />--%>
                        <asp:BoundField HeaderText="Modified By Name" DataField="Modified_By_Name" />
                        <asp:BoundField HeaderText="Modified Date" DataField="Modified_Date"  />
                    </Columns>
                  <EmptyDataRowStyle CssClass="emptyrow" />
                                        <HeaderStyle CssClass="headerstyle2" />
                                        <FooterStyle CssClass="footerstyle"></FooterStyle>
                                        <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                                        <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>

                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
                 <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                                        <asp:Button ID="btnFirst" runat="server" Text="<<" CssClass="button" CommandName="First"
                                            OnCommand="ChangePage" Visible="False" />
                                        <asp:Button ID="btnPrevious" runat="server" Text="<" CssClass="button" CommandName="Previous"
                                            OnCommand="ChangePage" Visible="False" />
                                        <asp:Button ID="btnNext" runat="server" Text=">" CssClass="button" CommandName="Next"
                                            OnCommand="ChangePage" Visible="False" />
                                        <asp:Button ID="btnLast" runat="server" Text=">>" CssClass="button" CommandName="Last"
                                            OnCommand="ChangePage" Visible="False" />
                                        <br />
                                        <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                            BorderColor="Transparent"> Page </asp:Label>
                                        <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                            BorderColor="Transparent"></asp:Label>
                                        <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                            BorderColor="Transparent"> of </asp:Label>
                                        <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                            BorderColor="Transparent"></asp:Label>
                                    </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

</asp:Content>

