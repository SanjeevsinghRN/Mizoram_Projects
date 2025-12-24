using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.ComponentModel;

[DataObject(true)]
public class TestClass
{
    DataTable dt;
    public TestClass()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        dt = new DataTable();
        this.dt.DefaultView.Sort = "";
        return dt.DefaultView;
    }

}
