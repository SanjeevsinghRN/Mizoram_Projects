using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;


public class BufferPolicyProduct
{
    private DataTable CD1;

	public BufferPolicyProduct()
	{
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string Cachekey = "BufferPolicyProduct_" + entitycode;

        this.CD1 = (DataTable)HttpRuntime.Cache[Cachekey];
	}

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
