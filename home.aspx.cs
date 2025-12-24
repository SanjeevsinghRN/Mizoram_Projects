using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;


public partial class home : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }
    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        TextBox TextSearchBox = (TextBox)Page.FindControl("TextSearchBox");
        if (TextSearchBox != null)
        {
            string searchinput = TextSearchBox.Text.Trim();
            //if (searchinput.Length > 2)
            //{
            //    Cache["searchinput"] = searchinput;
            //    Response.Redirect("hConnect/hConSearch_HS.htm");
            //}
            if (searchinput.Length > 2)
            {
                string cachekey = "searchstr_" + Session.SessionID;
                Cache.Insert(cachekey, searchinput, null, DateTime.Now.AddMinutes(2), TimeSpan.Zero);
                Response.Redirect("hConnect/hConSearch_HS.htm");
            }
        }
    }
}
