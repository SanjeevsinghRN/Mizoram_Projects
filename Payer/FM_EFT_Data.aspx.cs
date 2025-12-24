using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_FM_EFT_Data : System.Web.UI.Page
{
    #region Private Fields
    EPaymentBAL objEPaymentBAL = null;
    HelperBAL objHelperBAL = new HelperBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PayerEFTFileData";
                GridEftData.DataSourceID = "ObjectDataSource1";

                LblEFTID_ProcessInfo.Text = "";
                if (!IsPostBack)
                {
                    if (Request.QueryString["EFTFILEID"] != null)
                    {
                        string eftfileid = QueryStringModule.DecryptParam("EFTFILEID", Request.QueryString["EFTFILEID"].ToString());
                        //string pagetype = QueryStringModule.DecryptParam("PAGETYPE", Request.QueryString["PAGETYPE"].ToString());  //Convert.ToString(Request.QueryString["PAGETYPE"]);

                        if (eftfileid.Length > 3 && eftfileid.Length < 50)
                        {
                            if (objHelperBAL.CheckBlackList(eftfileid))
                            {
                                LblEFTID_ProcessInfo.Text = "Invalid EFT File ID.";
                            }
                            else
                            {
                                Lblmsg.Text = eftfileid;

                                FillPaymentData();
                            }
                        }
                        else
                        {
                            LblEFTID_ProcessInfo.Text = "Invalid EFT File ID.";
                        }
                    }
                    else
                    {
                        Response.Redirect("../hConnect/LoginPPN.aspx");
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
     #endregion

    #region Private Methods
    private void FillPaymentData()
    {
         DataTable Gdt = null;
         objEPaymentBAL = new EPaymentBAL();
        try
        {
            string eftfileid = QueryStringModule.DecryptParam("EFTFILEID", Request.QueryString["EFTFILEID"].ToString());
            string pagetype =Request.QueryString["PAGETYPE"] !=null ?  QueryStringModule.DecryptParam("PAGETYPE", Request.QueryString["PAGETYPE"].ToString()) : string.Empty;

            Gdt = new DataTable();

            if (pagetype != null)
            {

                if (pagetype.Equals("OtherPayment"))
                {
                    Gdt = objEPaymentBAL.OtherPaymentEFTFileData(eftfileid);
                }
                else
                {
                    if (pagetype.Equals("cash"))
                    {
                       // Gdt = objEPaymentBAL.REsetEFTFileDataHistory(eftfileid);
                        Gdt = objEPaymentBAL.EFTFileDataHistory(eftfileid);
                    }
                    else
                    {
                        //Gdt = objEPaymentBAL.EFTFileDataHistory(eftfileid);
                        Gdt = objEPaymentBAL.REsetEFTFileDataHistory(eftfileid);
                    }
                }
            }
          
            string Cachekey = "PayerEFTFileData_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (Gdt.Rows.Count < 1)
            {
                LblEFTID_ProcessInfo.Text = "There is no Item to Show.";
            }
            else
            {
                DataRow grow = Gdt.Rows[0];
                string msg = "EFT Excel Creation Time: " + grow["CREATIONTIME"].ToString();
                if (grow["CONFIRMTIME"].ToString().Length > 3)
                {
                    msg += "; EFT Confirmation Time: " + grow["CONFIRMTIME"].ToString();
                }
                msg += "; Payment Status: " + grow["STATUS"].ToString();
                msg += "<br> Total No. of Claim: " + grow["TOTALCOUNT"].ToString() + "; Total Claim Amount: " + grow["TOTALAMT"].ToString();
                LblEFTID_ProcessInfo.Text = msg;
            }
        }
        finally
        {
            if (Gdt != null)
            {
                Gdt.Dispose();
            }
            objEPaymentBAL = null;
        }

    }
    #endregion
}
