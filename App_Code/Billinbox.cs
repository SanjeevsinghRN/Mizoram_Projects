using System;
using System.ComponentModel;
using System.Data;
using System.Web;

[DataObject(true)]
public class Billinbox
{
    private DataTable CD1;
    public Billinbox()
    {
        string Cachkey = HttpContext.Current.Session.SessionID + "_HisBillIbx";
        this.CD1 = (DataTable)HttpRuntime.Cache[Cachkey];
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