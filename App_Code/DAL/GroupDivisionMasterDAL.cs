using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for GroupDivisionMasterDAL
/// </summary>
public class GroupDivisionMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public GroupDivisionMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveGroup(GroupMaster GroupBo)
    {
        string sql = null;
        OleDbCommand cmd = null;
        try
        {
            if (GroupBo.BtnType.Equals("Save"))
            {
                sql = "INSERT INTO GROUPMASTER(GROUPID,GROUPNAME,GROUPDESC,ENTRYBY,ENTRYDATE,ENTITYCODE) VALUES(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_PAYERAGENT'),?,?,?,sysdatetime(),?)";
            }
            else
            {
                sql = "UPDATE GROUPMASTER SET GROUPNAME=?,GROUPDESC=?,ENTRYBY=?,ENTRYDATE=sysdatetime(),ENTITYCODE=?  WHERE GROUPID=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vGROUPNAME", GroupBo.GroupName);
            cmd.Parameters.AddWithValue("@vGROUPDESC", GroupBo.GroupDesc);
            cmd.Parameters.AddWithValue("@vENTRYBY", GroupBo.EntryBy);
            cmd.Parameters.AddWithValue("@ventitycode", GroupBo.EntityCode);

            if (GroupBo.BtnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vGROUPID", GroupBo.GroupId);
            }

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            { cmd.Dispose(); }
        }
    }

    public DataTable GetGroupMaster(string EntityCode)
    {
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        try
        {
            string selectQry = "SELECT  GROUPID,GROUPNAME,GROUPDESC,ENTRYBY,CONVERT(VARCHAR(10),ENTRYDATE,103)ENTRYDATE  FROM GROUPMASTER  WHERE ENTITYCODE=? ORDER BY LOWER(GROUPNAME)";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", EntityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string[] GetGroupCode(string entitycode, string entitytype)
    {
        //string[] getgroup = new string[2];
        string[] getgroup = null;
        SqlCommand cmd = null;
        SqlDataReader odr = null;
        try
        {
            string selectQuery = "";
            switch (entitytype.Trim())
            {
                case "H":
                    selectQuery = "SELECT a.groupname,b.LOC FROM GROUP_AFFILIATION a,MASTERHOSPITAL b,MASTERGROUP c where a.GROUPNAME=c.GROUPNAME and a.HOSPCODE=b.HOSPCODE and a.hospcode=@ventitycode AND c.ENTITYTYPE=@ventitytype";
                    break;
                case "D":
                    selectQuery = "SELECT a.groupname,b.LOC FROM GROUP_AFFILIATION a,MASTERDCLAB b,MASTERGROUP c where a.GROUPNAME=c.GROUPNAME and a.HOSPCODE=b.DCLABCODE and a.hospcode=@ventitycode AND c.ENTITYTYPE=@ventitytype";
                    break;
               
            }

            if (selectQuery.Length > 2)
            {
                cmd = new SqlCommand(selectQuery, conn1);
                cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                cmd.Parameters.AddWithValue("@ventitytype", entitytype);
                conn1.Open();
                odr = cmd.ExecuteReader();
                if (odr.Read())
                {
                    getgroup = new string[2];
                    getgroup[0] = (odr["GROUPNAME"].ToString()!=null) ? odr["GROUPNAME"].ToString() : "";
                    getgroup[1] = (odr["LOC"].ToString() != null)? odr["LOC"].ToString() : "";
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return getgroup;
    }
    #endregion
}
