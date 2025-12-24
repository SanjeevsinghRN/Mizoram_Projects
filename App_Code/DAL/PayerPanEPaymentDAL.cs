using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for PAN_TAN_ServiceTax_PayerDAL
/// </summary>
public class PayerPanEPaymentDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PayerPanEPaymentDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public string[] FillPayerPanDetails(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string[] strArry = new string[4];
        string Flag = "";
        try
        {
            string sql = "SELECT panno,tanno,taxregno,entitycode FROM LABSYNC_ENTITIES WHERE entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("entitycode", entitycode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                Flag = "1";
                DataRow dr = dt.Rows[0];
                strArry[0] = dr["panno"].ToString();
                strArry[1] = dr["tanno"].ToString();
                strArry[2] = dr["taxregno"].ToString();
                strArry[3] = Flag;
            }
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
            if (dt != null)
            {
                dt.Dispose();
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
        return strArry;
    }

    public void BtnSaveUpdate_Click(LABSYNC_ENTITIESBO ObjlabEntityBO, string entityname)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmdinsupdate = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string inserupdatequery = "";
        try
        {
            string sql = "SELECT * FROM LABSYNC_ENTITIES WHERE entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("entitycode", ObjlabEntityBO.EntityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                inserupdatequery = "UPDATE LABSYNC_ENTITIES SET panno=?,tanno=?,taxregno=?  WHERE entitycode=? ";
            }
            else
            {
                inserupdatequery = "INSERT INTO LABSYNC_ENTITIES(panno,tanno,taxregno,entitycode) VALUES (?,?,?,?) ";
            }
            cmdinsupdate = new OleDbCommand(inserupdatequery, conn);
            cmdinsupdate.Parameters.AddWithValue("@vpanno", ObjlabEntityBO.PanNo);
            cmdinsupdate.Parameters.AddWithValue("@vtanno", ObjlabEntityBO.Tanno);
            cmdinsupdate.Parameters.AddWithValue("@vtaxregno", ObjlabEntityBO.TaxRegNo);
            cmdinsupdate.Parameters.AddWithValue("@ventitycode", ObjlabEntityBO.EntityCode);
            conn.Open();
            cmdinsupdate.ExecuteNonQuery();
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
            if (cmdinsupdate != null)
            {
                cmdinsupdate.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }
    #endregion
}
