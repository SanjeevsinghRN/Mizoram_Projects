using System;
using System.Collections.Generic;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
/// <summary>
/// Summary description for ForumDAL
/// </summary>
public class ForumDAL
{
    public static SqlConnection conn2 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
	public ForumDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public DataTable FillForumSubject(string entitycode)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        string sql = "";
        try
        {
            sql = "SELECT * FROM  ForumSubjects WHERE ENTITYCODE=@vENTITYCODE order by SubjectName ASC";
            cmd = new SqlCommand(sql, conn2);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return dt;
    }

    public DataTable FillMyThreads(string hospcode, string userid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("Forum_GetHospThreads", conn2);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@hospCode", hospcode);
            cmd.Parameters.AddWithValue("@userId", userid);

            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return dt;
    }

    public DataTable FillTpaThreads(string entityCode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("Forum_GetTpaThreads", conn2);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entityCode", entityCode);

            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return dt;
    }

    public void InsertForumDetails(string entityCode, string userId, string message, int subjectCode, string hospCode, string userRole, string ownerType)
    {
        SqlCommand cmd = null;       
        try
        {
            conn2.Open();
            cmd = new SqlCommand("Forum_AddThread", conn2);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", SqlDbType.Text).Value = entityCode;
            cmd.Parameters.AddWithValue("@UserId", SqlDbType.Text).Value = userId;
            cmd.Parameters.AddWithValue("@ThreadText", SqlDbType.Text).Value = message;
            cmd.Parameters.AddWithValue("@SubjectCode", SqlDbType.Int).Value = subjectCode;
            cmd.Parameters.AddWithValue("@HospCode", SqlDbType.Text).Value = hospCode;
            cmd.Parameters.AddWithValue("@UserRole", SqlDbType.Text).Value = userRole;
            cmd.Parameters.AddWithValue("@OwnerType", SqlDbType.Text).Value = ownerType;

            cmd.ExecuteNonQuery();
            //return null;
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }


    public DataTable FillReplies(int threadId)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("Forum_GetReplies", conn2);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ThreadId", threadId);

            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return dt;
    }

    public DataTable FillForumMis(string entityCode, int subjectCode, string hospCode, string threadId, string userId, string fromDate, string toDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("Forum_GetMIS_Threads", conn2);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@entityCode", entityCode);
            //cmd.Parameters.AddWithValue("@subjectCode", subjectCode);

            if (subjectCode > 0)
                cmd.Parameters.AddWithValue("@subjectCode", subjectCode);
            else
                cmd.Parameters.AddWithValue("@subjectCode", DBNull.Value);

            if (!String.IsNullOrEmpty(hospCode))
                cmd.Parameters.AddWithValue("@hospCode", hospCode);
            else
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
          
            if(threadId !=null)
                cmd.Parameters.AddWithValue("@ThreadId", threadId);
            else
                cmd.Parameters.AddWithValue("@ThreadId", DBNull.Value);

            if (userId != null)
                cmd.Parameters.AddWithValue("@userId", userId);
            else
                cmd.Parameters.AddWithValue("@userId", DBNull.Value);

            cmd.Parameters.AddWithValue("@fromDate", fromDate);
            cmd.Parameters.AddWithValue("@toDate", toDate);

            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return dt;
    }

    public void InsertForumReply(string entityCode, string userId, string message, int threadId, string hospCode, string userRole, string ownerType)
    {
        SqlCommand cmd = null;
        try
        {
            conn2.Open();
            cmd = new SqlCommand("Forum_AddReply", conn2);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", SqlDbType.Text).Value = entityCode;
            cmd.Parameters.AddWithValue("@HospCode", SqlDbType.Text).Value = hospCode;
            cmd.Parameters.AddWithValue("@UserId", SqlDbType.Text).Value = userId;
            cmd.Parameters.AddWithValue("@ThreadId", SqlDbType.Int).Value = threadId;
            cmd.Parameters.AddWithValue("@ThreadText", SqlDbType.Text).Value = message;
            cmd.Parameters.AddWithValue("@UserRole", SqlDbType.Text).Value = userRole;
            cmd.Parameters.AddWithValue("@OwnerType", SqlDbType.Text).Value = ownerType;

            cmd.ExecuteNonQuery();
            //return null;
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }
}