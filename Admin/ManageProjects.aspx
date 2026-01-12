<%@ Page Title="Manage Projects" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="ManageProjects.aspx.cs" Inherits="Admin_ManageProjects" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="space-y-6">
        <h1 class="text-2xl font-bold text-slate-800">All System Projects</h1>

        <div class="bg-white rounded-xl shadow-sm border border-slate-200 p-4 flex items-center space-x-3">
            <asp:TextBox ID="txtSearchProj" runat="server" placeholder="Search project or manager..." CssClass="flex-1 p-2 border rounded-lg outline-none focus:ring-2 focus:ring-blue-500"></asp:TextBox>
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="bg-blue-600 text-white px-6 py-2 rounded-lg font-bold hover:bg-blue-700 cursor-pointer" />
        </div>

        <asp:Label ID="lblMsg" runat="server" CssClass="block p-2 rounded hidden"></asp:Label>

        <div class="bg-white rounded-xl shadow-md border border-slate-200 overflow-hidden">
            <asp:GridView ID="gvProjects" runat="server" AutoGenerateColumns="False" DataKeyNames="ProjectID" 
                OnRowDeleting="gvProjects_RowDeleting" CssClass="w-full text-left border-collapse" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="ProjectName" HeaderText="Project Name" HeaderStyle-CssClass="p-4 bg-slate-50 font-bold border-b" ItemStyle-CssClass="p-4 border-b" />
                    <asp:BoundField DataField="Username" HeaderText="Manager" HeaderStyle-CssClass="p-4 bg-slate-50 font-bold border-b" ItemStyle-CssClass="p-4 border-b" />
                    <asp:BoundField DataField="StartDate" HeaderText="Start Date" DataFormatString="{0:d}" HeaderStyle-CssClass="p-4 bg-slate-50 font-bold border-b" ItemStyle-CssClass="p-4 border-b" />
                    <asp:BoundField DataField="Status" HeaderText="Status" HeaderStyle-CssClass="p-4 bg-slate-50 font-bold border-b" ItemStyle-CssClass="p-4 border-b" />
                    
                    <asp:TemplateField HeaderText="Actions" HeaderStyle-CssClass="p-4 bg-slate-50 font-bold border-b text-right" ItemStyle-CssClass="p-4 border-b text-right">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" OnClientClick="return confirm('Delete this project and all its tasks?');" CssClass="text-red-500 hover:text-red-700">
                                <i class="fa fa-trash"></i> Delete
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>