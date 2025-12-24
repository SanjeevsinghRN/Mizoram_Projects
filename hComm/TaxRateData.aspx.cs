using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class hComm_TaxRateData : System.Web.UI.Page
{
    #region Private Fields
    TaxRateDataBAL TaxBAL = null;
    HelperBAL HelpBAL = new HelperBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region Event Methods
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["entitytype"] != null)
            {
                string entityType = Session["entitytype"].ToString();
                if (entityType != "HS")
                {
                    Response.Redirect(logoutUrl);
                }
                else if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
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

                    TxtSTax.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate(event);");
                    TxtCst.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate(event);");
                    Txtvat.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate(event);");
                    TxtSTax.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtCst.Attributes.Add("OnPaste", "javascript:return false;");
                    Txtvat.Attributes.Add("OnPaste", "javascript:return false;");

                    if (!IsPostBack)
                    {
                        string[] TaxRate = new string[3];
                        string cachekey = "TaxRate";
                        if (Cache[cachekey] == null)
                        {
                            TaxBAL = new TaxRateDataBAL();
                            TaxBAL.CreateTaxRate();
                        }
                        TaxRate = (string[])Cache[cachekey];
                        TxtSTax.Text = TaxRate[0].ToString();
                        Txtvat.Text = TaxRate[1].ToString();
                        TxtCst.Text = TaxRate[2].ToString();

                    }
                }
            }
            else
            {
                Response.Redirect(logoutUrl);
            }
        }
        catch (HttpException ex)
        {
            Lblmessage.Text = "There seems to be Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmessage.Text = ex.ToString();
        }
    }

    protected void BtnSaveRate_Click(object sender, EventArgs e)
    {
        double tax = 0;
        double vat = 0;
        double CstTax = 0;
        bool isupdate = false;
        double result;
        if (!Double.TryParse(TxtSTax.Text.Trim(), out result))
        {
            Lblmessage.Text = "Please Enter Service Tax Correctly.";
            return;
        }
        if (!Double.TryParse(Txtvat.Text.Trim(), out result))
        {
            Lblmessage.Text = "Please Enter Vat Correctly.";
            return;
        }
        if (!Double.TryParse(TxtCst.Text.Trim(), out result))
        {
            Lblmessage.Text = "Please Enter CST Correctly.";
            return;
        }
        if (TxtSTax.Text.Length > 0)
        {
            tax = Convert.ToDouble(TxtSTax.Text);
        }
        if (Txtvat.Text.Length > 0)
        {
            vat = Convert.ToDouble(Txtvat.Text);
        }
        if (TxtCst.Text.Length > 0)
        {
            CstTax = Convert.ToDouble(TxtCst.Text);
        }


        if ((HelpBAL.CheckBlackList(TxtSTax.Text)) || (HelpBAL.CheckBlackList(Txtvat.Text)) || (HelpBAL.CheckBlackList(TxtCst.Text)))
        {
            Lblmessage.Text = "You have Entered an Invalid Number.";
        }
        else
        {

            TaxBAL = new TaxRateDataBAL();
            try
            {
                TaxBAL.GetTaxRate(tax, vat, CstTax);
                isupdate = true;
            }
            catch (HttpException ex)
            {
                Lblmessage.Text = "There seems to be Network Problem.";
            }
            catch (Exception ex)
            {
                Lblmessage.Text = ex.ToString();
            }
            finally
            {
                if (isupdate)
                {
                    Lblmessage.Text = "Tax Rate has been Updated.";
                    TaxBAL.CreateTaxRate();
                }
                else
                {
                    Lblmessage.Text = "Tax Rate Cannot be Updated...Please Check the data.";
                }
                TaxBAL = null;
            }
        }

    }
    #endregion
}
