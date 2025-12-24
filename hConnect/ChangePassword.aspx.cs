using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.IO;
using System.Text;
using System.Configuration;

public partial class hConnect_ChangePassword : System.Web.UI.Page
{
    #region PRIVATE VARIABLE
    //string defaultlogo = "../images/logo.png";
    //int w0 = 125;
    UserBAL objUserBAL=null;
    //logindetails objlogindetails=null;
    HelperBAL objhelper = new HelperBAL();
    ProfileBAL objprofileBAL = new ProfileBAL();
    UserBAL objuser = new UserBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion


    protected void Page_Load(object sender, EventArgs e)
    {
       
        try
        {
            if (Session["userid"] == null )
            {
                Response.Redirect(logoutUrlSession);
            }
            //else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            //{
            //    Response.Redirect(logoutUrlSession);
            //}
            else
            {
                TxtSecAnswer.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TxtSecAnswer');");

                if (!IsPostBack)
                {
                    LblUserId.Text = Session["userid"].ToString();
                    string entitytype = Session["entitytype"].ToString();
                    string userRole = Session["userrole"].ToString();
                    ViewState["redirectpg"] =  objuser.GetUrl(entitytype, userRole);
                    DDLSecQuestion.Items.AddRange(objhelper.GetSecurityQuestion());

                    if (Request.QueryString["reqtype"] != null)
                    {
                        string strProfile = QueryStringModule.DecryptParam("reqtype", Request.QueryString["reqtype"].ToString());
                        
                        if (strProfile.Equals("notmatch"))
                        {
                            BtnUpdateAccount.Visible = true;
                            if (Session["userid"] == null || Session["PwdAuthToken"] == null || Request.Cookies["PwdAuthToken"] == null)
                            {
                                Response.Redirect(logoutUrlSession);
                            }
                            else if (Session["PwdAuthToken"] != null && Request.Cookies["PwdAuthToken"] != null && !Session["PwdAuthToken"].ToString().Equals(Request.Cookies["PwdAuthToken"].Value))
                            {
                                Response.Redirect(logoutUrlSession);
                            }
                            else
                            {
                                LBLMessage1.Text = "Current Password did not match with password policy. Please try combination of one uppercase, one lowercase, one special character(!@#$*-_) and one numeric values. Minimum length is 8 characters.  ";
                                DataTable dt = new DataTable();
                                dt = objprofileBAL.GetUserDetail(LblUserId.Text);
                                if (dt.Rows.Count > 0)
                                {
                                    txtEmail.Text = dt.Rows[0]["EMAIL"].ToString();
                                    if (DDLSecQuestion.Items.FindByText(dt.Rows[0]["SECURITYQUESTION"].ToString()) != null)
                                    {
                                        DDLSecQuestion.Items.FindByText(dt.Rows[0]["SECURITYQUESTION"].ToString()).Selected = true;
                                    }
                                    TxtSecAnswer.Text = dt.Rows[0]["SECURITYANSWER"].ToString();
                                }
                            }
                        }

                       if (strProfile.Equals("true"))
                       {
                            BtnUpdateAccount.Visible = true;
                            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
                            {
                                Response.Redirect(logoutUrlSession);
                            }
                            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
                            {
                                Response.Redirect(logoutUrlSession);
                            }
                            else
                            {
                                btnClose.Visible = false;
                                DataTable dt = new DataTable();
                                dt = objprofileBAL.GetUserDetail(LblUserId.Text);
                                if (dt.Rows.Count > 0)
                                {
                                    txtEmail.Text = dt.Rows[0]["EMAIL"].ToString();
                                    if (DDLSecQuestion.Items.FindByText(dt.Rows[0]["SECURITYQUESTION"].ToString()) != null)
                                    {
                                        DDLSecQuestion.Items.FindByText(dt.Rows[0]["SECURITYQUESTION"].ToString()).Selected = true;
                                    }
                                    TxtSecAnswer.Text = dt.Rows[0]["SECURITYANSWER"].ToString();
                                    tr_email.Visible = false;
                                }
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
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }
    protected void BtnUpdateAccount_Click(object sender, EventArgs e)
    {
        ////karthi  on 07/05/2012 - hsprint change password  this button added newly
        LBLMessage1.Text = "";
        string userid = LblUserId.Text.Trim();
        string oldpassword = Request.Form["hidOldPassword"]; //TxtOldPassword.Text.Trim();
        string encr_old_pass = objhelper.EncryptPassword(oldpassword);
        string password = "";
        string repassword = "";
        //string selectquery = "Select PASSWORD from logindetails where userid=?";
        //OleDbCommand cmd = new OleDbCommand(selectquery, conn);
        //cmd.Parameters.AddWithValue("@vuserid", userid);
        try
        {

            string[] StrArr = new string[2];
            StrArr = objprofileBAL.GetProfilePassword(userid);
            //conn.Open();
            //OleDbDataReader dt[0] = cmd.ExecuteReader();
            //conn.Close();

            string specialCharError = objhelper.SpecialCharacterErrorMsg();
            if (StrArr[0].Equals("true"))
            {
                if (StrArr[1].Equals(encr_old_pass))
                {
                    if (Request.Form["hidPasswords"].Trim().Length > 0)
                    {
                        password = Request.Form["hidPasswords"].Trim();
                        repassword = Request.Form["hidRePassword"].Trim(); //TxtRePassword.Text.Trim();
                        if ((password.Length < 8) || (repassword.Length < 8) || (TxtSecAnswer.Text.Trim().Length < 3)) // modified by karthi 07-05-2014
                        {
                            LBLMessage1.Text = "Please Re Enter Your New Passsword (Min 8 Character) Please try combination of one uppercase, one lowercase, one special character(!@#$*-_) and one numeric values or Enter Secret Answer (Min 3 Character).";
                            
                        }
                        else if (TxtSecAnswer.Text.Trim().Length > 0 && !objhelper.checkSpecialChar(TxtSecAnswer.Text.Trim()))
                        {
                            LBLMessage1.Text = specialCharError + " in Security Answer.";
                            
                        }
                        else if (txtEmail.Text.Trim().Length > 0 && !objhelper.IsEmail(txtEmail.Text.Trim()))
                        {
                            LBLMessage1.Text = "Please Enter Valid Email id.";
                            
                        }
                        else if (txtEmail.Text.Trim().Length > 0 && objhelper.CheckBlackList(txtEmail.Text.Trim()))
                        {
                            LBLMessage1.Text = specialCharError + " in Email Id.";
                            
                        }
                        else
                        {

                            if (password.Equals(repassword))
                            {
                                PasswordPolicy pwdPolicy = new PasswordPolicy();
                                if (!(pwdPolicy.IsValid(password) == true))
                                {
                                    LBLMessage1.Text = "Password policy did not match. Please try combination of one uppercase, one lowercase, one special character(!@#$*-_) and one numeric values. Minimum length is 8 characters.  ";
                                    return;
                                }
                                if (!password.Equals(oldpassword))  // karthi  on 04/04/2012 - hsprint change password only if condition added
                                {
                                    if (!DDLSecQuestion.SelectedItem.Text.Equals("Select One")) // karthi  on 07/05/2012
                                    {
                                        if (TxtSecAnswer.Text.Length < 3)
                                        {
                                            LBLMessage1.Text = "Please enter the Security Answer.";
                                            
                                        }
                                        else if (txtEmail.Text.Length < 3)
                                        {
                                            LBLMessage1.Text = "Please enter the Email id.";
                                            
                                        }
                                        else
                                        {
                                            if (password != "hsprint")  // karthi  on 04/04/2012 - hsprint change password only if condition added
                                            {
                                                BtnUpdateAccount.Visible = false;
                                                btnClose.Visible = false;
                                                string encrypt_password = objhelper.EncryptPassword(password);
                                                string secquestion = DDLSecQuestion.SelectedItem.Text;
                                                string secanswer = TxtSecAnswer.Text.Trim();
                                                string email = txtEmail.Text.Trim();
                                                string strProfile = QueryStringModule.DecryptParam("reqtype", Request.QueryString["reqtype"].ToString());
                                                string updatedBy = strProfile.Equals("true") && Session["userid"] !=null ? Session["userid"].ToString() : string.Empty;
                                                objprofileBAL.UpdateAccountDetail(encrypt_password, secquestion, secanswer, userid, email, updatedBy);
                                                LBLMessage1.Text = "Your New Pasword is Updated.";
                                                //session Fixation
                                                string guid = Guid.NewGuid().ToString();
                                                Session["AuthToken"] = guid;
                                                // now create a new cookie with this guid value
                                                Response.Cookies.Add(new HttpCookie("AuthToken", guid));
                                                ScriptManager.RegisterStartupScript(this, this.GetType(), "scriptid", "window.parent.location.href='" + ViewState["redirectpg"].ToString() + "';", true);  
                                            }
                                            else
                                            {
                                                LBLMessage1.Text = "Password not changed. You are not allowed to use this password. Please try different password.";
                                                
                                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Password not changed. You are not allowed to use this password. Please try different password');", true);
                                            }
                                        }

                                    }
                                    else
                                    {
                                        LBLMessage1.Text = "Please select the Security Question.";
                                        
                                    }
                                }
                                else
                                {
                                    LBLMessage1.Text = "Password not changed old password and new password is same. Please change the new Password.";
                                    
                                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Password not changed old password and new password is same. Please change the new Password.');", true);
                                }
                            }
                            else
                            {
                                LBLMessage1.Text = "Re Entered Password Doesn't Match.";
                                
                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Re Entered Password Doesn't Match.');", true);                           
                            }
                        }
                    }
                    else
                    {
                        LBLMessage1.Text = "Please Enter New Password.";
                        
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter New Password.');", true);
                    }

                }
                else
                {
                    LBLMessage1.Text = "Old Password is Wrong...Please Enter Correct Password.";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Old Password is Wrong...Please Enter Correct Password.');", true);
                    //Page.ClientScript.RegisterClientScriptBlock(GetType(), "", "alert('Hello World')", True);
                    

                }
            }
        }
        catch (HttpException ex)
        {
            LBLMessage1.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be problem in Network Connectivity. Please try again." + ex.ToString() + ");", true);
        }
        catch (Exception ex)
        {
            LBLMessage1.Text = "There seems to be an Exception. " + ex.ToString();
            
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be an Exception. " + ex.ToString() + ");", true);
        }
    }

    protected void btnClose_Click(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "scriptid", "window.parent.location.href='LoginPPN_uictn.aspx';", true);  
        }
        catch (HttpException ex)
        {
            LBLMessage1.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LBLMessage1.Text = "There seems to be an Exception. " + ex.ToString();
       }
    }
}