using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;


/// <summary>
/// Summary description for PhArticleTypeDAL
/// </summary>
public class PhArticleTypeDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PhArticleTypeDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveArtical(string EntryBy, string ArticleI, string QuantityI)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "INSERT INTO PHARTICLETYPE (ARTICLETYPE,QTYCOMPUTETYPE,ENTRYBY,ENTRYDATE) VALUES (?,?,?,sysdatetime())";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vARTICLETYPE", ArticleI);
            cmd.Parameters.AddWithValue("@vQTYCOMPUTETYPE", QuantityI);
            cmd.Parameters.AddWithValue("@vENTRYBY", EntryBy);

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
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable CreatePharmacyArticleTypeCache()
    {
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string selectQry = "SELECT ARTICLETYPE,CASE WHEN (QTYCOMPUTETYPE='N' OR QTYCOMPUTETYPE IS NULL) THEN 'Multiple' ELSE QTYCOMPUTETYPE END QTYCOMPUTETYPE FROM PHARTICLETYPE ORDER BY ARTICLETYPE";
            da = new OleDbDataAdapter(selectQry, conn);
            dt = new DataTable();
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void DeleteArtical(string ArticleD)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql2 = "DELETE FROM PHARTICLETYPE WHERE ARTICLETYPE=?";
            cmd = new OleDbCommand(sql2, conn);
            cmd.Parameters.AddWithValue("@ARTICLETYPE", ArticleD);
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
            {
                cmd.Dispose();
            }
        }
    }

    public bool ExistsData(string ArticleI)
    {
        bool Artical = true;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "SELECT ARTICLETYPE FROM PHARTICLETYPE WHERE ARTICLETYPE=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vArticleI", ArticleI);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                Artical = false;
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
            if (cmd != null)
            {
                cmd.Dispose();
            }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Artical;
    }
    #endregion

}
