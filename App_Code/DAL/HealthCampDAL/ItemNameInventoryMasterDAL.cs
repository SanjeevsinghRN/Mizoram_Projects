using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for ItemNameInventoryMasterDAL
/// </summary>
public class ItemNameInventoryMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion


    #region CONSTRUCTORS
    public ItemNameInventoryMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillItemName(string EntityCode,string ItemType)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string selectQry = "SELECT ITEM_NAME_INVENTORY_MASTER_ID ITEMID,ITEM_NAME ITEMNAME,ITEM_TYPE ITEMTYPE,UPDATED_BY UPDATEDBY,(CONVERT(VARCHAR(10),UPDATE_TIME,103)+' '+RIGHT(CONVERT(VARCHAR,UPDATE_TIME,100),7)) UPDATETIME FROM HC_ITEM_NAME_INVENTORY_MASTER WHERE ENTITY_CODE=? AND ITEM_TYPE=?";
            cmd =  new OleDbCommand(selectQry,conn);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            cmd.Parameters.AddWithValue("@vItemType", ItemType);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void SaveUpdateItem(string btnType,string ItemId,string EntityCode,string ItemI,string ItemType,string EntryBy)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                sql = "INSERT INTO HC_ITEM_NAME_INVENTORY_MASTER (ENTITY_CODE,ITEM_NAME,ITEM_TYPE,UPDATED_BY,UPDATE_TIME) VALUES (?,?,?,?,sysdatetime())";
            }
            else
            {
                sql = "UPDATE HC_ITEM_NAME_INVENTORY_MASTER SET ENTITY_CODE=?,ITEM_NAME=?,ITEM_TYPE=?, UPDATED_BY=?,UPDATE_TIME=sysdatetime() WHERE ITEM_NAME_INVENTORY_MASTER_ID=?";
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            cmd.Parameters.AddWithValue("@vItemName", ItemI);
            cmd.Parameters.AddWithValue("@vItemType", ItemType);
            cmd.Parameters.AddWithValue("@vENTRYBY", EntryBy);            
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vItemId", ItemId);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public bool ExistsData(string entitycode, string ItemI, string ItemType)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "SELECT ITEM_NAME_INVENTORY_MASTER_ID ,ITEM_NAME,ITEM_TYPE FROM HC_ITEM_NAME_INVENTORY_MASTER WHERE ENTITY_CODE=? AND ITEM_NAME=? AND ITEM_TYPE=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            cmd.Parameters.AddWithValue("@vItemI", ItemI);
            cmd.Parameters.AddWithValue("@vItemI", ItemType);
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

    public void DeleteItem(string ItemID,string EntityCode)
    {        
        OleDbCommand cmd = null;
        try
        {
            string sql2 = "DELETE FROM HC_ITEM_NAME_INVENTORY_MASTER WHERE ENTITY_CODE=? AND ITEM_NAME_INVENTORY_MASTER_ID=?";
            cmd = new OleDbCommand(sql2, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            cmd.Parameters.AddWithValue("@vItemID", ItemID);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public void UpdateItem(string newItem,string ItemD, string EntityCode)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql2 = "UPDATE HC_ITEM_NAME_INVENTORY_MASTER SET ITEM_NAME=? WHERE ENTITY_CODE=? AND ITEM_NAME=?";
            cmd = new OleDbCommand(sql2, conn);
            cmd.Parameters.AddWithValue("@vItemName", newItem);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            cmd.Parameters.AddWithValue("@vItemName", ItemD);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public string GetItemType(string ItemId)
    {
        DataTable dt = null;
        string str = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();            
            string strQry = "select ITEM_TYPE from  HC_ITEM_NAME_INVENTORY_MASTER  where  ITEM_NAME_INVENTORY_MASTER_ID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ITEMNAMEID", ItemId);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
            str = dt.Rows[0]["ITEM_TYPE"].ToString();           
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

    public DataTable getItemNameFromItemNameInventoryMaster(string entitycode, string itemtype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            //string selectQry = "SELECT ITEM_NAME,ITEM_NAME_INVENTORY_MASTER_ID FROM HC_ITEM_NAME_INVENTORY_MASTER where ITEM_TYPE=? AND ENTITY_CODE=?";
            string selectQry = "select aa.* from(select IIM.ITEM_NAME_INVENTORY_MASTER_ID,IIM.ENTITY_CODE,iim.ITEM_TYPE,IIM.ITEM_NAME from HC_ITEM_NAME_INVENTORY_MASTER IIM)aa where aa.ENTITY_CODE=(select PAYER_CODE from HC_SCHEDULE where HOSPITAL_CODE=? group by PAYER_CODE) and aa.ITEM_TYPE=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vEntitycode", entitycode);
            cmd.Parameters.AddWithValue("@vItemType", itemtype);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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
    #endregion
}
