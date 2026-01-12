<%@ Page Title="Assign Tasks" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="AssignTasks.aspx.cs" Inherits="Manager_AssignTasks" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="max-w-2xl mx-auto">
        <div class="bg-white rounded-3xl shadow-sm border border-slate-200 p-10">
            <div class="mb-8">
                <h1 class="text-2xl font-bold text-slate-800">Assign New Task</h1>
                <p class="text-slate-500 text-sm">Fill in the details to delegate work to your team.</p>
            </div>
            
            <div class="space-y-5">
                <div>
                    <label class="block text-sm font-bold text-slate-700 mb-2">Select Project</label>
                    <asp:DropDownList ID="ddlProjects" runat="server" CssClass="w-full p-3 border border-slate-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none bg-white transition shadow-sm"></asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-bold text-slate-700 mb-2">Task Title</label>
                    <asp:TextBox ID="txtTitle" runat="server" placeholder="e.g., Design Login Page" CssClass="w-full p-3 border border-slate-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none transition shadow-sm"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-bold text-slate-700 mb-2">Task Description</label>
                    <asp:TextBox ID="txtTaskDesc" runat="server" TextMode="MultiLine" Rows="3" placeholder="What needs to be done?" CssClass="w-full p-3 border border-slate-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none transition shadow-sm resize-none"></asp:TextBox>
                </div>

                <div class="grid grid-cols-2 gap-4">
                    <div>
                        <label class="block text-sm font-bold text-slate-700 mb-2">Due Date</label>
                        <asp:TextBox ID="txtDueDate" runat="server" TextMode="Date" CssClass="w-full p-3 border border-slate-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none transition shadow-sm"></asp:TextBox>
                    </div>
                    <div>
                        <label class="block text-sm font-bold text-slate-700 mb-2">Assign To Member</label>
                        <asp:DropDownList ID="ddlMembers" runat="server" CssClass="w-full p-3 border border-slate-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none bg-white transition shadow-sm"></asp:DropDownList>
                    </div>
                </div>

                <asp:Button ID="btnAssign" runat="server" Text="Assign Task" OnClick="btnAssign_Click" 
                    CssClass="w-full bg-blue-600 text-white py-4 rounded-xl font-bold hover:bg-blue-700 shadow-lg shadow-blue-100 transition cursor-pointer mt-4" />
                
                <asp:Label ID="lblMsg" runat="server" CssClass="block text-center mt-4 p-3 rounded-xl hidden"></asp:Label>
            </div>
        </div>
    </div>

    <script>
        function hideLabel() {
            var label = document.getElementById('<%= lblMsg.ClientID %>');
            if (label) {
                setTimeout(function () {
                    label.style.display = 'none';
                }, 4000);
            }
        }
    </script>
</asp:Content>