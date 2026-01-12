<%@ Page Title="My Tasks" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="MyTasks.aspx.cs" Inherits="Member_MyTasks" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="max-w-8xl mx-auto space-y-8">
        <div class="flex items-center justify-between">
            <div>
                <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">My Workspace</h1>
                <p class="text-slate-500 mt-1">Submit documentation and complete your assigned tasks.</p>
            </div>
        </div>

        <div class="bg-white ps-4 shadow-sm border border-slate-200 overflow-hidden">
            <asp:GridView ID="gvMyTasks" runat="server" AutoGenerateColumns="False" DataKeyNames="TaskID"
                OnRowCommand="gvMyTasks_RowCommand" CssClass="min-w-full divide-y divide-slate-200" GridLines="None">
                <Columns>
                    <%-- Task Info Column --%>
                    <asp:TemplateField HeaderText="Task Details" HeaderStyle-CssClass="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-widest">
                        <ItemTemplate>
                            <div class="flex flex-col">
                                <span class="text-sm font-bold text-slate-900"><%# Eval("Title") %></span>
                                <span class="text-xs text-slate-500"><%# Eval("ProjectName") %></span>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <%-- Deadline Column --%>
                    <asp:BoundField DataField="DueDate" HeaderText="Deadline" DataFormatString="{0:MMM dd, yyyy}"
                        HeaderStyle-CssClass="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-widest" 
                        ItemStyle-CssClass="px-6 py-4 text-sm text-slate-600" />

                    <%-- Status Column --%>
                    <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="px-6 py-4 text-left text-xs font-bold text-slate-500 uppercase tracking-widest">
                        <ItemTemplate>
                            <span class='<%# GetStatusBadgeClass(Eval("Status").ToString()) %>'>
                                <%# Eval("Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <%-- Documentation & Actions Column --%>
                    <asp:TemplateField HeaderText="Action & Documentation" HeaderStyle-CssClass="px-6 py-4 text-right text-xs font-bold text-slate-500 uppercase tracking-widest" ItemStyle-CssClass="px-6 py-4 text-right">
                        <ItemTemplate>
                            <div class="flex flex-col items-end gap-3">
                                <%-- File Upload (Hidden if already completed) --%>
                                <div class='<%# Eval("Status").ToString() == "Completed" ? "hidden" : "" %>'>
                                    <label class="block text-[10px] text-slate-400 uppercase font-bold mb-1">Upload Doc</label>
                                    <asp:FileUpload ID="fuDoc" runat="server" CssClass="text-xs text-slate-500 border border-slate-200 p-1 rounded-lg w-48" />
                                </div>

                                <%-- Action Button --%>
                                <asp:LinkButton ID="btnComplete" runat="server" CommandName="MarkDone" CommandArgument='<%# Eval("TaskID") %>'
                                    Visible='<%# Eval("Status").ToString() != "Completed" %>'
                                    CssClass="inline-flex items-center bg-blue-600 text-white px-4 py-2 rounded-xl text-xs font-bold hover:bg-blue-700 transition shadow-sm">
                                    <i class="fa-solid fa-cloud-arrow-up mr-2"></i> Submit & Finish
                                </asp:LinkButton>

                                <%-- View File Link (Visible if file exists) --%>
                                <asp:HyperLink ID="hlViewFile" runat="server" 
                                    NavigateUrl='<%# Eval("TaskFile") %>' 
                                    Visible='<%# !string.IsNullOrEmpty(Eval("TaskFile").ToString()) %>'
                                    Target="_blank" 
                                    CssClass="inline-flex items-center text-blue-600 font-bold text-xs hover:underline">
                                    <i class="fa-solid fa-file-pdf mr-1"></i> View Documentation
                                </asp:HyperLink>

                                <span class='text-emerald-600 font-bold text-sm <%# Eval("Status").ToString() == "Completed" ? "" : "hidden" %>'>
                                    <i class="fa-solid fa-circle-check mr-1"></i> Verified Finished
                                </span>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="p-12 text-center">
                        <div class="text-slate-300 text-5xl mb-4"><i class="fa-solid fa-folder-open"></i></div>
                        <p class="text-slate-500 font-medium">No tasks currently assigned to you.</p>
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>