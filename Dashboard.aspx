<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.2/css/all.min.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="space-y-8 p-4">
        <div class="flex items-center justify-between">
            <div>
                <h1 class="text-3xl font-extrabold text-slate-800 tracking-tight">Dashboard Overview</h1>
                <p class="text-slate-500 mt-1 uppercase text-xs font-bold tracking-widest">
                    Logged in as: <span class="text-blue-600"><%= Session["Role"] %></span>
                </p>
            </div>
        </div>
        
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
            <asp:Repeater ID="rptCards" runat="server">
                <ItemTemplate>
                    <div class="bg-white p-7 rounded-3xl shadow-sm border border-slate-100 hover:shadow-xl hover:-translate-y-1 transition-all duration-300 group">
                        <div class="flex items-center justify-between">
                            <div class="space-y-1">
                                <p class="text-xs font-bold text-slate-400 uppercase tracking-widest"><%# Eval("Label") %></p>
                                <p class="text-4xl font-black text-slate-900 tracking-tight"><%# Eval("Value") %></p>
                            </div>
                            
                            <div class='<%# "h-16 w-16 rounded-2xl flex items-center justify-center text-2xl transition-all duration-500 " + Eval("BgClass") + " " + Eval("TextClass") + " group-hover:scale-110 shadow-sm" %>'>
                                <i class='<%# Eval("IconClass") %>'></i>
                            </div>
                        </div>
                        
                        <div class="mt-6 h-1 w-12 rounded-full <%# Eval("BgClass").ToString().Replace("50", "500") %> opacity-40"></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>