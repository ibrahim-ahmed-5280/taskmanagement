using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class Manager_AssignTasks : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
        {
            Response.Redirect("~/Dashboard.aspx");
        }

        if (!IsPostBack)
        {
            LoadDropdowns();
        }
    }

    private void LoadDropdowns()
    {
        try
        {
            string projQuery = "SELECT ProjectID, ProjectName FROM Projects WHERE ManagerID = @mid AND Status != 'Completed'";
            SqlParameter[] p1 = { new SqlParameter("@mid", Session["UserID"]) };
            DataTable dtProj = DBHelper.RunProcedureSelect(projQuery, p1);

            ddlProjects.DataSource = dtProj;
            ddlProjects.DataTextField = "ProjectName";
            ddlProjects.DataValueField = "ProjectID";
            ddlProjects.DataBind();
            ddlProjects.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Project --", "0"));

            string memQuery = "SELECT UserID, Username FROM Users WHERE RoleName = 'Member'";
            DataTable dtMem = DBHelper.RunProcedureSelect(memQuery, null);

            ddlMembers.DataSource = dtMem;
            ddlMembers.DataTextField = "Username";
            ddlMembers.DataValueField = "UserID";
            ddlMembers.DataBind();
            ddlMembers.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Member --", "0"));
        }
        catch (Exception ex)
        {
            ShowMessage("Error loading data: " + ex.Message, false);
        }
    }

    protected void btnAssign_Click(object sender, EventArgs e)
    {
        if (ddlProjects.SelectedValue == "0" || ddlMembers.SelectedValue == "0" || string.IsNullOrEmpty(txtTitle.Text))
        {
            ShowMessage("Please fill in Project, Title, and Member.", false);
            return;
        }

        try
        {
            string query = "INSERT INTO Tasks (Title, Description, ProjectID, AssignedTo, Status, DueDate) " +
                           "VALUES (@title, @desc, @pid, @uid, 'Pending', @due)";

            SqlParameter[] ps = {
                new SqlParameter("@title", txtTitle.Text.Trim()),
                new SqlParameter("@desc", txtTaskDesc.Text.Trim()),
                new SqlParameter("@pid", ddlProjects.SelectedValue),
                new SqlParameter("@uid", ddlMembers.SelectedValue),
                new SqlParameter("@due", txtDueDate.Text)
            };

            DBHelper.RunProcedureExecute(query, ps);

            SendEmailToMember(ddlMembers.SelectedValue, txtTitle.Text.Trim(), txtDueDate.Text);

            ShowMessage("Task assigned and email sent successfully!", true);

            txtTitle.Text = "";
            txtTaskDesc.Text = "";
            txtDueDate.Text = "";
            ddlProjects.SelectedIndex = 0;
            ddlMembers.SelectedIndex = 0;

            ScriptManager.RegisterStartupScript(this, GetType(), "HideMsg", "hideLabel();", true);
        }
        catch (Exception ex)
        {
            ShowMessage("Database Error: " + ex.Message, false);
        }
    }

    private void SendEmailToMember(string userId, string taskTitle, string deadline)
    {
        try
        {
            string emailQuery = "SELECT Email, Username FROM Users WHERE UserID = @uid";
            DataTable dt = DBHelper.RunProcedureSelect(emailQuery, new SqlParameter[] { new SqlParameter("@uid", userId) });

            if (dt != null && dt.Rows.Count > 0)
            {
                string memberEmail = dt.Rows[0]["Email"].ToString();
                string memberName = dt.Rows[0]["Username"].ToString();

                string subject = "New Task Assigned: " + taskTitle;

                // Using string.Format for VS 2013 Compatibility
                string body = string.Format(
                    "<div style='font-family: sans-serif; border: 1px solid #e2e8f0; padding: 25px; border-radius: 15px; max-width: 600px;'>" +
                        "<h2 style='color: #2563eb; margin-top: 0;'>Hello {0},</h2>" +
                        "<p style='color: #475569; line-height: 1.6;'>A new task has been assigned to you in the <b>TaskPro</b> system.</p>" +
                        "<div style='background-color: #f8fafc; padding: 15px; border-radius: 10px; margin: 20px 0;'>" +
                            "<p style='margin: 5px 0;'><b>Task:</b> {1}</p>" +
                            "<p style='margin: 5px 0;'><b>Deadline:</b> {2}</p>" +
                        "</div>" +
                        "<p style='color: #475569;'>Please log in to your dashboard to view full details.</p>" +
                    "</div>",
                    memberName, taskTitle, deadline);

                EmailHelper.SendNotification(memberEmail, subject, body);
            }
        }
        catch (Exception)
        {
            // Fail silently so DB transaction completes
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