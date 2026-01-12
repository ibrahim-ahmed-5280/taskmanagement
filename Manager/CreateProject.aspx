<%@ Page Title="Create Project" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="CreateProject.aspx.cs" Inherits="Manager_CreateProject" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="max-w-2xl mx-auto">
        <div class="bg-white rounded-3xl shadow-sm border border-slate-200 p-10">
            <div class="mb-8">
                <h1 class="text-2xl font-bold text-slate-800">Launch New Project</h1>
                <p class="text-slate-500">Fill in the details below to start a new project tracking cycle.</p>
            </div>
            
            <div class="space-y-5">
                <div>
                    <label class="block text-sm font-bold text-slate-700 mb-2">Project Name</label>
                    <asp:TextBox ID="txtProjName" runat="server" placeholder="e.g., Q1 Website Audit" CssClass="w-full p-3 border border-slate-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none transition"></asp:TextBox>
                </div>

                <div class="grid grid-cols-2 gap-4">
                    <div>
                        <label class="block text-sm font-bold text-slate-700 mb-2">Start Date</label>
                        <asp:TextBox ID="txtStartDate" runat="server" TextMode="Date" CssClass="w-full p-3 border border-slate-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none transition"></asp:TextBox>
                    </div>
                    <div>
                        <label class="block text-sm font-bold text-slate-700 mb-2">Expected End Date</label>
                        <asp:TextBox ID="txtEndDate" runat="server" TextMode="Date" CssClass="w-full p-3 border border-slate-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none transition"></asp:TextBox>
                    </div>
                    
                </div>
                <div class="mt-5">
                        <label class="block text-sm font-bold text-slate-700 mb-2">Description</label>
                        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="4" 
                            placeholder="Describe the project goals and scope..." 
                            CssClass="w-full p-3 border border-slate-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none transition shadow-sm resize-none block"></asp:TextBox>
                    </div>

                <asp:Button ID="btnCreate" runat="server" Text="Create Project" OnClick="btnCreate_Click" 
                    CssClass="w-full bg-blue-600 text-white py-4 rounded-xl font-bold hover:bg-blue-700 shadow-lg shadow-blue-100 transition cursor-pointer mt-4" />
                
                <asp:Label ID="lblMsg" runat="server" CssClass="block text-center mt-4 p-3 rounded-xl hidden"></asp:Label>
            </div>
        </div>
    </div>
    <script>
        function hideLabelAfterTime() {
            // Find the label by its ClientID
            var label = document.getElementById('<%= lblMsg.ClientID %>');
        if (label) {
            setTimeout(function () {
                label.style.display = 'none';
            }, 4000); // 4000ms = 4 seconds
        }
    }

    // Also run it on page load in case the message is already there
    window.onload = hideLabelAfterTime;
</script>
</asp:Content>