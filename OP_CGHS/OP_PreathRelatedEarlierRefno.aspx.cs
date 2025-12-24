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

public partial class OP_CGHS_OP_PreathRelatedEarlierRefno : System.Web.UI.Page
{
    # region PRIVATE FIELDS
    OPPreAuthBAL objOPPreAuthBAL = null;
    OPClaimsBAL objOPClaimsBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
    #endregion

    #region Event Methods
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                Lblmsg.Text = "";
                LblClaims.Text = "";
                if (decrefno != null)
                {
                    string refno = Convert.ToString(decrefno);

                    if (refno.Length > 3 && refno.Length < 30)
                    {
                        FillPreauthClaim(refno);
                    }
                }

            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void GridPreauth_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink LBRefno = (HyperLink)e.Row.Cells[0].Controls[0];
                string strStatus = e.Row.Cells[5].Text;
                strStatus = strStatus.Replace("&nbsp;", "");
                if (strStatus.Trim().Length < 3)
                {
                    LBRefno.NavigateUrl = "";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void GridClaims_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink LBRefno = (HyperLink)e.Row.Cells[0].Controls[0];
                string strStatus = e.Row.Cells[5].Text;
                strStatus = strStatus.Replace("&nbsp;", "");
                if (strStatus.Trim().Length < 3)
                {
                    LBRefno.NavigateUrl = "";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    #endregion

    #region Private Methods
    private void FillPreauthClaim(string refno)
    {
        DataTable dt_Preauth = null;
        DataTable dt_Claim = null;

        try
        {
            objOPPreAuthBAL = new OPPreAuthBAL();
            objOPClaimsBAL = new OPClaimsBAL();

            string entitycode = Convert.ToString(Session["entitycode"]);
            dt_Preauth = objOPPreAuthBAL.FillEarlierRelatedPreauthData(refno);
            GridPreauth.DataSource = dt_Preauth;
            GridPreauth.DataBind();
            Lblmsg.Text = "Preauth";

            dt_Claim = objOPClaimsBAL.FillEarlierRelatedClaimData(refno);
            GridClaims.DataSource = dt_Claim;
            GridClaims.DataBind();
            if (dt_Claim.Rows.Count > 0)
                LblClaims.Text = "Claims";
        }

        finally
        {
            if (dt_Preauth != null) dt_Preauth.Dispose();
            if (dt_Claim != null) dt_Claim.Dispose();


        }
    }
    #endregion
}
