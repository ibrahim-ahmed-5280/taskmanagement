using System;
using System.Data;
using System.Data.SqlClient;

public partial class Manager_ManageTasks : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
        {
            Response.Redirect("~/Dashboard.aspx");
        }

        if (!IsPostBack)
        {
            LoadTasks();
        }
    }

    private void LoadTasks()
    {
        try
        {
            // Join Tasks with Projects (to get Proj Name) and Users (to get Assigned Member Name)
            string query = @"SELECT T.Title, P.ProjectName, U.Username, T.Status, T.DueDate 
                             FROM Tasks T
                             INNER JOIN Projects P ON T.ProjectID = P.ProjectID
                             INNER JOIN Users U ON T.AssignedTo = U.UserID
                             WHERE P.ManagerID = @mid
                             ORDER BY T.DueDate ASC";

            SqlParameter[] ps = { new SqlParameter("@mid", Session["UserID"]) };

            DataTable dt = DBHelper.RunProcedureSelect(query, ps);
            gvTasks.DataSource = dt;
            gvTasks.DataBind();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Task Load Error: " + ex.Message);
        }
    }

    // Helper to style the badges based on status
    protected string GetStatusClass(string status)
    {
        string baseClass = "px-3 py-1 rounded-full text-xs font-bold ";
        switch (status.ToLower())
        {
            case "completed": return baseClass + "bg-emerald-100 text-emerald-700";
            case "in progress": return baseClass + "bg-blue-100 text-blue-700";
            default: return baseClass + "bg-slate-100 text-slate-600";
        }
    }
}