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
using System.Data.OleDb;
using System.IO;
using System.Globalization;
using System.Threading;
using RN.CLAIM_MODEL;
using AjaxControlToolkit;
using Newtonsoft.Json;
using RN.CLAIM_COMMON;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public partial class CGHS_ClaimSubmit : BasePage
{
    #region PRIVATE FIELDS

    string refno = "";
    ClaimsBAL objClaimBAL = null;
    WebFormMasterBAL objWebFormMasterBAL = null;
    LabelTextMasterBAL objLabelTextMasterBAL = null;
    ClaimBillCustomizationMsaterBAL objClaimBillCustomization = null;
    HelperBAL objHelperBAL = null;
    // Added by Karthi download / upload on  23-04-2014
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-11-2014 - file upload download
    // Added by karthi 28/04/2014
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int VideoUploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["VideoUploadFile_MaxSize"]);
    int Uploadinmb = 0;
    int VidUploadinmb = 0;
    MasterTypeBAL objMasterTypeBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    Common_Model objModel_Common = new Common_Model();
    RN.CLAIM_COMMON.Common objCommon = new RN.CLAIM_COMMON.Common();
    TMS_Preauth_Model objTMS_Member = new TMS_Preauth_Model();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                Session.Remove("UploadTable");
                // DataTable dt = UploadTable;
                //GenerateUploadControls();

            }
            else
            {
                PreserveRemarks();
                GenerateUploadControls();
            }
            //  Page.Form.Attributes.Add("enctype", "multipart/form-data");
            // Added by karthi 28/04/2014
            ViewState["upload_size"] = UploadFileMaxSize.ToString();
            ViewState["vid_upload_size"] = VideoUploadFileMaxSize.ToString();
            ViewState["upload_filelength"] = upload_filelength.ToString();
            // Added by Karthi  on  28-04-2014
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            VidUploadinmb = ((VideoUploadFileMaxSize / 1024) / 1024);
            lblDischarge.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            lblupl_1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            lblupl_2.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            lblupl_3.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            lblvidupl_1.Text = "only in avi, flv, wmv, mp4, mkv, mpg and 3gp files, Size < " + VidUploadinmb + " MB";

            objHelperBAL = new HelperBAL();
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
                    txtFollowUpDate.Attributes.Add("onpaste", "JavaScript:return false;");
                    FODateTB.Attributes.Add("onpaste", "JavaScript:return false;");

                    //TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4 };
                    //DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4 };
                    //HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4 };
                    //DropDownList[] txtPkgCnt = new DropDownList[] { txtPackage_Count, txtPackage1_Count, txtPackage2_Count, txtPackage3_Count, txtPackage4_Count };
                    //TextBox[] PkgSubTotalCntrl = new TextBox[] { lblPackage_SubTotal, lblPackage1_SubTotal, lblPackage2_SubTotal, lblPackage3_SubTotal, lblPackage4_SubTotal };
                    //HtmlInputHidden[] txtHidstayx = new HtmlInputHidden[] { txtHidstay, txtHidstay1, txtHidstay2, txtHidstay3, txtHidstay4 };
                    //HtmlInputHidden[] pkgNoofStayCountControl = new HtmlInputHidden[] { hidPackage_NoofStay_Count, hidPackage1_NoofStay_Count, hidPackage2_NoofStay_Count, hidPackage3_NoofStay_Count, hidPackage4_NoofStay_Count };

                    TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4, TxtPackage5, TxtPackage6, TxtPackage7, TxtPackage8, TxtPackage9 };
                    DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat7, DdlPackageRat8, DdlPackageRat9 };
                    HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4, TxtSelrate5, TxtSelrate6, TxtSelrate7, TxtSelrate8, TxtSelrate9 };
                    DropDownList[] txtPkgCnt = new DropDownList[] { txtPackage_Count, txtPackage1_Count, txtPackage2_Count, txtPackage3_Count, txtPackage4_Count, txtPackage5_Count, txtPackage6_Count, txtPackage7_Count, txtPackage8_Count, txtPackage9_Count };
                    TextBox[] PkgSubTotalCntrl = new TextBox[] { lblPackage_SubTotal, lblPackage1_SubTotal, lblPackage2_SubTotal, lblPackage3_SubTotal, lblPackage4_SubTotal, lblPackage5_SubTotal, lblPackage6_SubTotal, lblPackage7_SubTotal, lblPackage8_SubTotal, lblPackage9_SubTotal };

                    HtmlInputHidden[] txtHidstayx = new HtmlInputHidden[] { txtHidstay, txtHidstay1, txtHidstay2, txtHidstay3, txtHidstay4, txtHidstay5, txtHidstay6, txtHidstay7, txtHidstay8, txtHidstay9 };
                    HtmlInputHidden[] pkgNoofStayCountControl = new HtmlInputHidden[] { hidPackage_NoofStay_Count, hidPackage1_NoofStay_Count, hidPackage2_NoofStay_Count, hidPackage3_NoofStay_Count, hidPackage4_NoofStay_Count, hidPackage5_NoofStay_Count, hidPackage6_NoofStay_Count, hidPackage7_NoofStay_Count, hidPackage8_NoofStay_Count, hidPackage9_NoofStay_Count };

                    for (int i = 0; i < txtPackage.Length; i++)
                    {
                        txtPackage[i].Attributes.Add("onkeyup", "javascript:ValidatePackageAval(" + txtPackage[i].ClientID + ",event);");
                        txtPackage[i].Attributes.Add("onBlur", "javascript:ValidatePackagename(" + txtPackage[i].ClientID + "," + ddlpackgeRate[i].ClientID + "," + txtPkgCnt[i].ClientID + ");");
                        ddlpackgeRate[i].Attributes.Add("onchange", "javascript:GetSelRate(" + ddlpackgeRate[i].ClientID + "," + txtHidRate[i].ClientID + ");");
                        txtPkgCnt[i].Attributes.Add("onchange", "javascript:GetStaycount(" + txtPkgCnt[i].ClientID + "," + txtHidstayx[i].ClientID + ");");
                        txtPackage[i].Attributes.Add("onpaste", "JavaScript:return false;");
                        PkgSubTotalCntrl[i].Attributes.Add("readonly", "true");
                        //txtPkgCnt[i].Items.AddRange(objHelperBAL.GetNoofStay());
                        //txtPkgCnt[i].Attributes.Add("onchange", "javascript:CalculateTrCost();");
                        txtPkgCnt[i].Enabled = false;

                        string[] noofstayhdn = pkgNoofStayCountControl[i].Value.Split('|');
                        txtPkgCnt[i].DataSource = noofstayhdn;
                        txtPkgCnt[i].DataBind();
                        if (txtPkgCnt[i].Items.FindByValue(txtHidstayx[i].Value.ToString()) != null)
                        {
                            txtPkgCnt[i].Items.FindByValue(txtHidstayx[i].Value.ToString()).Selected = true;
                        }
                        ddlpackgeRate[i].DataSource = txtHidRate[i].Value;
                        ddlpackgeRate[i].DataBind();
                        if (ddlpackgeRate[i].Items.FindByValue(txtHidRate[i].Value.ToString()) != null)
                        {
                            ddlpackgeRate[i].Items.FindByValue(txtHidRate[i].Value.ToString()).Selected = true;
                        }

                    }

                    //string TPACodeY = "";
                    //ClaimsRowVisibleMAster(TPACodeY);
                    string redirectURL = "";
                    redirectURL = "~/PPN/Hospital/UI/HospitalClaimInbox.aspx";
                    string entitytype = Convert.ToString(Session["entitytype"]);

                    if (Request.QueryString["refno"] != null)
                    {
                        refno = Request.QueryString["refno"].ToString();
                        ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        if ((DP_refno.Length > 3) && (DP_refno.Length <= 30))
                        {
                            if ((DP_refno.Contains("'")) || (DP_refno.Contains("--")) || (DP_refno.Contains(";")))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Response.Redirect(redirectURL);
                            }
                            else
                            {
                                if (entitytype.Equals("H"))
                                {
                                    HyperLinkRefNo.Text = DP_refno;
                                    HyperLinkRefId.NavigateUrl = QueryStringModule.Encrypt("~/PPN/Hospital/UI/HospitalTPAResponse.aspx?refno=" + DP_refno);
                                    string entitycode = Convert.ToString(Session["entitycode"]);
                                    ViewState["REFNO"] = DP_refno;
                                    FillImplantOption(); //Added by Nithya on 30/6/2015 - stent
                                    FillImplantType();
                                    display();
                                    CalculateTotal();
                                    //ListItem[] dischargetype = objHelperBAL.GetDischargeType();
                                    //foreach (ListItem item in dischargetype)
                                    //{
                                    //    ddlDischargetype.Items.Add(item);
                                    //}
                                    ddlDischargetype.Items.AddRange(objHelperBAL.GetDischargeType());
                                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "ChangeVisibility();", true);
                                }
                                else if (entitytype.Equals("T"))
                                {
                                    HyperLinkRefNo.Text = DP_refno;
                                    a_ppnhome.Visible = false;
                                    HyperLinkRefId.NavigateUrl = QueryStringModule.Encrypt("~/PPN/TPA/UI/TPADetails.aspx?refno=" + DP_refno);
                                    string entitycode = Convert.ToString(Session["entitycode"]);
                                    ViewState["REFNO"] = DP_refno;
                                    display();
                                    CalculateTotal();
                                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "ChangeVisibility();", true);
                                }
                                else
                                {
                                    Session["msg"] = "Invalid Ref No.";
                                    Response.Redirect(redirectURL);
                                }
                            }
                        }
                        else
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Response.Redirect(redirectURL);
                        }

                        freezeButtons(DP_refno); //Added by Nithya on 15/5/2015 - Freeze Buttons
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "ChangeVisibility();", true);
                //    ShowUploadFiles();
                //}
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    private void freezeButtons(string freeze_refno)
    {
        if (freeze_refno.Length > 0)
        {
            string freeze_setting = string.Empty;
            string mastertypeEntitycode = "HSPRINT";
            string mastertypecode = "FZREF";
            objMasterTypeBAL = new MasterTypeBAL();
            DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                freeze_setting = dt.Rows[0]["MASTER_DATA"].ToString(); //"h,eh,dh,3";

                string[] freeze = freeze_setting.Split(',');
                foreach (string s in freeze)
                {
                    if (freeze_refno.StartsWith(s))
                    {
                        BtnSubmit.Visible = false;
                        return;
                    }
                }
            }
        }
    }
    private void fillDoctorDetails()
    {
        try
        {
            string payercode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : string.Empty;
            //Fill Treating Doctor Designation by Nithya on 29/03/2017
            DataTable drDT = objHelperBAL.getMasterTypeDate(payercode, "H", "TDD");
            ddlDocDesign1.DataSource = drDT;
            ddlDocDesign1.DataTextField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
            ddlDocDesign1.DataValueField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
            ddlDocDesign1.DataBind();
            ddlDocDesign1.Items.Insert(0, "Select");

            ddlDocDesign2.DataSource = drDT;
            ddlDocDesign2.DataTextField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
            ddlDocDesign2.DataValueField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
            ddlDocDesign2.DataBind();
            ddlDocDesign2.Items.Insert(0, "Select");


            ddlDocDesign3.DataSource = drDT;
            ddlDocDesign3.DataTextField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
            ddlDocDesign3.DataValueField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
            ddlDocDesign3.DataBind();
            ddlDocDesign3.Items.Insert(0, "Select");
        }
        catch (Exception ex)
        { }
        finally
        {

        }
    }
    private void FillImplantOption()
    {
        objMasterTypeBAL = new MasterTypeBAL();
        DataTable dt = new DataTable();
        string mastertypeEntitycode = "HSPRINT";
        string mastertypecode = "IMPO";
        try
        {
            dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                ddlImplantsOption.DataSource = dt;
                ddlImplantsOption.DataTextField = Convert.ToString(dt.Columns["MASTER_DATA"]);
                ddlImplantsOption.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA_ID"]);
                ddlImplantsOption.DataBind();
                ddlImplantsOption.Items.Insert(0, "Select");
                ddlImplantsOption.Items[0].Value = "0";
            }
            else
            {
                ddlImplantsOption.Items.Insert(0, "Select");
                ddlImplantsOption.Items[0].Value = "0";
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("FillImplantOption ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("FillImplantOption ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
        finally
        {

        }
    }

    private void FillImplantType()
    {
        objMasterTypeBAL = new MasterTypeBAL();
        DataTable dt = new DataTable();
        string mastertypeEntitycode = "HSPRINT";
        string mastertypecode = "IMPT";
        try
        {
            dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                ddlImplantsType.DataSource = dt;
                ddlImplantsType.DataTextField = Convert.ToString(dt.Columns["MASTER_DATA"]);
                ddlImplantsType.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA_ID"]);
                ddlImplantsType.DataBind();
                ddlImplantsType.Items.Insert(0, "Select");
                ddlImplantsType.Items[0].Value = "0";

                ddlImplantsType2.DataSource = dt;
                ddlImplantsType2.DataTextField = Convert.ToString(dt.Columns["MASTER_DATA"]);
                ddlImplantsType2.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA_ID"]);
                ddlImplantsType2.DataBind();
                ddlImplantsType2.Items.Insert(0, "Select");
                ddlImplantsType2.Items[0].Value = "0";

                ddlImplantsType3.DataSource = dt;
                ddlImplantsType3.DataTextField = Convert.ToString(dt.Columns["MASTER_DATA"]);
                ddlImplantsType3.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA_ID"]);
                ddlImplantsType3.DataBind();
                ddlImplantsType3.Items.Insert(0, "Select");
                ddlImplantsType3.Items[0].Value = "0";

                ddlImplantsType4.DataSource = dt;
                ddlImplantsType4.DataTextField = Convert.ToString(dt.Columns["MASTER_DATA"]);
                ddlImplantsType4.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA_ID"]);
                ddlImplantsType4.DataBind();
                ddlImplantsType4.Items.Insert(0, "Select");
                ddlImplantsType4.Items[0].Value = "0";

                ddlImplantsType5.DataSource = dt;
                ddlImplantsType5.DataTextField = Convert.ToString(dt.Columns["MASTER_DATA"]);
                ddlImplantsType5.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA_ID"]);
                ddlImplantsType5.DataBind();
                ddlImplantsType5.Items.Insert(0, "Select");
                ddlImplantsType5.Items[0].Value = "0";
            }
            else
            {
                ddlImplantsType.Items.Insert(0, "Select");
                ddlImplantsType.Items[0].Value = "0";

                ddlImplantsType2.Items.Insert(0, "Select");
                ddlImplantsType2.Items[0].Value = "0";

                ddlImplantsType3.Items.Insert(0, "Select");
                ddlImplantsType3.Items[0].Value = "0";

                ddlImplantsType4.Items.Insert(0, "Select");
                ddlImplantsType4.Items[0].Value = "0";

                ddlImplantsType5.Items.Insert(0, "Select");
                ddlImplantsType5.Items[0].Value = "0";
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("FillImplantType ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
        finally
        {

        }
    }
    protected void TexTpaid_TextChanged(object sender, EventArgs e)
    {
        PreauthDraftBAL objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = null;
        try
        {
            string policyno = TexTpaid.Text.Trim();
            dt = new DataTable();
            dt = objPreauthDraftBAL.LoadMembInfo(policyno);
            hidEnrolmentType.Value = "0";
            lblEnrolmentTypeDesc.Text = "None";
            lblAadhaarSeeding.Text = "No";
            hidAadhaarSeeding.Value = "N";
            if (dt.Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()))
                {
                    hidEnrolmentType.Value = dt.Rows[0]["enrolmentType"].ToString();
                    lblEnrolmentTypeDesc.Text = dt.Rows[0]["EnrolementTypeDescDisp"].ToString();
                }
                lblAadhaarSeeding.Text = dt.Rows[0]["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(dt.Rows[0]["AADHAARSEEDING"]).Trim();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("TexTpaid_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("TexTpaid_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            saveClaimsByDMO();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    protected void BtnSaveNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("~/PPN/Hospital/UI/HospitalClaimInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    /*
    protected void BtnSubmit_click(object sender, EventArgs e)
    {
        bool isEnrolment = false;
        if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
        {
            isEnrolment = true;
            ModalPopupSave.Show();
        }

        if (isEnrolment == false)
            saveClaimsByDMO();
    }*/

    protected void saveClaimsByDMO()
    {
        try
        {

            //TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4 };
            //DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4 };
            //HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4 };
            //HtmlInputHidden[] txtHidAllRate = new HtmlInputHidden[] { TxtHidRebind, TxtHidRebind1, TxtHidRebind2, TxtHidRebind3, TxtHidRebind4 };
            //HtmlInputHidden[] txtHidstayx = new HtmlInputHidden[] { txtHidstay, txtHidstay1, txtHidstay2, txtHidstay3, txtHidstay4 };

            TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4, TxtPackage5, TxtPackage6, TxtPackage7, TxtPackage8, TxtPackage9 };
            DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat7, DdlPackageRat8, DdlPackageRat9 };
            HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4, TxtSelrate5, TxtSelrate6, TxtSelrate7, TxtSelrate8, TxtSelrate9 };
            HtmlInputHidden[] txtHidAllRate = new HtmlInputHidden[] { TxtHidRebind, TxtHidRebind1, TxtHidRebind2, TxtHidRebind3, TxtHidRebind4, TxtHidRebind5, TxtHidRebind6, TxtHidRebind7, TxtHidRebind8, TxtHidRebind9 };
            HtmlInputHidden[] txtHidstayx = new HtmlInputHidden[] { txtHidstay, txtHidstay1, txtHidstay2, txtHidstay3, txtHidstay4, txtHidstay5, txtHidstay6, txtHidstay7, txtHidstay8, txtHidstay9 };

            string selrate = "";
            string avalrates = "";
            char[] ch = new char[] { '|' };
            string[] Allrates = new string[] { };
            for (int pcont = 0; pcont < txtPackage.Length; pcont++)
            {
                ddlpackgeRate[pcont].Items.Clear();
                selrate = txtHidRate[pcont].Value.Trim();
                ddlpackgeRate[pcont].Items.Insert(0, selrate.Trim());
                ddlpackgeRate[pcont].Items[0].Value = selrate.Trim();
            }

            if (FinalValidation())
            {
                //UpdateDataBase();
                refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                objClaimBAL = new ClaimsBAL();
                //DataTable getDT = new DataTable();
                //getDT = objClaimBAL.GetTPADetails(refno);
                //if (getDT.Rows.Count > 0)
                //{
                //    DataRow odrtpa = getDT.Rows[0];
                //    if (odrtpa["CLAIMSTATUS"].ToString().ToUpper() == "UNSUBMITTED")
                //    {
                //        UpdateDataBase();
                //    }
                //    else
                //    {
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed');", true);
                //    }
                //}

                //Added by Nithya on 21-8-2019
                string saveFlag = "no";
                string[] ClaimStatus = new string[5];
                ClaimStatus = objClaimBAL.SelectClaimStatus(Session["getview"].ToString(), refno);
                if (ClaimStatus[0].Length > 2)
                {
                    string claimstatus = ClaimStatus[0].ToString();
                    int totalappamount = Convert.ToInt32(ClaimStatus[1]);
                    string tpacode = ClaimStatus[4].ToString();
                    if (claimstatus == "UNSUBMITTED")
                    {
                        if ((tpacode.Contains("CGHS")) || (tpacode.Contains("ECHS")))
                        {
                            saveFlag = "yes";
                        }
                        //if (totalappamount <= 0)
                        //{
                        //    saveFlag = "no";
                        //}
                        //else if (totalappamount > 0 && (tpacode == "" || tpacode == "NEED MORE INFO"))
                        if (tpacode == "" || tpacode == "NEED MORE INFO")
                        {
                            saveFlag = "no";
                        }
                        else
                        {
                            saveFlag = "yes";
                        }

                        if (saveFlag == "yes")
                        {
                            UpdateDataBase();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('You can not submit claim request as preauth is not processed.');", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed');", true);
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("saveClaimsByDMO ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("saveClaimsByDMO ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    protected void btnCaseWithHeld_Click(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["refno"] != null)
            {
                string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                string path = QueryStringModule.Encrypt("../PPN/TPA/UI/CaseWithHeldHistory.aspx?REFNO=" + DP_refno);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + path + "'); ", true);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("btnCaseWithHeld_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("btnCaseWithHeld_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    protected void lnkCommteAppFile_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lnkCommteAppFile.Text.Trim();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    //protected void optTreatmentType_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        txtSurgeryDate.Value = "";
    //    }
    //    catch (HttpException ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
    //        appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
    //    }
    //    catch (Exception ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
    //        appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
    //    }
    //}
    //Added by Nithya on 25/3/2014 - Implants used
    protected void optImplantsUsed_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            tbl_ImplantsStent.Visible = false;
            tbl_ImplantsOption.Visible = false;

            tr_implants.Visible = false;
            tr_implants1.Visible = false;
            tr_implants2.Visible = false;
            tr_implants3.Visible = false;
            tr_implants4.Visible = false;
            tr_implants5.Visible = false;

            ddlImplantsOption.SelectedIndex = 0;
            ddlImplantsCount.SelectedIndex = 0;

            ddlImplantsType.SelectedIndex = 0;
            ddlImplantsType2.SelectedIndex = 0;
            ddlImplantsType3.SelectedIndex = 0;
            ddlImplantsType4.SelectedIndex = 0;
            ddlImplantsType5.SelectedIndex = 0;

            txtImplantsName.Text = "";
            txtImplantsName2.Text = "";
            txtImplantsName3.Text = "";
            txtImplantsName4.Text = "";
            txtImplantsName5.Text = "";

            txtImplantsBarCodeNo.Text = "";
            txtImplantsBarCodeNo2.Text = "";
            txtImplantsBarCodeNo3.Text = "";
            txtImplantsBarCodeNo4.Text = "";
            txtImplantsBarCodeNo5.Text = "";

            txtImplantsExpiryDate.Text = "";
            txtImplantsExpiryDate2.Text = "";
            txtImplantsExpiryDate3.Text = "";
            txtImplantsExpiryDate4.Text = "";
            txtImplantsExpiryDate5.Text = "";

            if (optImplantsUsed.SelectedValue.ToLower() == "y")
            {
                tbl_ImplantsOption.Visible = true;
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("optImplantsUsed_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("optImplantsUsed_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }
    //Added by Nithya on 30/6/2015 - stent
    protected void ddlImplantsOption_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            tbl_ImplantsStent.Visible = false;

            tr_implants.Visible = false;
            tr_implants1.Visible = false;
            tr_implants2.Visible = false;
            tr_implants3.Visible = false;
            tr_implants4.Visible = false;
            tr_implants5.Visible = false;

            ddlImplantsCount.SelectedIndex = 0;

            ddlImplantsType.SelectedIndex = 0;
            ddlImplantsType2.SelectedIndex = 0;
            ddlImplantsType3.SelectedIndex = 0;
            ddlImplantsType4.SelectedIndex = 0;
            ddlImplantsType5.SelectedIndex = 0;

            txtImplantsName.Text = "";
            txtImplantsName2.Text = "";
            txtImplantsName3.Text = "";
            txtImplantsName4.Text = "";
            txtImplantsName5.Text = "";

            txtImplantsBarCodeNo.Text = "";
            txtImplantsBarCodeNo2.Text = "";
            txtImplantsBarCodeNo3.Text = "";
            txtImplantsBarCodeNo4.Text = "";
            txtImplantsBarCodeNo5.Text = "";

            txtImplantsExpiryDate.Text = "";
            txtImplantsExpiryDate2.Text = "";
            txtImplantsExpiryDate3.Text = "";
            txtImplantsExpiryDate4.Text = "";
            txtImplantsExpiryDate5.Text = "";

            if (ddlImplantsOption.SelectedItem.Text.ToLower() == "stent")
            {
                tbl_ImplantsStent.Visible = true;
                tr_implants.Visible = false;
                tr_implants1.Visible = false;
                tr_implants2.Visible = false;
                tr_implants3.Visible = false;
                tr_implants4.Visible = false;
                tr_implants5.Visible = false;
            }

            if (ddlImplantsOption.SelectedItem.Text.ToLower() == "other implant")
            {
                tbl_ImplantsStent.Visible = false;
                tr_implants.Visible = true;
                tr_implants1.Visible = true;
                tr_implants2.Visible = true;
                tr_implants3.Visible = true;
                tr_implants4.Visible = true;
                tr_implants5.Visible = true;
            }

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("ddlImplantsOption_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("ddlImplantsOption_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    protected void ddlImplantsCount_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            tr_implants.Visible = false;
            tr_implants1.Visible = false;
            tr_implants2.Visible = false;
            tr_implants3.Visible = false;
            tr_implants4.Visible = false;
            tr_implants5.Visible = false;

            ddlImplantsType.SelectedIndex = 0;
            ddlImplantsType2.SelectedIndex = 0;
            ddlImplantsType3.SelectedIndex = 0;
            ddlImplantsType4.SelectedIndex = 0;
            ddlImplantsType5.SelectedIndex = 0;

            txtImplantsName.Text = "";
            txtImplantsName2.Text = "";
            txtImplantsName3.Text = "";
            txtImplantsName4.Text = "";
            txtImplantsName5.Text = "";

            txtImplantsBarCodeNo.Text = "";
            txtImplantsBarCodeNo2.Text = "";
            txtImplantsBarCodeNo3.Text = "";
            txtImplantsBarCodeNo4.Text = "";
            txtImplantsBarCodeNo5.Text = "";

            txtImplantsExpiryDate.Text = "";
            txtImplantsExpiryDate2.Text = "";
            txtImplantsExpiryDate3.Text = "";
            txtImplantsExpiryDate4.Text = "";
            txtImplantsExpiryDate5.Text = "";

            if (ddlImplantsCount.SelectedItem.Text.ToLower() == "1")
            {
                tr_implants.Visible = true;
                tr_implants1.Visible = true;
                tr_implants2.Visible = false;
                tr_implants3.Visible = false;
                tr_implants4.Visible = false;
                tr_implants5.Visible = false;
            }
            else if (ddlImplantsCount.SelectedItem.Text.ToLower() == "2")
            {
                tr_implants.Visible = true;
                tr_implants1.Visible = true;
                tr_implants2.Visible = true;
                tr_implants3.Visible = false;
                tr_implants4.Visible = false;
                tr_implants5.Visible = false;
            }
            else if (ddlImplantsCount.SelectedItem.Text.ToLower() == "3")
            {
                tr_implants.Visible = true;
                tr_implants1.Visible = true;
                tr_implants2.Visible = true;
                tr_implants3.Visible = true;
                tr_implants4.Visible = false;
                tr_implants5.Visible = false;
            }
            else if (ddlImplantsCount.SelectedItem.Text.ToLower() == "4")
            {
                tr_implants.Visible = true;
                tr_implants1.Visible = true;
                tr_implants2.Visible = true;
                tr_implants3.Visible = true;
                tr_implants4.Visible = true;
                tr_implants5.Visible = false;
            }
            else if (ddlImplantsCount.SelectedItem.Text.ToLower() == "5")
            {
                tr_implants.Visible = true;
                tr_implants1.Visible = true;
                tr_implants2.Visible = true;
                tr_implants3.Visible = true;
                tr_implants4.Visible = true;
                tr_implants5.Visible = true;
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("ddlImplantsCount_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("ddlImplantsCount_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }
    #endregion

    #region PRIVATE METHODS
    protected void UpdateDataBase()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        ExtendedClaimsBO objExtclaimBO = null;
        ClaimsBrowserBO objClmBrowserBO = null;
        PatientInfoDetailsBO objPatinfoBO = null;
        TpaClaimInfoBO objTpaClaimBO = null;
        ClaimHistoryTableBO objClaimhistBO = null;
        bool emailsend = false;
        string[] ArrFileNames = new string[20];
        string entitytype = Session["entitytype"].ToString();
        NewEntityBAL entityBAL = new NewEntityBAL();
        try
        {
            objExtclaimBO = new ExtendedClaimsBO();
            objClmBrowserBO = new ClaimsBrowserBO();
            objPatinfoBO = new PatientInfoDetailsBO();
            objTpaClaimBO = new TpaClaimInfoBO();
            objClaimhistBO = new ClaimHistoryTableBO();
            objClaimBAL = new ClaimsBAL();

            refno = refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string userid = Session["userid"].ToString();
            string[] FileNames = new string[20];

            //       string fileset = hidfile1.Value;
            //       char[] ch = new char[] { '|' };
            //       string[] fileArr = fileset.Split(ch);
            //       int cnt = fileArr.Length - 1;

            //       for (int k = 0; k < 5; k++)
            //       {
            //           if (k < cnt)
            //           {
            //               //if (fileArr[k].Contains("&"))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace("&", "_");
            //               //}
            //               //if (fileArr[k].Contains(" "))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace(" ", "_");
            //               //}
            //               //if (fileArr[k].Contains("'"))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace("'", "_");
            //               //}
            //// Modified by Karthi download / upload on  23-04-2014
            //               fileArr[k] = objUnZipFile.ReplaceSpecialCharacters(fileArr[k]);
            //               FileNames[k] = refno + "_1_" + fileArr[k];
            //           }
            //           else
            //           {
            //               FileNames[k] = "";
            //               //break;
            //           }
            //       }

            //       fileset = hidfile2.Value;
            //       fileArr = fileset.Split(ch);
            //       cnt = fileArr.Length - 1;

            //       for (int k = 0; k < 5; k++)
            //       {
            //           if (k < cnt)
            //           {
            //               //if (fileArr[k].Contains("&"))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace("&", "_");
            //               //}
            //               //if (fileArr[k].Contains(" "))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace(" ", "_");
            //               //}
            //               //if (fileArr[k].Contains("'"))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace("'", "_");
            //               //}
            //// Modified by Karthi download / upload on  23-04-2014
            //               fileArr[k] = objUnZipFile.ReplaceSpecialCharacters(fileArr[k]);
            //               FileNames[k + 5] = refno + "_1_" + fileArr[k];
            //           }
            //           else
            //           {
            //               FileNames[k + 5] = "";
            //           }
            //       }

            //       fileset = hidfile3.Value;
            //       fileArr = fileset.Split(ch);
            //       cnt = fileArr.Length - 1;

            //       for (int k = 0; k < 5; k++)
            //       {
            //           if (k < cnt)
            //           {
            //               //if (fileArr[k].Contains("&"))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace("&", "_");
            //               //}
            //               //if (fileArr[k].Contains(" "))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace(" ", "_");
            //               //}
            //               //if (fileArr[k].Contains("'"))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace("'", "_");
            //               //}
            //// Modified by Karthi download / upload on  23-04-2014
            //               fileArr[k] = objUnZipFile.ReplaceSpecialCharacters(fileArr[k]);
            //               FileNames[k + 10] = refno + "_1_" + fileArr[k];
            //           }
            //           else
            //           {
            //               FileNames[k + 10] = "";
            //               //break;
            //           }
            //       }

            //       fileset = hidfile4.Value;
            //       fileArr = fileset.Split(ch);
            //       cnt = fileArr.Length - 1;

            //       for (int k = 0; k < 5; k++)
            //       {
            //           if (k < cnt)
            //           {
            //               //if (fileArr[k].Contains("&"))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace("&", "_");
            //               //}
            //               //if (fileArr[k].Contains(" "))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace(" ", "_");
            //               //}
            //               //if (fileArr[k].Contains("'"))
            //               //{
            //               //    fileArr[k] = fileArr[k].Replace("'", "_");
            //               //}
            //// Modified by Karthi download / upload on  23-04-2014
            //               fileArr[k] = objUnZipFile.ReplaceSpecialCharacters(fileArr[k]);
            //               FileNames[k + 15] = refno + "_1_" + fileArr[k];
            //           }
            //           else
            //           {
            //               FileNames[k + 15] = "";
            //               //break;
            //           }
            //       }
            //       ViewState["FILESET"] = FileNames;

            DateTime dt = DateTime.Now;

            string[] DetailsText = new string[] { Details1.Text, Details2.Text, Details3.Text, Details4.Text, Details5.Text, Details6.Text, Details7.Text, Details8.Text, Details9.Text, Details10.Text, Details11.Text, Details12.Text, Details13.Text, Details14.Text, Details15.Text, Details16.Text, Details17.Text, Details18.Text, Details19.Text, Details20.Text, Details21.Text, Details22.Text, Details23.Text, Details24.Text, Details25.Text, Details26.Text, Details27.Text, Details28.Text, Details29.Text, Details30.Text, Details31.Text, Details32.Text, Details33.Text, Details34.Text, Details35.Text, Details36.Text, Details37.Text, Details38.Text, Details39.Text, Details40.Text, Details41.Text, Details42.Text, Details43.Text, Details44.Text, Details45.Text, Details46.Text, Details47.Text, Details48.Text, Details49.Text, Details50.Text, Details51.Text, Details52.Text, Details53.Text, Details54.Text, Details55.Text, Details56.Text, Details57.Text, Details58.Text, Details60.Text, Details61.Text, Details62.Text, Details63.Text, Details64.Text, Details65.Text, Details66.Text, Details67.Text, Details68.Text, Details69.Text, Details70.Text, Details71.Text, Details72.Text };
            string[] BillAmntText = new string[] { BillAmnt1.Text, BillAmnt2.Text, BillAmnt3.Text, BillAmnt4.Text, BillAmnt5.Text, BillAmnt6.Text, BillAmnt7.Text, BillAmnt8.Text, BillAmnt9.Text, BillAmnt10.Text, BillAmnt11.Text, BillAmnt12.Text, BillAmnt13.Text, BillAmnt14.Text, BillAmnt15.Text, BillAmnt16.Text, BillAmnt17.Text, BillAmnt18.Text, BillAmnt19.Text, BillAmnt20.Text, BillAmnt21.Text, BillAmnt22.Text, BillAmnt23.Text, BillAmnt24.Text, BillAmnt25.Text, BillAmnt26.Text, BillAmnt27.Text, BillAmnt28.Text, BillAmnt29.Text, BillAmnt30.Text, BillAmnt31.Text, BillAmnt32.Text, BillAmnt33.Text, BillAmnt34.Text, BillAmnt35.Text, BillAmnt36.Text, BillAmnt37.Text, BillAmnt38.Text, BillAmnt39.Text, BillAmnt40.Text, BillAmnt41.Text, BillAmnt42.Text, BillAmnt43.Text, BillAmnt44.Text, BillAmnt45.Text, BillAmnt46.Text, BillAmnt47.Text, BillAmnt48.Text, BillAmnt49.Text, BillAmnt50.Text, BillAmnt51.Text, BillAmnt52.Text, BillAmnt53.Text, BillAmnt54.Text, BillAmnt55.Text, BillAmnt56.Text, BillAmnt57.Text, BillAmnt58.Text, BillAmnt60.Text, BillAmnt61.Text, BillAmnt62.Text, BillAmnt63.Text, BillAmnt64.Text, BillAmnt65.Text, BillAmnt66.Text, BillAmnt67.Text, BillAmnt68.Text, BillAmnt69.Text, BillAmnt70.Text, BillAmnt71.Text, BillAmnt72.Text };
            string[] iSPackageText = new string[] { Rbl1.SelectedItem.Text, Rbl2.SelectedItem.Text, Rbl3.SelectedItem.Text, Rbl4.SelectedItem.Text, Rbl5.SelectedItem.Text, Rbl6.SelectedItem.Text, Rbl7.SelectedItem.Text, Rbl8.SelectedItem.Text, Rbl9.SelectedItem.Text, Rbl10.SelectedItem.Text, Rbl11.SelectedItem.Text, Rbl12.SelectedItem.Text, Rbl13.SelectedItem.Text, Rbl14.SelectedItem.Text, Rbl15.SelectedItem.Text, Rbl16.SelectedItem.Text, Rbl17.SelectedItem.Text, Rbl18.SelectedItem.Text, Rbl19.SelectedItem.Text, Rbl20.SelectedItem.Text, Rbl21.SelectedItem.Text, Rbl22.SelectedItem.Text, Rbl23.SelectedItem.Text, Rbl24.SelectedItem.Text, Rbl25.SelectedItem.Text, Rbl26.SelectedItem.Text, Rbl27.SelectedItem.Text, Rbl28.SelectedItem.Text, Rbl29.SelectedItem.Text, Rbl30.SelectedItem.Text, Rbl31.SelectedItem.Text, Rbl32.SelectedItem.Text, Rbl33.SelectedItem.Text, Rbl34.SelectedItem.Text, Rbl35.SelectedItem.Text, Rbl36.SelectedItem.Text, Rbl37.SelectedItem.Text, Rbl38.SelectedItem.Text, Rbl39.SelectedItem.Text, Rbl40.SelectedItem.Text, Rbl41.SelectedItem.Text, Rbl42.SelectedItem.Text, Rbl43.SelectedItem.Text, Rbl44.SelectedItem.Text, Rbl45.SelectedItem.Text, Rbl46.SelectedItem.Text, Rbl47.SelectedItem.Text, Rbl48.SelectedItem.Text, Rbl49.SelectedItem.Text, Rbl50.SelectedItem.Text, Rbl51.SelectedItem.Text, Rbl52.SelectedItem.Text, Rbl53.SelectedItem.Text, Rbl54.SelectedItem.Text, Rbl55.SelectedItem.Text, Rbl56.SelectedItem.Text, Rbl57.SelectedItem.Text, Rbl58.SelectedItem.Text, Rbl60.SelectedItem.Text, Rbl61.SelectedItem.Text, Rbl62.SelectedItem.Text, Rbl63.SelectedItem.Text, Rbl64.SelectedItem.Text, Rbl65.SelectedItem.Text, Rbl66.SelectedItem.Text, Rbl67.SelectedItem.Text, Rbl68.SelectedItem.Text, Rbl69.SelectedItem.Text, Rbl70.SelectedItem.Text, Rbl71.SelectedItem.Text, Rbl72.SelectedItem.Text };


            objExtclaimBO.REFNO = refno;
            objExtclaimBO.HID = "1";


            string finaldiag = "", PkgDesc = "", PRRemarks = "";
            finaldiag = TextFinalDiag.Text.Trim();
            if (finaldiag.Length > 2000)
            {
                finaldiag = finaldiag.Substring(0, 2000);
            }

            PRRemarks = TextBox166.Text.Trim();
            if (PRRemarks.Length > 2000)
            {
                PRRemarks = PRRemarks.Substring(0, 2000);
            }
            objExtclaimBO.FINALDIAG = finaldiag;


            PkgDesc = TxtPackage.Text.Trim();
            //if (PkgDesc.Length > 300)
            //{
            //    PkgDesc = PkgDesc.Substring(0, 300);
            //}
            objExtclaimBO.PKGNAME_CODE = PkgDesc;
            objExtclaimBO.PROVIDER_REMRKS = PRRemarks;

            string additional1 = "", additional2 = "", additional3 = "", additional4 = "", additional5 = "";
            additional1 = TextBox158.Text.Trim();
            if (additional1.Length > 300)
            {
                additional1 = additional1.Substring(0, 300);
            }

            additional2 = TextBox159.Text.Trim();
            if (additional2.Length > 300)
            {
                additional2 = additional2.Substring(0, 300);
            }

            additional3 = TextBox160.Text.Trim();
            if (additional3.Length > 300)
            {
                additional3 = additional3.Substring(0, 300);
            }
            additional4 = TextBox161.Text.Trim();
            if (additional4.Length > 300)
            {
                additional4 = additional4.Substring(0, 300);
            }
            additional5 = TextBox162.Text.Trim();
            if (additional5.Length > 300)
            {
                additional5 = additional5.Substring(0, 300);
            }
            objExtclaimBO.ADDITIONAL1_DESC = additional1;
            objExtclaimBO.ADDITIONAL2_DESC = additional2;
            objExtclaimBO.ADDITIONAL3_DESC = additional3;
            objExtclaimBO.ADDITIONAL4_DESC = additional4;
            objExtclaimBO.ADDITIONAL5_DESC = additional5;

            objExtclaimBO.TOTALPKG = TextBox164.Text.Trim();
            objExtclaimBO.BILLTOT = TextBox163.Text.Trim();



            FileUpload[] FileControlsArr = { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15, FileVideo1, FileVideo2, FileVideo3, FileVideo4, FileVideo5 };
            //string[] fnArr = new string[20];
            //int hid = Convert.ToInt32(ViewState["historyid"]) + 1;
            //    //ViewState["historyid"]
            //    for (int i = 0; i < 15; i++)
            //    {
            //        fnArr[i] = "";
            //    }
            string filename = "";
            string fileprefix = "";
            String SaveLocation = "";
            string SaveLocationDir = fBAL.getUploadPath("CLAIMS");
            for (int i = 0; i < 20; i++)
            {
                fileprefix = "";
                filename = "";
                if ((FileControlsArr[i].PostedFile != null) && (FileControlsArr[i].PostedFile.ContentLength > 0))
                {
                    //if ((FileControlsArr[i].PostedFile.ContentLength > 0) && (FileControlsArr[i].PostedFile.ContentLength < UploadFileMaxSize))
                    //{
                    if (i >= 0 && i < 5)
                    {
                        fileprefix = "UDS_";
                    }
                    else if (i >= 5 && i < 10)
                    {
                        fileprefix = "UIR_";
                    }
                    else if (i >= 10 && i < 15)
                    {
                        fileprefix = "UBP_";
                    }
                    else
                    {
                        fileprefix = "UVF_";
                    }

                    filename = System.IO.Path.GetFileName(FileControlsArr[i].PostedFile.FileName);
                    filename = objUnZipFile.ReplaceSpecialCharacters(filename);
                    FileControlsArr[i].PostedFile.SaveAs(SaveLocationDir + refno + "_1_" + fileprefix + filename);
                    FileNames[i] = refno + "_1_" + fileprefix + filename;
                    //}   
                }
                else
                {
                    FileNames[i] = "";
                }
            }
            objClmBrowserBO.FILE1 = FileNames[0];
            objClmBrowserBO.FILE2 = FileNames[1];
            objClmBrowserBO.FILE3 = FileNames[2];
            objClmBrowserBO.FILE4 = FileNames[3];
            objClmBrowserBO.FILE5 = FileNames[4];
            objClmBrowserBO.FILE6 = FileNames[5];
            objClmBrowserBO.FILE7 = FileNames[6];
            objClmBrowserBO.FILE8 = FileNames[7];
            objClmBrowserBO.FILE9 = FileNames[8];
            objClmBrowserBO.FILE10 = FileNames[9];
            objClmBrowserBO.FILE11 = FileNames[10];
            objClmBrowserBO.FILE12 = FileNames[11];
            objClmBrowserBO.FILE13 = FileNames[12];
            objClmBrowserBO.FILE14 = FileNames[13];
            objClmBrowserBO.FILE15 = FileNames[14];

            objClmBrowserBO.FILE21 = FileNames[15];
            objClmBrowserBO.FILE22 = FileNames[16];
            objClmBrowserBO.FILE23 = FileNames[17];
            objClmBrowserBO.FILE24 = FileNames[18];
            objClmBrowserBO.FILE25 = FileNames[19];

            objClmBrowserBO.REMARKS1 = TxtRem1.Text.Trim();
            objClmBrowserBO.REMARKS2 = TxtRem2.Text.Trim();
            objClmBrowserBO.REMARKS3 = TxtRem3.Text.Trim();
            objClmBrowserBO.REMARKS4 = TxtRem4.Text.Trim();
            objClmBrowserBO.REMARKS5 = TxtRem5.Text.Trim();
            objClmBrowserBO.REMARKS6 = TxtRem6.Text.Trim();
            objClmBrowserBO.REMARKS7 = TxtRem7.Text.Trim();
            objClmBrowserBO.REMARKS8 = TxtRem8.Text.Trim();
            objClmBrowserBO.REMARKS9 = TxtRem9.Text.Trim();
            objClmBrowserBO.REMARKS10 = TxtRem10.Text.Trim();
            objClmBrowserBO.REMARKS11 = TxtRem11.Text.Trim();
            objClmBrowserBO.REMARKS12 = TxtRem12.Text.Trim();
            objClmBrowserBO.REMARKS13 = TxtRem13.Text.Trim();
            objClmBrowserBO.REMARKS14 = TxtRem14.Text.Trim();
            objClmBrowserBO.REMARKS15 = TxtRem15.Text.Trim();

            objClmBrowserBO.REMARKS21 = TxtRem16.Text.Trim();
            objClmBrowserBO.REMARKS22 = TxtRem17.Text.Trim();
            objClmBrowserBO.REMARKS23 = TxtRem18.Text.Trim();
            objClmBrowserBO.REMARKS24 = TxtRem19.Text.Trim();
            objClmBrowserBO.REMARKS25 = TxtRem20.Text.Trim();

            string ipop = TextIpop.Text.Trim();

            objPatinfoBO.PR_NAME = TextPname.Text;
            objPatinfoBO.PR_TPAID = TexTpaid.Text;
            objPatinfoBO.EMPLOYEENAME = TextPholder.Text;
            objPatinfoBO.PR_POLNO = TextPolicyno.Text;
            objPatinfoBO.PR_CORP = TextCorp.Text;
            objPatinfoBO.PR_CORPID = TextEmployeeId.Text;
            objPatinfoBO.ENROLMENTTYPE = Convert.ToInt32(hidEnrolmentType.Value); //Added by Nithya on 28/11/2014 - entrolmentType 
            objPatinfoBO.AADHAARSEEDING = String.IsNullOrEmpty(hidAadhaarSeeding.Value.ToString().Trim()) ? "N" : hidAadhaarSeeding.Value.ToString().Trim();
            objPatinfoBO.TPACODE = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : string.Empty;
            objTpaClaimBO.CLAIMSUBMITBY = Session["userid"].ToString();
            objTpaClaimBO.PH_NAME = TextPholder.Text;
            objTpaClaimBO.UHID = TextEmployeeId.Text;
            objTpaClaimBO.PH_DATE = lbladmittime.Text;
            objTpaClaimBO.PATIENTSTATUS = TextPstatus.Text;

            string claimnotes = TextBox166.Text.Trim();
            if (claimnotes.Length > 2000)
            {
                claimnotes = claimnotes.Substring(0, 2000);
            }
            objTpaClaimBO.NOTES = claimnotes;

            string fodate = FODateTB.Text.Trim();
            if (!((fodate.Contains("/")) && fodate.Length == 10))
            {
                fodate = "";
            }

            objTpaClaimBO.FO_DATE = fodate;

            string dischargedate = txtToDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            objTpaClaimBO.DISCHARGEDATE = dischargedate;
            objTpaClaimBO.FOLLOWUPDATE = txtFollowUpDate.Value.Trim();

            objClaimhistBO.TREATDOCTOR1 = TxtDocName1.Text.Trim();
            objClaimhistBO.TREATDOCTOR_DESIGN1 = ddlDocDesign1.SelectedItem.Text.Trim();
            objClaimhistBO.DOCREGNO1 = txtregno1.Value.Trim();
            objClaimhistBO.DOCPHNNO1 = txtdphone1.Value.Trim();
            objClaimhistBO.TREATDOCTOR2 = TxtDocName2.Text.Trim();
            objClaimhistBO.TREATDOCTOR_DESIGN2 = ddlDocDesign2.SelectedItem.Text.Trim();
            objClaimhistBO.DOCREGNO2 = txtregno2.Value.Trim();
            objClaimhistBO.DOCPHNNO2 = txtdphone2.Value.Trim();
            objClaimhistBO.TREATDOCTOR3 = TxtDocName3.Text.Trim();
            objClaimhistBO.TREATDOCTOR_DESIGN3 = ddlDocDesign3.SelectedItem.Text.Trim();
            objClaimhistBO.DOCREGNO3 = txtregno3.Value.Trim();
            objClaimhistBO.DOCPHNNO3 = txtdphone3.Value.Trim();
            objClaimhistBO.HIGHENDDRUG = optHighendDrug.SelectedValue.ToString();
            objClaimhistBO.INVESTIGATION = OptInvestigation.SelectedValue.ToString();

            //Added by Nithya on 16/06/2016 - Surgery Date
            objTpaClaimBO.TREATMENT_TYPE = optTreatmentType.SelectedItem.Text;
            if (optTreatmentType.SelectedValue.ToLower() == "s")
            {
                DateTime Sdate;
                if (txtSurgeryDate.Value.Length > 0)
                {
                    string dformat = "dd/MM/yyyy h:m tt";
                    string ddDate = txtSurgeryDate.Value.Trim() + " " + ddlSurgeryHour.SelectedValue + ":" + TxtSurgeryMin.Text.Trim() + " " + ddlSurgeryAmPm.SelectedItem.Text;
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                    {
                    }
                    objTpaClaimBO.SURGERYDATE = Sdate.ToString();
                }
                else
                {
                    objTpaClaimBO.SURGERYDATE = string.Empty;
                }
            }
            else
            {
                objTpaClaimBO.SURGERYDATE = string.Empty;
            }

            string patientpaidamnt = TextPatientPaid.Text.Trim();
            if (patientpaidamnt.Length < 1)
            {
                patientpaidamnt = "0";
            }

            if (IsDouble(patientpaidamnt))
            {
                objTpaClaimBO.PR_PAIDAMOUNT = Convert.ToDouble(patientpaidamnt);
            }
            else
            {
                objTpaClaimBO.PR_PAIDAMOUNT = 0;
            }

            string princ_diag = TextPrincipalDiag.Text.Trim();
            if (princ_diag.Length > 2000)
            {
                princ_diag = princ_diag.Substring(0, 2000);
            }

            objTpaClaimBO.PR_DIAGNOSIS = princ_diag;
            string other_diag = TextDiffDiag.Text.Trim();
            if (other_diag.Length > 2000)
            {
                other_diag = other_diag.Substring(0, 2000);
            }

            objTpaClaimBO.OTHER_DIAGNOSIS = other_diag;

            string proc_codedesc = TextProcedureDesc.Text.Trim();
            if (proc_codedesc.Length > 1000)
            {
                proc_codedesc = proc_codedesc.Substring(0, 1000);
            }

            objTpaClaimBO.PROCEDURECODE = TextProcedurecode.Text;
            objTpaClaimBO.PROCEDUREDESC = proc_codedesc;


            objExtclaimBO.PACKAGE_RATE1 = DdlPackageRate.SelectedItem.Text.Trim();
            objExtclaimBO.PACKAGE_PROC2 = TxtPackage1.Text.Trim();
            objExtclaimBO.PACKAGE_RATE2 = DdlPackageRat1.SelectedItem.Text.Trim();
            objExtclaimBO.PACKAGE_PROC3 = TxtPackage2.Text.Trim();
            objExtclaimBO.PACKAGE_RATE3 = DdlPackageRat2.SelectedItem.Text.Trim();
            objExtclaimBO.PACKAGE_PROC4 = TxtPackage3.Text.Trim();
            objExtclaimBO.PACKAGE_RATE4 = DdlPackageRat3.SelectedItem.Text.Trim();
            objExtclaimBO.PACKAGE_PROC5 = TxtPackage4.Text.Trim();
            objExtclaimBO.PACKAGE_RATE5 = DdlPackageRat4.SelectedItem.Text.Trim();

            objExtclaimBO.PACKAGE_PROC6 = TxtPackage5.Text.Trim();
            objExtclaimBO.PACKAGE_RATE6 = DdlPackageRat5.SelectedItem.Text.Trim();
            objExtclaimBO.PACKAGE_PROC7 = TxtPackage6.Text.Trim();
            objExtclaimBO.PACKAGE_RATE7 = DdlPackageRat6.SelectedItem.Text.Trim();
            objExtclaimBO.PACKAGE_PROC8 = TxtPackage7.Text.Trim();
            objExtclaimBO.PACKAGE_RATE8 = DdlPackageRat7.SelectedItem.Text.Trim();
            objExtclaimBO.PACKAGE_PROC9 = TxtPackage8.Text.Trim();
            objExtclaimBO.PACKAGE_RATE9 = DdlPackageRat8.SelectedItem.Text.Trim();
            objExtclaimBO.PACKAGE_PROC10 = TxtPackage9.Text.Trim();
            objExtclaimBO.PACKAGE_RATE10 = DdlPackageRat9.SelectedItem.Text.Trim();

            //objExtclaimBO.PACKAGE_PRO_NOOFSTAY = txtPackage_Count.SelectedIndex > 0 ? txtPackage_Count.SelectedItem.Value.Trim() : string.Empty; 
            objExtclaimBO.PACKAGE_PRO_NOOFSTAY = txtHidstay.Value.Trim();
            objExtclaimBO.PACKAGE_PRO_SUB_TOTAL = lblPackage_SubTotal.Text.Trim();
            objExtclaimBO.PACKAGE_PRO_NOOFSTAY_FLAG = hidPackage_NoofStay.Value.Trim();
            objExtclaimBO.PACKAGE_PRO_NOOFSTAY_COUNT = hidPackage_NoofStay_Count.Value.Trim();


            //objExtclaimBO.PACKAGE_PROC2_NOOFSTAY = txtPackage1_Count.SelectedIndex > 0 ? txtPackage1_Count.SelectedItem.Value.Trim() : string.Empty;

            objExtclaimBO.PACKAGE_PROC2_NOOFSTAY = txtHidstay1.Value.Trim();
            objExtclaimBO.PACKAGE_PROC2_SUB_TOTAL = lblPackage1_SubTotal.Text.Trim();
            objExtclaimBO.PACKAGE_PROC2_NOOFSTAY_FLAG = hidPackage1_NoofStay.Value.Trim();
            objExtclaimBO.PACKAGE_PROC2_NOOFSTAY_COUNT = hidPackage1_NoofStay_Count.Value.Trim();

            //objExtclaimBO.PACKAGE_PROC3_NOOFSTAY = txtPackage2_Count.SelectedIndex > 0 ? txtPackage2_Count.SelectedItem.Value.Trim() : string.Empty;
            objExtclaimBO.PACKAGE_PROC3_NOOFSTAY = txtHidstay2.Value.Trim();
            objExtclaimBO.PACKAGE_PROC3_SUB_TOTAL = lblPackage2_SubTotal.Text.Trim();
            objExtclaimBO.PACKAGE_PROC3_NOOFSTAY_FLAG = hidPackage2_NoofStay.Value.Trim();
            objExtclaimBO.PACKAGE_PROC3_NOOFSTAY_COUNT = hidPackage2_NoofStay_Count.Value.Trim();

            //objExtclaimBO.PACKAGE_PROC4_NOOFSTAY = txtPackage3_Count.SelectedIndex > 0 ? txtPackage3_Count.SelectedItem.Value.Trim() : string.Empty;
            objExtclaimBO.PACKAGE_PROC4_NOOFSTAY = txtHidstay3.Value.Trim();
            objExtclaimBO.PACKAGE_PROC4_SUB_TOTAL = lblPackage3_SubTotal.Text.Trim();
            objExtclaimBO.PACKAGE_PROC4_NOOFSTAY_FLAG = hidPackage3_NoofStay.Value.Trim();
            objExtclaimBO.PACKAGE_PROC4_NOOFSTAY_COUNT = hidPackage3_NoofStay_Count.Value.Trim();

            //objExtclaimBO.PACKAGE_PROC5_NOOFSTAY = txtPackage4_Count.SelectedIndex > 0 ? txtPackage4_Count.SelectedItem.Value.Trim() : string.Empty;
            objExtclaimBO.PACKAGE_PROC5_NOOFSTAY = txtHidstay4.Value.Trim();
            objExtclaimBO.PACKAGE_PROC5_SUB_TOTAL = lblPackage4_SubTotal.Text.Trim();
            objExtclaimBO.PACKAGE_PROC5_NOOFSTAY_FLAG = hidPackage4_NoofStay.Value.Trim();
            objExtclaimBO.PACKAGE_PROC5_NOOFSTAY_COUNT = hidPackage4_NoofStay_Count.Value.Trim();

            objExtclaimBO.PACKAGE_PROC6_NOOFSTAY = txtHidstay5.Value.Trim();
            objExtclaimBO.PACKAGE_PROC6_SUB_TOTAL = lblPackage5_SubTotal.Text.Trim();
            objExtclaimBO.PACKAGE_PROC6_NOOFSTAY_FLAG = hidPackage5_NoofStay.Value.Trim();
            objExtclaimBO.PACKAGE_PROC6_NOOFSTAY_COUNT = hidPackage5_NoofStay_Count.Value.Trim();

            objExtclaimBO.PACKAGE_PROC7_NOOFSTAY = txtHidstay6.Value.Trim();
            objExtclaimBO.PACKAGE_PROC7_SUB_TOTAL = lblPackage6_SubTotal.Text.Trim();
            objExtclaimBO.PACKAGE_PROC7_NOOFSTAY_FLAG = hidPackage6_NoofStay.Value.Trim();
            objExtclaimBO.PACKAGE_PROC7_NOOFSTAY_COUNT = hidPackage6_NoofStay_Count.Value.Trim();

            objExtclaimBO.PACKAGE_PROC8_NOOFSTAY = txtHidstay7.Value.Trim();
            objExtclaimBO.PACKAGE_PROC8_SUB_TOTAL = lblPackage7_SubTotal.Text.Trim();
            objExtclaimBO.PACKAGE_PROC8_NOOFSTAY_FLAG = hidPackage7_NoofStay.Value.Trim();
            objExtclaimBO.PACKAGE_PROC8_NOOFSTAY_COUNT = hidPackage7_NoofStay_Count.Value.Trim();

            objExtclaimBO.PACKAGE_PROC9_NOOFSTAY = txtHidstay8.Value.Trim();
            objExtclaimBO.PACKAGE_PROC9_SUB_TOTAL = lblPackage8_SubTotal.Text.Trim();
            objExtclaimBO.PACKAGE_PROC9_NOOFSTAY_FLAG = hidPackage8_NoofStay.Value.Trim();
            objExtclaimBO.PACKAGE_PROC9_NOOFSTAY_COUNT = hidPackage8_NoofStay_Count.Value.Trim();

            objExtclaimBO.PACKAGE_PROC10_NOOFSTAY = txtHidstay9.Value.Trim();
            objExtclaimBO.PACKAGE_PROC10_SUB_TOTAL = lblPackage9_SubTotal.Text.Trim();
            objExtclaimBO.PACKAGE_PROC10_NOOFSTAY_FLAG = hidPackage9_NoofStay.Value.Trim();
            objExtclaimBO.PACKAGE_PROC10_NOOFSTAY_COUNT = hidPackage9_NoofStay_Count.Value.Trim();


            objClaimhistBO.REFNO = refno.ToString();
            objClaimhistBO.HOSPCLAIMREQ = "SUBMITTED";
            objClaimhistBO.CLAIMSUBTIME = dt.ToString(); ;
            objClaimhistBO.CLAIMSTATUS = "SUBMITTED";
            objClaimhistBO.PH_NAME = TextPholder.Text;
            objClaimhistBO.UHID = TextEmployeeId.Text;
            objClaimhistBO.PH_DATE = lbladmittime.Text;
            objClaimhistBO.PATIENTSTATUS = lblpreauth.Text;
            objClaimhistBO.NOTES = claimnotes;

            if (fodate.Length == 10)
            {
                CultureInfo culture = new CultureInfo("ru-RU");
                DateTime fdate = Convert.ToDateTime(fodate, culture);

                objClaimhistBO.FO_DATE = fdate.ToString();
            }
            else
            {
                objClaimhistBO.FO_DATE = null;
            }
            objClaimhistBO.DISCHARGEDATE = dischargedate;
            objClaimhistBO.FOLLOWUPDATE = txtFollowUpDate.Value.Trim();

            if (IsDouble(patientpaidamnt))
            {
                objClaimhistBO.PR_PAIDAMOUNT = Convert.ToDouble(patientpaidamnt);
            }
            else
            {
                objClaimhistBO.PR_PAIDAMOUNT = 0;
            }

            objClaimhistBO.PROCEDURECODE = TextProcedurecode.Text.Trim();
            if (IsDouble(proc_codedesc))
            {
                objClaimhistBO.PROCEDUREDESC = Convert.ToDouble(proc_codedesc);
            }
            else
            {
                objClaimhistBO.PROCEDUREDESC = 0;
            }
            if (ddlDischargetype.SelectedIndex > 0)
            {
                objExtclaimBO.DISCHARGE_TYPE = ddlDischargetype.SelectedItem.ToString();
                objClaimhistBO.DISCHARGE_TYPE = ddlDischargetype.SelectedItem.ToString();
            }

            //Added by Nithya on 25/3/2014 - Implants used
            if (optImplantsUsed.SelectedValue.ToString().ToLower() == "y")
            {
                objExtclaimBO.IMPLANTSUSED = "Y";
                objExtclaimBO.IMPLANTSTYPE = Convert.ToInt32(ddlImplantsType.SelectedItem.Value) > 0 ? ddlImplantsType.SelectedItem.Text.ToString() : string.Empty;
                objExtclaimBO.IMPLANTSNAME = txtImplantsName.Text;

                objExtclaimBO.IMPLANTSOPTION = ddlImplantsOption.SelectedItem.Text;
                objExtclaimBO.IMPLANTSCOUNT = Convert.ToInt32(ddlImplantsCount.SelectedItem.Value);
                objExtclaimBO.IMPLANTSBARCODE = txtImplantsBarCodeNo.Text.ToString();
                DateTime expDate;
                if (txtImplantsExpiryDate.Text.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtImplantsExpiryDate.Text.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate))
                    {
                    }
                    objExtclaimBO.IMPLANTSEXPIRYDATE = expDate.ToString();
                }
                else
                {
                    objExtclaimBO.IMPLANTSEXPIRYDATE = string.Empty;
                }

                FileUpload[] FileUploadDoc = new FileUpload[5] { UploadFileImplants, UploadFileImplants2, UploadFileImplants3, UploadFileImplants4, UploadFileImplants5 };
                ArrFileNames = UploadDocument(FileUploadDoc, refno, "BarCode");
                if (Convert.ToString(ArrFileNames[0]) != null)
                {
                    objExtclaimBO.IMPLANTSBARCODEFILE = Convert.ToString(ArrFileNames[0]);
                }

                objExtclaimBO.IMPLANTSTYPE2 = Convert.ToInt32(ddlImplantsType2.SelectedItem.Value) > 0 ? ddlImplantsType2.SelectedItem.Text.ToString() : string.Empty;
                objExtclaimBO.IMPLANTSNAME2 = txtImplantsName2.Text;
                objExtclaimBO.IMPLANTSBARCODE2 = txtImplantsBarCodeNo2.Text.ToString();
                DateTime expDate2;
                if (txtImplantsExpiryDate2.Text.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtImplantsExpiryDate2.Text.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate2))
                    {
                    }
                    objExtclaimBO.IMPLANTSEXPIRYDATE2 = expDate2.ToString();
                }
                else
                {
                    objExtclaimBO.IMPLANTSEXPIRYDATE2 = string.Empty;
                }
                if (Convert.ToString(ArrFileNames[1]) != null)
                {
                    objExtclaimBO.IMPLANTSBARCODEFILE2 = Convert.ToString(ArrFileNames[1]);
                }

                objExtclaimBO.IMPLANTSTYPE3 = Convert.ToInt32(ddlImplantsType3.SelectedItem.Value) > 0 ? ddlImplantsType3.SelectedItem.Text.ToString() : string.Empty;
                objExtclaimBO.IMPLANTSNAME3 = txtImplantsName3.Text;
                objExtclaimBO.IMPLANTSBARCODE3 = txtImplantsBarCodeNo3.Text.ToString();
                DateTime expDate3;
                if (txtImplantsExpiryDate3.Text.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtImplantsExpiryDate3.Text.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate3))
                    {
                    }
                    objExtclaimBO.IMPLANTSEXPIRYDATE3 = expDate3.ToString();
                }
                else
                {
                    objExtclaimBO.IMPLANTSEXPIRYDATE3 = string.Empty;
                }
                if (Convert.ToString(ArrFileNames[2]) != null)
                {
                    objExtclaimBO.IMPLANTSBARCODEFILE3 = Convert.ToString(ArrFileNames[2]);
                }


                objExtclaimBO.IMPLANTSTYPE4 = Convert.ToInt32(ddlImplantsType4.SelectedItem.Value) > 0 ? ddlImplantsType4.SelectedItem.Text.ToString() : string.Empty;
                objExtclaimBO.IMPLANTSNAME4 = txtImplantsName4.Text;
                objExtclaimBO.IMPLANTSBARCODE4 = txtImplantsBarCodeNo4.Text.ToString();
                DateTime expDate4;
                if (txtImplantsExpiryDate4.Text.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtImplantsExpiryDate4.Text.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate4))
                    {
                    }
                    objExtclaimBO.IMPLANTSEXPIRYDATE4 = expDate4.ToString();
                }
                else
                {
                    objExtclaimBO.IMPLANTSEXPIRYDATE4 = string.Empty;
                }
                if (Convert.ToString(ArrFileNames[3]) != null)
                {
                    objExtclaimBO.IMPLANTSBARCODEFILE4 = Convert.ToString(ArrFileNames[3]);
                }

                objExtclaimBO.IMPLANTSTYPE5 = Convert.ToInt32(ddlImplantsType5.SelectedItem.Value) > 0 ? ddlImplantsType5.SelectedItem.Text.ToString() : string.Empty;
                objExtclaimBO.IMPLANTSNAME5 = txtImplantsName5.Text;
                objExtclaimBO.IMPLANTSBARCODE5 = txtImplantsBarCodeNo5.Text.ToString();
                DateTime expDate5;
                if (txtImplantsExpiryDate5.Text.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtImplantsExpiryDate5.Text.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate5))
                    {
                    }
                    objExtclaimBO.IMPLANTSEXPIRYDATE5 = expDate5.ToString();
                }
                else
                {
                    objExtclaimBO.IMPLANTSEXPIRYDATE5 = string.Empty;
                }
                if (Convert.ToString(ArrFileNames[4]) != null)
                {
                    objExtclaimBO.IMPLANTSBARCODEFILE5 = Convert.ToString(ArrFileNames[4]);
                }

            }
            else
            {
                objExtclaimBO.IMPLANTSUSED = "N";
                objExtclaimBO.IMPLANTSTYPE = string.Empty;
                objExtclaimBO.IMPLANTSNAME = string.Empty;
            }
            //END

            string[] ArrFileDischarge = new string[1];
            FileUpload[] FileUploadDischarge = new FileUpload[1] { ftpUploadFiles1 };
            ArrFileDischarge = UploadDocument(FileUploadDischarge, refno, "UDR");
            objClaimhistBO.DISCHARGE_FILE = Convert.ToString(ArrFileDischarge[0]);
            objClaimhistBO.DISCHARGE_REMARKS = txtDischargeRemarks.Text.Trim();

            #region PmJay Transaction           
            string jsonPmjayNew = string.Empty;
            string jsonPmjay = string.Empty;
            PmJayBAL ObjPmJayBAL = new PmJayBAL();
            PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
            string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
            DateTime fDate;
            string fPreauthDate = strFirstSubmitDate[0];
            if (DateTime.TryParseExact(fPreauthDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
            {
            }
            if (PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE_ENABLE.Equals("Y") && fDate >= PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE)
            {
                PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                PmJayTranBO.stateTrnId = objClaimhistBO.REFNO;
                PmJayTranBO.hospitalId = Convert.ToString(Session["entitycode"]);
                PmJayTranBO.nhpmBeneficiaryId = objPatinfoBO.PR_TPAID;
                PmJayTranBO.nhpmBeneficiarySrcId = objPatinfoBO.PR_POLNO;
                PmJayTranBO.nhpmSchemeRenewalId = objPatinfoBO.PR_TPAID;
                PmJayTranBO.nhpmBeneficiaryFamilyId = objPatinfoBO.PR_TPAID;
                PmJayTranBO.nhpmPatientName = objPatinfoBO.PR_NAME;
                PmJayTranBO.nhpmPatientAge = !String.IsNullOrEmpty(lblage.Text.Trim()) ? lblage.Text.Trim() : "0";
                PmJayTranBO.nhpmPatientGender = !String.IsNullOrEmpty(lblsex.Text.Trim()) ? lblsex.Text.Trim() : string.Empty;
                PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                PmJayTranBO.nhpmDiagnosisName = objTpaClaimBO.PR_DIAGNOSIS;

                string format = "dd/MM/yyyy h:m tt";
                DateTime aDate;
                string admdate = objClaimhistBO.PH_DATE;
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);

                if (txtSurgeryDate.Value.Trim().Length > 0)
                {
                    DateTime Sdate;
                    string ddDate = txtSurgeryDate.Value.Trim() + " " + ddlSurgeryHour.SelectedValue + ":" + TxtSurgeryMin.Text.Trim() + " " + ddlSurgeryAmPm.SelectedItem.Text;
                    if (DateTime.TryParseExact(ddDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                    {
                    }
                    PmJayTranBO.treatmentDate = Sdate.ToString(pmjayDateFormat);
                }
                else
                {
                    PmJayTranBO.treatmentDate = aDate.ToString(pmjayDateFormat);
                }

                DateTime dDate;
                string dcdate = objTpaClaimBO.DISCHARGEDATE;
                if (DateTime.TryParseExact(dcdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                {
                }
                PmJayTranBO.dischargeDate = dDate.ToString(pmjayDateFormat);

                PmJayTranBO.treatingDoctorRegNo = ViewState["treatingDoctorRegNo"] != null ? ViewState["treatingDoctorRegNo"].ToString() : string.Empty;
                PmJayTranBO.treatingDoctorName = ViewState["treatingDoctorName"] != null ? ViewState["treatingDoctorName"].ToString() : string.Empty;
                PmJayTranBO.treatingDoctorQualification = ViewState["treatingDoctorQualification"] != null ? ViewState["treatingDoctorQualification"].ToString() : string.Empty;
                PmJayTranBO.trnAmount = objExtclaimBO.BILLTOT;
                PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("CLAIMS", "SUBMITTED");
                PmJayTranBO.trnEventDate = trnDate;
                PmJayTranBO.trnDetails = "no";
                PmJayTranBO.aadharVerifiedYN = objPatinfoBO.AADHAARSEEDING;
                PmJayTranBO.enhancementFlag = "N";

                PmJayTranBO.PACKAGE_PRO = objExtclaimBO.PKGNAME_CODE;
                PmJayTranBO.PACKAGE_RATE = objExtclaimBO.PACKAGE_RATE1;
                PmJayTranBO.PACKAGE_PROC2 = objExtclaimBO.PACKAGE_PROC2;
                PmJayTranBO.PACKAGE_RATE2 = objExtclaimBO.PACKAGE_RATE2;
                PmJayTranBO.PACKAGE_PROC3 = objExtclaimBO.PACKAGE_PROC3;
                PmJayTranBO.PACKAGE_RATE3 = objExtclaimBO.PACKAGE_RATE3;
                PmJayTranBO.PACKAGE_PROC4 = objExtclaimBO.PACKAGE_PROC4;
                PmJayTranBO.PACKAGE_RATE4 = objExtclaimBO.PACKAGE_RATE4;
                PmJayTranBO.PACKAGE_PROC5 = objExtclaimBO.PACKAGE_PROC5;
                PmJayTranBO.PACKAGE_RATE5 = objExtclaimBO.PACKAGE_RATE5;

                PmJayTranBO.PACKAGE_PROC6 = objExtclaimBO.PACKAGE_PROC6;
                PmJayTranBO.PACKAGE_RATE6 = objExtclaimBO.PACKAGE_RATE6;
                PmJayTranBO.PACKAGE_PROC7 = objExtclaimBO.PACKAGE_PROC7;
                PmJayTranBO.PACKAGE_RATE7 = objExtclaimBO.PACKAGE_RATE7;
                PmJayTranBO.PACKAGE_PROC8 = objExtclaimBO.PACKAGE_PROC8;
                PmJayTranBO.PACKAGE_RATE8 = objExtclaimBO.PACKAGE_RATE8;
                PmJayTranBO.PACKAGE_PROC9 = objExtclaimBO.PACKAGE_PROC9;
                PmJayTranBO.PACKAGE_RATE9 = objExtclaimBO.PACKAGE_RATE9;
                PmJayTranBO.PACKAGE_PROC10 = objExtclaimBO.PACKAGE_PROC10;
                PmJayTranBO.PACKAGE_RATE10 = objExtclaimBO.PACKAGE_RATE10;

                PmJayTranBO.tpaCode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : string.Empty;
                PmJayTranBO.userId = Convert.ToString(Session["userid"]);
                PmJayTranBO.cmchistnStatus = "SUBMITTED";

                jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);


                #region "PMJAY New API"
                PmJayTransactionNewBO PmJayTranNewBO = new PmJayTransactionNewBO();
                PmJayTranNewBO.stateTrnId = objClaimhistBO.REFNO;
                PmJayTranNewBO.patientName = objPatinfoBO.PR_NAME;

                string gender = string.Empty;
                if (!String.IsNullOrEmpty(lblsex.Text.Trim()))
                {
                    if (lblsex.Text.Trim().ToLower().Equals("male"))
                    {
                        gender = "M";
                    }
                    else if (lblsex.Text.Trim().ToLower().Equals("female"))
                    {
                        gender = "F";
                    }
                    else if (lblsex.Text.Trim().ToLower().Equals("transgender"))
                    {
                        gender = "O";
                    }
                }
                PmJayTranNewBO.patientGender = gender;
                PmJayTranNewBO.patientAge = !String.IsNullOrEmpty(lblage.Text.Trim()) ? lblage.Text.Trim() : "0";

                if (!String.IsNullOrEmpty(lblDateOfBirth.Text.Trim()))
                {
                    DateTime dobDate;
                    if (DateTime.TryParseExact(lblDateOfBirth.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dobDate))
                    {
                    }
                    PmJayTranNewBO.patientBirthYear = dobDate.Year.ToString();
                }
                else
                {
                    PmJayTranNewBO.patientBirthYear = string.Empty;
                }

                PmJayTranNewBO.patientContact = !String.IsNullOrEmpty(lblmobile.Text.Trim()) ? lblmobile.Text.Trim() : string.Empty;
                PmJayTranNewBO.stateLgdCode = PmJayBAL.stateLgdCode;

                string TPAZONE = !String.IsNullOrEmpty(LblPayerZone.Text.Trim()) ? LblPayerZone.Text.Trim() : string.Empty;
                string districtLgdCode = string.Empty;
                if (!String.IsNullOrEmpty(TPAZONE))
                {
                    DataTable dtLgd = entityBAL.getLgdDistrict(PmJayBAL.stateLgdCode, TPAZONE);
                    if (dtLgd.Rows.Count > 0)
                    {
                        districtLgdCode = dtLgd.Rows[0]["District_Code"].ToString();
                    }
                }
                PmJayTranNewBO.districtLgdCode = districtLgdCode;

                PmJayTranNewBO.patientAddress = !String.IsNullOrEmpty(lbladdr.Text.Trim()) ? lbladdr.Text.Trim() : string.Empty;
                PmJayTranNewBO.patientBlock = String.Empty;
                PmJayTranNewBO.patientVillage = !String.IsNullOrEmpty(LblVillage.Text.Trim()) ? LblVillage.Text.Trim() : string.Empty;
                PmJayTranNewBO.patientBlockorULB = String.Empty;
                PmJayTranNewBO.patientCityortown = !String.IsNullOrEmpty(LblCity.Text.Trim()) ? LblCity.Text.Trim() : string.Empty;
                PmJayTranNewBO.memberType = String.Empty;
                PmJayTranNewBO.pincode = !String.IsNullOrEmpty(LblPostalCode.Text.Trim()) ? LblPostalCode.Text.Trim() : string.Empty;
                PmJayTranNewBO.dateOfRegistration = String.Empty;

                DateTime adDate;
                if (DateTime.TryParseExact(objClaimhistBO.PH_DATE, "dd/MM/yyyy h:m tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out adDate))
                {
                }
                PmJayTranNewBO.admissionDate = adDate.ToString(pmjayDateFormat);


                if (txtSurgeryDate.Value.Trim().Length > 0)
                {
                    DateTime Sdate;
                    string ddDate = txtSurgeryDate.Value.Trim() + " " + ddlSurgeryHour.SelectedValue + ":" + TxtSurgeryMin.Text.Trim() + " " + ddlSurgeryAmPm.SelectedItem.Text;
                    if (DateTime.TryParseExact(ddDate, "dd/MM/yyyy h:m tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                    {
                    }
                    PmJayTranNewBO.treatmentOrSurgeryDate = Sdate.ToString(pmjayDateFormat);
                }
                else
                {
                    PmJayTranNewBO.treatmentOrSurgeryDate = adDate.ToString(pmjayDateFormat);
                }

                PmJayTranNewBO.surgeryStartTime = String.Empty;
                PmJayTranNewBO.surgeryEndTime = String.Empty;

                PmJayTranNewBO.deathDate = String.Empty;
                PmJayTranNewBO.billAmount = TextBox163.Text.Trim();
                PmJayTranNewBO.billDate = String.Empty;
                PmJayTranNewBO.totalClaimAmount = hidTotalClaimAmount.Value.Trim();
                PmJayTranNewBO.insuranceApprovedAmount = lblpreauthamt.Text.Trim();
                PmJayTranNewBO.trustApprovedAmount = String.Empty;
                PmJayTranNewBO.penaltyAmount = String.Empty;
                PmJayTranNewBO.specialCase = String.Empty;
                PmJayTranNewBO.diagnosisSupportedEvidence = String.Empty;
                PmJayTranNewBO.casemanagementAtStandardtreatmentprotocols = String.Empty;
                PmJayTranNewBO.evidenceOfTherapy = String.Empty;
                PmJayTranNewBO.mandatoryReportsAttached = String.Empty;
                PmJayTranNewBO.doctorType = String.Empty;
                PmJayTranNewBO.docRegnNo = String.Empty;
                PmJayTranNewBO.docQualification = String.Empty;
                PmJayTranNewBO.docContact = String.Empty;
                PmJayTranNewBO.anesthetistName = String.Empty;
                PmJayTranNewBO.anesthetistRegNo = String.Empty;
                PmJayTranNewBO.anesthetistContact = String.Empty;
                PmJayTranNewBO.anesthesiaType = String.Empty;
                PmJayTranNewBO.paramedicName = String.Empty;
                PmJayTranNewBO.nurseName = String.Empty;
                PmJayTranNewBO.expectedHospStay = String.Empty;
                PmJayTranNewBO.incisionType = String.Empty;
                PmJayTranNewBO.opPhotosWebExTaken = String.Empty;
                PmJayTranNewBO.videoRecordingDone = String.Empty;
                PmJayTranNewBO.swabInstrumentsCount = String.Empty;
                PmJayTranNewBO.suturesLigatures = String.Empty;
                PmJayTranNewBO.specimenRemoved = String.Empty;
                PmJayTranNewBO.drainageCount = String.Empty;
                PmJayTranNewBO.bloodLoss = String.Empty;
                PmJayTranNewBO.postOperativeInstructions = String.Empty;
                PmJayTranNewBO.patientCondition = String.Empty;
                PmJayTranNewBO.complicationsRemarks = String.Empty;
                PmJayTranNewBO.treatmentGiven = String.Empty;
                PmJayTranNewBO.operativeFindings = String.Empty;
                PmJayTranNewBO.postOperativePeriod = String.Empty;
                PmJayTranNewBO.postSurgeryTherapySpecialInvestigationsGiven = String.Empty;
                PmJayTranNewBO.dischargeStatus = String.Empty;
                PmJayTranNewBO.dischargeReview = String.Empty;
                PmJayTranNewBO.dischargeAdvice = String.Empty;
                PmJayTranNewBO.causeOfDeath = String.Empty;
                PmJayTranNewBO.admissionType = String.Empty;
                PmJayTranNewBO.proposedSurgeryOrTreatmentDate = String.Empty;
                PmJayTranNewBO.remarks = String.Empty;
                PmJayTranNewBO.procedureConsent = String.Empty;
                PmJayTranNewBO.patientDiagnosedBy = String.Empty;
                PmJayTranNewBO.doctorName = String.Empty;
                PmJayTranNewBO.medcoLegalCase = String.Empty;

                TextBox[] dr_name = new TextBox[] { TxtDocName1, TxtDocName2, TxtDocName3 };
                DropDownList[] dr_designation = new DropDownList[] { ddlDocDesign1, ddlDocDesign2, ddlDocDesign3 };
                HtmlInputText[] dr_regno = new HtmlInputText[] { txtregno1, txtregno2, txtregno3 };
                HtmlInputText[] dr_phone = new HtmlInputText[] { txtdphone1, txtdphone2, txtdphone3 };

                int clinicalCnt = 0;
                for (int i = 0; i < dr_name.Length; i++)
                {
                    if (dr_name[i].Text.Trim().Length > 0)
                    {
                        clinicalCnt = clinicalCnt + 1;
                    }
                }

                PmJayTransactionNewClinicalNotesBO[] arr_PmJayTranNewClinicalNotesBO = null;
                if (clinicalCnt > 0)
                {
                    arr_PmJayTranNewClinicalNotesBO = new PmJayTransactionNewClinicalNotesBO[clinicalCnt];
                    for (int i = 0; i < clinicalCnt; i++)
                    {
                        if (dr_name[i].Text.Trim().Length > 0)
                        {
                            PmJayTransactionNewClinicalNotesBO PmJayTranNewClinicalNotesBO = new PmJayTransactionNewClinicalNotesBO();
                            PmJayTranNewClinicalNotesBO.clinicalDate = String.Empty;
                            PmJayTranNewClinicalNotesBO.height = String.Empty;
                            PmJayTranNewClinicalNotesBO.weight = String.Empty;
                            PmJayTranNewClinicalNotesBO.bmi = String.Empty;
                            PmJayTranNewClinicalNotesBO.pallor = String.Empty;
                            PmJayTranNewClinicalNotesBO.cyanosis = String.Empty;
                            PmJayTranNewClinicalNotesBO.clubbingOfFingersAndToes = String.Empty;
                            PmJayTranNewClinicalNotesBO.lymphadenopathy = String.Empty;
                            PmJayTranNewClinicalNotesBO.oedemaInFeet = String.Empty;
                            PmJayTranNewClinicalNotesBO.malnutrition = String.Empty;
                            PmJayTranNewClinicalNotesBO.dehydration = String.Empty;
                            PmJayTranNewClinicalNotesBO.bp77 = String.Empty;
                            PmJayTranNewClinicalNotesBO.pulseRate = String.Empty;
                            PmJayTranNewClinicalNotesBO.temperature = String.Empty;
                            PmJayTranNewClinicalNotesBO.wardType = String.Empty;
                            PmJayTranNewClinicalNotesBO.respiratoryRate = String.Empty;
                            PmJayTranNewClinicalNotesBO.heartSounds = String.Empty;
                            PmJayTranNewClinicalNotesBO.lungs = String.Empty;
                            PmJayTranNewClinicalNotesBO.fluidInput = String.Empty;
                            PmJayTranNewClinicalNotesBO.fluidOutput = String.Empty;
                            PmJayTranNewClinicalNotesBO.opNo = String.Empty;
                            PmJayTranNewClinicalNotesBO.ipNo = String.Empty;
                            PmJayTranNewClinicalNotesBO.remarks = String.Empty;
                            PmJayTranNewClinicalNotesBO.pulseRatePerMinute = String.Empty;
                            PmJayTranNewClinicalNotesBO.respirationRate = String.Empty;
                            PmJayTranNewClinicalNotesBO.bpltArm = String.Empty;
                            PmJayTranNewClinicalNotesBO.bprtArm = String.Empty;
                            PmJayTranNewClinicalNotesBO.appetite = String.Empty;
                            PmJayTranNewClinicalNotesBO.diet = String.Empty;
                            PmJayTranNewClinicalNotesBO.bowels = String.Empty;
                            PmJayTranNewClinicalNotesBO.nutrition = String.Empty;
                            PmJayTranNewClinicalNotesBO.knownAllergies = String.Empty;
                            PmJayTranNewClinicalNotesBO.habitsOrAddictions = String.Empty;
                            PmJayTranNewClinicalNotesBO.historyOfPastIllness = String.Empty;
                            PmJayTranNewClinicalNotesBO.familyHistory = String.Empty;
                            PmJayTranNewClinicalNotesBO.mainSymptomName = String.Empty;
                            PmJayTranNewClinicalNotesBO.subSymptomName = String.Empty;
                            PmJayTranNewClinicalNotesBO.symptomName = String.Empty;
                            PmJayTranNewClinicalNotesBO.investigationBlockName = String.Empty;
                            PmJayTranNewClinicalNotesBO.investigationName = String.Empty;
                            PmJayTranNewClinicalNotesBO.primaryDiagnosis = String.Empty;
                            PmJayTranNewClinicalNotesBO.category = String.Empty;
                            PmJayTranNewClinicalNotesBO.procedure = String.Empty;
                            PmJayTranNewClinicalNotesBO.treatingDoctor = dr_name[i].Text.Trim();
                            PmJayTranNewClinicalNotesBO.investigations = String.Empty;
                            PmJayTranNewClinicalNotesBO.inestigationDoctorName = String.Empty;
                            PmJayTranNewClinicalNotesBO.doctorDailyNotes = String.Empty;
                            PmJayTranNewClinicalNotesBO.bbf = String.Empty;
                            PmJayTranNewClinicalNotesBO.bl = String.Empty;
                            PmJayTranNewClinicalNotesBO.bd = String.Empty;
                            PmJayTranNewClinicalNotesBO.mn = String.Empty;
                            PmJayTranNewClinicalNotesBO.insulinDosage = String.Empty;
                            PmJayTranNewClinicalNotesBO.mainGroupName = String.Empty;
                            PmJayTranNewClinicalNotesBO.therapeuticMainGroupName = String.Empty;
                            PmJayTranNewClinicalNotesBO.pharmacologicalSubGrpName = String.Empty;
                            PmJayTranNewClinicalNotesBO.chemicalSubGroupName = String.Empty;
                            PmJayTranNewClinicalNotesBO.chemicalSubstanceName = String.Empty;
                            PmJayTranNewClinicalNotesBO.routeType = String.Empty;
                            PmJayTranNewClinicalNotesBO.routeName = String.Empty;
                            PmJayTranNewClinicalNotesBO.strengthType = String.Empty;
                            PmJayTranNewClinicalNotesBO.strengthName = String.Empty;
                            PmJayTranNewClinicalNotesBO.dosagePerday = String.Empty;
                            PmJayTranNewClinicalNotesBO.medicationPeriod = String.Empty;

                            arr_PmJayTranNewClinicalNotesBO[i] = PmJayTranNewClinicalNotesBO;
                        }
                    }
                }
                PmJayTranNewBO.clinicalNotes = arr_PmJayTranNewClinicalNotesBO;
                jsonPmjayNew = ObjPmJayBAL.getTransactionNewJson(PmJayTranNewBO);
                #endregion
            }
            #endregion

            objClaimhistBO.trnEventDate = trnDate;
            string pmjay_reff_no = objClaimBAL.ClaimsInsert(objExtclaimBO, objClmBrowserBO, objPatinfoBO, objTpaClaimBO, objClaimhistBO, DetailsText, BillAmntText, iSPackageText, ipop, PmJayTranBO, jsonPmjay, jsonPmjayNew);
            if (pmjay_reff_no.Length > 0)
            {
                ObjPmJayBAL.testTransactionService("CLAIMS", PmJayTranBO, pmjay_reff_no);
            }

            Session["msg"] = "Request for  " + TextPname.Text + " is Submitted to " + ViewState["TPANAME"].ToString() + "";
            if (entitytype.Equals("H"))
            {
                Response.Redirect("~/PPN/Hospital/UI/HospitalClaimInbox.aspx");
            }
            else if (entitytype.Equals("T"))
            {
                Response.Redirect("~/Payer/PayerMemberInfo.aspx?memberid=" + QueryStringModule.EncryptParam("memberid", TexTpaid.Text) + "");
            }


        }
        finally
        {
            objExtclaimBO = null;
            objClaimhistBO = null;
            objClmBrowserBO = null;
            objPatinfoBO = null;
            objTpaClaimBO = null;
            objClaimBAL = null;
            entityBAL = null;

        }
    }
    private string[] UploadDocument(FileUpload[] FileUploadDoc, string reffno, string uploadType)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[5];
        string strFilename = string.Empty;
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);

        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                string SaveLocation = fBAL.getUploadPath("CLAIMS"); //added by Karthick on 15-12-2014 - file upload download
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                //if (reffno.Length < 3)
                //{
                //    reffno = hidRefno.Value;
                //}

                //hidRefno.Value
                strFilename = reffno + "_1_" + uploadType + "_" + strFilename;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }
                if ((FileUploadDoc[i].PostedFile.ContentLength > 0) && (FileUploadDoc[i].PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocation + strFilename;
                    FileUploadDoc[i].PostedFile.SaveAs(SaveLocation);
                    ArrFileNames[i] = strFilename;
                    strFilename = "";
                }
                else
                {
                    ArrFileNames[i] = "";
                }
            }
        }
        return ArrFileNames;
    }



    private bool FinalValidation()
    {
        double result = 0;
        double preappamount = 0;
        double claimedamount = 0;

        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        DataTable dt = Session["UploadTable"] as DataTable;

        if (dt == null || dt.Rows.Count == 0)
        {
            ShowMessage("", "", "", "No documents found to validate.");
            // ScriptManager.RegisterStartupScript(this, this.GetType(), "SwitchTab", "activateTab('anh_searchtab5');", true);
            return false;

        }

        // Check if any required document is missing its FileName
        List<string> missingFiles = new List<string>();
        foreach (DataRow row in dt.Rows)
        {
            string docType = row["DocumentType"].ToString();
            string fileName = row["FileName"].ToString();

            if (string.IsNullOrEmpty(fileName))
            {
                missingFiles.Add(docType);
            }
        }

        if (missingFiles.Count > 0)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Please upload the following document(s):~"); // '~' separates lines in ShowMessage

            foreach (DataRow row in dt.Rows)
            {
                string fileName = row["FileName"].ToString();
                if (string.IsNullOrEmpty(fileName))
                {
                    string sno = row["SNo"].ToString();
                    string docType = row["DocumentType"].ToString();
                    sb.Append("→ " + docType + "~");

                }
            }

            ShowMessage("", "", "", sb.ToString().TrimEnd('~'));
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "SwitchTab", "activateTab('anh_searchtab5');", true);
            return false;
        }

        if (optTreatmentType.SelectedValue.ToLower() == "s")
        {
            DateTime surDate;
            string surformat = "dd/MM/yyyy h:m tt";
            string surDateFormated = txtSurgeryDate.Value.Trim() + " " + ddlSurgeryHour.SelectedValue + ":" + TxtSurgeryMin.Text.Trim() + " " + ddlSurgeryAmPm.SelectedItem.Text;
            if (DateTime.TryParseExact(surDateFormated, surformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out surDate))
            {
            }
            DateTime admDate;
            string admformat = "dd/MM/yyyy h:m tt";
            string admDateFormated = lbladmittime.Text;
            if (DateTime.TryParseExact(admDateFormated, admformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out admDate))
            {
            }
            DateTime disDate;
            string disformat = "dd/MM/yyyy h:m tt";
            string disDateFormated = txtToDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            if (DateTime.TryParseExact(disDateFormated, disformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out disDate))
            {
            }
            //if (surDate < admDate)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Surgery Date should be Greater than or equal to Admission date.');", true);
            //    return false;
            //}
            //if (surDate > disDate)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Surgery Date should be Less than or equal to Discharge date.');", true);
            //    return false;
            //}

            if (surDate < admDate || surDate > disDate)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Date of surgery should be between Date of Admission and Date of Discharge.');", true);
                return false;
            }

        }



        if (TxtPackage.Text.Trim().Length == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Treatment/Procedure Package Name.');", true);
            return false;
        }

        if (txtToDate.Value.Trim().Length < 3)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Discharge Date and Time.');", true);
            return false;
        }
        if (txtToDate.Value.Trim().Length > 0)
        {
            DateTime Sdate;
            string dformat = "dd/MM/yyyy h:m tt";

            TxtMin.Text = TxtMin.Text.Trim().Length == 0 ? "0" : TxtMin.Text.Trim();
            TxtMin.Text = Convert.ToInt32(TxtMin.Text) < 0 ? "0" : TxtMin.Text;
            TxtMin.Text = Convert.ToInt32(TxtMin.Text) > 59 ? "59" : TxtMin.Text;
            string ddDate = txtToDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
            {
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Discharge Date format is wrong.');", true);
                return false;
            }
        }

        if (lbladmittime.Text.Length > 5 && txtToDate.Value.Length > 5)
        {
            DateTime admDate;
            string admformat = "dd/MM/yyyy h:m tt";
            string admDateFormated = lbladmittime.Text;
            if (DateTime.TryParseExact(admDateFormated, admformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out admDate))
            {
            }
            DateTime disDate;
            string disformat = "dd/MM/yyyy h:m tt";
            string disDateFormated = txtToDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            if (DateTime.TryParseExact(disDateFormated, disformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out disDate))
            {
            }
            if (disDate < admDate)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Discharge Date should be greater than Admission Date.');", true);
                return false;
            }
        }

        if (txtFollowUpDate.Value.Length > 0)
        {
            string dformat = "dd/MM/yyyy";
            DateTime dDate;
            string ddDate = txtFollowUpDate.Value.Trim();
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
            {
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Followup Date format is wrong.');", true);
                return false;
            }
        }

        if (TxtDocName1.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocName1.Text.Trim()))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( " + specialCharError + " in Treating Doctor (Dr).);", true);
            return false;
        }
        //if (ddlDocDesign1.SelectedIndex == 0) //Added by Nithya on 02/03/2017
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Doctor Designation.');", true);
        //    return false;
        //}

        //if (txtregno1.Value.Trim().Length < 3)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Doctor Registration No.');", true);
        //    txtregno1.Focus();
        //    return false;
        //}
        //if (txtregno1.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno1.Value.Trim()))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( " + specialCharError + " in Doctor Registration No.');", true);
        //    return false;
        //}

        //if (txtdphone1.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdphone1.Value.Trim()))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( " + specialCharError + " in Doctor's Phone No.);", true);
        //    return false;
        //}

        //if (TxtDocName2.Text.Trim().Length > 0 || txtregno2.Value.Trim().Length > 0 || ddlDocDesign2.SelectedIndex != 0)
        //{
        //    if (TxtDocName2.Text.Trim().Length < 3) //remove else by Nithya on 26/8/2014
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Treating Doctor Name2.');", true);
        //        return false;
        //    }
        //    if (TxtDocName2.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocName2.Text.Trim()))
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Treating Doctor2 (Dr).); ", true);
        //        return false;
        //    }
        //    if (ddlDocDesign2.SelectedIndex == 0) //Added by Nithya on 02/03/2017
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Doctor Designation 2.');", true);
        //        return false;
        //    }
        //    if (txtregno2.Value.Trim().Length < 3)
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Doctor Registration No 2.');", true);
        //        txtregno2.Focus();
        //        return false;
        //    }
        //    if (txtregno2.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno2.Value.Trim()))
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Doctor Registration No 2.);", true);
        //        return false;
        //    }
        //}
        //if (txtdphone2.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdphone2.Value.Trim()))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Doctor's Phone No 2.);", true);
        //    return false;
        //}
        //if (TxtDocName3.Text.Trim().Length > 0 || txtregno3.Value.Trim().Length > 0 || ddlDocDesign3.SelectedIndex != 0)
        //{
        //    if (TxtDocName3.Text.Trim().Length < 3) //remove else by Nithya on 26/8/2014
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Treating Doctor Name3.');", true);
        //        return false;
        //    }
        //    if (TxtDocName3.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocName3.Text.Trim()))
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Treating Doctor3 (Dr).); ", true);
        //        return false;
        //    }
        //    if (ddlDocDesign3.SelectedIndex == 0) //Added by Nithya on 02/03/2017
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Doctor Designation 3.');", true);
        //        return false;
        //    }
        //    if (txtregno3.Value.Trim().Length < 3)
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Doctor Registration No 3.');", true);
        //        txtregno3.Focus();
        //        return false;
        //    }
        //    if (txtregno3.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno3.Value.Trim()))
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Doctor Registration No 3.);", true);
        //        return false;
        //    }
        //}
        //if (txtdphone3.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdphone3.Value.Trim()))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Doctor's Phone No 3.);", true);
        //    return false;
        //}


        if (!(optTreatmentType.SelectedValue.ToLower() == "m" || optTreatmentType.SelectedValue.ToLower() == "s"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Treatement Type.');", true);
            return false;
        }
        if (optTreatmentType.SelectedValue.ToLower() == "s")
        {
            if (txtSurgeryDate.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Surgery Date and Time.');", true);
                return false;
            }
            if (txtSurgeryDate.Value.Trim().Length > 3)
            {
                DateTime Sdate;
                string dformat = "dd/MM/yyyy h:m tt";

                TxtSurgeryMin.Text = TxtSurgeryMin.Text.Trim().Length == 0 ? "0" : TxtSurgeryMin.Text.Trim();
                TxtSurgeryMin.Text = Convert.ToInt32(TxtSurgeryMin.Text) < 0 ? "0" : TxtSurgeryMin.Text;
                TxtSurgeryMin.Text = Convert.ToInt32(TxtSurgeryMin.Text) > 59 ? "59" : TxtSurgeryMin.Text;
                string ddDate = txtSurgeryDate.Value.Trim() + " " + ddlSurgeryHour.SelectedValue + ":" + TxtSurgeryMin.Text.Trim() + " " + ddlSurgeryAmPm.SelectedItem.Text;
                if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Surgery Date format is wrong.');", true);
                    return false;
                }
            }
        }

        if (TextPatientPaid.Text.Trim().Length > 0)
        {
            if (!double.TryParse(TextPatientPaid.Text.Trim(), out result))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Patient Paid Amount in numbers.');", true);
                return false;
            }
        }

        //Added by Nithya on 25/3/2014 - Implants used
        if (optImplantsUsed.SelectedValue.ToLower() != "y" && optImplantsUsed.SelectedValue.ToLower() != "n")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Implants Used.');", true);
            return false;
        }
        if (optImplantsUsed.SelectedValue.ToLower() == "y")
        {
            /*if (ddlImplantsType.SelectedValue == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Implants Type.');", true);
                return false;
            }
            if (txtImplantsName.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Implants Name/Brand Name/Model.');", true);
                return false;
            }*/
            //END

            if (ddlImplantsOption.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Implants option.');", true);
                ddlImplantsOption.Focus();
                return false;
            }
            if (ddlImplantsOption.SelectedItem.Text.ToLower() == "stent" || ddlImplantsOption.SelectedItem.Text.ToLower() == "other implant")
            {
                if (ddlImplantsCount.SelectedIndex == 0 && ddlImplantsOption.SelectedItem.Text.ToLower() == "stent")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select No of Stend Used.');", true);
                    ddlImplantsCount.Focus();
                    return false;
                }


                int cnt = ddlImplantsOption.SelectedItem.Text.ToLower() == "other implant" ? 1 : ddlImplantsCount.SelectedIndex;
                DropDownList[] imptype = new DropDownList[5] { ddlImplantsType, ddlImplantsType2, ddlImplantsType3, ddlImplantsType4, ddlImplantsType5 };
                TextBox[] impname = new TextBox[5] { txtImplantsName, txtImplantsName2, txtImplantsName3, txtImplantsName4, txtImplantsName5 };
                TextBox[] impbarcode = new TextBox[5] { txtImplantsBarCodeNo, txtImplantsBarCodeNo2, txtImplantsBarCodeNo3, txtImplantsBarCodeNo4, txtImplantsBarCodeNo5 };
                TextBox[] impexpdate = new TextBox[5] { txtImplantsExpiryDate, txtImplantsExpiryDate2, txtImplantsExpiryDate3, txtImplantsExpiryDate4, txtImplantsExpiryDate5 };
                FileUpload[] upfileControls = new FileUpload[5] { UploadFileImplants, UploadFileImplants2, UploadFileImplants3, UploadFileImplants4, UploadFileImplants5 };
                string chkname = "";
                if (ddlImplantsOption.SelectedItem.Text.ToLower() == "other implant")
                {
                    for (int i = 0; i < 5; i++)
                    {
                        if (imptype[i].SelectedIndex != 0 || impname[i].Text.Trim().Length != 0 || impbarcode[i].Text.Trim().Length != 0 || impexpdate[i].Text.Trim().Length != 0 || System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName).Length != 0)
                        {
                            int tt = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName).Length;
                            if (i > 0)
                            {
                                cnt = cnt + 1;
                            }
                        }
                    }
                }
                for (int i = 0; i < cnt; i++)
                {

                    if (imptype[i].SelectedIndex == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select implants type " + (i + 1) + ".');", true);
                        return false;
                    }
                    if (impname[i].Text.Trim().Length == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter Name/Brand Name/Model " + (i + 1) + ".');", true);
                        return false;
                    }
                    if (impname[i].Text.Trim().Length > 0)
                    {
                        if (!objHelperBAL.checkSpecialChar((impname[i].Text.Trim())))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Name/Brand Name/Model " + (i + 1) + ".');", true);
                            return false;
                        }
                    }
                    if (impbarcode[i].Text.Trim().Length == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter Bar Code Number " + (i + 1) + ".');", true);
                        return false;
                    }
                    if (impbarcode[i].Text.Trim().Length > 0)
                    {
                        if (!objHelperBAL.checkSpecialChar((impbarcode[i].Text.Trim())))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Bar Code Number " + (i + 1) + ".');", true);
                            return false;
                        }
                    }
                    if (impexpdate[i].Text.Trim().Length == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Expiry Date" + (i + 1) + ".');", true);
                        return false;
                    }

                    if (impexpdate[i].Text.Trim().Length > 0)
                    {
                        DateTime expDate;
                        string dformat = "dd/MM/yyyy";
                        string ddDate = impexpdate[i].Text.Trim();
                        if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate))
                        {
                        }

                        DateTime curDate;
                        string cDate = DateTime.Now.ToString(dformat);
                        if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                        {
                        }

                        if (expDate <= curDate)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Expiry date" + (i + 1) + " should be greater than current date.');", true);
                            return false;
                        }
                    }

                    if (upfileControls[i].PostedFile != null)
                    {
                        chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
                        if (chkname != "")
                        {
                            for (int k = 0; k < cnt; k++)
                            {
                                if (i != k && upfileControls[k].PostedFile != null)
                                {
                                    if (upfileControls[i].PostedFile.FileName.ToLower().Equals(upfileControls[k].PostedFile.FileName.ToLower()))
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded Bar Code Image or Sticker Name " + upfileControls[i].PostedFile.FileName + " is dupliacted.');", true);
                                        return false;
                                    }
                                }
                            }

                            if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload....');", true);
                                return false;
                            }
                            if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                            {
                                //string fileExt = System.IO.Path.GetExtension(upfileControls[i].PostedFile.FileName);
                                if (objUnZipFile.CheckFileExtension(upfileControls[i]) == false)
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only PDF,JPEG and JPG File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ".');", true);
                                    return false;
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded Bar Code Image or Sticker With Size Less Than or Equal to " + Uploadinmb + " MB.');", true);
                                return false;
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload Bar Code Image or Sticker.');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload Bar Code Image or Sticker.');", true);
                        return false;
                    }
                }

                for (int i = 0; i < impexpdate.Length; i++)
                {
                    if (impexpdate[i].Text.Trim().Length > 0)
                    {
                        DateTime expDate;
                        string dformat = "dd/MM/yyyy";
                        string ddDate = impexpdate[i].Text.Trim();
                        if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate))
                        {
                        }

                        DateTime curDate;
                        string cDate = DateTime.Now.ToString(dformat);
                        if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                        {
                        }

                        if (expDate <= curDate)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Expiry date" + (i + 1) + " should be greater than current date.');", true);
                            return false;
                        }
                        if (optTreatmentType.SelectedValue.ToLower() == "s")
                        {
                            DateTime surStentDate;
                            string surStentformat = "dd/MM/yyyy";
                            string suStentrDateFormated = txtSurgeryDate.Value.Trim();
                            if (DateTime.TryParseExact(suStentrDateFormated, surStentformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out surStentDate))
                            {
                            }
                            if (expDate <= surStentDate)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Expiry date" + (i + 1) + " should be greater than or equal to surgery date.');", true);
                                return false;
                            }
                        }
                    }
                }






            }






        }
        //End
        if (txttcost.Value == "NaN")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter In Numbers.');", true);
            return false;
        }
        if (TextBox163.Text.Trim().Length > 0)
        {
            if (!double.TryParse(TextBox163.Text.Trim(), out result))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Total Bill Amount in numbers.');", true);
                return false;
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Total Bill Amount.');", true);
            return false;
        }

        TextBox[] spChar = new TextBox[] { TextPholder, TextIpop, TextCorp, TextEmployeeId, TextPstatus, TextPrincipalDiag, TextDiffDiag, TextFinalDiag, TextProcedurecode, TextProcedureDesc, TextBox166 };
        string[] spCharText = new string[] { "Employee/ Primary Insured/ Main Member Name", "Patient IP No", "Employer/Corporate", "Employee Id", "Principal Diagnosis", "Differential Diagnosis", "Final Diagnosis", "Procedure Code", "Procedure description", "Provider Remarks" };
        for (int i = 0; i < spChar.Length; i++)
        {
            if (spChar[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(spChar[i].Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in " + spCharText[i] + ".');", true);
                    return false;
                }
            }
        }

        TextBox[] Details = new TextBox[] { Details1, Details2, Details3, Details4, Details5, Details6, Details7, Details8, Details9, Details10, Details11, Details12, Details13, Details14, Details15, Details16, Details17, Details18, Details19, Details20, Details21, Details22, Details23, Details24, Details25, Details26, Details27, Details28, Details29, Details30, Details31, Details32, Details33, Details34, Details35, Details36, Details37, Details38, Details39, Details40, Details41, Details42, Details43, Details44, Details45, Details46, Details47, Details48, Details49, Details50, Details51, Details52, Details53, Details54, Details55, Details56, Details57, Details58, Details60, Details61, Details62, Details63, Details64, Details65, Details66, Details67, Details68, Details69, Details70, Details71, Details72 };
        for (int i = 0; i < Details.Length; i++)
        {
            if (Details[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(Details[i].Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Details.');", true);
                    return false;
                }
            }
        }

        TextBox[] BillAmnt = new TextBox[] { BillAmnt1, BillAmnt2, BillAmnt3, BillAmnt4, BillAmnt5, BillAmnt6, BillAmnt7, BillAmnt8, BillAmnt9, BillAmnt10, BillAmnt11, BillAmnt12, BillAmnt13, BillAmnt14, BillAmnt15, BillAmnt16, BillAmnt17, BillAmnt18, BillAmnt19, BillAmnt20, BillAmnt21, BillAmnt22, BillAmnt23, BillAmnt24, BillAmnt25, BillAmnt26, BillAmnt27, BillAmnt28, BillAmnt29, BillAmnt30, BillAmnt31, BillAmnt32, BillAmnt33, BillAmnt34, BillAmnt35, BillAmnt36, BillAmnt37, BillAmnt38, BillAmnt39, BillAmnt40, BillAmnt41, BillAmnt42, BillAmnt43, BillAmnt44, BillAmnt45, BillAmnt46, BillAmnt47, BillAmnt48, BillAmnt49, BillAmnt50, BillAmnt51, BillAmnt52, BillAmnt53, BillAmnt54, BillAmnt55, BillAmnt56, BillAmnt57, BillAmnt58, BillAmnt60, BillAmnt61, BillAmnt62, BillAmnt63, BillAmnt64, BillAmnt65, BillAmnt66, BillAmnt67, BillAmnt68, BillAmnt69, BillAmnt70, BillAmnt71, BillAmnt72 };
        for (int i = 0; i < 71; i++)
        {
            if (BillAmnt[i].Text.Trim().Length > 0)
            {
                if (!double.TryParse(BillAmnt[i].Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Bill Amount in numbers.');", true);
                    return false;
                }
            }
        }

        TextBox[] aCharges = new TextBox[] { TextBox158, TextBox159, TextBox160, TextBox161, TextBox162 };
        for (int i = 0; i < aCharges.Length; i++)
        {
            if (aCharges[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(aCharges[i].Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Additional Charges.');", true);
                    return false;
                }
            }
        }

        if (!double.TryParse(TextBox163.Text.Trim(), out claimedamount))
        {
            //claimedamount = Convert.ToDouble(TextBox163.Text.Trim());
            preappamount = Convert.ToDouble(hidpreauthamt.Value);
            if (claimedamount > preappamount)
            {
                if (TextBox166.Text.Length < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Final Bill Amount is Greater Than Preauth Approved Amount, Please Enter The Justification Remarks .');", true);
                    return false;
                }

            }
        }
        if (ddlDischargetype.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Discharge type.');", true);
            return false;
        }

        TextBox[] spRemarks = new TextBox[] { txtDischargeRemarks, TxtRem1, TxtRem2, TxtRem3, TxtRem4, TxtRem5, TxtRem6, TxtRem7, TxtRem8, TxtRem9, TxtRem10, TxtRem11, TxtRem12, TxtRem13, TxtRem14, TxtRem15, TxtRem16, TxtRem17, TxtRem18, TxtRem19, TxtRem20 };
        string[] spRemarksText = new string[] { "Discharge Summary Remarks", "Upload Claim Reports 1", "Upload Claim Reports 2", "Upload Claim Reports 3", "Upload Claim Reports 4", "Upload Claim Reports 5", "Upload Investigation Reports 1", "Upload Investigation Reports 2", "Upload Investigation Reports 3", "Upload Investigation Reports 4", "Upload Investigation Reports 5", "Upload Bills & Prescriptions 1", "Upload Bills & Prescriptions 2", "Upload Bills & Prescriptions 3", "Upload Bills & Prescriptions 4", "Upload Bills & Prescriptions 5", "Upload Video Files 1", "Upload Video Files 2", "Upload Video Files 3", "Upload Video Files 4", "Upload Video Files 5" };
        for (int i = 0; i < spRemarks.Length; i++)
        {
            if (spRemarks[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in " + spRemarksText[i] + ".');", true);
                    return false;
                }
            }
        }

        bool isStay = false;
        HtmlInputHidden[] hidStay = new HtmlInputHidden[] { hidPackage_NoofStay, hidPackage1_NoofStay, hidPackage2_NoofStay, hidPackage3_NoofStay, hidPackage4_NoofStay };
        for (int i = 0; i < hidStay.Length; i++)
        {
            if (hidStay[i].Value.ToLower().Trim().Equals("yes"))
            {
                isStay = true;
            }
        }
        if (isStay == true)
        {
            if (!(optHighendDrug.SelectedValue.ToLower() == "yes" || optHighendDrug.SelectedValue.ToLower() == "no"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Highend Drug.');", true);
                return false;
            }
            if (!(OptInvestigation.SelectedValue.ToLower() == "yes" || OptInvestigation.SelectedValue.ToLower() == "no"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Investigation.');", true);
                return false;
            }
        }

        //added by Karthick on 4-12-2014 - file upload download  
        refno = refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        ////////string[] FileNames = new string[20];
        ////////Int32 cntfile = 0;
        ////////string[] fileset = new string[] { hidfile1.Value, hidfile2.Value, hidfile3.Value, hidfile4.Value };
        ////////for (int i = 0; i < 4; i++)
        ////////{
        ////////    char[] ch = new char[] { '|' };
        ////////    string[] fileArr = fileset[i].Split(ch);
        ////////    int cnt = fileArr.Length - 1;
        ////////    for (int k = 0; k < 5; k++)
        ////////    {
        ////////        if (k < cnt)
        ////////        {
        ////////            FileNames[cntfile] = refno + "_1_" + fileArr[k];
        ////////            fileArr[k] = objUnZipFile.ReplaceSpecialCharacters(fileArr[k]);
        ////////            string filename = refno + "_1_" + fileArr[k];
        ////////            byte[] returnFile = fBAL.downloadFiles("CLAIMS", filename);   //added by Karthick on 15-12-2014 - file upload download                
        ////////            if (returnFile == null)
        ////////            {
        ////////                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Unable to upload " + filename + " file. Please try again after sometimes');", true);
        ////////                return false;
        ////////            }
        ////////            cntfile = cntfile + 1;
        ////////        }
        ////////    }
        ////////}
        ////////for (int i = 0; i < 20; i++)
        ////////{
        ////////    if (FileNames[i]!=null && FileNames[i].Length > 3)
        ////////    {
        ////////        //added by Karthick on 25-06-2015 - file upload validation same file name
        ////////        for (int k = 0; k < 20; k++)
        ////////        {
        ////////            if (i != k && FileNames[k]!=null && FileNames[k].Length > 3)
        ////////            {
        ////////                if (FileNames[i].ToLower().Equals(FileNames[k].ToLower()))
        ////////                {
        ////////                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + FileNames[k] + "  contains dupliacte....');", true);
        ////////                    return false;
        ////////                }
        ////////            }
        ////////        }
        ////////        if (FileNames[i].Length > upload_filelength)
        ////////  {
        ////////   ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + FileNames[i] + " length should be less than or equal to " + upload_filelength + ". Please rename and upload....');", true);
        ////////   return false;
        ////////  }
        ////////    }
        ////////}
        ////////bool uploadflag = false;
        ////////for (int i = 0; i < 15; i++)
        ////////{
        ////////    if ((FileNames[i] != null) && (FileNames[i].Length > 3))
        ////////    {
        ////////        uploadflag = true;
        ////////    }
        ////////}
        ////////if (uploadflag == false)
        ////////{
        ////////    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('please upload the file....');", true);
        ////////    return false;
        ////////}

        //if (ftpUploadFiles1.PostedFile != null)
        //{
        //    string chkname = "";
        //    chkname = System.IO.Path.GetFileName(ftpUploadFiles1.PostedFile.FileName);
        //    if (chkname != "")
        //    {


        //        if (ftpUploadFiles1.PostedFile.FileName.Length > upload_filelength)
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + ftpUploadFiles1.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload....');", true);
        //            return false;
        //        }
        //        if ((ftpUploadFiles1.PostedFile.ContentLength > 0) && (ftpUploadFiles1.PostedFile.ContentLength < UploadFileMaxSize))
        //        {
        //            //string fileExt = System.IO.Path.GetExtension(ftpUploadFiles1.PostedFile.FileName);
        //            if (objUnZipFile.CheckFileExtension(ftpUploadFiles1) == false)
        //            {
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only PDF,JPEG and JPG File Format is Allowed. Please check file " + ftpUploadFiles1.PostedFile.FileName + ".');", true);
        //                return false;
        //            }
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Discharge Summary File Size Less Than or Equal to " + Uploadinmb + " MB.');", true);
        //            return false;
        //        }
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload Discharge Summary File.');", true);
        //        return false;
        //    }
        //}
        //else
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload Discharge Summary File.');", true);
        //    return false;
        //}



        FileUpload[] fileControls = { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15 };
        //Upload file validation
        //Added by karthi on 28/04/2014 - upload video files
        for (int i = 0; i < 15; i++)
        {
            if (fileControls[i].PostedFile != null)
            {
                string chkname = System.IO.Path.GetFileName(fileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    //added by Karthick on 25-06-2015 - file upload validation same file name
                    for (int k = 0; k < 15; k++)
                    {
                        if (i != k && fileControls[k].PostedFile != null)
                        {
                            if (fileControls[i].PostedFile.FileName.ToLower().Equals(fileControls[k].PostedFile.FileName.ToLower()))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName contains " + fileControls[k].PostedFile.FileName + " dupliacte.');", true);
                                return false;
                            }
                        }
                    }
                    if (fileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + fileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload.');", true);
                        return false;
                    }
                    if ((fileControls[i].PostedFile.ContentLength > 0) && (fileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(fileControls[i].PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(fileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpeg and jpg File Format is Allowed. Please check file " + fileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);
                        return false;
                    }
                }
            }
        }

        //bool uploadflag = false;
        //for (int i = 0; i < 15; i++)
        //{
        //    if ((fileControls[i] != null) && (fileControls[i].PostedFile.ContentLength > 3))
        //    {
        //        uploadflag = true;
        //    }
        //}
        //if (uploadflag == false)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('please upload the file.');", true);
        //    return false;
        //}




        FileUpload[] VideofileControls = { FileVideo1, FileVideo2, FileVideo3, FileVideo4, FileVideo5 };

        //Added by karthi on 28/04/2014 - upload video files
        for (int i = 0; i < 5; i++)
        {
            if (VideofileControls[i].PostedFile != null)
            {
                string chkname = System.IO.Path.GetFileName(VideofileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    //added by Karthick on 25-06-2015 - file upload validation same file name
                    for (int k = 0; k < 5; k++)
                    {
                        if (i != k && VideofileControls[k].PostedFile != null)
                        {
                            if (VideofileControls[i].PostedFile.FileName.ToLower().Equals(VideofileControls[k].PostedFile.FileName.ToLower()))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName contains " + VideofileControls[k].PostedFile.FileName + " dupliacte.');", true);
                                return false;
                            }
                        }
                    }
                    if (VideofileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + VideofileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload.');", true);
                        return false;
                    }
                    if ((VideofileControls[i].PostedFile.ContentLength > 0) && (VideofileControls[i].PostedFile.ContentLength < VideoUploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(VideofileControls[i].PostedFile.FileName);
                        if (objUnZipFile.CheckVideoExtension(VideofileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only avi, flv, wmv, mp4, mkv, mpg and 3gp File Format is Allowed. Please check file " + VideofileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + VidUploadinmb + " MB.');", true);
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private void CustomizeLabelHeader(string TPACodeY)
    {
        try
        {
            objHelperBAL = new HelperBAL();
            if (objHelperBAL.GetYeshswiniTPACode(TPACodeY))
            {
                LblEmployer.Text = "Cooperative Society Name";

                //LblTokenVal.Text = "Membership Date [dd/MM/yyyy]";
                //LblFamilyType.Text = "Poverty Line<sup>*</sup>";
                //TBWEACECorporate.WatermarkText = "Enter Cooperative Society Name";
                //LblPackageH1.Text = "Treatment/Procedure Code & Package 1<sup>*</sup>";
                LblTpaid_H.Text = "Family Card No./Membership ID#";
                //TxtHisMandatory.Value = "Y";
                LblEmployee.Text = "Main Member Name";

                LblPayerId_H.Visible = false;
                TexTpaid.Visible = false;
                TR_Diff1.Visible = false;
                Lblempid.Visible = false;
                TextEmployeeId.Visible = false;

                TR3.Visible = false;
                TR4.Visible = false;
                TR5.Visible = false;
                TR6.Visible = false;

                TR8.Visible = false;
                TR9.Visible = false;
                TR10.Visible = false;
                TR11.Visible = false;
                TR12.Visible = false;
                TR13.Visible = false;
                TR14.Visible = false;
                TR15.Visible = false;

                TR_LabCharges.Visible = false;
                TR16.Visible = false;
                TR17.Visible = false;
                TR18.Visible = false;
                TR19.Visible = false;
                TR20.Visible = false;
                TR21.Visible = false;
                TR22.Visible = false;
                TR23.Visible = false;
                TR24.Visible = false;
                TR25.Visible = false;

                TR26.Visible = false;
                TR28.Visible = false;
                TR29.Visible = false;
                TR30.Visible = false;
                TR31.Visible = false;
                TR32.Visible = false;
                TR33.Visible = false;
                TR34.Visible = false;

                TR_Surgery_MiscCharges.Visible = false;

            }
        }
        finally
        {
            //objHelperBAL = null;
        }
    }

    private void CalculateTotal()
    {
        BtnSubmit.Attributes.Add("onclick", "javascript:return validate();");
        TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
        TextPatientPaid.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        TextBox163.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
        TextBox163.Attributes.Add("onpaste", "JavaScript:return false;");
        TextBox[] BillAmnt = new TextBox[] { BillAmnt1, BillAmnt2, BillAmnt3, BillAmnt4, BillAmnt5, BillAmnt6, BillAmnt7, BillAmnt8, BillAmnt9, BillAmnt10, BillAmnt11, BillAmnt12, BillAmnt13, BillAmnt14, BillAmnt15, BillAmnt16, BillAmnt17, BillAmnt18, BillAmnt19, BillAmnt20, BillAmnt21, BillAmnt22, BillAmnt23, BillAmnt24, BillAmnt25, BillAmnt26, BillAmnt27, BillAmnt28, BillAmnt29, BillAmnt30, BillAmnt31, BillAmnt32, BillAmnt33, BillAmnt34, BillAmnt35, BillAmnt36, BillAmnt37, BillAmnt38, BillAmnt39, BillAmnt40, BillAmnt41, BillAmnt42, BillAmnt43, BillAmnt44, BillAmnt45, BillAmnt46, BillAmnt47, BillAmnt48, BillAmnt49, BillAmnt50, BillAmnt51, BillAmnt52, BillAmnt53, BillAmnt54, BillAmnt55, BillAmnt56, BillAmnt57, BillAmnt58, BillAmnt60, BillAmnt61, BillAmnt62, BillAmnt63, BillAmnt64, BillAmnt65, BillAmnt66, BillAmnt67, BillAmnt68, BillAmnt69, BillAmnt70, BillAmnt71, BillAmnt72 };
        for (int i = 0; i < 71; i++)
        {
            BillAmnt[i].Attributes.Add("OnChange", "javascript:return calculate();");
            BillAmnt[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            BillAmnt[i].Attributes.Add("onpaste", "JavaScript:return false;");
        }
    }

    public void display()
    {
        objClaimBAL = new ClaimsBAL();
        DataTable odt = null;
        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;

        if ((refno.Length < 5) || (refno.Length > 31))
        {
            Session["msg"] = "In-Valid Ref id.";
        }
        else
        {
            try
            {
                odt = new DataTable();
                odt = objClaimBAL.getDisplayData(refno);
                GetPackageProcDetails("13DEMOH01536");
                string[] proCodes = { "BM001D"};
                BindpreAuthDocu();
                CreateInitialUploadTableFromDB(proCodes);
                GenerateUploadControls();
                string payercode = "";
                if (odt.Rows.Count > 0)
                {
                    CaseWithheld(refno);
                    DataRow odr = odt.Rows[0];
                    ViewState["TPANAME"] = odr["PR_TPA"].ToString();

                    //Added for pmjay
                    ViewState["TPACODE"] = odr["TPACODE"].ToString();
                    ViewState["treatingDoctorRegNo"] = odr["PATIENTID"].ToString();
                    ViewState["treatingDoctorName"] = odr["TREATDOCTOR"].ToString();
                    ViewState["treatingDoctorQualification"] = odr["TREATDOCTOR_DESIGN"].ToString();

                    LblPayerZone.Text = odr["TPAZONE"].ToString();
                    lblage.Text = odr["pr_age"].ToString();
                    lblsex.Text = odr["pr_sex"].ToString();
                    lblDateOfBirth.Text = odr["date_of_birth1"].ToString();
                    lbladdr.Text = odr["pr_add"].ToString();
                    LblVillage.Text = odr["VILLAGE"].ToString();
                    LblDistrict.Text = odr["DISTRICT"].ToString();
                    LblCity.Text = odr["CITY"].ToString();
                    LblPostalCode.Text = odr["POSTCODE"].ToString();
                    lblmobile.Text = odr["PR_MOBILE"].ToString();
                    hidTotalClaimAmount.Value = odr["CLAIMAPPAMOUNT"].ToString();

                    fillDoctorDetails();
                    if (odr["FirstPreAuthSubmit1"] != DBNull.Value)
                    {
                        lblFirstSubmitTime.Text = odr["FirstPreAuthSubmit1"].ToString();
                    }

                    TextPname.Text = odr["PR_NAME"].ToString();
                    TexTpaid.Text = odr["pr_tpaid"].ToString();
                    TextPholder.Text = odr["EMPLOYEENAME"].ToString();
                    LblHospital.Text = odr["HOSPNAME"].ToString();
                    TextEmployeeId.Text = odr["PR_CORPID"].ToString();
                    TextCorp.Text = odr["PR_CORP"].ToString();
                    TextIpop.Text = odr["IP_OPNO"].ToString();
                    TextPrincipalDiag.Text = odr["PDIAGNOSIS1"].ToString();
                    TextDiffDiag.Text = odr["PDIAGNOSIS2"].ToString();
                    TextPolicyno.Text = odr["pr_polno"].ToString();
                    TextPholder.Text = odr["EMPLOYEENAME"].ToString();
                    txtToDate.Value = odr["DDATE"].ToString();
                    //txtFollowUpDate.Value = odr["followupdate"].ToString();

                    CultureInfo culture = new CultureInfo("ru-RU");
                    string admdate = odr["ADATE"].ToString().Trim();
                    DateTime dt = Convert.ToDateTime(admdate);
                    admdate = dt.ToString("dd/MM/yyyy");
                    lbladmittime.Text = admdate;

                    //CultureInfo culture = new CultureInfo("ru-RU");
                    string ddate = odr["DDATE"].ToString().Trim();
                    dt = Convert.ToDateTime(ddate);
                    ddate = dt.ToString("dd/MM/yyyy");
                    txtToDate.Value = ddate;

                    if (odr["followupdate"] != DBNull.Value && !string.IsNullOrWhiteSpace(odr["followupdate"].ToString()))
                    {
                        if (DateTime.TryParse(odr["followupdate"].ToString().Trim(), out dt))
                        {
                            // Check if date is not the default DateTime.MinValue (i.e., 01/01/0001)
                            if (dt != DateTime.MinValue)
                            {
                                string fdate = dt.ToString("dd/MM/yyyy");
                                txtFollowUpDate.Value = fdate;
                            }
                            else
                            {
                                txtFollowUpDate.Value = "";
                            }
                        }
                        else
                        {
                            txtFollowUpDate.Value = "";
                        }
                    }
                    else
                    {
                        txtFollowUpDate.Value = "";
                    }


                    //lbladmittime.Text = odr["ADATE"].ToString();
                    lblpreauthamt.Text = odr["TOTALAPPAMOUNT"].ToString();
                    hidpreauthamt.Value = odr["TOTALAPPAMOUNT"].ToString();
                    lblpreauth.Text = odr["PREAUTHSTATUS"].ToString();
                    NK48RefNo.Text = odr["NK48BeneficiaryRefNo"].ToString();

                    //Added by Nithya on 24/11/2014 - enrolment type
                    if (!String.IsNullOrEmpty(odr["EnrolmentType"].ToString()))
                    {
                        lblEnrolmentTypeDesc.Text = Convert.ToString(odr["EnrolementTypeDescDisp"]).Trim();
                        hidEnrolmentType.Value = Convert.ToString(odr["EnrolmentType"]).Trim();
                    }
                    else
                    {
                        lblEnrolmentTypeDesc.Text = "None";
                        hidEnrolmentType.Value = "0";
                    }
                    //Added by Karthick Aadhar Card No on 19/01/2015
                    //LblAadharCardNo.Text = odr["AADHAR_CARD_NO"].ToString();

                    //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                    lblAadhaarSeeding.Text = odr["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                    hidAadhaarSeeding.Value = Convert.ToString(odr["AADHAARSEEDING"]).Trim();

                    lnkCommteAppFile.Text = odr["CommiteAppFile"].ToString();
                    if (lnkCommteAppFile.Text.Length > 3)
                    {
                        TR_CommteAppFile.Visible = true;
                    }
                    payercode = odr["TPACODE"].ToString();
                    ClaimsRowVisibleMAster(payercode);
                    CustomizeLabelText(payercode);


                    //AutoCompleteExtender1.ContextKey = "H|" + payercode;
                    //AutoCompleteExtender4.ContextKey = "H|" + payercode;
                    //AutoCompleteExtender10.ContextKey = "H|" + payercode;
                    //AutoCompleteExtender11.ContextKey = "H|" + payercode;
                    //AutoCompleteExtender12.ContextKey = "H|" + payercode;



                    AutoCompleteExtender1.ContextKey = "H|" + payercode + "|" + HyperLinkRefNo.Text;
                    AutoCompleteExtender4.ContextKey = "H|" + payercode + "|" + HyperLinkRefNo.Text;
                    AutoCompleteExtender10.ContextKey = "H|" + payercode + "|" + HyperLinkRefNo.Text;
                    AutoCompleteExtender11.ContextKey = "H|" + payercode + "|" + HyperLinkRefNo.Text;
                    AutoCompleteExtender12.ContextKey = "H|" + payercode + "|" + HyperLinkRefNo.Text;

                    AutoCompleteExtender13.ContextKey = "H|" + payercode + "|" + HyperLinkRefNo.Text;
                    AutoCompleteExtender14.ContextKey = "H|" + payercode + "|" + HyperLinkRefNo.Text;
                    AutoCompleteExtender15.ContextKey = "H|" + payercode + "|" + HyperLinkRefNo.Text;
                    AutoCompleteExtender16.ContextKey = "H|" + payercode + "|" + HyperLinkRefNo.Text;
                    AutoCompleteExtender17.ContextKey = "H|" + payercode + "|" + HyperLinkRefNo.Text;

                    TxtPackage.Text = odr["PACKAGE_PRO"].ToString();
                    TxtPackage1.Text = odr["PACKAGE_PROC2"].ToString();
                    TxtPackage2.Text = odr["PACKAGE_PROC3"].ToString();
                    TxtPackage3.Text = odr["PACKAGE_PROC4"].ToString();
                    TxtPackage4.Text = odr["PACKAGE_PROC5"].ToString();

                    TxtPackage5.Text = odr["PACKAGE_PROC6"].ToString();
                    TxtPackage6.Text = odr["PACKAGE_PROC7"].ToString();
                    TxtPackage7.Text = odr["PACKAGE_PROC8"].ToString();
                    TxtPackage8.Text = odr["PACKAGE_PROC9"].ToString();
                    TxtPackage9.Text = odr["PACKAGE_PROC10"].ToString();


                    DdlPackageRate.Items.Insert(0, odr["PACKAGE_RATE"].ToString());
                    DdlPackageRat1.Items.Insert(0, odr["PACKAGE_RATE2"].ToString());
                    DdlPackageRat2.Items.Insert(0, odr["PACKAGE_RATE3"].ToString());
                    DdlPackageRat3.Items.Insert(0, odr["PACKAGE_RATE4"].ToString());
                    DdlPackageRat4.Items.Insert(0, odr["PACKAGE_RATE5"].ToString());

                    DdlPackageRat5.Items.Insert(0, odr["PACKAGE_RATE6"].ToString());
                    DdlPackageRat6.Items.Insert(0, odr["PACKAGE_RATE7"].ToString());
                    DdlPackageRat7.Items.Insert(0, odr["PACKAGE_RATE8"].ToString());
                    DdlPackageRat8.Items.Insert(0, odr["PACKAGE_RATE9"].ToString());
                    DdlPackageRat9.Items.Insert(0, odr["PACKAGE_RATE10"].ToString());

                    TxtSelrate.Value = odr["PACKAGE_RATE"].ToString();
                    TxtSelrate1.Value = odr["PACKAGE_RATE2"].ToString();
                    TxtSelrate2.Value = odr["PACKAGE_RATE3"].ToString();
                    TxtSelrate3.Value = odr["PACKAGE_RATE4"].ToString();
                    TxtSelrate4.Value = odr["PACKAGE_RATE5"].ToString();

                    TxtSelrate5.Value = odr["PACKAGE_RATE6"].ToString();
                    TxtSelrate6.Value = odr["PACKAGE_RATE7"].ToString();
                    TxtSelrate7.Value = odr["PACKAGE_RATE8"].ToString();
                    TxtSelrate8.Value = odr["PACKAGE_RATE9"].ToString();
                    TxtSelrate9.Value = odr["PACKAGE_RATE10"].ToString();


                    string noofstayhdn1 = odr["PACKAGE_PRO_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage.Text.Trim());
                    string[] noofstaycount1 = noofstayhdn1.Split('|');
                    txtPackage_Count.DataSource = noofstaycount1;
                    txtPackage_Count.DataBind();
                    hidPackage_NoofStay_Count.Value = noofstayhdn1;
                    if (txtPackage_Count.Items.FindByValue(odr["PACKAGE_PRO_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage_Count.Items.FindByValue(odr["PACKAGE_PRO_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay.Value = odr["PACKAGE_PRO_NOOFSTAY"].ToString();
                    }
                    lblPackage_SubTotal.Text = odr["PACKAGE_PRO_SUB_TOTAL"].ToString();
                    hidPackage_NoofStay.Value = odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString();
                    if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage_Count.Enabled = false;
                    }

                    string noofstayhdn2 = odr["PACKAGE_PROC2_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstaycount2 = noofstayhdn2.Split('|');
                    txtPackage1_Count.DataSource = noofstaycount2;
                    txtPackage1_Count.DataBind();
                    hidPackage1_NoofStay_Count.Value = noofstayhdn2;
                    if (txtPackage1_Count.Items.FindByValue(odr["PACKAGE_PROC2_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage1_Count.Items.FindByValue(odr["PACKAGE_PROC2_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay1.Value = odr["PACKAGE_PROC2_NOOFSTAY"].ToString();
                    }
                    lblPackage1_SubTotal.Text = odr["PACKAGE_PROC2_SUB_TOTAL"].ToString();
                    hidPackage1_NoofStay.Value = odr["PACKAGE_PROC2_NOOFSTAY_FLAG"].ToString();
                    if (odr["PACKAGE_PROC2_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage1_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage1_Count.Enabled = false;
                    }

                    string noofstayhdn3 = odr["PACKAGE_PROC3_NOOFSTAY_COUNT"].ToString(); //objdal.Getnoofstay(TxtPackage2.Text.Trim());
                    string[] noofstaycount3 = noofstayhdn3.Split('|');
                    txtPackage2_Count.DataSource = noofstaycount3;
                    txtPackage2_Count.DataBind();

                    hidPackage2_NoofStay_Count.Value = noofstayhdn3;
                    if (txtPackage2_Count.Items.FindByValue(odr["PACKAGE_PROC3_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage2_Count.Items.FindByValue(odr["PACKAGE_PROC3_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay2.Value = odr["PACKAGE_PROC3_NOOFSTAY"].ToString();
                    }
                    lblPackage2_SubTotal.Text = odr["PACKAGE_PROC3_SUB_TOTAL"].ToString();
                    hidPackage2_NoofStay.Value = odr["PACKAGE_PROC3_NOOFSTAY_FLAG"].ToString();
                    if (odr["PACKAGE_PROC3_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage2_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage2_Count.Enabled = false;
                    }

                    string noofstayhdn4 = odr["PACKAGE_PROC4_NOOFSTAY_COUNT"].ToString(); //objdal.Getnoofstay(TxtPackage3.Text.Trim());
                    string[] noofstaycount4 = noofstayhdn4.Split('|');
                    txtPackage3_Count.DataSource = noofstaycount4;
                    txtPackage3_Count.DataBind();
                    hidPackage3_NoofStay_Count.Value = noofstayhdn4;

                    if (txtPackage3_Count.Items.FindByValue(odr["PACKAGE_PROC4_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage3_Count.Items.FindByValue(odr["PACKAGE_PROC4_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay3.Value = odr["PACKAGE_PROC4_NOOFSTAY"].ToString();
                    }
                    lblPackage3_SubTotal.Text = odr["PACKAGE_PROC4_SUB_TOTAL"].ToString();
                    hidPackage3_NoofStay.Value = odr["PACKAGE_PROC4_NOOFSTAY_FLAG"].ToString();
                    if (odr["PACKAGE_PROC4_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage3_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage3_Count.Enabled = false;
                    }

                    string noofstayhdn5 = odr["PACKAGE_PROC5_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage4.Text.Trim());
                    string[] noofstaycount5 = noofstayhdn5.Split('|');
                    txtPackage4_Count.DataSource = noofstaycount5;
                    txtPackage4_Count.DataBind();
                    hidPackage4_NoofStay_Count.Value = noofstayhdn5;
                    if (txtPackage4_Count.Items.FindByValue(odr["PACKAGE_PROC5_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage4_Count.Items.FindByValue(odr["PACKAGE_PROC5_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay4.Value = odr["PACKAGE_PROC5_NOOFSTAY"].ToString();
                    }
                    lblPackage4_SubTotal.Text = odr["PACKAGE_PROC5_SUB_TOTAL"].ToString();
                    hidPackage4_NoofStay.Value = odr["PACKAGE_PROC5_NOOFSTAY_FLAG"].ToString();
                    if (odr["PACKAGE_PROC5_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage4_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage4_Count.Enabled = false;
                    }

                    string noofstayhdn6 = odr["PACKAGE_PROC6_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage4.Text.Trim());
                    string[] noofstaycount6 = noofstayhdn6.Split('|');
                    txtPackage5_Count.DataSource = noofstaycount6;
                    txtPackage5_Count.DataBind();
                    hidPackage5_NoofStay_Count.Value = noofstayhdn6;
                    if (txtPackage5_Count.Items.FindByValue(odr["PACKAGE_PROC6_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage5_Count.Items.FindByValue(odr["PACKAGE_PROC6_NOOFSTAY"].ToString()).Selected = true;
                    }
                    lblPackage5_SubTotal.Text = odr["PACKAGE_PROC6_SUB_TOTAL"].ToString();
                    hidPackage5_NoofStay.Value = odr["PACKAGE_PROC6_NOOFSTAY_FLAG"].ToString();
                    if (odr["PACKAGE_PROC6_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage5_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage5_Count.Enabled = false;
                    }

                    string noofstayhdn7 = odr["PACKAGE_PROC7_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage4.Text.Trim());
                    string[] noofstaycount7 = noofstayhdn7.Split('|');
                    txtPackage6_Count.DataSource = noofstaycount7;
                    txtPackage6_Count.DataBind();
                    hidPackage6_NoofStay_Count.Value = noofstayhdn7;
                    if (txtPackage6_Count.Items.FindByValue(odr["PACKAGE_PROC7_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage6_Count.Items.FindByValue(odr["PACKAGE_PROC7_NOOFSTAY"].ToString()).Selected = true;
                    }
                    lblPackage6_SubTotal.Text = odr["PACKAGE_PROC7_SUB_TOTAL"].ToString();
                    hidPackage6_NoofStay.Value = odr["PACKAGE_PROC7_NOOFSTAY_FLAG"].ToString();
                    if (odr["PACKAGE_PROC7_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage6_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage6_Count.Enabled = false;
                    }

                    string noofstayhdn8 = odr["PACKAGE_PROC8_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage4.Text.Trim());
                    string[] noofstaycount8 = noofstayhdn8.Split('|');
                    txtPackage7_Count.DataSource = noofstaycount8;
                    txtPackage7_Count.DataBind();
                    hidPackage7_NoofStay_Count.Value = noofstayhdn8;
                    if (txtPackage7_Count.Items.FindByValue(odr["PACKAGE_PROC8_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage7_Count.Items.FindByValue(odr["PACKAGE_PROC8_NOOFSTAY"].ToString()).Selected = true;
                    }
                    lblPackage7_SubTotal.Text = odr["PACKAGE_PROC8_SUB_TOTAL"].ToString();
                    hidPackage7_NoofStay.Value = odr["PACKAGE_PROC8_NOOFSTAY_FLAG"].ToString();
                    if (odr["PACKAGE_PROC8_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage7_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage7_Count.Enabled = false;
                    }

                    string noofstayhdn9 = odr["PACKAGE_PROC9_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage4.Text.Trim());
                    string[] noofstaycount9 = noofstayhdn9.Split('|');
                    txtPackage8_Count.DataSource = noofstaycount9;
                    txtPackage8_Count.DataBind();
                    hidPackage8_NoofStay_Count.Value = noofstayhdn9;
                    if (txtPackage8_Count.Items.FindByValue(odr["PACKAGE_PROC9_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage8_Count.Items.FindByValue(odr["PACKAGE_PROC9_NOOFSTAY"].ToString()).Selected = true;
                    }
                    lblPackage8_SubTotal.Text = odr["PACKAGE_PROC9_SUB_TOTAL"].ToString();
                    hidPackage8_NoofStay.Value = odr["PACKAGE_PROC9_NOOFSTAY_FLAG"].ToString();
                    if (odr["PACKAGE_PROC9_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage8_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage8_Count.Enabled = false;
                    }

                    string noofstayhdn10 = odr["PACKAGE_PROC10_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage4.Text.Trim());
                    string[] noofstaycount10 = noofstayhdn10.Split('|');
                    txtPackage9_Count.DataSource = noofstaycount10;
                    txtPackage9_Count.DataBind();
                    hidPackage9_NoofStay_Count.Value = noofstayhdn10;
                    if (txtPackage9_Count.Items.FindByValue(odr["PACKAGE_PROC10_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage9_Count.Items.FindByValue(odr["PACKAGE_PROC10_NOOFSTAY"].ToString()).Selected = true;
                    }
                    lblPackage9_SubTotal.Text = odr["PACKAGE_PROC10_SUB_TOTAL"].ToString();
                    hidPackage9_NoofStay.Value = odr["PACKAGE_PROC10_NOOFSTAY_FLAG"].ToString();
                    if (odr["PACKAGE_PROC10_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage9_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage9_Count.Enabled = false;
                    }



                    double totalPackageRate = 0;
                    //DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4 };
                    DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat7, DdlPackageRat8, DdlPackageRat9 };
                    for (int i = 0; i < ddlpackgeRate.Length; i++)
                    {
                        totalPackageRate += ddlpackgeRate[i].SelectedValue != "" ? Convert.ToDouble(ddlpackgeRate[i].SelectedValue) : 0;
                    }
                    txttcost.Value = Convert.ToString(totalPackageRate);
                  //  Page.ClientScript.RegisterStartupScript(this.GetType(), "calScript", "CalculateTrCost();", true);



                    bool isStay = false;
                    //HtmlInputHidden[] hidStay = new HtmlInputHidden[] { hidPackage_NoofStay, hidPackage1_NoofStay, hidPackage2_NoofStay, hidPackage3_NoofStay, hidPackage4_NoofStay };
                    HtmlInputHidden[] hidStay = new HtmlInputHidden[] { hidPackage_NoofStay, hidPackage1_NoofStay, hidPackage2_NoofStay, hidPackage3_NoofStay, hidPackage4_NoofStay, hidPackage5_NoofStay, hidPackage6_NoofStay, hidPackage7_NoofStay, hidPackage8_NoofStay, hidPackage9_NoofStay };
                    for (int i = 0; i < hidStay.Length; i++)
                    {
                        if (hidStay[i].Value.ToLower().Trim().Equals("yes"))
                        {
                            isStay = true;
                        }
                    }
                    if (isStay == true)
                    {
                        optHighendDrug.Enabled = true;
                        OptInvestigation.Enabled = true;
                    }
                    else
                    {
                        optHighendDrug.Enabled = false;
                        OptInvestigation.Enabled = false;
                    }

                    //TxtDocName1.Text = odr["treatdoctor"].ToString();
                    //if (ddlDocDesign1.Items.FindByText(odr["TREATDOCTOR_DESIGN"].ToString()) != null)
                    //{
                    //    ddlDocDesign1.ClearSelection();
                    //    ddlDocDesign1.Items.FindByText(odr["TREATDOCTOR_DESIGN"].ToString()).Selected = true;
                    //}
                    //txtregno1.Value = odr["PATIENTID"].ToString();
                    //txtdphone1.Value = odr["docphnno"].ToString();

                    //TxtDocName2.Text = odr["TREATDOCTOR2"].ToString();
                    //if (ddlDocDesign2.Items.FindByText(odr["TREATDOCTOR_DESIGN2"].ToString()) != null)
                    //{
                    //    ddlDocDesign2.ClearSelection();
                    //    ddlDocDesign2.Items.FindByText(odr["TREATDOCTOR_DESIGN2"].ToString()).Selected = true;
                    //}
                    //txtregno2.Value = odr["DOCREGNO2"].ToString();
                    //txtdphone2.Value = odr["DOCPHNNO2"].ToString();

                    //TxtDocName3.Text = odr["TREATDOCTOR3"].ToString();
                    //if (ddlDocDesign3.Items.FindByText(odr["TREATDOCTOR_DESIGN3"].ToString()) != null)
                    //{
                    //    ddlDocDesign3.ClearSelection();
                    //    ddlDocDesign3.Items.FindByText(odr["TREATDOCTOR_DESIGN3"].ToString()).Selected = true;
                    //}
                    //txtregno3.Value = odr["DOCREGNO3"].ToString();
                    //txtdphone3.Value = odr["DOCPHNNO3"].ToString();

                    decimal result = 0;
                    decimal totpkgRate = 0;
                    if (Decimal.TryParse(odr["PACKAGE_RATE"].ToString(), out result))
                    {
                        totpkgRate += result;
                        TxtSelrate.Value = Convert.ToString(result);
                    }
                    if (Decimal.TryParse(odr["PACKAGE_RATE2"].ToString(), out result))
                    {
                        totpkgRate += result;
                        TxtSelrate1.Value = Convert.ToString(result);
                    }
                    if (Decimal.TryParse(odr["PACKAGE_RATE3"].ToString(), out result))
                    {
                        totpkgRate += result;
                        TxtSelrate2.Value = Convert.ToString(result);
                    }
                    if (Decimal.TryParse(odr["PACKAGE_RATE4"].ToString(), out result))
                    {
                        totpkgRate += result;
                        TxtSelrate3.Value = Convert.ToString(result);
                    }
                    if (Decimal.TryParse(odr["PACKAGE_RATE5"].ToString(), out result))
                    {
                        totpkgRate += result;
                        TxtSelrate4.Value = Convert.ToString(result);
                    }
                    if (Decimal.TryParse(odr["PACKAGE_RATE6"].ToString(), out result))
                    {
                        totpkgRate += result;
                        TxtSelrate5.Value = Convert.ToString(result);
                    }
                    if (Decimal.TryParse(odr["PACKAGE_RATE7"].ToString(), out result))
                    {
                        totpkgRate += result;
                        TxtSelrate6.Value = Convert.ToString(result);
                    }
                    if (Decimal.TryParse(odr["PACKAGE_RATE8"].ToString(), out result))
                    {
                        totpkgRate += result;
                        TxtSelrate7.Value = Convert.ToString(result);
                    }
                    if (Decimal.TryParse(odr["PACKAGE_RATE9"].ToString(), out result))
                    {
                        totpkgRate += result;
                        TxtSelrate8.Value = Convert.ToString(result);
                    }
                    if (Decimal.TryParse(odr["PACKAGE_RATE10"].ToString(), out result))
                    {
                        totpkgRate += result;
                        TxtSelrate9.Value = Convert.ToString(result);
                    }
                    TextBox164.Text = Convert.ToString(totpkgRate);

                }

                CustomizeLabelHeader(payercode); // Customized Labels
            }
            catch (ThreadAbortException ex)
            {
            }
            catch (HttpException ex)
            {
                appErr.Err_Log_Write("display() ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
            }
            catch (Exception ex)
            {
                appErr.Err_Log_Write("display() ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
            }
            finally
            {
                if (odt != null) odt.Dispose();
                objClaimBAL = null;
            }
        }
    }

    private bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }

    private void CustomizeLabelText(string TPACodeY)
    {
        objWebFormMasterBAL = new WebFormMasterBAL();
        objLabelTextMasterBAL = new LabelTextMasterBAL();

        string formid = objWebFormMasterBAL.GetFormID("ClaimSubmit.aspx", "CGHS");
        if (formid.Length > 3)
        {
            string cachkey = "LabelText_" + formid + "_" + TPACodeY;
            if (HttpRuntime.Cache[cachkey] == null)
            {
                objLabelTextMasterBAL.GetLabelTextCache(formid, TPACodeY);
            }
            DataTable dt = (DataTable)HttpRuntime.Cache[cachkey];
            if (dt.Rows.Count > 0)
            {

                foreach (Control ctrl in this.Page.Controls)
                {
                    if (ctrl is HtmlForm)
                    {
                        foreach (Control ctrl1 in ctrl.Controls)
                        {
                            if (ctrl1 is Label)
                            {
                                DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl1.ID + "'");
                                if (dr.Length > 0)
                                {
                                    DataRow row = dr[0];
                                    ((Label)(ctrl1)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                }
                            }
                            else if (ctrl1 is HtmlTableRow)
                            {
                                foreach (Control ctrl2 in ctrl1.Controls)
                                {
                                    if (ctrl2 is HtmlTableCell)
                                    {
                                        foreach (Control ctrl3 in ctrl2.Controls)
                                        {
                                            if (ctrl3 is Label)
                                            {
                                                DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl3.ID + "'");
                                                if (dr.Length > 0)
                                                {
                                                    DataRow row = dr[0];
                                                    ((Label)(ctrl3)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                            else if (ctrl1 is UpdatePanel)
                            {
                                foreach (Control ctrl2 in ctrl1.Controls)
                                {
                                    if (ctrl2 is Control)
                                    {
                                        foreach (Control ctrl3 in ctrl2.Controls)
                                        {
                                            if (ctrl3 is HtmlTableRow)
                                            {
                                                foreach (Control ctrl4 in ctrl3.Controls)
                                                {
                                                    if (ctrl4 is HtmlTableCell)
                                                    {
                                                        foreach (Control ctrl5 in ctrl4.Controls)
                                                        {
                                                            if (ctrl5 is Label)
                                                            {
                                                                DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl5.ID + "'");
                                                                if (dr.Length > 0)
                                                                {
                                                                    DataRow row = dr[0];
                                                                    ((Label)(ctrl5)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                            }
                        }

                    }
                }
            }
        }

    }

    public void CaseWithheld(string refno)
    {

        /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/
        string ID = "";
        string locked = "";
        string userrole = Convert.ToString(Session["userRole"]);
        PreAuthBAL objpreAuth = new PreAuthBAL();
        DataTable dtref = new DataTable();
        dtref = objpreAuth.RefNoExists(refno);
        if (dtref.Rows.Count > 0)
        {
            ID = dtref.Rows[0]["REFNO"].ToString();
            locked = dtref.Rows[0]["LOCKEDBY"].ToString();
        }
        if (ID.Length > 3)
        {
            BtnSubmit.Visible = false;
            //btnedit.Visible = false;

            LblLockedBy.Text = " Case Withheld ";
        }
        string CaseRefno = "";
        DataTable dtCaseHist = new DataTable();
        dtCaseHist = objpreAuth.CaseWithHeldExists(refno);
        if (dtCaseHist.Rows.Count > 0)
        {
            CaseRefno = dtCaseHist.Rows[0]["REFNO"].ToString();
        }
        if (CaseRefno.Length > 3)
        {
            btnCaseWithHeld.Visible = true;
        }
        if (userrole.Equals("PayerCoordinator"))
        {
            btnCaseWithHeld.Visible = true;
            BtnSubmit.Visible = false;
        }
        else
        {
            btnCaseWithHeld.Visible = false;
        }

    }

    private void ClaimsRowVisibleMAster(string TPACodeY)
    {
        try
        {
            objClaimBillCustomization = new ClaimBillCustomizationMsaterBAL();
            DataTable dt = new DataTable();
            string cachkey = "ClaimsRowVisible " + "_" + TPACodeY;
            //if (Cache[cachkey] == null)
            //{
            dt = objClaimBillCustomization.FillClaimsCustMasterGrid(TPACodeY);
            Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            //}
            dt = (DataTable)HttpRuntime.Cache[cachkey];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dRow in dt.Rows)
                {
                    foreach (HtmlTableRow tRows in Service.Rows)
                    {
                        if (tRows.ID == dRow["RowId"].ToString())
                        {
                            tRows.Style.Add("display", "none");
                        }
                    }
                    foreach (HtmlTableRow tRows in MiscService.Rows)
                    {
                        if (tRows.ID == dRow["RowId"].ToString())
                        {
                            tRows.Style.Add("display", "none");
                        }
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", filename);   //added by Karthick on 6-11-2014 - file upload download
        if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
            }
            else
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist.');", true);
        }
    }
    #endregion


    #region phase 2
    private void GetPackageProcDetails(string refno)
    {
        DataSet ds = new DataSet();
        try
        {
            string json = objModel_Common.PackageProcDetails(refno);


            if (!string.IsNullOrEmpty(json))
            {
                ds = objCommon.ConvertJsonToDataSet(json);
                if (ds.Tables[1].Rows.Count > 0)
                {
                    DataTable dtpackage = ds.Tables[1];


                    string[] proCodes = dtpackage
                        .AsEnumerable()
                        .Select(row => row["ProcedureCode"].ToString())
                        .ToArray();
                    //CreateInitialUploadTableFromDB(proCodes);
                    //GenerateUploadControls();
                    // Optional: use the array here if needed
                    // Example: string allCodes = string.Join(", ", proCodes);

                    GridViewPackageDetails.DataSource = dtpackage;
                    GridViewPackageDetails.DataBind();
                }


                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dtdoctor = new DataTable();
                    dtdoctor = ds.Tables[0];
                    GridViewDoctorDetails.DataSource = dtdoctor;
                    GridViewDoctorDetails.DataBind();
                }

            }
        }
        catch (HttpException ex)
        {
            Err_Text = ex.ToString();
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write(" Network Connectivity ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");

        }
        catch (System.Data.Common.DbException ex)
        {
            Err_Text = ex.ToString();
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write(ex.ToString() + " There seems to be Database Exception problem. Please Inform the IT Team !!");
        }
        catch (Exception ex)
        {
            Err_Text = ex.ToString();
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an Exception. Please Inform the IT Team  !!");
        }

    }
    private DataTable UploadTable
    {
        get
        {
            if (Session["UploadTable"] == null)
            {
                Session["UploadTable"] = CreateInitialUploadTableFromDB();
            }
            return (DataTable)Session["UploadTable"];
        }
        set
        {
            Session["UploadTable"] = value;
        }
    }


    private DataTable CreateInitialUploadTableFromDB()
    {
        DataTable dt = new DataTable();
        try
        {
            dt.Columns.Add("SNo", typeof(int));
            dt.Columns.Add("Procode", typeof(string));
            dt.Columns.Add("Procedure_description", typeof(string));
            dt.Columns.Add("DocumentType", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("Remark", typeof(string));

            string proCode = "BM001D";
            string Level = "Post";
            string[] proCodes = { "BM001D", "BM002D", "BM003D" };
            string combinedProCodes = string.Join(",", proCodes);

            string response = objTMS_Member.GetMandatoryDocu(combinedProCodes, Level);
            DataTable sourceDt = objCommon.ConvertJsonToDataTable(response);

            int index = 1;
            foreach (DataRow row in sourceDt.Rows)
            {
                DataRow dr = dt.NewRow();
                dr["SNo"] = index++;
                dr["Procode"] = row["Proc_Code"].ToString();
                dr["Procedure_description"] = row["PROCEDURE_DESCRIPTION"].ToString();
                dr["DocumentType"] = row["DocumentType"].ToString();
                dr["FileName"] = "";
                dr["Remark"] = "";
                dt.Rows.Add(dr);
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
        }
        return dt;
    }

    private DataTable CreateInitialUploadTableFromDB(string[] procudreCodes)
    {
        DataTable dt = new DataTable();
        try
        {
            dt.Columns.Add("SNo", typeof(int));
            dt.Columns.Add("Procode", typeof(string));
            dt.Columns.Add("Procedure_description", typeof(string));
            dt.Columns.Add("DocumentType", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("Remark", typeof(string));

            //string proCode = "BM001D";
            string Level = "Post";
            string[] proCodes = procudreCodes;
            string combinedProCodes = string.Join(",", proCodes);

            string response = objTMS_Member.GetMandatoryDocu(combinedProCodes, Level);
            DataTable sourceDt = objCommon.ConvertJsonToDataTable(response);

            int index = 1;
            foreach (DataRow row in sourceDt.Rows)
            {
                DataRow dr = dt.NewRow();
                dr["SNo"] = index++;
                dr["Procode"] = row["Proc_Code"].ToString();
                dr["Procedure_description"] = row["PROCEDURE_DESCRIPTION"].ToString();
                dr["DocumentType"] = row["DocumentType"].ToString();
                dr["FileName"] = "";
                dr["Remark"] = "";
                dt.Rows.Add(dr);
            }
            Session["UploadTable"] = dt;
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
        }
        return dt;
    }
    private void GenerateUploadControls()
    {
        try
        {
            phUploads.Controls.Clear();
            DataTable dt = Session["UploadTable"] as DataTable;
            if (dt == null) return;

            foreach (DataRow row in dt.Rows)
            {
                string sno = row["SNo"].ToString();
                string docName = row["DocumentType"].ToString();
                string Proc_Code = row["Procode"].ToString();
                string Procedure_description = row["Procedure_description"].ToString();
                string fileName = row["FileName"].ToString();
                string remark = row["Remark"].ToString();
                string asyncId = "async_" + sno;

                // Outer Card Panel
                Panel cardPanel = new Panel { CssClass = "card shadow-sm border border-primary mb-3" };

                // Card Body Panel
                Panel cardBody = new Panel { CssClass = "card-body p-3" };

                // Row Panel
                Panel rowPanel = new Panel { CssClass = "row g-3 align-items-center" };

                // Serial Number Column
                Panel snoCol = new Panel
                {
                    CssClass = "col-md-1 text-center"
                };
                //snoCol.Style["display"] = "none";
                Label lblSno = new Label
                {
                    Text = sno,
                    CssClass = "badge btn-primary rounded-pill px-3 py-2",
                    //  Visible = false
                };
                snoCol.Controls.Add(lblSno);


                Panel proCodeCol = new Panel
                {
                    CssClass = "col-md-1 text-center"
                };

                Label lblproCode = new Label
                {
                    Text = Proc_Code,
                    ToolTip = Procedure_description,
                    CssClass = "badge btn-primary rounded-pill px-3 py-2",

                };
                proCodeCol.Controls.Add(lblproCode);

                // Document Type Column
                Panel docCol = new Panel { CssClass = "col-md-2" };

                // Wrap in a div to apply text-truncate styling correctly
                Panel truncateWrapper = new Panel
                {
                    CssClass = "text-truncate fw-bold form-label small",
                    ToolTip = docName,
                    Width = Unit.Percentage(100)
                };

                // Set cursor style after initialization
                truncateWrapper.Style["cursor"] = "pointer";
                // Set truncated display text with ":"
                Label lblDoc = new Label
                {
                    Text = docName + ":", // Text shown with truncation
                    ToolTip = docName     // Full name on hover
                };

                truncateWrapper.Controls.Add(lblDoc);
                docCol.Controls.Add(truncateWrapper);


                // Async File Upload Column
                Panel uploadCol = new Panel { CssClass = "col-md-2" };
                AjaxControlToolkit.AsyncFileUpload asyncUpload = new AjaxControlToolkit.AsyncFileUpload
                {
                    ID = asyncId,
                    ClientIDMode = ClientIDMode.AutoID,
                    CssClass = "custom-async-upload form-label small",
                    Width = Unit.Percentage(100),
                    UploaderStyle = AjaxControlToolkit.AsyncFileUpload.UploaderStyleEnum.Traditional,
                    ThrobberID = "pnlPopup",
                    OnClientUploadComplete = "UploadButtonClick"
                };
                asyncUpload.UploadedComplete += new EventHandler<AjaxControlToolkit.AsyncFileUploadEventArgs>(AsyncUpload_UploadedComplete);
                uploadCol.Controls.Add(asyncUpload);

                // File Name Display Column
                Panel fileNameCol = new Panel { CssClass = "col-md-3" };

                // 1. Create the LinkButton
                LinkButton lbtnFile = new LinkButton
                {
                    ID = "lbtnFile_" + sno,
                    Text = string.IsNullOrEmpty(fileName) ? "(No file)" : fileName,
                    ToolTip = string.IsNullOrEmpty(fileName) ? "" : fileName,
                    CssClass = string.IsNullOrEmpty(fileName)
           ? "text-truncate fw-bold form-label small text-decoration-underline text-muted"
           : "text-truncate fw-bold form-label small text-decoration-underline text-primary p-0",
                    CommandArgument = sno,
                    CommandName = "OpenFile",
                    CausesValidation = false,
                    EnableViewState = true,
                    ClientIDMode = ClientIDMode.AutoID
                };

                // Add click event
                lbtnFile.Click += new EventHandler(lbtnFile_Click);

                // Add to placeholder first
                phUploads.Controls.Add(lbtnFile);

                // Register PostBackTrigger AFTER the control is added
                //ScriptManager sm = ScriptManager.GetCurrent(this.Page);
                //if (sm != null)
                //{
                //    PostBackTrigger trigger = new PostBackTrigger
                //    {
                //        ControlID = lbtnFile.ID
                //    };

                //    // Avoid duplicates
                //    if (!updFileUpload.Triggers.OfType<PostBackTrigger>().Any(t => t.ControlID == lbtnFile.ID))
                //    {
                //        updFileUpload.Triggers.Add(trigger);
                //    }
                //}

                Label lblFileSize = new Label
                {
                    ID = "lblFileSize_" + sno,
                    CssClass = "ms-2 text-secondary text-truncate form-label small",
                    Text = GetReadableFileSize(fileName) // Helper method shown below
                };

                // Add both controls
                fileNameCol.Controls.Add(lbtnFile);
                fileNameCol.Controls.Add(lblFileSize);
                //fileNameCol.Controls.Add(lblFileName);

                // Remark Column
                Panel remarkCol = new Panel { CssClass = "col-md-3" };
                TextBox txtRemark = new TextBox
                {
                    ID = "txtRemark_" + sno,
                    Text = remark,
                    CssClass = "form-control"
                };
                txtRemark.Attributes.Add("placeholder", "Enter remark");
                remarkCol.Controls.Add(txtRemark);

                // Add Columns to Row Panel
                rowPanel.Controls.Add(snoCol);
                rowPanel.Controls.Add(proCodeCol);
                rowPanel.Controls.Add(docCol);
                rowPanel.Controls.Add(uploadCol);
                rowPanel.Controls.Add(fileNameCol);
                rowPanel.Controls.Add(remarkCol);

                // Add Row to Card Body and Card to Placeholder
                cardBody.Controls.Add(rowPanel);
                cardPanel.Controls.Add(cardBody);
                phUploads.Controls.Add(cardPanel);
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
        }
    }


    private string GetReadableFileSize(string fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return "";

        try
        {
            string tempPath = ConfigurationManager.AppSettings["TempFolder"];
            string fullPath = Path.Combine(tempPath, fileName);
            FileInfo fileInfo = new FileInfo(fullPath);
            if (fileInfo.Exists)
            {
                long size = fileInfo.Length;
                return "(" + FormatBytes(size) + ")";
            }
        }
        catch { }

        return "";
    }

    private string FormatBytes(long bytes)
    {
        if (bytes >= 1073741824)
            return string.Format("{0:##.##} GB", bytes / 1073741824.0);
        else if (bytes >= 1048576)
            return string.Format("{0:##.##} MB", bytes / 1048576.0);
        else if (bytes >= 1024)
            return string.Format("{0:##.##} KB", bytes / 1024.0);
        else if (bytes > 0 && bytes < 1024)
            return bytes.ToString() + " B";
        else
            return "";
    }


    protected void AsyncUpload_UploadedComplete(object sender, AsyncFileUploadEventArgs e)
    {
        try
        {
            var uploader = (AsyncFileUpload)sender;
            string sno = uploader.ID.Replace("async_", "");
            string tempPath = ConfigurationManager.AppSettings["TempFolder"];

            string fileExt = Path.GetExtension(e.FileName).ToLower();
            string[] allowedExtensions = { ".pdf", ".png", ".jpg", ".jpeg" };

            // Check file extension
            if (!allowedExtensions.Contains(fileExt))
            {
                Session["UploadError"] = "Only PDF, PNG, JPG, and JPEG file types are allowed.";
                return;
            }

            // Check file size (max 5 MB)
            int maxSizeInBytes = 5 * 1024 * 1024;
            if (uploader.PostedFile.ContentLength > maxSizeInBytes)
            {
                Session["UploadError"] = "File size should not exceed 5 MB.";
                return;
            }

            string originalFileName = Path.GetFileName(e.FileName.Trim()).Replace(" ", "");

            // 🛑 Check for duplicate file (by name)
            DataTable dt = (DataTable)Session["UploadTable"];
            if (dt != null && dt.Rows.Cast<DataRow>().Any(r =>
                r["FileName"].ToString().EndsWith("_" + originalFileName, StringComparison.OrdinalIgnoreCase)))
            {
                Session["UploadError"] = "Duplicate file not allowed. Please upload a different document.";
                return;
            }

            // Clear error if valid
            Session["UploadError"] = null;

            // Save file
            string currentTime = DateTime.Now.ToString("HH_mm_ss");
            string fileName = currentTime + "_" + originalFileName;
            tempPath = Path.Combine(tempPath, "Claims");
            string fullPath = Path.Combine(tempPath, fileName);

            if (!Directory.Exists(tempPath))
            {
                Directory.CreateDirectory(tempPath);
            }

            uploader.SaveAs(fullPath);

            // Update DataTable
            foreach (DataRow row in dt.Rows)
            {
                if (row["SNo"].ToString() == sno)
                {
                    row["FileName"] = fileName;
                    break;
                }
            }
            Session["UploadTable"] = dt;
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
        }
    }



    protected void btnRefreshUploads_Click(object sender, EventArgs e)
    {

        PreserveRemarks();
        GenerateUploadControls();
        if (Session["UploadError"] != null && !string.IsNullOrEmpty(Session["UploadError"].ToString()))
        {
            ShowMessage("", "", "", Session["UploadError"].ToString());
        }

        updFileUpload.Update();
    }

    protected void lbtnFile_Click(object sender, EventArgs e)
    {
        LinkButton btn = sender as LinkButton;
        string sno = btn.CommandArgument;

        try
        {
            DataTable dt = Session["UploadTable"] as DataTable;
            if (dt != null)
            {
                DataRow matchingRow = null;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["SNo"].ToString() == sno)
                    {
                        matchingRow = row;
                        break;
                    }
                }

                if (matchingRow != null)
                {
                    string fileName = matchingRow["FileName"].ToString();
                    string tempPath = ConfigurationManager.AppSettings["TempFolder"];
                    string fullPath = Path.Combine(tempPath, fileName);

                    if (File.Exists(fullPath))
                    {
                        byte[] fileBytes = File.ReadAllBytes(fullPath); // Read file as bytes

                        Response.Clear();
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                        Response.AddHeader("Content-Length", fileBytes.Length.ToString());
                        Response.ContentType = "application/octet-stream";
                        Response.BinaryWrite(fileBytes);
                        Response.End();
                    }
                    else
                    {
                        ShowMessage("", "", "", "File not found on server."); // Optional alert method
                    }
                }

            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
        }
    }

    protected void btnAddMore_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = UploadTable;

            foreach (DataRow row in dt.Rows)
            {
                string sno = row["SNo"].ToString();
                TextBox txtRemark = phUploads.FindControl("txtRemark_" + sno) as TextBox;
                if (txtRemark != null)
                {
                    row["Remark"] = txtRemark.Text.Trim();
                }
            }


            DataRow newRow = dt.NewRow();
            newRow["SNo"] = dt.Rows.Count + 1;
            newRow["DocumentType"] = "Other";
            newRow["FileName"] = "";
            newRow["Remark"] = "";
            dt.Rows.Add(newRow);


            Session["UploadTable"] = dt;


            GenerateUploadControls();


            ScriptManager.RegisterStartupScript(this, this.GetType(), "SwitchTab", "activateTab('anh_searchtab6');", true);
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
        }
    }

    private void PreserveRemarks()
    {
        try
        {
            DataTable dt = Session["UploadTable"] as DataTable;
            if (dt == null) return;

            foreach (DataRow row in dt.Rows)
            {
                string sno = row["SNo"].ToString();
                TextBox txtRemark = phUploads.FindControl("txtRemark_" + sno) as TextBox;
                if (txtRemark != null)
                {
                    row["Remark"] = txtRemark.Text.Trim();
                }
            }

            Session["UploadTable"] = dt;
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
        }
    }

    public void SaveUploadedFilesAndRemarks()
    {
        try
        {
            DataTable dt = Session["UploadTable"] as DataTable;
            if (dt == null) return;

            string[] fileNames = new string[25];
            string[] remarks = new string[25];
            string[] documentT = new string[25];
            string[] pro_Code = new string[25];

            string refId = "13DEMOH01184"; // Assign REFID
            string tempPath = ConfigurationManager.AppSettings["TempFolder"];
            string SaveLocationDir = fBAL.getUploadPath("PREAUTH");// SaveLocationDir = "D:\\Application\\Testing\\MIZORAM\\CMCHISTN_App\\Backup\\PREAUTH";
            string SaveLocation = "";
            int UploadFileMaxSize = 5 * 1024 * 1024; // 5MB

            foreach (DataRow row in dt.Rows)
            {
                int sno = Convert.ToInt32(row["SNo"]);
                string fileName = row["FileName"].ToString();
                string Procode = row["Procode"].ToString();
                string DocumentType = row["DocumentType"].ToString();
                string ctrlRemark = "txtRemark_" + sno;

                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    string tempFile = Path.Combine(tempPath, fileName);
                    if (File.Exists(tempFile))
                    {
                        FileInfo fileInfo = new FileInfo(tempFile);
                        if (fileInfo.Length > 0 && fileInfo.Length < UploadFileMaxSize)
                        {
                            string strFilename1 = refId + "_1_" + fileName;
                            if (strFilename1.Length > 200)
                                strFilename1 = strFilename1.Substring(0, 196) + "...";

                            SaveLocation = Path.Combine(SaveLocationDir, strFilename1);
                            File.Move(fileInfo.FullName, SaveLocation);
                            fileNames[sno - 1] = strFilename1;
                        }
                    }
                }

                // Get Remarks from dynamic TextBox
                TextBox txtRemark = phUploads.FindControl(ctrlRemark) as TextBox;
                if (txtRemark != null)
                {
                    remarks[sno - 1] = txtRemark.Text.Trim();
                }

                // Save document type
                documentT[sno - 1] = DocumentType;
                pro_Code[sno - 1] = Procode;
            }

            // Map data into your BrowserBO class
            BrowserBO objBrowserBO = new BrowserBO();
            int intHid = 0;
            objBrowserBO.REFNO = refId;
            int tempId;

            if (ViewState["historyid"] != null && int.TryParse(ViewState["historyid"].ToString(), out tempId))
            {
                intHid = tempId + 1;
            }

            objBrowserBO.hisId = intHid;
            ViewState["historyid"] = intHid;

            for (int i = 0; i < 25; i++)
            {
                typeof(BrowserBO).GetProperty("FILE" + (i + 1)).SetValue(objBrowserBO, fileNames[i] ?? string.Empty);
                typeof(BrowserBO).GetProperty("REMARKS" + (i + 1)).SetValue(objBrowserBO, remarks[i] ?? string.Empty);
                typeof(BrowserBO).GetProperty("Label" + (i + 1)).SetValue(objBrowserBO, documentT[i] ?? string.Empty);
                typeof(BrowserBO).GetProperty("proCode" + (i + 1)).SetValue(objBrowserBO, pro_Code[i] ?? string.Empty);
            }
            string json = JsonConvert.SerializeObject(objBrowserBO);
            appErr.Err_Log_Write("UpdateBrowseDetails JSON ->  " + json);
            string response = objTMS_Member.UpdateBrowseDetails(json);
            // Save to DB using your BAL class
            // ObjPreAuthBAL.UpdateBrowseDetails(objBrowserBO);

            // Optional: Save to fileuploaddata table if needed (you can use similar loop if required)
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("Error saving upload data: " + ex.ToString());
        }
    }

    private DataTable BindpreAuthDocu()
    {
        DataTable dt = new DataTable();
        try
        {
            dt.Columns.Add("SNo", typeof(int));
            dt.Columns.Add("Procode", typeof(string));
            dt.Columns.Add("Procedure_description", typeof(string));
            dt.Columns.Add("DocumentType", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("Remark", typeof(string));

            //refNo = refNo;
            // Hid = "1";
            //string[] proCodes = { "BM001D", "BM002D", "BM003D" };
            // string combinedProCodes = string.Join(",", proCodes);

            string response = objTMS_Member.GetpreAuthDocu(refno);
            DataTable sourceDt = objCommon.ConvertJsonToDataTable(response);

            int index = 1;
            foreach (DataRow row in sourceDt.Rows)
            {
                DataRow dr = dt.NewRow();
                dr["SNo"] = index++;
                dr["Procode"] = row["Proc_Code"].ToString();
                dr["Procedure_description"] = row["PROCEDURE_DESCRIPTION"].ToString();
                dr["DocumentType"] = row["DocumentType"].ToString();
                dr["FileName"] = row["filepath"].ToString();
                dr["Remark"] = row["remarks"].ToString();
                dt.Rows.Add(dr);
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
        }
        return dt;
    }
    private DataTable PreauthDocuTable
    {
        get
        {
            //if (Session["UploadTable"] == null)
            {
                Session["UploadTable"] = BindpreAuthDocu();
            }
            return (DataTable)Session["UploadTable"];
        }
        set
        {
            Session["UploadTable"] = value;
        }
    }


    #endregion


    protected void AsyncFileUpload1_UploadedComplete(object sender, AsyncFileUploadEventArgs e)
    {

    }
}
