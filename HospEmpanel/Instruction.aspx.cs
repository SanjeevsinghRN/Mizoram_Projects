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
using System.Globalization;
using System.Text;

public partial class HospEmpanel_Instruction : System.Web.UI.Page
{
    string DefaultPayerCode = "T_18193";
    string DefaultPayerSchemeCode = "116935";
  
    protected void Page_Load(object sender, EventArgs e)
    {
            if (!IsPostBack)
            {
                
                
            }

    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        //string payercode = Request.QueryString["payercode"] != null ? Request.QueryString["payercode"].ToString().Trim() : DefaultPayerCode;
        //string payerSchemecode = Request.QueryString["payerschemecode"] != null ? Request.QueryString["payerschemecode"].ToString().Trim() : DefaultPayerSchemeCode;

        string payercode = Request.QueryString["payercode"] != null ? QueryStringModule.DecryptParam("payercode", Request.QueryString["payercode"].ToString()) : DefaultPayerCode;
        string payerSchemecode = Request.QueryString["payerschemecode"] != null ? QueryStringModule.DecryptParam("payerschemecode", Request.QueryString["payerschemecode"].ToString()) : DefaultPayerSchemeCode;

        Response.Redirect(QueryStringModule.Encrypt("Stage1.aspx?payercode=" + payercode + "&payerschemecode=" + payerSchemecode));

    }


  
}
