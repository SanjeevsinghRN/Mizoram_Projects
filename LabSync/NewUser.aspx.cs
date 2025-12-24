using Newtonsoft.Json;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_NewUserCreation : BasePage
{
    #region PRIVATE FIELDS
    logindetails BO = new logindetails();
    NewUserBAL BAL = null;
    //NewEntityBAL BALEntity = new NewEntityBAL();
    HelperBAL HBAL = new HelperBAL();
    string userRole = "";
    string userentitytype = "";
    string userid1 = "";
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"];
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    // UserBAL objUserBAL = new UserBAL();
    string decuserid = null;
    Common_Model objModel_Common = new Common_Model();
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    HEM_Model objHospitalEmpanelment = new HEM_Model();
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

            //else if (!objUserBAL.isPageExits(Session["entity_type"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            //{
            //    Response.Redirect(logoutUrl);
            //}
            else
            {
                string entitytype = DDLEntitytype.SelectedValue.ToString();
                string entitycode = Session["entitycode"].ToString();
                userRole = Session["userrole"].ToString().Trim();
                if (Request.QueryString["userid"] != null)
                {
                    decuserid = QueryStringModule.DecryptParam("userid", Request.QueryString["userid"]);
                }
                if (userRole.Contains("Admin"))
                {
                    string referrer = Request.UrlReferrer != null ? Request.UrlReferrer.ToString() : "";

                    if (referrer.Contains("EntityManageUsers.aspx"))
                    {
                        // TR_Entity.Visible = false;
                        Session["entity_type"] = "T";
                    }
                    else if (referrer.Contains("ManageUsers.aspx"))
                    {
                        // TR_Entity.Visible = true;
                        Session["entity_type"] = "H";
                    }
                    //TR_Entity.Visible = false;
                    // getUserRole(Session["entity_type"].ToString());
                }
                if (!IsPostBack)
                {

                    TxtPhone.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtUserID.Attributes.Add("OnKeyPress", "javascript:return LoginIdValidate(event);");
                    TxtMobile.Attributes.Add("OnKeyPress", "javascript:return validateMobile(event);");
                    BtnSaveEdit.Attributes.Add("OnClick", "javascript:return validatefeilds();");
                    //TxtUserName.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtUserID.Attributes.Add("OnPaste", "javascript:return false;");
                    //TxtMobile.Attributes.Add("OnPaste", "javascript:return false;");
                    //TxtPhone.Attributes.Add("OnPaste", "javascript:return false;");
                    Securityquestion.Items.AddRange(new HelperBAL().GetSecurityQuestion());
                    BindAllDropDownDetails();
                    userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Master Viewer") || userRole.Contains("Admin"))
                    {
                        if (userRole.Contains("LabSync"))
                        {
                            DDLEntitytype.Items.AddRange(new HelperBAL().LabEntitySubType());
                        }
                        else
                        {
                            DataTable hospDT = null;
                            try
                            {
                                if (Application["EntityNames"] == null)
                                {
                                    Application["EntityNames"] = new ManageAffBAL().GetEntityNames();
                                }
                                hospDT = (DataTable)Application["EntityNames"];
                                //DDLEntitytype.DataSource = hospDT;
                                //DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                                //DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                                //DDLEntitytype.DataBind();

                                //DDLEntitytype.Items.Insert(0, "Select");
                                //DDLEntitytype.Items[0].Value = "0";

                                //if ((userRole.Contains("HS Power User")) || (userRole.Contains("Super")))
                                //{
                                //    DDLEntitytype.Items.Insert(DDLEntitytype.Items.Count, "HEALTH SPRINT");
                                //    DDLEntitytype.Items[DDLEntitytype.Items.Count - 1].Value = "HS";
                                //}


                            }
                            finally
                            {
                                if (hospDT != null) hospDT.Dispose();
                            }
                            bool flag = true;
                            entitytype = "";
                            if (userRole.Equals("Power User"))
                            {
                                entitytype = "C";
                            }
                            else if (userRole.Contains("TPA"))
                            {
                                entitytype = "T";
                            }
                            else if (userRole.Contains("Hospital"))
                            {
                                entitytype = "H";
                            }
                            else
                            {
                                flag = false;
                            }

                            if (flag)
                            {
                                //if (DDLEntitytype.Items.FindByValue(entitytype) != null)
                                //{
                                //    DDLEntitytype.ClearSelection();
                                //    DDLEntitytype.Items.FindByValue(entitytype).Selected = true;
                                //}
                                //DDLEntitytype.Enabled = false;
                                //DataTable EntitynameDT = null;
                                if (entitytype != "H" && userRole != "Admin")
                                {
                                    DataView dv = new DataView(hospDT);
                                    dv.RowFilter = "entitytype ='" + entitytype + "'";

                                    DDLEntitytype.DataSource = dv.ToTable();
                                    DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                                    DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                                    DDLEntitytype.DataBind();

                                    //DDLEntitytype.Items.Insert(0, "Select");
                                    //DDLEntitytype.Items[0].Value = "0";
                                    hospDT.Dispose();
                                    DDLEntitytype.Enabled = false;
                                }
                                else
                                {
                                    DataView dv = new DataView(hospDT);
                                    dv.RowFilter = "entitytype in ('H','AT')";

                                    DDLEntitytype.DataSource = dv.ToTable();
                                    DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                                    DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                                    DDLEntitytype.DataBind();

                                    DDLEntitytype.Items.Insert(0, "Select");
                                    DDLEntitytype.Items[0].Value = "0";
                                    hospDT.Dispose();
                                    DDLEntitytype.Enabled = true;
                                }

                                fillentityname();
                                getUserRole(DDLEntitytype.SelectedValue);
                            }
                            else
                            {
                                if (Convert.ToString(Session["entity_type"]) == "H")
                                {
                                    DataView dv = new DataView(hospDT);
                                    dv.RowFilter = "entitytype ='" + Convert.ToString(Session["entity_type"]) + "'";

                                    DDLEntitytype.DataSource = dv.ToTable();
                                    DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                                    DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                                    DDLEntitytype.DataBind();

                                    DDLEntitytype.Items.Insert(0, "Select");
                                    DDLEntitytype.Items[0].Value = "0";
                                    hospDT.Dispose();
                                    DDLEntitytype.Enabled = true;
                                }
                                else
                                {

                                    DDLEntitytype.DataSource = hospDT;
                                    DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                                    DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                                    DDLEntitytype.DataBind();

                                    DDLEntitytype.Items.Insert(0, "Select");
                                    DDLEntitytype.Items[0].Value = "0";
                                    hospDT.Dispose();
                                    DDLEntitytype.Enabled = true;
                                }
                            }
                        }
                    }
                    if (userRole.Contains("Admin"))
                    {
                        string referrer = Request.UrlReferrer != null ? Request.UrlReferrer.ToString() : "";

                        if (referrer.Contains("EntityManageUsers.aspx"))
                        {
                            TR_Entity.Visible = false;
                            // Session["entity_type"] = "T";
                        }
                        else
                        {
                            TR_Entity.Visible = true;
                            // Session["entity_type"] = "H";
                        }
                        //TR_Entity.Visible = false;
                        getUserRole(Session["entity_type"].ToString());
                    }
                    if (decuserid != null)
                    {
                        userid1 = decuserid.ToString();
                        if (HBAL.CheckBlackList(userid1))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid User ID !!');", true);
                            BtnSaveEdit.Visible = false;
                        }
                        else
                        {
                            BtnSaveEdit.Text = "Update";
                            checkbtn.Visible = false;
                            BtnActivate.Visible = true;
                            // BtnResetPass.Visible = true;
                            fillUserDetails(userid1);
                        }
                    }
                    if (userRole.Contains("Power User") || userRole.Equals("Master Viewer"))
                    {
                        if (userRole.Contains("Viewer"))
                        {
                            BtnSaveEdit.Visible = false;
                            BtnActivate.Visible = false;
                            // BtnResetPass.Visible = false;
                        }
                    }

                }
            }

        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void checkbtn_Click(object sender, EventArgs e)
    {
        BAL = new NewUserBAL();
        if (IsUserAvailable())
        {
            //checkavl.Text = "User Id " + userid1 + " is Available !!";
            ShowMessage("", "", "User Id " + userid1 + " is Available !!", "");
        }
        else
        {
            // checkavl.Text = "User Id " + userid1 + " is Not Available !!";
            ShowMessage("", "", "User Id " + userid1 + " is Not Available !!", "");
        }
        UpdatePanel4.Update();
    }

    protected void BtnSaveEdit_Click(object sender, EventArgs e)
    {
        BAL = new NewUserBAL();
        BO = new logindetails();
        HBAL = new HelperBAL();
        string flag = "";
        string entitycode = Session["entitycode"].ToString();
        try
        {

            string entitytype = "";
            string CreatorID = Session["userid"].ToString();
            string CreatorRole = Session["userrole"].ToString().Trim();
            BO.USERNAME = TxtUserName.Text.ToString().Trim();
            BO.USERID = TxtUserID.Text.ToString().Trim();
            BO.SECURITYQUESTION = Securityquestion.SelectedItem.Text.Trim();
            BO.SECURITYANSWER = Securityanswer.Text.Trim();
            BO.SECURITYANSWER = Securityanswer.Text.Trim();
            //if (string.IsNullOrEmpty(hfSelectedRoles.Value.Trim()))
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select at least one role before proceeding.');", true);
            //    return;
            //}
            //if (DeDdlUserrole.SelectedValue == "0")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select Default role before proceeding.');", true);
            //    return;
            //}
            string[] rolesArray = hfSelectedRoles.Value.Split(',');
            BO.USERROLE = string.Join(",", rolesArray);
            BO.DEFAULT_USERROLE = DeDdlUserrole.SelectedItem.Value;
            BO.MOBILE = TxtMobile.Text.Trim();
            BO.PHONE = TxtPhone.Text.Trim();
            BO.EMAIL = TxtEmail.Text.Trim();
            BO.CREATORID = CreatorID.ToString().Trim();
            BO.CREATORROLE = CreatorRole.ToString().Trim();
            string Password = "hsprint";
            BO.PASSWORD = new HelperBAL().EncryptPassword(Password);
            if (BO.USERROLE == "DGNO" && ddlDistrict.SelectedValue == "0" || BO.USERROLE == "DVNO" && ddlDistrict.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select District. !!');", true);
                return;
            }
            else
            {
                BO.DISTRICT = ddlDistrict.SelectedItem.Text.Trim();
            }
            string msg = string.Empty;
            bool HEMflag = true;
            if (FinalValidation())
            {
                if (BtnSaveEdit.Text == "Save")
                {
                    msg = getEmailOrMobileno(BO.MOBILE, BO.EMAIL);
                    DataTable dt_isEmpanel = objHospitalEmpanelment.isEmpanelmentExists(TxtMobile.Text, TxtEmail.Text);
                    if (dt_isEmpanel.Rows.Count > 0)
                    {
                        if (dt_isEmpanel.Rows[0]["SOURCE"].ToString() == "EXISTS IN HOSPITAL_EMPANELMENT_DATA")
                        {
                            msg = "Hospital Empanelment Request already exists with the same Mobile Number or Email ID. Please Contact Empanelment Team.";
                            HEMflag = false;
                        }
                    }

                }
                else
                {
                    DataTable dt_isEmpanel = objHospitalEmpanelment.IsEmailDuplicateInBoth(BO.EMAIL, BO.USERID, BO.MOBILE);
                    if (dt_isEmpanel.Rows.Count > 0)
                    {
                        if (dt_isEmpanel.Rows[0]["SOURCE"].ToString() == "EMAIL EXISTS IN LOGINDETAILS")
                        {
                            msg = "EMAIL EXISTS IN LOGINDETAILS";
                            HEMflag = false;
                        }
                        else if (dt_isEmpanel.Rows[0]["SOURCE"].ToString() == "EMAIL EXISTS IN HOSPITAL_EMPANELMENT_DATA")
                        {
                            msg = "EMAIL EXISTS IN HOSPITAL_EMPANELMENT_DATA";
                            HEMflag = false;
                        }
                        else
                        {
                            msg = "Update";
                            HEMflag = true;
                        }
                    }
                    else
                    {
                        msg = "Update";
                        HEMflag = true;
                    }
                }

                if (msg == "Not Found" || msg == "Update" || HEMflag == true)
                {
                    if (IsUserAvailable())
                    {
                        bool emailsend = true;
                        try
                        {

                            userRole = Session["userrole"].ToString().Trim();
                            if (userRole.Contains("LabSync Power User") || userRole.Contains("Admin"))
                            {
                                BO.ENTITYTYPE = Convert.ToString(Session["entity_type"]);
                            }
                            else if (userRole.Contains("Power User") || userRole.Contains("Super"))
                            {
                                BO.ENTITYTYPE = DDLEntitytype.SelectedValue.ToString();
                            }
                            if (userRole.Contains("Admin") && Convert.ToString(Session["entity_type"]) == "T")
                            {
                                BO.ENTITYCODE = entitycode;
                            }
                            else
                            {
                                BO.ENTITYCODE = DDLEntityname.SelectedValue.ToString();
                            }

                            if (BtnSaveEdit.Text == "Save")
                            {
                                flag = "1";
                            }
                            else if (BtnSaveEdit.Text == "Update")
                            {
                                flag = "2";
                            }
                            BAL = new NewUserBAL();
                            BAL.InsertUpdatePowerUser(BO, flag);
                            emailsend = true;
                        }
                        finally
                        {
                            if (emailsend)
                            {
                                try
                                {
                                    string to = TxtEmail.Text.Trim();
                                    string URL = ConfigurationManager.AppSettings["MUHCS_LOGIN"].ToString();

                                    if (to.Length > 3)
                                    {
                                        string subject = "";
                                        string message = "";
                                        string entityname = "";
                                        string passmsg = "";
                                        string mailstatus = "";
                                        if (userRole.Contains("Admin") && BO.ENTITYTYPE != "H")
                                        {
                                            entityname = Session["entityname"].ToString();
                                        }
                                        else
                                        {
                                            entityname = DDLEntityname.SelectedItem.ToString();
                                        }
                                        if (BtnSaveEdit.Text == "Save")
                                        {
                                            Session.Add("msg", BO.USERNAME + " as " + BO.DEFAULT_USERROLE.ToString() + " (Default Role) " + BO.USERROLE.ToString() + " In " + entityname + " Has been Created");
                                            subject = "Your MUHCS ERP System Login Details.";
                                            mailstatus = " created";
                                            //passmsg = "\n\t\tPassword: hsprint";
                                        }
                                        else if (BtnSaveEdit.Text == "Update")
                                        {
                                            Session.Add("msg", "User " + BO.USERNAME + " Has been Updated");
                                            subject = "Your MUHCS ERP System Login Details has been Updated.";
                                            mailstatus = " updated";
                                        }

                                        string cc = "";
                                        string Role = "";
                                        message = "Dear " + BO.USERNAME + ",\n\n" +
                                                   "Your profile has been successfully" + mailstatus + " in the MUHCS Health ERP System.\n" +
                                                   "Below are your login details and assigned roles:\n\n" +

                                                   "User Profile Details\n" +
                                                   "• Name: " + BO.USERNAME + "\n" +
                                                   "• Mobile Number (Login ID): " + BO.MOBILE + "\n" +
                                                   "• Email ID: " + BO.EMAIL + "\n" +
                                                   "• Default Role: " + BO.DEFAULT_USERROLE + "\n" +
                                                   "• Assigned Roles: " + BO.USERROLE + "\n" +
                                                   "• Entity: " + entityname + "\n\n\n" +


                                                   "How to Log In:\n" +
                                                   "1. Go to the login page: " + URL + "\n" +
                                                   "2. Select Operator as the user type\n" +
                                                   "3. Enter your registered mobile number\n" +
                                                   "4. You will receive an OTP on your mobile\n" +
                                                   "5. Enter the OTP to access your account\n" +
                                                   "No password is required — your mobile number and OTP will be used to securely log in.\n\n" +

                                                   "Need Help?\n" +
                                                   "For assistance or support, please contact our helpdesk at 0389-2328223.\n" +
                                                   "We’re glad to have you on board!\n" +
                                                   "Warm regards,\n" +
                                                   "MUHCS ERP Support Team\n" +
                                                   "mizoramuat@gmail.com\n\n" +

                                                   "-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                                                   "POWERED BY \n\n" +
                                                   "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third party or otherwise.\n\n" +
                                                   "Thank you: ";
                                        new HelperBAL().EmailGenerator(to, cc, subject, message);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    //Added by Karthick Hiding error log from user on 16/03/2016
                                    ShowMessage("", "eMail service not available now, intimation cannot be sent now...", "", "");
                                    //checkavl.Text = "eMail service not available now, intimation cannot be sent now...";
                                    appErr.Err_Log_Write("BtnSaveEdit_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
                                }
                                finally
                                {
                                    if (Convert.ToString(Session["entity_type"]) == "T")
                                    {
                                        Response.Redirect("EntityManageUsers.aspx");
                                    }
                                    else
                                    {
                                        Response.Redirect("ManageUsers.aspx");

                                    }

                                }

                            }
                        }
                    }
                    else
                    {
                        //checkavl.Text = "User Id " + BO.USERID + " is Not Available !!";
                        ShowMessage("", "", "User Id " + BO.USERID + " is Not Available !!", "");
                    }
                }
                else
                {
                    //checkavl.Text = msg;
                    ShowMessage("", "", msg, "");
                }

            }

        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            // checkavl.Text = Err_Text;
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            // checkavl.Text = Err_Text;
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            UpdatePanel4.Update();
            string cachkey = Session.SessionID + "_HSPOWERuserinbox";
            Cache.Remove(cachkey);
            string cachkey1 = DDLEntityname.SelectedValue.ToString() + "_ALL_USERID";
            Cache.Remove(cachkey1);
        }

    }

    //protected void BtnSaveEdit_Click(object sender, EventArgs e)
    //{
    //    BAL = new NewUserBAL();
    //    BO = new logindetails();
    //    HBAL = new HelperBAL();
    //    string flag = "";
    //    string entitycode = Session["entitycode"].ToString();
    //    try
    //    {
    //        string[] rolesArray = hfSelectedRoles.Value.Split(',');
    //        string entitytype = "";

    //        string CreatorID = Session["userid"].ToString();
    //        string CreatorRole = Session["userrole"].ToString().Trim();

    //        if (FinalValidation())
    //        {
    //            if (IsUserAvailable())
    //            {
    //                bool emailsend = false;
    //                try
    //                {
    //                    int rowNum = 0;
    //                    foreach (string role in rolesArray)
    //                    {
    //                        BO.USERNAME = TxtUserName.Text.ToString().Trim();
    //                        BO.USERID = TxtUserID.Text.ToString().Trim();
    //                        BO.SECURITYQUESTION = Securityquestion.SelectedItem.Text.Trim();
    //                        BO.SECURITYANSWER = Securityanswer.Text.Trim();

    //                        //BO.USERROLE = portaluserid;
    //                        BO.MOBILE = TxtMobile.Text.Trim();
    //                        BO.PHONE = TxtPhone.Text.Trim();
    //                        BO.EMAIL = TxtEmail.Text.Trim();
    //                        BO.CREATORID = CreatorID.ToString().Trim();
    //                        BO.CREATORROLE = CreatorRole.ToString().Trim();
    //                        string Password = "hsprint";
    //                        BO.PASSWORD = new HelperBAL().EncryptPassword(Password);
    //                        userRole = Session["userrole"].ToString().Trim();
    //                        if (userRole.Contains("LabSync Power User") || userRole.Contains("Admin"))
    //                        {
    //                            BO.ENTITYTYPE = Convert.ToString(Session["entity_type"]);
    //                        }
    //                        else if (userRole.Contains("Power User") || userRole.Contains("Super"))
    //                        {
    //                            BO.ENTITYTYPE = DDLEntitytype.SelectedValue.ToString();
    //                        }
    //                        if (userRole.Contains("Admin"))
    //                        {
    //                            BO.ENTITYCODE = entitycode;
    //                        }
    //                        else
    //                        {
    //                            BO.ENTITYCODE = DDLEntityname.SelectedValue.ToString();
    //                        }

    //                        if (BtnSaveEdit.Text == "Save")
    //                        {
    //                            flag = "1";
    //                        }
    //                        else if (BtnSaveEdit.Text == "Update")
    //                        {
    //                            flag = "2";
    //                        }
    //                        BAL = new NewUserBAL();

    //                        BO.USERROLE = role.Trim();
    //                        rowNum++;
    //                        BAL.InsertUpdatePowerUser(BO, flag, rowNum);

    //                        emailsend = true;
    //                    }
    //                }
    //                finally
    //                {
    //                    if (emailsend)
    //                    {
    //                        try
    //                        {
    //                            string to = TxtEmail.Text.Trim();
    //                            if (to.Length > 3)
    //                            {
    //                                string subject = "";
    //                                string message = "";
    //                                string entityname = "";
    //                                string passmsg = "";
    //                                if (userRole.Contains("Admin"))
    //                                {
    //                                    entityname = Session["entityname"].ToString();
    //                                }
    //                                else
    //                                {
    //                                    entityname = DDLEntityname.SelectedItem.ToString();
    //                                }
    //                                if (BtnSaveEdit.Text == "Save")
    //                                {
    //                                    Session.Add("msg", BO.USERNAME + " as " + BO.USERROLE.ToString() + " In " + entityname + " Has been Created");
    //                                    subject = "Your User Id for " + entityname + " has been created";
    //                                    passmsg = "\n\t\tPassword: hsprint";
    //                                }
    //                                else if (BtnSaveEdit.Text == "Update")
    //                                {
    //                                    Session.Add("msg", "User " + BO.USERNAME + " Has been Updated");
    //                                    subject = "Your User Id for " + entityname + " has been Updated";
    //                                }

    //                                string cc = "";
    //                                string Role = "";
    //                                message = "\n\t\tUser Id: " + BO.USERID + passmsg +
    //                                "\n\t\tEntity: " + BO.ENTITYTYPE +
    //                                "\n\t\tRole: " + BO.USERROLE +
    //                                "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
    //                                "POWERED BY  www.remedinet.com .\n\n\n" +
    //                                "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";
    //                                new HelperBAL().EmailGenerator(to, cc, subject, message);
    //                            }
    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            //Added by Karthick Hiding error log from user on 16/03/2016
    //                            checkavl.Text = "eMail service not available now, intimation cannot be sent now...";
    //                            appErr.Err_Log_Write("BtnSaveEdit_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
    //                        }
    //                        finally
    //                        {
    //                            if (userRole.Contains("Admin"))
    //                            {
    //                                Response.Redirect("EntityManageUsers.aspx");
    //                            }
    //                            else
    //                            {
    //                                Response.Redirect("ManageUsers.aspx", false);

    //                            }

    //                        }

    //                    }
    //                }
    //            }
    //            else
    //            {
    //                checkavl.Text = "User Id " + BO.USERID + " is Not Available !!";
    //            }
    //        }

    //    }
    //    catch (HttpException ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        checkavl.Text = Err_Text;
    //        appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
    //    }
    //    catch (Exception ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        checkavl.Text = Err_Text;
    //        appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
    //    }
    //    finally
    //    {
    //        string cachkey = Session.SessionID + "_HSPOWERuserinbox";
    //        Cache.Remove(cachkey);
    //        string cachkey1 = DDLEntityname.SelectedValue.ToString() + "_ALL_USERID";
    //        Cache.Remove(cachkey1);
    //    }

    //}
    protected void BtnActivate_Click(object sender, EventArgs e)
    {
        string entitycode = Session["entitycode"].ToString();
        BAL = new NewUserBAL();
        bool emailsend = false;
        string userid1 = TxtUserID.Text.ToString();
        string status = "";
        try
        {
            if (BtnActivate.Text == "Enable")
            {
                status = "Y";
            }
            else if (BtnActivate.Text == "Disable")
            {
                status = "N";
            }
            BAL.ResetPowerUserStatus(userid1, status, Session["userid"].ToString());
            emailsend = true;

        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            // checkavl.Text = Err_Text;
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            // checkavl.Text = Err_Text;
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (emailsend)
            {
                try
                {
                    string to = TxtEmail.Text.Trim();
                    if (to.Length > 3)
                    {
                        userRole = Session["userrole"].ToString().Trim();
                        string subject = "";
                        if (BtnActivate.Text == "Enable")
                        {
                            Session.Add("msg", "User ID " + userid1 + " Has been Activated");
                            subject = "Your User Id " + userid1 + " has been enabled!!";

                        }
                        else if (BtnActivate.Text == "Disable")
                        {
                            Session.Add("msg", "User ID " + userid1 + " Has been Disabled");
                            subject = "Your User Id " + userid1 + " has been Disabled!!";
                        }

                        string message = "";
                        string entityname = "";
                        if (userRole.Contains("Admin"))
                        {
                            entityname = Session["entityname"].ToString();
                        }
                        else
                        {
                            entityname = DDLEntityname.SelectedItem.ToString();
                        }
                        string Role = DdlUserrole.SelectedValue.ToString().Trim();
                        string cc = "";
                        message = "\n\t\tUser Id: " + userid1 +
                        "\n\t\tEntity: " + entityname +
                        "\n\t\tRole: " + DeDdlUserrole.SelectedValue.ToString().Trim() + " (Default Role) " + Role +
                        "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                        "POWERED BY  www.remedinet.com .\n\n\n" +
                        "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";
                        new HelperBAL().EmailGenerator(to, cc, subject, message);
                    }
                }
                catch (HttpException ex)
                {
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    // checkavl.Text = Err_Text;
                    ShowMessage("", "", "", Err_Text);
                    appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
                }
                catch (Exception ex)
                {
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    //checkavl.Text = Err_Text;
                    ShowMessage("", "", "", Err_Text);
                    appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
                }
                finally
                {
                    string cachkey1 = DDLEntityname.SelectedItem.Value + "_ALL_USERID";
                    Cache.Remove(cachkey1);
                    string cachkey = Session.SessionID + "_HSPOWERuserinbox";
                    Cache.Remove(cachkey);
                    if (userRole.Contains("Admin"))
                    {
                        Response.Redirect("EntityManageUsers.aspx");
                    }
                    else
                    {
                        Response.Redirect("ManageUsers.aspx");
                    }

                }
            }
        }
    }

    protected void BtnResetPass_Click(object sender, EventArgs e)
    {
        BAL = new NewUserBAL();
        bool emailsend = false;
        string password = "hsprint";
        string encriptpassword = new HelperBAL().EncryptPassword(password);
        string userid1 = TxtUserID.Text.ToString();
        try
        {
            BAL.ResetPowerUserPasswd(userid1, encriptpassword, Session["userid"].ToString());
            emailsend = true;
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            // checkavl.Text = Err_Text;
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //checkavl.Text = Err_Text;
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (emailsend)
            {
                Session.Add("msg", "Password of " + userid1 + " Has been Reset");
                userRole = Session["userrole"].ToString().Trim();
                try
                {
                    string to = TxtEmail.Text.Trim();
                    if (to.Length > 3)
                    {
                        string subject = "Password for User Id " + userid1 + " has been Reset!!";
                        string message = "";
                        string entityname = "";
                        if (userRole.Contains("Admin"))
                        {
                            entityname = Session["entityname"].ToString();
                        }
                        else
                        {
                            entityname = DDLEntityname.SelectedItem.ToString();
                        }
                        string Role = DdlUserrole.SelectedValue.ToString().Trim();
                        string cc = "";
                        message = "\n\t\tUser Id: " + userid1 +
                        "\n\t\tEntity: " + entityname +
                        "\n\t\tPassword:" + password +
                        "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                        "POWERED BY  www.remedinet.com .\n\n\n" +
                        "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";
                        new HelperBAL().EmailGenerator(to, cc, subject, message);
                    }
                }
                catch (HttpException ex)
                {
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    //checkavl.Text = Err_Text;
                    ShowMessage("", "", "", Err_Text);
                    appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
                }
                catch (Exception ex)
                {
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    //checkavl.Text = Err_Text;
                    ShowMessage("", "", "", Err_Text);
                    appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
                }
                finally
                {
                    string cachkey = Session.SessionID + "_HSPOWERuserinbox";
                    Cache.Remove(cachkey);
                    if (userRole.Contains("Admin"))
                    {
                        Response.Redirect("EntityManageUsers.aspx");
                    }
                    else
                    {
                        Response.Redirect("ManageUsers.aspx");
                    }

                }
            }
        }
    }

    protected void DDLEntitytype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DDLEntitytype.SelectedIndex > 0)
            {
                string entitytype = DDLEntitytype.SelectedValue.ToString();
                getUserRole(entitytype);
                fillentityname();

            }
            else
            {
                DDLEntityname.Items.Clear();
                DdlUserrole.Items.Clear();
                DeDdlUserrole.Items.Clear();
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //checkavl.Text = Err_Text;
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            // checkavl.Text = Err_Text;
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    #endregion

    #region PRIVATE METHODS

    public void getUserRole(string entitytype)
    {
        DataTable roleDT = new DataTable();
        try
        {
            BAL = new NewUserBAL();
            userRole = Session["userrole"].ToString().Trim();
            string entitycode = Convert.ToString(Session["entitycode"]);
            roleDT = BAL.getUserRole(entitytype, entitycode, userRole);

            // Clone the original DataTable for filtering
            DataTable filteredDT = roleDT.Clone();

            string selectedRole = DeDdlUserrole.SelectedValue;

            // If a role is selected, remove it from the new DataTable
            if (!string.IsNullOrEmpty(selectedRole) && selectedRole != "0")
            {
                foreach (DataRow row in roleDT.Rows)
                {
                    if (row["ROLE"].ToString() != selectedRole)
                    {
                        filteredDT.ImportRow(row);
                    }
                }
            }
            else
            {
                // No role selected, use all roles
                filteredDT = roleDT.Copy();
                // Bind DeDdlUserrole with original list
                DeDdlUserrole.DataSource = roleDT;
                DeDdlUserrole.DataTextField = "MUHCS_ROLE";
                DeDdlUserrole.DataValueField = "ROLE";
                DeDdlUserrole.DataBind();
                DeDdlUserrole.Items.Insert(0, new ListItem("Select Role", "0"));
            }



            // Bind DdlUserrole with filtered list
            DdlUserrole.DataSource = filteredDT;
            DdlUserrole.DataTextField = "MUHCS_ROLE";
            DdlUserrole.DataValueField = "ROLE";
            DdlUserrole.DataBind();

            // DdlUserrole.Items.Insert(0, new ListItem("Select Role", "0"));
        }
        finally
        {
            if (roleDT != null) roleDT.Dispose();
        }
    }


    protected void fillUserDetails(string userid1)
    {
        BAL = new NewUserBAL();
        BO = RetrivePowerUser();
        if (BO != null)
        {
            TxtUserName.Text = BO.USERNAME;
            TxtUserID.Text = BO.USERID;
            TxtUserID.ReadOnly = true;
            TxtMobile.ReadOnly = true;
            string entitytype = BO.ENTITYTYPE;
            Securityanswer.Text = BO.SECURITYANSWER;
            TxtEmail.Text = BO.EMAIL;
            string question = BO.SECURITYQUESTION;
            string role = BO.DEFAULT_USERROLE;
            hfSelectedRoles.Value = BO.USERROLE;
            string entitycode = BO.ENTITYCODE;
            string actve = BO.ACTIVE;
            string district = BO.DISTRICT;
            if (actve == "Y")
            {
                BtnActivate.Text = "Disable";
            }
            else
            {
                BtnActivate.Text = "Enable";
            }
            TxtPhone.Text = BO.PHONE;
            TxtMobile.Text = BO.MOBILE;
            Securityquestion.ClearSelection();
            if (Securityquestion.Items.FindByText(question.Trim()) != null)
            {
                Securityquestion.Items.FindByText(question.Trim()).Selected = true;
            }
            ddlDistrict.ClearSelection();
            if (ddlDistrict.Items.FindByText(district.Trim()) != null)
            {
                ddlDistrict.Items.FindByText(district.Trim()).Selected = true;
            }
            userRole = Session["userrole"].ToString().Trim();
            if (userRole.Contains("Power User") || userRole.Contains("Super"))
            {
                if (userRole.Contains("LabSync Power User"))
                {
                    if (entitycode.Contains("L_"))
                    {
                        if (DDLEntitytype.Items.FindByValue("L") != null)
                        {
                            DDLEntitytype.ClearSelection();
                            DDLEntitytype.Items.FindByValue("L").Selected = true;
                        }
                    }
                    if (entitycode.Contains("V_"))
                    {
                        if (DDLEntitytype.Items.FindByValue("V") != null)
                        {
                            DDLEntitytype.ClearSelection();
                            DDLEntitytype.Items.FindByValue("V").Selected = true;
                        }

                    }
                }
                else
                {
                    DDLEntitytype.ClearSelection();
                    DDLEntitytype.Items.FindByValue(entitytype).Selected = true;
                }
            }
            else
            {
                DDLEntitytype.ClearSelection();
                DDLEntitytype.Items.FindByValue(entitytype).Selected = true;
            }
            DDLEntitytype.Enabled = false;
            fillentityname();
            if (DeDdlUserrole.Items.FindByValue(role) != null)
            {
                DeDdlUserrole.Items.FindByValue(role).Selected = true;
                getUserRole(Session["entity_type"].ToString());
            }
            if (!userRole.Contains("Admin"))
            {
                getUserRole(DDLEntitytype.SelectedValue);
                if (DDLEntityname.Items.FindByValue(entitycode) != null)
                {
                    DDLEntityname.Items.FindByValue(entitycode).Selected = true;
                }

            }


        }
    }

    private bool IsUserAvailable()
    {
        bool flag = true;
        if (BtnSaveEdit.Text == "Save")
        {
            BAL = new NewUserBAL();
            flag = BAL.IsUserAvailable(TxtUserID.Text.Trim());
        }
        return flag;
    }
    //private void ShowMessage(string strSuccess, string strInfo, string strWarning, string strDanger)
    //{
    //    if (strSuccess != "")
    //    {
    //        Div_AlertSuccess.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strSuccess.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertSuccess.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertSuccess.Visible = false;
    //    }

    //    if (strInfo != "")
    //    {
    //        Div_AlertInfo.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strInfo.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertInfo.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertInfo.Visible = false;
    //    }

    //    if (strWarning != "")
    //    {
    //        Div_AlertWarning.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strWarning.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertWarning.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertWarning.Visible = false;
    //    }

    //    if (strDanger != "")
    //    {
    //        Div_AlertDanger.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strDanger.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertDanger.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertDanger.Visible = false;
    //    }
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", "showMessage('message');", true);
    //    Upl_Message.Update();
    //}
    private bool FinalValidation()
    {
        string specialCharError = "";
        specialCharError = HBAL.SpecialCharacterErrorMsg();
        userRole = Session["userrole"].ToString().Trim();
        bool flag = true;

        if (!userRole.Contains("Admin"))
        {
            if (DDLEntitytype.SelectedIndex < 1)
            {
                flag = false;
                ShowMessage("", "", "Select Entity Type.", "");
            }
            if (flag && DDLEntityname.SelectedIndex < 1)
            {
                flag = false;
                ShowMessage("", "", "Select Entity Name.", "");
            }
        }
        if (flag && TxtUserName.Text.Trim().ToString().Length < 3)
        {
            flag = false;
            ShowMessage("", "", "Enter valid User Name.", "");
        }
        else if (flag && TxtUserName.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtUserName.Text.Trim()))
        {
            //checkavl.Text = specialCharError + " in User Name.";
            ShowMessage("", "", specialCharError + " in User Name.", "");
            flag = false;
        }
        if (flag && TxtUserID.Text.ToString().Length < 3)
        {
            flag = false;
            //checkavl.Text = "Enter valid User Id.";
            ShowMessage("", "", "Enter valid User Id.", "");
        }
        else if (flag && TxtUserID.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtUserID.Text.Trim()))
        {
            //checkavl.Text = specialCharError + " in User Id.";
            ShowMessage("", "", specialCharError + " in User Id.", "");
            flag = false;
        }
        if (flag && Securityquestion.SelectedValue == "0")
        {
            flag = false;
            //checkavl.Text = "Select Security Question.";
            ShowMessage("", "", "Select Security Question.", "");
        }
        if (flag && Securityanswer.Text.Length < 3)
        {
            flag = false;
            //checkavl.Text = "Enter Security Answer";
            ShowMessage("", "", "Enter Security Answer", "");
        }
        else if (flag && Securityanswer.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(Securityanswer.Text.Trim()))
        {
            //checkavl.Text = specialCharError + " in Security Answer.";
            ShowMessage("", "", specialCharError + " in Security Answer.", "");
            flag = false;
        }
        else if (flag && TxtPhone.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtPhone.Text.Trim()))
        {
            //checkavl.Text = specialCharError + " in Phone.";
            ShowMessage("", "", specialCharError + " in Phone.", "");
            flag = false;
        }
        else if (flag && TxtMobile.Text.Trim().Length > 0 && TxtMobile.Text.Trim().Length < 10)
        {
            //checkavl.Text = "Please Enter Valid 10 Digit Mobile Number.";
            ShowMessage("", "", "Please Enter Valid 10 Digit Mobile Number.", "");
            flag = false;
        }
        else if (flag && TxtMobile.Text.Trim().Length == 10 && !HBAL.checkNumeric(TxtMobile.Text.Trim()))
        {
            //checkavl.Text = "Please Enter Valid Mobile No [ in Numbers ].";
            ShowMessage("", "", "Please Enter Valid Mobile No [ in Numbers ].", "");
            flag = false;
        }
        else if (flag && TxtEmail.Text.Trim().Length < 3)
        {
            //checkavl.Text = "Please Enter Email.";
            ShowMessage("", "", "Please Enter Email.", "");
            flag = false;
        }
        else if (flag && TxtEmail.Text.Trim().Length > 0 && !HBAL.IsEmail(TxtEmail.Text.Trim()))
        {
            //checkavl.Text = "Please Enter Email id.";
            ShowMessage("", "", "Please Enter valid Email Id.", "");
            flag = false;
        }
        else if (flag && TxtEmail.Text.Trim().Length > 0 && HBAL.CheckBlackList(TxtEmail.Text.Trim()))
        {
            //checkavl.Text = specialCharError + " in Email id.";
            ShowMessage("", "", specialCharError + " in Email Id.", "");
            flag = false;
        }
        return flag;
    }

    //private bool FinalValidation()
    //{
    //    string specialCharError = "";
    //    specialCharError = HBAL.SpecialCharacterErrorMsg();
    //    userRole = Session["userrole"].ToString().Trim();
    //    bool flag = true;

    //    if (!userRole.Contains("Admin"))
    //    {
    //        if (DDLEntitytype.SelectedIndex < 1)
    //        {
    //            flag = false;
    //           // checkavl.Text = "Select Entity Type.";
    //            ShowMessage("", "", "Select Entity Type.", "");
    //        }
    //        if (flag && DDLEntityname.SelectedIndex < 1)
    //        {
    //            flag = false;
    //           // checkavl.Text = "Select Entity Name.";
    //            ShowMessage("", "", "Select Entity Name.", "");
    //        }
    //    }
    //    if (flag && TxtUserName.Text.Trim().ToString().Length < 3)
    //    {
    //        flag = false;
    //        //checkavl.Text = "Enter valid User Name.";
    //        ShowMessage("", "", "Enter valid User Name.", "");
    //    }
    //    else if (flag && TxtUserName.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtUserName.Text.Trim()))
    //    {
    //        checkavl.Text = specialCharError + " in User Name.";
    //        flag = false;
    //    }
    //    if (flag && TxtUserID.Text.ToString().Length < 3)
    //    {
    //        flag = false;
    //        checkavl.Text = "Enter valid User Id.";
    //    }
    //    else if (flag && TxtUserID.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtUserID.Text.Trim()))
    //    {
    //        checkavl.Text = specialCharError + " in User Id.";
    //        flag = false;
    //    }
    //    if (flag && Securityquestion.SelectedValue == "0")
    //    {
    //        flag = false;
    //        checkavl.Text = "Select Security Question.";
    //    }
    //    if (flag && Securityanswer.Text.Length < 3)
    //    {
    //        flag = false;
    //        checkavl.Text = "Enter Security Answer";
    //    }
    //    else if (flag && Securityanswer.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(Securityanswer.Text.Trim()))
    //    {
    //        checkavl.Text = specialCharError + " in Security Answer.";
    //        flag = false;
    //    }
    //    else if (flag && TxtPhone.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtPhone.Text.Trim()))
    //    {
    //        checkavl.Text = specialCharError + " in Phone.";
    //        flag = false;
    //    }
    //    else if (flag && TxtMobile.Text.Trim().Length > 0 && TxtMobile.Text.Trim().Length < 10)
    //    {
    //        checkavl.Text = "Please Enter Valid 10 Digit Mobile Number.";
    //        flag = false;
    //    }
    //    else if (flag && TxtMobile.Text.Trim().Length == 10 && !HBAL.checkNumeric(TxtMobile.Text.Trim()))
    //    {
    //        checkavl.Text = "Please Enter Valid Mobile No [ in Numbers ].";
    //        flag = false;
    //    }

    //    else if (flag && TxtEmail.Text.Trim().Length < 3)
    //    {
    //        checkavl.Text = "Please Enter Email.";
    //        flag = false;
    //    }
    //    else if (flag && TxtEmail.Text.Trim().Length > 0 && !HBAL.IsEmail(TxtEmail.Text.Trim()))
    //    {
    //        checkavl.Text = "Please Enter Email id.";
    //        flag = false;
    //    }
    //    else if (flag && TxtEmail.Text.Trim().Length > 0 && HBAL.CheckBlackList(TxtEmail.Text.Trim()))
    //    {
    //        checkavl.Text = specialCharError + " in Email id.";
    //        flag = false;
    //    }

    //    return flag;
    //}

    private logindetails RetrivePowerUser()
    {
        BO = new logindetails();
        BAL = new NewUserBAL();
        string userID = decuserid.ToString();
        BO = BAL.RetrivePowerUser(userID);
        return BO;
    }

    public void fillentityname()
    {
        try
        {
            NewUserBAL BAL = new NewUserBAL();
            NewEntityBAL BALEntity = new NewEntityBAL();
            DDLEntityname.Items.Clear();
            string cachkey = "";
            if (DDLEntitytype.SelectedIndex > 0)
            {
                DataTable EntitynameDT = new DataTable();
                string entitytype = DDLEntitytype.SelectedValue.ToString();
                string entitycode = Session["entitycode"].ToString();
                string userRole = Session["userrole"].ToString().Trim();

                string sql = "";
                if (userRole.Contains("HS Power User") || userRole.Contains("Super") || userRole.Contains("Admin"))
                {
                    switch (entitytype)
                    {
                        case "H":
                            // if (Application["AllHospitals"] == null)
                            {
                                Application["AllHospitals"] = new NewEntityBAL().GetALLHospitals_New(entitycode);
                            }
                            EntitynameDT = (DataTable)Application["AllHospitals"];
                            break;
                        case "T":
                            if (Application["AllTPA"] == null)
                            {
                                Application["AllTPA"] = new NewEntityBAL().GetALLTPA();
                            }
                            EntitynameDT = (DataTable)Application["AllTPA"];
                            break;
                        case "I":
                            if (Application["AllInsuranceCompany"] == null)
                            {
                                Application["AllInsuranceCompany"] = new NewEntityBAL().GetALLInsuranceCompany();
                            }
                            EntitynameDT = (DataTable)Application["AllInsuranceCompany"];
                            break;
                        case "D":
                            if (Application["AllDCLabs"] == null)
                            {
                                Application["AllDCLabs"] = new NewEntityBAL().GetALLDCLabs();
                            }
                            EntitynameDT = (DataTable)Application["AllDCLabs"];
                            break;
                        case "C":
                            if (Application["AllCorporate"] == null)
                            {
                                Application["AllCorporate"] = new NewEntityBAL().GetALLCorporate();
                            }
                            EntitynameDT = (DataTable)Application["AllCorporate"];
                            break;

                        case "P":
                            if (Application["AllPharmacy"] == null)
                            {
                                Application["AllPharmacy"] = new NewEntityBAL().GetALLPharmacy();
                            }
                            EntitynameDT = (DataTable)Application["AllPharmacy"];
                            break;
                        case "B":
                            if (Application["AllBloodbank"] == null)
                            {
                                Application["AllBloodbank"] = new NewEntityBAL().GetALLBloodBank();
                            }
                            EntitynameDT = (DataTable)Application["AllBloodbank"];
                            break;
                        case "CC":
                            if (Application["AllCallCenter"] == null)
                            {
                                Application["AllCallCenter"] = new NewEntityBAL().GetAllCallCenter();
                            }
                            EntitynameDT = (DataTable)Application["AllCallCenter"];
                            break;
                        case "AT":
                            if (Application["AllAAT"] == null)
                            {
                                Application["AllAAT"] = new NewEntityBAL().GetAllAAT();
                            }
                            EntitynameDT = (DataTable)Application["AllAAT"];
                            break;
                        case "HD":
                            if (Application["AllHospitalDean"] == null)
                            {
                                Application["AllHospitalDean"] = new NewEntityBAL().GetAllHospitalDean();
                            }
                            EntitynameDT = (DataTable)Application["AllHospitalDean"];
                            break;

                    }
                }
                else if (userRole.Contains("LabSync"))
                {
                    switch (entitytype)
                    {
                        case "L":
                            cachkey = "LabsyncAllLabs" + entitycode;
                            if (HttpRuntime.Cache[cachkey] == null)
                            {
                                new NewEntityBAL().GetALLLabsyncLabs();
                            }
                            EntitynameDT = (DataTable)HttpRuntime.Cache[cachkey];
                            break;
                        case "V":
                            cachkey = "LabsyncAllVendor" + entitycode;
                            if (HttpRuntime.Cache[cachkey] == null)
                            {
                                new NewEntityBAL().GetALLLabsyncVendor();
                            }
                            EntitynameDT = (DataTable)HttpRuntime.Cache[cachkey];
                            break;
                    }
                }
                else
                {
                    EntitynameDT = new NewEntityBAL().GetAffEntityNameType(entitytype, entitycode);
                }

                if (EntitynameDT != null)
                {
                    if (EntitynameDT.Rows.Count > 0)
                    {
                        DDLEntityname.DataSource = EntitynameDT;
                        DDLEntityname.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);

                        DDLEntityname.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                        DDLEntityname.DataBind();
                    }
                }
                DDLEntityname.Items.Insert(0, "Select");
                DDLEntityname.Items[0].Value = "0";

                if (DDLEntitytype.SelectedValue.ToString() == "HS")
                {
                    DDLEntityname.Items.Insert(DDLEntityname.Items.Count, "HEALTH SPRINT");
                    DDLEntityname.Items[DDLEntityname.Items.Count - 1].Value = "HSPRINT";
                }
            }
            else
            {
                DDLEntityname.Items.Clear();
                DDLEntityname.Items.Insert(0, "Select");
                DDLEntityname.Items[0].Value = "0";
            }
        }
        catch (Exception ex)
        {
            throw (ex);

        }

    }

    #endregion

    public string getEmailOrMobileno(string mob, string email)
    {
        DataTable roleDT = new DataTable();
        string msg = string.Empty;
        try
        {
            msg = BAL.getEmailorMob(mob, email);
            //if (count == "0")
            //{
            //    string mobile = Convert.ToString(roleDT.Columns["mobile"]);
            //    string Email = Convert.ToString(roleDT.Columns["Email"]);
            //}
        }

        finally
        {
            if (roleDT != null) roleDT.Dispose();
        }
        return msg;
    }
    private void BindAllDropDownDetails()
    {
        try
        {
            List<InputData> objinput = new List<InputData>();
            objinput.Add(new InputData { Category = "BIS_BENEFICIARY" });
            //objinput.Add(new InputData { Category = "BANK" });
            objinput.Add(new InputData { Category = "BIS_SOURCETYPE" });
            objinput.Add(new InputData { Category = "BIS_RATIONCARDTYPE" });
            objinput.Add(new InputData { Category = "DISTRICT" });
            objinput.Add(new InputData { Category = "BIS_BLOCK" });
            objinput.Add(new InputData { Category = "BIS_VILLAGE" });
            objinput.Add(new InputData { Category = "GENDER" });
            objinput.Add(new InputData { Category = "RELATION" });



            string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
            List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);

            DataTable Dt_LGD_Districts = new DataTable();

            try
            {


                //objModel_Common.Common_FetchAllDistricts(15, out Dt_LGD_Districts);
                //if (Dt_LGD_Districts != null && Dt_LGD_Districts.Rows.Count > 0)
                //{
                //    ViewState["BIS_DISTRICT"] = Dt_LGD_Districts;
                //    var filteredRows = from row in Dt_LGD_Districts.AsEnumerable()
                //                       where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
                //                       select row;
                //    DataTable filteredDataTable = filteredRows.CopyToDataTable();
                //    ddlDistrict.DataSource = filteredDataTable;
                //    ddlDistrict.DataTextField = "districtNameEnglish";
                //    ddlDistrict.DataValueField = "districtCode";
                //    ddlDistrict.DataBind();
                //    ddlDistrict.Items.Insert(0, new ListItem("Select", "0"));
                //    ddlDistrict.SelectedValue = "0";

                //}
                //else
                {
                    ddlDistrict.DataSource = objTwoFields.Where(c => c.Type == "DISTRICT").ToList();
                    ddlDistrict.DataTextField = "Text";
                    ddlDistrict.DataValueField = "Value";
                    ddlDistrict.DataBind();

                }
            }
            catch (Exception ex)
            {

                ddlDistrict.DataSource = objTwoFields.Where(c => c.Type == "DISTRICT").ToList();
                ddlDistrict.DataTextField = "Text";
                ddlDistrict.DataValueField = "Value";
                ddlDistrict.DataBind();
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }


    protected void ButtonHome_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/LabSync/EntityManageUsers.aspx");

    }
    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Response.Redirect(logoutUrlSession);
        //Response.Redirect(Page.ResolveClientUrl("~/hConnect/loginppn_V4.aspx"), true);
    }


    protected void DeDdlUserrole_SelectedIndexChanged(object sender, EventArgs e)
    {
        getUserRole(Session["entity_type"].ToString());
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);
    }
    protected void lnkSwitchRole_Click(object sender, EventArgs e)
    {
        string strUserID = Session["userid"].ToString();
        DataTable DtResponse = new DataTable();
        string strResponse = objModel_Common.Common_GetUserMenuList(strUserID, out DtResponse);

        if (strResponse.ToLower() == "success")
        {
            if (DtResponse.Rows.Count > 0)
            {
                // Remove rows where USERROLE matches the UserID
                for (int i = DtResponse.Rows.Count - 1; i >= 0; i--)
                {
                    if (DtResponse.Rows[i]["USERROLE"].ToString().Trim() == Session["userrole"].ToString().Trim())
                    {
                        DtResponse.Rows[i].Delete();
                    }
                }

                DtResponse.AcceptChanges(); // Apply deletions

                if (DtResponse.Rows.Count > 0)
                {
                    string StrRoles = DtResponse.Rows[0]["USERROLE"].ToString();
                    if (StrRoles.Length > 0)
                    {
                        //Ddl_UserRole.DataSource = DtResponse;
                        //Ddl_UserRole.DataTextField = "MUHCS_ROLE";
                        //Ddl_UserRole.DataValueField = "USERROLE";
                        //Ddl_UserRole.DataBind();
                        //Ddl_UserRole.ClearSelection();
                        //Ddl_UserRole.Items.Insert(0, new ListItem("Select", ""));
                        //Ddl_UserRole.SelectedValue = "";
                    }
                }
            }
        }

        // MPE_ChangeRole.Show();
    }
}