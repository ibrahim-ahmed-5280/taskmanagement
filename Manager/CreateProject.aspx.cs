using System;
using System.Data.SqlClient;

public partial class Manager_CreateProject : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Only allow Managers to access this page
        if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            Response.Redirect("~/Dashboard.aspx");
    }

    protected void btnCreate_Click(object sender, EventArgs e)
    {
        try
        {
            // Validation
            if (string.IsNullOrEmpty(txtProjName.Text))
            {
                ShowMessage("Please enter a project name.", false);
                return;
            }

            string query = "INSERT INTO Projects (ProjectName,Description, StartDate, EndDate, ManagerID, Status) VALUES (@name, @start, @end, @mid, 'Active')";

            SqlParameter[] ps = {
                new SqlParameter("@name", txtProjName.Text.Trim()),
                new SqlParameter("@desc", txtDescription.Text.Trim()),
                new SqlParameter("@start", txtStartDate.Text),
                new SqlParameter("@end", txtEndDate.Text),
                new SqlParameter("@mid", Session["UserID"]) // Automatically links to the logged-in Manager
            };

            DBHelper.RunProcedureExecute(query, ps);

            ShowMessage("Project '" + txtProjName.Text + "' has been created successfully!", true);

            // Clear fields
            txtProjName.Text = ""; txtStartDate.Text = ""; txtEndDate.Text = "";
        }
        catch (Exception ex)
        {
            ShowMessage("Database Error: " + ex.Message, false);
        }
    }

    private void ShowMessage(string msg, bool isSuccess)
    {
        lblMsg.Text = msg;
        lblMsg.Visible = true;
        lblMsg.CssClass = isSuccess ?
            "block text-center mt-4 p-3 rounded-xl bg-green-50 text-green-700 border border-green-100" :
            "block text-center mt-4 p-3 rounded-xl bg-red-50 text-red-700 border border-red-100";
    }
}