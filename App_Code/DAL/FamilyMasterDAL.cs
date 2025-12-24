using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for VillageCardFamilyMasterDAL
/// </summary>
public class FamilyMasterDAL
{ 
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    OleDbCommand cmd = null;
    OleDbDataAdapter da = null;
    #endregion

    #region CONSTRUCTOR
    public FamilyMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable CreateFamilyTypeCache(string entitycode)
    {
        DataTable dt = null; 
        string selectQry = "SELECT  FAMILYID,FAMILYNAME,FAMILYDESC,ENTRYBY,CONVERT(varchar(10),ENTRYDATE,103)ENTRYDATE  FROM MASTERFAMILYTYPE  WHERE ENTITYCODE=? ORDER BY UPPER(FAMILYNAME)";
        try
        {
            dt =new DataTable();
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void SaveFamily(MasterFamilyType family)
    {
        string sql = "";
      try
        {
            if (family.BtnType.Equals("Save"))
            {
                sql = "INSERT INTO MASTERFAMILYTYPE(FAMILYID,FAMILYNAME,FAMILYDESC,ENTRYBY,ENTRYDATE,ENTITYCODE) VALUES(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HCOMM_OTID'),?,?,?,sysdatetime(),?)";
            }
            else
            {
                sql = "UPDATE MASTERFAMILYTYPE SET FAMILYNAME=?,FAMILYDESC=?,ENTRYBY=?,ENTRYDATE=sysdatetime(),ENTITYCODE=?  WHERE FAMILYID=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vINVENTORYTYPE", family.FamilyName);
            cmd.Parameters.AddWithValue("@vINVENTORYDESC", family.FamilyDesc);
            cmd.Parameters.AddWithValue("@vENTRYBY", family.EntryBy);
            cmd.Parameters.AddWithValue("@ventitycode", family.EntityCode);
            if (family.BtnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vINVENTORYID", family.FamilyId);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
               
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable GetFamilyType(string entitycode)
    {
        DataTable dt = null;
        SqlCommand cmd1 = null;
        SqlDataAdapter da1 = null;
        try
        {
            dt = new DataTable();
            string selectQry = "SELECT  FAMILYID,UPPER(FAMILYNAME) FAMILYNAME FROM MASTERFAMILYTYPE  WHERE ENTITYCODE=@entitycode ORDER BY UPPER(FAMILYNAME)";
            cmd1 = new SqlCommand(selectQry, conn1);
            cmd1.Parameters.AddWithValue("@entitycode", entitycode);
            da1 = new SqlDataAdapter(cmd1);
            da1.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd1 != null) { cmd1.Dispose(); }
            if (da1 != null) { da1.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    } 
    #endregion
}
