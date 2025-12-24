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
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decentitycode = null;
    string decplatform = null;
    string decinvdate = null;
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

                    if ((Helper.CheckBlackList(entitycode)) || (Helper.CheckBlackList(platform)) || (Helper.CheckBlackList(invdate)))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Entitycode/Platform/Invoice Date');", true);
                    }
                    else
                    {
                        string selectQuery = "SELECT * FROM (SELECT entityname,HNO,LOC,PHONE1,EMAIL,to_char(UPDATEDATE,'dd/MM/yyyy HH:MI AM') BILLDATE ,CASE(BUS_MODEL) WHEN 'Monthly Subscription' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+30),'dd/MM/yyyy') WHEN 'Pay Per Transaction' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+30),'dd/MM/yyyy') WHEN 'Quarterly Subscription' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+90),'dd/MM/yyyy') WHEN 'Half Yearly Subscription' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+180),'dd/MM/yyyy') WHEN 'Yearly Subscription' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+365),'dd/MM/yyyy') WHEN 'License Model' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+365),'dd/MM/yyyy') END BILLPERIOD,b.INVOICEAMT,(b.invoiceamt*b.tax/100) TAXAMT,b.TOTALAMT  FROM power_entityview a,ENTITY_INVOICE_PAYMENT b WHERE a.ENTITYCODE=b.ENTITYCODE AND b.PLATFORM=:vplatform AND b.INV_MONTHYEAR=:vmonthyear AND a.entitycode=:ventitycode ) a,(SELECT NVL(SUM(TOTALAMT)-NVL(SUM(PAY_AMT),0),0) DUE FROM  ENTITY_INVOICE_PAYMENT  WHERE PLATFORM=:vplatform AND INV_MONTHYEAR<:vmonthyear AND entitycode=:ventitycode) b";
                        OracleCommand cmd = new OracleCommand(selectQuery, conn);
                        cmd.Parameters.Add("@vplatform", platform);
                        cmd.Parameters.Add("@vmonthyear", invdate);
                        cmd.Parameters.Add("@ventitycode", entitycode);
                        cmd.Parameters.Add("@vplatform", platform);
                        cmd.Parameters.Add("@vmonthyear", invdate);
                        cmd.Parameters.Add("@ventitycode", entitycode);
                        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adpt.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            DataRow drow = dt.Rows[0];
                            LblCustId.Text = entitycode;
                            LblEntityName.Text = drow["entityname"].ToString();
                            LblEntityAddress.Text = drow["HNO"].ToString()+"</br> "+drow["LOC"].ToString();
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
