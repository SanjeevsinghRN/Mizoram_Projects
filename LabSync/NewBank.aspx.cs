using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Collections;
using System.Web.UI.WebControls;
using System.Configuration;


public partial class LabSync_NewBank : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL ObjHelperBAL = new HelperBAL();
    MASTERBANKBO ObjMstBankBO = new MASTERBANKBO();
    LABSYNC_ENTITIESBO ObjLabBO = new LABSYNC_ENTITIESBO();
    BanksBAL ObjBankBAL = new BanksBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decentitycode = null;
    string decentitytype = null;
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
                if (Request.QueryString["entitycode"] != null)
                {
                    decentitycode = QueryStringModule.DecryptParam("entitycode", Request.QueryString["entitycode"]);
                }
                if (Request.QueryString["entitytype"] != null)
                {
                    decentitytype = QueryStringModule.DecryptParam("entitytype", Request.QueryString["entitytype"]);
                }
                if (!IsPostBack)
                {
                    Txtpincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtEntitymobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtEntityphone.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtEntityfax.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        DdlCity.Items.AddRange(ObjHelperBAL.GetCity());
                        DDLIndustry.Items.AddRange(ObjHelperBAL.GetIndustry());
                        DDLIndustrySub.Items.Add(new ListItem("Select Sub Industry", "0"));

                        if ((decentitycode!= null) && (decentitytype != null))
                        {
                            string entitycode = Convert.ToString(decentitycode);
                            string entitytype = Convert.ToString(decentitytype);
                            if ((entitycode.Length >= 3) && (entitycode.Length <= 30) && (entitytype.Length > 0) && (entitytype.Length < 5))
                            {
                                if ((ObjHelperBAL.CheckBlackList(entitycode)) || (ObjHelperBAL.CheckBlackList(entitytype)))
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Entitycode OR EntityType.');", true);
                                }
                                else
                                {
                                    fillentitydetails();
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Entitycode Or EntityType.');", true);
                            }
                        }
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void BtnSaveEdit_Click(object sender, EventArgs e)
    {

        string entitytype = "F";
        string industry = "";
        string subindustry = "";
        bool isupdate = false;

        string entitycode = Convert.ToString(decentitycode);
        try
        {
            if (FinalValidation())
            {
                ObjMstBankBO.EntityCode = entitycode;
                ObjMstBankBO.EntityName = TxtEntityname.Text.Trim();
                ObjMstBankBO.Hno = TxtAddress.Text.Trim();
                ObjMstBankBO.Loc = DdlCity.SelectedItem.Text;
                ObjMstBankBO.AreaCode = Convert.ToInt64(Txtpincode.Text.Trim());
                ObjMstBankBO.Street = Txtstate.Text.Trim();
                ObjLabBO.Country = Txtcountry.Text.Trim();
                ObjMstBankBO.Phon1 = TxtEntityphone.Text.Trim();
                ObjMstBankBO.Phon2 = TxtEntitymobile.Text.Trim();
                ObjMstBankBO.Fax = TxtEntityfax.Text.Trim();
                ObjMstBankBO.Email = TxtEntityemail.Text.Trim();
                ObjMstBankBO.WebAddress = TxtWeb.Text.Trim();
                ObjLabBO.EntityType = entitytype;
                ObjLabBO.EntityCode = entitycode; 

                if (DDLIndustry.SelectedIndex > 0)
                {
                    industry = DDLIndustry.SelectedItem.Text;
                }
                ObjLabBO.Industry = industry;

                if (DDLIndustrySub.SelectedIndex > 0)
                {
                    subindustry = DDLIndustrySub.SelectedItem.Text;
                }
                ObjLabBO.SubIndustry = subindustry;
                ObjLabBO.Tanno = Txttan.Text.Trim();
                ObjLabBO.PanNo = TxtPan.Text.Trim();
                ObjLabBO.TaxRegNo = TxtServTax.Text.Trim();
                ObjLabBO.AltContactno = TxtAltContactno.Text.Trim();
                ObjLabBO.AltAddress = TxtAltAddress.Text.Trim();
                ObjLabBO.AltEmailId = TxtAltEmail.Text.Trim();
                string Flag = BtnSaveEdit.Text;

                ObjBankBAL.BtnSaveEdit(ObjMstBankBO, ObjLabBO, Flag);
                isupdate = true;
                string msg = LblEntityType.Text + " " + ObjMstBankBO.EntityName + " Has Been Updated.";
                Session["msg"] = msg;
                Application["AllBank"] = ObjBankBAL.GetALLBank();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if (isupdate)
            {
                string cachkey = Session.SessionID + "_PowerbankIbx";
                if (Cache[cachkey] != null)
                {
                    Cache.Remove(cachkey);
                }

                Response.Redirect("Banks.aspx");
            }
        }
    }
    #endregion

    #region PRIVATE METHODS
    private bool FinalValidation()
    {
        string specialCharError = "";
        specialCharError = ObjHelperBAL.SpecialCharacterErrorMsg();

        long num;
        if (TxtEntityname.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Entityname";
            return false;
        }
        else if (TxtEntityname.Text.Trim().Length > 0 && !ObjHelperBAL.checkSpecialChar(TxtEntityname.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Entityname.";
            return false;
        }
        else if (TxtAddress.Text.Trim().Length > 0 && !ObjHelperBAL.checkSpecialChar(TxtAddress.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Address.";
            return false;
        }
        else if (TxtAddress.Text.Trim().Length > 0 && !ObjHelperBAL.checkSpecialChar(TxtAddress.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Address.";
            return false;
        }
        else if (DdlCity.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select City.";
            return false;
        }
        else if (Txtpincode.Text.Trim().Length < 6)
        {
            Lblmsg.Text = "Please Enter 6 Digit Pincode.";
            return false;
        }
        else if (Txtpincode.Text.Trim().Length == 6 && !ObjHelperBAL.checkNumeric(Txtpincode.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Postal Code [ in Numbers ].";
            return false;
        }
        if (Txtstate.Text.Trim().Length > 0 && !ObjHelperBAL.checkCharWithSpace(Txtstate.Text))
        {
            Lblmsg.Text = "Please Enter characters only in State.";
            return false;
        }
        if (Txtcountry.Text.Trim().Length > 0 && !ObjHelperBAL.checkCharWithSpace(Txtcountry.Text))
        {
            Lblmsg.Text = "Please Enter characters only in Country.";
            return false;
        }
        else if (TxtEntityphone.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Entity Phone.";
            return false;
        }
        else if (TxtEntityphone.Text.Trim().Length > 0 && !ObjHelperBAL.checkSpecialChar(TxtEntityphone.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Entity Phone.";
            return false;
        }
        if (TxtEntitymobile.Text.Trim().Length > 0 && TxtEntitymobile.Text.Trim().Length < 10)
        {
            Lblmsg.Text = "Please Enter Valid 10 Digit Entity Mobile Number.";
            return false;
        }
        if (TxtEntitymobile.Text.Trim().Length == 10 && !ObjHelperBAL.checkNumeric(TxtEntitymobile.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Entity Mobile No [ in Numbers ].";
            return false;
        }
        if (TxtEntityfax.Text.Trim().Length > 0 && !ObjHelperBAL.checkNumeric(TxtEntityfax.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Entity Fax [ in Numbers ].";
            return false;
        }
        else if (TxtEntityemail.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Entity Email.";
            return false;
        }
        else if (TxtEntityemail.Text.Trim().Length > 0 && !ObjHelperBAL.IsEmail(TxtEntityemail.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Email id.";
            return false;
        }
        else if (TxtEntityemail.Text.Trim().Length > 0 && ObjHelperBAL.CheckBlackList(TxtEntityemail.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Email id.";
            return false;
        }
        else if (TxtWeb.Text.Trim().Length > 0 && !ObjHelperBAL.checkSpecialChar(TxtWeb.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Web Address.";
            return false;
        }
        else if (TxtPan.Text.Trim().Length > 0 && !ObjHelperBAL.checkSpecialChar(TxtPan.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in PAN No.";
            return false;
        }
        else if (Txttan.Text.Trim().Length > 0 && !ObjHelperBAL.checkSpecialChar(Txttan.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in TAN No.";
            return false;
        }
        else if (TxtServTax.Text.Trim().Length > 0 && !ObjHelperBAL.checkSpecialChar(TxtServTax.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Service Tax Reg. No.";
            return false;
        }
        else if (TxtAltContactno.Text.Trim().Length > 0 && !ObjHelperBAL.checkSpecialChar(TxtAltContactno.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Entity Alternate Contact No.";
            return false;
        }
        else if (TxtAltEmail.Text.Trim().Length > 0 && !ObjHelperBAL.IsEmail(TxtAltEmail.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid Alternate Email Id.";
            return false;
        }
        else if (TxtAltEmail.Text.Trim().Length > 0 && ObjHelperBAL.CheckBlackList(TxtAltEmail.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Alternate Email Id.";
            return false;
        }
        else if (TxtAltAddress.Text.Trim().Length > 0 && !ObjHelperBAL.checkSpecialChar(TxtAltAddress.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Alternate Address.";
            return false;
        }
        else
        {
            return true;
        }
    }

    private void fillentitydetails()
    {
        DataTable dt = new DataTable();
        ArrayList BoArray = new ArrayList();
        try
        {
            string entitycode = Convert.ToString(decentitycode);
            string entitytype = Convert.ToString(decentitytype);
            BoArray = ObjBankBAL.FillEntityDetails(entitycode, entitytype);

            BtnSaveEdit.Text = "Update";
            if (BoArray.Count > 0)
            {
                ObjMstBankBO = (MASTERBANKBO)BoArray[1];
                ObjLabBO = (LABSYNC_ENTITIESBO)BoArray[0];

                TxtEntityname.Text = ObjMstBankBO.EntityName;
                TxtAddress.Text = ObjMstBankBO.Hno;
                if (DdlCity.Items.FindByText(ObjMstBankBO.Loc) != null)
                {
                    DdlCity.Items.FindByText(ObjMstBankBO.Loc).Selected = true;
                }
                Txtpincode.Text =Convert.ToString(ObjMstBankBO.AreaCode);
                Txtstate.Text = ObjMstBankBO.Street;
                Txtcountry.Text = ObjLabBO.Country;
                TxtEntityphone.Text = ObjMstBankBO.Phon1;
                TxtEntitymobile.Text = ObjMstBankBO.Phon2;
                TxtEntityfax.Text = ObjMstBankBO.Fax;
                TxtEntityemail.Text = ObjMstBankBO.Email;
                TxtWeb.Text = ObjMstBankBO.WebAddress;
                if (DDLIndustry.Items.FindByText(ObjLabBO.Industry) != null)
                {
                    DDLIndustry.Items.FindByText(ObjLabBO.Industry).Selected = true;
                }
                if (DDLIndustrySub.Items.FindByText(ObjLabBO.SubIndustry) != null)
                {
                    DDLIndustrySub.Items.FindByText(ObjLabBO.SubIndustry).Selected = true;
                }

                TxtPan.Text = ObjLabBO.PanNo  ;
                Txttan.Text = ObjLabBO.Tanno;
                TxtServTax.Text = ObjLabBO.TaxRegNo;
                TxtAltContactno.Text = ObjLabBO.AltContactno;
                TxtAltEmail.Text = ObjLabBO.AltEmailId;
                TxtAltAddress.Text = ObjLabBO.AltAddress;
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    #endregion

}
