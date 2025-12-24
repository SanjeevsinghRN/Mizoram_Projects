using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;

/// <summary>
/// Summary description for DrugListMasterDAL
/// </summary>
public class DrugListMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTORS
    public DrugListMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable SearchDetails(string entitycode, string srchstr)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string condquery = "";
        string type = "";
        try
        {
            condquery += " AND (GENERIC_NAME LIKE '%'+?+'%' or BRAND_NAME LIKE '%'+?+'%' or CLASS LIKE '%'+?+'%')";
            string sql = "SELECT DRUG_LIST_ID ID,GENERIC_NAME GENERICNAME,BRAND_NAME BRANDNAME,CLASS CLASSNAME,UPDATED_BY UPDATEDBY,(CONVERT(VARCHAR(10),UPDATE_TIME,103)+' '+RIGHT(CONVERT(VARCHAR,UPDATE_TIME,100),7))UPDATETIME FROM HC_DRUG_LIST_MASTER WHERE ENTITY_CODE=?" + condquery;
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@param1", srchstr);
            cmd.Parameters.AddWithValue("@param2", srchstr);
            cmd.Parameters.AddWithValue("@param3", srchstr);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public bool CheckIfExists(string EntityCode, string GenericName, string BrandName, string ClassName)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "SELECT GENERIC_NAME,BRAND_NAME,CLASS FROM HC_DRUG_LIST_MASTER WHERE ENTITY_CODE=? AND GENERIC_NAME=? AND BRAND_NAME=? AND CLASS=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            cmd.Parameters.AddWithValue("@vGenericName", GenericName);
            cmd.Parameters.AddWithValue("@vBrandName", BrandName);
            cmd.Parameters.AddWithValue("@vClass", ClassName);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;
    }

    public void SaveUpdateItem(string btnType, string Id, string EntityCode, string GenericName, string BrandName,string ClassName, string EntryBy)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                sql = "INSERT INTO HC_DRUG_LIST_MASTER (ENTITY_CODE,GENERIC_NAME,BRAND_NAME,CLASS,UPDATED_BY,UPDATE_TIME) VALUES (?,?,?,?,?,sysdatetime())";
            }
            else
            {
                sql = "UPDATE HC_DRUG_LIST_MASTER SET ENTITY_CODE=?,GENERIC_NAME=?,BRAND_NAME=?,CLASS=?,UPDATED_BY=?,UPDATE_TIME=sysdatetime() WHERE DRUG_LIST_ID=?";
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            cmd.Parameters.AddWithValue("@vGenericName", GenericName);
            cmd.Parameters.AddWithValue("@vBrandName", BrandName);
            cmd.Parameters.AddWithValue("@vClass", ClassName);
            cmd.Parameters.AddWithValue("@vENTRYBY", EntryBy);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vDrugListId", Id);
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
            {
                cmd.Dispose();
            }
        }
    }

    public void DeleteItem(string Id, string EntityCode)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql2 = "DELETE FROM HC_DRUG_LIST_MASTER WHERE ENTITY_CODE=? AND DRUG_LIST_ID=?";
            cmd = new OleDbCommand(sql2, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            cmd.Parameters.AddWithValue("@vDrugListID", Id);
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

    public DataTable GetGenericName(string EntityCode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter da = null;
        try
        {
            string selectQry = "SELECT Distinct(GENERIC_NAME) FROM HC_DRUG_LIST_MASTER WHERE ENTITY_CODE=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", EntityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            string cachekey = EntityCode + "EnableDrugList";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = EntityCode + "_EnableDrugList";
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (dt != null)
            { dt.Dispose(); }
            if (da != null)
            { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetBrandName(string payercode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter da = null;
        string EntityCode = "";
        try
        {
            //EntityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
            EntityCode = payercode;
            string selectQry = "SELECT DRUG_LIST_ID, BRAND_NAME FROM HC_DRUG_LIST_MASTER";
            cmd = new OleDbCommand(selectQry, conn);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            string cachekey = EntityCode + "EnableDrugList";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = EntityCode + "_EnableDrugList";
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (dt != null)
            { dt.Dispose(); }
            if (da != null)
            { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetBrandName(string GenericName, string Entitycode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter da = null;
        try
        {
            string selectQry = "SELECT Distinct(BRAND_NAME) FROM HC_DRUG_LIST_MASTER WHERE ENTITY_CODE=? AND GENERIC_NAME=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", Entitycode);
            cmd.Parameters.AddWithValue("@vGenericName", GenericName);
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
            {
                cmd.Dispose();
            }
            if (dt != null)
            { dt.Dispose(); }
            if (da != null)
            { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetDrugClass(string GenericName,string BrandName, string Entitycode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter da = null;
        try
        {
            string selectQry = "SELECT Distinct(CLASS) FROM HC_DRUG_LIST_MASTER WHERE ENTITY_CODE=? AND GENERIC_NAME=? AND BRAND_NAME=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", Entitycode);
            cmd.Parameters.AddWithValue("@vGenericName", GenericName);
            cmd.Parameters.AddWithValue("@vBrandName", BrandName);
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
            {
                cmd.Dispose();
            }
            if (dt != null)
            { dt.Dispose(); }
            if (da != null)
            { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string GetDrugListId(string GenericName, string BrandName, string ClassName, string Entitycode)
    {
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        string DrugListId = "";        
        try
        {
            string selectQry = "SELECT DRUG_LIST_ID FROM HC_DRUG_LIST_MASTER WHERE ENTITY_CODE=? AND GENERIC_NAME=? AND BRAND_NAME=? AND CLASS=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", Entitycode);
            cmd.Parameters.AddWithValue("@vGenericName", GenericName);
            cmd.Parameters.AddWithValue("@vBrandName", BrandName);
            cmd.Parameters.AddWithValue("@vClassName", ClassName);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                DrugListId = odr["DRUG_LIST_ID"].ToString();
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
        return DrugListId;
    }

    public bool CheckIfBrandExists(string EntityCode, string BrandName)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "SELECT BRAND_NAME FROM HC_DRUG_LIST_MASTER WHERE ENTITY_CODE=? AND BRAND_NAME=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            cmd.Parameters.AddWithValue("@vBrandName", BrandName);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;
    }

    public string GetGenericNameId(string GenericName)
    {
        string Id = "";
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "SELECT GENERIC_NAME_ID FROM HC_DRUG_GENERIC_NAME_MASTER WHERE GENERIC_NAME=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vGenericName", GenericName);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                Id = Convert.ToString(odr[0]);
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
        return Id;
    }

    public string GetDrugClassId(string DrugClass)
    {
        string Id = "";
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "SELECT DRUG_CLASS_ID FROM HC_DRUG_CLASS_MASTER WHERE CLASS=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vDrugClass", DrugClass);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                Id = Convert.ToString(odr[0]);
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
        return Id;
    }

    public DataTable GetGenericNClassName(string DrugListId)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter da = null;
        try
        {
            string selectQry = "SELECT GENERIC_NAME,CLASS FROM HC_DRUG_LIST_MASTER WHERE DRUG_LIST_ID=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vDrugListId", DrugListId);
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
            {
                cmd.Dispose();
            }
            if (dt != null)
            { dt.Dispose(); }
            if (da != null)
            { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
