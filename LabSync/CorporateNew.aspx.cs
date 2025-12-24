using System;
using System.Data;
using System.Web;
using System.Web.UI;
using Encrypt;
using System.Web.UI.WebControls;

public partial class LabSync_CorporateNew : System.Web.UI.Page
{ 
    #region PRIVATE FIELDS
    int cachexp = 5;
    CorporateNewBAL CourpBal = new CorporateNewBAL();
    Corporate_EntityBO CrporateBo = new Corporate_EntityBO();
    HelperBAL HelperBAL = new HelperBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtEntityphone.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtEntitymobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtpincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtEntityfax.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtAltContactno.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    DdlCity.Items.AddRange(HelperBAL.GetCity());
                    DDLIndustry.Items.AddRange(HelperBAL.GetIndustry());
                    DDLIndustrySub.Items.Add(new ListItem("Select Sub Industry", "0"));
                    if (Request.QueryString["CORP"] != null)
                    {
                        string corpcode = Convert.ToString(Request.QueryString["CORP"]);
                        if ((corpcode.Length >= 3) && (corpcode.Length <= 30))
                        {
                            if ((HelperBAL.CheckBlackList(corpcode)))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Corporatecode !!');", true);
                            }
                            else
                            {
                                FillentityDetails();
                                LblCoprareHeader.Text = "Update Corporate Entity Information for " + corpcode;
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Corporatecode !!');", true);
                        }
                    }
                    else
                    {
                        HidFlag.Value = "MIEI";
                    }
                    string UserRole = Session["userrole"].ToString().Trim();
                    if (!(UserRole.Contains("Power User") || UserRole.Contains("Admin") || UserRole.Contains("Manager")))
                    {
                        BtnSaveEdit.Visible = false;
                    }
                }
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
    }

    protected void BtnSaveEdit_Click(object sender, EventArgs e)
    {
        string msg = "";
        // string industry = "";
        bool isupdate = false;
        string Password = ""; 
        string EntityName = Convert.ToString(Session["entityname"]);
        string UserRole = Convert.ToString(Session["userrole"]);
        string HFlag=HidFlag.Value.ToString().Trim();
        try
        {
            if (FinalValidation())
            {
                CrporateBo.ENTITYCODE = Convert.ToString(Session["entitycode"]).Trim();

                if (!HFlag.Equals("MIEI"))
                {
                    CrporateBo.CORPCODE = Convert.ToString(Request.QueryString["CORP"]);
                }
                else
                {
                    Password = HelperBAL.EncryptPassword("hsprint");
                }
                CrporateBo.CORPNAME = TxtEntityname.Text.Trim();
                CrporateBo.ADDRESS = TxtAddress.Text.Trim();
                CrporateBo.LOC = DdlCity.SelectedItem.Text;
                CrporateBo.AREACODE = Txtpincode.Text.Trim();
                CrporateBo.STATE = Txtstate.Text.Trim();
                CrporateBo.COUNTRY = Txtcountry.Text.Trim();
                CrporateBo.CONTACPERS = TxtContPerson.Text.Trim();
                CrporateBo.HRPERS = TxtHrMan.Text.Trim();
                CrporateBo.PHONE1 = TxtEntityphone.Text.Trim();
                CrporateBo.PHONE2 = TxtEntitymobile.Text.Trim();
                CrporateBo.FAX = TxtEntityfax.Text.Trim();
                CrporateBo.EMAIL = TxtEntityemail.Text.Trim();
                CrporateBo.WEBADDRESS = TxtWeb.Text.Trim();
                if (DDLIndustry.SelectedIndex > 0)
                {
                    CrporateBo.INDUSTRY = DDLIndustry.SelectedItem.Text;
                }
                if (DDLIndustrySub.SelectedIndex > 0)
                {
                    CrporateBo.SUBINDUSTRY = DDLIndustrySub.SelectedItem.Text;
                }
                CrporateBo.CREATEDBY = Convert.ToString(Session["userid"]);
                CrporateBo.TANNO = Txttan.Text.Trim();
                CrporateBo.PANNO = TxtPan.Text.Trim();
                CrporateBo.TAXREGNO = TxtServTax.Text.Trim();
                CrporateBo.ALTCONTACTNO = TxtAltContactno.Text.Trim();
                CrporateBo.ALTADDRESS = TxtAltAddress.Text.Trim();
                CrporateBo.ALTEMAILID = TxtAltEmail.Text.Trim();
                CourpBal.SaveCorporateDetailBal(CrporateBo, Password,HFlag, UserRole);
                isupdate = true;

                if (BtnSaveEdit.Text.Equals("Save") && HFlag.Equals("MIEI"))
                {
                    msg = "New Copropate " + CrporateBo.CORPNAME + " Has Been Created !!";
                }
                else
                {
                    if (BtnSaveEdit.Text.Equals("Save"))
                    {
                        msg = "Copropate " + CrporateBo.CORPNAME + " Has Been Added For  " + EntityName + "!!";
                    }
                    else
                    {
                        msg = "Copropate " + CrporateBo.CORPNAME + " Has Been Updated !!";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
        finally
        {
            if (isupdate)
            {
                Lblmsg.Text = msg;
                string cachekey = "EntityCorporate_" + CrporateBo.ENTITYCODE;
                Cache.Remove(cachekey);
                string cachkey = Session.SessionID + "_CorporateIbx";
                if (Cache[cachkey] != null)
                {
                    Cache.Remove(cachkey);
                }
                Session["msg"] = msg;
                Response.Redirect("CorporateInbox.aspx");
            }
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillentityDetails()
    {
        CrporateBo.CORPCODE = Convert.ToString(Request.QueryString["CORP"]).Trim();
        CrporateBo.ENTITYCODE = Convert.ToString(Session["entitycode"]);
        string flag = "";

        try
        {
            flag = CourpBal.FillCorporateDetailBal(CrporateBo);
            if (flag != "")
            {
                TxtEntityname.ReadOnly = true;
                HidFlag.Value = flag;
                if (flag.Equals("EU"))
                {
                    BtnSaveEdit.Text = "Update";
                }
                TxtEntityname.Text = CrporateBo.CORPNAME;
                TxtAddress.Text = CrporateBo.ADDRESS;
                if (DdlCity.Items.FindByText(CrporateBo.LOC) != null)
                {
                    DdlCity.Items.FindByText(CrporateBo.LOC).Selected = true;
                }
                Txtpincode.Text = CrporateBo.AREACODE;
                Txtstate.Text = CrporateBo.STATE;
                Txtcountry.Text = CrporateBo.COUNTRY;
                TxtContPerson.Text = CrporateBo.CONTACPERS;
                TxtHrMan.Text = CrporateBo.HRPERS;
                TxtEntityphone.Text = CrporateBo.PHONE1;
                TxtEntitymobile.Text = CrporateBo.PHONE2;
                TxtEntityfax.Text = CrporateBo.FAX;
                TxtEntityemail.Text = CrporateBo.EMAIL;
                TxtWeb.Text = CrporateBo.WEBADDRESS;
                if (DDLIndustry.Items.FindByText(CrporateBo.INDUSTRY) != null)
                {
                    DDLIndustry.Items.FindByText(CrporateBo.INDUSTRY).Selected = true;
                }
                if (DDLIndustrySub.Items.FindByText(CrporateBo.SUBINDUSTRY) != null)
                {
                    DDLIndustrySub.Items.FindByText(CrporateBo.SUBINDUSTRY).Selected = true;
                }
                TxtPan.Text = CrporateBo.PANNO;
                Txttan.Text = CrporateBo.TANNO;
                TxtServTax.Text = CrporateBo.TAXREGNO;
                TxtAltContactno.Text = CrporateBo.ALTCONTACTNO;
                TxtAltEmail.Text = CrporateBo.ALTEMAILID;
                TxtAltAddress.Text = CrporateBo.ALTADDRESS;
            }
        }
        catch(Exception ex)
        {
            throw ex;
        }
    }

    private bool FinalValidation()
    {
        long num;
        if (TxtEntityname.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Entityname !!";
            return false;
        }
        else if (DdlCity.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select City !!";
            return false;
        }
        else if (Txtpincode.Text.Trim().Length <5) 
        {
            Lblmsg.Text = "Please Enter Pin Code !!";
            return false;
        }
        else if (!Int64.TryParse(Txtpincode.Text.Trim(), out num))
        {
            Lblmsg.Text = "Please Enter Pin Code In Number !!";
            return false;
        }
        else if (TxtEntityphone.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Entity Phone !!";
            return false;
        }
        else if (!Int64.TryParse(TxtEntityphone.Text.Trim(), out num))
        {
            Lblmsg.Text = "Please Enter Entity Telephone In Number !!";
            return false;
        }
        else if ((TxtEntitymobile.Text.Trim().Length > 0) && (!Int64.TryParse(TxtEntitymobile.Text.Trim(), out num)))
        {
            Lblmsg.Text = "Please Enter mobile No In Number !!";
            return false;
        }
        else if ((TxtEntityfax.Text.Trim().Length > 0) && (!Int64.TryParse(TxtEntityfax.Text.Trim(), out num)))
        {
            Lblmsg.Text = "Please Enter Fax No. In Number !!";
            return false;
        }
        else if (TxtEntityemail.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Entity Email !!";
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion
}