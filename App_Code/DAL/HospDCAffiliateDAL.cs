using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for HospDCAffiliateDAL
/// </summary>
public class HospDCAffiliateDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HospDCAffiliateDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillHospDcAffGrid(string serachkey)
    {
        string selectQry = "";
        string conquery = "";
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        DataTable dt = new DataTable();
        try
        {
            if (serachkey.Length > 2)
            {
                conquery = " WHERE (UPPER(a.HOSPNAME) like '%'+ ? +'%' or UPPER(a.HOSPCODE) like '%'+ ? +'%')";
            }

            selectQry = "SELECT a.HOSPNAME,a.HOSPCODE,CASE WHEN b.ENABLED='Y' THEN 'Y' ELSE 'N' END ENABLED,CASE WHEN b.ENABLED IS NULL THEN 'I' ELSE 'U' END DBOPERATION FROM MASTERHOSPITAL a LEFT  OUTER JOIN HOSP_DCAFFILIATE b ON (a.HOSPCODE=b.ENTITYCODE) ";
            selectQry = selectQry + conquery + " ORDER BY UPPER(a.HOSPNAME)";
            cmd = new OleDbCommand(selectQry, conn);
            da = new OleDbDataAdapter(cmd);
            if (serachkey.Length > 2)
            {
                cmd.Parameters.AddWithValue("@param1", serachkey);
                cmd.Parameters.AddWithValue("@param2", serachkey);
            }
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void EnableDisableAff(string dbope, char status, string ENTITYCODE)
    {
        string sql = null;
        OleDbCommand cmd = null;
        try
        {
            if (dbope.Equals("I"))
            {
                sql = "INSERT INTO HOSP_DCAFFILIATE(ENABLED,ENTITYCODE) VALUES(?,?)";
            }
            else
            {
                sql = "UPDATE HOSP_DCAFFILIATE SET ENABLED=? WHERE ENTITYCODE=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENABLED", status);
            cmd.Parameters.AddWithValue("vENTITYCODE", ENTITYCODE);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }
    #endregion
}
