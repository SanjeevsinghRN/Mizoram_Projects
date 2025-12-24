using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Globalization;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Data.OleDb;
using System.Web.UI.HtmlControls;
using System.Threading;

#region ITemplate Members

public class MyTemplate_FileUpload : ITemplate
{
    #region ITemplate Members
    private string colname;
    public MyTemplate_FileUpload(string colname)
    {
        this.colname = colname;
    }

    public void InstantiateIn(Control container)
    {
        FileUpload lnkView = new FileUpload();
        container.Controls.Add(lnkView);
    }
    #endregion
}

public class MyTemplate_LinkButton : ITemplate
{
    #region ITemplate Members
    private string colname;
    public MyTemplate_LinkButton(string colname)
    {
        this.colname = colname;
    }

    public void InstantiateIn(Control container)
    {
        LinkButton lnkView = new LinkButton();
        lnkView.CommandName = "Download";
        lnkView.DataBinding += new EventHandler(this.OnDataBinding);
        container.Controls.Add(lnkView);
    }

    public void OnDataBinding(object sender, EventArgs e)
    {
        LinkButton lnkView = (LinkButton)sender;
        GridViewRow container = (GridViewRow)lnkView.NamingContainer;
        lnkView.Text = ((DataRowView)container.DataItem)[colname].ToString();
        lnkView.CommandArgument = lnkView.Text;
    }

    #endregion
}

public class MyTemplate_Date : ITemplate
{
    #region ITemplate Members
    private string colname;
    public MyTemplate_Date(string colname)
    {
        this.colname = colname;
    }

    public void InstantiateIn(Control container)
    {
        TextBox txt = new TextBox();
        txt.ID = "txtdate";
        txt.EnableViewState = true;
        txt.MaxLength = 10;
        txt.Style.Add("width", "121px");
        container.Controls.Add(txt);

        HtmlAnchor anchor = new HtmlAnchor();
        anchor.ID = "a_testdate";
        anchor.DataBinding += new EventHandler(this.OnDataBinding);

        HtmlImage img = new HtmlImage();
        img.Src = "../images/calendar.jpg";
        anchor.Controls.Add(img);
        container.Controls.Add(anchor);

        HtmlGenericControl createDiv = new HtmlGenericControl("DIV");
        createDiv.ID = "testdiv1";
        createDiv.Attributes.Add("style", "VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff");
        container.Controls.Add(createDiv);

    }

    public void OnDataBinding(object sender, EventArgs e)
    {
        HtmlAnchor anchor = (HtmlAnchor)sender;
        GridViewRow container = (GridViewRow)anchor.NamingContainer;
        anchor.Attributes.Add("onclick", "cal1x.select(document.getElementById('" + container.ClientID + "_txtdate'),'" + anchor.ClientID + "','dd/MM/yyyy'); return false;");
    }

    #endregion
}


public class MyTemplate_TextBox : ITemplate
{
    #region ITemplate Members
    private string colname;
    public MyTemplate_TextBox(string colname)
    {
        this.colname = colname;
    }

    public void InstantiateIn(Control container)
    {
        TextBox txt = new TextBox();
        txt.ID = "txt_" + colname;
        txt.Width = Unit.Percentage(95);
        container.Controls.Add(txt);
    }

    #endregion
}

public class MyTemplate_CheckBox : ITemplate
{
    #region ITemplate Members
    private string colname;
    public MyTemplate_CheckBox(string colname)
    {
        this.colname = colname;
    }

    public void InstantiateIn(Control container)
    {
        CheckBox chk = new CheckBox();
        chk.ID = "chk_" + colname;
        container.Controls.Add(chk);
    }

    #endregion
}
#endregion

