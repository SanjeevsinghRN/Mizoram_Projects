/*'**************************************************************************************************
'   File Name			: LDCDetailsView.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: LDCDetailsView Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 04/10/2012           Shyjith                  Initial webform and Logic Design.
 * 04/10/2012           Santhosh                 Coding done for displaying Lower Deduction/ Exempt details.
' **************************************************************************************************/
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

public partial class Payer_LDCDetailsView : System.Web.UI.Page
{
    #region PRIVATE FIELD
    NewEntityBAL objNewEntityBAL = null;
    ProviderPanEPaymentBAL objProviderPanEPaymentBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string providercode = "";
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
                objNewEntityBAL = new NewEntityBAL();
                DataTable dt = new DataTable();
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode =  Convert.ToString(Session["entitycode"]);
                string payercode = "";
                string requesttype = Request.QueryString["requesttype"] != null ? QueryStringModule.DecryptParam("requesttype", Request.QueryString["requesttype"].ToString()) : string.Empty; //Convert.ToString(Request.QueryString["requesttype"]);
                ViewState["RequestType"] = requesttype;

                //Notifiable Disease
                if (!Request.Url.AbsoluteUri.ToString().Contains("NotifiableDisease.aspx"))
                {
                    string userrole = Session["userrole"].ToString();
                    string hospCode = Session["entitycode"].ToString();
                    if (userrole.ToLower().Equals("preauthorizer"))
                    {
                        PreAuthBAL objpreAuth = new PreAuthBAL();
                        string triggerMsg = objpreAuth.Trigger_Validation("masterpageload", string.Empty, userrole, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, hospCode);

                        if (!String.IsNullOrEmpty(triggerMsg))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');window.location ='../PPN/Hospital/UI/NotifiableDisease.aspx';", true);
                        }
                    }
                }

                if (!IsPostBack)
                {
                    if (entitytype.Equals("H"))
                    {
                        tr_Head.Visible = true;
                        tr_Payer.Visible = true;

                        string Cachekey = entitycode + "_AFF";

                        if (Cache[Cachekey] == null)
                        {
                            dt = objNewEntityBAL.getaffTPA(entitycode);
                            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
                        }
                        dt = new DataTable();
                        dt = (DataTable)Cache[Cachekey];
                        if (dt.Rows.Count > 0)
                        {
                            ddlPayer.DataSource = dt;
                            ddlPayer.DataTextField = Convert.ToString(dt.Columns[1]);
                            ddlPayer.DataValueField = Convert.ToString(dt.Columns[0]);
                            ddlPayer.DataBind();

                        }
                        ddlPayer.Items.Insert(0, "Select TPA");
                        ddlPayer.Items[0].Value = "0";
                        if (dt.Rows.Count < 2)
                        {
                            ddlPayer.ClearSelection();
                            ddlPayer.SelectedIndex = 1;
                            ddlPayer.Enabled = false;
                            payercode = ddlPayer.SelectedItem.Value;
                            providercode = entitycode;
                            FillTdsExemptionGrid(payercode, providercode, requesttype);
                        }
                    }
                    if (entitytype.Equals("T"))
                    {
                        if (Request.QueryString["providercode"] != null && Request.QueryString["payercode"] != null)
                        {
                            payercode = QueryStringModule.DecryptParam("payercode", Request.QueryString["payercode"].ToString()); //Convert.ToString(Request.QueryString["payercode"]);
                            providercode = QueryStringModule.DecryptParam("providercode", Request.QueryString["providercode"].ToString()); //Convert.ToString(Request.QueryString["providercode"]);
                            tr_Payer.Visible = false;
                            FillTdsExemptionGrid(payercode, providercode, requesttype);
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be exception " + ex.ToString();
        }
    }

    protected void ddlPayer_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            Lblmsg.Text = "";
            dt = new DataTable();
            GVPolicyMember.DataSource = dt;
            GVPolicyMember.DataBind();
            string providercode = Convert.ToString(Session["entitycode"]);
            string payercode = ddlPayer.SelectedItem.Value;
            FillTdsExemptionGrid(payercode, providercode,Convert.ToString(ViewState["RequestType"]));
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void FillTdsExemptionGrid(string payercode, string providercode, string requesttype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objProviderPanEPaymentBAL = new ProviderPanEPaymentBAL();
            dt = objProviderPanEPaymentBAL.FillTdsGrid(payercode, providercode, requesttype);
            if (dt.Rows.Count > 0)
            {
                GVPolicyMember.DataSource = dt;
                GVPolicyMember.DataBind();
            }
            else
            {
                Lblmsg.Text = "There is no item to display..";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion

}
