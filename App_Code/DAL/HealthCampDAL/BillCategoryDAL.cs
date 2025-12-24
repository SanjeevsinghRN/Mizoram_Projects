using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;


/// <summary>
/// Summary description for BillCategoryDAL
/// </summary>
public class BillCategoryDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public BillCategoryDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveBillCategory(string btnType, string entitycode, string billcategory, string Userid, string billcategoryid, string BillDocumentCategoryType)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                if (BillDocumentCategoryType == "BDC")
                {
                    sql = "INSERT INTO HC_BILL_DOCUMENT_CATEGORY_MASTER(ENTITY_CODE ,DOCUMENT_CATEGORY,UPDATED_BY ,UPDATE_TIME ) VALUES(?,?,?,SYSDATETIME())";
                }
                else
                {
                    sql = "INSERT INTO HC_BILL_CATEGORY_MASTER(ENTITY_CODE ,BILL_CATEGORY,UPDATED_BY ,UPDATE_TIME ) VALUES(?,?,?,SYSDATETIME())";
                }
            }
            else
            {
                if (BillDocumentCategoryType == "BDC")
                {
                    sql = "UPDATE HC_BILL_DOCUMENT_CATEGORY_MASTER SET ENTITY_CODE=?,DOCUMENT_CATEGORY=?,UPDATED_BY=?,UPDATE_TIME=sysdatetime() WHERE BILL_DOCUMENT_CATEGORY_MASTER_ID=? ";
                }
                else
                {
                    sql = "UPDATE HC_BILL_CATEGORY_MASTER SET ENTITY_CODE=?,BILL_CATEGORY=?,UPDATED_BY=?,UPDATE_TIME=sysdatetime() WHERE BILL_CATEGORY_ID=? ";
                }
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@vBILL_CATEGORY", billcategory);
            cmd.Parameters.AddWithValue("@vUPDATED_BY", Userid);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vBILL_CATEGORY_ID",Convert.ToDouble(billcategoryid));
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

    public DataTable FillBillCategory(String entitycode,String BillDocumentCategoryType)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string strQry = "";
        try
        {
            dt = new DataTable();
            if (BillDocumentCategoryType == "BDC")
            {
                strQry = "select ENTITY_CODE ,BILL_DOCUMENT_CATEGORY_MASTER_ID CATEGORY_ID,DOCUMENT_CATEGORY CATEGORY_TYPE,UPDATED_BY ,(CONVERT(VARCHAR(10),UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,UPDATE_TIME ,100),7))UPDATE_TIME  from  HC_BILL_DOCUMENT_CATEGORY_MASTER where  ENTITY_CODE  = ?";
            }
            else
            {
                strQry = "select ENTITY_CODE ,BILL_CATEGORY_ID CATEGORY_ID,BILL_CATEGORY CATEGORY_TYPE,UPDATED_BY ,(CONVERT(VARCHAR(10),UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,UPDATE_TIME ,100),7))UPDATE_TIME  from  HC_BILL_CATEGORY_MASTER where  ENTITY_CODE  = ?";
            }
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

    public bool ExistsData(string entitycode, string category, string HealthCampCatergoryType)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        string selectString = "";
        try
        {
            if (HealthCampCatergoryType == "BDC")
            {
                selectString = "SELECT * FROM HC_BILL_DOCUMENT_CATEGORY_MASTER MASTER WHERE ENTITY_CODE=? AND DOCUMENT_CATEGORY=?";
            }
            else
            {
                selectString = "SELECT * FROM HC_BILL_CATEGORY_MASTER MASTER WHERE ENTITY_CODE=? AND BILL_CATEGORY=?";
            }
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            cmd.Parameters.AddWithValue("@vBillCategory", category);            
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
