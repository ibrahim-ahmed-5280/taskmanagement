using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class DBHelper
{
    private static string connStr = ConfigurationManager.ConnectionStrings["MyDbConn"].ConnectionString;

    // Helper to determine if the string is a Stored Procedure or Raw SQL
    private static void SetCommandType(SqlCommand cmd, string cmdText)
    {
        string text = cmdText.Trim().ToUpper();
        if (text.StartsWith("SELECT") || text.StartsWith("INSERT") || text.StartsWith("UPDATE") || text.StartsWith("DELETE"))
        {
            cmd.CommandType = CommandType.Text;
        }
        else
        {
            cmd.CommandType = CommandType.StoredProcedure;
        }
    }

    public static DataTable RunProcedureSelect(string cmdText, SqlParameter[] ps = null)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(cmdText, conn))
            {
                SetCommandType(cmd, cmdText);

                if (ps != null)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddRange(ps);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt); // This will no longer crash
                return dt;
            }
        }
    }

    public static int RunProcedureExecute(string cmdText, SqlParameter[] ps = null)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(cmdText, conn))
            {
                SetCommandType(cmd, cmdText);

                if (ps != null)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddRange(ps);
                }

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}