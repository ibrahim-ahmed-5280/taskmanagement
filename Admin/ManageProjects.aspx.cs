using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Admin_ManageProjects : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            Response.Redirect("~/Login.aspx");

        if (!IsPostBack) LoadProjects();
    }

    private void LoadProjects(string search = "")
    {
        string query = @"SELECT P.ProjectID, P.ProjectName, P.StartDate, P.Status, U.Username 
                         FROM Projects P 
                         INNER JOIN Users U ON P.ManagerID = U.UserID";

        SqlParameter[] ps = null;
        if (!string.IsNullOrEmpty(search))
        {
            query += " WHERE P.ProjectName LIKE @s OR U.Username LIKE @s";
            ps = new SqlParameter[] { new SqlParameter("@s", "%" + search + "%") };
        }

        gvProjects.DataSource = DBHelper.RunProcedureSelect(query, ps);
        gvProjects.DataBind();
    }

    protected void btnSearch_Click(object sender, EventArgs e) { LoadProjects(txtSearchProj.Text.Trim()); }

    protected void gvProjects_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int pid = Convert.ToInt32(gvProjects.DataKeys[e.RowIndex].Value);
        DBHelper.RunProcedureExecute("DELETE FROM Projects WHERE ProjectID = @id", new SqlParameter[] { new SqlParameter("@id", pid) });
        LoadProjects();
    }
}