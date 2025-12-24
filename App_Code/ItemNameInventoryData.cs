using System;
using System.Data;
using System.Web;
using System.ComponentModel;
/// <summary>
/// Summary description for ItemNameData
/// </summary>
[DataObject(true)]
public class ItemNameInventoryData
{ private DataTable CD1;
    public ItemNameInventoryData()
	{
		//
		// TODO: Add constructor logic here
		//        
        string CacheKey = "ItemNameInventory_" + HttpContext.Current.Session.SessionID;
        this.CD1 = (DataTable)HttpRuntime.Cache[CacheKey];

	}
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        if (this.CD1 != null)
        {
            this.CD1.DefaultView.Sort = "";
            return this.CD1.DefaultView;
        }
        else
        {
            return null;
        }
    }
}
