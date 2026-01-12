<%@ Page Title="Manage Tasks" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="ManageTasks.aspx.cs" Inherits="Manager_ManageTasks" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="space-y-6">
        <div class="flex items-center justify-between">
            <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">Task Monitoring</h1>
            <div class="bg-blue-50 px-4 py-2 rounded-full">
                <span class="text-blue-700 text-sm font-bold">Manager View</span>
            </div>
        </div>

        <div class="bg-white rounded-3xl shadow-sm border border-slate-200 overflow-hidden">
            <asp:GridView ID="gvTasks" runat="server" AutoGenerateColumns="False" 
                CssClass="min-w-full divide-y divide-slate-200" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="Title" HeaderText="Task Name" 
                        HeaderStyle-CssClass="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-widest" 
                        ItemStyle-CssClass="px-6 py-4 text-sm text-slate-900 font-medium" />
                    
                    <asp:BoundField DataField="ProjectName" HeaderText="Project" 
                        HeaderStyle-CssClass="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-widest" 
                        ItemStyle-CssClass="px-6 py-4 text-sm text-slate-600" />

                    <asp:BoundField DataField="Username" HeaderText="Assigned To" 
                        HeaderStyle-CssClass="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-widest" 
                        ItemStyle-CssClass="px-6 py-4 text-sm text-slate-600 font-semibold" />

                    <asp:TemplateField HeaderText="Status" 
                        HeaderStyle-CssClass="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-widest">
                        <ItemTemplate>
                            <span class='<%# GetStatusClass(Eval("Status").ToString()) %>'>
                                <%# Eval("Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="DueDate" HeaderText="Deadline" DataFormatString="{0:MMM dd, yyyy}"
                        HeaderStyle-CssClass="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-widest" 
                        ItemStyle-CssClass="px-6 py-4 text-sm text-slate-500" />
                </Columns>
                <EmptyDataTemplate>
                    <div class="p-10 text-center text-slate-400 font-medium">No tasks assigned yet.</div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>