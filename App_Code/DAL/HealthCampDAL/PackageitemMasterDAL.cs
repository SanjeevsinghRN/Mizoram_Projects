using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;


/// <summary>
/// Summary description for PackageitemMasterDAL
/// </summary>
public class PackageitemMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PackageitemMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    #endregion

    #region PUBLIC METHODS
    public void SavePkgItemMaster(string btnType, string packageitem, string entitycode, string description, double itemcharges, string remarks, string Userid, string packageitemid)
    {    
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Add New Item"))
            {
                sql = "INSERT INTO HC_PACKAGE_ITEM_MASTER (PACKAGE_ITEM ,ENTITY_CODE , DESCRIPTION, ITEM_CHARGES, REMARKS, CREATED_BY, CREATED_ON ) VALUES (?,?,?,?,?,?,SYSDATETIME())";
            }
            else
            {
                sql = "UPDATE HC_PACKAGE_ITEM_MASTER SET PACKAGE_ITEM  =?,ENTITY_CODE =?, DESCRIPTION =?, ITEM_CHARGES= ?  , REMARKS  =  ? , CREATED_BY  = ? , CREATED_ON  = SYSDATETIME() WHERE PACKAGE_ITEM_ID =? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPACKAGE_ITEM", packageitem);
            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@vDESCRIPTION", description);
            cmd.Parameters.AddWithValue("@vITEM_CHARGES", itemcharges);
            cmd.Parameters.AddWithValue("@REMARKS", remarks);
            cmd.Parameters.AddWithValue("@CREATED_BY", Userid);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vpackageitemid", Convert.ToDouble(packageitemid));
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

    public DataTable FillPkgItemMaster(String entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select PACKAGE_ITEM_ID,ENTITY_CODE,PACKAGE_ITEM,DESCRIPTION,CEILING(ITEM_CHARGES) ITEM_CHARGES,REMARKS,CREATED_BY,CREATED_ON from HC_PACKAGE_ITEM_MASTER where  ENTITY_CODE = ?";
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

    public string[] GetPkgItemMaster(String packageitemid)
    {
        DataTable dt = null;
        string[] str = new string[4];
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select PACKAGE_ITEM, DESCRIPTION, CEILING(ITEM_CHARGES) ITEM_CHARGES, REMARKS ,PACKAGE_ITEM_ID from HC_PACKAGE_ITEM_MASTER where  PACKAGE_ITEM_ID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@PACKAGEITEMID", packageitemid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
            str[0] = dt.Rows[0]["PACKAGE_ITEM"].ToString();
            str[1] = dt.Rows[0]["DESCRIPTION"].ToString();
            str[2] = dt.Rows[0]["ITEM_CHARGES"].ToString();
            str[3] = dt.Rows[0]["REMARKS"].ToString();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return str;
    }


    public bool ExistsData(string packageItem, string Desc, double itemCharge, string entitycode)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        string selectString = "";
        try
        {
            selectString = "select PACKAGE_ITEM,DESCRIPTION,CEILING(ITEM_CHARGES) ITEM_CHARGES from HC_PACKAGE_ITEM_MASTER where    PACKAGE_ITEM=? AND DESCRIPTION=? AND  ITEM_CHARGES=? AND ENTITY_CODE = ?";          
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vBillCategory", packageItem);
            cmd.Parameters.AddWithValue("@vBillCategory", Desc);
            cmd.Parameters.AddWithValue("@vBillCategory", itemCharge);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);           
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
