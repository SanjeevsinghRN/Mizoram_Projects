using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;

[DataObject(true)]
/// <summary>
/// Summary description for WebFormMaster
/// </summary>
public class ControlIDMaster
{

    private DataTable CD1;
    public ControlIDMaster()
    {
        string cachekey = "HSPPN_WebControlIds";
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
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
