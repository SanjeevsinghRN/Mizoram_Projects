using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

/// <summary>
/// Summary description for ChargeTypeDAL
/// </summary>
public class ChargeTypeDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ChargeTypeDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillBillCategory(String entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select BILL_CATEGORY_ID,BILL_CATEGORY  from HC_BILL_CATEGORY_MASTER where  ENTITY_CODE = ?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void SaveBillCategory(string btnType, string entitycode, int billcategoryid, string billchargetype, string Userid, string chargetypeid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                sql = "INSERT INTO HC_CHARGE_TYPE_MASTER  (ENTITY_CODE ,BILL_CATEGORY_ID  ,BILL_CHARGE_TYPE ,UPDATED_BY ,UPDATE_TIME ) VALUES(?,?,?,?,SYSDATETIME())";
            }
            else
            {
                sql = "UPDATE HC_CHARGE_TYPE_MASTER  SET ENTITY_CODE=?,BILL_CATEGORY_ID  =?,BILL_CHARGE_TYPE =?,UPDATED_BY =?,UPDATE_TIME =sysdatetime() WHERE CHARGE_TYPE_ID =? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@vBILL_CATEGORY", billcategoryid);
            cmd.Parameters.AddWithValue("@vBILL_CHARGE_TYPE", billchargetype);
            cmd.Parameters.AddWithValue("@UPDATED_BY", Userid);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vCHARGE_TYPE_ID", Convert.ToDouble(chargetypeid));
            }
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public DataTable FillBillCategoryGrid(String entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select CM.CHARGE_TYPE_ID,CM.ENTITY_CODE ,CM.BILL_CATEGORY_ID ,CM.BILL_CHARGE_TYPE ,BC.BILL_CATEGORY,CM.UPDATED_BY ,(CONVERT(VARCHAR(10),CM.UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,CM.UPDATE_TIME ,100),7))UPDATE_TIME  from  HC_CHARGE_TYPE_MASTER CM INNER JOIN HC_BILL_CATEGORY_MASTER BC ON CM.BILL_CATEGORY_ID=BC.BILL_CATEGORY_ID where  CM.ENTITY_CODE = ?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string[] GetBillChargeType(String chargetypeid)
    {
        DataTable dt = null;
        string[] str = new string[2];
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select BILL_CATEGORY_ID ,BILL_CHARGE_TYPE  from  HC_CHARGE_TYPE_MASTER   where  CHARGE_TYPE_ID =?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@CHARGE_TYPE_ID", chargetypeid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
            str[0] = dt.Rows[0]["BILL_CATEGORY_ID"].ToString();
            str[1] = dt.Rows[0]["BILL_CHARGE_TYPE"].ToString();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return str;
    }

    public bool ExistsData(string entitycode, string billcategoryid, string chargetype)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "SELECT * FROM HC_CHARGE_TYPE_MASTER MASTER WHERE ENTITY_CODE=? AND BILL_CATEGORY_ID=? AND BILL_CHARGE_TYPE=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            cmd.Parameters.AddWithValue("@docId", billcategoryid);
            cmd.Parameters.AddWithValue("@doctype", chargetype);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                flag = true;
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
            if (cmd != null) { cmd.Dispose(); }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;
    }
    #endregion
}
