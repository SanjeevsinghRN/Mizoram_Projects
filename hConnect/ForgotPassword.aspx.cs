using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.IO;
using System.Text;

public partial class hConnect_ForgotPassword : System.Web.UI.Page
{
    #region PRIVATE VARIABLE
    string defaultlogo = "../images/logo.png";
    int w0 = 125;
    UserBAL objUserBAL=null;
    logindetails objlogindetails=null;
    HelperBAL objhelper = new HelperBAL();
    #endregion

    #region PUBLIC VARIABLE
    protected bool WordVerification()
    {
        string ImageID = ViewState["ImageID"].ToString();
        if (ImageID.ToLower() == TextWordVerify.Text.ToLower())
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    #endregion

    #region EVENT FUNCTION
    protected void Page_Load(object sender, EventArgs e)
    {
        //BtnCheckID.Attributes.Add("OnClick", "javascript:return ValidateID(TextUserName);");
        TextUserName.Attributes.Add("OnKeyPress", "javascript:return LoginIdValidate(event);");
        BtnSubmit.Attributes.Add("OnClick", "javascript:return FinalValidation();");
        BtnSavePassword.Attributes.Add("OnClick", "javascript:return PasswordValidation();");
        //TextUserName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
        TextWordVerify.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('txtCaptcha');");
        TextAns.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextAns');");
        TextUserName.Attributes.Add("onpaste", "JavaScript:return false;");
        TextAns.Attributes.Add("onpaste", "JavaScript:return false;");
        TextEmail.Attributes.Add("onpaste", "JavaScript:return false;");
        TextWordVerify.Attributes.Add("onpaste", "JavaScript:return false;");
        //TextPassword.Attributes.Add("onpaste", "JavaScript:return false;");
        //TextRePassword.Attributes.Add("onpaste", "JavaScript:return false;");
        try
        {
            if (!IsPostBack)
            {
                FillCapctha();
                form2.Visible = false;
                TR1.Visible = true;
                TR2.Visible = true;
                //TR3.Visible = false;
                TR4.Visible = true;
                TR5.Visible = true;
                //TR6.Visible = true;
                TR7.Visible = true;
                TR8.Visible = true;
                TR9.Visible = true;
                DDLSecQuestion.Items.Clear();
                DDLSecQuestion.Items.AddRange(objhelper.GetSecurityQuestion());
                if (Request.QueryString["logo"] != null)
                {
                    if (Request.QueryString["logo"].ToString().Length > 3)
                    {
                        string logoIm = Request.QueryString["logo"].ToString();
                        string imageloc = Server.MapPath("~/images_hcon") + "/" + logoIm;
                        if (File.Exists(imageloc))
                        {
                            hconlogo.Src = "../images_hcon/" + logoIm;
                        }
                        else
                        {
                            hconlogo.Src = defaultlogo;
                        }
                    }
                    else
                    {
                        hconlogo.Src = defaultlogo;
                    }
                }                
                else
                {
                    hconlogo.Src = defaultlogo;
                }
            }
        }
        catch (HttpException ex)
        {
            LabelPasswordReset.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LabelPasswordReset.Text = "There seems to be an Exception." + ex.ToString();
        }
    }
    private bool FinalValidation()
    {
        string specialCharError = objhelper.SpecialCharacterErrorMsg();
        if (TextUserName.Text.Trim().Length < 3)
        {
            LabelPasswordReset.Text = "Please enter the user id.";
            return false;
        }
        else if (TextUserName.Text.Trim().Length > 0 && objhelper.CheckBlackList(TextUserName.Text.Trim()))
        {
            LabelPasswordReset.Text = specialCharError + " in user id.";
            return false;
        }
        else if (DDLSecQuestion.SelectedIndex ==0)
        {
            LabelPasswordReset.Text = "Please enter the security question.";
            return false;
        }
        else if (TextAns.Text.Trim().Length < 3)
        {
            LabelPasswordReset.Text = "Please enter the security answer.";
            return false;
        }
        else if (TextAns.Text.Trim().Length > 0 && !objhelper.checkSpecialChar(TextAns.Text.Trim()))
        {
            LabelPasswordReset.Text = specialCharError + " in Security Answer.";
            return false;
        }
        else if (TextEmail.Text.Trim().Length < 3)
        {
            LabelPasswordReset.Text = "Please enter the Email id.";
            return false;
        }
        else if (TextEmail.Text.Trim().Length > 0 && !objhelper.IsEmail(TextEmail.Text.Trim()))
        {
            LabelPasswordReset.Text = "Please Enter Valid Email id.";
            return false;
        }
        else if (TextEmail.Text.Trim().Length > 0 && objhelper.CheckBlackList(TextEmail.Text.Trim()))
        {
            LabelPasswordReset.Text = specialCharError + " in Email id.";
            return false;
        }
        else if (!(TextWordVerify.Text.Trim().Length == 6))
        {
            LabelPasswordReset.Text = "Please Enter 6 Digit Captcha Value.";
            return false;
        }
        else if (Session["captcha"].ToString() != TextWordVerify.Text.Trim())
        {
            LabelPasswordReset.Text = "Invalid Captcha Code.";
            return false;
        }
        return true;
    }
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        LabelPasswordReset.Text = "";
        objlogindetails = new logindetails();
        objUserBAL = new UserBAL();
        try
        {
            string userid = TextUserName.Text.Trim();
            //string msg = "";
            if (FinalValidation())
            {
                userid = TextUserName.Text.Trim();
                objlogindetails = objUserBAL.CheckID(userid);
                string userid1 = objlogindetails.USERID;
                string secquestion = DDLSecQuestion.SelectedItem.Text;
                string secanswer = TextAns.Text.Trim().ToLower();
                string EnteredEmail = TextEmail.Text.Trim();
                //if (userid1.Length > 0)
                //{
                    if (objlogindetails.USERID.Equals(userid) && objlogindetails.SECURITYQUESTION.Equals(secquestion) && objlogindetails.SECURITYANSWER.Equals(secanswer) && objlogindetails.EMAIL.Equals(EnteredEmail)) 
                    {
                        TextUserName.Enabled = false;
                        DDLSecQuestion.Enabled = false;
                        TextWordVerify.Enabled = false;
                        TextAns.Enabled = false;
                        TextEmail.Enabled = false;
                        BtnSubmit.Enabled = false;
                        btnRefresh.Enabled = false;
                        LabelPasswordReset.Text = "";
                        
                        form1.Visible = false;
                        form2.Visible = true;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "scriptid", "tblReset.style='display:block';", true);  

                    }
                    else 
                    {
                        LabelPasswordReset.Text = "The Credintials are mismatching. Please provide the correct information.";
                    }

                    //LabelSecQ.Text = objlogindetails.SECURITYQUESTION;
                    ViewState["userid"] = objlogindetails.USERID;
                    ViewState["SecurityAns"] = objlogindetails.SECURITYANSWER.ToLower();
                    //ViewState["dob"] = objlogindetails.DOB;
                    ViewState["Email"] = objlogindetails.EMAIL;
                    //msg = "";
                //}
                //else
                //{
                //    LabelPasswordReset.Text = "The Credintials are mismatching. Please provide the correct information.";
                //}
            }
            //else
            //{
            //    msg = "Please Enter User ID";
            //}
            //LblLoginAvailable.Text = msg;
        }
        catch (HttpException ex)
        {
            LabelPasswordReset.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LabelPasswordReset.Text = "There seems to be an Exception." + ex.ToString();
        }


         
    }

    protected void BtnCheckID_Click(object sender, EventArgs e)
    {
      objlogindetails=new logindetails();
      objUserBAL = new UserBAL();
      try
      {
          string userid = TextUserName.Text.Trim();
          //string msg = "";
          if ((userid.Length >= 3) && (userid.Length <= 50))
          {
              objlogindetails = objUserBAL.CheckID(userid);
              string userid1 = objlogindetails.USERID;
              if (userid1.Length > 0)
              {
                  TR1.Visible = true;
                  TR2.Visible = true;
                 // TR3.Visible = true;
                  TR4.Visible = true;
                  TR5.Visible = true;
                  //TR6.Visible = true;
                  TR7.Visible = true;
                  TR8.Visible = true;
                  TR9.Visible = true;

                  //LabelSecQ.Text = objlogindetails.SECURITYQUESTION;
                  ViewState["userid"] = objlogindetails.USERID;
                  ViewState["SecurityAns"] = objlogindetails.SECURITYANSWER.ToLower();
                  //ViewState["dob"] = objlogindetails.DOB;
                  ViewState["Email"] = objlogindetails.EMAIL;
                  //msg = "";
              }
              //else
              //{
              //    msg = "Invalid User ID";
              //}
          }
          //else
          //{
          //    msg = "Please Enter User ID";
          //}
          //LblLoginAvailable.Text = msg;
      }
      catch (HttpException ex)
      {
          LabelPasswordReset.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
      }
      catch (Exception ex)
      {
          LabelPasswordReset.Text = "There seems to be an Exception." + ex.ToString();
      }
    }

    protected void BtnSavePassword_Click(object sender, EventArgs e)
    {
        objUserBAL = new UserBAL();
        try
        {
            string userid = TextUserName.Text.Trim();
            string Password = Request.Form["hidPassword"];// TextPassword.Text.Trim();
            string RePassword = Request.Form["hidRePassword"];//TextRePassword.Text.Trim();
            LBLMessage_PasswordReset.ForeColor = System.Drawing.Color.Red;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "scriptid", "tblReset.style='display:block';", true);
            if (Password.Length > 7)
            {

                if (Password != "hsprint") // karthi  on 21/05/2014 - hsprint change password only if condition added
                {
                    if (Password.Equals(RePassword))
                    {
                        PasswordPolicy pwdPolicy = new PasswordPolicy();
                        if (!(pwdPolicy.IsValid(Password) == true))
                        {
                            LBLMessage_PasswordReset.Text = "Password policy did not match. Please try combination of one uppercase, one lowercase, one special character(!@#$*-_) and one numeric values. Minimum length is 8 characters.  ";
                            return;
                        }

                        BtnSavePassword.Enabled = false;
                        string EncriptedPassword = objUserBAL.EncryptPassword(Password);
                        //string isactive = "Y";
                        int failedattempt = 0;
						// karthi  on 25/03/2015 -  is active is removed
                        objUserBAL.SavePassword(userid, EncriptedPassword, failedattempt, DDLSecQuestion.SelectedItem.Text, TextAns.Text.Trim(), TextEmail.Text.Trim());
                        
                        MainTable.Visible = false;                        
                        LBLMessage_PasswordReset.Text = "Your Password Has been Reset..<a href='LoginPPN_uictn.aspx'>Login</a>";
                        LBLMessage_PasswordReset.ForeColor = System.Drawing.Color.Green;
                        form1.Visible = false;
                        form2.Visible = false;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "scriptid", "tblReset.style='display:none';", true); 
                    }
                    else
                    {
                        LBLMessage_PasswordReset.Text = "Password Does not Match.";
                    }

                }
                else // karthi  on 21/05/2014 - hsprint change password only else condition added end
                {
                    LBLMessage_PasswordReset.Text = "Password not changed. You are not allowed to use this password. Please try different password";
                }
            }
            else
            {
                LBLMessage_PasswordReset.Text = "Please Re Enter Your New Passsword (Min 8 Character) Please try combination of one uppercase, one lowercase, one special character(!@#$*-_) and one numeric values.";
            }
        }
        catch (HttpException ex)
        {
            LBLMessage_PasswordReset.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LBLMessage_PasswordReset.Text = "There seems to be an Exception." + ex.ToString();
        }
  
    }

    public void AdCreated_Event(Object sender, AdCreatedEventArgs e)
    {
        try
        {
            string ImageID = e.AdProperties["Caption"].ToString();
            ViewState["ImageID"] = ImageID;
        }
        catch (HttpException ex)
        {
            LabelPasswordReset.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LabelPasswordReset.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    #endregion
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        FillCapctha();
    }
    void FillCapctha()
    {
        try
        {
            Random random = new Random();
            string combination = "23456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 6; i++)
                captcha.Append(combination[random.Next(combination.Length)]);
            Session["captcha"] = captcha.ToString();
            imgCaptcha.ImageUrl = "../Payer/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch
        {

            throw;
        }
    }



}
