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
using Oracle.ManagedDataAccess.Client;

public partial class Payer_MemberClaimsReIm : System.Web.UI.Page
{
    //OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    ReImbursementClaimsBAL objReImbursementClaimsBAL = null;
    #endregion
    

    

    

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("../hConnect/SessionExpiredhCon.htm");
        }
        else
        {
            Lblmsg.Text = "";

            if (!IsPostBack)
            {
                objHelperBAL = new HelperBAL();
                if (Request.QueryString["memberid"] != null)
                {
                    string memberid = Convert.ToString(Request.QueryString["memberid"]);
                    if (objHelperBAL.CheckBlackList(memberid))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid MemberID !!');", true);
                    }
                    else
                    {
                        FillReImburseClaims("Processed");
                    }
                }
                else
                {
                    Lblmsg.Text = "Invalid Member ID !!";
                }
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
    }

    protected void BtnProcessed_OnClick(object sender, EventArgs e)
    {
        FillReImburseClaims("Processed");
    }
    
    protected void BtnUnProcessed_OnClick(object sender, EventArgs e)
    {
        FillReImburseClaims("UnProcessed");
    }
    
    protected void BtnIP_OnClick(object sender, EventArgs e)
    {
        FillReImburseClaims("IP");
    }
    
    protected void BtnOP_OnClick(object sender, EventArgs e)
    {
        FillReImburseClaims("OP");
    }

    protected void BtnSP_Click(object sender, EventArgs e)
    {
        FillReImburseClaims("SP");
    }
    
    #endregion


    #region PRIVATE METHODS
    private void FillReImburseClaims(string type)
    {
        string memberid = Convert.ToString(Request.QueryString["memberid"]);
        string query = "";

        if (memberid != null)
        {
            if (memberid.Length > 2 && memberid.Length < 50)
            {
                DataTable dt = new DataTable();
                objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
                dt = objReImbursementClaimsBAL.FillReImbursementClaimMemberMultiView(type, memberid);
                GVClaimReIm.DataSource = dt;
                GVClaimReIm.DataBind();
                if (dt.Rows.Count < 1)
                {
                    Lblmsg.Text = "There is no Item to Show !!";
                }
            }
            else
            {
                Lblmsg.Text = "Invalid Member ID !!";
            }
        }
        else
        {
            Lblmsg.Text = "Invalid Member ID !!";
        }
    }
    #endregion
}
