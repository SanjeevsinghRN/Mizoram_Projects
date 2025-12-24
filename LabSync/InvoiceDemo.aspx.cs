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

public partial class hConnect_HShConBill_Hosp : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    EntityInvoicesBAL objEntityInvoicesBAL = null;
    HelperBAL objHelperBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decentitycode = null;
    string decplatform = null;
    string decinvdate = null;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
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
            if (!IsPostBack)
            {
                if (Request.QueryString["entitycode"] != null)
                {
                    decentitycode = QueryStringModule.DecryptParam("entitycode", Request.QueryString["entitycode"]);
                }
                if (Request.QueryString["platform"] != null)
                {
                    decplatform = QueryStringModule.DecryptParam("platform", Request.QueryString["platform"]);
                }
                if (Request.QueryString["invdate"] != null)
                {
                    decinvdate = QueryStringModule.DecryptParam("invdate", Request.QueryString["invdate"]);
                }

                if ((decentitycode != null) && (decplatform != null) && (decinvdate != null))
                {
                    string entitycode = Convert.ToString(decentitycode);
                    string platform = Convert.ToString(decplatform);
                    string invdate = Convert.ToString(decinvdate);
                    objHelperBAL = new HelperBAL();
                    if ((objHelperBAL.CheckBlackList(entitycode)) || (objHelperBAL.CheckBlackList(platform)) || (objHelperBAL.CheckBlackList(invdate)))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Entitycode/Platform/Invoice Date');", true);
                    }
                    else
                    {
                        objEntityInvoicesBAL = new EntityInvoicesBAL();
                        DataTable dt = null;
                        dt = new DataTable();
                        dt = objEntityInvoicesBAL.FillDemoInvoiceData(platform, invdate, entitycode);
                        if (dt.Rows.Count > 0)
                        {
                            DataRow drow = dt.Rows[0];
                            LblCustId.Text = entitycode;
                            LblEntityName.Text = drow["entityname"].ToString();
                            LblEntityAddress.Text = drow["HNO"].ToString() + "</br> " + drow["LOC"].ToString();
                            LblEntityPhone.Text = drow["PHONE1"].ToString();
                            LblBillDate.Text = drow["BILLDATE"].ToString();
                            LblBillPeriod.Text = drow["BILLPERIOD"].ToString();
                            LblEarlierDueAmt.Text = drow["DUE"].ToString();

                            LblTotalBill.Text = drow["TOTALAMT"].ToString();
                            LblSerTax.Text = drow["TAXAMT"].ToString();
                            LblTotalBill1.Text = drow["TOTALAMT"].ToString();
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Entitycode/Platform/Invoice Date');", true);
                }
            }
        }
    }
}
