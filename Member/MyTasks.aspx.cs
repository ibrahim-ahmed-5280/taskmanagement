using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

public partial class Member_MyTasks : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Role"] == null || Session["Role"].ToString() != "Member")
            Response.Redirect("~/Dashboard.aspx");

        if (!IsPostBack)
            LoadMyTasks();
    }

    private void LoadMyTasks()
    {
        try
        {
            // Note: Added TaskFile to the SELECT query
            string query = "SELECT T.TaskID, T.Title, P.ProjectName, T.Status, T.DueDate, T.TaskFile " +
                           "FROM Tasks T " +
                           "INNER JOIN Projects P ON T.ProjectID = P.ProjectID " +
                           "WHERE T.AssignedTo = @uid " +
                           "ORDER BY T.Status DESC, T.DueDate ASC";

            SqlParameter[] ps = { new SqlParameter("@uid", Session["UserID"]) };
            gvMyTasks.DataSource = DBHelper.RunProcedureSelect(query, ps);
            gvMyTasks.DataBind();
        }
        catch (Exception)
        {
            // Handle error silently or log
        }
    }

    protected void gvMyTasks_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "MarkDone")
        {
            int tid = Convert.ToInt32(e.CommandArgument);

            // Find the FileUpload control in the specific row clicked
            GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
            FileUpload fu = (FileUpload)row.FindControl("fuDoc");

            string savedPath = "";

            // 1. Check and Save the Uploaded File
            if (fu != null && fu.HasFile)
            {
                try
                {
                    string fileName = "Task_" + tid + "_" + Path.GetFileName(fu.FileName);
                    string folderPath = Server.MapPath("~/Uploads/");

                    // Create folder if it doesn't exist
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    fu.SaveAs(Path.Combine(folderPath, fileName));
                    savedPath = "~/Uploads/" + fileName; // Path to store in DB
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("File Upload Error: " + ex.Message);
                }
            }

            // 2. Update Database (TaskFile column)
            string updateSql = "UPDATE Tasks SET Status = 'Completed', TaskFile = @file WHERE TaskID = @tid";
            SqlParameter[] ps = {
                new SqlParameter("@file", (object)savedPath ?? DBNull.Value),
                new SqlParameter("@tid", tid)
            };
            DBHelper.RunProcedureExecute(updateSql, ps);

            // 3. Notify Manager
            NotifyManagerOfCompletion(tid);

            // 4. Refresh List
            LoadMyTasks();
        }
    }

    private void NotifyManagerOfCompletion(int tid)
    {
        string query = "SELECT U.Email, U.Username AS ManagerName, T.Title, P.ProjectName " +
                       "FROM Users U " +
                       "INNER JOIN Projects P ON U.UserID = P.ManagerID " +
                       "INNER JOIN Tasks T ON P.ProjectID = T.ProjectID " +
                       "WHERE T.TaskID = @tid";

        DataTable dt = DBHelper.RunProcedureSelect(query, new SqlParameter[] { new SqlParameter("@tid", tid) });

        if (dt != null && dt.Rows.Count > 0)
        {
            string managerEmail = dt.Rows[0]["Email"].ToString();
            string managerName = dt.Rows[0]["ManagerName"].ToString();
            string taskTitle = dt.Rows[0]["Title"].ToString();
            string projectName = dt.Rows[0]["ProjectName"].ToString();
            string memberName = Session["Username"].ToString();

            string subject = "Task Finished: " + taskTitle;

            string body = string.Format(
                "<div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #e2e8f0; border-radius: 12px;'>" +
                    "<h2 style='color: #10b981;'>Documentation Submitted</h2>" +
                    "<p>Hello <b>{0}</b>,</p>" +
                    "<p><b>{1}</b> has completed a task and uploaded documentation.</p>" +
                    "<hr style='border: 0; border-top: 1px solid #e2e8f0; margin: 20px 0;' />" +
                    "<p><b>Project:</b> {2}</p>" +
                    "<p><b>Task:</b> {3}</p>" +
                    "<p>You can view the documentation in your Manage Tasks portal.</p>" +
                "</div>",
                managerName, memberName, projectName, taskTitle);

            EmailHelper.SendNotification(managerEmail, subject, body);
        }
    }

    protected string GetStatusBadgeClass(string status)
    {
        string baseClass = "px-3 py-1 rounded-full text-xs font-bold ";
        return (status == "Completed") ? (baseClass + "bg-emerald-100 text-emerald-700") : (baseClass + "bg-amber-100 text-amber-700");
    }
}