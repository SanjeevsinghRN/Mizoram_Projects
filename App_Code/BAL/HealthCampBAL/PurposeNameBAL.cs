using System;
using System.Data;


/// <summary>
/// Summary description for PurposeNameBAL
/// </summary>
public class PurposeNameBAL
{

    #region PRIVATE FIELDS
    PurposeNameDAL objPurposeNameDAL = null;
    #endregion

    #region CONSTRUCTORS
    public PurposeNameBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillItemName(string entitycode, string ItemType)
    {
        DataTable dt = null;
        objPurposeNameDAL = new PurposeNameDAL();
        try
        {
            dt = new DataTable();
            dt = objPurposeNameDAL.FillItemName(entitycode,ItemType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPurposeNameDAL != null) { objPurposeNameDAL = null; }
        }
        return dt;
    }

    public void SaveUpdateItem(string btnType, string ItemId,string EntityCode ,string ItemI,string ItemType, string EntryBy)
    {
        objPurposeNameDAL = new PurposeNameDAL();
        try
        {
            objPurposeNameDAL.SaveUpdateItem(btnType, ItemId, EntityCode, ItemI,ItemType, EntryBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPurposeNameDAL != null) { objPurposeNameDAL = null; }
        }
    }

    public bool ExistsData(string entitycode,string ItemI, string ItemType)
    {
        objPurposeNameDAL = new PurposeNameDAL();
        bool flag = false;
        try
        {
            flag = objPurposeNameDAL.ExistsData(entitycode,ItemI,ItemType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPurposeNameDAL != null) { objPurposeNameDAL = null; }
        }
        return flag;
    }

    public void DeleteItem(string ItemID, string EntityCode)
    {
        objPurposeNameDAL = new PurposeNameDAL();
        try
        {
            objPurposeNameDAL.DeleteItem(ItemID, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPurposeNameDAL != null) { objPurposeNameDAL = null; }
        }
    }

    public void UpdateItem(string newItem, string ItemD, string EntityCode)
    {
        objPurposeNameDAL = new PurposeNameDAL();
        try
        {
            objPurposeNameDAL.UpdateItem(newItem, ItemD, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPurposeNameDAL != null) { objPurposeNameDAL = null; }
        }
    }

    public string GetItemType(string ItemId)
    {
        string str = "";
        objPurposeNameDAL = new PurposeNameDAL();
        try
        {

            str = objPurposeNameDAL.GetItemType(ItemId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPurposeNameDAL = null;
        }
        return str;
    }

    public DataTable GetItemPurposeInventoryMaster(string entitycode, string itemtype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPurposeNameDAL = new PurposeNameDAL();
            dt = objPurposeNameDAL.GetItemPurposeInventoryMaster(entitycode, itemtype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion
}
