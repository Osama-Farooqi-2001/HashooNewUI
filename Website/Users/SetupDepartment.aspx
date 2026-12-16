<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="SetupDepartment.aspx.cs" Inherits="Users_BusinessUnit" %>

<asp:Content ID="Content6" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Department</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <asp:HiddenField ID="hdnRegionID" runat="server" />

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtDepartmentCode.ClientID %>">Department Code <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtDepartmentCode" SkinID="small-textboxNumeric" runat="server" MaxLength="5"
                                    CssClass="hashoo-form-control dept-code-input" placeholder="Enter department code"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvDepartmentCode" runat="server" ControlToValidate="txtDepartmentCode"
                                    ErrorMessage="Department Code is required" CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                                <asp:FilteredTextBoxExtender ID="fteDeptCode" runat="server" TargetControlID="txtDepartmentCode"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtDepartmentName.ClientID %>">Department Name <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtDepartmentName" runat="server" MaxLength="100"
                                    CssClass="hashoo-form-control" placeholder="Enter department name"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvDepartmentName" runat="server" ControlToValidate="txtDepartmentName"
                                    ErrorMessage="Department Name is required" CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4 dept-switch-row">
                            <div class="col-md-6">
                                <div class="dept-switch">
                                    <asp:CheckBox ID="chkIsProject" runat="server" />
                                    <label for="<%= chkIsProject.ClientID %>">Project</label>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="dept-switch">
                                    <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                                    <label for="<%= chkIsActive.ClientID %>">Active</label>
                                </div>
                            </div>
                        </div>

                        <div class="hashoo-text-center">
                            <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click"
                                CssClass="hashoo-btn hashoo-btn-primary" />
                            <asp:Button ID="btnReset" runat="server" Text="Reset" CausesValidation="false" OnClick="btnReset_Click"
                                CssClass="hashoo-btn hashoo-btn-secondary" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="row">
                            <div class="col-md-9">
                                <label class="hashoo-form-label" for="<%= txtFindDepartmentName.ClientID %>">Department Name:</label>
                                <asp:TextBox ID="txtFindDepartmentName" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Enter department name to search"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <label class="hashoo-form-label">&nbsp;</label>
                                <asp:Button ID="btnFind" runat="server" Text="View" CausesValidation="false" OnClick="btnFind_Click"
                                    CssClass="hashoo-btn hashoo-btn-primary" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper dept-grid-wrap">
                            <asp:GridView ID="gvDepartment" AutoGenerateColumns="false" runat="server" DataKeyNames="Department_ID"
                                AutoGenerateSelectButton="true" EnableTheming="false"
                                CssClass="hashoo-table table table-hover dept-grid"
                                EmptyDataText="No Data Found" OnRowCommand="gvDepartment_RowCommand"
                                GridLines="None" CellPadding="0" CellSpacing="0" Width="100%">
                                <HeaderStyle CssClass="dept-grid-header" BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle CssClass="dept-grid-row" BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle CssClass="dept-grid-alt-row" BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <EmptyDataRowStyle CssClass="text-center" />
                                <Columns>
                                    <asp:BoundField DataField="Department_ID" HeaderText="Department ID"></asp:BoundField>
                                    <asp:BoundField DataField="SNO" HeaderText="S.No." ItemStyle-Width="55px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"></asp:BoundField>
                                    <asp:BoundField DataField="DeptCode" HeaderText="Department Code" ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"></asp:BoundField>
                                    <asp:BoundField DataField="Name" HeaderText="Department Name" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" ItemStyle-CssClass="dept-name-cell"></asp:BoundField>
                                    <asp:BoundField DataField="Business_Unit_ID" HeaderText="Business Unit ID"></asp:BoundField>
                                    <asp:BoundField DataField="Business_Unit_Name" HeaderText="Business Unit Name" HtmlEncode="false"></asp:BoundField>
                                    <asp:BoundField DataField="Created_By_ID" HeaderText="Created By" ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"></asp:BoundField>
                                    <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"></asp:BoundField>
                                    <asp:BoundField DataField="Modified_By_ID" HeaderText="Modified By" ItemStyle-Width="110px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"></asp:BoundField>
                                    <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"></asp:BoundField>
                                    <asp:BoundField DataField="IsActive" HeaderText="Status" ItemStyle-Width="90px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"></asp:BoundField>
                                    <asp:BoundField DataField="Is_Project" HeaderText="Project" ItemStyle-Width="90px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"></asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div class="hashoo-text-center" style="margin-top: 20px;">
                            <asp:Button ID="btnFirst" runat="server" CausesValidation="false" Text="First" CommandName="First" OnCommand="ChangePage" Visible="False"
                                CssClass="hashoo-btn hashoo-btn-secondary" />
                            <asp:Button ID="btnPrevious" runat="server" CausesValidation="false" Text="Previous" CommandName="Previous" OnCommand="ChangePage" Visible="False"
                                CssClass="hashoo-btn hashoo-btn-secondary" />
                            <asp:Button ID="btnNext" runat="server" CausesValidation="false" Text="Next" CommandName="Next" OnCommand="ChangePage" Visible="False"
                                CssClass="hashoo-btn hashoo-btn-secondary" />
                            <asp:Button ID="btnLast" runat="server" CausesValidation="false" Text="Last" CommandName="Last" OnCommand="ChangePage" Visible="False"
                                CssClass="hashoo-btn hashoo-btn-secondary" />
                            <div style="margin-top: 12px;">
                                <asp:Label ID="lblPageText1" runat="server" Visible="False"> Page </asp:Label>
                                <asp:Label ID="lblCurrentPage" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblPageText2" runat="server" Visible="False"> of </asp:Label>
                                <asp:Label ID="lbltotalPages" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>

                        <script type="text/javascript">
                            setTimeout(function () {
                                if (typeof decorateDepartmentGrid === 'function') {
                                    decorateDepartmentGrid();
                                }
                            }, 10);
                        </script>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
        }

        html body form .hashoo-card input.hashoo-form-control::placeholder,
        html body form .hashoo-card input.hashoo-form-control::-webkit-input-placeholder,
        html body form .hashoo-card input.hashoo-form-control::-moz-placeholder,
        html body form .hashoo-card input.hashoo-form-control:-ms-input-placeholder {
            color: #6c757d !important;
            font-style: normal !important;
            font-weight: 400 !important;
            font-size: 16px !important;
            opacity: 1 !important;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif !important;
        }

        html body form .hashoo-card input.dept-code-input,
        html body form .hashoo-card input.dept-code-input.textBoxRightSmall1,
        html body form .hashoo-card input[id$="txtDepartmentCode"] {
            text-align: left !important;
            direction: ltr !important;
        }

        html body form .hashoo-card input.dept-code-input::placeholder,
        html body form .hashoo-card input.dept-code-input::-webkit-input-placeholder,
        html body form .hashoo-card input.dept-code-input::-moz-placeholder,
        html body form .hashoo-card input.dept-code-input:-ms-input-placeholder,
        html body form .hashoo-card input[id$="txtDepartmentCode"]::placeholder,
        html body form .hashoo-card input[id$="txtDepartmentCode"]::-webkit-input-placeholder {
            text-align: left !important;
        }

        .dept-grid-wrap,
        html body form .hashoo-card-body .dept-grid-wrap,
        html body form .hashoo-table-wrapper.dept-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
            overflow-y: visible !important;
            max-height: none !important;
            box-sizing: border-box !important;
            display: block !important;
        }

        html body form .hashoo-card-body:has(.dept-grid-wrap) {
            overflow-x: hidden !important;
            max-width: 100% !important;
            box-sizing: border-box !important;
        }

        html body form table.dept-grid,
        html body form table.hashoo-table.dept-grid {
            width: 100% !important;
            max-width: 100% !important;
            table-layout: fixed !important;
            border-collapse: collapse !important;
            background: #ffffff !important;
            color: #212529 !important;
            margin-bottom: 0 !important;
        }

        html body form table.dept-grid th,
        html body form table.dept-grid .Header-Class,
        html body form table.dept-grid .dept-grid-header,
        html body form table.dept-grid thead th,
        html body form table.dept-grid tr:first-child th,
        html body form table.dept-grid tr:first-child td {
            background-color: #495057 !important;
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            border: none !important;
            border-bottom: 1px solid #343a40 !important;
            white-space: normal !important;
            word-break: break-word !important;
        }

        html body form table.dept-grid td,
        html body form table.dept-grid .Row-Class,
        html body form table.dept-grid .Alternet-Row-Class,
        html body form table.dept-grid .dept-grid-row,
        html body form table.dept-grid .dept-grid-alt-row {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            font-size: 13px !important;
            font-weight: 400 !important;
            color: #212529 !important;
            border: none !important;
            border-bottom: 1px solid #e9ecef !important;
            background-color: #ffffff !important;
            word-break: break-word !important;
            overflow-wrap: anywhere !important;
            white-space: normal !important;
        }

        html body form table.dept-grid td.dept-name-cell,
        html body form table.dept-grid .dept-name-cell {
            text-align: left !important;
            white-space: normal !important;
            word-break: break-word !important;
        }

        html body form table.dept-grid td:first-child {
            width: 90px !important;
        }

        html body form table.dept-grid tr:nth-child(even) td,
        html body form table.dept-grid .dept-grid-alt-row td,
        html body form table.dept-grid .Alternet-Row-Class td {
            background-color: #f8f9fa !important;
            color: #212529 !important;
        }

        html body form table.dept-grid tr:hover td {
            background-color: #eef2f5 !important;
            color: #212529 !important;
        }

        html body form table.dept-grid a.dept-action-btn,
        html body form table.dept-grid td:first-child a,
        html body form table.hashoo-table.dept-grid td:first-child a {
            display: inline-flex !important;
            align-items: center !important;
            justify-content: center !important;
            width: 64px !important;
            height: 30px !important;
            min-width: 64px !important;
            max-width: 100% !important;
            min-height: 30px !important;
            padding: 0 10px !important;
            margin: 0 auto !important;
            border: none !important;
            border-radius: 16px !important;
            background: #007bff !important;
            background-color: #007bff !important;
            background-image: none !important;
            color: #ffffff !important;
            text-decoration: none !important;
            box-shadow: none !important;
            font-size: 0 !important;
            line-height: 1 !important;
            overflow: hidden !important;
            box-sizing: border-box !important;
        }

        html body form table.dept-grid a.dept-action-btn:hover,
        html body form table.dept-grid td:first-child a:hover {
            background: #0069d9 !important;
            background-color: #0069d9 !important;
            color: #ffffff !important;
            text-decoration: none !important;
        }

        html body form table.dept-grid a.dept-action-btn i,
        html body form table.dept-grid td:first-child a i {
            color: #ffffff !important;
            font-size: 14px !important;
            line-height: 1 !important;
            pointer-events: none !important;
            display: inline-block !important;
        }

        html body form table.dept-grid span.dept-badge,
        html body form table.dept-grid .dept-badge {
            display: inline-block !important;
            min-width: 58px !important;
            max-width: 100% !important;
            padding: 5px 10px !important;
            border-radius: 14px !important;
            font-size: 11px !important;
            font-weight: 700 !important;
            line-height: 1.2 !important;
            text-align: center !important;
            color: #ffffff !important;
            text-transform: none !important;
            white-space: nowrap !important;
            box-sizing: border-box !important;
        }

        html body form table.dept-grid span.dept-badge-success,
        html body form table.dept-grid .dept-badge-success {
            background-color: #28a745 !important;
            color: #ffffff !important;
        }

        html body form table.dept-grid span.dept-badge-secondary,
        html body form table.dept-grid .dept-badge-secondary {
            background-color: #6c757d !important;
            color: #ffffff !important;
        }

        .dept-switch-row {
            align-items: center !important;
        }

        .dept-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .dept-switch > span,
        .dept-switch > span[id*="chk"] {
            display: inline-flex !important;
            align-items: center !important;
            width: auto !important;
            height: auto !important;
            margin: 0 !important;
            padding: 0 !important;
            border: none !important;
            background: none !important;
            background-image: none !important;
            box-shadow: none !important;
        }

        .dept-switch span > label {
            display: none !important;
        }

        html body form .hashoo-card .dept-switch input[type="checkbox"] {
            -webkit-appearance: none !important;
            -moz-appearance: none !important;
            appearance: none !important;
            width: 48px !important;
            min-width: 48px !important;
            max-width: 48px !important;
            height: 26px !important;
            min-height: 26px !important;
            max-height: 26px !important;
            margin: 0 !important;
            padding: 0 !important;
            border: 2px solid #d5dbe1 !important;
            border-radius: 13px !important;
            background-color: #e9ecef !important;
            background-image: none !important;
            box-shadow: none !important;
            position: relative !important;
            display: inline-block !important;
            cursor: pointer !important;
            vertical-align: middle !important;
            outline: none !important;
            transition: background-color 0.35s ease, border-color 0.35s ease !important;
        }

        html body form .hashoo-card .dept-switch input[type="checkbox"]::before {
            content: "" !important;
            position: absolute !important;
            top: 2px !important;
            left: 2px !important;
            width: 18px !important;
            height: 18px !important;
            border-radius: 50% !important;
            background: #ffffff !important;
            background-image: none !important;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.22) !important;
            transform: translateX(0) !important;
            display: block !important;
            transition: transform 0.35s ease !important;
        }

        html body form .hashoo-card .dept-switch input[type="checkbox"]:checked,
        html body form .hashoo-card .dept-switch input[id$="chkIsActive"]:checked,
        html body form .hashoo-card .dept-switch input[id$="chkIsProject"]:checked {
            background-color: #28a745 !important;
            background-image: none !important;
            border-color: #28a745 !important;
        }

        html body form .hashoo-card .dept-switch input[type="checkbox"]:checked::before,
        html body form .hashoo-card .dept-switch input[id$="chkIsActive"]:checked::before,
        html body form .hashoo-card .dept-switch input[id$="chkIsProject"]:checked::before {
            transform: translateX(22px) !important;
        }

        html body form .hashoo-card .dept-switch > label {
            display: inline-block !important;
            visibility: visible !important;
            position: static !important;
            width: auto !important;
            height: auto !important;
            margin: 0 !important;
            padding: 0 !important;
            font-size: 16px !important;
            font-weight: 700 !important;
            line-height: 1 !important;
            color: #212529 !important;
            cursor: pointer !important;
        }
    </style>

    <script type="text/javascript">
        function decorateDepartmentGrid() {
            var grid = document.getElementById('<%= gvDepartment.ClientID %>') || document.querySelector('[id$="gvDepartment"]');
            if (!grid || !grid.rows || grid.rows.length === 0) {
                return;
            }

            var header = grid.rows[0];
            var actionIndex = -1;
            var statusIndex = -1;
            var projectIndex = -1;
            var hideIndexes = [];
            var lastCol = header.cells.length - 1;

            for (var i = 0; i < header.cells.length; i++) {
                styleHeaderCell(header.cells[i]);
                var text = cellText(header.cells[i]).toLowerCase();

                if (text === 'select' || text === 'action') {
                    actionIndex = i;
                    header.cells[i].innerHTML = 'Action';
                } else if (text === 'status' || text === 'active') {
                    statusIndex = i;
                    header.cells[i].innerHTML = 'Status';
                } else if (text === 'project') {
                    projectIndex = i;
                } else if (
                    text === 'department id' ||
                    text === 'business unit id' ||
                    text === 'business unit name'
                ) {
                    hideIndexes.push(i);
                }
            }

            if (actionIndex < 0 && grid.rows.length > 1) {
                for (var c = 0; c < grid.rows[1].cells.length; c++) {
                    if (grid.rows[1].cells[c].querySelector('a')) {
                        actionIndex = c;
                        header.cells[c].innerHTML = 'Action';
                        break;
                    }
                }
            }

            if (statusIndex < 0 && lastCol >= 1) {
                statusIndex = lastCol - 1;
                header.cells[statusIndex].innerHTML = 'Status';
            }
            if (projectIndex < 0 && lastCol >= 0) {
                projectIndex = lastCol;
                header.cells[projectIndex].innerHTML = 'Project';
            }

            for (var h = 0; h < hideIndexes.length; h++) {
                hideDepartmentColumn(grid, hideIndexes[h]);
            }

            for (var r = 1; r < grid.rows.length; r++) {
                var cells = grid.rows[r].cells;
                if (!cells || cells.length === 0) {
                    continue;
                }

                var isAlt = (r % 2 === 0);
                for (var ci = 0; ci < cells.length; ci++) {
                    styleBodyCell(cells[ci], isAlt);
                }

                if (actionIndex >= 0 && cells[actionIndex]) {
                    var link = cells[actionIndex].querySelector('a');
                    if (link) {
                        styleActionButton(link);
                    }
                }

                if (statusIndex >= 0 && cells[statusIndex] && !cells[statusIndex].querySelector('.dept-badge')) {
                    var statusText = cellText(cells[statusIndex]);
                    if (statusText) {
                        cells[statusIndex].innerHTML = departmentBadge(isDepartmentOn(statusText), isDepartmentOn(statusText) ? 'Active' : 'Inactive');
                    }
                }

                if (projectIndex >= 0 && cells[projectIndex] && !cells[projectIndex].querySelector('.dept-badge')) {
                    var projectText = cellText(cells[projectIndex]);
                    if (projectText) {
                        cells[projectIndex].innerHTML = departmentBadge(isDepartmentOn(projectText), isDepartmentOn(projectText) ? 'Yes' : 'No');
                    }
                }
            }
        }

        function cellText(cell) {
            return (cell.innerText || cell.textContent || '').replace(/\s+/g, ' ').trim();
        }

        function styleHeaderCell(cell) {
            cell.style.setProperty('background', '#495057', 'important');
            cell.style.setProperty('background-color', '#495057', 'important');
            cell.style.setProperty('color', '#ffffff', 'important');
            cell.style.setProperty('font-weight', '600', 'important');
            cell.style.setProperty('font-size', '14px', 'important');
            cell.style.setProperty('text-align', 'center', 'important');
            cell.style.setProperty('padding', '12px 10px', 'important');
            cell.style.setProperty('border', 'none', 'important');
        }

        function styleBodyCell(cell, isAlt) {
            cell.style.setProperty('background', isAlt ? '#f8f9fa' : '#ffffff', 'important');
            cell.style.setProperty('background-color', isAlt ? '#f8f9fa' : '#ffffff', 'important');
            cell.style.setProperty('color', '#212529', 'important');
            cell.style.setProperty('font-size', '14px', 'important');
            cell.style.setProperty('text-align', 'center', 'important');
            cell.style.setProperty('padding', '10px 6px', 'important');
            cell.style.setProperty('border', 'none', 'important');
            cell.style.setProperty('border-bottom', '1px solid #e9ecef', 'important');
            cell.style.setProperty('vertical-align', 'middle', 'important');
            cell.style.setProperty('white-space', 'normal', 'important');
            cell.style.setProperty('word-break', 'break-word', 'important');
            cell.style.setProperty('overflow-wrap', 'anywhere', 'important');
            if ((cell.className || '').indexOf('dept-name-cell') >= 0) {
                cell.style.setProperty('text-align', 'left', 'important');
            }
        }

        function styleActionButton(link) {
            link.className = 'dept-action-btn';
            link.title = 'Edit';
            link.setAttribute('aria-label', 'Edit');
            link.innerHTML = '<i class="fa fa-edit" aria-hidden="true"></i>';
            link.style.cssText = [
                'display:inline-flex',
                'align-items:center',
                'justify-content:center',
                'width:64px',
                'height:30px',
                'min-width:64px',
                'max-width:100%',
                'padding:0 10px',
                'margin:0 auto',
                'border:none',
                'border-radius:16px',
                'background:#007bff',
                'color:#ffffff',
                'text-decoration:none',
                'font-size:0',
                'line-height:1',
                'box-shadow:none',
                'box-sizing:border-box'
            ].join(';');
            var icon = link.querySelector('i');
            if (icon) {
                icon.style.cssText = 'color:#ffffff;font-size:14px;line-height:1;pointer-events:none;display:inline-block;';
            }
        }

        function hideDepartmentColumn(grid, index) {
            for (var r = 0; r < grid.rows.length; r++) {
                if (grid.rows[r].cells[index]) {
                    grid.rows[r].cells[index].style.display = 'none';
                }
            }
        }

        function isDepartmentOn(value) {
            var text = (value || '').toLowerCase().replace(/\s+/g, '');
            return text === 'yes' || text === 'true' || text === '1' || text === 'active';
        }

        function departmentBadge(on, label) {
            var bg = on ? '#28a745' : '#6c757d';
            return '<span class="dept-badge" style="display:inline-block;min-width:58px;max-width:100%;padding:5px 10px;border-radius:14px;font-size:11px;font-weight:700;line-height:1.2;text-align:center;color:#ffffff;background-color:' + bg + ';white-space:nowrap;box-sizing:border-box;">' + label + '</span>';
        }

        function pageLoad() {
            setTimeout(decorateDepartmentGrid, 50);
        }

        function bindDepartmentGridDecoration() {
            if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
                var prm = Sys.WebForms.PageRequestManager.getInstance();
                prm.add_endRequest(function () {
                    setTimeout(decorateDepartmentGrid, 50);
                });
            }
            setTimeout(decorateDepartmentGrid, 50);
            setTimeout(decorateDepartmentGrid, 300);
        }

        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', bindDepartmentGridDecoration);
        } else {
            bindDepartmentGridDecoration();
        }
    </script>
</asp:Content>
