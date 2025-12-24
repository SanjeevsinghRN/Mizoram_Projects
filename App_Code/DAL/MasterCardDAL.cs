using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Web;
using System.Data.SqlClient;
/// <summary>
/// Summary description for MasterCardDAL
/// </summary>
public class MasterCardDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    OleDbCommand cmd = null;
    OleDbDataAdapter da = null;
    DataTable dt = null;
    #endregion

    #region CONSTRUCTOR
    public MasterCardDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable CreateCardTypeCache(string entitycode)
    {
        dt = new DataTable();
        
        try
        {
            string selectQry = "SELECT  CARDID,CARDTYPE,CARDDESC,ENTRYBY,CONVERT(varchar(10),ENTRYDATE,103)ENTRYDATE  FROM MASTERCARDTYPE  WHERE ENTITYCODE=? ORDER BY UPPER(CARDTYPE)";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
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

    public void SaveCard(MasterCardType card)
    {
        string sql = null;
        try
        {
            if (card.BtnType.Equals("Save"))
            {
                sql = "INSERT INTO MASTERCARDTYPE(CARDID,CARDTYPE,CARDDESC,ENTRYBY,ENTRYDATE,ENTITYCODE) VALUES(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HCOMM_OTID'),?,?,?,sysdatetime(),?)";
            }
            else
            {
                sql = "UPDATE MASTERCARDTYPE SET CARDTYPE=?,CARDDESC=?,ENTRYBY=?,ENTRYDATE=sysdatetime(),ENTITYCODE=?  WHERE CARDID=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vITEMTYPE", card.CardName);
            cmd.Parameters.AddWithValue("@vITEMDESC", card.CardDesc);
            cmd.Parameters.AddWithValue("@vENTRYBY", card.EntryBy);
            cmd.Parameters.AddWithValue("@ventitycode", card.EntityCode);
            if (card.BtnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vITEMID", card.CardId);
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

    public void GetCardType(string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        string selectQry = "SELECT  CARDID,UPPER(CARDTYPE) CARDTYPE FROM MASTERCARDTYPE  WHERE ENTITYCODE=@entitycode ORDER BY UPPER(CARDTYPE)";
       
        try
        {
            dt = new DataTable();
            cmd = new SqlCommand(selectQry, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            string cachekey = entitycode + "EnablePayerCardType";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerCardType";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if(cmd != null) cmd.Dispose();
            if (dt != null) dt.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }
    #endregion
}
