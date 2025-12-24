using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class Payer_PAN_TAN_ServiceTax_Payer : System.Web.UI.Page
{
    #region PRIVATE FIELD
    PayerPanEPaymentBAL ObjPayerTaxBAL = new PayerPanEPaymentBAL();
    LABSYNC_ENTITIESBO ObjLabEntBO = new LABSYNC_ENTITIESBO();
    int cachexp = 5;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = new HelperBAL();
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
                TxtPanNo.Attributes.Add("OnKeyPress", "javascript:return txtvalidate(event);");
                TxtTanNo.Attributes.Add("OnKeyPress", "javascript:return txtvalidate(event);");
                TxtServiceTRegNo.Attributes.Add("OnKeyPress", "javascript:return txtvalidate(event);");

                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Claims"))
                    {
                        BtnSaveUpdate.Visible = false;
                    }
                    if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Finance") || userRole.Equals("Viewer"))
                    {
                        // Same Entity Code
                        FillPayerPanDetails();
                        if (userRole.Equals("Viewer"))
                        {
                            BtnSaveUpdate.Visible = false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected bool FinalValidation()
    {
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (TxtPanNo.Text.Trim().Length < 9)
        {
            LblMessage.Text = "Please Enter Proper PAN Number";
            return false;
        }
        if (TxtPanNo.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtPanNo.Text.Trim()))
            {
                LblMessage.Text = specialCharError + " in PAN Number.";
                return false;
            }
        }
        if (TxtTanNo.Text.Trim().Length < 9)
        {
            LblMessage.Text = "Please Enter Proper TAN Number";
            return false;
        }
        if (TxtTanNo.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtTanNo.Text.Trim()))
            {
                LblMessage.Text = specialCharError + " in TAN Number.";
                return false;
            }
        }
        if (TxtServiceTRegNo.Text.Trim().Length < 9)
        {
            LblMessage.Text = "Please Enter Proper Service Tax Registration Number";
            return false;
        }
        if (TxtServiceTRegNo.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtServiceTRegNo.Text.Trim()))
            {
                LblMessage.Text = specialCharError + " in Service Tax Registration Number.";
                return false;
            }
        }
        return true;
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entityname = Convert.ToString(Session["entityname"]);
        try
        {
            if (FinalValidation())
            {
                ObjLabEntBO.PanNo = TxtPanNo.Text.Trim();
                ObjLabEntBO.Tanno = TxtTanNo.Text.Trim();
                ObjLabEntBO.TaxRegNo = TxtServiceTRegNo.Text.Trim();
                ObjLabEntBO.EntityCode = entitycode;
                ObjPayerTaxBAL.BtnSaveUpdate_Click(ObjLabEntBO, entityname);
                LblMessage.Text = "PAN/TAN/Service Tax Reg. No. of " + entityname + " is  Updated";
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveUpdate_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveUpdate_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillPayerPanDetails()
    {
        string[] strArry = new string[4];
        string entitycode = Convert.ToString(Session["entitycode"]);
        strArry = ObjPayerTaxBAL.FillPayerPanDetails(entitycode);
        if (strArry[3].Equals("1"))
        {
            TxtPanNo.Text = strArry[0].ToString();
            TxtTanNo.Text = strArry[1].ToString();
            TxtServiceTRegNo.Text = strArry[2].ToString();
        }
    }
    #endregion
}