public partial class HighEnd_HighEndReq : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Uploadinmb = 0;
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);

    HelperBAL objHelperBAL = null;
    PreauthDraftBAL objPreauthDraftBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    MasterVillageBAL objMasterVillageBAL = null;
    MasterCardBAL objMasterCardBAL = null;
    FamilyMasterBAL objFamilyMasterBAL = null;
    PackageBAL objPackageBAL = null;
    //PreAuthBAL objpreAuth = null;
    ClaimsBAL objClaimsBAL = null;
    PolicyBAL objPolicyBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    HighEndDraftBO objHighEndDraftBO = null;
    HighEndBAL objHighEndBAL = null;

    private string userID;
    string policyid = "116935";

    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        ViewState["upload_size"] = UploadFileMaxSize.ToString();
        ViewState["upload_filelength"] = upload_filelength.ToString();
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        lblupl_1.Text = "only in pdf, gif, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        objHelperBAL = new HelperBAL();
        DataTable gdt = new DataTable();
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
                string userrole = Convert.ToString(Session["userRole"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                string refno = "";
                string cachkey = "";
                if (IsPostBack)
                {
                    if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]))
                    {
                        txtAadharCardNo.Attributes.Add("value", Request.Form["txtAadharCardNo"].ToString());
                    }
                }
                if (!IsPostBack)
                {
                    ViewState["update"] = "";

                    TxtHospital.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtHospital.Attributes.Add("OnKeyPress", "javascript:ClearHospcode();");
                    TxtHospital.Attributes.Add("OnPaste", "javascript:return false;");

                    TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtCityTB.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    //txtDateOfBirth.Attributes.Add("onblur", "javascript:Getdateofbirth();");
                    TxtTPAID.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                    txtAadharCardNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                    TxtPostalCodeTB.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                    txtMobileNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                    txtDateOfBirth.Attributes.Add("onchange", "javascript:Getdateofbirth();");
                    txtDonor_DateOfBirth.Attributes.Add("onchange", "javascript:Getdateofbirth_Donor();");
                    txtage.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                    txtDonor_Age.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");

                    //txtDateOfBirth.Attributes.Add("class", "dateofbirth");
                    //txtDonor_DateOfBirth.Attributes.Add("class","dateofbirth");

                    GetAffiliatedProvider();
                    FillConsultant();
                    //fillPackages(entitycode, "");
                    ddlPackage.Items.Clear();
                    ddlPackage.Items.Insert(0, "Select");


                    ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                    ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                    ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                    ddlDonor_Relationship.Items.AddRange(objHelperBAL.GetRelation());


                    if (Request.QueryString["refno"] != null)
                    {
                        ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        //refno = Request.QueryString["refno"].ToString();
                        if ((refno.Length > 3) && (refno.Length < 31))
                        {
                            if (!objHelperBAL.CheckBlackList(refno))
                            {
                                pageTitle.Text = "MSHCS : HighEnd - " + refno;
                                HyperLinkRefNo.Text = refno;
                                HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("HighEndReq.aspx?refno=" + refno);
                                TR_RefNo.Visible = true;

                                System.Web.UI.WebControls.ListItem[] Tpastatus = objHelperBAL.GetAllHighEndStatus();

                                ddlValidatorStatus.Items.Insert(0, "Select Status");

                                ddlDCMOStatus.Items.Insert(0, "Select Status");

                                ddlConsultant1Status.Items.Insert(0, "Select Status");
                                ddlConsultant2Status.Items.Insert(0, "Select Status");
                                ddlConsultant3Status.Items.Insert(0, "Select Status");
                                ddlConsultant4Status.Items.Insert(0, "Select Status");
                                ddlConsultant5Status.Items.Insert(0, "Select Status");
                                ddlConsultant6Status.Items.Insert(0, "Select Status");

                                ddlUiic_PM_Status.Items.Insert(0, "Select Status");
                                ddlMOStatus.Items.Insert(0, "Select Status");
                                ddlCaoStatus.Items.Insert(0, "Select Status");
                                ddlJDStatus.Items.Insert(0, "Select Status");
                                //ddlDDStatus.Items.Insert(0, "Select Status");
                                ddlADStatus.Items.Insert(0, "Select Status");
                                ddlDROStatus.Items.Insert(0, "Select Status");
                                ddlFAStatus.Items.Insert(0, "Select Status");
                                ddlPDStatus.Items.Insert(0, "Select Status");

                                foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                                {
                                    //if ((item.Value.Equals("0")) || (item.Value.Equals("5")) || (item.Value.Equals("6")) || (item.Value.Equals("7")))
                                    //{
                                    //    ddlApproverStatus.Items.Add(item);           
                                    //}

                                    if ((item.Value.Equals("4")) || (item.Value.Equals("53")))
                                    {
                                        ddlValidatorStatus.Items.Add(item);
                                    }

                                    if ((item.Value.Equals("54")) || (item.Value.Equals("55")))
                                    {
                                        ddlDCMOStatus.Items.Add(item);
                                    }

                                    if ((item.Value.Equals("8")) || (item.Value.Equals("9")) || (item.Value.Equals("10")))
                                    {
                                        ddlConsultant1Status.Items.Add(item);
                                    }
                                    if ((item.Value.Equals("11")) || (item.Value.Equals("12")) || (item.Value.Equals("13")))
                                    {
                                        ddlConsultant2Status.Items.Add(item);
                                    }
                                    if ((item.Value.Equals("14")) || (item.Value.Equals("15")) || (item.Value.Equals("16")))
                                    {
                                        ddlConsultant3Status.Items.Add(item);
                                    }

                                    if ((item.Value.Equals("44")) || (item.Value.Equals("45")) || (item.Value.Equals("46")))
                                    {
                                        ddlConsultant4Status.Items.Add(item);
                                    }
                                    if ((item.Value.Equals("47")) || (item.Value.Equals("48")) || (item.Value.Equals("49")))
                                    {
                                        ddlConsultant5Status.Items.Add(item);
                                    }
                                    if ((item.Value.Equals("50")) || (item.Value.Equals("51")) || (item.Value.Equals("52")))
                                    {
                                        ddlConsultant6Status.Items.Add(item);
                                    }

                                    if ((item.Value.Equals("17")) || (item.Value.Equals("18")) || (item.Value.Equals("19")))
                                    {
                                        ddlUiic_PM_Status.Items.Add(item);
                                    }
                                    if ((item.Value.Equals("20")) || (item.Value.Equals("21")) || (item.Value.Equals("22")))
                                    {
                                        ddlMOStatus.Items.Add(item);
                                    }
                                    if ((item.Value.Equals("23")) || (item.Value.Equals("24")) || (item.Value.Equals("25")))
                                    {
                                        ddlCaoStatus.Items.Add(item);
                                    }

                                    if ((item.Value.Equals("41")) || (item.Value.Equals("42")) || (item.Value.Equals("43")))
                                    {
                                        ddlJDStatus.Items.Add(item);
                                    }

                                    if ((item.Value.Equals("26")) || (item.Value.Equals("27")) || (item.Value.Equals("28")))
                                    {
                                        //ddlDDStatus.Items.Add(item);
                                    }

                                    if ((item.Value.Equals("29")) || (item.Value.Equals("30")) || (item.Value.Equals("31")))
                                    {
                                        ddlADStatus.Items.Add(item);
                                    }

                                    if ((item.Value.Equals("32")) || (item.Value.Equals("33")) || (item.Value.Equals("34")))
                                    {
                                        ddlDROStatus.Items.Add(item);
                                    }

                                    if ((item.Value.Equals("35")) || (item.Value.Equals("36")) || (item.Value.Equals("37")))
                                    {
                                        ddlFAStatus.Items.Add(item);
                                    }

                                    if ((item.Value.Equals("38")) || (item.Value.Equals("39")) || (item.Value.Equals("40")))
                                    {
                                        ddlPDStatus.Items.Add(item);
                                    }
                                }

                                FillDraftDetails(refno);

                                if (Session["userrole"].ToString() == "HighEnd DMO")
                                {
                                    if (ViewState["TPA_RESPONSE"] == null || (String.IsNullOrEmpty(ViewState["TPA_RESPONSE"].ToString())) || (ViewState["TPA_RESPONSE"] != null && !ViewState["TPA_RESPONSE"].ToString().ToLower().Contains("pending")))
                                    {

                                        DateTime meetingDate;
                                        if (DateTime.TryParseExact(txtMeetingDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out meetingDate))
                                        {
                                            if (ViewState["TPA_REQUEST"] == null)
                                            {
                                                DateTime btnEdit_Time = meetingDate.AddDays(-1).AddMinutes(1080);

                                                if (btnEdit_Time <= DateTime.Now)
                                                {
                                                    lblMessage.Text = "Case cannot be submitted after 6PM of before day of committee meeting date.";
                                                    btnSubmit.Visible = false;
                                                    btnDraftSave.Visible = false;
                                                }
                                            }
                                            else if (ViewState["TPA_REQUEST"] != null && ViewState["TPA_REQUEST"].ToString().Equals("DRAFT"))
                                            {
                                                DateTime btnEdit_Time = meetingDate.AddDays(-1).AddMinutes(1260);
                                                if (btnEdit_Time <= DateTime.Now)
                                                {
                                                    lblMessage.Text = "Case cannot be submitted after 9PM of before day of committee meeting date.";
                                                    btnSubmit.Visible = false;
                                                    btnDraftSave.Visible = false;
                                                    tdnotes.Visible = true;
                                                }
                                            }

                                            if (ViewState["TPA_RESPONSE"] != null && ViewState["TPA_RESPONSE"].ToString().ToLower().Contains("approved"))
                                            {
                                                lblMessage.Text = "";
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                lblMessage.Text = "Invalid Refno.";
                            }
                        }
                        else
                        {
                            lblMessage.Text = "Invalid Refno.";
                        }
                    }

                    //if (!userrole.ToLower().Contains("viewer"))
                    //{
                    //    double lockval = 15;
                    //    cachkey = "HIGHENDDRAFT" + refno + userrole;

                    //    userID = Convert.ToString(Session["userid"]);
                    //    if (Cache[cachkey] == null)
                    //    {
                    //        Cache.Insert(cachkey, userID, null, DateTime.Now.AddMinutes(lockval), TimeSpan.Zero);
                    //        BtnUnlock.Visible = true;
                    //    }
                    //    else
                    //    {
                    //        string lockedby = Convert.ToString(Cache[cachkey]);
                    //        if (lockedby != userID)
                    //        {
                    //            LblLockedBy.Text = "Locked By: " + lockedby;
                    //            BtnUnlock.Visible = false;
                    //            btnSubmit.Visible = false;
                    //        }
                    //        else
                    //        {
                    //            BtnUnlock.Visible = true;
                    //            //btnSubmit.Visible = false;
                    //        }

                    //        lockedby = null;
                    //    }
                    //    userID = null;
                    //    cachkey = null;
                    //}

                    //Label1.Visible = true;
                    TR_Village_lable.Visible = true;
                    TxtCityTB.Visible = true;
                    TxtVillage.Visible = true;
                    //TdCity.Visible = true;
                    //TdVillage.Visible = true;


                    if (Request.QueryString["refno"] == null)
                    {

                        btnDraftSave.Visible = true;



                        TR_Validator.Visible = txtValRemarks.Value.Length > 3 ? true : false;
                        TR_DCMO.Visible = txtDCMORemarks.Value.Length > 3 ? true : false;
                        TR_APPROVER_SLIP.Visible = txtConsultant1Remarks.Value.Length > 3 ? true : false;
                        TR_Stage.Visible = lblSTAGE_SETTING.Value.Equals("Y") ? true : false;

                        TR_Consultant1.Visible = txtConsultant1Remarks.Value.Length > 3 ? true : false;
                        TR_Consultant2.Visible = txtConsultant2Remarks.Value.Length > 3 ? true : false;
                        TR_Consultant3.Visible = txtConsultant3Remarks.Value.Length > 3 ? true : false;

                        TR_Consultant4.Visible = txtConsultant4Remarks.Value.Length > 3 ? true : false;
                        TR_Consultant5.Visible = txtConsultant5Remarks.Value.Length > 3 ? true : false;
                        TR_Consultant6.Visible = txtConsultant6Remarks.Value.Length > 3 ? true : false;

                        TR_UIIC_PM.Visible = txtUiic_PM_Remarks.Value.Length > 3 ? true : false;
                        TR_MO.Visible = txtMORemarks.Value.Length > 3 ? true : false;

                        TR_CAO.Visible = txtCaoRemarks.Value.Length > 3 ? true : false;
                        TR_JD.Visible = txtJDRemarks.Value.Length > 3 ? true : false;
                        //TR_DD.Visible = txtDDRemarks.Value.Length > 3 ? true : false;
                        TR_AD.Visible = txtADRemarks.Value.Length > 3 ? true : false;
                        TR_DRO.Visible = txtDRORemarks.Value.Length > 3 ? true : false;
                        TR_FA.Visible = txtFARemarks.Value.Length > 3 ? true : false;
                        TR_PD.Visible = txtPDRemarks.Value.Length > 3 ? true : false;
                        TR_FM.Visible = txtFMRemarks.Value.Length > 3 ? true : false;

                    }

                    if (Session["userrole"].ToString() == "HighEnd DMO")
                    {

                        HistoryGridView.Columns[5].Visible = false;
                        HistoryGridView.Columns[6].Visible = false;
                        HistoryGridView.Columns[7].Visible = false;
                        HistoryGridView.Columns[8].Visible = false;

                        tr_Consultant.Visible = false;

                        TR_Validator_Date.Visible = false;
                        TR_DCMO_Date.Visible = false;
                        TR_Consultant1_Date.Visible = false;
                        TR_Consultant2_Date.Visible = false;
                        TR_Consultant3_Date.Visible = false;
                        TR_Consultant4_Date.Visible = false;
                        TR_Consultant5_Date.Visible = false;
                        TR_Consultant6_Date.Visible = false;
                        TR_UIIC_PM_Date.Visible = false;
                        TR_MO_Date.Visible = false;
                        TR_CAO_Date.Visible = false;
                        TR_JD_Date.Visible = false;
                        //TR_DD_Date.Visible = false;
                        TR_AD_Date.Visible = false;
                        TR_DRO_Date.Visible = false;
                        TR_FA_Date.Visible = false;
                        TR_PD_Date.Visible = false;
                        TR_FM_Date.Visible = false;

                        TR_APPROVER_SLIP.Visible = false;
                        TR_Stage.Visible = false;
                        tdnotes.Visible = true;

                        //TR_Validator.Visible = ddlValidatorStatus.SelectedIndex > 0 && ddlValidatorStatus.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_DCMO.Visible = ddlDCMOStatus.SelectedIndex > 0 && ddlDCMOStatus.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_Consultant1.Visible = ddlConsultant1Status.SelectedIndex > 0 && ddlConsultant1Status.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_Consultant2.Visible = ddlConsultant2Status.SelectedIndex > 0 && ddlConsultant2Status.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_Consultant3.Visible = ddlConsultant3Status.SelectedIndex > 0 && ddlConsultant3Status.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_Consultant4.Visible = ddlConsultant4Status.SelectedIndex > 0 && ddlConsultant4Status.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_Consultant5.Visible = ddlConsultant5Status.SelectedIndex > 0 && ddlConsultant5Status.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_Consultant6.Visible = ddlConsultant6Status.SelectedIndex > 0 && ddlConsultant6Status.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_UIIC_PM.Visible = ddlUiic_PM_Status.SelectedIndex > 0 && ddlUiic_PM_Status.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_MO.Visible = ddlMOStatus.SelectedIndex > 0 && ddlMOStatus.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_CAO.Visible = ddlCaoStatus.SelectedIndex > 0 && ddlCaoStatus.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_JD.Visible = ddlJDStatus.SelectedIndex > 0 && ddlJDStatus.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        ////TR_DD.Visible = ddlDDStatus.SelectedIndex > 0 && ddlDDStatus.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_AD.Visible = ddlADStatus.SelectedIndex > 0 && ddlADStatus.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_DRO.Visible = ddlDROStatus.SelectedIndex > 0 && ddlDROStatus.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_FA.Visible = ddlFAStatus.SelectedIndex > 0 && ddlFAStatus.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_PD.Visible = ddlPDStatus.SelectedIndex > 0 && ddlPDStatus.SelectedItem.Text.ToLower().Contains("pending") ? true : false;
                        //TR_FM.Visible = false;

                        TR_Validator.Visible = ddlValidatorStatus.SelectedIndex > 0 && (ddlValidatorStatus.SelectedItem.Text.ToLower().Contains("pending") || ddlValidatorStatus.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_DCMO.Visible = ddlDCMOStatus.SelectedIndex > 0 && (ddlDCMOStatus.SelectedItem.Text.ToLower().Contains("pending") || ddlDCMOStatus.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_Consultant1.Visible = ddlConsultant1Status.SelectedIndex > 0 && (ddlConsultant1Status.SelectedItem.Text.ToLower().Contains("pending") || ddlConsultant1Status.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_Consultant2.Visible = ddlConsultant2Status.SelectedIndex > 0 && (ddlConsultant2Status.SelectedItem.Text.ToLower().Contains("pending") || ddlConsultant2Status.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_Consultant3.Visible = ddlConsultant3Status.SelectedIndex > 0 && (ddlConsultant3Status.SelectedItem.Text.ToLower().Contains("pending") || ddlConsultant3Status.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_Consultant4.Visible = ddlConsultant4Status.SelectedIndex > 0 && (ddlConsultant4Status.SelectedItem.Text.ToLower().Contains("pending") || ddlConsultant4Status.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_Consultant5.Visible = ddlConsultant5Status.SelectedIndex > 0 && (ddlConsultant5Status.SelectedItem.Text.ToLower().Contains("pending") || ddlConsultant5Status.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_Consultant6.Visible = ddlConsultant6Status.SelectedIndex > 0 && (ddlConsultant6Status.SelectedItem.Text.ToLower().Contains("pending") || ddlConsultant6Status.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_UIIC_PM.Visible = ddlUiic_PM_Status.SelectedIndex > 0 && (ddlUiic_PM_Status.SelectedItem.Text.ToLower().Contains("pending") || ddlUiic_PM_Status.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_MO.Visible = ddlMOStatus.SelectedIndex > 0 && (ddlMOStatus.SelectedItem.Text.ToLower().Contains("pending") || ddlMOStatus.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_CAO.Visible = ddlCaoStatus.SelectedIndex > 0 && (ddlCaoStatus.SelectedItem.Text.ToLower().Contains("pending") || ddlCaoStatus.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_JD.Visible = ddlJDStatus.SelectedIndex > 0 && (ddlJDStatus.SelectedItem.Text.ToLower().Contains("pending") || ddlJDStatus.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        // TR_DD.Visible = ddlDDStatus.SelectedIndex > 0 && (ddlDDStatus.SelectedItem.Text.ToLower().Contains("pending") || ddlDDStatus.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_AD.Visible = ddlADStatus.SelectedIndex > 0 && (ddlADStatus.SelectedItem.Text.ToLower().Contains("pending") || ddlADStatus.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_DRO.Visible = ddlDROStatus.SelectedIndex > 0 && (ddlDROStatus.SelectedItem.Text.ToLower().Contains("pending") || ddlDROStatus.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_FA.Visible = ddlFAStatus.SelectedIndex > 0 && (ddlFAStatus.SelectedItem.Text.ToLower().Contains("pending") || ddlFAStatus.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;
                        TR_PD.Visible = ddlPDStatus.SelectedIndex > 0 && (ddlPDStatus.SelectedItem.Text.ToLower().Contains("pending") || ddlPDStatus.SelectedItem.Text.ToLower().Contains("denied")) ? true : false;

                        TR_FM.Visible = false;


                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void ApproverSlip(string mode)
    {
        if (mode == "disable")
        {
            txtCmCellPettionNo.Enabled = false;
            txtPresentingComplaint.Disabled = true;
            txtSignficantPastIllness.Disabled = true;
            txtPositiveClinicalFindings.Disabled = true;
            txtProvisionalDiagnosis.Disabled = true;
            txtInvestigationDiagnosis.Disabled = true;
            txtDeclartionBy.Disabled = true;
            txtBenificiaryFinancialReport.Disabled = true;
            txtStage.Disabled = true;
            ddlStageLevel.Enabled = false;
            ddlBMT.Enabled = false;
            ddlBMT_SubType.Enabled = false;
        }
        else
        {
            txtCmCellPettionNo.Enabled = true;
            txtPresentingComplaint.Disabled = false;
            txtSignficantPastIllness.Disabled = false;
            txtPositiveClinicalFindings.Disabled = false;
            txtProvisionalDiagnosis.Disabled = false;
            txtInvestigationDiagnosis.Disabled = false;
            txtDeclartionBy.Disabled = false;
            txtBenificiaryFinancialReport.Disabled = false;
            txtStage.Disabled = false;
            ddlStageLevel.Enabled = true;
            ddlBMT.Enabled = true;
            ddlBMT_SubType.Enabled = true;
        }
    }

    private void DisableControls_Pending()
    {
        btnDraftSave.Visible = false;

        txtMeetingDate.Enabled = false;
        txtPatientName.Enabled = true;
        txtFatherName.Enabled = true;
        txtDateOfBirth.Disabled = false;
        txtFamilyHeadName.Disabled = false;
        txtFamilyCardNo.Enabled = false;
        ddlGender.Enabled = false;
        DdlProvider.Enabled = false;
        DDLtpaZone.Enabled = true;
        ddlFamilyCardType.Enabled = true;
        TxtVillage.Enabled = false;
        txtEnrolmentTypeDesc.Disabled = true;
        txtAadharCardNo.Enabled = false;
        txtage.Disabled = false;
        DDlage.Enabled = true;
        ddlRelationWithHead.Enabled = true;
        ddlIsChild.Enabled = true;
        txtMobileNo.Disabled = true;
        TxtCityTB.Enabled = true;
        txtAddress.Disabled = false;
        TxtState.Enabled = true;
        ddlFamilyType.Enabled = false;
        ddlMaritalStatus.Enabled = true;
        ddlmastercast.Enabled = false;
        txtMail.Disabled = true;
        TxtVillage.Enabled = true;
        TxtDistrict.Enabled = true;
        TxtCountryTB.Enabled = true;
        TxtPostalCodeTB.Enabled = true;
        TxtTPAID.Enabled = false;
        TxtHospital.Enabled = false;
        txtDmoRemarks.Enabled = true;
        ddlMeeting_HeldAt.Enabled = false;
        ddlPackage.Enabled = false;
        txtDonor_Name.Enabled = true;
        txtDonor_FatherName.Enabled = true;
        ddlDonor_Relationship.Enabled = true;
        txtDonor_DateOfBirth.Disabled = true;
        txtDonor_Age.Disabled = true;
        ddlDonor_Age.Enabled = true;
        ddlDonor_Gender.Enabled = true;
        ddlTransplantType.Enabled = false;

        ddlConsultant1.Enabled = false;
        ddlConsultant2.Enabled = false;
        ddlConsultant3.Enabled = false;

        ddlConsultant4.Enabled = false;
        ddlConsultant5.Enabled = false;
        ddlConsultant6.Enabled = false;

        ddlBMT.Enabled = true;
        ddlBMT_SubType.Enabled = true;
    }

    private void DisableControls()
    {
        btnDraftSave.Visible = false;

        txtMeetingDate.Enabled = false;
        txtPatientName.Enabled = false;
        txtFatherName.Enabled = false;
        txtDateOfBirth.Disabled = true;
        txtFamilyHeadName.Disabled = true;
        txtFamilyCardNo.Enabled = false;
        ddlGender.Enabled = false;
        DdlProvider.Enabled = false;
        DDLtpaZone.Enabled = false;
        ddlFamilyCardType.Enabled = false;
        TxtVillage.Enabled = false;
        txtEnrolmentTypeDesc.Disabled = true;
        txtAadharCardNo.Enabled = false;
        txtage.Disabled = true;
        DDlage.Enabled = false;
        ddlRelationWithHead.Enabled = false;
        ddlIsChild.Enabled = false;
        txtMobileNo.Disabled = true;
        TxtCityTB.Enabled = false;
        txtAddress.Disabled = true;
        TxtState.Enabled = false;
        ddlFamilyType.Enabled = false;
        ddlMaritalStatus.Enabled = false;
        ddlmastercast.Enabled = false;
        txtMail.Disabled = true;
        TxtVillage.Enabled = false;
        TxtDistrict.Enabled = false;
        TxtCountryTB.Enabled = false;
        TxtPostalCodeTB.Enabled = false;
        TxtTPAID.Enabled = false;
        TxtHospital.Enabled = false;
        txtDmoRemarks.Enabled = false;
        ddlMeeting_HeldAt.Enabled = false;
        ddlPackage.Enabled = false;
        txtUploadFilesRemarks1.Enabled = false;
        txtUploadFilesRemarks2.Enabled = false;
        txtUploadFilesRemarks3.Enabled = false;
        txtUploadFilesRemarks4.Enabled = false;
        txtUploadFilesRemarks5.Enabled = false;
        txtUploadFilesRemarks6.Enabled = false;

        fupUploadFiles1.Enabled = false;
        fupUploadFiles2.Enabled = false;
        fupUploadFiles3.Enabled = false;
        fupUploadFiles4.Enabled = false;
        fupUploadFiles5.Enabled = false;
        fupUploadFiles6.Enabled = false;

        txtDonor_Name.Enabled = false;
        txtDonor_FatherName.Enabled = false;
        ddlDonor_Relationship.Enabled = false;
        txtDonor_DateOfBirth.Disabled = true;
        txtDonor_Age.Disabled = true;
        ddlDonor_Age.Enabled = false;
        ddlDonor_Gender.Enabled = false;
        ddlTransplantType.Enabled = false;

        ddlConsultant1.Enabled = false;
        ddlConsultant2.Enabled = false;
        ddlConsultant3.Enabled = false;

        ddlConsultant4.Enabled = false;
        ddlConsultant5.Enabled = false;
        ddlConsultant6.Enabled = false;

        ddlBMT.Enabled = false;
        ddlBMT_SubType.Enabled = false;

        //GVRecipient.Enabled = false;
        foreach (GridViewRow row in GVRecipient.Rows)
        {
            CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
            chkAvail.Enabled = false;

            TextBox txtdd = ((TextBox)row.FindControl("txtdate"));
            txtdd.Enabled = false;

            TextBox txtRes = ((TextBox)row.FindControl("txtResult"));
            txtRes.Enabled = false;

            TextBox txrRem = ((TextBox)row.FindControl("txtRemarks"));
            txrRem.Enabled = false;

            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
            file.Enabled = false;
        }

        //GVDonor.Enabled = false;
        foreach (GridViewRow row in GVDonor.Rows)
        {
            CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
            chkAvail.Enabled = false;

            TextBox txtdd = ((TextBox)row.FindControl("txtdate"));
            txtdd.Enabled = false;

            TextBox txtRes = ((TextBox)row.FindControl("txtResult"));
            txtRes.Enabled = false;

            TextBox txrRem = ((TextBox)row.FindControl("txtRemarks"));
            txrRem.Enabled = false;

            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
            file.Enabled = false;
        }

        TR_Validator.Visible = false;
        TR_DCMO.Visible = false;
        TR_APPROVER_SLIP.Visible = false;
        //TR_Stage.Visible = false;
        TR_Consultant1.Visible = false;
        TR_Consultant2.Visible = false;
        TR_Consultant3.Visible = false;
        TR_Consultant4.Visible = false;
        TR_Consultant5.Visible = false;
        TR_Consultant6.Visible = false;

        TR_UIIC_PM.Visible = false;
        TR_MO.Visible = false;
        TR_CAO.Visible = false;
        TR_JD.Visible = false;
        //TR_DD.Visible = false;
        TR_AD.Visible = false;
        TR_DRO.Visible = false;
        TR_FA.Visible = false;
        TR_PD.Visible = false;
        TR_FM.Visible = false;


        txtValRemarks.Disabled = true;
        ddlValidatorStatus.Enabled = false;

        txtDCMORemarks.Disabled = true;
        ddlDCMOStatus.Enabled = false;

        ApproverSlip("disable");

        txtConsultant1Remarks.Disabled = true;
        ddlConsultant1Status.Enabled = false;
        txtConsultant2Remarks.Disabled = true;
        ddlConsultant2Status.Enabled = false;
        txtConsultant3Remarks.Disabled = true;
        ddlConsultant3Status.Enabled = false;

        txtConsultant4Remarks.Disabled = true;
        ddlConsultant4Status.Enabled = false;
        txtConsultant5Remarks.Disabled = true;
        ddlConsultant5Status.Enabled = false;
        txtConsultant6Remarks.Disabled = true;
        ddlConsultant6Status.Enabled = false;

        txtConsultant1Diagnosis.Disabled = true;
        txtConsultant2Diagnosis.Disabled = true;
        txtConsultant3Diagnosis.Disabled = true;

        txtConsultant4Diagnosis.Disabled = true;
        txtConsultant5Diagnosis.Disabled = true;
        txtConsultant6Diagnosis.Disabled = true;

        txtUiic_PM_Remarks.Disabled = true;
        ddlUiic_PM_Status.Enabled = false;
        txtMORemarks.Disabled = true;
        ddlMOStatus.Enabled = false;
        txtCaoRemarks.Disabled = true;
        ddlCaoStatus.Enabled = false;

        txtJDRemarks.Disabled = true;
        ddlJDStatus.Enabled = false;

        //txtDDRemarks.Disabled = true;
        //ddlDDStatus.Enabled = false;        
        txtADRemarks.Disabled = true;
        ddlADStatus.Enabled = false;
        txtDRORemarks.Disabled = true;
        ddlDROStatus.Enabled = false;
        txtFARemarks.Disabled = true;
        ddlFAStatus.Enabled = false;
        txtPDRemarks.Disabled = true;
        ddlPDStatus.Enabled = false;

        txtFMRemarks.Disabled = true;
        txtFmAmount.Enabled = false;

        btnSubmit.Visible = false;

        TR_Validator.Visible = txtValRemarks.Value.Length > 3 ? true : false;
        TR_DCMO.Visible = txtDCMORemarks.Value.Length > 3 ? true : false;

        TR_APPROVER_SLIP.Visible = txtConsultant1Remarks.Value.Length > 3 ? true : false;
        //TR_Stage.Visible = lblSTAGE_SETTING.Value.Equals("Y") ? true : false;
        TR_Consultant1.Visible = txtConsultant1Remarks.Value.Length > 3 ? true : false;
        TR_Consultant2.Visible = txtConsultant2Remarks.Value.Length > 3 ? true : false;
        TR_Consultant3.Visible = txtConsultant3Remarks.Value.Length > 3 ? true : false;
        TR_Consultant4.Visible = txtConsultant4Remarks.Value.Length > 3 ? true : false;
        TR_Consultant5.Visible = txtConsultant5Remarks.Value.Length > 3 ? true : false;
        TR_Consultant6.Visible = txtConsultant6Remarks.Value.Length > 3 ? true : false;

        TR_UIIC_PM.Visible = txtUiic_PM_Remarks.Value.Length > 3 ? true : false;
        TR_MO.Visible = txtMORemarks.Value.Length > 3 ? true : false;
        TR_CAO.Visible = txtCaoRemarks.Value.Length > 3 ? true : false;
        TR_JD.Visible = txtJDRemarks.Value.Length > 3 ? true : false;
        //TR_DD.Visible = txtDDRemarks.Value.Length > 3 ? true : false;
        TR_AD.Visible = txtADRemarks.Value.Length > 3 ? true : false;
        TR_DRO.Visible = txtDRORemarks.Value.Length > 3 ? true : false;
        TR_FA.Visible = txtFARemarks.Value.Length > 3 ? true : false;
        TR_PD.Visible = txtPDRemarks.Value.Length > 3 ? true : false;
        TR_FM.Visible = txtFMRemarks.Value.Length > 3 ? true : false;

    }

    private void FillDraftDetails(string refno)
    {
        objHighEndBAL = new HighEndBAL();
        DataSet highEndDs = new DataSet();
        DataTable dt = new DataTable();
        DataTable dtHistory = new DataTable();

        try
        {
            string historyid = Request.QueryString["historyid"] != null ? QueryStringModule.DecryptParam("historyid", Request.QueryString["historyid"].ToString()) : "0";
            highEndDs = objHighEndBAL.GetHighEndDisplay(refno, historyid);
            dt = highEndDs.Tables[0];
            if (dt.Rows.Count > 0)
            {

                DataRow drow = dt.Rows[0];
                btnSubmit.Text = "Update";
                ViewState["HID"] = drow["historyid"].ToString();
                ViewState["TPA_RESPONSE"] = drow["TPA_RESPONSE"].ToString();
                ViewState["TPA_REQUEST"] = drow["TPA_REQUEST"].ToString();

                txtMeetingDate.Text = drow["COMMITTEE_MEETING_DATE1"].ToString() == "01/01/1900" ? string.Empty : drow["COMMITTEE_MEETING_DATE1"].ToString();

                txtPatientName.Text = drow["PATIENT_NAME"].ToString();
                txtFatherName.Text = drow["FATHER_NAME"].ToString();
                txtDateOfBirth.Value = drow["DATE_OF_BIRTH1"].ToString() == "01/01/1900" ? string.Empty : drow["DATE_OF_BIRTH1"].ToString();
                txtFamilyHeadName.Value = drow["FAMILY_HEAD_NAME"].ToString();
                if (ddlGender.Items.FindByValue(drow["GENDER"].ToString().Trim()) != null)
                {
                    ddlGender.ClearSelection();
                    ddlGender.Items.FindByValue(drow["GENDER"].ToString().Trim()).Selected = true;
                }
                GetAffiliatedProvider();
                if (DdlProvider.Items.FindByValue(drow["TPA_CODE"].ToString()) != null)
                {
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByValue(drow["TPA_CODE"].ToString()).Selected = true;
                    fillZone();
                    FillPolicyAmount();
                    TxtVillage.Visible = true;
                }
                if (DDLtpaZone.Items.FindByText(drow["PAYER_ZONE"].ToString()) != null)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByText(drow["PAYER_ZONE"].ToString()).Selected = true;
                }
                txtFamilyCardNo.Text = drow["FAMILY_CARD_NO"].ToString();

                if (!String.IsNullOrEmpty(drow["enrolmentTypeID"].ToString()))
                {
                    hidEnrolmentType.Value = drow["enrolmentTypeID"].ToString();
                    txtEnrolmentTypeDesc.Value = drow["EnrolementTypeDescDisp"].ToString();
                }
                else
                {
                    hidEnrolmentType.Value = "0";
                    txtEnrolmentTypeDesc.Value = "None";
                }
                //txtAadharCardNo.Text = drow["AADHAR_CARD_NO"].ToString();
                ViewState["AADHAR_CARD_NO"] = drow["AADHAR_CARD_NO"].ToString();

                txtage.Value = drow["AGE"].ToString();
                if (DDlage.Items.FindByValue(drow["AGE_Time"].ToString()) != null)
                {
                    DDlage.ClearSelection();
                    DDlage.Items.FindByValue(drow["AGE_Time"].ToString()).Selected = true;
                }
                ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                if (ddlRelationWithHead.Items.FindByText(drow["RELATION_WITH_HEAD"].ToString()) != null)
                {
                    ddlRelationWithHead.ClearSelection();
                    ddlRelationWithHead.Items.FindByText(drow["RELATION_WITH_HEAD"].ToString()).Selected = true;
                }
                if (Convert.ToBoolean(drow["IS_CHILD"].ToString()))
                {
                    string ischild = "1";
                    ddlIsChild.ClearSelection();
                    ddlIsChild.Items.FindByValue(ischild).Selected = true;
                }
                else
                {
                    string ischild = "0";
                    ddlIsChild.ClearSelection();
                    ddlIsChild.Items.FindByValue(ischild).Selected = true;
                }
                txtMobileNo.Value = drow["MOBILE"].ToString();
                TxtCityTB.Text = drow["PATIENT_TALUK"].ToString();
                txtAddress.Value = drow["ADDRESS"].ToString();
                TxtState.Text = drow["PATIENT_STATE"].ToString();
                if (ddlFamilyType.Items.FindByText(drow["FAMILY_TYPE"].ToString()) != null)
                {
                    ddlFamilyType.ClearSelection();
                    ddlFamilyType.Items.FindByText(drow["FAMILY_TYPE"].ToString()).Selected = true;
                }
                if (ddlFamilyCardType.Items.FindByText(drow["FAMILY_CARD_TYPE"].ToString()) != null)
                {
                    ddlFamilyCardType.ClearSelection();
                    ddlFamilyCardType.Items.FindByText(drow["FAMILY_CARD_TYPE"].ToString()).Selected = true;
                }
                ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                if (ddlMaritalStatus.Items.FindByText(drow["MARITAL_STATUS"].ToString()) != null)
                {
                    ddlMaritalStatus.ClearSelection();
                    ddlMaritalStatus.Items.FindByText(drow["MARITAL_STATUS"].ToString()).Selected = true;
                }
                ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                if (ddlmastercast.Items.FindByText(drow["CASTE"].ToString()) != null)
                {
                    ddlmastercast.ClearSelection();
                    ddlmastercast.Items.FindByText(drow["CASTE"].ToString()).Selected = true;
                }
                txtMail.Value = drow["EMAIL"].ToString();
                TxtVillage.Text = drow["PATIENT_VILLAGE"].ToString();
                TxtDistrict.Text = drow["PATIENT_DISTRICT"].ToString();
                TxtCountryTB.Text = drow["PATIENT_COUNTRY"].ToString();
                TxtPostalCodeTB.Text = drow["PINCODE"].ToString();

                TxtTPAID.Text = drow["PR_TPAID"].ToString();
                HidHospcode.Value = drow["HOSP_CODE"].ToString();
                TxtHospital.Text = drow["HOSPNAME"].ToString();

                txtDmoRemarks.Text = drow["REMARKS"].ToString();

                //fillPackages(DdlProvider.SelectedItem.Value.Trim(), HidHospcode.Value.Trim());

                GetMeetingHeldAt(DdlProvider.SelectedItem.Value.Trim(), txtMeetingDate.Text.ToString());
                if (ddlMeeting_HeldAt.Items.FindByValue(drow["MEETING_HELDAT_NO"].ToString()) != null)
                {
                    ddlMeeting_HeldAt.ClearSelection();
                    ddlMeeting_HeldAt.Items.FindByValue(drow["MEETING_HELDAT_NO"].ToString()).Selected = true;

                    GetHighEndPackages(DdlProvider.SelectedItem.Value.Trim(), HidHospcode.Value, drow["MEETING_HELDAT_NO"].ToString());
                }

                if (ddlPackage.Items.FindByText(drow["PACKAGE_PRO"].ToString()) != null)
                {
                    ddlPackage.ClearSelection();
                    ddlPackage.Items.FindByText(drow["PACKAGE_PRO"].ToString()).Selected = true;

                    //string procedure1 = ddlPackage.SelectedItem.Text.ToString().Trim();
                    string procedure1 = drow["PACKAGE_PRO"].ToString();
                    procedure1 = procedure1.Replace(" ", "");
                    ddlPackage.Attributes.Add("onchange", "javascript:OnClientSelectedIndexChangedFun();");

                    if (procedure1 == "CMU0408:AUDITORYBRAINSTEMIMPLANT<6YEARS" || procedure1 == "CMU0407:COCHLEARIMPLANTSURGERY<6YEARS")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:OnClientSelectedIndexChangedFun(); ", true);
                    }
                }
                lblPackageRate.Text = drow["PACKAGE_RATE"].ToString();

                if (ddlPackage.SelectedIndex > 0)
                {
                    string procedure = ddlPackage.SelectedItem.Text.ToString().Trim();
                    fillGrid_Investigation(procedure, drow["HISTORYID"].ToString());
                }

                if (ddlTransplantType.Items.FindByValue(drow["TRANSPLANT_TYPE"].ToString()) != null)
                {
                    ddlTransplantType.ClearSelection();
                    ddlTransplantType.Items.FindByValue(drow["TRANSPLANT_TYPE"].ToString()).Selected = true;
                }

                if (drow["UPLOAD_FILE1"].ToString().Length > 3)
                {
                    LBFile1.Text = drow["UPLOAD_FILE1"].ToString();
                    LBFile1.Visible = true;
                }
                if (drow["UPLOAD_FILE2"].ToString().Length > 3)
                {
                    LBFile2.Text = drow["UPLOAD_FILE2"].ToString();
                    LBFile2.Visible = true;
                }
                if (drow["UPLOAD_FILE3"].ToString().Length > 3)
                {
                    LBFile3.Text = drow["UPLOAD_FILE3"].ToString();
                    LBFile3.Visible = true;
                }
                if (drow["UPLOAD_FILE4"].ToString().Length > 3)
                {
                    LBFile4.Text = drow["UPLOAD_FILE4"].ToString();
                    LBFile4.Visible = true;
                }
                if (drow["UPLOAD_FILE5"].ToString().Length > 3)
                {
                    LBFile5.Text = drow["UPLOAD_FILE5"].ToString();
                    LBFile5.Visible = true;
                }
                if (drow["UPLOAD_FILE6"].ToString().Length > 3)
                {
                    LBFile6.Text = drow["UPLOAD_FILE6"].ToString();
                    LBFile6.Visible = true;
                }
                txtUploadFilesRemarks1.Text = drow["UPLOAD_FILE1_REMARKS"].ToString();
                txtUploadFilesRemarks2.Text = drow["UPLOAD_FILE2_REMARKS"].ToString();
                txtUploadFilesRemarks3.Text = drow["UPLOAD_FILE3_REMARKS"].ToString();
                txtUploadFilesRemarks4.Text = drow["UPLOAD_FILE4_REMARKS"].ToString();
                txtUploadFilesRemarks5.Text = drow["UPLOAD_FILE5_REMARKS"].ToString();
                txtUploadFilesRemarks6.Text = drow["UPLOAD_FILE6_REMARKS"].ToString();

                //Donor details
                if (ddlTransplantType.SelectedIndex > 0 && ddlTransplantType.SelectedItem.Text == "LIVE")
                {
                    tr_donor.Visible = true;
                    if (lblDONOR_VALIDATION.Value.ToString().Equals("Y"))
                    {
                        lblDonor_Name.Visible = true;
                        lblDonor_dob.Visible = true;
                        lblDonor_Age.Visible = true;
                        lblDonor_Gender.Visible = true;
                    }
                    td_grid_donor_header.Visible = GVDonor.Rows.Count > 0 ? true : false;
                    GVDonor.Visible = GVDonor.Rows.Count > 0 ? true : false;
                }

                txtDonor_Name.Text = drow["DONOR_NAME"].ToString();
                txtDonor_FatherName.Text = drow["DONOR_FATHERNAME"].ToString();
                ddlDonor_Relationship.Items.AddRange(objHelperBAL.GetRelation());
                if (ddlDonor_Relationship.Items.FindByText(drow["DONOR_RELATION"].ToString()) != null)
                {
                    ddlDonor_Relationship.ClearSelection();
                    ddlDonor_Relationship.Items.FindByText(drow["DONOR_RELATION"].ToString()).Selected = true;
                }
                txtDonor_DateOfBirth.Value = drow["DONOR_DATE_OF_BIRTH1"].ToString() == "01/01/1900" ? string.Empty : drow["DONOR_DATE_OF_BIRTH1"].ToString();
                txtDonor_Age.Value = drow["DONOR_AGE"].ToString();
                if (ddlDonor_Age.Items.FindByValue(drow["DONOR_AGE_TIME"].ToString()) != null)
                {
                    ddlDonor_Age.ClearSelection();
                    ddlDonor_Age.Items.FindByValue(drow["DONOR_AGE_TIME"].ToString()).Selected = true;
                }
                if (ddlDonor_Gender.Items.FindByValue(drow["DONOR_GENDER"].ToString().Trim()) != null)
                {
                    ddlDonor_Gender.ClearSelection();
                    ddlDonor_Gender.Items.FindByValue(drow["DONOR_GENDER"].ToString().Trim()).Selected = true;
                }

                FillConsultant();
                if (ddlConsultant1.Items.FindByValue(drow["CONSULTANT1"].ToString()) != null)
                {
                    ddlConsultant1.ClearSelection();
                    ddlConsultant1.Items.FindByValue(drow["CONSULTANT1"].ToString()).Selected = true;
                }
                if (ddlConsultant2.Items.FindByValue(drow["CONSULTANT2"].ToString()) != null)
                {
                    ddlConsultant2.ClearSelection();
                    ddlConsultant2.Items.FindByValue(drow["CONSULTANT2"].ToString()).Selected = true;
                }
                if (ddlConsultant3.Items.FindByValue(drow["CONSULTANT3"].ToString()) != null)
                {
                    ddlConsultant3.ClearSelection();
                    ddlConsultant3.Items.FindByValue(drow["CONSULTANT3"].ToString()).Selected = true;
                }

                if (ddlConsultant4.Items.FindByValue(drow["CONSULTANT4"].ToString()) != null)
                {
                    ddlConsultant4.ClearSelection();
                    ddlConsultant4.Items.FindByValue(drow["CONSULTANT4"].ToString()).Selected = true;
                }
                if (ddlConsultant5.Items.FindByValue(drow["CONSULTANT5"].ToString()) != null)
                {
                    ddlConsultant5.ClearSelection();
                    ddlConsultant5.Items.FindByValue(drow["CONSULTANT5"].ToString()).Selected = true;
                }
                if (ddlConsultant6.Items.FindByValue(drow["CONSULTANT6"].ToString()) != null)
                {
                    ddlConsultant6.ClearSelection();
                    ddlConsultant6.Items.FindByValue(drow["CONSULTANT6"].ToString()).Selected = true;
                }

                //BMT
                if (drow["TPA_REQUEST"].ToString() != "DRAFT")
                {
                    lblBMT_SETTING.Value = drow["BMT_SETTING"].ToString();
                    lblSTAGE_SETTING.Value = drow["STAGE_SETTING"].ToString();
                }
                TR_BMT.Visible = lblBMT_SETTING.Value.Equals("Y") ? true : false;
                if (ddlBMT.Items.FindByValue(drow["BMT_TYPE"].ToString()) != null)
                {
                    ddlBMT.ClearSelection();
                    ddlBMT.Items.FindByValue(drow["BMT_TYPE"].ToString()).Selected = true;
                    FillBMTType(ddlBMT.SelectedItem.Value, DdlProvider.SelectedItem.Value);
                }
                if (ddlBMT_SubType.Items.FindByValue(drow["BMT_SUBTYPE"].ToString()) != null)
                {
                    ddlBMT_SubType.ClearSelection();
                    ddlBMT_SubType.Items.FindByValue(drow["BMT_SUBTYPE"].ToString()).Selected = true;
                }

                //Validator details
                if (ddlValidatorStatus.Items.FindByText(drow["VALIDATOR_STATUS"].ToString()) != null)
                {
                    ddlValidatorStatus.ClearSelection();
                    ddlValidatorStatus.Items.FindByText(drow["VALIDATOR_STATUS"].ToString()).Selected = true;
                }
                txtValRemarks.Value = drow["VALIDATOR_REMARKS"].ToString();
                lblValidatorBy.Text = drow["VALIDATOR_BY"].ToString();
                lblValidatorDate.Text = drow["VALIDATOR_DATE1"].ToString();

                //DCMO details
                if (ddlDCMOStatus.Items.FindByText(drow["DCMO_STATUS"].ToString()) != null)
                {
                    ddlDCMOStatus.ClearSelection();
                    ddlDCMOStatus.Items.FindByText(drow["DCMO_STATUS"].ToString()).Selected = true;
                }
                txtDCMORemarks.Value = drow["DCMO_REMARKS"].ToString();
                lblDCMOBy.Text = drow["DCMO_BY"].ToString();
                lblDCMODate.Text = drow["DCMO_DATE1"].ToString();

                ////Approver Details
                //if (ddlApproverStatus.Items.FindByText(drow["APPROVER_STATUS"].ToString()) != null)
                //{
                //    ddlApproverStatus.ClearSelection();
                //    ddlApproverStatus.Items.FindByText(drow["APPROVER_STATUS"].ToString()).Selected = true;
                //}
                //txtApproverRemarks.Value = drow["APPROVER_REMARKS"].ToString();
                //lblApproverBy.Text = drow["APPROVER_BY"].ToString();
                //lblApproverDate.Text = drow["APPROVER_DATE1"].ToString();


                //Consultant1 Details
                if (ddlConsultant1Status.Items.FindByText(drow["CONSULTANT1_STATUS"].ToString()) != null)
                {
                    ddlConsultant1Status.ClearSelection();
                    ddlConsultant1Status.Items.FindByText(drow["CONSULTANT1_STATUS"].ToString()).Selected = true;
                }
                txtConsultant1Remarks.Value = drow["CONSULTANT1_REMARKS"].ToString();
                txtConsultant1Diagnosis.Value = drow["CONSULTANT1_DIAGNOSIS"].ToString();
                lblConsultant1By.Text = drow["CONSULTANT1_BY"].ToString();
                lblConsultant1Date.Text = drow["CONSULTANT1_DATE1"].ToString();


                //Consultant2 Details
                if (ddlConsultant2Status.Items.FindByText(drow["CONSULTANT2_STATUS"].ToString()) != null)
                {
                    ddlConsultant2Status.ClearSelection();
                    ddlConsultant2Status.Items.FindByText(drow["CONSULTANT2_STATUS"].ToString()).Selected = true;
                }
                txtConsultant2Remarks.Value = drow["CONSULTANT2_REMARKS"].ToString();
                txtConsultant2Diagnosis.Value = drow["CONSULTANT2_DIAGNOSIS"].ToString();
                lblConsultant2By.Text = drow["CONSULTANT2_BY"].ToString();
                lblConsultant2Date.Text = drow["CONSULTANT2_DATE1"].ToString();

                //Consultant3 Details
                if (ddlConsultant3Status.Items.FindByText(drow["CONSULTANT3_STATUS"].ToString()) != null)
                {
                    ddlConsultant3Status.ClearSelection();
                    ddlConsultant3Status.Items.FindByText(drow["CONSULTANT3_STATUS"].ToString()).Selected = true;
                }
                txtConsultant3Remarks.Value = drow["CONSULTANT3_REMARKS"].ToString();
                txtConsultant3Diagnosis.Value = drow["CONSULTANT3_DIAGNOSIS"].ToString();
                lblConsultant3By.Text = drow["CONSULTANT3_BY"].ToString();
                lblConsultant3Date.Text = drow["CONSULTANT3_DATE1"].ToString();

                //Consultant4 Details
                if (ddlConsultant4Status.Items.FindByText(drow["CONSULTANT4_STATUS"].ToString()) != null)
                {
                    ddlConsultant4Status.ClearSelection();
                    ddlConsultant4Status.Items.FindByText(drow["CONSULTANT4_STATUS"].ToString()).Selected = true;
                }
                txtConsultant4Remarks.Value = drow["CONSULTANT4_REMARKS"].ToString();
                txtConsultant4Diagnosis.Value = drow["CONSULTANT4_DIAGNOSIS"].ToString();
                lblConsultant4By.Text = drow["CONSULTANT4_BY"].ToString();
                lblConsultant4Date.Text = drow["CONSULTANT4_DATE1"].ToString();

                //Consultant5 Details
                if (ddlConsultant5Status.Items.FindByText(drow["CONSULTANT5_STATUS"].ToString()) != null)
                {
                    ddlConsultant5Status.ClearSelection();
                    ddlConsultant5Status.Items.FindByText(drow["CONSULTANT5_STATUS"].ToString()).Selected = true;
                }
                txtConsultant5Remarks.Value = drow["CONSULTANT5_REMARKS"].ToString();
                txtConsultant5Diagnosis.Value = drow["CONSULTANT5_DIAGNOSIS"].ToString();
                lblConsultant5By.Text = drow["CONSULTANT5_BY"].ToString();
                lblConsultant5Date.Text = drow["CONSULTANT5_DATE1"].ToString();

                //Consultant6 Details
                if (ddlConsultant6Status.Items.FindByText(drow["CONSULTANT6_STATUS"].ToString()) != null)
                {
                    ddlConsultant6Status.ClearSelection();
                    ddlConsultant6Status.Items.FindByText(drow["CONSULTANT6_STATUS"].ToString()).Selected = true;
                }
                txtConsultant6Remarks.Value = drow["CONSULTANT6_REMARKS"].ToString();
                txtConsultant6Diagnosis.Value = drow["CONSULTANT6_DIAGNOSIS"].ToString();
                lblConsultant6By.Text = drow["CONSULTANT6_BY"].ToString();
                lblConsultant6Date.Text = drow["CONSULTANT6_DATE1"].ToString();

                if (ddlUiic_PM_Status.Items.FindByText(drow["UIIC_PM_STATUS"].ToString()) != null)
                {
                    ddlUiic_PM_Status.ClearSelection();
                    ddlUiic_PM_Status.Items.FindByText(drow["UIIC_PM_STATUS"].ToString()).Selected = true;
                }
                txtUiic_PM_Remarks.Value = drow["UIIC_PM_REMARKS"].ToString();
                lblUiic_PM_By.Text = drow["UIIC_PM_BY"].ToString();
                lblUiic_PM_Date.Text = drow["UIIC_PM_DATE1"].ToString();

                if (ddlMOStatus.Items.FindByText(drow["MO_STATUS"].ToString()) != null)
                {
                    ddlMOStatus.ClearSelection();
                    ddlMOStatus.Items.FindByText(drow["MO_STATUS"].ToString()).Selected = true;
                }
                txtMORemarks.Value = drow["MO_REMARKS"].ToString();
                lblMoBy.Text = drow["MO_BY"].ToString();
                lblMoDate.Text = drow["MO_DATE1"].ToString();

                if (ddlCaoStatus.Items.FindByText(drow["CAO_STATUS"].ToString()) != null)
                {
                    ddlCaoStatus.ClearSelection();
                    ddlCaoStatus.Items.FindByText(drow["CAO_STATUS"].ToString()).Selected = true;
                }
                txtCaoRemarks.Value = drow["CAO_REMARKS"].ToString();
                lblCaoBy.Text = drow["CAO_BY"].ToString();
                lblCaoDate.Text = drow["CAO_DATE1"].ToString();

                if (ddlJDStatus.Items.FindByText(drow["JD_STATUS"].ToString()) != null)
                {
                    ddlJDStatus.ClearSelection();
                    ddlJDStatus.Items.FindByText(drow["JD_STATUS"].ToString()).Selected = true;
                }
                txtJDRemarks.Value = drow["JD_REMARKS"].ToString();
                lblJdBy.Text = drow["JD_BY"].ToString();
                lblJdDate.Text = drow["JD_DATE1"].ToString();


                //if (ddlDDStatus.Items.FindByText(drow["DD_STATUS"].ToString()) != null)
                //{
                //    ddlDDStatus.ClearSelection();
                //    ddlDDStatus.Items.FindByText(drow["DD_STATUS"].ToString()).Selected = true;
                //}
                //txtDDRemarks.Value = drow["DD_REMARKS"].ToString();
                //lblDdBy.Text = drow["DD_BY"].ToString();
                //lblDdDate.Text = drow["DD_DATE1"].ToString();

                if (ddlADStatus.Items.FindByText(drow["AD_STATUS"].ToString()) != null)
                {
                    ddlADStatus.ClearSelection();
                    ddlADStatus.Items.FindByText(drow["AD_STATUS"].ToString()).Selected = true;
                }
                txtADRemarks.Value = drow["AD_REMARKS"].ToString();
                lblAdBy.Text = drow["AD_BY"].ToString();
                lblAdDate.Text = drow["AD_DATE1"].ToString();

                if (ddlDROStatus.Items.FindByText(drow["DRO_STATUS"].ToString()) != null)
                {
                    ddlDROStatus.ClearSelection();
                    ddlDROStatus.Items.FindByText(drow["DRO_STATUS"].ToString()).Selected = true;
                }
                txtDRORemarks.Value = drow["DRO_REMARKS"].ToString();
                lblDroBy.Text = drow["DRO_BY"].ToString();
                lblDroDate.Text = drow["DRO_DATE1"].ToString();

                if (ddlFAStatus.Items.FindByText(drow["FA_STATUS"].ToString()) != null)
                {
                    ddlFAStatus.ClearSelection();
                    ddlFAStatus.Items.FindByText(drow["FA_STATUS"].ToString()).Selected = true;
                }
                txtFARemarks.Value = drow["FA_REMARKS"].ToString();
                lblFaBy.Text = drow["FA_BY"].ToString();
                lblFaDate.Text = drow["FA_DATE1"].ToString();

                if (ddlPDStatus.Items.FindByText(drow["PD_STATUS"].ToString()) != null)
                {
                    ddlPDStatus.ClearSelection();
                    ddlPDStatus.Items.FindByText(drow["PD_STATUS"].ToString()).Selected = true;
                }
                txtPDRemarks.Value = drow["PD_REMARKS"].ToString();
                lblPdBy.Text = drow["PD_BY"].ToString();
                lblPdDate.Text = drow["PD_DATE1"].ToString();

                txtFmAmount.Text = drow["FM_AMOUNT"].ToString();
                txtFMRemarks.Value = drow["FM_REMARKS"].ToString();
                lblFmBy.Text = drow["FM_BY"].ToString();
                lblFmDate.Text = drow["FM_DATE1"].ToString();


                //Approver Slip Details
                txtCmCellPettionNo.Text = drow["CM_CELL_PETITION_NO"].ToString();
                txtPresentingComplaint.InnerText = drow["PRESENTING_COMPLAINT"].ToString();
                txtSignficantPastIllness.InnerText = drow["SIGNIFICANT_PAST_ILLNESS"].ToString();
                txtPositiveClinicalFindings.InnerText = drow["POSITIVE_CLINICAL_FINDINGS"].ToString();
                txtProvisionalDiagnosis.InnerText = drow["PROVISIONAL_DIAGNOSIS"].ToString();
                txtInvestigationDiagnosis.InnerText = drow["INVESTIGATION_DIAGNOSIS"].ToString();
                txtDeclartionBy.InnerText = drow["DECLARTION_BY_TREATING_CONSULTANT"].ToString();
                txtBenificiaryFinancialReport.InnerText = drow["BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT"].ToString();
                if (ddlStageLevel.Items.FindByText(drow["STAGE_LEVEL"].ToString()) != null)
                {
                    ddlStageLevel.ClearSelection();
                    ddlStageLevel.Items.FindByText(drow["STAGE_LEVEL"].ToString()).Selected = true;
                }
                txtStage.InnerText = drow["STAGE"].ToString();

                dtHistory = highEndDs.Tables[1];
                HistoryGridView.DataSource = dtHistory;
                HistoryGridView.DataBind();


                string userrole = Convert.ToString(Session["userRole"]);

                if (!userrole.ToLower().Equals("highend dmo"))
                {
                    DisableControls();
                }

                if (userrole.ToLower().Equals("highend dmo"))
                {
                    TR_Validator.Visible = false;
                    TR_DCMO.Visible = false;
                    TR_APPROVER_SLIP.Visible = false;
                    TR_Stage.Visible = false;

                    TR_Consultant1.Visible = false;
                    TR_Consultant2.Visible = false;
                    TR_Consultant3.Visible = false;
                    TR_Consultant4.Visible = false;
                    TR_Consultant5.Visible = false;
                    TR_Consultant6.Visible = false;

                    TR_UIIC_PM.Visible = false;
                    TR_MO.Visible = false;
                    TR_CAO.Visible = false;
                    TR_JD.Visible = false;
                    //TR_DD.Visible = false;
                    TR_AD.Visible = false;
                    TR_DRO.Visible = false;
                    TR_FA.Visible = false;
                    TR_PD.Visible = false;
                    TR_FM.Visible = false;

                    btnDraftSave.Visible = true;
                    btnSubmit.Visible = true;
                    if (drow["TPA_REQUEST"].ToString() == "SUBMITTED" || drow["TPA_REQUEST"].ToString() == "INFO SUBMITTED" || drow["TPA_RESPONSE"].ToString().Contains("DENIED"))
                    {
                        btnSubmit.Visible = false;
                        btnDraftSave.Visible = false;
                    }

                    if (drow["TPA_RESPONSE"].ToString().Contains("PENDING"))
                    {
                        DisableControls_Pending();
                        btnSubmit.Visible = true;

                        txtValRemarks.Disabled = true;
                        ddlValidatorStatus.Enabled = false;

                        txtDCMORemarks.Disabled = true;
                        ddlDCMOStatus.Enabled = false;

                        ApproverSlip("disable");
                        ddlBMT.Enabled = true;
                        ddlBMT_SubType.Enabled = true;

                        txtConsultant1Remarks.Disabled = true;
                        ddlConsultant1Status.Enabled = false;
                        txtConsultant2Remarks.Disabled = true;
                        ddlConsultant2Status.Enabled = false;
                        txtConsultant3Remarks.Disabled = true;
                        ddlConsultant3Status.Enabled = false;

                        txtConsultant4Remarks.Disabled = true;
                        ddlConsultant4Status.Enabled = false;
                        txtConsultant5Remarks.Disabled = true;
                        ddlConsultant5Status.Enabled = false;
                        txtConsultant6Remarks.Disabled = true;
                        ddlConsultant6Status.Enabled = false;

                        txtConsultant1Diagnosis.Disabled = true;
                        txtConsultant2Diagnosis.Disabled = true;
                        txtConsultant3Diagnosis.Disabled = true;
                        txtConsultant4Diagnosis.Disabled = true;
                        txtConsultant5Diagnosis.Disabled = true;
                        txtConsultant6Diagnosis.Disabled = true;

                        txtMORemarks.Disabled = true;
                        ddlMOStatus.Enabled = false;
                        txtUiic_PM_Remarks.Disabled = true;
                        ddlUiic_PM_Status.Enabled = false;

                        txtCaoRemarks.Disabled = true;
                        ddlCaoStatus.Enabled = false;
                        txtJDRemarks.Disabled = true;
                        ddlJDStatus.Enabled = false;
                        //txtDDRemarks.Disabled = true;
                        //ddlDDStatus.Enabled = false;
                        txtADRemarks.Disabled = true;
                        ddlADStatus.Enabled = false;
                        txtDRORemarks.Disabled = true;
                        ddlDROStatus.Enabled = false;
                        txtFARemarks.Disabled = true;
                        ddlFAStatus.Enabled = false;
                        txtPDRemarks.Disabled = true;
                        ddlPDStatus.Enabled = false;

                        TR_Validator.Visible = txtValRemarks.Value.Length > 3 ? true : false;
                        TR_DCMO.Visible = txtDCMORemarks.Value.Length > 3 ? true : false;

                        TR_APPROVER_SLIP.Visible = txtConsultant1Remarks.Value.Length > 3 ? true : false;
                        TR_Stage.Visible = lblSTAGE_SETTING.Value.Equals("Y") ? true : false;
                        TR_Consultant1.Visible = txtConsultant1Remarks.Value.Length > 3 ? true : false;
                        TR_Consultant2.Visible = txtConsultant2Remarks.Value.Length > 3 ? true : false;
                        TR_Consultant3.Visible = txtConsultant3Remarks.Value.Length > 3 ? true : false;
                        TR_Consultant4.Visible = txtConsultant4Remarks.Value.Length > 3 ? true : false;
                        TR_Consultant5.Visible = txtConsultant5Remarks.Value.Length > 3 ? true : false;
                        TR_Consultant6.Visible = txtConsultant6Remarks.Value.Length > 3 ? true : false;

                        TR_UIIC_PM.Visible = txtUiic_PM_Remarks.Value.Length > 3 ? true : false;
                        TR_MO.Visible = txtMORemarks.Value.Length > 3 ? true : false;
                        TR_CAO.Visible = txtCaoRemarks.Value.Length > 3 ? true : false;
                        TR_JD.Visible = txtJDRemarks.Value.Length > 3 ? true : false;
                        //TR_DD.Visible = txtDDRemarks.Value.Length > 3 ? true : false;
                        TR_AD.Visible = txtADRemarks.Value.Length > 3 ? true : false;
                        TR_DRO.Visible = txtDRORemarks.Value.Length > 3 ? true : false;
                        TR_FA.Visible = txtFARemarks.Value.Length > 3 ? true : false;
                        TR_PD.Visible = txtPDRemarks.Value.Length > 3 ? true : false;
                        TR_FM.Visible = txtFMRemarks.Value.Length > 3 ? true : false;
                    }
                    else if (drow["TPA_RESPONSE"].ToString().Length > 3)
                    {
                        DisableControls();
                    }

                    //if (drow["TPA_RESPONSE"].ToString().Length == 0)
                    //{
                    //    TR_APPROVER_SLIP.Visible = false;
                    //}
                }

                if (userrole.ToLower().Equals("highend validator"))
                {
                    //TR_APPROVER_SLIP.Visible = false;

                    if (drow["TPA_RESPONSE"].ToString().Length == 0)
                    {
                        TR_Validator.Visible = true;
                        TR_Validator_Date.Visible = false;
                        ddlValidatorStatus.Enabled = true;
                        txtValRemarks.Disabled = false;
                        TR_Stage.Visible = false;
                        btnSubmit.Visible = true;
                    }
                    //if (drow["TPA_RESPONSE"].ToString() == "VALIDATED")
                    //{
                    //    TR_Stage.Visible = false;
                    //}
                }

                if (userrole.ToLower().Equals("highend dcmo"))
                {
                    if (drow["TPA_RESPONSE"].ToString() == "VALIDATED")
                    {
                        TR_DCMO.Visible = true;
                        TR_DCMO_Date.Visible = false;
                        ddlDCMOStatus.Enabled = true;
                        txtDCMORemarks.Disabled = false;
                        TR_Stage.Visible = false;
                        btnSubmit.Visible = true;
                    }
                    //if (drow["TPA_RESPONSE"].ToString() == "APPROVED-DCMO")
                    //{
                    //    TR_Stage.Visible = false;
                    //}

                }

                if (userrole.ToLower().Equals("highend consultant"))
                {
                    ApproverSlip("disable");
                    //if (drow["TPA_RESPONSE"].ToString() == "VALIDATED")
                    if (!String.IsNullOrEmpty(drow["DCMO_BY"].ToString()) && ddlConsultant1.SelectedIndex > 0 && String.IsNullOrEmpty(drow["CONSULTANT1_BY"].ToString()))
                    {
                        TR_APPROVER_SLIP.Visible = true;
                        TR_Stage.Visible = lblSTAGE_SETTING.Value.Equals("Y") ? true : false;
                        if (ddlConsultant1.SelectedItem.Value == Session["userid"].ToString() && String.IsNullOrEmpty(drow["UIIC_PM_BY"].ToString()) && (drow["TPA_RESPONSE"].ToString().Contains("APPROVED") || drow["TPA_RESPONSE"].ToString() == "VALIDATED-DCMO"))
                        {
                            ApproverSlip("enable");


                            TR_Consultant1.Visible = true;
                            TR_Consultant1_Date.Visible = false;
                            ddlConsultant1Status.Enabled = true;
                            txtConsultant1Remarks.Disabled = false;
                            txtConsultant1Diagnosis.Disabled = false;

                            btnSubmit.Visible = true;
                        }
                        //else
                        //{
                        //    	ApproverSlip("disable");
                        //}
                    }

                    //if (drow["TPA_RESPONSE"].ToString() == "APPROVED-CONSULTANT1")
                    if (!String.IsNullOrEmpty(drow["DCMO_BY"].ToString()) && ddlConsultant2.SelectedIndex > 0 && String.IsNullOrEmpty(drow["CONSULTANT2_BY"].ToString()))
                    {
                        TR_APPROVER_SLIP.Visible = true;
                        TR_Stage.Visible = lblSTAGE_SETTING.Value.Equals("Y") ? true : false;
                        if (ddlConsultant2.SelectedItem.Value == Session["userid"].ToString() && String.IsNullOrEmpty(drow["UIIC_PM_BY"].ToString()) && (drow["TPA_RESPONSE"].ToString().Contains("APPROVED") || drow["TPA_RESPONSE"].ToString() == "VALIDATED-DCMO"))
                        {
                            ApproverSlip("enable");

                            TR_Consultant2.Visible = true;
                            TR_Consultant2_Date.Visible = false;
                            ddlConsultant2Status.Enabled = true;
                            txtConsultant2Remarks.Disabled = false;
                            txtConsultant2Diagnosis.Disabled = false;

                            btnSubmit.Visible = true;
                        }
                        //else
                        //{
                        //    ApproverSlip("disable");
                        //}
                    }

                    //if (drow["TPA_RESPONSE"].ToString() == "APPROVED-CONSULTANT2" && ddlConsultant3.SelectedIndex > 0)
                    if (!String.IsNullOrEmpty(drow["DCMO_BY"].ToString()) && ddlConsultant3.SelectedIndex > 0 && String.IsNullOrEmpty(drow["CONSULTANT3_BY"].ToString()))
                    {
                        TR_APPROVER_SLIP.Visible = true;
                        TR_Stage.Visible = lblSTAGE_SETTING.Value.Equals("Y") ? true : false;
                        if (ddlConsultant3.SelectedItem.Value == Session["userid"].ToString() && String.IsNullOrEmpty(drow["UIIC_PM_BY"].ToString()) && (drow["TPA_RESPONSE"].ToString().Contains("APPROVED") || drow["TPA_RESPONSE"].ToString() == "VALIDATED-DCMO"))
                        {
                            TR_Consultant3.Visible = true;
                            TR_Consultant3_Date.Visible = false;
                            ddlConsultant3Status.Enabled = true;
                            txtConsultant3Remarks.Disabled = false;
                            txtConsultant3Diagnosis.Disabled = false;

                            btnSubmit.Visible = true;
                            ApproverSlip("enable");
                        }
                        //else
                        //{
                        //    ApproverSlip("disable");
                        //}
                    }

                    //if (drow["TPA_RESPONSE"].ToString() == "APPROVED-CONSULTANT3" && ddlConsultant4.SelectedIndex > 0)
                    if (!String.IsNullOrEmpty(drow["DCMO_BY"].ToString()) && ddlConsultant4.SelectedIndex > 0 && String.IsNullOrEmpty(drow["CONSULTANT4_BY"].ToString()))
                    {
                        TR_APPROVER_SLIP.Visible = true;
                        TR_Stage.Visible = lblSTAGE_SETTING.Value.Equals("Y") ? true : false;
                        if (ddlConsultant4.SelectedItem.Value == Session["userid"].ToString() && String.IsNullOrEmpty(drow["UIIC_PM_BY"].ToString()) && (drow["TPA_RESPONSE"].ToString().Contains("APPROVED") || drow["TPA_RESPONSE"].ToString() == "VALIDATED-DCMO"))
                        {
                            TR_Consultant4.Visible = true;
                            TR_Consultant4_Date.Visible = false;
                            ddlConsultant4Status.Enabled = true;
                            txtConsultant4Remarks.Disabled = false;
                            txtConsultant4Diagnosis.Disabled = false;

                            btnSubmit.Visible = true;
                            ApproverSlip("enable");
                        }
                        //else
                        //{
                        //    ApproverSlip("disable");
                        //}
                    }

                    //if (drow["TPA_RESPONSE"].ToString() == "APPROVED-CONSULTANT4" && ddlConsultant5.SelectedIndex > 0)
                    if (!String.IsNullOrEmpty(drow["DCMO_BY"].ToString()) && ddlConsultant5.SelectedIndex > 0 && String.IsNullOrEmpty(drow["CONSULTANT5_BY"].ToString()))
                    {
                        TR_APPROVER_SLIP.Visible = true;
                        TR_Stage.Visible = lblSTAGE_SETTING.Value.Equals("Y") ? true : false;
                        if (ddlConsultant5.SelectedItem.Value == Session["userid"].ToString() && String.IsNullOrEmpty(drow["UIIC_PM_BY"].ToString()) && (drow["TPA_RESPONSE"].ToString().Contains("APPROVED") || drow["TPA_RESPONSE"].ToString() == "VALIDATED-DCMO"))
                        {
                            TR_Consultant5.Visible = true;
                            TR_Consultant5_Date.Visible = false;
                            ddlConsultant5Status.Enabled = true;
                            txtConsultant5Remarks.Disabled = false;
                            txtConsultant5Diagnosis.Disabled = false;

                            btnSubmit.Visible = true;
                            ApproverSlip("enable");
                        }
                        //else
                        //{
                        //    ApproverSlip("disable");
                        //}
                    }

                    //if (drow["TPA_RESPONSE"].ToString() == "APPROVED-CONSULTANT5" && ddlConsultant6.SelectedIndex > 0)
                    if (!String.IsNullOrEmpty(drow["DCMO_BY"].ToString()) && ddlConsultant6.SelectedIndex > 0 && String.IsNullOrEmpty(drow["CONSULTANT6_BY"].ToString()))
                    {
                        TR_APPROVER_SLIP.Visible = true;
                        TR_Stage.Visible = lblSTAGE_SETTING.Value.Equals("Y") ? true : false;
                        if (ddlConsultant6.SelectedItem.Value == Session["userid"].ToString() && String.IsNullOrEmpty(drow["UIIC_PM_BY"].ToString()) && (drow["TPA_RESPONSE"].ToString().Contains("APPROVED") || drow["TPA_RESPONSE"].ToString() == "VALIDATED-DCMO"))
                        {
                            TR_Consultant6.Visible = true;
                            TR_Consultant6_Date.Visible = false;
                            ddlConsultant6Status.Enabled = true;
                            txtConsultant6Remarks.Disabled = false;
                            txtConsultant6Diagnosis.Disabled = false;

                            btnSubmit.Visible = true;
                            ApproverSlip("enable");
                        }
                        //else
                        //{
                        //    ApproverSlip("disable");
                        //}
                    }
                }

                if (userrole.ToLower().Equals("highend uiic project manager"))
                {
                    if (String.IsNullOrEmpty(drow["UIIC_PM_BY"].ToString()))
                    {
                        //string chkStatus = ddlConsultant3Status.SelectedIndex > 0 ? "APPROVED-CONSULTANT3" : "APPROVED-CONSULTANT2";
                        string chkStatus = string.Empty;
                        if (ddlConsultant6Status.SelectedIndex > 0)
                            chkStatus = "APPROVED-CONSULTANT6";
                        else if (ddlConsultant5Status.SelectedIndex > 0)
                            chkStatus = "APPROVED-CONSULTANT5";
                        else if (ddlConsultant4Status.SelectedIndex > 0)
                            chkStatus = "APPROVED-CONSULTANT4";
                        else if (ddlConsultant3Status.SelectedIndex > 0)
                            chkStatus = "APPROVED-CONSULTANT3";
                        else
                            chkStatus = "APPROVED-CONSULTANT2";

                        //if (drow["TPA_RESPONSE"].ToString() == chkStatus)
                        if (((ddlConsultant1.SelectedIndex == 0) || (ddlConsultant1.SelectedIndex > 0 && ddlConsultant1Status.SelectedIndex > 0 && ddlConsultant1Status.SelectedItem.Text == "APPROVED-CONSULTANT1"))
                             && ((ddlConsultant2.SelectedIndex == 0) || (ddlConsultant2.SelectedIndex > 0 && ddlConsultant2Status.SelectedIndex > 0 && ddlConsultant2Status.SelectedItem.Text == "APPROVED-CONSULTANT2"))
                             && ((ddlConsultant3.SelectedIndex == 0) || (ddlConsultant3.SelectedIndex > 0 && ddlConsultant3Status.SelectedIndex > 0 && ddlConsultant3Status.SelectedItem.Text == "APPROVED-CONSULTANT3"))
                             && ((ddlConsultant4.SelectedIndex == 0) || (ddlConsultant4.SelectedIndex > 0 && ddlConsultant4Status.SelectedIndex > 0 && ddlConsultant4Status.SelectedItem.Text == "APPROVED-CONSULTANT4"))
                             && ((ddlConsultant5.SelectedIndex == 0) || (ddlConsultant5.SelectedIndex > 0 && ddlConsultant5Status.SelectedIndex > 0 && ddlConsultant5Status.SelectedItem.Text == "APPROVED-CONSULTANT5"))
                             && ((ddlConsultant6.SelectedIndex == 0) || (ddlConsultant6.SelectedIndex > 0 && ddlConsultant6Status.SelectedIndex > 0 && ddlConsultant6Status.SelectedItem.Text == "APPROVED-CONSULTANT6"))
                        )
                        {
                            TR_UIIC_PM.Visible = true;
                            TR_UIIC_PM_Date.Visible = false;
                            ddlUiic_PM_Status.Enabled = true;
                            txtUiic_PM_Remarks.Disabled = false;
                            ApproverSlip("enable");

                            btnSubmit.Visible = true;
                        }
                    }
                }

                if (userrole.ToLower().Equals("highend mo"))
                {
                    if (drow["TPA_RESPONSE"].ToString() == "APPROVED-UIIC PM")
                    {
                        TR_MO.Visible = true;
                        TR_MO_Date.Visible = false;
                        ddlMOStatus.Enabled = true;
                        txtMORemarks.Disabled = false;
                        ApproverSlip("enable");

                        btnSubmit.Visible = true;
                    }
                }


                //if (userrole.ToLower().Equals("highend cao"))
                //{
                //    if (drow["TPA_RESPONSE"].ToString() == "APPROVED-MO")
                //    {
                //        TR_CAO.Visible = true;
                //        TR_CAO_Date.Visible = false;
                //        ddlCaoStatus.Enabled = true;
                //        txtCaoRemarks.Disabled = false;
                //        btnSubmit.Visible = true;
                //    }
                //}

                //if (userrole.ToLower().Equals("highend dd"))
                //{
                //    if (drow["TPA_RESPONSE"].ToString() == "APPROVED-MO")
                //    {
                //        TR_DD.Visible = true;
                //        TR_DD_Date.Visible = false;
                //        ddlDDStatus.Enabled = true;
                //        txtDDRemarks.Disabled = false;
                //        btnSubmit.Visible = true;
                //    }
                //}

                if (userrole.ToLower().Equals("highend jd"))
                {
                    if (drow["TPA_RESPONSE"].ToString() == "APPROVED-MO")
                    {
                        TR_JD.Visible = true;
                        TR_JD_Date.Visible = false;
                        ddlJDStatus.Enabled = true;
                        txtJDRemarks.Disabled = false;
                        btnSubmit.Visible = true;
                    }
                }

                //if (userrole.ToLower().Equals("highend dd"))
                //{

                //    if (drow["TPA_RESPONSE"].ToString() == "APPROVED-CAO")
                //    {
                //        TR_DD.Visible = true;
                //        TR_DD_Date.Visible = false;
                //        ddlDDStatus.Enabled = true;
                //        txtDDRemarks.Disabled = false;
                //        btnSubmit.Visible = true;
                //    }
                //}

                //if (userrole.ToLower().Equals("highend ad"))
                //{
                //    if (drow["TPA_RESPONSE"].ToString() == "APPROVED-DD")
                //    {
                //        TR_AD.Visible = true;
                //        TR_AD_Date.Visible = false;
                //        ddlADStatus.Enabled = true;
                //        txtADRemarks.Disabled = false;
                //        btnSubmit.Visible = true;
                //    }
                //}

                if (userrole.ToLower().Equals("highend dro"))
                {
                    if (drow["TPA_RESPONSE"].ToString() == "APPROVED-JD")
                    {
                        TR_DRO.Visible = true;
                        TR_DRO_Date.Visible = false;
                        ddlDROStatus.Enabled = true;
                        txtDRORemarks.Disabled = false;
                        btnSubmit.Visible = true;
                    }
                }

                //if (userrole.ToLower().Equals("highend fa"))
                //{
                //    if (drow["TPA_RESPONSE"].ToString() == "APPROVED-DRO")
                //    {
                //        TR_FA.Visible = true;
                //        TR_FA_Date.Visible = false;
                //        ddlFAStatus.Enabled = true;
                //        txtFARemarks.Disabled = false;
                //        btnSubmit.Visible = true;
                //    }
                //}

                if (userrole.ToLower().Equals("highend pd"))
                {
                    if (drow["TPA_RESPONSE"].ToString() == "APPROVED-DRO")
                    {
                        TR_PD.Visible = true;
                        TR_PD_Date.Visible = false;
                        ddlPDStatus.Enabled = true;
                        txtPDRemarks.Disabled = false;
                        btnSubmit.Visible = true;
                    }
                }

                if (userrole.ToLower().Equals("highend finance manager"))
                {
                    if (drow["TPA_RESPONSE"].ToString() == "APPROVED-PD" && drow["FM_STATUS"].ToString() == "UNPAID")
                    {
                        TR_FM.Visible = true;
                        TR_FM_Date.Visible = false;
                        txtFmAmount.Enabled = true;
                        txtFMRemarks.Disabled = false;
                        btnSubmit.Visible = true;
                    }
                }


                if (Request.QueryString["refno"] == null)
                {
                    BtnUnlock.Visible = false;
                    btnSubmit.Visible = true;
                }
                if (userrole.ToLower().Contains("viewer"))
                {
                    btnSubmit.Visible = false;
                }

                if (drow["TPA_REQUEST"].ToString() == "DRAFT")
                {
                    btnSubmit.Visible = true;
                }
                if (Request.QueryString["historyid"] != null)
                {
                    DisableControls();
                    BtnUnlock.Visible = false;
                    btnSubmit.Visible = false;
                }

                if (drow["TPA_RESPONSE"].ToString() == "APPROVED-PD")
                {
                    HyperLinkPatientLetter.Visible = true;
                    string meetingParam = drow["COMMITTEE_MEETING_ID"].ToString();
                    string refnoParam = drow["refno"].ToString();
                    string lettertypeParam = "patient";
                    string tpacodeParam = drow["TPA_CODE"].ToString();

                    HyperLinkPatientLetter.NavigateUrl = QueryStringModule.Encrypt("MeetingApproveLetterPrint.aspx?meetingId=" + meetingParam + "&REFNO=" + refnoParam + "&lettertype=" + lettertypeParam + "&entitycode=" + tpacodeParam);

                    //HyperLinkPatientLetter.NavigateUrl = "MeetingApproveLetterPrint.aspx?meetingId=" + drow["COMMITTEE_MEETING_ID"].ToString() + "&REFNO=" + refno + "&lettertype=patient";
                }


                if (ddlMOStatus.SelectedIndex > 0)
                {
                    HyperLinkApproverSlip.Visible = true;
                    HyperLinkApproverSlip.NavigateUrl = QueryStringModule.Encrypt("HighEndApproverSlipPrint.aspx?refno=" + refno);
                    //HyperLinkPatientLetter.Visible = true;
                    //HyperLinkPatientLetter.NavigateUrl = QueryStringModule.Encrypt("MeetingApproveLetterPrint.aspx?meetingId=" + drow["COMMITTEE_MEETING_ID"].ToString() + " &REFNO=" + refno + "&lettertype=patient");


                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillDraftDetails ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillDraftDetails ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fillZone();
            FillConsultant();
            FillPolicyAmount();
            txtMeetingDate_TextChanged(null, null);
            //ddlMeeting_HeldAt_SelectedIndexChanged(null, null);
            //ddlPackage_SelectedIndexChanged(null, null);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("PageDdlProvider_SelectedIndexChanged_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void FillConsultant()
    {
        try
        {
            //Fill Consultant
            objHighEndBAL = new HighEndBAL();
            DataTable dtC1 = dtC1 = new DataTable();
            dtC1 = objHighEndBAL.GetUsersByUserRole(DdlProvider.SelectedItem.Value, "HighEnd Consultant");

            ddlConsultant1.DataSource = dtC1;
            ddlConsultant1.DataTextField = Convert.ToString(dtC1.Columns[1]);
            ddlConsultant1.DataValueField = Convert.ToString(dtC1.Columns[0]);
            ddlConsultant1.DataBind();
            ddlConsultant1.Items.Insert(0, "Select");
            ddlConsultant1.Items[0].Value = "0";
            ddlConsultant1.SelectedIndex = 0;

            ddlConsultant2.DataSource = dtC1;
            ddlConsultant2.DataTextField = Convert.ToString(dtC1.Columns[1]);
            ddlConsultant2.DataValueField = Convert.ToString(dtC1.Columns[0]);
            ddlConsultant2.DataBind();
            ddlConsultant2.Items.Insert(0, "Select");
            ddlConsultant2.Items[0].Value = "0";
            ddlConsultant2.SelectedIndex = 0;

            ddlConsultant3.DataSource = dtC1;
            ddlConsultant3.DataTextField = Convert.ToString(dtC1.Columns[1]);
            ddlConsultant3.DataValueField = Convert.ToString(dtC1.Columns[0]);
            ddlConsultant3.DataBind();
            ddlConsultant3.Items.Insert(0, "Select");
            ddlConsultant3.Items[0].Value = "0";
            ddlConsultant3.SelectedIndex = 0;

            ddlConsultant4.DataSource = dtC1;
            ddlConsultant4.DataTextField = Convert.ToString(dtC1.Columns[1]);
            ddlConsultant4.DataValueField = Convert.ToString(dtC1.Columns[0]);
            ddlConsultant4.DataBind();
            ddlConsultant4.Items.Insert(0, "Select");
            ddlConsultant4.Items[0].Value = "0";
            ddlConsultant4.SelectedIndex = 0;

            ddlConsultant5.DataSource = dtC1;
            ddlConsultant5.DataTextField = Convert.ToString(dtC1.Columns[1]);
            ddlConsultant5.DataValueField = Convert.ToString(dtC1.Columns[0]);
            ddlConsultant5.DataBind();
            ddlConsultant5.Items.Insert(0, "Select");
            ddlConsultant5.Items[0].Value = "0";
            ddlConsultant5.SelectedIndex = 0;

            ddlConsultant6.DataSource = dtC1;
            ddlConsultant6.DataTextField = Convert.ToString(dtC1.Columns[1]);
            ddlConsultant6.DataValueField = Convert.ToString(dtC1.Columns[0]);
            ddlConsultant6.DataBind();
            ddlConsultant6.Items.Insert(0, "Select");
            ddlConsultant6.Items[0].Value = "0";
            ddlConsultant6.SelectedIndex = 0;
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("TxtTPAID_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("TxtTPAID_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void TxtTPAID_TextChanged(object sender, EventArgs e)
    {
        try
        {
            btnSrchCardNo_Click(sender, e);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("TxtTPAID_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("TxtTPAID_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void txtFamilyCardNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            btnSrchCardNo_Click1(sender, e);

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtFamilyCardNo_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtFamilyCardNo_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected void btnSrchCardNo_Click(object sender, EventArgs e)
    {
        try
        {
            ClearFields();
            string cardno = TxtTPAID.Text.Trim();
            HidTpaid.Value = cardno;
            ViewState["SearchKey"] = "URN";

            if (cardno.Length != 22)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter 22 digits URN Number.');", true);
            }

            if (cardno.Length == 22)
            {
                LoadMembInfo(cardno);
            }
            else
            {
                txtPatientName.Visible = true;
                ddlDependents.Visible = false;
                lblDependents.Visible = false;
            }
            ddlGender.Enabled = true;
            ddlRelationWithHead.Enabled = true;

            if (TxtTPAID.Text.Length == 22 && txtFamilyCardNo.Text.Length > 3)
            {
                int intBsiCount = getSearchBsiDetails(TxtTPAID.Text.Trim(), txtFamilyCardNo.Text.Trim(), DdlProvider.SelectedItem.Value);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSrchCardNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSrchCardNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSrchCardNo_Click1(object sender, EventArgs e)
    {
        ClearFields();
        //txtPatientName.Visible = false;

        string cardno = txtFamilyCardNo.Text.Trim();
        if (cardno.Contains("\\"))
        {
            cardno = cardno.Replace("\\", "");
        }
        if (cardno.Contains("/"))
        {
            cardno = cardno.Replace("/", "");
        }
        if (cardno.Contains(" "))
        {
            cardno = cardno.Replace(" ", "");
        }
        if (cardno.Contains("-"))
        {
            cardno = cardno.Replace(" ", "");
        }
        ViewState["SearchKey"] = "CARDNO";
        if (cardno.Length > 3)
        {
            LoadFamilyCardMembInfo(cardno);
        }
        else
        {
            txtPatientName.Visible = true;
            ddlDependents.Visible = false;
            lblDependents.Visible = false;
        }
        ddlGender.Enabled = true;
        ddlRelationWithHead.Enabled = true;

        if (TxtTPAID.Text.Length == 22 && txtFamilyCardNo.Text.Length > 3)
        {
            int intBsiCount = getSearchBsiDetails(TxtTPAID.Text.Trim(), txtFamilyCardNo.Text.Trim(), DdlProvider.SelectedItem.Value);
        }
    }

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        string refno = "";
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            refno = HyperLinkRefNo.Text.Trim();
            string cachkey = "HIGHENDDRAFT" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "HighEnd Draft for Ref No: " + refno + " has been Unlocked. \n ";
            Response.Redirect("HighEndInbox.aspx");
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    //protected void ddlPackage_PreRender(object sender, EventArgs e)
    //{
    //    //optImplantsUsed.Items[0].Attributes.Add("onclick", "setTimeout('__doPostBack(\\'optImplantsUsed$0\\',\\'\\')', 0)");
    //    //optImplantsUsed.Items[1].Attributes.Add("onclick", "setTimeout('__doPostBack(\\'optImplantsUsed$1\\',\\'\\')', 1)");
    //}

    //private void Page_Init(object sender, EventArgs e)
    //{
    //    //GVRecipient.Load += EventHandler this.MyDataBindHandler;
    //}


    protected void GV_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkProc = (CheckBox)e.Row.FindControl("checkAvailable");

                    if (chkProc.ToolTip.ToString().Equals("1"))
                        chkProc.Checked = true;
                    else
                        chkProc.Checked = false;

                    TextBox txt = (TextBox)e.Row.FindControl("txtdate");
                    HtmlAnchor anchor = (HtmlAnchor)e.Row.FindControl("a_testdate");
                    anchor.Attributes.Add("onclick", "cal1x.select(document.getElementById('" + txt.ClientID + "'),'" + anchor.ClientID + "','dd/MM/yyyy'); return false;");
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("GV_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("GV_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void ddlPackage_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ddlConsultant1.ClearSelection();
            ddlConsultant2.ClearSelection();
            ddlConsultant3.ClearSelection();
            ddlConsultant4.ClearSelection();
            ddlConsultant5.ClearSelection();
            ddlConsultant6.ClearSelection();

            string rate_consulant = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Value : string.Empty;

            string[] cons = rate_consulant.Split('€');
            if (cons.Length > 3)
            {
                lblPackageRate.Text = cons[0].ToString();

                if (ddlConsultant1.Items.FindByValue(cons[1].ToString()) != null)
                {
                    ddlConsultant1.Items.FindByValue(cons[1].ToString()).Selected = true;
                }
                if (ddlConsultant2.Items.FindByValue(cons[2].ToString()) != null)
                {
                    ddlConsultant2.Items.FindByValue(cons[2].ToString()).Selected = true;
                }
                if (ddlConsultant3.Items.FindByValue(cons[3].ToString()) != null)
                {
                    ddlConsultant3.Items.FindByValue(cons[3].ToString()).Selected = true;
                }
                if (ddlConsultant4.Items.FindByValue(cons[4].ToString()) != null)
                {
                    ddlConsultant4.Items.FindByValue(cons[4].ToString()).Selected = true;
                }
                if (ddlConsultant5.Items.FindByValue(cons[5].ToString()) != null)
                {
                    ddlConsultant5.Items.FindByValue(cons[5].ToString()).Selected = true;
                }
                if (ddlConsultant6.Items.FindByValue(cons[6].ToString()) != null)
                {
                    ddlConsultant6.Items.FindByValue(cons[6].ToString()).Selected = true;
                }
            }


            string procedure = ddlPackage.SelectedItem.Text.ToString().Trim();
            ddlPackage.Attributes.Add("onchange", "javascript:OnClientSelectedIndexChangedFun();");
            fillGrid_Investigation(procedure, "0");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlPackage_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlPackage_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected void fillGrid_Investigation(string procedure, string hid)
    {
        try
        {
            string entitycode = DdlProvider.SelectedItem.Value;
            string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;

            objHighEndBAL = new HighEndBAL();
            DataTable dt = objHighEndBAL.GetPackageInvestigation(entitycode, "Recipient", procedure, refno, hid);
            td_grid_recipient_header.Visible = dt.Rows.Count == 0 ? false : true;

            GVRecipient.DataSource = dt;
            GVRecipient.DataBind();

            /////////// Donor Grid
            DataTable dt_Donor = objHighEndBAL.GetPackageInvestigation(entitycode, "Donor", procedure, refno, hid);
            GVDonor.DataSource = dt_Donor;
            GVDonor.DataBind();

            td_grid_donor_header.Visible = false;
            GVDonor.Visible = false;
            /*if (ddlTransplantType.SelectedItem.Text == "LIVE")
            {
                td_grid_donor_header.Visible = dt_Donor.Rows.Count == 0 ? false : true;
                GVDonor.Visible = true;
            }*/

            DataTable dtVal = objHighEndBAL.GetPackageInvestigationSetting(entitycode, procedure);
            lblDONOR_VALIDATION.Value = dtVal.Rows.Count > 0 ? dtVal.Rows[0]["DONOR"].ToString() : "N";
            lblBMT_SETTING.Value = dtVal.Rows.Count > 0 ? dtVal.Rows[0]["BMT"].ToString() : "N";
            lblSTAGE_SETTING.Value = dtVal.Rows.Count > 0 ? dtVal.Rows[0]["STAGE"].ToString() : "N";
            lblTransplantTypeFlag.Value = dtVal.Rows.Count > 0 ? dtVal.Rows[0]["TRANSPLANTTYPE"].ToString() : "N";
            ddlBMT.SelectedIndex = 0;
            FillBMTType(ddlBMT.SelectedItem.Value, DdlProvider.SelectedItem.Value);

            TR_BMT.Visible = lblBMT_SETTING.Value.Equals("Y") ? true : false;

            lblTransplantType.Visible = false;
            ddlTransplantType.Items.Clear();
            ddlTransplantType.Items.Insert(0, "Select");
            if (dtVal.Rows.Count > 0)
            {
                if (dtVal.Rows[0]["TRANSPLANTTYPE"].ToString() == "Y")
                {
                    lblTransplantType.Visible = true;
                    ddlTransplantType.Enabled = true;
                    if (!String.IsNullOrEmpty(dtVal.Rows[0]["TRANSPLANTTYPE_NAME"].ToString()))
                    {
                        string transplantTypes = dtVal.Rows[0]["TRANSPLANTTYPE_NAME"].ToString();
                        string[] types = transplantTypes.Split('|');
                        for (int i = 0; i < types.Length; i++)
                        {
                            ddlTransplantType.Items.Insert((i + 1), types[i]);

                            if (types.Length == 1)
                            {
                                ddlTransplantType.Items.FindByValue(types[i]).Selected = true;
                                ddlTransplantType.Enabled = false;
                                ddlTransplantType_SelectedIndexChanged(null, null);
                                break;
                            }
                        }
                    }
                }
                else
                {
                    ddlTransplantType.Enabled = false;
                }
            }

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("fillPackages ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("fillPackages ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void fillPackages(string payercode, string providercode)
    {
        try
        {
            ddlPackage.Items.Clear();
            ddlPackage.ClearSelection();
            if (payercode.Length > 2 && providercode.Length > 2)
            {
                objHighEndBAL = new HighEndBAL();
                string cachekey = payercode + providercode + "_HPR";
                if (HttpRuntime.Cache[cachekey] == null)
                {
                    objHighEndBAL.getHighEndPackages(payercode, providercode);
                }
                DataTable dtPackage = (DataTable)HttpRuntime.Cache[cachekey];

                ddlPackage.DataSource = dtPackage;
                ddlPackage.DataTextField = Convert.ToString(dtPackage.Columns[1]);
                ddlPackage.DataValueField = Convert.ToString(dtPackage.Columns[2]);
                ddlPackage.DataBind();
                ddlPackage.Items.Insert(0, "Select");
                ddlPackage.Items[0].Value = "0";
                ddlPackage.SelectedIndex = 0;

            }
            else
            {
                //ddlPackage.Items.Clear();
                ddlPackage.Items.Insert(0, "Select");
                ddlPackage.Items[0].Value = "0";
                ddlPackage.SelectedIndex = 0;
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("fillPackages ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("fillPackages ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void txtPatientName_TextChanged(object sender, EventArgs e)
    {
        string urnno = "";
        string rationcardno = "";
        string patientname = "";
        try
        {
            urnno = TxtTPAID.Text.Trim();
            rationcardno = txtFamilyCardNo.Text.Trim();
            patientname = txtPatientName.Text.Trim();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtPatientName_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtPatientName_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void ddlDependents_SelectedIndexChanged(object sender, EventArgs e)
    {
        string urnno = "";
        string rationcardno = "";
        string patientname = "";
        try
        {
            LoadDetails();
            urnno = TxtTPAID.Text.Trim();
            rationcardno = txtFamilyCardNo.Text.Trim();
            patientname = txtPatientName.Text.Trim();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlDependents_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlDependents_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    public void LoadDetails()
    {
        objHelperBAL = new HelperBAL();
        objPreauthDraftBAL = new PreauthDraftBAL();
        string Memberid = "";
        string PolicyNo = "";
        DataTable dt = new DataTable();
        if (ddlDependents.SelectedIndex > 0)
        {
            Memberid = ddlDependents.SelectedItem.Value.ToString().Trim();
            PolicyNo = hdnCardNo.Value.ToString().Trim();

            dt = objPreauthDraftBAL.FillMemDetails(PolicyNo, Memberid);

            if (dt.Rows.Count > 0)
            {
                txtDateOfBirth.Value = dt.Rows[0]["DATE_OF_BIRTH1"].ToString() != "01/01/1900" ? dt.Rows[0]["DATE_OF_BIRTH1"].ToString() : string.Empty;
                if (txtDateOfBirth.Value.Length > 8)
                {
                    DateTime dt1 = Convert.ToDateTime(txtDateOfBirth.Value);
                    DateTime dt2 = Convert.ToDateTime(DateTime.Now.ToString());
                    TimeSpan diff = dt2 - dt1;
                    int Years = diff.Days / 366;
                    txtage.Value = Convert.ToString(Years);
                }
                if (dt.Rows[0]["AGE"].ToString().Length > 0)
                {
                    string[] strAge = dt.Rows[0]["AGE"].ToString().Split(' ');
                    txtage.Value = !String.IsNullOrEmpty(strAge[0]) ? strAge[0].Trim() : string.Empty;
                    DDlage.ClearSelection();
                    if (strAge.Length > 1 && strAge[1].Trim().Length > 3)
                    {
                        if (strAge[1].Trim() == "Years" || strAge[1].Trim() == "Months" || strAge[1].Trim() == "Days")
                        {
                            DDlage.Items.FindByText(strAge[1].Trim()).Selected = true;
                        }
                    }
                }

                if (ddlGender.Items.FindByText(dt.Rows[0]["GENDER"].ToString().Trim()) != null)
                {
                    ddlGender.ClearSelection();
                    ddlGender.Items.FindByText(dt.Rows[0]["GENDER"].ToString().Trim()).Selected = true;
                    ddlGender.Enabled = false;
                }
                else
                {
                    ddlGender.ClearSelection();
                    ddlGender.SelectedIndex = 0;
                    ddlGender.Enabled = true;
                }
                txtPatientName.Text = dt.Rows[0]["MEMBERNAME"].ToString().Trim();

                ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                if (ddlRelationWithHead.Items.FindByText(dt.Rows[0]["RELATION_EMP"].ToString()) != null)
                {
                    ddlRelationWithHead.ClearSelection();
                    ddlRelationWithHead.Items.FindByText(dt.Rows[0]["RELATION_EMP"].ToString()).Selected = true;

                }
                txtMobileNo.Value = dt.Rows[0]["MEMB_MOB"].ToString();

                ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                if (ddlMaritalStatus.Items.FindByText(dt.Rows[0]["MARITALSTATAUS"].ToString()) != null)
                {
                    ddlMaritalStatus.ClearSelection();
                    ddlMaritalStatus.Items.FindByText(dt.Rows[0]["MARITALSTATAUS"].ToString()).Selected = true;
                    ddlMaritalStatus.Enabled = false;
                }

                txtMail.Value = dt.Rows[0]["EMAIL"].ToString();
                lblTamilName.Text = dt.Rows[0]["APPLICANTNAME_V"].ToString();

                TxtTPAID.Enabled = false;
                ddlRelationWithHead.Enabled = false;
                txtFamilyHeadName.Disabled = true;

            }
        }
        else
        {
            txtDateOfBirth.Disabled = false;
            TxtState.Enabled = true;
            ddlRelationWithHead.Enabled = true;
            TxtCityTB.Enabled = true;
            TxtVillage.Enabled = true;
            TxtDistrict.Enabled = true;
            TxtCountryTB.Enabled = true;
            txtFamilyHeadName.Disabled = false;

            txtage.Value = "";
            DDlage.ClearSelection();
            ddlGender.ClearSelection();
            txtPatientName.Text = "";
            txtFatherName.Text = "";
            ddlRelationWithHead.ClearSelection();
            txtMobileNo.Value = "";
            ddlMaritalStatus.ClearSelection();
            txtMail.Value = "";
            txtFamilyHeadName.Value = "";
            txtDmoRemarks.Text = "";
        }
    }



    private void ClearFields()
    {
        DdlProvider.SelectedIndex = 0;
        DDLtpaZone.SelectedIndex = 0;
        txtFamilyHeadName.Value = "";
        ddlRelationWithHead.SelectedIndex = 0;
        txtPatientName.Text = "";
        txtFatherName.Text = "";
        lblTamilName.Text = "";
        ddlmastercast.SelectedIndex = 0;
        txtDateOfBirth.Value = "";
        txtage.Value = "";
        DDlage.SelectedIndex = 0;
        ddlGender.SelectedIndex = 0;
        ddlMaritalStatus.SelectedIndex = 0;
        ddlIsChild.SelectedIndex = 0;
        TxtVillage.Text = "";
        TxtCityTB.Text = "";
        TxtDistrict.Text = "";
        TxtPostalCodeTB.Text = "";
        TxtState.Text = "";
        TxtCountryTB.Text = "";
        txtAddress.Value = "";
        txtMobileNo.Value = "";
        txtMail.Value = "";
        txtDmoRemarks.Text = "";
    }

    public void LoadMembInfo(string policyno)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftBAL.LoadMembInfo(policyno);
            lblDependents.Visible = true;
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";

            txtFamilyCardNo.Enabled = true;
            TxtTPAID.Enabled = false;

            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";
            if (dt.Rows.Count == 0) //not in member portal
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No is not Available.');", true);
                // TxtTPAID.Text = string.Empty;//Added by vikaaassh
                TxtTPAID.Enabled = true;
            }
            if (dt.Rows.Count > 0)
            {
                LoadMemberPolicyInfo(dt);
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void LoadMemberPolicyInfo(DataTable dt)
    {
        if (DDLtpaZone.Items.FindByText(dt.Rows[0]["BRANCHZONE"].ToString()) != null)
        {
            DDLtpaZone.ClearSelection();
            DDLtpaZone.Items.FindByText(dt.Rows[0]["BRANCHZONE"].ToString()).Selected = true;
            //DDLtpaZone.Enabled = false;
        }
        txtFamilyCardNo.Text = dt.Rows[0]["IDCARD_NO"].ToString();
        TxtTPAID.Text = dt.Rows[0]["URN"].ToString();
        if (!String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()))
        {
            hidEnrolmentType.Value = dt.Rows[0]["enrolmentType"].ToString();
            txtEnrolmentTypeDesc.Value = dt.Rows[0]["EnrolementTypeDescDisp"].ToString();
        }
        else
        {
            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";
        }

        txtAddress.Value = dt.Rows[0]["ADDRESS"].ToString();
        if (dt.Rows[0]["ADDRESS1_V"].ToString().Length > 3)
        {
            lblAddressLocal.Visible = true;
            txtAddressLocal.Visible = true;
            txtAddressLocal.Value = dt.Rows[0]["ADDRESS1_V"].ToString();
        }

        TxtState.Text = dt.Rows[0]["STATE"].ToString();
        TxtCityTB.Text = dt.Rows[0]["CITY"].ToString();
        TxtVillage.Text = dt.Rows[0]["MEMB_VILLAGE"].ToString();
        TxtDistrict.Text = dt.Rows[0]["MEMB_DISTRICT"].ToString();
        TxtCountryTB.Text = dt.Rows[0]["COUNTRY"].ToString();
        TxtPostalCodeTB.Text = dt.Rows[0]["PINCODE"].ToString();
        lblDistrictLocal.Text = dt.Rows[0]["DISTRICT_V"].ToString();
        lblTalukLocal.Text = dt.Rows[0]["TALUK_V"].ToString();
        lblVillageLocal.Text = dt.Rows[0]["VILLAGE_V"].ToString();
        foreach (DataRow dr in dt.Rows)
        {
            if (dr["ISPRIMARY"].ToString().Equals("Y"))
            {
                txtFamilyHeadName.Value = dr["MEMBERNAME"].ToString();
                break;
            }
        }
        lblTamilName.Enabled = false;
        lblDistrictLocal.Enabled = false;
        lblTalukLocal.Enabled = false;
        lblVillageLocal.Enabled = false;
        TxtState.Enabled = false;

        TxtDistrict.Enabled = false;
        ddlGender.Enabled = false;
        ddlRelationWithHead.Enabled = false;
        txtFamilyHeadName.Disabled = true;
        Session["isexist"] = 0;
        int isexist = 0;
        if (!string.IsNullOrEmpty(dt.Rows[0]["isexist"].ToString()))
        {
            isexist = Convert.ToInt32(dt.Rows[0]["isexist"].ToString());
            Session["isexist"] = isexist;
        }
        if (isexist != 1)
        {
            btnDraftSave.Enabled = false;
            btnSubmit.Enabled = false;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Urn No is not Available " + TxtTPAID.Text.Trim() + "');", true);
            TxtTPAID.Text = string.Empty;
            TxtTPAID.Enabled = true;
        }
        else
        {
            btnDraftSave.Enabled = true;
            btnSubmit.Enabled = true;
        }
        UpdatePanel6.Update();
    }

    private void LoadFamilyCardMembInfo(string familycardno)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftBAL.LoadFamilyCardMembInfo(familycardno);
            lblDependents.Visible = true;
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";


            txtFamilyCardNo.Enabled = false;
            TxtTPAID.Enabled = true;

            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";

            if (dt.Rows.Count == 0) //not in member portal
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Card No is not Available.');", true);
                //txtFamilyCardNo.Text = string.Empty; //added by vikaaassh
                txtFamilyCardNo.Enabled = true;
            }
            if (dt.Rows.Count > 0)
            {
                int isexist = 0;
                if (!string.IsNullOrEmpty(dt.Rows[0]["isexist"].ToString()))
                {
                    isexist = Convert.ToInt32(dt.Rows[0]["isexist"].ToString());
                }

                if (isexist == 1)
                {
                    LoadMemberPolicyInfo(dt);
                }
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void GetAffiliatedProvider()
    {
        objNewEntityBAL = new NewEntityBAL();

        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        if (entitytype == "T")
        {
            string entityname = objNewEntityBAL.getEntityName(entitycode);
            DdlProvider.Items.Insert(0, entityname);
            DdlProvider.Items[0].Value = entitycode;
        }
        else if (entitytype == "H")
        {
            string entityname = objNewEntityBAL.getEntityName(entitycode);
            TxtHospital.Text = Session["entityName"].ToString();
            HidHospcode.Value = entitycode;
            TxtHospital.Enabled = false;

            DataTable getAffTPAdT = null;
            string keyEntityCodeCahe = entitycode + "_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";
            DdlProvider.SelectedIndex = 0;

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;
            }
        }

        fillZone();
        //fillPackages(entitycode, "");
    }

    private void fillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        objMasterVillageBAL = new MasterVillageBAL();
        objMasterCardBAL = new MasterCardBAL();
        objFamilyMasterBAL = new FamilyMasterBAL();
        try
        {
            DDLtpaZone.Items.Clear();
            Session["providercode"] = DdlProvider.SelectedValue;
            string payercode = DdlProvider.SelectedValue;
            //if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            bool zoneflag = false;
            int i = 0;
            DDLtpaZone.Items.Insert(i, "Select Payer Zone");
            DDLtpaZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    zoneflag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!zoneflag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
                DDLtpaZone.Items[0].Value = "0";
            }

            string entitycode = payercode;
            string cachekey = entitycode + "EnablePayerVillage";
            DataTable dt = new DataTable();
            if (Cache[cachekey] == null)
            {
                objMasterVillageBAL.GetPayerVillage(entitycode);
            }
            string villageenable = Convert.ToString(Cache[cachekey]);
            if (villageenable == "Y")
            {
                TR_Village_lable.Visible = true;
            }

            bool flag = false;

            cachekey = entitycode + "EnablePayerCardType";
            if (Cache[cachekey] == null)
            {
                objMasterCardBAL.GetCardType(entitycode);
            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            lblFamilyCardType.Value = cardtypeenable;
            if (cardtypeenable == "Y")
            {

                Label1.Visible = true;
                ddlFamilyCardType.Items.Clear();
                ddlFamilyCardType.Visible = true;

                flag = true;
                cachekey = entitycode + "_PayerCardType";
                if (Cache[cachekey] == null)
                {
                    objMasterCardBAL.GetCardType(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlFamilyCardType.DataSource = dt;
                ddlFamilyCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlFamilyCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlFamilyCardType.DataBind();
                ddlFamilyCardType.Items.Insert(0, "Select CardType");
                ddlFamilyCardType.Items[0].Value = "0";
            }
            else
            {
                Label1.Visible = false;
                ddlFamilyCardType.Visible = false;
            }

            /*cachekey = entitycode + "EnablePayerFamilyType";
            if (Cache[cachekey] == null)
            {
                objFamilyMasterBAL.GetFamilyType(entitycode);
            }
            cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {

                lblFamilyType.Visible = true;
                ddlFamilyType.Items.Clear();
                ddlFamilyType.Visible = true;

                flag = true;
                cachekey = entitycode + "_PayerFamilyType";
                if (Cache[cachekey] == null)
                {
                    objFamilyMasterBAL.GetFamilyType(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlFamilyType.DataSource = dt;
                ddlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlFamilyType.DataBind();

                ddlFamilyType.Items.Insert(0, "Select Family Type");
                ddlFamilyType.Items[0].Value = "0";
            }
            else
            {
                lblFamilyType.Visible = false;
                ddlFamilyType.Visible = false;
            }*/
        }
        finally
        {
            objFamilyMasterBAL = null;
            objMasterCardBAL = null;
            objMasterVillageBAL = null;
            if (zonedt != null)
            {
                zonedt.Dispose();
            }
            objZoneBAL = null;
        }
    }


    private bool FinalValidation(string tpaRequest)
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        FileUpload[] upfileControls = { fupUploadFiles1, fupUploadFiles2, fupUploadFiles3, fupUploadFiles4, fupUploadFiles5, fupUploadFiles6 };

        string refno = string.Empty;
        if (Request.QueryString["refno"] != null)
        {
            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        }
        if (Session["userrole"].ToString() != "HighEnd DMO")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid login. Please logout and try again.');", true);
            return false;
        }

        if (tpaRequest != "DRAFT")
        {
            if (fupUploadFiles6.PostedFile == null && fupUploadFiles6.Visible == true)
            {
                lblMessage.Text = "Please Upload Birth Certificate File.";
                return false;
            }
        }

        long num;
        if (txtFamilyCardNo.Text.Trim().Length < 1)
        {
            lblMessage.Text = "Please Enter Family Card No.";
            return false;
        }
        if (!IsNumeric(TxtTPAID.Text.Trim()))
        {
            lblMessage.Text = "Please Enter URN No in Numbers.";
            return false;
        }
        if (TxtTPAID.Text.Trim().Length != 22)
        {
            lblMessage.Text = "Please Enter URN No (22 chr.).";
            return false;
        }

        if (HidHospcode.Value.Length < 3)
        {
            lblMessage.Text = "Please Select Hospital.";
            return false;
        }
        if (txtPatientName.Text.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Patient Name.";
            return false;
        }

        if (txtPatientName.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtPatientName.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Patient Name.";
                return false;
            }
        }
        if (txtFatherName.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtFatherName.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Father Name.";
                return false;
            }
        }
        //if (ddlmastercast.SelectedIndex < 1)
        //{
        //    lblMessage.Text = "Please Select Member Caste/Category.";
        //    return false;
        //}
        if (txtDateOfBirth.Value.Trim().Length < 10 && txtage.Value.Trim().Length < 1)
        {
            lblMessage.Text = "Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num).";
            return false;
        }

        if (txtDateOfBirth.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkDate(txtDateOfBirth.Value.Trim()))
            {
                lblMessage.Text = "Invalid Date Of Birth";
                return false;
            }
        }
        num = 0;
        if (txtage.Value.Trim().Length > 0 && !Int64.TryParse(txtage.Value.Trim(), out num))
        {
            lblMessage.Text = "Please Enter Age In Number.";
            return false;
        }
        if (txtage.Value.Length > 0 && DDlage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Age (years/months/days).";
            return false;
        }
        if (txtage.Value.Length == 0 && DDlage.SelectedIndex > 0 || num == 0 && DDlage.SelectedIndex > 0)
        {
            lblMessage.Text = "Please Enter the Age.";
            return false;
        }
        if (ddlGender.SelectedIndex < 1)
        {
            lblMessage.Text = "Please Select Gender.";
            return false;
        }

        if (ddlIsChild.SelectedIndex < 1)
        {
            lblMessage.Text = "Please Select If Patient Has Child.";
            return false;
        }
        if (txtMobileNo.Value.Trim().Length < 10)
        {
            lblMessage.Text = "Please Enter moblie No(10 digit).";
            return false;
        }
        if (!Int64.TryParse(txtMobileNo.Value.Trim(), out num))
        {
            lblMessage.Text = "Please Enter Mobile No. in Numbers.";
            return false;
        }

        if (txtMail.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.IsEmail(txtMail.Value.Trim()))
            {
                lblMessage.Text = "Invalid Email.";
                return false;
            }
        }

        if (txtFamilyHeadName.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtFamilyHeadName.Value.Trim()))
            {
                lblMessage.Text = specialCharError + " in Family Head Name.";
                return false;
            }
        }

        if (txtAddress.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Address.";
            return false;
        }
        if (txtAddress.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtAddress.Value.Trim()))
            {
                lblMessage.Text = specialCharError + " in Address.";
                return false;
            }
        }

        if (TxtVillage.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtVillage.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Village.";
                return false;
            }
        }
        if (TxtCityTB.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtCityTB.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Cit/Taluk.";
                return false;
            }
        }
        if (TxtDistrict.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtDistrict.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in District.";
                return false;
            }
        }
        if (TxtPostalCodeTB.Text.Trim().Length < 6)
        {
            lblMessage.Text = "Please Enter Postal Code(6 digit).";
            return false;
        }
        if (!Int64.TryParse(TxtPostalCodeTB.Text.Trim(), out num))
        {
            lblMessage.Text = "Please Enter Postal Code in Numbers.";
            return false;
        }
        if (TxtState.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtState.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in State.";
                return false;
            }
        }
        if (TxtCountryTB.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtCountryTB.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Country.";
                return false;
            }
        }

        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && IsNumeric(Request.Form["txtAadharCardNo"].ToString()) == false)
        {
            lblMessage.Text = "Please Enter Aadhar CardNo in Numbers.";
            return false;
        }
        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length != 12)
        {
            lblMessage.Text = "Please Enter 12 digit Aadhar CardNo.";
            return false;
        }
        if (DdlProvider.SelectedItem.Value == "0" && DdlProvider.SelectedItem.Text == "Select TPA")
        {
            lblMessage.Text = "Please Select Payer.";
            return false;
        }
        if (DDLtpaZone.SelectedIndex < 1)
        {
            lblMessage.Text = "Please Select Payer Zone.";
            return false;
        }

        string cachekey = DdlProvider.SelectedItem.Value + "EnablePayerCardType";
        if (Cache[cachekey] == null)
        {
            objMasterCardBAL.GetCardType(DdlProvider.SelectedItem.Value);
        }
        string cardtypeenable = Convert.ToString(Cache[cachekey]);
        if (cardtypeenable == "Y")
        {
            if (ddlFamilyCardType.SelectedIndex < 1)
            {
                lblMessage.Text = "Please Select Card Type.";
                return false;
            }
        }

        if (txtMeetingDate.Text.Length != 10)
        {
            lblMessage.Text = "Please Select Committee Meeting Date.";
            return false;
        }

        if (txtMeetingDate.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkDate(txtMeetingDate.Text.Trim()))
            {
                lblMessage.Text = "Invalid Committee Meeting Date.";
                return false;
            }
        }

        if (ddlMeeting_HeldAt.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Committee Meeting Held At.";
            return false;
        }

        if (ddlPackage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Pacakge.";
            return false;
        }



        //if (ddlConsultant1.SelectedIndex == 0)
        //{
        //    lblMessage.Text = "Please Select Consultant 1.";
        //    return false;
        //}

        //if (ddlConsultant2.SelectedIndex == 0)
        //{
        //    lblMessage.Text = "Please Select Consultant 2.";
        //    return false;
        //}

        if (lblTransplantTypeFlag.Value.ToString().Equals("Y") && ddlTransplantType.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Transplant Type.";
            return false;
        }


        if (tpaRequest == "SUBMITTED")
        {
            //Donor validation
            if (ddlTransplantType.SelectedItem.Text.ToString() == "LIVE" && lblDONOR_VALIDATION.Value.ToString().Equals("Y"))
            {
                if (txtDonor_Name.Text.Trim().Length < 3)
                {
                    lblMessage.Text = "Please Enter Donor Name.";
                    return false;
                }
                if (txtDonor_Name.Text.Trim().Length > 0)
                {
                    if (!objHelperBAL.checkSpecialChar(txtDonor_Name.Text.Trim()))
                    {
                        lblMessage.Text = specialCharError + " in Donor Name.";
                        return false;
                    }
                }
                if (txtDonor_FatherName.Text.Trim().Length > 0)
                {
                    if (!objHelperBAL.checkSpecialChar(txtDonor_FatherName.Text.Trim()))
                    {
                        lblMessage.Text = specialCharError + " in Donor Father Name.";
                        return false;
                    }
                }

                if (txtDonor_DateOfBirth.Value.Trim().Length < 10 && txtDonor_Age.Value.Trim().Length < 1)
                {
                    lblMessage.Text = "Please Enter Donor Date Of Birth(DD/MM/YYYY) or Age(in num).";
                    return false;
                }
                if (txtDonor_Age.Value.Trim().Length > 0 && !Int64.TryParse(txtDonor_Age.Value.Trim(), out num))
                {
                    lblMessage.Text = "Please Enter Donor Age In Number.";
                    return false;
                }
                if (txtDonor_Age.Value.Length > 0 && ddlDonor_Age.SelectedIndex == 0)
                {
                    lblMessage.Text = "Please Select Donor Age (years/months/days).";
                    return false;
                }

                if (txtDonor_DateOfBirth.Value.Trim().Length > 0)
                {
                    if (!objHelperBAL.checkDate(txtDonor_DateOfBirth.Value.Trim()))
                    {
                        lblMessage.Text = "Invalid Donor Date Of Birth.";
                        return false;
                    }

                }
                if (ddlDonor_Gender.SelectedIndex < 1)
                {
                    lblMessage.Text = "Please Select Donor Gender.";
                    return false;
                }
            }

            bool recipientFlag = true;
            foreach (GridViewRow row in GVRecipient.Rows)
            {
                CheckBox chkIsExistis = ((CheckBox)row.FindControl("checkAvailable"));
                if (chkIsExistis.Checked == false)
                {
                    recipientFlag = false;
                    break;
                }
            }
            if (recipientFlag == false)
            {
                lblMessage.Text = "Please Select All Recipient Investigation.";
                return false;
            }


            foreach (GridViewRow row in GVRecipient.Rows)
            {
                int i = 1;
                TextBox txtR = ((TextBox)row.FindControl("txtResult"));
                if (txtR.Text.Trim().Length > 0)
                {
                    if (!objHelperBAL.checkSpecialChar(txtR.Text.Trim()))
                    {
                        lblMessage.Text = specialCharError + "Result" + i + " in Recipient Investigation Details.";
                        return false;
                    }
                }

                if (txtR.Text.Trim() == string.Empty)
                {

                    lblMessage.Text = "Please Enter all Result/Lab Values.";
                    return false;

                }
                TextBox txtRe = ((TextBox)row.FindControl("txtRemarks"));
                if (txtRe.Text.Trim().Length > 0)
                {
                    if (!objHelperBAL.checkSpecialChar(txtRe.Text.Trim()))
                    {
                        lblMessage.Text = specialCharError + "Remarks" + i + " in Recipient Investigation Details.";
                        return false;
                    }
                }
                i++;
            }

            if (ddlTransplantType.SelectedItem.Text.ToString() == "LIVE")
            {
                bool donorFlag = true;
                foreach (GridViewRow row in GVDonor.Rows)
                {
                    CheckBox chkIsExistis = ((CheckBox)row.FindControl("checkAvailable"));
                    if (chkIsExistis.Checked == false)
                    {
                        donorFlag = false;
                        break;
                    }
                }
                if (donorFlag == false)
                {
                    lblMessage.Text = "Please Select All Donor Investigation.";
                    return false;
                }
            }

            foreach (GridViewRow row in GVDonor.Rows)
            {
                int i = 1;
                TextBox txtR = ((TextBox)row.FindControl("txtResult"));
                if (txtR.Text.Trim().Length > 0)
                {
                    if (!objHelperBAL.checkSpecialChar(txtR.Text.Trim()))
                    {
                        lblMessage.Text = specialCharError + "Result" + i + " in Donor Investigation Details.";
                        return false;
                    }
                }
                TextBox txtRe = ((TextBox)row.FindControl("txtRemarks"));
                if (txtRe.Text.Trim().Length > 0)
                {
                    if (!objHelperBAL.checkSpecialChar(txtRe.Text.Trim()))
                    {
                        lblMessage.Text = specialCharError + "Remarks" + i + " in Donor Investigation Details.";
                        return false;
                    }
                }
                i++;
            }
        }

        //if (fupUploadFiles1.Enabled==true && fupUploadFiles1.PostedFile.FileName == "" && fupUploadFiles2.Enabled==true && fupUploadFiles2.PostedFile.FileName == "" && LBFile1.Text.ToString() == "" && LBFile2.Text.ToString() == "")
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload File(s).');", true);
        //    return false;
        //}

        ////File upload validation
        //for (int i = 0; i < 5; i++)
        //{
        //    if (upfileControls[i].PostedFile != null)
        //    {
        //        chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
        //        if (chkname != "")
        //        {
        //            for (int k = 0; k < 2; k++)
        //            {
        //                if (i != k && upfileControls[k].PostedFile != null)
        //                {
        //                    if (upfileControls[i].PostedFile.FileName.ToLower().Equals(upfileControls[k].PostedFile.FileName.ToLower()))
        //                    {
        //                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[k].PostedFile.FileName + " contains dupliacte...');", true);
        //                        return false;
        //                    }
        //                }
        //            }
        //            if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
        //            {
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...');", true);
        //                return false;
        //            }
        //            // preauth draft
        //            if (Request.QueryString["reqtype"] == null && (LBFile1.Text.ToLower().Equals(refno.ToLower() + "_1_" + upfileControls[i].PostedFile.FileName.ToLower()) || LBFile2.Text.ToLower().Equals(refno.ToLower() + "_1_" + upfileControls[i].PostedFile.FileName.ToLower())))
        //            {
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName already uploaded...');", true);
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
        //END

        TextBox[] spRemarks = new TextBox[] { txtUploadFilesRemarks1, txtUploadFilesRemarks2, txtUploadFilesRemarks3, txtUploadFilesRemarks4, txtUploadFilesRemarks5, txtUploadFilesRemarks6, txtDmoRemarks };
        string[] spRemarksText = new string[] { "Upload Remarks 1", "Upload Remarks 2", "Upload Remarks 3", "Upload Remarks 4", "Upload Remarks 5", "Upload Remarks 6", "Remarks" };
        for (int i = 0; i < spRemarks.Length; i++)
        {
            if (spRemarks[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                {
                    lblMessage.Text = specialCharError + " in " + spRemarksText[i] + ".";
                    return false;
                }
            }
        }


        //Added by Nithya on 23/11/2020
        if (Session["userrole"].ToString() == "HighEnd DMO")
        {
            if (ViewState["TPA_RESPONSE"] == null || (String.IsNullOrEmpty(ViewState["TPA_RESPONSE"].ToString())) || (ViewState["TPA_RESPONSE"] != null && !ViewState["TPA_RESPONSE"].ToString().ToLower().Contains("pending")))
            {
                DateTime meetingDate;
                if (DateTime.TryParseExact(txtMeetingDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out meetingDate))
                {
                    if (ViewState["TPA_REQUEST"] == null)
                    {
                        DateTime btnEdit_Time = meetingDate.AddDays(-1).AddMinutes(1080); //1080
                        //lblMessage.Text = btnEdit_Time.ToString("dd/MM/yyyy HH:mm:ss");
                        //lblMessage.Text += " -- " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                        if (btnEdit_Time <= DateTime.Now)
                        {
                            lblMessage.Text = "Case cannot be submitted after 6PM of before day of committee meeting date.";
                            return false;
                        }
                    }
                    else if (ViewState["TPA_REQUEST"] != null && ViewState["TPA_REQUEST"].ToString().Equals("DRAFT"))
                    {
                        DateTime btnEdit_Time = meetingDate.AddDays(-1).AddMinutes(1260); //1260
                        if (btnEdit_Time <= DateTime.Now)
                        {
                            lblMessage.Text = "Case cannot be submitted after 9PM of before day of committee meeting date.";
                            return false;
                        }
                    }

                    if (ViewState["TPA_RESPONSE"] != null && ViewState["TPA_RESPONSE"].ToString().ToLower().Contains("approved"))
                    {
                        lblMessage.Text = "";
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
        }

        return true;

    }

    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }

        return true;
    }


    protected void LbDocumentDownload_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception." + ex.ToString();
        }
    }


    protected void GVRecipient_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkUpload = e.Row.Cells[5].FindControl("lblDocument1") as LinkButton;
            ScriptManager.GetCurrent(this).RegisterPostBackControl(lnkUpload);
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", Filename);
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
                Response.AddHeader("Content-Disposition", "attachment; filename=" + Filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
        }
    }

    private string[] UploadDocuement(FileUpload[] FileUploadDoc, string reffno, string documentType)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[6];
        string strFilename = string.Empty;
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);

        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                string SaveLocation = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                if (reffno.Length < 3)
                {
                    reffno = hidRefno.Value;
                }

                //hidRefno.Value
                string hid = "1";
                Int64 num = 0;
                if (ViewState["HID"] != null && Int64.TryParse(ViewState["HID"].ToString(), out num))
                {
                    hid = (num + 1).ToString();
                }

                strFilename = reffno + "_" + hid + "_" + documentType + "_" + strFilename;
                if (strFilename.Length > 90)
                {
                    strFilename = strFilename.Substring(0, 90);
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

    protected bool FinalValidation_UserRole(string userrole, string appRemarks, string diagnosis)
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (appRemarks.Length < 5)
        {
            lblMessage.Text = "Please Enter Remarks.";
            return false;
        }

        if (appRemarks.Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(appRemarks))
            {
                lblMessage.Text = specialCharError + " in Remarks.";
                return false;
            }
        }
        if (diagnosis.Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(diagnosis))
            {
                lblMessage.Text = specialCharError + " in Diagnosis.";
                return false;
            }
        }

        if (txtStage.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtStage.Value.Trim()))
            {
                lblMessage.Text = specialCharError + " in STAGE.";
                return false;
            }
        }

        if (txtCmCellPettionNo.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtCmCellPettionNo.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in CM CELL PETITION NO(IF APPLIED THROUGH CM CELL).";
                return false;
            }
        }
        if (txtPresentingComplaint.InnerText.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtPresentingComplaint.InnerText.Trim()))
            {
                lblMessage.Text = specialCharError + " in PRESENTING COMPLAINT.";
                return false;
            }
        }

        if (txtSignficantPastIllness.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtSignficantPastIllness.Value.Trim()))
            {
                lblMessage.Text = specialCharError + " in SIGNIFICANT PAST ILLNESS.";
                return false;
            }
        }
        if (txtPositiveClinicalFindings.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtPositiveClinicalFindings.Value.Trim()))
            {
                lblMessage.Text = specialCharError + " in POSITIVE CLINICAL FINDINGS.";
                return false;
            }
        }
        if (txtProvisionalDiagnosis.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtProvisionalDiagnosis.Value.Trim()))
            {
                lblMessage.Text = specialCharError + " in PROVISIONAL DIAGNOSIS.";
                return false;
            }
        }
        if (txtInvestigationDiagnosis.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtInvestigationDiagnosis.Value.Trim()))
            {
                lblMessage.Text = specialCharError + " in INVESTIGATION IN SUPPORT OF DIAGNOSIS.";
                return false;
            }
        }
        if (txtDeclartionBy.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtDeclartionBy.Value.Trim()))
            {
                lblMessage.Text = specialCharError + " in DECLARTION BY TREATING CONSULTANT.";
                return false;
            }
        }
        if (txtBenificiaryFinancialReport.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtBenificiaryFinancialReport.Value.Trim()))
            {
                lblMessage.Text = specialCharError + " in BENEFICIARY FINANCIAL ASSESSMENT REPORT.";
                return false;
            }
        }

        return true;
    }

    protected void saveDataByUserRole()
    {
        objHighEndBAL = new HighEndBAL();
        DataTable dt = null;

        string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        try
        {
            string userrole = Session["userrole"].ToString();
            string userid = Session["userid"].ToString();
            string hid = string.Empty;
            string approverid = string.Empty;

            string appRemarks = string.Empty;
            string status = string.Empty;
            Int64 appAmount = 0;
            string diagnosis = string.Empty;
            //if (userrole.ToLower().ToString().Equals("highend approver"))
            //{
            //    appRemarks = txtApproverRemarks.Value.Trim();
            //    status = ddlApproverStatus.SelectedIndex > 0 ? ddlApproverStatus.SelectedItem.Text.ToString() : string.Empty;
            //}

            if (userrole.ToLower().ToString().Equals("highend dcmo") && lblValidatorBy.Text.Length > 0)
            {
                appRemarks = txtDCMORemarks.Value.Trim();
                status = ddlDCMOStatus.SelectedIndex > 0 ? ddlDCMOStatus.SelectedItem.Text.ToString() : string.Empty;
            }
            else if (userrole.ToLower().ToString().Equals("highend consultant") && lblValidatorBy.Text.Length > 0 && lblDCMOBy.Text.Length > 0 && ddlConsultant1.SelectedIndex > 0 && ddlConsultant1.SelectedItem.Value == Session["userid"].ToString() && lblUiic_PM_By.Text.Length == 0)
            {
                appRemarks = txtConsultant1Remarks.Value.Trim();
                status = ddlConsultant1Status.SelectedIndex > 0 ? ddlConsultant1Status.SelectedItem.Text.ToString() : string.Empty;
                diagnosis = txtConsultant1Diagnosis.Value.Trim();
            }
            else if (userrole.ToLower().ToString().Equals("highend consultant") && lblValidatorBy.Text.Length > 0 && lblDCMOBy.Text.Length > 0 && ddlConsultant2.SelectedIndex > 0 && ddlConsultant2.SelectedItem.Value == Session["userid"].ToString() && lblUiic_PM_By.Text.Length == 0)
            {
                appRemarks = txtConsultant2Remarks.Value.Trim();
                status = ddlConsultant2Status.SelectedIndex > 0 ? ddlConsultant2Status.SelectedItem.Text.ToString() : string.Empty;
                diagnosis = txtConsultant2Diagnosis.Value.Trim();
            }
            else if (userrole.ToLower().ToString().Equals("highend consultant") && lblValidatorBy.Text.Length > 0 && lblDCMOBy.Text.Length > 0 && ddlConsultant3.SelectedIndex > 0 && ddlConsultant3.SelectedItem.Value == Session["userid"].ToString() && lblUiic_PM_By.Text.Length == 0)
            {
                appRemarks = txtConsultant3Remarks.Value.Trim();
                status = ddlConsultant3Status.SelectedIndex > 0 ? ddlConsultant3Status.SelectedItem.Text.ToString() : string.Empty;
                diagnosis = txtConsultant3Diagnosis.Value.Trim();
            }
            else if (userrole.ToLower().ToString().Equals("highend consultant") && lblValidatorBy.Text.Length > 0 && lblDCMOBy.Text.Length > 0 && ddlConsultant4.SelectedIndex > 0 && ddlConsultant4.SelectedItem.Value == Session["userid"].ToString() && lblUiic_PM_By.Text.Length == 0)
            {
                appRemarks = txtConsultant4Remarks.Value.Trim();
                status = ddlConsultant4Status.SelectedIndex > 0 ? ddlConsultant4Status.SelectedItem.Text.ToString() : string.Empty;
                diagnosis = txtConsultant4Diagnosis.Value.Trim();
            }
            else if (userrole.ToLower().ToString().Equals("highend consultant") && lblValidatorBy.Text.Length > 0 && lblDCMOBy.Text.Length > 0 && ddlConsultant5.SelectedIndex > 0 && ddlConsultant5.SelectedItem.Value == Session["userid"].ToString() && lblUiic_PM_By.Text.Length == 0)
            {
                appRemarks = txtConsultant5Remarks.Value.Trim();
                status = ddlConsultant5Status.SelectedIndex > 0 ? ddlConsultant5Status.SelectedItem.Text.ToString() : string.Empty;
                diagnosis = txtConsultant5Diagnosis.Value.Trim();
            }
            else if (userrole.ToLower().ToString().Equals("highend consultant") && lblValidatorBy.Text.Length > 0 && lblDCMOBy.Text.Length > 0 && ddlConsultant6.SelectedIndex > 0 && ddlConsultant6.SelectedItem.Value == Session["userid"].ToString() && lblUiic_PM_By.Text.Length == 0)
            {
                appRemarks = txtConsultant6Remarks.Value.Trim();
                status = ddlConsultant6Status.SelectedIndex > 0 ? ddlConsultant6Status.SelectedItem.Text.ToString() : string.Empty;
                diagnosis = txtConsultant6Diagnosis.Value.Trim();
            }

            else if (userrole.ToLower().ToString().Equals("highend uiic project manager"))
            {
                appRemarks = txtUiic_PM_Remarks.Value.Trim();
                status = ddlUiic_PM_Status.SelectedIndex > 0 ? ddlUiic_PM_Status.SelectedItem.Text.ToString() : string.Empty;
            }

            else if (userrole.ToLower().ToString().Equals("highend mo"))
            {
                appRemarks = txtMORemarks.Value.Trim();
                status = ddlMOStatus.SelectedIndex > 0 ? ddlMOStatus.SelectedItem.Text.ToString() : string.Empty;
            }
            else if (userrole.ToLower().ToString().Equals("highend cao"))
            {
                appRemarks = txtCaoRemarks.Value.Trim();
                status = ddlCaoStatus.SelectedIndex > 0 ? ddlCaoStatus.SelectedItem.Text.ToString() : string.Empty;
            }
            else if (userrole.ToLower().ToString().Equals("highend jd"))
            {
                appRemarks = txtJDRemarks.Value.Trim();
                status = ddlJDStatus.SelectedIndex > 0 ? ddlJDStatus.SelectedItem.Text.ToString() : string.Empty;
            }
            //else if (userrole.ToLower().ToString().Equals( "highend dd"))
            //{
            //    appRemarks = txtDDRemarks.Value.Trim();
            //    status = ddlDDStatus.SelectedIndex > 0 ? ddlDDStatus.SelectedItem.Text.ToString() : string.Empty; 
            //}
            else if (userrole.ToLower().ToString().Equals("highend ad"))
            {
                appRemarks = txtADRemarks.Value.Trim();
                status = ddlADStatus.SelectedIndex > 0 ? ddlADStatus.SelectedItem.Text.ToString() : string.Empty;
            }
            else if (userrole.ToLower().ToString().Equals("highend dro"))
            {
                appRemarks = txtDRORemarks.Value.Trim();
                status = ddlDROStatus.SelectedIndex > 0 ? ddlDROStatus.SelectedItem.Text.ToString() : string.Empty;
            }
            else if (userrole.ToLower().ToString().Equals("highend fa"))
            {
                appRemarks = txtFARemarks.Value.Trim();
                status = ddlFAStatus.SelectedIndex > 0 ? ddlFAStatus.SelectedItem.Text.ToString() : string.Empty;
            }
            else if (userrole.ToLower().ToString().Equals("highend pd"))
            {
                appRemarks = txtPDRemarks.Value.Trim();
                status = ddlPDStatus.SelectedIndex > 0 ? ddlPDStatus.SelectedItem.Text.ToString() : string.Empty;
            }
            else if (userrole.ToLower().ToString().Equals("highend finance manager"))
            {
                appRemarks = txtFMRemarks.Value.Trim();
                status = "PAID";
                //appAmount = Convert.ToInt32(txtFmAmount.Text.ToString().Trim());

                Int64.TryParse(txtFmAmount.Text.ToString().Trim(), out appAmount);
            }

            if (String.IsNullOrEmpty(status))
            {
                lblMessage.Text = "Please Select Status !";
            }
            else if (FinalValidation_UserRole(userrole, appRemarks, diagnosis))
            {
                objHighEndBAL = new HighEndBAL();
                dt = objHighEndBAL.getHighEndLastHistory(refno);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    hid = row["HISTORYID"].ToString();
                    string tpaResponse = row["TPA_RESPONSE"].ToString();
                    string consulant1 = row["CONSULTANT1"].ToString();
                    string consulant2 = row["CONSULTANT2"].ToString();
                    string consulant3 = row["CONSULTANT3"].ToString();
                    string consulant4 = row["CONSULTANT4"].ToString();
                    string consulant5 = row["CONSULTANT5"].ToString();
                    string consulant6 = row["CONSULTANT6"].ToString();

                    if (userrole.ToLower().ToString().Equals("highend consultant") && tpaResponse == "VALIDATED" && consulant1 == Session["userid"].ToString() && ddlConsultant1.SelectedIndex > 0)
                    {
                        approverid = row["CONSULTANT1_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend consultant") && tpaResponse == "APPROVED-CONSULTANT1" && consulant2 == Session["userid"].ToString() && ddlConsultant2.SelectedIndex > 0)
                    {
                        approverid = row["CONSULTANT2_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend consultant") && tpaResponse == "APPROVED-CONSULTANT2" && consulant3 == Session["userid"].ToString() && ddlConsultant3.SelectedIndex > 0)
                    {
                        approverid = row["CONSULTANT3_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend consultant") && tpaResponse == "APPROVED-CONSULTANT3" && consulant4 == Session["userid"].ToString() && ddlConsultant4.SelectedIndex > 0)
                    {
                        approverid = row["CONSULTANT4_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend consultant") && tpaResponse == "APPROVED-CONSULTANT4" && consulant5 == Session["userid"].ToString() && ddlConsultant5.SelectedIndex > 0)
                    {
                        approverid = row["CONSULTANT5_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend consultant") && tpaResponse == "APPROVED-CONSULTANT5" && consulant6 == Session["userid"].ToString() && ddlConsultant6.SelectedIndex > 0)
                    {
                        approverid = row["CONSULTANT6_BY"].ToString();
                    }

                    else if (userrole.ToLower().ToString().Equals("highend uiic project manager"))
                    {
                        approverid = row["UIIC_PM_BY"].ToString();
                    }

                    if (userrole.ToLower().ToString().Equals("highend mo"))
                    {
                        approverid = row["MO_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend cao"))
                    {
                        approverid = row["CAO_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend jd"))
                    {
                        approverid = row["JD_BY"].ToString();
                    }
                    //else if (userrole.ToLower().ToString().Equals("highend dd"))
                    //{
                    //    approverid = row["DD_BY"].ToString();
                    //}
                    else if (userrole.ToLower().ToString().Equals("highend ad"))
                    {
                        approverid = row["AD_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend dro"))
                    {
                        approverid = row["DRO_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend fa"))
                    {
                        approverid = row["FA_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend pd"))
                    {
                        approverid = row["PD_BY"].ToString();
                    }
                    else if (userrole.ToLower().ToString().Equals("highend finance manager"))
                    {
                        approverid = row["FM_BY"].ToString();
                    }
                }
                if (approverid.Length > 2)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + userrole.Replace("HighEnd", "") + " Remarks has already been Updated.');", true);
                }
                else
                {
                    if (appRemarks.Length > 1000)
                    {
                        appRemarks = appRemarks.Substring(0, 1000);
                    }

                    objHighEndDraftBO = new HighEndDraftBO();
                    objHighEndDraftBO.REFNO = refno;
                    objHighEndDraftBO.HISTORYID = hid;
                    objHighEndDraftBO.CM_CELL_PETITION_NO = txtCmCellPettionNo.Text.ToString();
                    objHighEndDraftBO.PRESENTING_COMPLAINT = txtPresentingComplaint.InnerText.ToString();
                    objHighEndDraftBO.SIGNIFICANT_PAST_ILLNESS = txtSignficantPastIllness.InnerText.ToString();
                    objHighEndDraftBO.POSITIVE_CLINICAL_FINDINGS = txtPositiveClinicalFindings.InnerText.ToString();
                    objHighEndDraftBO.PROVISIONAL_DIAGNOSIS = txtProvisionalDiagnosis.InnerText.ToString();
                    objHighEndDraftBO.INVESTIGATION_DIAGNOSIS = txtInvestigationDiagnosis.InnerText.ToString();
                    objHighEndDraftBO.DECLARTION_BY_TREATING_CONSULTANT = txtDeclartionBy.InnerText.ToString();
                    objHighEndDraftBO.BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT = txtBenificiaryFinancialReport.InnerText.ToString();
                    objHighEndDraftBO.STAGE_LEVEL = ddlStageLevel.SelectedIndex > 0 ? ddlStageLevel.SelectedItem.Value : string.Empty;
                    objHighEndDraftBO.STAGE = txtStage.InnerText.ToString();
                    objHighEndDraftBO.BMT_TYPE = ddlBMT.SelectedIndex > 0 ? ddlBMT.SelectedItem.Value : string.Empty;
                    objHighEndDraftBO.BMT_SUBTYPE = ddlBMT_SubType.SelectedIndex > 0 ? ddlBMT_SubType.SelectedItem.Value : string.Empty;
                    //appErr.Err_Log_Write("Highend saveData ->" + refno + "-" + hid + "-" + userid + "-" + status + "-" + userrole);
                    objHighEndBAL.SaveHighEndByUserRole(userrole, userid, status, appRemarks, appAmount, objHighEndDraftBO, diagnosis);
                    Session["msg"] = userrole.Replace("HighEnd", "") + " Remarks for " + HyperLinkRefNo.Text + " is Updated.";

                    if (userrole.ToLower().ToString().Equals("highend mo"))
                    {
                        Response.Redirect(QueryStringModule.Encrypt("HighEndApproverSlipPrint.aspx?refno=" + refno), false);
                    }
                    else
                    {
                        Response.Redirect("HighEndInbox.aspx", false);
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            objHighEndBAL = null;
        }
    }

    protected bool FinalValidtion_Validator()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (Session["userrole"].ToString() != "HighEnd VALIDATOR")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid login. Please logout and try again.');", true);
            return false;
        }

        if (ddlValidatorStatus.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Validator Status.";
            return false;
        }

        if (txtValRemarks.Value.Trim().Length < 5)
        {
            lblMessage.Text = "Please Enter Validation Remarks.";
            return false;
        }

        if (txtValRemarks.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtValRemarks.Value.Trim()))
            {
                lblMessage.Text = specialCharError + " in Validation Remarks.";
                return false;
            }
        }

        return true;
    }

    protected void saveDataByValidator()
    {
        objHighEndBAL = new HighEndBAL();
        DataTable dt = null;

        string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        try
        {
            string userrole = Session["userrole"].ToString();
            string userid = Session["userid"].ToString();
            string hid = string.Empty;
            string validatorid = string.Empty;
            string valRemarks = txtValRemarks.Value.Trim();
            if (FinalValidtion_Validator())
            {
                objHighEndBAL = new HighEndBAL();
                dt = objHighEndBAL.getHighEndLastHistory(refno);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    validatorid = row["VALIDATOR_BY"].ToString();
                    hid = row["HISTORYID"].ToString();
                }

                if (validatorid.Length > 5)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Validator Remarks has already been Updated.');", true);
                }
                else
                {
                    if (valRemarks.Length > 1000)
                    {
                        valRemarks = valRemarks.Substring(0, 1000);
                    }
                    objHighEndDraftBO = new HighEndDraftBO();
                    objHighEndDraftBO.REFNO = refno;
                    objHighEndDraftBO.HISTORYID = hid;
                    string valStatus = ddlValidatorStatus.SelectedIndex > 0 ? ddlValidatorStatus.SelectedItem.Text : string.Empty;
                    objHighEndBAL.SaveHighEndByUserRole(userrole, userid, valStatus, valRemarks, 0, objHighEndDraftBO, string.Empty);
                    Session["msg"] = "Validator Remarks for " + HyperLinkRefNo.Text + " is Updated.";
                    Response.Redirect("HighEndInbox.aspx", false);
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            objHighEndBAL = null;
        }
    }

    protected void saveData(string tpaRequest)
    {
        objHighEndDraftBO = new HighEndDraftBO();
        objHighEndBAL = new HighEndBAL();
        //objHelperDateUI = new HelperDateUI();
        objMasterTypeBAL = new MasterTypeBAL();
        objHelperBAL = new HelperBAL();
        //string Uplaodfile1 = "";
        //string Uploadfile2 = "";
        //string Uploadfile3 = "";
        //string Uploadfile4 = "";
        //string Uploadfile5 = "";
        string subaddress = "";
        string RefRemark = "";
        string Remark1 = "";
        string Remark2 = "";
        string Remark3 = "";
        string Remark4 = "";
        string Remark5 = "";
        string Remark6 = "";
        string refid = "";
        string inscode = "";
        string[] ArrFileNames = new string[2];
        string refnoprefix = "";
        string mastertypedata = "POLYN";

        string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        try
        {

            if (FinalValidation(tpaRequest))
            {

                DataTable dt_isExists = objHighEndBAL.isHighEndExists(DdlProvider.SelectedValue.Trim(), TxtTPAID.Text.Trim(), txtPatientName.Text.Trim(), refno, txtMeetingDate.Text.Trim());
                if (dt_isExists.Rows.Count > 0)
                {
                    lblMessage.Text = "HighEnd Request Already Exists. RefNo is " + dt_isExists.Rows[0]["REFNO"].ToString() + ".Contact HighEnd Team.";
                    return;
                }

                refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet(mastertypedata, DdlProvider.SelectedValue.Trim());
                if (refnoprefix.Length <= 10)
                {
                    if (!objHelperBAL.CheckBlackList(refnoprefix))
                    {
                        if (txtMeetingDate.Text.Trim() != "")
                        {
                            objHighEndDraftBO.COMMITTEE_MEETING_DATE = Convert.ToString(txtMeetingDate.Text.Trim());
                        }
                        else
                        {
                            objHighEndDraftBO.COMMITTEE_MEETING_DATE = "";
                        }
                        objHighEndDraftBO.TPA_REQUEST = tpaRequest;
                        if (Request.QueryString["refno"] != null)
                        {
                            objHighEndDraftBO.REFNO = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty; ;
                        }
                        else
                        {
                            objHighEndDraftBO.REFNO = "";
                        }
                        objHighEndDraftBO.MEETING_HELDAT_ID = ddlMeeting_HeldAt.SelectedIndex > 0 ? ddlMeeting_HeldAt.SelectedItem.Value.ToString() : string.Empty;
                        objHighEndDraftBO.PATIENT_NAME = txtPatientName.Text.ToString().Trim();
                        objHighEndDraftBO.FATHER_NAME = txtFatherName.Text.ToString().Trim();
                        if (txtDateOfBirth.Value != "")
                        {
                            objHighEndDraftBO.DATE_OF_BIRTH = Convert.ToString(txtDateOfBirth.Value.Trim());
                        }
                        else
                        {
                            objHighEndDraftBO.DATE_OF_BIRTH = "";
                        }
                        objHighEndDraftBO.FAMILY_HEAD_NAME = txtFamilyHeadName.Value.ToString().Trim();
                        objHighEndDraftBO.GENDER = ddlGender.SelectedValue.Trim();
                        objHighEndDraftBO.HOSP_CODE = HidHospcode.Value; //Convert.ToString(Session["entitycode"]);
                        objHighEndDraftBO.TPA_CODE = DdlProvider.SelectedValue.Trim();
                        objHighEndDraftBO.PAYER_ZONE = DDLtpaZone.SelectedItem.Text.Trim();
                        objHighEndDraftBO.FAMILY_CARD_NO = txtFamilyCardNo.Text.ToString().Trim();

                        objHighEndDraftBO.PR_TPAID = TxtTPAID.Text.ToString().Trim();
                        if (ddlIsChild.SelectedValue.Trim().Equals("1"))
                        {
                            objHighEndDraftBO.IS_CHILD = true;
                        }
                        else
                        {
                            objHighEndDraftBO.IS_CHILD = false;
                        }
                        if (ddlRelationWithHead.SelectedIndex > 0)
                        {
                            objHighEndDraftBO.RELATION_WITH_HEAD = ddlRelationWithHead.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objHighEndDraftBO.RELATION_WITH_HEAD = "";
                        }

                        if (txtage.Value.ToString().Trim().Length > 0)
                        {
                            objHighEndDraftBO.AGE = Convert.ToInt64(txtage.Value.ToString().Trim());
                        }
                        else
                        {
                            objHighEndDraftBO.AGE = 0;
                        }
                        objHighEndDraftBO.AGE_TIME = DDlage.SelectedValue.Trim();
                        objHighEndDraftBO.MOBILE = txtMobileNo.Value.ToString().Trim();
                        objHighEndDraftBO.CASTE = ddlmastercast.SelectedItem.Text.Trim();
                        objHighEndDraftBO.MARITAL_STATUS = ddlMaritalStatus.SelectedIndex > 0 ? ddlMaritalStatus.SelectedItem.Text : string.Empty;
                        subaddress = txtAddress.Value.ToString().Trim();
                        if (subaddress.Length > 100)
                        {
                            subaddress = subaddress.Substring(0, 100);
                        }
                        objHighEndDraftBO.ADDRESS = subaddress;
                        if (ddlFamilyType.SelectedIndex > 0)
                        {
                            objHighEndDraftBO.FAMILY_TYPE = ddlFamilyType.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objHighEndDraftBO.FAMILY_TYPE = "";
                        }
                        if (ddlFamilyCardType.SelectedIndex > 0)
                        {
                            objHighEndDraftBO.FAMILY_CARD_TYPE = ddlFamilyCardType.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objHighEndDraftBO.FAMILY_CARD_TYPE = "";
                        }
                        objHighEndDraftBO.EMAIL = txtMail.Value.Trim();
                        objHighEndDraftBO.PATIENT_VILLAGE = TxtVillage.Text.Trim();
                        objHighEndDraftBO.PATIENT_STATE = TxtState.Text.Trim();
                        objHighEndDraftBO.PATIENT_TALUK = TxtCityTB.Text.Trim();
                        objHighEndDraftBO.PATIENT_COUNTRY = TxtCountryTB.Text.Trim();
                        objHighEndDraftBO.PINCODE = TxtPostalCodeTB.Text.Trim();

                        objHighEndDraftBO.SUBMITTED_BY = Convert.ToString(Session["userid"]);
                        objHighEndDraftBO.PATIENT_DISTRICT = TxtDistrict.Text.Trim();

                        objHighEndDraftBO.ENROLMENTTYPE = hidEnrolmentType.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidEnrolmentType.Value.Trim());
                        //objHighEndDraftBO.AADHAR_CARD_NO = txtAadharCardNo.Text.ToString().Trim();
                        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length == 12)
                        {
                            objHighEndDraftBO.AADHAR_CARD_NO = Request.Form["txtAadharCardNo"].ToString();
                        }
                        else
                        {
                            objHighEndDraftBO.AADHAR_CARD_NO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
                        }
                        string remarks = txtDmoRemarks.Text.ToString().Trim();
                        if (remarks.Length > 1000)
                        {
                            remarks = remarks.Substring(0, 1000);
                        }
                        objHighEndDraftBO.REMARKS = remarks;

                        objHighEndDraftBO.PACKAGE_PRO = ddlPackage.SelectedItem.Text.ToString().Trim();
                        objHighEndDraftBO.PACKAGE_RATE = lblPackageRate.Text.ToString().Trim();

                        objHighEndDraftBO.DONOR_NAME = txtDonor_Name.Text.ToString().Trim();
                        objHighEndDraftBO.DONOR_FATHERNAME = txtDonor_FatherName.Text.ToString().Trim();
                        objHighEndDraftBO.DONOR_RELATION = ddlDonor_Relationship.SelectedIndex > 0 ? ddlDonor_Relationship.SelectedItem.Text.ToString() : string.Empty;
                        objHighEndDraftBO.DONOR_DATE_OF_BIRTH = txtDonor_DateOfBirth.Value != "" ? Convert.ToString(txtDonor_DateOfBirth.Value) : string.Empty;
                        objHighEndDraftBO.DONOR_AGE = txtDonor_Age.Value.ToString().Trim().Length > 0 ? Convert.ToInt64(txtDonor_Age.Value.ToString().Trim()) : 0;
                        objHighEndDraftBO.DONOR_AGE_TIME = ddlDonor_Age.SelectedIndex > 0 ? ddlDonor_Age.SelectedValue.Trim() : string.Empty;
                        objHighEndDraftBO.DONOR_GENDER = ddlDonor_Gender.SelectedIndex > 0 ? ddlDonor_Gender.SelectedValue.Trim() : string.Empty;
                        objHighEndDraftBO.TRANSPLANT_TYPE = ddlTransplantType.SelectedIndex > 0 ? ddlTransplantType.SelectedValue.Trim() : string.Empty;

                        objHighEndDraftBO.CONSULTANT1 = ddlConsultant1.SelectedIndex > 0 ? ddlConsultant1.SelectedItem.Value.ToString() : string.Empty;
                        objHighEndDraftBO.CONSULTANT2 = ddlConsultant2.SelectedIndex > 0 ? ddlConsultant2.SelectedItem.Value.ToString() : string.Empty;
                        objHighEndDraftBO.CONSULTANT3 = ddlConsultant3.SelectedIndex > 0 ? ddlConsultant3.SelectedItem.Value.ToString() : string.Empty;
                        objHighEndDraftBO.CONSULTANT4 = ddlConsultant4.SelectedIndex > 0 ? ddlConsultant4.SelectedItem.Value.ToString() : string.Empty;
                        objHighEndDraftBO.CONSULTANT5 = ddlConsultant5.SelectedIndex > 0 ? ddlConsultant5.SelectedItem.Value.ToString() : string.Empty;
                        objHighEndDraftBO.CONSULTANT6 = ddlConsultant6.SelectedIndex > 0 ? ddlConsultant6.SelectedItem.Value.ToString() : string.Empty;

                        objHighEndDraftBO.BMT_SETTING = lblBMT_SETTING.Value;
                        objHighEndDraftBO.BMT_TYPE = ddlBMT.SelectedIndex > 0 ? ddlBMT.SelectedItem.Value.ToString() : string.Empty;
                        objHighEndDraftBO.BMT_SUBTYPE = ddlBMT_SubType.SelectedIndex > 0 ? ddlBMT_SubType.SelectedItem.Value.ToString() : string.Empty;
                        objHighEndDraftBO.STAGE_SETTING = lblSTAGE_SETTING.Value;

                        DataTable dtRecipient = new DataTable();
                        dtRecipient.Columns.Add("INVESTIGATION_ID");
                        dtRecipient.Columns.Add("PATIENT_TYPE");
                        dtRecipient.Columns.Add("PROCEDURECODE");
                        dtRecipient.Columns.Add("AVAILABLE");
                        dtRecipient.Columns.Add("TESTNAME");
                        dtRecipient.Columns.Add("TESTDATE");
                        dtRecipient.Columns.Add("RESULT");
                        dtRecipient.Columns.Add("REMARKS");
                        dtRecipient.Columns.Add("DOCUMENT1");

                        refid = objHighEndBAL.SaveHighEndDraft(objHighEndDraftBO, refnoprefix);


                        //Investigation Details
                        if (!String.IsNullOrEmpty(refid))
                        {
                            foreach (GridViewRow row in GVRecipient.Rows)
                            {
                                CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                                TextBox TxtDate = ((TextBox)row.FindControl("txtdate"));
                                TextBox TxtRes = ((TextBox)row.FindControl("txtResult"));
                                TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                                DataRow dr = dtRecipient.NewRow();
                                dr["INVESTIGATION_ID"] = GVRecipient.DataKeys[row.RowIndex].Values[2].ToString();
                                dr["PATIENT_TYPE"] = "Recipient";
                                dr["PROCEDURECODE"] = GVRecipient.DataKeys[row.RowIndex].Values[0].ToString();
                                dr["TESTNAME"] = GVRecipient.DataKeys[row.RowIndex].Values[1].ToString();

                                if (chkAvail.Checked == true)
                                    dr["AVAILABLE"] = "1";
                                else
                                    dr["AVAILABLE"] = "0";

                                dr["TESTDATE"] = TxtDate.Text;
                                dr["RESULT"] = TxtRes.Text;
                                dr["REMARKS"] = TxtRem.Text;

                                string[] ArrFileNames_gv = new string[1];
                                string[] ArrLabelNames = new string[1];
                                ArrLabelNames[0] = "FileEAS_" + (row.RowIndex + 1);

                                LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                                FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                                FileUpload[] files = new FileUpload[1] { file };

                                ArrFileNames = UploadDocuement(files, refid, "HRD");
                                if (file.PostedFile.FileName.Length > 1)
                                {
                                    dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                                }
                                else
                                {
                                    dr["DOCUMENT1"] = lblfile.Text;
                                }

                                dtRecipient.Rows.Add(dr);
                            }

                            foreach (GridViewRow row in GVDonor.Rows)
                            {
                                CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                                TextBox TxtDate = ((TextBox)row.FindControl("txtdate"));
                                TextBox TxtRes = ((TextBox)row.FindControl("txtResult"));
                                TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                                DataRow dr = dtRecipient.NewRow();
                                dr["INVESTIGATION_ID"] = GVDonor.DataKeys[row.RowIndex].Values[2].ToString();
                                dr["PATIENT_TYPE"] = "Donor";
                                dr["PROCEDURECODE"] = GVDonor.DataKeys[row.RowIndex].Values[0].ToString();
                                dr["TESTNAME"] = GVDonor.DataKeys[row.RowIndex].Values[1].ToString();

                                if (chkAvail.Checked == true)
                                    dr["AVAILABLE"] = "1";
                                else
                                    dr["AVAILABLE"] = "0";

                                dr["TESTDATE"] = TxtDate.Text;
                                dr["RESULT"] = TxtRes.Text;
                                dr["REMARKS"] = TxtRem.Text;

                                string[] ArrFileNames_gv = new string[1];
                                string[] ArrLabelNames = new string[1];
                                ArrLabelNames[0] = "FileEAS_" + (row.RowIndex + 1);

                                LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                                FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                                FileUpload[] files = new FileUpload[1] { file };

                                ArrFileNames = UploadDocuement(files, refid, "HDD");
                                if (file.PostedFile != null && file.PostedFile.FileName.Length > 1)
                                {
                                    dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                                }
                                else
                                {
                                    dr["DOCUMENT1"] = lblfile.Text;
                                }

                                dtRecipient.Rows.Add(dr);
                            }

                            string hid = "1";
                            Int64 num = 0;
                            if (ViewState["HID"] != null && Int64.TryParse(ViewState["HID"].ToString(), out num))
                            {
                                hid = (num + 1).ToString();
                            }
                            objHighEndBAL.SaveHighEndInvestigation(refid, hid, dtRecipient);
                        }

                        if (!String.IsNullOrEmpty(refid))
                        {
                            hidRefno.Value = refid;
                            FileUpload[] FileUploadDoc = new FileUpload[6] { fupUploadFiles1, fupUploadFiles2, fupUploadFiles3, fupUploadFiles4, fupUploadFiles5, fupUploadFiles6 };
                            ArrFileNames = UploadDocuement(FileUploadDoc, refid, "HAD");
                            if (Convert.ToString(ArrFileNames[0]) != null)
                            {
                                objHighEndDraftBO.UPLOAD_FILE1 = Convert.ToString(ArrFileNames[0]);
                            }
                            else if (LBFile1.Text.Length > 0)
                            {
                                objHighEndDraftBO.UPLOAD_FILE1 = LBFile1.Text.Trim();
                            }
                            else
                            {
                                objHighEndDraftBO.UPLOAD_FILE1 = "";
                            }

                            if (Convert.ToString(ArrFileNames[1]) != null)
                            {
                                objHighEndDraftBO.UPLOAD_FILE2 = Convert.ToString(ArrFileNames[1]);
                            }
                            else if (LBFile2.Text.Length > 0)
                            {
                                objHighEndDraftBO.UPLOAD_FILE2 = LBFile2.Text.Trim();
                            }
                            else
                            {
                                objHighEndDraftBO.UPLOAD_FILE2 = "";
                            }


                            if (Convert.ToString(ArrFileNames[2]) != null)
                            {
                                objHighEndDraftBO.UPLOAD_FILE3 = Convert.ToString(ArrFileNames[2]);
                            }
                            else if (LBFile3.Text.Length > 0)
                            {
                                objHighEndDraftBO.UPLOAD_FILE3 = LBFile3.Text.Trim();
                            }
                            else
                            {
                                objHighEndDraftBO.UPLOAD_FILE3 = "";
                            }

                            if (Convert.ToString(ArrFileNames[3]) != null)
                            {
                                objHighEndDraftBO.UPLOAD_FILE4 = Convert.ToString(ArrFileNames[3]);
                            }
                            else if (LBFile4.Text.Length > 0)
                            {
                                objHighEndDraftBO.UPLOAD_FILE4 = LBFile4.Text.Trim();
                            }
                            else
                            {
                                objHighEndDraftBO.UPLOAD_FILE4 = "";
                            }

                            if (Convert.ToString(ArrFileNames[4]) != null)
                            {
                                objHighEndDraftBO.UPLOAD_FILE5 = Convert.ToString(ArrFileNames[4]);
                            }
                            else if (LBFile5.Text.Length > 0)
                            {
                                objHighEndDraftBO.UPLOAD_FILE5 = LBFile5.Text.Trim();
                            }
                            else
                            {
                                objHighEndDraftBO.UPLOAD_FILE5 = "";
                            }

                            if (Convert.ToString(ArrFileNames[5]) != null)
                            {
                                objHighEndDraftBO.UPLOAD_FILE6 = Convert.ToString(ArrFileNames[5]);
                            }
                            else if (LBFile6.Text.Length > 0)
                            {
                                objHighEndDraftBO.UPLOAD_FILE6 = LBFile6.Text.Trim();
                            }
                            else
                            {
                                objHighEndDraftBO.UPLOAD_FILE6 = "";
                            }

                            Remark1 = txtUploadFilesRemarks1.Text.Trim();
                            if (Remark1.Length > 500)
                            {
                                Remark1 = Remark1.Substring(0, 500);
                            }
                            Remark2 = txtUploadFilesRemarks2.Text.Trim();
                            if (Remark2.Length > 500)
                            {
                                Remark2 = Remark2.Substring(0, 500);
                            }
                            Remark3 = txtUploadFilesRemarks3.Text.Trim();
                            if (Remark3.Length > 500)
                            {
                                Remark3 = Remark3.Substring(0, 500);
                            }
                            Remark4 = txtUploadFilesRemarks4.Text.Trim();
                            if (Remark4.Length > 500)
                            {
                                Remark4 = Remark4.Substring(0, 500);
                            }
                            Remark5 = txtUploadFilesRemarks5.Text.Trim();
                            if (Remark5.Length > 500)
                            {
                                Remark5 = Remark5.Substring(0, 500);
                            }

                            Remark6 = txtUploadFilesRemarks6.Text.Trim();
                            if (Remark6.Length > 500)
                            {
                                Remark6 = Remark6.Substring(0, 500);
                            }

                            objHighEndDraftBO.UPLOAD_FILE1_REMARKS = Remark1;
                            objHighEndDraftBO.UPLOAD_FILE2_REMARKS = Remark2;
                            objHighEndDraftBO.UPLOAD_FILE3_REMARKS = Remark3;
                            objHighEndDraftBO.UPLOAD_FILE4_REMARKS = Remark4;
                            objHighEndDraftBO.UPLOAD_FILE5_REMARKS = Remark5;
                            objHighEndDraftBO.UPLOAD_FILE6_REMARKS = Remark6;

                            objHighEndBAL.SaveHighEndDraftFiles(objHighEndDraftBO, refid);
                            if (btnSubmit.Text.Equals("Submit"))
                            {
                                Session["msg"] = "HighEnd basic Info. Has Been Submitted For RefNo: " + refid + ".";
                            }
                            else
                            {
                                Session["msg"] = "HighEnd basic Info. Has Been Updated For RefNo: " + refid + ".";
                            }
                        }
                        else
                        {
                            Session["msg"] = "HighEnd cannot be saved now, please try after some time";
                        }
                        Response.Redirect("HighEndInbox.aspx");
                    }


                    lblMessage.Text = "Please enter POLICY YEAR NUMBER PREFIX master without special characters.";
                    return;
                }
                lblMessage.Text = "POLICY YEAR NUMBER PREFIX should be less than or equal to 10 characters ";
            }
            string procedure1 = ddlPackage.SelectedItem.Text.ToString().Trim();
            procedure1 = procedure1.Replace(" ", "");
            ddlPackage.Attributes.Add("onchange", "javascript:OnClientSelectedIndexChangedFun();");

            if (procedure1 == "CMU0408:AUDITORYBRAINSTEMIMPLANT<6YEARS" || procedure1 == "CMU0407:COCHLEARIMPLANTSURGERY<6YEARS")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:OnClientSelectedIndexChangedFun(); ", true);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected void btnDraftSave_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);

            if (userrole.ToLower().ToString().Equals("highend dmo"))
            {
                saveData("DRAFT");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);

            if (userrole.ToLower().ToString().Equals("highend dmo"))
            {
                saveData("SUBMITTED");
            }
            else if (userrole.ToLower().ToString().Equals("highend validator"))
            {
                saveDataByValidator();
            }
            else
            {
                saveDataByUserRole();
            }


            //string refno = HyperLinkRefNo.Text.Trim();
            //string cachkey = "HIGHENDDRAFT" + refno + userrole;
            //Cache.Remove(cachkey);

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void FillPolicyAmount()
    {
        double TotalPolicyAmt = 0;
        DataTable dtPolicy = new DataTable();
        objPolicyBAL = new PolicyBAL();

        dtPolicy = objPolicyBAL.GetHealthSchemeInfo(DdlProvider.SelectedItem.Value.Trim(), policyid);
        if (dtPolicy.Rows.Count > 0)
        {
            if (Double.TryParse(dtPolicy.Rows[0]["SUM_ASSURED"].ToString(), out TotalPolicyAmt))
            { }
            lblPolicySum.Text = Math.Round(TotalPolicyAmt, 0).ToString();

            lblPolicyStart.Text = dtPolicy.Rows[0]["FROMDATE"].ToString();
            lblPolicyEnd.Text = dtPolicy.Rows[0]["TODATE"].ToString();
        }
        lblTotalClaimedAmt.Text = "0";
        lblTotalPreauthAmt.Text = "0";
        lblTotalBalanceAmt.Text = lblPolicySum.Text;
    }

    public int getSearchBsiDetails(string policyno, string rationcardno, string tpacode)
    {
        int intRowCount = 0;
        Double TotalPreauthAmt = 0;
        Double TotalClaimedAmt = 0;
        Double TotalPolicyAmt = 0;
        Double TotalAppAmt = 0;

        try
        {
            objClaimsBAL = new ClaimsBAL();
            DataTable dt = new DataTable();
            dt = objClaimsBAL.getSearchBsiDetails(policyno, rationcardno, tpacode, policyid);
            intRowCount = dt.Rows.Count > 0 ? 1 : 0;

            if (dt.Rows.Count > 0)
            {
                if (Double.TryParse(lblPolicySum.Text, out TotalPolicyAmt))
                { }
                if (Double.TryParse(dt.Rows[0]["App_Amt"].ToString(), out TotalAppAmt))
                { }
                if (Double.TryParse(dt.Rows[0]["Preauth_Amt"].ToString(), out TotalPreauthAmt))
                { }
                if (Double.TryParse(dt.Rows[0]["CH_Amt"].ToString(), out TotalClaimedAmt))
                { }

                lblTotalPreauthAmt.Text = TotalPreauthAmt.ToString();
                lblTotalClaimedAmt.Text = TotalClaimedAmt.ToString();

                lblTotalBalanceAmt.Text = TotalAppAmt > 0 ? (TotalPolicyAmt - TotalAppAmt).ToString() : TotalPolicyAmt.ToString();

            }
            else
            {
                lblTotalPreauthAmt.Text = "0";
                lblTotalClaimedAmt.Text = "0";
                lblTotalBalanceAmt.Text = lblPolicySum.Text;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return intRowCount;
    }

    //protected void GVRecipient_Upload_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    GridViewRow gRow = (GridViewRow)((Control)e.CommandSource).NamingContainer;
    //    string[] command = e.CommandName.ToString().Split('_');

    //    try
    //    {
    //        if (command[0].Equals("Upload"))
    //        {
    //            objHighEndBAL = new HighEndBAL();
    //            string REFNO = Convert.ToString(ViewState["REFNO"]).Trim();
    //            string strHid = Convert.ToString(ViewState["HID"]);

    //            LinkButton lblfile = ((LinkButton)gRow.FindControl("lblDocument1"));
    //            FileUpload File = ((FileUpload)gRow.FindControl("fbDocument1"));
    //            FileUpload[] files = new FileUpload[1] { File };

    //            string[] ArrFileNames = new string[1];
    //            string[] ArrLabelNames = new string[1];
    //            ArrLabelNames[0] = "File" + command[1] + "_" + (gRow.RowIndex + 1);

    //            if (ValidateRowFile(command[1], gRow, File, lblfile) == true)
    //            {
    //                ArrFileNames = UploadDocuement(files, Convert.ToString(ViewState["REFNO"]));
    //                if (ArrFileNames[0].ToString().Length > 3)
    //                {
    //                    lblfile.Text = ArrFileNames[0].ToString();
    //                }
    //            }

    //        }
    //    }
    //    catch (HttpException ex)
    //    {
    //        lblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
    //    }
    //    catch (Exception ex)
    //    {
    //        lblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
    //    }
    //}

    //private bool ValidateRowFile(string mastertypecode, GridViewRow gRow, FileUpload File, LinkButton lblfile)
    //{
    //    MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
    //    UnZipFile objUnZipFile = new UnZipFile();
    //    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
    //    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    //    int Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);

    //    string mastertypeEntitycode = "HSPRINT";
    //    DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
    //    if (dt.Rows.Count > 0)
    //    {
    //        UploadFileMaxSize = Convert.ToInt32(dt.Rows[0]["MASTER_DATA"].ToString());
    //        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
    //    }

    //    if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
    //    {
    //        if (File.PostedFile.FileName.Length > upload_filelength)
    //        {
    //            lblfile.Text = "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload....";
    //            return false;
    //        }
    //        if ((File.PostedFile.ContentLength > 0) && (File.PostedFile.ContentLength < UploadFileMaxSize))
    //        {
    //            string fileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
    //            if (objUnZipFile.CheckFileExtension(fileExt) == false)
    //            {
    //                lblfile.Text = "Only pdf, jpeg, jpg and gif File Format is Allowed.";
    //                return false;
    //            }
    //        }
    //        else
    //        {
    //            lblfile.Text = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.";
    //            return false;
    //        }
    //    }
    //    return true;
    //}

    protected void txtMeetingDate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            string tpaCode = DdlProvider.SelectedItem.Value.ToString().Trim();
            ddlPackage.ClearSelection();
            ddlPackage.Items.Clear();
            ddlPackage.Items.Insert(0, "Select");
            lblPackageRate.Text = "0";

            lblMessage.Text = "";

            if (txtMeetingDate.Text.Length < 10)
            {
                lblMessage.Text = "Please Select Date !";
            }
            else if (txtMeetingDate.Text.Length != 10)
            {
                lblMessage.Text = "Invalid Date format !";
            }
            if (HidHospcode.Value.Length < 3)
            {
                lblMessage.Text = "Please Select Hospital !";
                ddlMeeting_HeldAt_SelectedIndexChanged(null, null);
            }
            else
            {
                GetMeetingHeldAt(tpaCode, txtMeetingDate.Text.ToString());
                ddlMeeting_HeldAt_SelectedIndexChanged(null, null);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtMeetingDate_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtMeetingDate_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void ddlMeeting_HeldAt_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            string tpaCode = DdlProvider.SelectedItem.Value.ToString().Trim();

            ddlPackage.ClearSelection();
            ddlPackage.Items.Clear();
            ddlPackage.Items.Insert(0, "Select");
            lblPackageRate.Text = "0";

            lblMessage.Text = "";

            if (txtMeetingDate.Text.Length < 10)
            {
                lblMessage.Text = "Please Select Date !";
            }
            else if (txtMeetingDate.Text.Length != 10)
            {
                lblMessage.Text = "Invalid Date format !";
            }
            if (HidHospcode.Value.Length < 3)
            {
                lblMessage.Text = "Please Select Hospital !";
            }
            else if (ddlMeeting_HeldAt.SelectedIndex == 0)
            {
                lblMessage.Text = "Please Select Meeting Held At !";
                ddlPackage_SelectedIndexChanged(null, null);
            }
            else
            {
                GetHighEndPackages(tpaCode, HidHospcode.Value.ToString(), ddlMeeting_HeldAt.SelectedItem.Value);
                ddlPackage_SelectedIndexChanged(null, null);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlMeeting_HeldAt_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlMeeting_HeldAt_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void GetHighEndPackages(string tpaCode, string hospCode, string meetingHeldAtNo)
    {
        objHighEndBAL = new HighEndBAL();
        DataTable dt = objHighEndBAL.getHighEndPackagesByHospCode(tpaCode, hospCode, meetingHeldAtNo);

        ddlPackage.Items.Clear();
        ddlPackage.DataSource = dt;
        ddlPackage.DataTextField = Convert.ToString(dt.Columns["PROCEDURENAME"]);
        ddlPackage.DataValueField = Convert.ToString(dt.Columns["RATE_CONSULTANT"]);
        ddlPackage.DataBind();
        ddlPackage.Items.Insert(0, "Select");
    }

    private void GetMeetingHeldAt(string tpaCode, string meetingDate)
    {
        objHighEndBAL = new HighEndBAL();
        DataTable dt = objHighEndBAL.GetMeetingHeldAt(tpaCode, meetingDate);

        ddlMeeting_HeldAt.Items.Clear();
        ddlMeeting_HeldAt.DataSource = dt;
        ddlMeeting_HeldAt.DataTextField = Convert.ToString(dt.Columns["MEETING_HELDAT"]);
        ddlMeeting_HeldAt.DataValueField = Convert.ToString(dt.Columns["MEETING_HELDAT_NO"]);
        ddlMeeting_HeldAt.DataBind();
        ddlMeeting_HeldAt.Items.Insert(0, "Select");
    }


    protected void ddlTransplantType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblDonor_Name.Visible = false;
            lblDonor_dob.Visible = false;
            lblDonor_Age.Visible = false;
            lblDonor_Gender.Visible = false;
            tr_donor.Visible = false;
            td_grid_donor_header.Visible = false;
            GVDonor.Visible = false;
            if (ddlTransplantType.SelectedIndex > 0 && ddlTransplantType.SelectedItem.Text == "LIVE")
            {
                tr_donor.Visible = true;
                if (lblDONOR_VALIDATION.Value.ToString().Equals("Y"))
                {
                    lblDonor_Name.Visible = true;
                    lblDonor_dob.Visible = true;
                    lblDonor_Age.Visible = true;
                    lblDonor_Gender.Visible = true;
                }

                td_grid_donor_header.Visible = GVDonor.Rows.Count > 0 ? true : false;
                GVDonor.Visible = GVDonor.Rows.Count > 0 ? true : false;
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlTransplantType_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlTransplantType_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected void ddlBMT_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillBMTType(ddlBMT.SelectedItem.Value, DdlProvider.SelectedItem.Value);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlBMT_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlBMT_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    private void FillBMTType(string stageType, string providercode)
    {
        try
        {
            MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();

            ddlBMT_SubType.Items.Clear();
            DataTable dt = objMasterTypeBAL.GetMasterTypeData(stageType, providercode);
            if (dt.Rows.Count > 0)
            {
                ddlBMT_SubType.DataSource = dt;
                ddlBMT_SubType.DataTextField = Convert.ToString(dt.Columns["MASTER_DATA"]);
                ddlBMT_SubType.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA_ID"]);
                ddlBMT_SubType.DataBind();
            }
            ddlBMT_SubType.Items.Insert(0, "Select");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillBMTType() ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillBMTType() ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hypreffno = (HyperLink)e.Row.Cells[0].Controls[0];
                    hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);

                    //status 
                    string userrole = Convert.ToString(Session["userRole"]);
                    if (userrole.ToString() == "HighEnd DMO")
                    {
                        string status = e.Row.Cells[2].Text.Trim();
                        if (status.ToLower().Contains("approved") || status.ToLower().Equals("validated"))
                        {
                            e.Row.Cells[2].Text = "";
                        }
                    }
                }
            }
            catch (ThreadAbortException ex)
            {
            }
            catch (HttpException ex)
            {
                lblMessage.Text = Err_Text;
                appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
            catch (Exception ex)
            {
                lblMessage.Text = Err_Text;
                appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
        }
    }
}