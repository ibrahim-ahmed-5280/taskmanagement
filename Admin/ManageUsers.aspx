<%@ Page Title="Manage Users" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="ManageUsers.aspx.cs" Inherits="Admin_ManageUsers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="space-y-6">
        <h1 class="text-2xl font-bold text-slate-800">User Management</h1>

        <div class="bg-white rounded-xl shadow-sm border border-slate-200 p-6">
            <h2 class="text-sm font-semibold text-slate-500 uppercase tracking-wider mb-4">Add New User</h2>
            <div class="grid grid-cols-1 md:grid-cols-4 gap-4">
                <asp:TextBox ID="txtNewUser" runat="server" placeholder="Username" CssClass="p-2 border rounded-lg outline-none focus:ring-2 focus:ring-blue-500"></asp:TextBox>
                <asp:TextBox ID="txtNewPass" runat="server" placeholder="Password" TextMode="Password" CssClass="p-2 border rounded-lg outline-none focus:ring-2 focus:ring-blue-500"></asp:TextBox>
                <asp:TextBox ID="txtNewEmail" runat="server" placeholder="Email" CssClass="p-2 border rounded-lg outline-none focus:ring-2 focus:ring-blue-500"></asp:TextBox>
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="p-2 border rounded-lg outline-none bg-white">
                    <asp:ListItem Text="Select Role" Value="" />
                    <asp:ListItem Text="Manager" Value="Manager" />
                    <asp:ListItem Text="Member" Value="Member" />
                </asp:DropDownList>
            </div>
            <div class="mt-4 flex items-center">
                <asp:Button ID="btnSaveUser" runat="server" Text="Register User" OnClick="btnSaveUser_Click" CssClass="bg-blue-600 text-white px-6 py-2 rounded-lg font-bold hover:bg-blue-700 cursor-pointer transition" />
                <asp:Label ID="lblUserMsg" runat="server" CssClass="ml-4 px-3 py-1 rounded-lg"></asp:Label>
            </div>
        </div>

        <div class="bg-white rounded-xl shadow-sm border border-slate-200 p-4 flex items-center space-x-3">
            <div class="relative flex-1">
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by name or email..." CssClass="w-full pl-10 pr-4 py-2 border rounded-lg outline-none focus:ring-2 focus:ring-blue-500"></asp:TextBox>
                <i class="fa fa-search absolute left-3 top-3 text-slate-400"></i>
            </div>
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="bg-slate-800 text-white px-6 py-2 rounded-lg font-bold hover:bg-slate-900 cursor-pointer" />
            <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CssClass="text-slate-500 hover:text-slate-800 font-semibold cursor-pointer" />
        </div>

        <div class="bg-white rounded-xl shadow-md border border-slate-200 overflow-hidden">
            <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" DataKeyNames="UserID" 
                OnRowEditing="gvUsers_RowEditing" OnRowCancelingEdit="gvUsers_RowCancelingEdit" 
                OnRowUpdating="gvUsers_RowUpdating" OnRowDeleting="gvUsers_RowDeleting"
                CssClass="w-full text-left border-collapse" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="Username" HeaderText="Username" ReadOnly="true" HeaderStyle-CssClass="p-4 bg-slate-50 font-bold text-slate-600 border-b" ItemStyle-CssClass="p-4 border-b text-slate-700" />
                    
                    <asp:TemplateField HeaderText="Email" HeaderStyle-CssClass="p-4 bg-slate-50 font-bold text-slate-600 border-b" ItemStyle-CssClass="p-4 border-b">
                        <ItemTemplate><%# Eval("Email") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditEmail" runat="server" Text='<%# Bind("Email") %>' CssClass="p-1 border rounded w-full outline-blue-400"></asp:TextBox>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Role" HeaderStyle-CssClass="p-4 bg-slate-50 font-bold text-slate-600 border-b" ItemStyle-CssClass="p-4 border-b">
                        <ItemTemplate><%# Eval("RoleName") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditRole" runat="server" CssClass="p-1 border rounded bg-white w-full">
                                <asp:ListItem Text="Manager" Value="Manager" />
                                <asp:ListItem Text="Member" Value="Member" />
                            </asp:DropDownList>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="p-4 bg-slate-50 font-bold text-slate-600 border-b text-center" ItemStyle-CssClass="p-4 border-b text-center">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnToggle" runat="server" CommandArgument='<%# Eval("UserID") %>' OnClick="btnToggle_Click" ToolTip="Toggle Status">
                                <i class='<%# Convert.ToBoolean(Eval("IsActive")) ? "fa-solid fa-eye text-green-500 text-xl" : "fa-solid fa-eye-slash text-slate-300 text-xl" %>'></i>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Actions" HeaderStyle-CssClass="p-4 bg-slate-50 font-bold text-slate-600 border-b text-right" ItemStyle-CssClass="p-4 border-b text-right">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="Edit" CssClass="text-blue-500 hover:text-blue-700 mr-4"><i class="fa fa-edit"></i> Edit</asp:LinkButton>
                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete this user?');" CssClass="text-red-400 hover:text-red-600"><i class="fa fa-trash"></i></asp:LinkButton>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update" CssClass="text-green-600 font-bold mr-3">Save</asp:LinkButton>
                            <asp:LinkButton ID="btnCancel" runat="server" CommandName="Cancel" CssClass="text-slate-400 font-medium">Cancel</asp:LinkButton>
                        </EditItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
    <script type="text/javascript">
        // This function runs every time the page loads or updates
        function hideMessage() {
            var msgLabel = document.getElementById('<%= lblUserMsg.ClientID %>');
        if (msgLabel && msgLabel.innerHTML !== "") {
            // Wait 3 seconds (3000ms) then hide the message
            setTimeout(function () {
                msgLabel.style.display = 'none';
                msgLabel.innerHTML = ''; // Clear text
            }, 3000);
        }
    }

    // Initialize for both normal load and partial postbacks
    window.onload = hideMessage;
</script>
</asp:Content>
