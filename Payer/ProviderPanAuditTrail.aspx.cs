/*'**************************************************************************************************
'   File Name			: Payer_ProviderPanAuditTrail.aspx.cs
'   Author Name		    : Raj Kumar Sharma  
'   Date of creation	: 16/10/2012  
'   Summary				: Payer_ProviderPanAuditTrail Page
'   Revision History    : 1
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 15/10/2012           Shyjith KV               Page design and technical design
 * 16/10/2012           Raj Kumar Sharma         Incorporated Audit Trail for PAN_TAN_ServiceTaxHospital     
 * ' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_ProviderPanAuditTrail : System.Web.UI.Page
{

    #region PRIVATE FIELD
    ProviderPanEPaymentBAL ObjpanTaxHosBAL = null;
    NewEntityBAL ObjNewEntityBAL = null;
    #endregion

    #region EVENT METHODS
    
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable DtProviderAuditTrail = null;
        try
        {

            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";

                if (!IsPostBack)
                {
                    string requesttype = "";
                    ObjpanTaxHosBAL = new ProviderPanEPaymentBAL();
                    ObjNewEntityBAL = new NewEntityBAL();
                    string providercode = Convert.ToString(Session["providercode"]);
                    string payercode = Convert.ToString(Session["entitycode"]);
                    if (Request.QueryString["requesttype"] != null)
                    {
                        requesttype = Convert.ToString(Request.QueryString["requesttype"]);
                        ViewState["requesttype"] = requesttype;
                    }
                    if ((providercode != null || providercode.Length > 3) && (payercode != null || payercode.Length > 3))
                    {
                        DtProviderAuditTrail = ObjpanTaxHosBAL.FillProvederPanAuditTrailGrid(providercode.Trim(), payercode.Trim(), requesttype);
                        lblProvider.Text = ObjNewEntityBAL.getProviderName(providercode);

                        if (DtProviderAuditTrail.Rows.Count > 0)
                        {
                            GVFillProviderPan.DataSource = DtProviderAuditTrail;
                            GVFillProviderPan.DataBind();
                        }
                        else
                        {
                            Lblmsg.Text = "There is no items to display..";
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
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!! " + ex.ToString();
        }
        finally
        {
            if (DtProviderAuditTrail != null) DtProviderAuditTrail.Dispose();
        }
    }

    protected void GVFillProviderPan_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            DataTable DtProviderAuditTrail = new DataTable();
            ObjpanTaxHosBAL = new ProviderPanEPaymentBAL();
            string providercode = Convert.ToString(Session["providercode"]);
            string payercode = Convert.ToString(Session["entitycode"]);
            if ((providercode != null || providercode.Length > 3) && (payercode != null || payercode.Length > 3))
            {
                DtProviderAuditTrail = ObjpanTaxHosBAL.FillProvederPanAuditTrailGrid(providercode.Trim(), payercode.Trim(),Convert.ToString(ViewState["requesttype"]));
                GVFillProviderPan.PageIndex = e.NewPageIndex;
                if (DtProviderAuditTrail.Rows.Count > 0)
                {
                    GVFillProviderPan.DataSource = DtProviderAuditTrail;
                    GVFillProviderPan.DataBind();
                }
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = " There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = " There seems to be an Exception.  !! " + ex.ToString();
        }
    }

    #endregion

}
