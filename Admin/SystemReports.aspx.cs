using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;

public partial class Admin_SystemReports : System.Web.UI.Page
{
    // Variables to hold data for the JavaScript chart
    public string chartLabels = "";
    public string chartValues = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        // Security Check
        if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
        {
            Response.Redirect("~/Login.aspx");
        }

        if (!IsPostBack)
        {
            LoadChartData();
        }
    }

    private void LoadChartData()
    {
        try
        {
            // Query to get project counts grouped by status
            string query = "SELECT Status, COUNT(*) as Total FROM Projects GROUP BY Status";
            DataTable dt = DBHelper.RunProcedureSelect(query, null);

            StringBuilder labelsSb = new StringBuilder();
            StringBuilder valuesSb = new StringBuilder();

            foreach (DataRow row in dt.Rows)
            {
                labelsSb.Append("'" + row["Status"].ToString() + "',");
                valuesSb.Append(row["Total"].ToString() + ",");
            }

            // Clean up trailing commas
            chartLabels = labelsSb.ToString().TrimEnd(',');
            chartValues = valuesSb.ToString().TrimEnd(',');
        }
        catch (Exception ex)
        {
            // Log error or show message if database fails
        }
    }

    protected void btnExportProjects_Click(object sender, EventArgs e)
    {
        // Fetch detailed data for the report
        string query = @"SELECT P.ProjectName as [Project Title], 
                                U.Username as [Assigned Manager], 
                                CONVERT(VARCHAR, P.StartDate, 107) as [Start Date], 
                                P.Status as [Current Status]
                         FROM Projects P 
                         INNER JOIN Users U ON P.ManagerID = U.UserID";

        DataTable dt = DBHelper.RunProcedureSelect(query, null);
        ExportToWord(dt, "System_Project_Status_Report", "Project Management & Manager Oversight");
    }

    protected void btnExportUsers_Click(object sender, EventArgs e)
    {
        string query = "SELECT Username, Email, RoleName as [Access Level], (CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END) as [Account Status] FROM Users";
        DataTable dt = DBHelper.RunProcedureSelect(query, null);
        ExportToWord(dt, "System_User_Directory", "Registered System Users and Roles");
    }

    private void ExportToWord(DataTable dt, string fileName, string reportTitle)
    {
        StringBuilder sb = new StringBuilder();

        // 1. HTML Header and CSS for Word Styling
        sb.Append("<html xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:w='urn:schemas-microsoft-com:office:word' xmlns='http://www.w3.org/TR/REC-html40'>");
        sb.Append("<head><meta charset='utf-8'><style>");
        sb.Append("body { font-family: 'Segoe UI', Arial, sans-serif; margin: 40px; }");
        sb.Append(".brand { color: #1e40af; font-size: 28pt; font-weight: bold; }");
        sb.Append(".title { color: #64748b; font-size: 16pt; margin-bottom: 5px; }");
        sb.Append(".meta { color: #94a3b8; font-size: 10pt; margin-bottom: 30px; }");
        sb.Append("table { border-collapse: collapse; width: 100%; border: 1px solid #e2e8f0; }");
        sb.Append("th { background-color: #f8fafc; color: #1e293b; font-weight: bold; border: 1px solid #e2e8f0; padding: 12px; text-align: left; }");
        sb.Append("td { border: 1px solid #e2e8f0; padding: 10px; color: #334155; vertical-align: top; }");
        sb.Append(".footer { margin-top: 50px; font-size: 9pt; color: #cbd5e1; border-top: 1px solid #f1f5f9; padding-top: 10px; }");
        sb.Append("</style></head><body>");

        // 2. Report Header Section
        sb.Append("<div class='brand'>TASKPRO</div>");
        sb.Append("<div class='title'>" + reportTitle + "</div>");
        sb.Append("<div class='meta'>Report Generated: " + DateTime.Now.ToString("dddd, MMMM dd, yyyy HH:mm") + "</div>");
        sb.Append("<hr style='border: 0; border-top: 2px solid #1e40af;' /><br/>");

        // 3. Table Generation
        sb.Append("<table><thead><tr>");
        foreach (DataColumn col in dt.Columns)
        {
            sb.Append("<th>" + col.ColumnName + "</th>");
        }
        sb.Append("</tr></thead><tbody>");

        foreach (DataRow row in dt.Rows)
        {
            sb.Append("<tr>");
            foreach (var cell in row.ItemArray)
            {
                sb.Append("<td>" + cell.ToString() + "</td>");
            }
            sb.Append("</tr>");
        }
        sb.Append("</tbody></table>");

        // 4. Footer
        sb.Append("<div class='footer'>Confidential - TaskPro System Generated Document. Page 1 of 1</div>");
        sb.Append("</body></html>");

        // 5. Browser Download Stream
        string finalFileName = fileName + "_" + DateTime.Now.ToString("yyyyMMdd");
        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=" + finalFileName + ".doc");
        Response.Charset = "utf-8";
        Response.ContentType = "application/msword";
        Response.Output.Write(sb.ToString());
        Response.Flush();
        Response.End();
    }
}