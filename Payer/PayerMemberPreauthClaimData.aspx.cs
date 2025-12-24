using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_PayerMemberPreauthClaimData : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OPPreAuthBAL objOPPreAuthBAL = null;
    OPClaimsBAL objOPClaimsBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    ClaimsBAL objClaimsBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = null;
    string deccardno = null;
    string decmembid = null;
    string dectpacode = null;
    #endregion

    #region EVENT METHODS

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
                if (Request.QueryString["cardno"] != null)
                {
                    deccardno = QueryStringModule.DecryptParam("cardno", Request.QueryString["cardno"]);
                }
                if (Request.QueryString["membid"] != null)
                {
                    decmembid = QueryStringModule.DecryptParam("membid", Request.QueryString["membid"]);
                }
                if (Request.QueryString["tpacode"] != null)
                {
                    dectpacode = QueryStringModule.DecryptParam("tpacode", Request.QueryString["tpacode"]);
                }
                Lblmsg.Text = "";
                LblClaims.Text = "";
                if (!IsPostBack)
                {
                    if ((deccardno != null) && (decmembid != null))
                    {
                        string cardno = Convert.ToString(deccardno).Trim().ToUpper();
                        string membid = Convert.ToString(decmembid).Trim().ToUpper();

                        if (cardno.Contains("\\"))
                        {
                            cardno = cardno.Replace("\\", "");
                        }
                        if (cardno.Contains("/"))
                        {
                            cardno = cardno.Replace("/", "");
                        }
                        if (cardno.Contains(" "))
                        {
                            cardno = cardno.Replace(" ", "");
                        }
                        if (cardno.Contains("-"))
                        {
                            cardno = cardno.Replace(" ", "");
                        }
                        if (dectpacode != null)
                        {
                            string tpacode = Convert.ToString(dectpacode).Trim();
                            ViewState["tpacode"] = tpacode;
                        }
                        if ((cardno.Length >= 3 && cardno.Length < 50) || (membid.Length >= 3 && membid.Length < 50))
                        {
                            //FillOPPreauthClaimsGrid(cardno, membid);
                            //FillIPPreauthClaimsGrid(cardno, membid);
                            FillPreviousClaimsGrid(cardno, membid);
                        }
                        else
                        {
                            Lblmsg.Text = "Invalid Card No/Member ID";
                        }
                        
                    }
                    else
                    {
                        Lblmsg.Text = "Invalid Card No/Member ID";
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

    #endregion

    #region PRIVATE METHODS

    public void FillOPPreauthClaimsGrid(string cardno, string membid)
    {
        string sql = "";
        string sql1 = "";
        string sql2 = "";

        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthBAL = new OPPreAuthBAL();
            objOPClaimsBAL = new OPClaimsBAL();
            objMasterTypeBAL = new MasterTypeBAL();
            string mastertypecode = "DCPRE";
            string mastertypeentitycode = "HSPRINT";
            string entitycode = "";
            string entitytype = Convert.ToString(Session["entitytype"]);
            if (entitytype.Equals("T"))
            {
                entitycode = Convert.ToString(Session["entitycode"]);
            }
            else if (entitytype.Equals("H"))
            {
                entitycode = Convert.ToString(ViewState["tpacode"]);
            }
            string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);
            if (IsDcPreauthEnable.Equals("YES"))
            {
                dt = objOPPreAuthBAL.FillPreviousPreAuth(entitycode, membid, cardno);

                GridPreauth.DataSource = dt;
                GridPreauth.DataBind();
                int preauthcnt = dt.Rows.Count;

                decimal totalClaimedamt = 0;
                int counter = 0;
                if (preauthcnt > 0)
                {
                    foreach (DataRow drow in dt.Rows)
                    {
                        totalClaimedamt += Convert.ToDecimal(drow["TOTALAPPAMOUNT"]);
                    }
                    counter++;
                }
                if (counter < 1)
                {
                    Lblmsg.Text = "There is no Item to Show !!";
                }
                else
                {
                    if (preauthcnt > 0)
                    {
                        Lblmsg.Text = "OP Preauth";
                    }
                }
            }
            if (IsDcPreauthEnable.Equals("NO") || IsDcPreauthEnable.Equals("YES"))
            {
                decimal totalClaimedamt = 0;
                int counter = 0;
                dt = null;
                dt = new DataTable();
                dt = objOPClaimsBAL.FillPreviousClaim(entitycode, membid, cardno);
                GridClaims.DataSource = dt;
                GridClaims.DataBind();
                if (dt.Rows.Count > 0)
                {
                    LblClaims.Text = "OP Claims";
                    foreach (DataRow drow in dt.Rows)
                    {
                        totalClaimedamt += Convert.ToDecimal(drow["TOTALAPPAMOUNT"]);
                    }
                    counter++;
                }
                if (counter < 1)
                {
                    Lblmsg.Text = "There is no Item to Show !!";
                }
                else
                {
                    //if (preauthcnt > 0)
                    //{
                    //    Lblmsg.Text = "Preauth";
                    //}
                }
            }
            //if (counter < 1)
            //{
            //    Lblmsg.Text = "There is no Item to Show !!";
            //}
            //else
            //{
            //    if (preauthcnt > 0)
            //    {
            //        Lblmsg.Text = "Preauth";
            //    }
            //}
        }

        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    public void FillIPPreauthClaimsGrid(string cardno, string membid)
    {
        string sql = "";
        string sql1 = "";
        string sql2 = "";

        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPreAuthBAL = new PreAuthBAL();
            objClaimsBAL = new ClaimsBAL();
            string entitycode = "";
            string entitytype = Convert.ToString(Session["entitytype"]);
            if (entitytype.Equals("T"))
            {
                entitycode = Convert.ToString(Session["entitycode"]);
            }
            else if (entitytype.Equals("H"))
            {
                entitycode = Convert.ToString(ViewState["tpacode"]);
            }
            dt = objPreAuthBAL.FillPreviousPreAuth(entitycode, membid, cardno);

            GridIPPreauth.DataSource = dt;
            GridIPPreauth.DataBind();
            int preauthcnt = dt.Rows.Count;

            decimal totalClaimedamt = 0;
            int counter = 0;
            if (preauthcnt > 0)
            {
                foreach (DataRow drow in dt.Rows)
                {
                    totalClaimedamt += Convert.ToDecimal(drow["TOTALAPPAMOUNT"]);
                }
                counter++;
            }

            dt = null;
            dt = new DataTable();
            dt = objClaimsBAL.FillPreviousClaim(entitycode, membid, cardno);
            GridIPClaims.DataSource = dt;
            GridIPClaims.DataBind();
            if (dt.Rows.Count > 0)
            {
                LblClaims1.Text = "IP Claims";
                foreach (DataRow drow in dt.Rows)
                {
                    totalClaimedamt += Convert.ToDecimal(drow["TOTALAPPAMOUNT"]);
                }
                counter++;
            }

            if (counter < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
            else
            {
                if (preauthcnt > 0)
                {
                    Lblmsg1.Text = "IP Preauth";
                }
            }
        }

        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion


    protected void GridIPPreauth_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
        catch (Exception ex )
        {
        }
        
    }

    protected void GridIPClaims_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
        catch (Exception ex)
        {
        }
    }

    protected void GridPreauth_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
        catch (Exception ex)
        {
        }
    }

    protected void GridClaims_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
        catch (Exception ex)
        {
        }
    }

    protected void GridReImburse_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
        catch (Exception ex)
        {
        }
    }

    public void FillPreviousClaimsGrid(string cardno, string membid)
    {       
        DataSet ds = null;
        try
        {
            ds = new DataSet();
            objPreAuthBAL = new PreAuthBAL();
            objClaimsBAL = new ClaimsBAL();
            string entitycode = "";
            string entitytype = Convert.ToString(Session["entitytype"]);
            if (entitytype.Equals("T"))
            {
                entitycode = Convert.ToString(Session["entitycode"]);
            }
            else if (entitytype.Equals("H"))
            {
                entitycode = Convert.ToString(ViewState["tpacode"]);
            }
            ds = objPreAuthBAL.getPreviousClaims(entitycode, membid, cardno);

            if (ds.Tables[0].Rows.Count > 0)
            {
                Lblmsg1.Text = "IP Preauth";
                GridIPPreauth.DataSource = ds.Tables[0];
                GridIPPreauth.DataBind();
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                LblClaims1.Text = "IP Claims";
                GridIPClaims.DataSource = ds.Tables[1];
                GridIPClaims.DataBind();
            }

            if (ds.Tables[0].Rows.Count == 0 && ds.Tables[1].Rows.Count == 0)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }

            objMasterTypeBAL = new MasterTypeBAL();
            string mastertypecode = "DCPRE";
            string mastertypeentitycode = "HSPRINT";
            string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, mastertypeentitycode);
            if (IsDcPreauthEnable.Equals("YES"))
            {
                if (ds.Tables[2].Rows.Count > 0)
                {
                    Lblmsg.Text = "OP Preauth";
                    GridPreauth.DataSource = ds.Tables[2];
                    GridPreauth.DataBind();
                }
            }
            if (IsDcPreauthEnable.Equals("NO") || IsDcPreauthEnable.Equals("YES"))
            {
                if (ds.Tables[3].Rows.Count > 0)
                {
                    LblClaims.Text = "OP Claims";
                    GridClaims.DataSource = ds.Tables[3];
                    GridClaims.DataBind();
                }
            }

            if (IsDcPreauthEnable.Equals("NO"))
            {
                if (ds.Tables[3].Rows.Count == 0)
                {
                    Lblmsg.Text = "There is no Item to Show !!";
                }
            }
            else
            {
                if (ds.Tables[2].Rows.Count == 0 && ds.Tables[3].Rows.Count == 0)
                {
                    Lblmsg.Text = "There is no Item to Show !!";
                }
            }

        }
        finally
        {
            if (ds != null) ds.Dispose();
        }
    }
}
