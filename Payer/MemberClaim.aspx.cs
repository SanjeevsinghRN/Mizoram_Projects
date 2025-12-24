using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_MemberClaim : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = new HelperBAL();
    ClaimsBAL objClaimBAL = null;
    #endregion

    #region PRIVATE EVENTS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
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
                    if (Request.QueryString["memberid"] != null)
                    {
                        string memberid = Convert.ToString(Request.QueryString["memberid"]);
                        if (objHelperBAL.CheckBlackList(memberid))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid MemberID !!');", true);
                        }
                        else
                        {
                            FillClaims("UnProcessed");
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
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!! " + Ex.ToString();
        }
    }

    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            FillClaims("Processed");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!! " + Ex.ToString();
        }
        
    }

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
         try
        {
            FillClaims("UnProcessed");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!! " + Ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillClaims(string status)
    {
        string memberid = Convert.ToString(Request.QueryString["memberid"]);
        DataTable dt = null;
        try
        {
            objClaimBAL = new ClaimsBAL();
            dt = new DataTable();
            if (memberid != null)
            {
                if (memberid.Length > 2 && memberid.Length < 50)
                {
                    dt = objClaimBAL.FillClaims(status, memberid);
                    GVClaims.DataSource = dt;
                    GVClaims.DataBind();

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
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion
}
