using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Site : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // 1. Session Protection: Redirect to Login if session expires
        if (Session["UserID"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        else
        {
            // 2. Set User Details in Sidebar
            string username = Session["Username"].ToString();
            string role = Session["Role"].ToString();

            litUserName.Text = username;
            litUserRole.Text = role;
            litAvatar.Text = username.Substring(0, 1); // First letter for avatar

            // 3. Show/Hide Menu Items based on Role
            if (role == "Admin")
            {
                phAdminLinks.Visible = true;
            }
            else if (role == "Manager")
            {
                phManagerLinks.Visible = true;
            }
            else if (role == "Member")
            {
                phMemberLinks.Visible = true;
            }
        }
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        // Clear session and go back to login
        Session.Abandon();
        Session.Clear();
        Response.Redirect("~/Login.aspx");
    }
}