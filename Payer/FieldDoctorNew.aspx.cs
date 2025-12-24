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
public partial class Payer_FieldDoctorNew : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    CampDoctorBAL objCampDoctorBAL = null;
    CampDoctorBO objCampDoctorBO=null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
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
                    TextPinCode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TextPhone.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TextMobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TextPhone1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TextMobile1.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtRefManMobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    objHelperBAL = new HelperBAL();
                    DdlCountry.Items.AddRange(objHelperBAL.GetCountryName());
                    DdlMedicalSpeciality.Items.AddRange(objHelperBAL.GetMedicalSpeciality1());
                    DdlEducation.Items.AddRange(objHelperBAL.GetEducation());
                    DdlHigherEducation.Items.AddRange(objHelperBAL.GetHigherEducation());

                    if (Request.QueryString["FIELDDOCID"] != null)
                    {
                        ViewState["DP_FIELDDOCID"] = QueryStringModule.DecryptParam("FIELDDOCID", Request.QueryString["FIELDDOCID"].ToString());
                        string fielddocid = ViewState["DP_FIELDDOCID"] != null ? ViewState["DP_FIELDDOCID"].ToString() : string.Empty;

                        if (fielddocid.Length > 3 && fielddocid.Length <= 30)
                        {
                            if (objHelperBAL.CheckBlackList(fielddocid))
                            {
                                Lblmsg.Text = "Invalid Field Doctor ID.";
                            }
                            else
                            {
                                FillFieldDocDetails();
                            }
                        }
                        else
                        {
                            Lblmsg.Text = "Invalid Field Doctor ID.";
                        }
                    }
                if (userrole.Contains("CampViewer"))
                {
                    BtnSave.Visible = false;
                    BtnActivate.Visible = false;
                }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
  
    protected void DdlMedicalSpeciality_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            GetSubSpeciality();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }  

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        objCampDoctorBAL = new CampDoctorBAL();
        objHelperBAL = new HelperBAL();
        objCampDoctorBO=new CampDoctorBO();
        string[] Str=new string[2];
        string msg = "";
        string msg1 = "";
        string fielddocid = "";
        string entitycode = Session["entitycode"].ToString();
        try
        {

            if (FinalValidation())
            {
                string entitytype = Convert.ToString(Session["entitytype"]);
                string creatorid = Session["userid"].ToString();
                string creatorrole = Session["userrole"].ToString().Trim();
                string encriptpassword = objHelperBAL.EncryptPassword("hsprint");
                string AppLoginId = "";
                string isLogin = "";
                objCampDoctorBO.ENTITYCODE = entitycode;
                objCampDoctorBO.DOCNAME = TxtDocName.Text.Trim();
                objCampDoctorBO.DOC_MGR = TxtRefManager.Text.Trim();
                objCampDoctorBO.MGR_MOB = TxtRefManMobile.Text.Trim();
                objCampDoctorBO.SPECIALITY = DdlMedicalSpeciality.SelectedItem.Text.Trim();
                objCampDoctorBO.SUB_SPECIALITY = "";
                if (DdlSubSpeciality.SelectedIndex > 0)
                {
                    objCampDoctorBO.SUB_SPECIALITY = DdlSubSpeciality.SelectedItem.Text.Trim();
                }
                objCampDoctorBO.EDUCATION = DdlEducation.SelectedItem.Text;
                objCampDoctorBO.EDU_MEDICALCOLLEGE = TextMedicalCollege1.Text.Trim();
                objCampDoctorBO.HIGHER_EDUCATION = "";
                if (DdlHigherEducation.SelectedIndex > 0)
                {
                    objCampDoctorBO.HIGHER_EDUCATION = DdlHigherEducation.SelectedItem.Text;
                }

                objCampDoctorBO.HIGHEREDU_MEDICALCOLLEG = TextMedicalCollege2.Text.Trim();
                objCampDoctorBO.ADDRESS = TextAddress.Text.Trim();
                objCampDoctorBO.REGNO = TextRegNumber.Text.Trim();
                objCampDoctorBO.CITY = TextCity.Text.Trim();
                objCampDoctorBO.PINCODE = TextPinCode.Text.Trim();
                objCampDoctorBO.STATE = TextState.Text.Trim();
                objCampDoctorBO.COUNTRY = "";
                if (DdlCountry.SelectedIndex > 0)
                {
                    objCampDoctorBO.COUNTRY = DdlCountry.SelectedItem.Text;
                }
                objCampDoctorBO.EMAIL = TextEmail.Text.Trim();
                objCampDoctorBO.PHONE = TextPhone.Text.Trim();
                objCampDoctorBO.MOBILE = TextMobile.Text.Trim();
                objCampDoctorBO.ALT_PHONE = TextPhone1.Text.Trim();
                objCampDoctorBO.ALT_MOBILE = TextMobile1.Text.Trim();
                objCampDoctorBO.ALT_EMAIL = TextEmail1.Text.Trim();
                objCampDoctorBO.PANNO = TxtPan.Text.Trim();
                objCampDoctorBO.TANNO = Txttan.Text.Trim();
                objCampDoctorBO.SERVTAXNO = TxtServTax.Text.Trim();
                objCampDoctorBO.DOC_PROFILE = TextProfile.Text;
                if (objCampDoctorBO.DOC_PROFILE.Length > 4000)
                {
                    objCampDoctorBO.DOC_PROFILE = objCampDoctorBO.DOC_PROFILE.Substring(0, 4000);
                }
                bool emailsend = false;
                try
                {
                    if (Request.QueryString["FIELDDOCID"] != null)
                    {
                        fielddocid = ViewState["DP_FIELDDOCID"] != null ? ViewState["DP_FIELDDOCID"].ToString() : string.Empty;
                        msg = "Field Doctor " + TxtDocName.Text.Trim() + "'s Information has been Updated.";
                        msg1 = "UPDATE";
                    }
                    else
                    {
                        msg = "Field Doctor " + TxtDocName.Text.Trim() + "'s Information has been Saved.";
                        msg1 = "INSERT";
                    }

                    Str = objCampDoctorBAL.SaveCampDoctor(objCampDoctorBO, fielddocid, encriptpassword, creatorid, creatorrole, entitytype);
                    isLogin = Str[0].ToString();
                    AppLoginId = Str[1].ToString();
                    emailsend = true;
                    Session["msg"] = msg;
                    string cacheConsultant = entitycode + "_CONSULTANTS";
                    Cache.Remove(cacheConsultant);
                    string cachekey = "HCCampDoctor" + entitycode;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = ex.ToString() + "There seems to be an exception.";
                }
                finally
                {
                    if (msg1 == "INSERT")
                    {
                        if (emailsend)
                        {
                            string to = TextEmail.Text.Trim();
                            if (to.Length > 3)
                            {
                                string subject = "Your User Id is Created";
                                string message = "Dear " + TxtDocName.Text.Trim() + ",\nYour user id has been created\n" +
                                                 "\n Your User Id: " + AppLoginId +
                                                 "\n Password: hsprint" +
                                                 "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                                                 "POWERED BY  www.remedinet.com .\n\n\n" +
                                                 "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";
                                try
                                {
                                    string cachekey = entitycode + "_HREmailConfig";
                                    if (Cache[cachekey] == null)
                                    {
                                        objCampDoctorBAL.CreateEntityEmailCOnfig(entitycode);
                                    }
                                    DataTable dt = new DataTable();
                                    dt = (DataTable)Cache[cachekey];
                                    string cc = "";
                                    if (dt != null)
                                    {
                                        DataRow drow = dt.Rows[0];
                                        string sentas = drow["SENTAS"].ToString();
                                        string smtphost = drow["SMTPHOST"].ToString();
                                        int smtpport = Convert.ToInt32(drow["SMTPPORT"].ToString());
                                        string smtpuser = drow["SMTPUSER"].ToString();
                                        string smtppasswd = drow["SMTPPASS"].ToString();
                                        objHelperBAL.EmailGenerator1(sentas, smtphost, smtpport, smtpuser, smtppasswd, to, cc, subject, message);
                                    }
                                    else
                                    {
                                        objHelperBAL.EmailGenerator(to, cc, subject, message);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Lblmsg.Text = ex.ToString() + "There seems to be an exception.";
                                }
                            }
                        }
                    }
                    Session["msg"] = msg;
                    Response.Redirect("FieldDoctorManage.aspx");
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            string cachkey = "HCCampDoc_" + entitycode;
            if (Cache[cachkey] != null)
            {
                Cache.Remove(cachkey);
            }
            objCampDoctorBAL = null;
            objCampDoctorBO = null;
            objHelperBAL = null;
        }
    }

    protected void BtnActivate_Click(object sender, EventArgs e)
    {
        objCampDoctorBAL = new CampDoctorBAL();
        string btntext = BtnActivate.Text;
        string status = "";
        bool emailsend = false;
        if (btntext.Equals("Disable"))
        {
            status = "N";
        }
        else
        {
            status = "Y";
        }
        string fielddocid = ViewState["DP_FIELDDOCID"] != null ? ViewState["DP_FIELDDOCID"].ToString() : string.Empty;
        try
        { 
            objCampDoctorBAL.ActivateCampDoctor(status, fielddocid);
            string cachekey1 = "FieldDocIbx_" + Session.SessionID;
            if (Cache[cachekey1] != null)
            {
                Cache.Remove(cachekey1);
            }

            emailsend = true;
            Session["msg"] = "Field Doctor " + TxtDocName.Text + " has been " + btntext + "d.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception.";
        }
        finally
        {        
            if (emailsend)
            {
                Response.Redirect("FieldDoctorManage.aspx");
            }
            objCampDoctorBAL = null;
        }
    }
    #endregion

    #region PRIVATE METHODS

    private void FillFieldDocDetails()
    {
        objCampDoctorBAL = new CampDoctorBAL();
        string fielddocid = ViewState["DP_FIELDDOCID"] != null ? ViewState["DP_FIELDDOCID"].ToString() : string.Empty;
        DataTable Gdt =null;
        try
        {

            Gdt = new DataTable();
            Gdt = objCampDoctorBAL.FillFieldDocDetails(fielddocid);

            if (Gdt.Rows.Count > 0)
            {
                DataRow Grow = Gdt.Rows[0];
                TxtDocName.Text = Grow["DOCNAME"].ToString();
                TxtRefManager.Text = Grow["DOC_MGR"].ToString();

                if (DdlMedicalSpeciality.Items.FindByText(Grow["SPECIALITY"].ToString()) != null)
                {
                    DdlMedicalSpeciality.ClearSelection();
                    DdlMedicalSpeciality.Items.FindByText(Grow["SPECIALITY"].ToString()).Selected = true;
                }
                GetSubSpeciality();
                if (DdlSubSpeciality.Items.FindByText(Grow["SUB_SPECIALITY"].ToString()) != null)
                {
                    DdlSubSpeciality.ClearSelection();
                    DdlSubSpeciality.Items.FindByText(Grow["SUB_SPECIALITY"].ToString()).Selected = true;
                }
                if (DdlEducation.Items.FindByText(Grow["EDUCATION"].ToString()) != null)
                {
                    DdlEducation.ClearSelection();
                    DdlEducation.Items.FindByText(Grow["EDUCATION"].ToString()).Selected = true;
                }

                if (DdlHigherEducation.Items.FindByText(Grow["HIGHER_EDUCATION"].ToString()) != null)
                {
                    DdlHigherEducation.ClearSelection();
                    DdlHigherEducation.Items.FindByText(Grow["HIGHER_EDUCATION"].ToString()).Selected = true;
                }
                TextMedicalCollege1.Text = Grow["EDU_MEDICALCOLLEGE"].ToString();
                TextMedicalCollege2.Text = Grow["HIGHEREDU_MEDICALCOLLEGE"].ToString();
                TextAddress.Text = Grow["ADDRESS"].ToString();
                TextRegNumber.Text = Grow["REGNO"].ToString();
                TextCity.Text = Grow["CITY"].ToString();
                TextMobile.Text = Grow["MOBILE"].ToString();
                TextMobile1.Text = Grow["ALT_MOBILE"].ToString();
                TextPhone.Text = Grow["PHONE"].ToString();
                TextPhone1.Text = Grow["ALT_PHONE"].ToString();
                TextEmail.Text = Grow["EMAIL"].ToString();
                TextEmail1.Text = Grow["ALT_EMAIL"].ToString();
                TextPinCode.Text = Grow["PINCODE"].ToString();
                TextState.Text = Grow["STATE"].ToString();
                if (DdlCountry.Items.FindByText(Grow["COUNTRY"].ToString()) != null)
                {
                    DdlCountry.ClearSelection();
                    DdlCountry.Items.FindByText(Grow["COUNTRY"].ToString()).Selected = true;
                }
                TxtRefManMobile.Text = Grow["MGR_MOB"].ToString();
                TxtPan.Text = Grow["PANNO"].ToString();
                Txttan.Text = Grow["TANNO"].ToString();
                TxtServTax.Text = Grow["SERVTAXNO"].ToString();
                TextProfile.Text = Grow["DOC_PROFILE"].ToString();

                BtnActivate.Visible = true;
                // BtnUserId.Visible = true;
                if (Grow["STATUS"].ToString().Equals("Y"))
                {
                    BtnActivate.Text = "Disable";
                }
                else
                {
                    BtnActivate.Text = "Enable";
                }
                BtnSave.Text = "Update";
            }
            else
            {
                Lblmsg.Text = "Invalid Field Doctor ID.";
            }
        }
        finally
        { 
            objCampDoctorBAL=null;
            if (Gdt != null)
            {
                Gdt.Dispose();
            }       
        }
    }

    protected void ClearFileds()
    {
       
            TxtDocName.Text = "";
            DdlMedicalSpeciality.ClearSelection();
            DdlEducation.ClearSelection();
            TextMedicalCollege1.Text = "";
            DdlHigherEducation.ClearSelection();
            TextMedicalCollege2.Text = "";
            TextAddress.Text = "";
            TextRegNumber.Text = "";
            TextCity.Text = "";
            TextPinCode.Text = "";
            TextState.Text = "";
            DdlCountry.ClearSelection();
            TextEmail.Text = "";
            TextPhone.Text = "";
            TextMobile.Text = "";
            TextEmail1.Text = "";
            TextPhone1.Text = "";
            TextMobile1.Text = "";

            TextProfile.Text = "";
            Txttan.Text = "";
            TxtPan.Text = "";
            TxtServTax.Text = "";
            TxtRefManager.Text = "";
            DdlSubSpeciality.ClearSelection();
    }

    private void GetSubSpeciality()
    {
        objCampDoctorBAL = new CampDoctorBAL();
        DataTable dt = null;
        try
        {          
            DdlSubSpeciality.Items.Clear();
            if (DdlMedicalSpeciality.SelectedIndex > 0)
            {
                string specialityid = DdlMedicalSpeciality.SelectedValue.ToString().Trim();
                dt = new DataTable();
                dt = objCampDoctorBAL.GetSubSpeciality(specialityid);
                DdlSubSpeciality.DataSource = dt;
                DdlSubSpeciality.DataTextField = dt.Columns[1].ToString();
                DdlSubSpeciality.DataValueField = dt.Columns[0].ToString();
                DdlSubSpeciality.DataBind();
            }
            DdlSubSpeciality.Items.Insert(0, "Select SubSpeciality");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',500);", true);
        }
        finally
        {
            objCampDoctorBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }     
        }
    }

    private bool FinalValidation()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        long num;

        if (TxtDocName.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Enter First name.";
            return false;
        }
       
        //else if (DdlMedicalSpeciality.SelectedIndex < 1)
        //{
        //    retval = false;
        //    Lblmsg.Text = "Please Select Medical Speciality.";
        //}
        //else if (DdlEducation.SelectedIndex < 1)
        //{
        //    retval = false;
        //    Lblmsg.Text = "Please Select Education.";
        //}
        if (TextAddress.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Address.";
            return false;
        }
        if (TextCity.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter City.";
            return false;
        }
        if (TextMobile.Text.Trim().Length < 10)
        {
            Lblmsg.Text = "Please Enter Mobile No.(10 digit).";
            return false;
        }
        if (!Int64.TryParse(TextMobile.Text.Trim(), out num))
        {
            Lblmsg.Text = "Please Enter Mobile No. In Number.";
            return false;
        }
        if (TextEmail.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Email ID.";
            return false;
        }

        TextBox[] spRemarks = new TextBox[] { TxtDocName, TxtRefManager, TextMedicalCollege1, TextMedicalCollege2, TextAddress, TextRegNumber, TextCity, TextState, TxtPan, Txttan, TxtServTax, TextProfile };
        string[] spRemarksText = new string[] { "Camp Doctor Name", "Camp Doctor Manager Name", "Medical College", "Medical College(Higher Education)", "Address", "Registration Number", "City", "State", "PAN No", "TAN No", "Service Tax Reg. No", "Profile" };
        for (int i = 0; i < spRemarks.Length; i++)
        {
            if (spRemarks[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                {
                    Lblmsg.Text = specialCharError + " in " +  spRemarksText[i] +".";
                    return false;
                }
            }
        }

        TextBox[] spNum = new TextBox[] { TextPinCode, TextPhone, TextMobile, TextPhone1, TextMobile1, TxtRefManMobile };
        string[] spNumText = new string[] { "PinCode", "Land Line Phone No", "Mobile No", "Alternate Land Line Phone No", "Alternate Mobile No" , "Camp Doctor Manager Mobile"};
        for (int i = 0; i < spNum.Length; i++)
        {
            if (spNum[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkNumeric(spNum[i].Text.Trim()))
                {
                    Lblmsg.Text = spNumText[i] + " should be numeric.";
                    return false;
                }
            }
        }

        TextBox[] spEmail = new TextBox[] { TextEmail, TextEmail1 };
        string[] spEmailText = new string[] { "Email Id", "Alternate Email Id" };
        for (int i = 0; i < spEmail.Length; i++)
        {
            if (spEmail[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.IsEmail(spEmail[i].Text.Trim()))
                {
                    Lblmsg.Text = spEmailText[i] + " is Invalid.";
                    return false;
                }
            }
        }

        return true;
    }
    #endregion
}
