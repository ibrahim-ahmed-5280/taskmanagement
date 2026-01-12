<%@ Page Title="System Reports" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="SystemReports.aspx.cs" Inherits="Admin_SystemReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="space-y-6">
        <div class="flex justify-between items-center bg-white p-6 rounded-2xl border border-slate-200 shadow-sm">
            <div>
                <h1 class="text-2xl font-bold text-slate-800">System Activity Reports</h1>
                <p class="text-slate-500 text-sm">Analyze project distribution and export official documentation.</p>
            </div>
            <div class="flex space-x-3">
                <asp:LinkButton ID="btnExportUsers" runat="server" OnClick="btnExportUsers_Click" 
                    CssClass="flex items-center bg-white text-slate-700 px-4 py-2 rounded-lg text-sm font-bold border border-slate-300 hover:bg-slate-50 transition">
                    <i class="fa fa-file-word text-blue-600 mr-2"></i> User Directory Report
                </asp:LinkButton>
                
                <asp:LinkButton ID="btnExportProjects" runat="server" OnClick="btnExportProjects_Click" 
                    CssClass="flex items-center bg-blue-600 text-white px-4 py-2 rounded-lg text-sm font-bold hover:bg-blue-700 shadow-md transition">
                    <i class="fa fa-download mr-2"></i> Project Status Report
                </asp:LinkButton>
            </div>
        </div>

        <div class="grid grid-cols-1 md:grid-cols-1 gap-6">
            <div class="bg-white p-8 rounded-2xl border border-slate-200 shadow-sm">
                <h3 class="text-lg font-bold text-slate-700 mb-6 flex items-center">
                    <i class="fa fa-chart-pie mr-2 text-indigo-500"></i> Project Status Distribution
                </h3>
                <div class="relative" style="height: 350px;">
                    <canvas id="projectStatusChart"></canvas>
                </div>
            </div>
        </div>
    </div>

    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const ctx = document.getElementById('projectStatusChart').getContext('2d');

            // Labels and Data injected from C# Code-Behind
            const labels = [<%= chartLabels %>];
            const dataValues = [<%= chartValues %>];

            new Chart(ctx, {
                type: 'doughnut',
                data: {
                    labels: labels,
                    datasets: [{
                        label: 'Projects',
                        data: dataValues,
                        backgroundColor: [
                            '#3b82f6', // Blue (Active)
                            '#10b981', // Green (Completed)
                            '#f59e0b', // Amber (Delayed)
                            '#6366f1', // Indigo
                            '#ef4444'  // Red
                        ],
                        borderWidth: 2,
                        hoverOffset: 15
                    }]
                },
                options: {
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'bottom',
                            labels: {
                                padding: 20,
                                font: { size: 14, family: 'Segoe UI' }
                            }
                        }
                    },
                    cutout: '65%'
                }
            });
        });
    </script>
</asp:Content>