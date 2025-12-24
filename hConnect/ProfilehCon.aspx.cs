using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
public partial class hConnect_ProfilehCon : System.Web.UI.Page
{
    #region Private Field
   // OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    logindetails objlogindtl = new logindetails();
    LoginProfileBO objprofileBO = new LoginProfileBO();
    ProfileBAL objprofileBAL = new ProfileBAL();
    HelperBAL ObjHealperBAL = new HelperBAL();
    NewUserBAL objNewUserBAL = new NewUserBAL();
    int w0 = 125;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int VideoUploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["VideoUploadFile_MaxSize"]); // Added by karthi 28/04/2014
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    int Uploadinmb = 0;
    int VidUploadinmb = 0;
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    #endregion


    #region Event Methods
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            //else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            //{
            //    Response.Redirect(logoutUrl);
            //}
            else
            {
                ViewState["upload_size"] = UploadFileMaxSize.ToString();
                ViewState["vid_upload_size"] = VideoUploadFileMaxSize.ToString();
                ViewState["upload_filelength"] = upload_filelength.ToString();
                Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
                VidUploadinmb = ((VideoUploadFileMaxSize / 1024) / 1024);

                //TextFirstname.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                //TextSecondName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                //TextAddress.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextAddress');");
                TextCity.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                TextPincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TextMobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TextState.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                //TxtSecAnswer.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TxtSecAnswer');");
                //TextEmail.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextEmail');");
                //TextPhone.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextPhone');");               
                //TextEduCollege.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextEduCollege');");
                //TextHEduCollege.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextHEduCollege');");
                //TextMedicalHistory.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextMedicalHistory');");
                //TextFamilyMedical.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextFamilyMedical');");
                //TextHypertension.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextHypertension');");
                //TextDiabetic.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextDiabetic');");
                //TextAsthama.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextAsthama');");
                //TextCardiac.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextCardiac');");
                //TextAlergies_med.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextAlergies_med');");
                //TextAlergies_env.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextAlergies_env');");
                //TextAlergies_food.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('TextAlergies_food');");
                //Textmed_conditions.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('Textmed_conditions');");
                //Textdosage.Attributes.Add("OnKeyPress", "javascript:return chkSpecialChars('Textdosage');");


                BtnUpload.Attributes.Add("OnClick", "javascript:return ValidateFileExt();");

                if (IsPostBack)
                {
                    //if (!String.IsNullOrEmpty(Request.Form["TxtOldPassword"]))
                    //{
                    //    TxtOldPassword.Attributes.Add("value", Request.Form["TxtOldPassword"].ToString());
                    //}
                }

                if (!IsPostBack)
                {
                    FillProfileDetails();
                    PageControls_Decode();
                }
            }
            
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on BtnUpdatePersonal16/03/2016
            LBLMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private bool FinalValidtionPersonal()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        long result = 0;
        if (TextFirstname.Text.Trim().Length < 3)
        {
            LBLMessage.Text = "Please Enter the First Name.";
            return false;
        }
        if (!objHelperBAL.checkSpecialChar(TextFirstname.Text))
        {
            LBLMessage.Text = specialCharError + " in  First Name.";
            return false;
        }

        if (TextSecondName.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextSecondName.Text))
        {
            LBLMessage.Text = specialCharError + " in Second Name.";
            return false;
        }
        //string chkname = "";
        //FileUpload[] upfileControls = { FileUpload1 };
        //for (int i = 0; i < 1; i++)
        //{
        //    if (upfileControls[i].PostedFile != null)
        //    {
        //        chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
        //        if (chkname != "")
        //        { 
        //            if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
        //            {
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload.');", true);
        //                return false;
        //            }
                    
        //            if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
        //            {
        //                string fileExt = System.IO.Path.GetExtension(upfileControls[i].PostedFile.FileName);
        //                if (objUnZipFile.CheckFileExtension(fileExt) == false)
        //                {
        //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpeg, jpg and gif File Format is Allowed.');", true);
        //                    return false;
        //                }
        //            }
        //            else
        //            {
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);
        //                return false;
        //            }
        //        }
        //    }

        //}
        if (TextAddress.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextAddress.Text))
        {
            LBLMessage.Text = specialCharError + " in Address.";
            return false;
        }
        if (TextCity.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextCity.Text))
        {
            LBLMessage.Text = specialCharError + " in City.";
            return false;
        }
        if (TextPincode.Text.Trim().Length > 0 && TextPincode.Text.Trim().Length < 6)
        {
            LBLMessage.Text = "Please Enter 6 Digit Postal Code in Numbers";
            return false;
        }
        if (TextPincode.Text.Trim().Length == 6 && !Int64.TryParse(TextPincode.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter Valid Postal Code [ in Numbers ].";
            return false;
        }
        if (TextState.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextState.Text))
        {
            LBLMessage.Text = specialCharError + " in State.";
            return false;
        }
        if (txtFromDate.Value.Trim().Length != 10 && txtFromDate.Value.Trim().Length < 1)
        {
            LBLMessage.Text = "Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num).";
            return false;
        }
        if (txtFromDate.Value.Length == 10 && !objHelperBAL.checkDate(txtFromDate.Value.Trim()))
        {
            LBLMessage.Text = "DOB format is wrong.";
            return false;
        }
        if (TextEmail.Text.Trim().Length < 3 )
        {
            LBLMessage.Text = "Please Enter the Email id.";
            return false;
        }
        if (TextEmail.Text.Trim().Length > 0 && !objHelperBAL.IsEmail(TextEmail.Text.Trim()))
        {
            LBLMessage.Text = "Please Enter Valid Email id.";
            return false;
        }
        if (objHelperBAL.CheckBlackList(TextEmail.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Email id.";
            return false;
        }
        if (TextPhone.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextPhone.Text))
        {
            LBLMessage.Text = specialCharError + " in Land line no.";
            return false;
        }
        if (TextMobile.Text.Trim().Length > 0 && TextMobile.Text.Trim().Length < 10)
        {
            LBLMessage.Text = "Please Enter Valid 10 Digit Mobile Number.";
            return false;
        }
        if (TextMobile.Text.Trim().Length == 10 && !Int64.TryParse(TextMobile.Text.Trim(), out result))
        {
            LBLMessage.Text = "Please Enter Valid Member Mobile No [ in Numbers ].";
            return false;
        }
        if (TextEduCollege.Text.Trim().Length > 0 )
        {
            if (DDLEducation.SelectedIndex == 0)
            {
                LBLMessage.Text = "Please Select the Education.";
                return false;
            }
        }
        if (TextEduCollege.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextEduCollege.Text.Trim()))
        {            
            LBLMessage.Text = "Please Enter Valid Education College.";
            return false;
        }
        if (TextHEduCollege.Text.Trim().Length > 0 )
        {
            if (DDLHigherEducation.SelectedIndex == 0)
            {
                LBLMessage.Text = "Please Select the Higher Education.";
                return false;
            }
        }
        if (TextHEduCollege.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextHEduCollege.Text.Trim()))
        {            
            LBLMessage.Text = "Please Enter Valid Higher Education College.";
            return false;
        }
        return true;        
    }

    protected void BtnUpdatePersonal_Click(object sender, EventArgs e)
    {
        try
        {
            LBLMessage.Text = "";
            if (FinalValidtionPersonal())
            {

                objlogindtl.USERNAME = TextFirstname.Text.Trim();
                objlogindtl.LASTNAME = TextSecondName.Text.Trim();
                objlogindtl.ADDRESS = TextAddress.Text.Trim();
                objlogindtl.CITY = TextCity.Text.Trim();
                objlogindtl.PINCODE = TextPincode.Text.Trim();
                objlogindtl.STATE = TextState.Text.Trim();
                if (DDLCountry.SelectedIndex > 0)
                {
                    objlogindtl.COUNTRY = DDLCountry.SelectedItem.Text;
                }
                else
                {
                    objlogindtl.COUNTRY = "";
                }
                objlogindtl.DOB = txtFromDate.Value.Trim();
                objlogindtl.EMAIL = TextEmail.Text.Trim();
                objlogindtl.PHONE = TextPhone.Text.Trim();
                objlogindtl.MOBILE = TextMobile.Text.Trim();
                objlogindtl.USERID = Session["userid"].ToString();
                objprofileBO.USERID = Session["userid"].ToString();
                if (DDLEducation.SelectedIndex > 0)
                {
                    objprofileBO.EDUCATION = DDLEducation.SelectedItem.Text;
                }
                else
                {
                    objprofileBO.EDUCATION = "";
                }
                objprofileBO.EDU_COLLEGE = TextEduCollege.Text.Trim();
                if (DDLHigherEducation.SelectedIndex > 0)
                {
                    objprofileBO.HIGHER_EDUCATION = DDLHigherEducation.SelectedItem.Text;
                }
                else
                {
                    objprofileBO.HIGHER_EDUCATION = "";
                }
                objprofileBO.HIGHEREDU_COLLEGE = TextHEduCollege.Text.Trim();
                if (DDLIndustry.SelectedIndex > 0)
                {
                    objprofileBO.INDUSTRY = DDLIndustry.SelectedItem.Text;
                }
                else
                {
                    objprofileBO.INDUSTRY = "";
                }
                if (DDLProfession.SelectedIndex > 0)
                {
                    objprofileBO.PROFESSION = DDLProfession.SelectedItem.Text;
                }
                else
                {
                    objprofileBO.PROFESSION = "";
                }
                objprofileBAL.UpdateLoginDetail(objlogindtl, objprofileBO);
                LBLMessage.Text = "Your Personel Profile Has been Saved";
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdatePersonal_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdatePersonal_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    private bool FinalValidtionHealth()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        //long result = 0;
        if (TextMedicalHistory.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextMedicalHistory.Text))
        {
            LBLMessage.Text = specialCharError + " in Personal Medical History.";
            return false;
        }
        if (TextFamilyMedical.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextFamilyMedical.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Family Medical History.";
            return false;
        }
        if (TextHypertension.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextHypertension.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Hypertension.";
            return false;
        }
        if (TextDiabetic.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextDiabetic.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Diabetic.";
            return false;
        }
        if (TextAsthama.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextAsthama.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Asthama.";
            return false;
        }
        if (TextCardiac.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextCardiac.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Cardiac.";
            return false;
        }

        if (TextAlergies_med.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextAlergies_med.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Allergies (Medication).";
            return false;
        }
        if (TextAlergies_env.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextAlergies_env.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Allergies (Environment).";
            return false;
        }
        if (TextAlergies_food.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TextAlergies_food.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Allergies (Food).";
            return false;
        }
        if (Textmed_conditions.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Textmed_conditions.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Medical Conditions.";
            return false;
        }
        if (Textdosage.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Textdosage.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Medication/Dosage.";
            return false;
        }

        return true;    
    }
    protected void BtnUpdateHealth_Click(object sender, EventArgs e)
    {
        LBLMessage.Text = "";
        objprofileBO.USERID = Session["userid"].ToString();
        string med_history = "";
        string family_med = "";
        string allergies_med = "";
        string allergies_env = "";
        string allergies_food = "";
        string med_conditions = "";
        string med_dosage = "";
        try
        {
            if (FinalValidtionHealth())
            {
                med_history = TextMedicalHistory.Text.Trim();

                if (med_history.Length > 1000)
                {
                    med_history = med_history.Substring(0, 1000);
                }

                family_med = TextFamilyMedical.Text.Trim();
                if (family_med.Length > 1000)
                {
                    family_med = family_med.Substring(0, 1000);
                }

                objprofileBO.MED_HISTORY = med_history.ToString();
                objprofileBO.FAMILY_MEDICAL = family_med.ToString();
                objprofileBO.HYPERTENSION = TextHypertension.Text.Trim();
                objprofileBO.DIABETIC = TextDiabetic.Text.Trim();
                objprofileBO.ASTHMA = TextAsthama.Text.Trim();
                objprofileBO.CARDIAC = TextCardiac.Text.Trim();

                allergies_med = TextAlergies_med.Text.Trim();
                if (allergies_med.Length > 1000)
                {
                    allergies_med = allergies_med.Substring(0, 1000);
                }
                allergies_env = TextAlergies_env.Text.Trim();
                if (allergies_env.Length > 1000)
                {
                    allergies_env = allergies_env.Substring(0, 1000);
                }
                allergies_food = TextAlergies_food.Text.Trim();
                if (allergies_food.Length > 1000)
                {
                    allergies_food = allergies_food.Substring(0, 1000);
                }
                med_conditions = Textmed_conditions.Text.Trim();
                if (med_conditions.Length > 1000)
                {
                    med_conditions = med_conditions.Substring(0, 1000);
                }
                med_dosage = Textdosage.Text.Trim();
                if (med_dosage.Length > 1000)
                {
                    med_dosage = med_dosage.Substring(0, 1000);
                }
                objprofileBO.ALLERGIES_MED = allergies_med.ToString();
                objprofileBO.ALLERGIES_ENV = allergies_env.ToString();
                objprofileBO.ALLERGIES_FOOD = allergies_food.ToString();
                objprofileBO.MEDICAL_CONDITIONS = med_conditions.ToString();
                objprofileBO.MEDICAL_DOSAGE = med_dosage.ToString();
                // objlogindtl.DOB = txtFromDate.Value.Trim();

                if (DDLBloodGroup.SelectedIndex > 0)
                {
                    objprofileBO.BLOODGROUP = DDLBloodGroup.SelectedItem.Text;
                }
                else
                {
                    objprofileBO.BLOODGROUP = "";
                }
                objprofileBAL.UpdateHealthProfileDetail(objprofileBO);
                LBLMessage.Text = "Your Health Profile Has been Saved";
            }
            
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdateHealth_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdateHealth_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    //protected void BtnUpdateAccount_Click(object sender, EventArgs e)
    //{
    //    LBLMessage.Text = "";
    //    //string userid = LblUserId.Text.Trim();
    //    string userid = Session["userid"].ToString();
    //    string oldpassword = !String.IsNullOrEmpty(Request.Form["TxtOldPassword"]) ? Request.Form["TxtOldPassword"] : string.Empty; //TxtOldPassword.Text.Trim();
    //    string encr_old_pass =ObjHealperBAL.EncryptPassword(oldpassword);
    //    string password="";
    //    string repassword="";
    //    //string selectquery = "Select PASSWORD from logindetails where userid=?";
    //    //OleDbCommand cmd = new OleDbCommand(selectquery, conn);
    //    //cmd.Parameters.AddWithValue("@vuserid", userid);
    //    try
    //    {
    //        string[] StrArr = new string[2];
    //        StrArr = objprofileBAL.GetProfilePassword(userid);
    //        //conn.Open();
    //        //OleDbDataReader dt[0] = cmd.ExecuteReader();
    //        //conn.Close();

    //        if (StrArr[0].Equals("true"))
    //        {
    //            if (StrArr[1].Equals(encr_old_pass))
    //            {
    //                if (TxtPassword.Text.Trim().Length > 0)
    //                {
    //                     password = TxtPassword.Text.Trim();
    //                     repassword = TxtRePassword.Text.Trim();
    //                    if ((password.Length < 5) || (repassword.Length < 5) || (TxtSecAnswer.Text.Trim().Length < 3) ) // modified by karthi 21/05/2014
    //                    {
    //                        LBLMessage.Text = "Please Re Enter Your New Passsword (Min 5 Character) or Enter Secret Answer (Min 3 Character).";
    //                    }
    //                    else
    //                    {
    //                        if (password.Equals(repassword))
    //                        {
    //                            if (!password.Equals(oldpassword))  // karthi  on 21/05/2014 - hsprint change password only if condition added
    //                            {
    //                                if (!DDLSecQuestion.SelectedItem.Text.Equals("Select One")) // karthi  on 07/05/2012
    //                                {
    //                                    if (TxtSecAnswer.Text.Length > 3 && ObjHealperBAL.checkSpecialChar(TxtSecAnswer.Text.Trim()))
    //                                    {
    //                                        if (password != "hsprint")  // karthi  on 21/05/2014 - hsprint change password only if condition added
    //                                        {
    //                                            string encrypt_password = ObjHealperBAL.EncryptPassword(password);
    //                                            string secquestion = DDLSecQuestion.SelectedItem.Text;
    //                                            string secanswer = TxtSecAnswer.Text.Trim();
    //                                            string email = "";
    //                                            objprofileBAL.UpdateAccountDetail(encrypt_password, secquestion, secanswer, userid, email);
    //                                            LBLMessage.Text = "Your Account Has Been Updated.";
    //                                        }
    //                                        else
    //                                        {
    //                                            LBLMessage.Text = "Password not changed. You are not allowed to use this password. Please try different password.";
    //                                        }
    //                                    }
    //                                    else
    //                                    {
    //                                        LBLMessage.Text = "Please enter the valid Security Answer.";
    //                                    }
    //                                }
    //                                else
    //                                {
    //                                    LBLMessage.Text = "Please select the Security Question.";
    //                                }
    //                            }
    //                            else
    //                            {
    //                                LBLMessage.Text = "Password not changed old password and new password is same. Please change the new Password.";
    //                            }
    //                        }
    //                        else
    //                        {
    //                            LBLMessage.Text = "Re Entered Password Doesn't Match.";
    //                        }
    //                    }
    //                }
    //                else
    //                {
    //                    LBLMessage.Text = "Please Enter New Password.";
    //                }

    //            }
    //            else
    //            {
    //                LBLMessage.Text = "Old Password is Wrong...Please Enter Correct Password.";
    //            }
    //        }
    //    }
    //    catch (HttpException ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        LBLMessage.Text = Err_Text;
    //        appErr.Err_Log_Write("BtnUpdateAccount_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
    //    }
    //    catch (Exception ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        LBLMessage.Text = Err_Text;
    //        appErr.Err_Log_Write("BtnUpdateAccount_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
    //    }
    //}

    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        bool isupload = false;
        string Photo_URL = "";
        string userid = Session["userid"].ToString();
        if (FileUpload1.HasFile)
        {
            try
            {
                string chkname = "";
                FileUpload[] upfileControls = { FileUpload1 };
                for (int i = 0; i < 1; i++)
                {
                    if (upfileControls[i].PostedFile != null)
                    {
                        chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
                        if (chkname != "")
                        {
                            if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload.');", true);                                 
                            }

                            if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                            {
                                //string fileExt = System.IO.Path.GetExtension(upfileControls[i].PostedFile.FileName);
                                if (objUnZipFile.CheckFileExtension(upfileControls[i]) == false)
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ".');", true);                                     
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);                                 
                            }
                            isupload = true;
                        }
                    }

                }
                if (isupload)
                {
                    string extension = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                    Photo_URL = userid + extension;
                    string SaveLocation = Server.MapPath("~/UserPhotos\\") + Photo_URL;
                    FileUpload1.PostedFile.SaveAs(SaveLocation);
                    objprofileBAL.UploadImageDetail(Photo_URL, userid);
                    LBLMessage.Text = "Your Image has been Uploaded.";

                    userimage.Src = "../UserPhotos\\" + Photo_URL;
                    string imageloc = Server.MapPath("~/UserPhotos") + "/" + Photo_URL;
                    if (File.Exists(imageloc))
                    {
                        System.Drawing.Image Image1 = System.Drawing.Image.FromFile(imageloc);
                        double h1 = Image1.PhysicalDimension.Height;
                        double w1 = Image1.PhysicalDimension.Width;
                        double ratio = h1 / w1;

                        if (w1 > w0)
                        {
                            w1 = w0;
                            h1 = ratio * w0;
                        }
                        if (h1 > w0)
                        {
                            h1 = w0;
                            w1 = 1 / ratio * w0;
                        }

                        userimage.Width = Convert.ToInt32(w1);
                        userimage.Height = Convert.ToInt32(h1);
                        Image1.Dispose();
                    }
                }              
                
            }
            catch (HttpException ex)
            {
                //Added by Karthick Hiding error log from user on 16/03/2016
                LBLMessage.Text = Err_Text;
                appErr.Err_Log_Write("BtnUpload_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
            catch (Exception ex)
            {
                //Added by Karthick Hiding error log from user on 16/03/2016
                LBLMessage.Text = Err_Text;
                appErr.Err_Log_Write("BtnUpload_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
        }
        else
        {
            LBLMessage.Text = "Please Select One Image File.";
        }
    }
    #endregion

    #region private Methods
    private void FillProfileDetails()
    {
        string userid = Session["userid"].ToString();
        bool IsUser = false;
        DataTable dt = null;
        try
        {
            DDLBloodGroup.Items.AddRange(ObjHealperBAL.GetBloodGroup());
            DDLIndustry.Items.AddRange(ObjHealperBAL.GetIndustry());
            DDLEducation.Items.AddRange(ObjHealperBAL.GetEducationGeneral());
            DDLHigherEducation.Items.AddRange(ObjHealperBAL.GetHigherEducationGeneral());
            DDLCountry.Items.AddRange(ObjHealperBAL.GetCountryName());
            DDLProfession.Items.AddRange(ObjHealperBAL.GetProfession());

            //string isexistQuery = "select userid from LOGINPROFILE where userid=?";
            //OleDbCommand isCmd = new OleDbCommand(isexistQuery, conn);
            //isCmd.Parameters.AddWithValue("@vuserid", userid);
            //conn.Open();
            //OleDbDataReader isOdr = isCmd.ExecuteReader();
            //IsUser = objNewUserBAL.IsUserAvailable(userid);
            //IsUser = objNewUserBAL.IsUserProfileAvailable(userid);
            //if (IsUser)
            //{
            //    objprofileBAL.InsertImageDetail(userid);
            //    //string ProfileQuery = "INSERT INTO LOGINPROFILE(USERID,IMAGE) VALUES(?,?)";
            //    //isCmd = new OleDbCommand(ProfileQuery, conn);
            //    //isCmd.Parameters.AddWithValue("@USERID_VAR", userid);
            //    //isCmd.Parameters.AddWithValue("@IMAGE_VAR", "nophoto.bmp");
            //    //isCmd.ExecuteNonQuery();
            //}
            dt = new DataTable();
            dt = objprofileBAL.GetUserDetail(userid);
            //string SearchQuery = "SELECT L1.*,L2.*,CONVERT(varchar(10),L1.DOB,103) DOB1 from LOGINDETAILS L1,LOGINPROFILE L2 where L1.userid=? AND L1.userid=L2.userid";
            //OleDbCommand cmd = new OleDbCommand(SearchQuery, conn);
            //cmd.Parameters.AddWithValue("@vuserid", userid);

           // OleDbDataReader dt[0] = cmd.ExecuteReader();
            if (dt.Rows.Count>0)
            {
                TextFirstname.Text = dt.Rows[0]["USERNAME"].ToString();
                TextSecondName.Text = dt.Rows[0]["LASTNAME"].ToString();

                userimage.Src = "../UserPhotos\\" + dt.Rows[0]["IMAGE"].ToString();
                string imageloc = Server.MapPath("~/UserPhotos") + "/" + dt.Rows[0]["IMAGE"].ToString();
                if (File.Exists(imageloc))
                {
                    System.Drawing.Image Image1 = System.Drawing.Image.FromFile(imageloc);
                    double h1 = Image1.PhysicalDimension.Height;
                    double w1 = Image1.PhysicalDimension.Width;
                    double ratio = h1 / w1;

                    if (w1 > w0)
                    {
                        w1 = w0;
                        h1 = ratio * w0;
                    }
                    if (h1 > w0)
                    {
                        h1 = w0;
                        w1 = 1 / ratio * w0;
                    }

                    userimage.Width = Convert.ToInt32(w1);
                    userimage.Height = Convert.ToInt32(h1);
                    Image1.Dispose();
                }

                Session["imageurl"] =  dt.Rows[0]["IMAGE"].ToString();
                TextAddress.Text =  dt.Rows[0]["ADDRESS"].ToString();
                TextCity.Text =  dt.Rows[0]["CITY"].ToString();
                TextPincode.Text =  dt.Rows[0]["PINCODE"].ToString();
                TextState.Text =  dt.Rows[0]["STATE"].ToString();
                TextEmail.Text =  dt.Rows[0]["EMAIL"].ToString();
                TextPhone.Text = dt.Rows[0]["PHONE"].ToString();
                TextMobile.Text = dt.Rows[0]["MOBILE"].ToString();
                TextEduCollege.Text = dt.Rows[0]["EDU_COLLEGE"].ToString();
                LBLEducollege.Text = dt.Rows[0]["EDU_COLLEGE"].ToString();
                TextHEduCollege.Text = dt.Rows[0]["HIGHEREDU_COLLEGE"].ToString();
                LBLHEducollege.Text = dt.Rows[0]["HIGHEREDU_COLLEGE"].ToString();
                if (DDLCountry.Items.FindByText(dt.Rows[0]["COUNTRY"].ToString()) != null)
                {
                    DDLCountry.Items.FindByText(dt.Rows[0]["COUNTRY"].ToString()).Selected = true;
                }

                if (DDLEducation.Items.FindByText(dt.Rows[0]["EDUCATION"].ToString()) != null)
                {
                    DDLEducation.Items.FindByText(dt.Rows[0]["EDUCATION"].ToString()).Selected = true;
                    LBLEducation.Text = dt.Rows[0]["EDUCATION"].ToString();
                }

                if (DDLHigherEducation.Items.FindByText(dt.Rows[0]["HIGHER_EDUCATION"].ToString()) != null)
                {
                    DDLHigherEducation.Items.FindByText(dt.Rows[0]["HIGHER_EDUCATION"].ToString()).Selected = true;
                    LBLHigherEducation.Text = dt.Rows[0]["HIGHER_EDUCATION"].ToString();
                }

                if (DDLIndustry.Items.FindByText(dt.Rows[0]["INDUSTRY"].ToString()) != null)
                {
                    DDLIndustry.Items.FindByText(dt.Rows[0]["INDUSTRY"].ToString()).Selected = true;
                    LBLIndustry.Text = dt.Rows[0]["INDUSTRY"].ToString();
                }
                if (DDLProfession.Items.FindByText(dt.Rows[0]["PROFESSION"].ToString()) != null)
                {
                    DDLProfession.Items.FindByText(dt.Rows[0]["PROFESSION"].ToString()).Selected = true;
                    LBLProfession.Text = dt.Rows[0]["PROFESSION"].ToString();
                }

                TextMedicalHistory.Text = dt.Rows[0]["MED_HISTORY"].ToString();
                TextFamilyMedical.Text = dt.Rows[0]["FAMILY_MEDICAL"].ToString();
                TextHypertension.Text = dt.Rows[0]["HYPERTENSION"].ToString();
                TextAsthama.Text = dt.Rows[0]["ASTHMA"].ToString();
                TextCardiac.Text = dt.Rows[0]["CARDIAC"].ToString();
                TextDiabetic.Text = dt.Rows[0]["DIABETIC"].ToString();
                if (DDLBloodGroup.Items.FindByText(dt.Rows[0]["BLOODGROUP"].ToString()) != null)
                {
                    DDLBloodGroup.Items.FindByText(dt.Rows[0]["BLOODGROUP"].ToString()).Selected = true;
                }

                TextAlergies_med.Text = dt.Rows[0]["ALLERGIES_MED"].ToString();
                TextAlergies_env.Text = dt.Rows[0]["ALLERGIES_ENV"].ToString();
                TextAlergies_food.Text = dt.Rows[0]["ALLERGIES_FOOD"].ToString();
                Textmed_conditions.Text = dt.Rows[0]["MEDICAL_CONDITIONS"].ToString();
                Textdosage.Text = dt.Rows[0]["MEDICAL_DOSAGE"].ToString();

                ObjHealperBAL = new HelperBAL();
                //LblUserId.Text = dt.Rows[0]["USERID"].ToString();
                //DDLSecQuestion.Items.AddRange(ObjHealperBAL.GetSecurityQuestion());

                //if (DDLSecQuestion.Items.FindByText(dt.Rows[0]["SECURITYQUESTION"].ToString()) != null)
                //{
                //    DDLSecQuestion.Items.FindByText(dt.Rows[0]["SECURITYQUESTION"].ToString()).Selected = true;
                //}

                //TxtSecAnswer.Text = dt.Rows[0]["SECURITYANSWER"].ToString();

                LBLFirstname.Text = dt.Rows[0]["USERNAME"].ToString();
                LBLSecondname.Text = dt.Rows[0]["LASTNAME"].ToString();
                LBLHsid.Text = userid;
                LBLEmailid.Text = dt.Rows[0]["EMAIL"].ToString();
                LBLEducation.Text = dt.Rows[0]["EDUCATION"].ToString();
                LBLEducollege.Text = dt.Rows[0]["EDU_COLLEGE"].ToString();
                LBLHigherEducation.Text = dt.Rows[0]["HIGHER_EDUCATION"].ToString();
                LBLHEducollege.Text = dt.Rows[0]["HIGHEREDU_COLLEGE"].ToString();
                LBLProfession.Text = dt.Rows[0]["PROFESSION"].ToString();
                LBLIndustry.Text = dt.Rows[0]["INDUSTRY"].ToString();

                txtFromDate.Value = dt.Rows[0]["DOB1"].ToString() != "01/01/1900" ? dt.Rows[0]["DOB1"].ToString() : string.Empty;
            }
        }

        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }
    public Dictionary<string, string> PageControls_Decode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in Page.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                //HtmlInputFile[] fileControls
                if (childc is HtmlTextArea)
                {
                    HtmlTextArea ctrl = (HtmlTextArea)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                if (childc is HtmlInputText)
                {
                    HtmlInputText ctrl = (HtmlInputText)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                //if (childc is Label)
                //{
                //    Label ctrl = (Label)childc;
                //    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                //    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                //}
            }
        }
        return allTextEnteredOnPage;
    }
    #endregion
}
