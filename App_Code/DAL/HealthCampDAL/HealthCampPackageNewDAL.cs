using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
//using System.Data.SqlClient;
using System.Web;

/// <summary>
/// Summary description for HealthCampPackageNewDAL
/// </summary>
public class HealthCampPackageNewDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    HelperUI objHelperUI = new HelperUI();
    #endregion

    #region Constructor
    public HealthCampPackageNewDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region Public Methods
    public DataTable GetMedicalSpeciality()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable MedicalSpecialitydt = null;
        string sql = "";
        try
        {
            MedicalSpecialitydt = new DataTable();
            sql = "SELECT * FROM MEDICALSPECIALITY";
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(MedicalSpecialitydt);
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
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MedicalSpecialitydt;
    }

    public int SaveUpdateHealthCampPackageNew(HealthCampPackageNewBO objHealthCampPackageNewBO)
    {
        OleDbCommand cmd = null;
        int Result = 0;
        OleDbParameter PackID = null;
        try
        {
            cmd = new OleDbCommand("HEALTHCAMPPACKAGENEW", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("ENTITYCODE", objHealthCampPackageNewBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("vPACKAGENAME", objHealthCampPackageNewBO.PACKAGENAME);
            cmd.Parameters.AddWithValue("vCAMPTYPE", objHealthCampPackageNewBO.CAMPTYPE);
            cmd.Parameters.AddWithValue("vSPECIALITYID", objHealthCampPackageNewBO.SPECIALITYID);
            cmd.Parameters.AddWithValue("vTOTALPACKAGECHARGES", objHealthCampPackageNewBO.TOTALPACKAGECHARGES);
            cmd.Parameters.AddWithValue("vPACKAGEDESCRIPTION", objHealthCampPackageNewBO.PACKAGEDESCRIPTION);
            cmd.Parameters.AddWithValue("vSTATUS", objHealthCampPackageNewBO.STATUS);
            cmd.Parameters.AddWithValue("vCREATEDBY", objHealthCampPackageNewBO.CREATEDBY);
            cmd.Parameters.AddWithValue("vOPTYPE", objHealthCampPackageNewBO.OPTYPE);
            if (objHealthCampPackageNewBO.OPTYPE == "save")
            {
                PackID = new OleDbParameter("@vPACKAGEID", OleDbType.Integer);
                PackID.Direction = ParameterDirection.Output;
                PackID.Size = 8000;
                cmd.Parameters.Add(PackID);
            }
            else
            {
                cmd.Parameters.AddWithValue("vPackageID", objHealthCampPackageNewBO.PACKAGEID);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            if (objHealthCampPackageNewBO.OPTYPE == "save")
            {
                Result = Convert.ToInt32(PackID.Value);
            }
            else
            {
                Result = objHealthCampPackageNewBO.PACKAGEID;
            }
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
        return Result;
    }

    public DataTable GetExistingPackage(string ENTITY_CODE, string PACKAGE_NAME)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT PACKAGE_ID FROM HC_PACKAGE_MASTER WHERE ENTITY_CODE=? AND UPPER(PACKAGE_NAME) =?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ENTITY_CODE);
            cmd.Parameters.AddWithValue("@vPACKAGENAME", PACKAGE_NAME);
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

    public DataTable GetPackageItem(string PackageItem)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "Select * FROM HC_PACKAGE_ITEM_MASTER WHERE PACKAGE_ITEM=?";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vPACKAGE_ITEM", PackageItem);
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

    public DataTable GetAllPackageItem(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "Select PACKAGE_ITEM_ID,ENTITY_CODE,PACKAGE_ITEM,DESCRIPTION,floor(ITEM_CHARGES),REMARKS,CREATED_BY,CREATED_ON FROM HC_PACKAGE_ITEM_MASTER where ENTITY_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", entitycode);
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

    public DataSet GetPackage_Item()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataSet ds = null;
        string sql = "";
        ds = new DataSet();
        try
        {
            sql = "Select * FROM HC_PACKAGE_ITEM_MASTER";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            da.Fill(ds);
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
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return ds;
    }

    public DataTable GetValidatePackageItem(string ENTITY_CODE, string PackageItem)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "Select ENTITY_CODE,PACKAGE_ITEM FROM HC_PACKAGE_ITEM_MASTER WHERE ENTITY_CODE IN (SELECT TPACODE FROM AFFILIATION WHERE TPACODE=?) AND PACKAGE_ITEM = ?";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ENTITY_CODE);
            cmd.Parameters.AddWithValue("@vPACKAGE_ITEM", PackageItem);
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

    public DataTable GetPackageItembyPackageItemID(string PACKAGEITEMID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "Select * FROM HC_PACKAGE_ITEM_MASTER WHERE PACKAGE_ITEM_ID=?";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vPACKAGEITEMID", PACKAGEITEMID);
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

    public void SavePackageItemsAffiliate(int PACKAGE_ID, int PACKAGE_ITEM_ID, string CREATED_BY, string opType, int PACKAGE_ITEMS_AFFILIATE_ID)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        string strsql = "";
        string strsql1 = "";
        string strSqlSelect = "";
        try
        {
            if (opType.Equals("save"))
            {
                strsql1 = "INSERT INTO HC_PACKAGE_ITEMS_AFFILIATE (PACKAGE_ID,PACKAGE_ITEM_ID,CREATED_BY,CREATED_ON) VALUES(?,?,?,sysdatetime())";
                cmd1 = new OleDbCommand(strsql1, conn);
                cmd1.Parameters.AddWithValue("PACKAGE_ID", PACKAGE_ID);
                cmd1.Parameters.AddWithValue("PACKAGE_ITEM_ID", PACKAGE_ITEM_ID);
                cmd1.Parameters.AddWithValue("CREATED_BY", CREATED_BY);
                conn.Open();
                cmd1.ExecuteNonQuery();
            }
            else if (opType.Equals("update"))
            {
                strsql = "UPDATE HC_PACKAGE_ITEMS_AFFILIATE SET PACKAGE_ITEM_ID = ? WHERE PACKAGE_ID=? AND PACKAGE_ITEMS_AFFILIATE_ID =?";
                cmd = new OleDbCommand(strsql, conn);
                cmd.Parameters.AddWithValue("PACKAGE_ITEM_ID", PACKAGE_ITEM_ID);
                cmd.Parameters.AddWithValue("PACKAGE_ID", PACKAGE_ID);
                cmd.Parameters.AddWithValue("PACKAGE_ITEMS_AFFILIATE_ID", PACKAGE_ITEMS_AFFILIATE_ID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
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
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable GetPackageItemData(string PACKAGE_ID, string ENTITY_CODE)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT b.PACKAGE_ITEM_ID,b.PACKAGE_ID,c.PACKAGE_ID,c.CAMP_TYPE,c.SPECIALITY_ID,a.PACKAGE_ITEM_ID,a.ENTITY_CODE,PACKAGE_ITEM,DESCRIPTION,floor(ITEM_CHARGES) ITEMCHARGE,a.REMARKS,c.PACKAGE_NAME,b.PACKAGE_ITEMS_AFFILIATE_ID,floor(c.TOTAL_PACKAGE_CHARGES) TOTALPACKAGECHARGES FROM HC_PACKAGE_ITEM_MASTER a,HC_PACKAGE_ITEMS_AFFILIATE b, HC_PACKAGE_MASTER c WHERE a.PACKAGE_ITEM_ID =  b.PACKAGE_ITEM_ID AND c.PACKAGE_ID = b.PACKAGE_ID  AND b.PACKAGE_ID=? AND a.ENTITY_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@PACKAGE_ID", PACKAGE_ID);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", ENTITY_CODE);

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

    public DataTable GetHCPackage(string PACKAGE_ID, string ENTITY_CODE)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "select PACKAGE_NAME,CAMP_TYPE,SPECIALITY_ID,FLOOR(TOTAL_PACKAGE_CHARGES)TOTAL_PACKAGE_CHARGES,PACKAGE_DESCRIPTION from HC_PACKAGE_MASTER WHERE PACKAGE_ID=? AND ENTITY_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@PACKAGE_ID", PACKAGE_ID);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", ENTITY_CODE);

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

    public DataTable GetExistingPackageITEM(int PACKAGE_ID, int PACKAGE_ITEM_ID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT * FROM HC_PACKAGE_ITEMS_AFFILIATE WHERE PACKAGE_ID = ?  AND PACKAGE_ITEM_ID = ?";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vPACKAGE_ID", PACKAGE_ID);
            cmd.Parameters.AddWithValue("@vPACKAGE_ITEM_ID", PACKAGE_ITEM_ID);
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

    public DataTable GetBillPackage(string Entity_Code)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            //sql = "Select PACKAGE_NAME,PACKAGE_ID,CAMP_TYPE,SPECIALITYNAME,PACKAGE_DESCRIPTION,TOTAL_PACKAGE_CHARGES,STATUS,CREATED_BY,CREATED_ON from HC_PACKAGE_MASTER WHERE Entity_Code=?";
            sql = "Select PACKAGE_NAME,PACKAGE_ID,CAMP_TYPE,SPECIALITY_ID,PACKAGE_DESCRIPTION,TOTAL_PACKAGE_CHARGES,STATUS,CREATED_BY,CREATED_ON from HC_PACKAGE_MASTER WHERE Entity_Code=?";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vPACKAGE_ID", Entity_Code);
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

    public void EnableBILLPACKAGE(string Status, string Remarks, string CreatedBy, string PACKAGEID, string ENTITYCODE)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbParameter PackID = null;
        string Result = "";
        try
        {
            sql = "UPDATE HC_PACKAGE_MASTER SET STATUS=?,Remarks=?,CREATED_BY=?,CREATED_ON=sysdatetime() WHERE PACKAGE_ID=? AND ENTITY_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vSTATUS", Status);
            cmd.Parameters.AddWithValue("vRemarks", Remarks);
            cmd.Parameters.AddWithValue("vCREATED_BY", CreatedBy);
            cmd.Parameters.AddWithValue("vPACKAGE_ID", PACKAGEID);
            cmd.Parameters.AddWithValue("vENTITY_CODE", ENTITYCODE);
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

    public void CreatePkgNameCache(string entityCode)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbParameter PackID = null;
        string Result = "";
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            sql = "SELECT PACKAGE_ID,PACKAGE_NAME FROM HC_PACKAGE_MASTER WHERE ENTITY_CODE=? AND STATUS=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            cmd.Parameters.AddWithValue("@vSTATUS", "Y");
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            cmd.Dispose();
            adpt.Dispose();
            DataRow dRow = dt.NewRow();
            dRow["PACKAGE_ID"] = "0";
            dRow["PACKAGE_NAME"] = "Select Bill Package";
            dt.Rows.InsertAt(dRow, 0);
            string cachekey = "HealthCampBillPkgName_" + entityCode;
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    public DataTable GetPackageItemAdd(string PackageItem, string EntityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = " Select PACKAGE_ITEM_ID FROM HC_PACKAGE_ITEM_MASTER WHERE PACKAGE_ITEM=? AND ENTITY_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vPACKAGE_Item", PackageItem);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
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

    public DataTable GetPackageAffiliateID(string PACKAGE_ITEM_ID, string PACKAGE_ID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "Select * FROM HC_PACKAGE_ITEMS_AFFILIATE WHERE PACKAGE_ITEM_ID = ? AND PACKAGE_ID=?";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@PACKAGE_ITEM_ID", PACKAGE_ITEM_ID);
            cmd.Parameters.AddWithValue("@PACKAGE_ID", PACKAGE_ID);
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

    public void DeletePackageItem(string packageid,string packageitemid)
    {
        string sql = "";
        OleDbCommand cmd = null;
        try
        {
            sql = "delete from HC_PACKAGE_ITEMS_AFFILIATE WHERE PACKAGE_ID=? AND PACKAGE_ITEM_ID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PACKAGE_ID", packageid);
            cmd.Parameters.AddWithValue("@PACKAGE_ITEM_ID", packageitemid);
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

    #region Schedule

    public DataTable GetHCPackages( string str,string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT PACKAGE_ID,PACKAGE_NAME FROM HC_PACKAGE_MASTER WHERE (" + str + " ) AND ENTITY_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", entitycode);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }


    public DataTable GetPackagName(string pkgid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "select PACKAGE_ID,PACKAGE_NAME,floor(TOTAL_PACKAGE_CHARGES) TOTAL_PACKAGE_CHARGES from HC_PACKAGE_MASTER  where PACKAGE_ID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("PACKAGE_ID", pkgid);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion

    #endregion
}
