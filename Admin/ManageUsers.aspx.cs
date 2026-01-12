using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ManageUsers : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Security check: only Admins allowed
        if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            Response.Redirect("~/Dashboard.aspx");

        if (!IsPostBack) LoadUsers();
    }

    private void LoadUsers(string search = "")
    {
        // FILTER: Specifically exclude 'Admin' role from the list
        string query = "SELECT UserID, Username, Email, RoleName, IsActive FROM Users WHERE RoleName != 'Admin'";
        SqlParameter[] ps = null;

        if (!string.IsNullOrEmpty(search))
        {
            query += " AND (Username LIKE @s OR Email LIKE @s)";
            ps = new SqlParameter[] { new SqlParameter("@s", "%" + search + "%") };
        }

        query += " ORDER BY UserID DESC";
        gvUsers.DataSource = DBHelper.RunProcedureSelect(query, ps);
        gvUsers.DataBind();
    }

    protected void btnSaveUser_Click(object sender, EventArgs e)
    {
        try
        {
            // 1. Basic Validation
            if (string.IsNullOrEmpty(ddlRole.SelectedValue))
            {
                ShowMessage("Please select a role (Manager or Member).", true);
                return;
            }

            if (string.IsNullOrEmpty(txtNewUser.Text) || string.IsNullOrEmpty(txtNewPass.Text))
            {
                ShowMessage("Username and Password are required.", true);
                return;
            }

            // 2. Prepare the Insert Query
            string query = "INSERT INTO Users (Username, Password, Email, RoleName, IsActive) VALUES (@u, @p, @e, @r, 1)";

            SqlParameter[] ps = {
            new SqlParameter("@u", txtNewUser.Text.Trim()),
            new SqlParameter("@p", txtNewPass.Text.Trim()), // Note: Ideally, use hashing here for security
            new SqlParameter("@e", txtNewEmail.Text.Trim()),
            new SqlParameter("@r", ddlRole.SelectedValue)
        };

            // 3. Execute via DBHelper
            DBHelper.RunProcedureExecute(query, ps);

            // 4. Success Actions
            // Clear the textboxes so they are ready for the next entry
            txtNewUser.Text = "";
            txtNewPass.Text = "";
            txtNewEmail.Text = "";
            ddlRole.SelectedIndex = 0;

            // Show green success message and refresh the table
            ShowMessage("User registered successfully!", false);
            LoadUsers();
        }
        catch (SqlException ex)
        {
            // 2627 is the SQL Server error code for Unique Constraint Violation (Duplicate)
            if (ex.Number == 2627)
            {
                if (ex.Message.Contains("UQ_User_Email") || ex.Message.ToLower().Contains("email"))
                {
                    ShowMessage("This email is already registered. Please use a different one.", true);
                }
                else
                {
                    ShowMessage("This username is already taken. Please try another.", true);
                }
            }
            else
            {
                ShowMessage("A database error occurred: " + ex.Message, true);
            }
        }
        catch (Exception ex)
        {
            // Catch any other unexpected errors
            ShowMessage("System Error: " + ex.Message, true);
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e) { LoadUsers(txtSearch.Text.Trim()); }

    protected void btnReset_Click(object sender, EventArgs e) { txtSearch.Text = ""; LoadUsers(); }

    protected void btnToggle_Click(object sender, EventArgs e)
    {
        int uid = Convert.ToInt32(((LinkButton)sender).CommandArgument);
        DBHelper.RunProcedureExecute("sp_ToggleUserStatus", new SqlParameter[] { new SqlParameter("@UID", uid) });
        LoadUsers(txtSearch.Text.Trim());
    }

    protected void gvUsers_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int uid = Convert.ToInt32(gvUsers.DataKeys[e.RowIndex].Value);
        string query = "DELETE FROM Users WHERE UserID = @id";
        DBHelper.RunProcedureExecute(query, new SqlParameter[] { new SqlParameter("@id", uid) });
        LoadUsers();
        ShowMessage("User deleted successfully.", false);
    }

    protected void gvUsers_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gvUsers.EditIndex = e.NewEditIndex;
        LoadUsers(txtSearch.Text.Trim());
    }

    protected void gvUsers_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvUsers.EditIndex = -1;
        LoadUsers(txtSearch.Text.Trim());
    }

    protected void gvUsers_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int uid = Convert.ToInt32(gvUsers.DataKeys[e.RowIndex].Value);
        GridViewRow row = gvUsers.Rows[e.RowIndex];

        string email = ((TextBox)row.FindControl("txtEditEmail")).Text;
        string role = ((DropDownList)row.FindControl("ddlEditRole")).SelectedValue;

        string query = "UPDATE Users SET Email=@e, RoleName=@r WHERE UserID=@id";
        SqlParameter[] ps = { 
            new SqlParameter("@e", email), 
            new SqlParameter("@r", role), 
            new SqlParameter("@id", uid) 
        };

        DBHelper.RunProcedureExecute(query, ps);
        gvUsers.EditIndex = -1;
        LoadUsers();
        ShowMessage("User updated successfully!", false);
    }
    private void ShowMessage(string msg, bool isError)
    {
        lblUserMsg.Text = msg;
        lblUserMsg.Visible = true;
        lblUserMsg.Style.Add("display", "block"); // Force show

        if (isError)
            lblUserMsg.CssClass = "ml-4 text-red-600 bg-red-50 p-2 rounded-lg font-bold border border-red-200";
        else
            lblUserMsg.CssClass = "ml-4 text-green-600 bg-green-50 p-2 rounded-lg font-bold border border-green-200";

        ScriptManager.RegisterStartupScript(this, GetType(), "hideMsg", "hideMessage();", true);
    }
}