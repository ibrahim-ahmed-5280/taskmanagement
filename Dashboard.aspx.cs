using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Dashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // 1. Security check: Ensure user is logged in
        if (Session["UserID"] == null || Session["Role"] == null)
        {
            Response.Redirect("Login.aspx");
        }

        if (!IsPostBack)
        {
            LoadCards();
        }
    }

    private void LoadCards()
    {
        try
        {
            string role = Session["Role"].ToString();
            int uid = Convert.ToInt32(Session["UserID"]);
            DataTable dt;

            // 2. Prepare the helper table for the "Pretty" Repeater
            DataTable displayTable = new DataTable();
            displayTable.Columns.Add("Label");
            displayTable.Columns.Add("Value");
            displayTable.Columns.Add("IconClass");
            displayTable.Columns.Add("BgClass");
            displayTable.Columns.Add("TextClass");

            // 3. Fetch data based on the logged-in User's Role
            if (role == "Admin")
                dt = DBHelper.RunProcedureSelect("sp_GetAdminDashboardCards");
            else if (role == "Manager")
                dt = DBHelper.RunProcedureSelect("sp_GetManagerDashboardCards", new SqlParameter[] { new SqlParameter("@ManagerID", uid) });
            else
                dt = DBHelper.RunProcedureSelect("sp_GetMemberDashboardCards", new SqlParameter[] { new SqlParameter("@MemberID", uid) });

            if (dt != null && dt.Rows.Count > 0)
            {
                // Iterate through every column returned by the Stored Procedure
                foreach (DataColumn col in dt.Columns)
                {
                    // Clean label: "Card1_TotalUsers" -> "Total Users"
                    string rawLabel = col.ColumnName;
                    string cleanLabel = rawLabel.Contains("_") ? rawLabel.Split('_')[1] : rawLabel;
                    string val = dt.Rows[0][col].ToString();

                    // 4. Dynamic Styling Logic (Icons & Colors for all 6 Card types)
                    string icon = "fa-solid fa-chart-line"; // Default fallback
                    string bg = "bg-slate-50";             // Default fallback
                    string text = "text-slate-600";         // Default fallback

                    string searchKey = cleanLabel.ToLower();

                    // Logic for Admin & Manager shared cards
                    if (searchKey.Contains("user"))
                    {
                        icon = "fa-solid fa-user-shield"; bg = "bg-blue-50"; text = "text-blue-600";
                    }
                    else if (searchKey.Contains("project"))
                    {
                        icon = "fa-solid fa-folder-tree"; bg = "bg-indigo-50"; text = "text-indigo-600";
                    }
                    else if (searchKey.Contains("teamtasks") || (searchKey.Contains("task") && !searchKey.Contains("done")))
                    {
                        icon = "fa-solid fa-list-check"; bg = "bg-amber-50"; text = "text-amber-600";
                    }
                    else if (searchKey.Contains("done") || searchKey.Contains("compl"))
                    {
                        icon = "fa-solid fa-circle-check"; bg = "bg-emerald-50"; text = "text-emerald-600";
                    }
                    // Logic for the 3 additional Manager cards
                    else if (searchKey.Contains("pending"))
                    {
                        icon = "fa-solid fa-clock"; bg = "bg-orange-50"; text = "text-orange-600";
                    }
                    else if (searchKey.Contains("delayed"))
                    {
                        icon = "fa-solid fa-triangle-exclamation"; bg = "bg-red-50"; text = "text-red-600";
                    }
                    else if (searchKey.Contains("member"))
                    {
                        icon = "fa-solid fa-user-group"; bg = "bg-purple-50"; text = "text-purple-600";
                    }

                    displayTable.Rows.Add(cleanLabel, val, icon, bg, text);
                }
            }

            // 5. Bind the processed data to the UI Repeater
            rptCards.DataSource = displayTable;
            rptCards.DataBind();
        }
        catch (Exception ex)
        {
            // Log error for debugging purposes
            System.Diagnostics.Debug.WriteLine("Dashboard Load Error: " + ex.Message);
        }
    }
}