using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Globalization;

public partial class LabSync_CourierNew : System.Web.UI.Page
{
    #region EVENT METHODS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                TextPinCode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TextPinCode.Attributes.Add("onpaste", "JavaScript:return false;");
                TextPhone.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TextPhone.Attributes.Add("onpaste", "JavaScript:return false;");
                TextMobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TextMobile.Attributes.Add("onpaste", "JavaScript:return false;");
                TextPhone1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TextPhone1.Attributes.Add("onpaste", "JavaScript:return false;");
                TextMobile1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtRefManMobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtRefManMobile.Attributes.Add("onpaste", "JavaScript:return false;");
                TextMobile1.Attributes.Add("onpaste", "JavaScript:return false;");
                TextEmail.Attributes.Add("OnChange", "javascript:return ValidateEmail(TextEmail);");
                TxtRefname.Attributes.Add("OnKeyPress", "javascript:return LoginIdValidate1(event);");
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    DdlCountry.Items.AddRange(Helper.GetCountryName());

                    if ((Request.QueryString["courierid"]) != null)
                    {
                        string courierid = Convert.ToString(Request.QueryString["courierid"]);
                        if (Helper.CheckBlackList(courierid))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid CourierID !!');window.close();", true);
                        }
                        else
                        {
                            FillcourierInfo();
                        }
                    }
                    else
                    {
                        string field = "India";
                        if (DdlCountry.Items.FindByText(field) != null)
                        {
                            DdlCountry.ClearSelection();
                            DdlCountry.Items.FindByText(field).Selected = true;
                        }
                    }

                    string userrole = Convert.ToString(Session["userrole"]);
                    if (!(userrole.Contains("Admin") || userrole.Contains("Manager") || userrole.Contains("Power") || userrole.Contains("Super")))
                    {
                        BtnActivate.Visible = false;
                        BtnSave.Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        bool emailSend = false;
      try
       {
       courier_company courier = new courier_company();
       CourierCompanyBAL CourierBal=new CourierCompanyBAL();
        if (validation())
        {
            string sql = null;
            courier.ENTITYCODE = Convert.ToString(Session["entitycode"]);
            courier.COURIERID = Convert.ToString(Request.QueryString["courierid"]);
            courier.ENTRYBY = Convert.ToString(Session["userid"]);
            courier.COURIERNAME = TxtRefname.Text.Trim();
            string profile = TextProfile.Text.Trim();
            string btntype = BtnSave.Text.Trim();
            if (profile.Length > 4000)
            {
                profile = profile.Substring(0, 4000);
            }
            courier.COURIERPROFILE = profile;
            courier.MANAGER = TxtRefManager.Text.Trim();
            courier.MANAGER_MOB = TxtRefManMobile.Text.Trim();
            courier.COURIERTYPE = RadReftype.SelectedItem.Text;
            courier.ADDRESS = TextAddress.Text.Trim();
            courier.CITY = TextCity.Text.Trim();
            courier.REGNO = TextRegNumber.Text.Trim();
            courier.PINCODE = TextPinCode.Text.Trim();
            courier.STATE = TextState.Text.Trim();
            courier.COUNTRY = DdlCountry.SelectedItem.Text;
            courier.EMAIL = TextEmail.Text.Trim();
            courier.PHONE = TextPhone.Text.Trim();
            courier.MOBILE = TextMobile.Text.Trim();
            courier.ALT_EMAIL = TextEmail1.Text.Trim();
            courier.ALT_MOBILE = TextMobile1.Text.Trim();
            courier.ALT_PHONE = TextPhone1.Text.Trim();
            courier.PANNO = TxtPan.Text.Trim();
            courier.TANNO = Txttan.Text.Trim();
            courier.TAXREGNO = TxtServTax.Text.Trim();
            string msg = CourierBal.SvaeCompanyDataBAL(courier, btntype);  
            Session["msg"] = msg;
            emailSend = true;
        }
    }
    catch (HttpException ex)
    {
        Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
    }
    catch (Exception ex)
    {
        Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
    }
    finally
    {
        if (emailSend)
        {
            Pharmacy.CreateCourierCompanyCache();
            Response.Redirect("CourierManage.aspx");
        }
    }
    }
    protected void BtnActiveYes_Click(object sender, EventArgs e)
    {
        CourierCompanyBAL CourierBal = new CourierCompanyBAL();
        courier_company courier = new courier_company();

        courier.COURIERID = Convert.ToString(Request.QueryString["courierid"]);
        courier.EN_DIS_BY = Convert.ToString(Session["userid"]);
        string msg = "";
        string status = "";
        OleDbCommand cmd = null;
        try
        {
            if (BtnActivate.Text.Trim().Equals("Enable"))
            {
                status = "Active";
                Session["msg"] = "Courier Company " + TxtRefname.Text + " has been Enabled !!";
            }
            else
            {
                status = "Inactive";
                Session["msg"] = "Courier Company " + TxtRefname.Text + " has been Disabled !!";
            }
            courier.STATUS = status;
            courier.EN_DIS_REM = TxtCancelremarks.Text.Trim();

            int i = CourierBal.ActiveCourierCompanyBAL(courier);

            Pharmacy.CreateCourierCompanyCache();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"There Seems to be an Exception ... Please Inform the IT Team !!";
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            Response.Redirect("CourierManage.aspx");
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillcourierInfo()
    {
        courier_company courier = new courier_company();
        CourierCompanyBAL CourierBal = new CourierCompanyBAL();
        string profile = "";
        courier.COURIERID = Convert.ToString(Request.QueryString["courierid"]);
        try
        {
            int i = CourierBal.FillCompanyDataBAL(courier); 
            if (i > 0)
            {
                BtnSave.Text = "Update";
                BtnActivate.Visible = true;
                TxtRefname.Text = courier.COURIERNAME;
                TxtRefManager.Text = courier.MANAGER;
                TxtRefManMobile.Text = courier.MANAGER_MOB;
                if (RadReftype.Items.FindByText(courier.COURIERTYPE) != null)
                {
                    RadReftype.ClearSelection();
                    RadReftype.Items.FindByText(courier.COURIERTYPE).Selected = true;
                }
                TextAddress.Text = courier.ADDRESS;
                TextRegNumber.Text = courier.REGNO;
                TextCity.Text = courier.CITY;
                TextPinCode.Text = courier.PINCODE;
                TextState.Text = courier.STATE;
                if (DdlCountry.Items.FindByText(courier.COUNTRY) != null)
                {
                    DdlCountry.ClearSelection();
                    DdlCountry.Items.FindByText(courier.COUNTRY).Selected = true;
                }
                TextEmail.Text = courier.EMAIL;
                TextPhone.Text = courier.PHONE;
                TextMobile.Text = courier.MOBILE;
                TextEmail1.Text = courier.ALT_EMAIL;
                TextPhone1.Text = courier.ALT_PHONE;
                TextMobile1.Text = courier.ALT_MOBILE;
                TxtPan.Text = courier.PANNO;
                Txttan.Text = courier.TANNO;
                TxtServTax.Text = courier.TAXREGNO;
                TextProfile.Text = courier.COURIERPROFILE;
                string status = courier.STATUS;
                if (status.Equals("Active"))
                {
                    BtnActivate.Text = "Disable";
                }
                else
                {
                    BtnActivate.Text = "Enable";
                }
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"There Seems to be an Exception ... Please Inform the IT Team !!";

        }
    }

    private bool validation()
    {
        long result = 0;
        string companyname = TxtRefname.Text.Trim();
        if (companyname.Length < 3)
        {
            Lblmsg.Text = "Please Enter Courier Company  Name !!";
            return false;
        }
        else if (TxtRefManager.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Courier Company Manager Name !!";
            return false;
        }
        else if (TxtRefManMobile.Text.Trim().Length < 10)
        {
            Lblmsg.Text = "Please Enter Courier Manager Mobile Number !!";
            return false;
        }
        else if (!Int64.TryParse(TxtRefManMobile.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Courier Manager Mobile Number [ in Numbers ] !!";
            return false;
        }
        else if (TextAddress.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Pleas Enter the  Courier Company Address !!";
            return false;
        }
        else if (TextCity.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Pleas Enter the  Courier Company City !!";
            return false;
        }
        else if (TextPinCode.Text.Trim().Length > 0)
        {
            if (!Int64.TryParse(TextPinCode.Text.Trim(), out result))
            {
                Lblmsg.Text = "Please Enter Valid Pincode [ in Numbers ] !!";
                return false;
            }
        }
        if (TextState.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter the Courier Company State !!";
            return false;
        }
        else if (TextEmail.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter the courier company Email  !!";
            return false;
        }
        else if (TextPhone.Text.Trim().Length > 0)
        {
            if (!Int64.TryParse(TextPhone.Text.Trim(), out result))
            {
                Lblmsg.Text = "Please Enter Valid Land Line Phone No[ in Numbers ] !!";
                return false;
            }
        }
        if (TextMobile.Text.Trim().Length < 10)
        {
            Lblmsg.Text = "Please Enter Company Mobile No!!";
            return false;
        }
        else if (!Int64.TryParse(TextMobile.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Valid Company Mobile No [ in Numbers ] !!";
            return false;
        }
        if (TextMobile1.Text.Trim().Length > 0)
        {
            if (!Int64.TryParse(TextMobile1.Text.Trim(), out result))
            {
                Lblmsg.Text = "Please Enter Valid Alternate Company Mobile No [ in Numbers ] !!";
                return false;
            }
        }
        if (TextPhone1.Text.Trim().Length > 0)
        {
            if (!Int64.TryParse(TextPhone1.Text.Trim(), out result))
            {
                Lblmsg.Text = "Please Enter Valid Alternate Land Line Phone No [ in Numbers ] !!";
                return false;
            }
        }
        return true;
    }
    #endregion

}