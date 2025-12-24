using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for BillDocumenTypeDAL
/// </summary>
public class BillDocumenTypeDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
	public BillDocumenTypeDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
     #endregion

    #region PUBLIC METHODS
    public void SaveBillDocumentType(string btnType, string entitycode, int doccategoryid, string doctype, string Userid, string billdocumenttypeid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                sql = "INSERT INTO HC_BILL_DOCUMENT_TYPE_MASTER  (ENTITY_CODE,DOCUMENT_CATEGORY_ID ,DOCUMENT_TYPE,UPDATED_BY,UPDATE_TIME) VALUES(?,?,?,?,SYSDATETIME())";
            }
            else
            {
                sql = "UPDATE HC_BILL_DOCUMENT_TYPE_MASTER  SET ENTITY_CODE=?,DOCUMENT_CATEGORY_ID =?,DOCUMENT_TYPE=?,UPDATED_BY=?,UPDATE_TIME=sysdatetime() WHERE BILL_DOCUMENT_TYPE_ID=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@vDOCUMENT_CATEGORY_ID", doccategoryid);
            cmd.Parameters.AddWithValue("@vDOCUMENT_TYPE", doctype);
            cmd.Parameters.AddWithValue("@UPDATED_BY", Userid);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vbilldocumenttypeid", Convert.ToDouble(billdocumenttypeid));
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

    public DataTable FillBillDocumentType(String entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            //string strQry = "select BILL_DOCUMENT_TYPE_ID,ENTITY_CODE ,DOCUMENT_CATEGORY_ID,DOCUMENT_TYPE,UPDATED_BY ,(CONVERT(VARCHAR(10),UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,UPDATE_TIME ,100),7))UPDATE_TIME  from  HC_BILL_DOCUMENT_TYPE_MASTER  where  ENTITY_CODE = ?";
            string strQry = @"select a.BILL_DOCUMENT_TYPE_ID,a.ENTITY_CODE ,a.DOCUMENT_CATEGORY_ID,a.DOCUMENT_TYPE,a.UPDATED_BY ,
                                (CONVERT(VARCHAR(10),a.UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,a.UPDATE_TIME ,100),7))UPDATE_TIME ,b.DOCUMENT_CATEGORY
                                from  HC_BILL_DOCUMENT_TYPE_MASTER a inner join 
                                HC_BILL_DOCUMENT_CATEGORY_MASTER b on a.DOCUMENT_CATEGORY_ID=b.BILL_DOCUMENT_CATEGORY_MASTER_ID
                                where  a.ENTITY_CODE =?";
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

    public string[] GetBillDocumentType(String billdocumenttypeid)
    {
         DataTable dt = null;
        string[] str = new string[2];
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();            
            string strQry = "select DOCUMENT_CATEGORY_ID,DOCUMENT_TYPE from  HC_BILL_DOCUMENT_TYPE_MASTER  where  BILL_DOCUMENT_TYPE_ID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@BILL_DOCUMENT_TYPE_ID", billdocumenttypeid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
            str[0] = dt.Rows[0]["DOCUMENT_CATEGORY_ID"].ToString();
            str[1] = dt.Rows[0]["DOCUMENT_TYPE"].ToString();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }        
        return str;
    }

    public DataTable FillBillDocumentCategory(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select BILL_DOCUMENT_CATEGORY_MASTER_ID,DOCUMENT_CATEGORY  from HC_BILL_DOCUMENT_CATEGORY_MASTER where  ENTITY_CODE = ?";
            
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

    public bool ExistsData(string entitycode, string doc, string doctype)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = " SELECT * FROM HC_BILL_DOCUMENT_TYPE_MASTER MASTER WHERE ENTITY_CODE=? AND DOCUMENT_CATEGORY_ID=? AND DOCUMENT_TYPE=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            cmd.Parameters.AddWithValue("@docId", doc);
            cmd.Parameters.AddWithValue("@doctype", doctype);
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
