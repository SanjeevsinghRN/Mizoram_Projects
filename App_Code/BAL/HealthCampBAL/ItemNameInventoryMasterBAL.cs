using System;
using System.Data;


/// <summary>
/// Summary description for ItemNameInventoryMasterBAL
/// </summary>
public class ItemNameInventoryMasterBAL
{

    #region PRIVATE FIELDS
    ItemNameInventoryMasterDAL objItemNameInventoryMasterDAL = null;
    #endregion

    #region CONSTRUCTORS 
    public ItemNameInventoryMasterBAL()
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
        objItemNameInventoryMasterDAL = new ItemNameInventoryMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objItemNameInventoryMasterDAL.FillItemName(entitycode,ItemType);            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {           
            if (objItemNameInventoryMasterDAL != null) { objItemNameInventoryMasterDAL = null; }
        }
        return dt;
    }

    public void SaveUpdateItem(string btnType, string ItemId, string EntityCode, string ItemI, string ItemType, string EntryBy)
    {
        objItemNameInventoryMasterDAL = new ItemNameInventoryMasterDAL();
        try
        {
            objItemNameInventoryMasterDAL.SaveUpdateItem(btnType, ItemId, EntityCode, ItemI,ItemType, EntryBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objItemNameInventoryMasterDAL = null;
        }
    }

    public bool ExistsData(string entitycode, string ItemI, string ItemType)
    {
        objItemNameInventoryMasterDAL = new ItemNameInventoryMasterDAL();
        bool flag = false;
        try
        {
            flag = objItemNameInventoryMasterDAL.ExistsData(entitycode, ItemI, ItemType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objItemNameInventoryMasterDAL = null;
        }
        return flag;
    }

    public void DeleteItem(string ItemID,string EntityCode)
    {
        objItemNameInventoryMasterDAL = new ItemNameInventoryMasterDAL();
        try
        {
            objItemNameInventoryMasterDAL.DeleteItem(ItemID, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objItemNameInventoryMasterDAL != null) { objItemNameInventoryMasterDAL = null; }
        }
    }

    public void UpdateItem(string newItem, string ItemD, string EntityCode)
    {
        objItemNameInventoryMasterDAL = new ItemNameInventoryMasterDAL();
        try
        {            
            objItemNameInventoryMasterDAL.UpdateItem(newItem, ItemD, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objItemNameInventoryMasterDAL != null) { objItemNameInventoryMasterDAL = null; }
        }
    }

    public string GetItemType(string ItemId)
    {
        string str = "";
        ItemNameInventoryMasterDAL objItemNameInventoryMasterDAL = new ItemNameInventoryMasterDAL();
        try
        {

            str = objItemNameInventoryMasterDAL.GetItemType(ItemId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objItemNameInventoryMasterDAL = null;
        }
        return str;
    }

    public DataTable getItemNameFromItemNameInventoryMaster(string entitycode, string itemtype)
    {
        DataTable dt = null;
        try
        {
            objItemNameInventoryMasterDAL = new ItemNameInventoryMasterDAL();
            dt = new DataTable();
            dt =objItemNameInventoryMasterDAL.getItemNameFromItemNameInventoryMaster(entitycode, itemtype);
        }
        catch(Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    #endregion
}
