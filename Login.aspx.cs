using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;           // Required for DataTable
using System.Data.SqlClient; // Required for SqlParameter

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Optional: If user is already logged in, send them to dashboard
        if (Session["UserID"] != null)
        {
            Response.Redirect("Dashboard.aspx");
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        // 1. Prepare parameters for the stored procedure
        SqlParameter[] ps = {
            new SqlParameter("@User", txtUsername.Text.Trim()),
            new SqlParameter("@Pass", txtPassword.Text.Trim())
        };

        try
        {
            // 2. Call the DBHelper to run the login procedure
            DataTable dt = DBHelper.RunProcedureSelect("sp_UserLogin", ps);

            // 3. Check if a record was found
            if (dt.Rows.Count > 0)
            {
                // Store user info in Sessions for use on other pages
                Session["UserID"] = dt.Rows[0]["UserID"];
                Session["Username"] = dt.Rows[0]["Username"].ToString();
                Session["Role"] = dt.Rows[0]["RoleName"].ToString();
                Session["Email"] = dt.Rows[0]["Email"].ToString();

                // 4. Redirect to the Dashboard
                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                // Show error if user not found or inactive
                lblMsg.Text = "Invalid Username/Password or Account Inactive.";
            }
        }
        catch (Exception ex)
        {
            lblMsg.Text = "Error: " + ex.Message;
        }
    }
}