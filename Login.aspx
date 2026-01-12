<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login | TaskPro Manager</title>
    <script src="https://cdn.tailwindcss.com"></script>
</head>
<body class="bg-slate-100 h-screen flex items-center justify-center font-sans">
    <form id="form1" runat="server" class="w-full max-w-md px-4">
        <div class="bg-white rounded-2xl shadow-xl p-8 border border-slate-200 mt-5">
            <div class="text-center mb-8">
                <div class="inline-flex items-center justify-center w-16 h-16 bg-blue-600 rounded-xl mb-4 shadow-lg shadow-blue-200">
                    <svg class="w-8 h-8 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 9l2 2 4-4"></path>
                    </svg>
                </div>
                <h2 class="text-3xl font-extrabold text-slate-800">Welcome Back</h2>
                <p class="text-slate-500 mt-2">Sign in to manage your tasks</p>
            </div>

            <div class="space-y-5">
                <div>
                    <label class="block text-sm font-semibold text-slate-700 mb-1">Username</label>
                    <asp:TextBox ID="txtUsername" runat="server" 
                        placeholder="Enter your username"
                        CssClass="w-full px-4 py-3 rounded-xl border border-slate-300 focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none transition duration-200 bg-slate-50"></asp:TextBox>
                </div>

                <div>
                    <label class="block text-sm font-semibold text-slate-700 mb-1">Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" 
                        placeholder="••••••••"
                        CssClass="w-full px-4 py-3 rounded-xl border border-slate-300 focus:ring-2 focus:ring-blue-500 focus:border-blue-500 outline-none transition duration-200 bg-slate-50"></asp:TextBox>
                </div>

                <div class="pt-2">
                    <asp:Button ID="btnLogin" runat="server" Text="Sign In" OnClick="btnLogin_Click" 
                        CssClass="w-full bg-blue-600 hover:bg-blue-700 text-white font-bold py-3 rounded-xl shadow-lg shadow-blue-200 transform transition active:scale-95 duration-200 cursor-pointer" />
                </div>
            </div>

            <div class="mt-6 text-center">
                <asp:Label ID="lblMsg" runat="server" CssClass="text-sm font-medium text-red-500"></asp:Label>
            </div>
        </div>

        <p class="text-center text-slate-400 text-sm mt-8">
            &copy; 2026 TaskPro Management System
        </p>
    </form>
</body>
</html>