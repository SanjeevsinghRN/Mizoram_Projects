using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Web;

public class PEDMasterDAL
{
    #region CONSTRUCTOR
	public PEDMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    #endregion

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region PUBLIC METHODS
    public DataTable GetPEDMASTER()
    {
        string cachekey = "";
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        try
        {
            oda = new OleDbDataAdapter("SELECT * FROM PEDMASTER ORDER BY PED ", conn);
            dt = new DataTable();
            oda.Fill(dt);
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if(oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdateInsertTaxServiceTDS_Insurance(string Claimsddlvalue, string ReImburseddlvalue, string Memberddlvalue, string PEDField, string PEDID, string Flag)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "";
            if (Flag == "Save")
            {
                sql = "INSERT INTO PEDMASTER(CLAIMSPED,REIMBURSEPED,MEMBERSHIPPED,PED,PEDID) VALUES(?,?,?,?,sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HRNEWSID'))";
            }
            else
            {
                sql = "Update PEDMASTER set CLAIMSPED=?,REIMBURSEPED=?,MEMBERSHIPPED=?,PED=? where PEDID=?";
                   
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CLAIMSPED", Claimsddlvalue);
            cmd.Parameters.AddWithValue("@REIMBURSEPED", ReImburseddlvalue);
            cmd.Parameters.AddWithValue("@MEMBERSHIPPED", Memberddlvalue);
            cmd.Parameters.AddWithValue("@PED", PEDField);
            if (Flag == "Update")
            {
                cmd.Parameters.AddWithValue("@PEDID", PEDID);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public DataTable FillPED()
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            sql = "SELECT * FROM PEDMASTER ORDER BY PED";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
           throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if(da!=null)da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
