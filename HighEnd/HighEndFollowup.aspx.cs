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

public partial class HighEnd_HighEndFollowup : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int VideoUploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["VideoUploadFile_MaxSize"]);
    int Uploadinmb = 0;
    int VidUploadinmb = 0;
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);

    HelperBAL objHelperBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    HighEndFollowupBO objHighEndFollowupBO = null;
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
        VidUploadinmb = ((VideoUploadFileMaxSize / 1024) / 1024);

        string fileUploadHeader = "only in pdf, gif, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        string videoUploadHeader = "only in avi, flv, wmv, mp4, mkv, mpg and 3gp files, Size < " + VidUploadinmb + " MB";

        Q1_lblupl_1.Text = Q2_lblupl_1.Text= Q3_lblupl_1.Text= Q4_lblupl_1.Text=fileUploadHeader;
        Q1_lblvidupl_1.Text = Q2_lblvidupl_1.Text = Q3_lblvidupl_1.Text = Q4_lblvidupl_1.Text = videoUploadHeader;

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
                string entitytype = Convert.ToString(Session["entitytype"]);
                string refno = "";

                Q1_txtRequestedAmount.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                Q1_txtRequestedAmount.Attributes.Add("Onpaste", "javascript:return false;");

                if (!IsPostBack)
                {
                    if (Request.QueryString["refno"] != null)
                    {
                        ViewState["DP_PayerCode"] = QueryStringModule.DecryptParam("payercode", Request.QueryString["payercode"].ToString());
                        ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        if ((refno.Length > 3) && (refno.Length < 31))
                        {
                            if (!objHelperBAL.CheckBlackList(refno))
                            {
                                HyperLinkRefNo.Text = refno;                                
                                TR_RefNo.Visible = true;
                                if (entitytype.Equals("T"))
                                {
                                    HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("../CGHS/ClaimHistory.aspx?refno=" + refno);
                                    //lbl_HyperLinkRefNo.Visible = false;
                                    //HyperLinkRefNo.Visible = false;
                                }
                               

                                //Q1_ddlDischargetype.Items.AddRange(objHelperBAL.GetDischargeType());
                                //Q2_ddlDischargetype.Items.AddRange(objHelperBAL.GetDischargeType());
                                //Q3_ddlDischargetype.Items.AddRange(objHelperBAL.GetDischargeType());
                                //Q4_ddlDischargetype.Items.AddRange(objHelperBAL.GetDischargeType());

                                ListItem[] dischargeType = objHelperBAL.GetDischargeType();
                                foreach (ListItem item in dischargeType)
                                {
                                    if (item.Value.Equals("0") || item.Value.Equals("Discharged") || item.Value.Equals("Death"))
                                    {
                                        Q1_ddlDischargetype.Items.Add(item.Text);
                                        Q2_ddlDischargetype.Items.Add(item.Text);
                                        Q3_ddlDischargetype.Items.Add(item.Text);
                                        Q4_ddlDischargetype.Items.Add(item.Text);
                                    }
                                }

                                objHighEndBAL = new HighEndBAL();
                                Q1_Uiic_PM_ddlStatus.Items.AddRange(objHighEndBAL.GetUiicPMStatus());
                                Q2_Uiic_PM_ddlStatus.Items.AddRange(objHighEndBAL.GetUiicPMStatus());
                                Q3_Uiic_PM_ddlStatus.Items.AddRange(objHighEndBAL.GetUiicPMStatus());
                                Q4_Uiic_PM_ddlStatus.Items.AddRange(objHighEndBAL.GetUiicPMStatus());

                                Q1_DCMO_ddlStatus.Items.AddRange(objHighEndBAL.GetDcmoStatus());
                                Q2_DCMO_ddlStatus.Items.AddRange(objHighEndBAL.GetDcmoStatus());
                                Q3_DCMO_ddlStatus.Items.AddRange(objHighEndBAL.GetDcmoStatus());
                                Q4_DCMO_ddlStatus.Items.AddRange(objHighEndBAL.GetDcmoStatus());

                                Q1_MO_ddlStatus.Items.AddRange(objHighEndBAL.GetMOStatus());
                                Q2_MO_ddlStatus.Items.AddRange(objHighEndBAL.GetMOStatus());
                                Q3_MO_ddlStatus.Items.AddRange(objHighEndBAL.GetMOStatus());
                                Q4_MO_ddlStatus.Items.AddRange(objHighEndBAL.GetMOStatus());

                                ViewState["QUARTER1_SUBMITTED_STATUS"] = string.Empty;
                                ViewState["CURRENT_QUARTER"] = string.Empty;
                                ViewState["QUARTER"] = string.Empty;
                                ViewState["QUARTER1_DCMO_STATUS"] = string.Empty;
                                ViewState["QUARTER1_UIIC_PM_STATUS"] = string.Empty;
                                ViewState["QUARTER1_MO_STATUS"] = string.Empty;

                                FillDraftDetails(refno);
                                fillGrid_Files(refno);

                                disableEntry();


                                //DisableControls(ViewState["CURRENT_QUARTER"].ToString(), ViewState["QUARTER1_SUBMITTED_STATUS"].ToString(), ViewState["QUARTER1_UIIC_PM_STATUS"].ToString(), ViewState["QUARTER1_MO_STATUS"].ToString());

                            }
                        }
                    }
                }
            }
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

    protected void disableGrid(GridView gv, bool flag)
    {
        foreach (GridViewRow row in gv.Rows)
        {
            Label lblDocTitle = ((Label)row.FindControl("lblDocumentTitle"));
            Label lblDocDesc = ((Label)row.FindControl("lblDocumentDescription"));
            HiddenField hidSize = ((HiddenField)row.FindControl("hidFileSize"));
            HiddenField hidFType = ((HiddenField)row.FindControl("hidFileType"));
            HiddenField hidOrder = ((HiddenField)row.FindControl("hidRowOrder"));
            HiddenField hidMandatory = ((HiddenField)row.FindControl("hidDocumentMandatory"));
            CheckBox chkAvail = (CheckBox)row.FindControl("checkAvailable");
            LinkButton lnkFile = ((LinkButton)row.FindControl("lblDocument1"));
            FileUpload fileDoc = ((FileUpload)row.FindControl("fbDocument1"));
            FileUpload[] gvFileUploadDoc = new FileUpload[1] { fileDoc };
            TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

            chkAvail.Enabled = flag;
            TxtRem.Enabled = flag;
        }

    }


    protected void disableEntry()
    {

        string quater = ViewState["QUARTER"].ToString();

        TR_Q1_DMO.Visible = TR_Q2_DMO.Visible = TR_Q3_DMO.Visible = TR_Q4_DMO.Visible = false;
        TR_Q1_Uiic_PM.Visible = TR_Q2_Uiic_PM.Visible = TR_Q3_Uiic_PM.Visible = TR_Q4_Uiic_PM.Visible = false;
        TR_Q1_DCMO.Visible = TR_Q2_DCMO.Visible = TR_Q3_DCMO.Visible = TR_Q4_DCMO.Visible = false;
        TR_Q1_MO.Visible = TR_Q2_MO.Visible = TR_Q3_MO.Visible = TR_Q4_MO.Visible = false;

        btnSubmit.Visible = false;

        if (lblSurgeryDate.Text.Trim().Length > 0)
        {
            string[] strDate = lblSurgeryDate.Text.Trim().Split(' ');
            DateTime suDate;
            string fSurgeryDate = strDate[0];
            if (DateTime.TryParseExact(fSurgeryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out suDate))
            {
                Int32 duration1 = 0;
                Int32.TryParse(hidFollowup1Duration.Value.Trim(), out duration1);
                DateTime followupDate1 = suDate.AddMonths(duration1);

                Int32 duration2 = 0;
                Int32.TryParse(hidFollowup2Duration.Value.Trim(), out duration2);
                DateTime followupDate2 = suDate.AddMonths(duration2);

                Int32 duration3 = 0;
                Int32.TryParse(hidFollowup3Duration.Value.Trim(), out duration3);
                DateTime followupDate3 = suDate.AddMonths(duration3);

                Int32 duration4 = 0;
                Int32.TryParse(hidFollowup4Duration.Value.Trim(), out duration4);
                DateTime followupDate4 = suDate.AddMonths(duration4);

                DateTime currentDate = DateTime.Now;

                if (suDate <= currentDate && followupDate1 >= currentDate)
                {
                    ViewState["CURRENT_QUARTER"] = "FOLLOWUP1";

                    TR_Q1_DMO.Visible = true;
                    if (Session["userrole"].ToString().ToLower().Equals("highend dmo"))
                    {
                        disableFileds("FOLLOWUP1", false);
                        btnSubmit.Visible = false;

                        if (String.IsNullOrEmpty(hidQ1_dmoStatus.Value))
                        {
                            disableFileds("FOLLOWUP1", true);
                            btnSubmit.Visible = true;
                        }
                        if (!String.IsNullOrEmpty(hidQ1_dmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ1_dcmoStatus.Value.Trim().ToString()))
                        {
                            TR_Q1_DCMO.Visible = true;
                            if (hidQ1_dcmoStatus.Value.Trim().ToString().ToLower().Equals("no"))
                            {
                                disableFileds("FOLLOWUP1", true);
                                Q1_DCMO_ddlStatus.Enabled = false;
                                Q1_DCMO_txtRemarks.Enabled = false;
                                btnSubmit.Visible = true;
                            }
                        }
                        if (!String.IsNullOrEmpty(hidQ1_dmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ1_dcmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ1_moStatus.Value.Trim().ToString()))
                        {
                            TR_Q1_DCMO.Visible = true;
                            TR_Q1_MO.Visible = true;
                            disableFileds("FOLLOWUP1", false);
                        }
                    }
                }


                if (followupDate1 < currentDate && followupDate2 >= currentDate)
                {
                    ViewState["CURRENT_QUARTER"] = "FOLLOWUP2";

                    //if ((!String.IsNullOrEmpty(hidQ1_dmoStatus.Value) && (hidQ1_dcmoStatus.Value.ToLower().Equals("yes")) && hidQ1_moStatus.Value.ToLower().Equals("approved")))
                    //{
                    //    TR_Q2_DMO.Visible = true;
                    //}
                    //else
                    //{
                    //    TR_Q2_DMO.Visible = false;
                    //}

                    TR_Q2_DMO.Visible = true;

                    if (hidQ1_dmoStatus.Value.Length > 0)
                    {
                        TR_Q1_DMO.Visible = true;
                        disableFileds("FOLLOWUP1", false);
                        TR_Q1_DCMO.Visible = true;
                        TR_Q1_MO.Visible = true;
                    }

                    if (Session["userrole"].ToString().ToLower().Equals("highend dmo"))
                    {
                        disableFileds("FOLLOWUP2", false);
                        btnSubmit.Visible = true;

                        if (String.IsNullOrEmpty(hidQ2_dmoStatus.Value.Trim().ToString()))
                        {
                            disableFileds("FOLLOWUP2", true);                           
                            btnSubmit.Visible = true;
                        }
                        if (!String.IsNullOrEmpty(hidQ2_dmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ2_dcmoStatus.Value.Trim().ToString()))
                        {
                            TR_Q2_DCMO.Visible = true;
                            if (hidQ2_dcmoStatus.Value.Trim().ToString().ToLower().Equals("no"))
                            {
                                disableFileds("FOLLOWUP2", true);
                                Q2_DCMO_ddlStatus.Enabled = false;
                                Q2_DCMO_txtRemarks.Enabled = false;
                                btnSubmit.Visible = true;
                            }
                        }
                        if (!String.IsNullOrEmpty(hidQ2_dmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ2_dcmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ2_moStatus.Value.Trim().ToString()))
                        {
                            TR_Q2_DCMO.Visible = true;
                            TR_Q2_MO.Visible = true;
                        }
                    }


                }


                if (followupDate2 <= currentDate && followupDate3 >= currentDate)
                {
                    ViewState["CURRENT_QUARTER"] = "FOLLOWUP3";

                    TR_Q3_DMO.Visible = true;

                    if (hidQ1_dmoStatus.Value.Length > 0)
                    {
                        TR_Q1_DMO.Visible = true;
                        disableFileds("FOLLOWUP1", false);
                        TR_Q1_DCMO.Visible = hidQ1_dcmoStatus.Value.Length > 0 ? true : false;
                        TR_Q1_MO.Visible = hidQ1_moStatus.Value.Length > 0 ? true : false;
                    }

                    if (hidQ2_dmoStatus.Value.Length > 0)
                    {
                        TR_Q2_DMO.Visible = true;
                        disableFileds("FOLLOWUP2", false);
                        TR_Q2_DCMO.Visible = hidQ2_dcmoStatus.Value.Length > 0 ? true : false;
                        TR_Q2_MO.Visible = hidQ2_moStatus.Value.Length > 0 ? true : false;
                    }


                    if (Session["userrole"].ToString().ToLower().Equals("highend dmo"))
                    {
                        disableFileds("FOLLOWUP3", false);
                        btnSubmit.Visible = false;

                        if (String.IsNullOrEmpty(hidQ3_dmoStatus.Value.Trim().ToString()) || (!String.IsNullOrEmpty(hidQ3_dmoStatus.Value.Trim().ToString()) && !quater.Equals(ViewState["CURRENT_QUARTER"].ToString())))
                        {
                            disableFileds("FOLLOWUP3", true);
                            btnSubmit.Visible = true;
                        }
                        if (!String.IsNullOrEmpty(hidQ3_dmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ3_dcmoStatus.Value.Trim().ToString()) && quater.Equals(ViewState["CURRENT_QUARTER"].ToString()))
                        {
                            TR_Q3_DCMO.Visible = true;
                            if (hidQ3_dcmoStatus.Value.Trim().ToString().ToLower().Equals("no"))
                            {
                                disableFileds("FOLLOWUP3", true);
                                Q3_DCMO_ddlStatus.Enabled = false;
                                Q3_DCMO_txtRemarks.Enabled = false;
                                btnSubmit.Visible = true;
                            }
                        }
                        if (!String.IsNullOrEmpty(hidQ3_dmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ3_dcmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ3_moStatus.Value.Trim().ToString()) && quater.Equals(ViewState["CURRENT_QUARTER"].ToString()))
                        {
                            TR_Q3_DCMO.Visible = true;
                            TR_Q3_MO.Visible = true;

                            disableFileds("FOLLOWUP3", false);
                        }
                    }
                }


                if (followupDate3 < currentDate && followupDate4 >= currentDate)
                {
                    ViewState["CURRENT_QUARTER"] = "FOLLOWUP4";

                    TR_Q4_DMO.Visible = true;

                    if (hidQ1_dmoStatus.Value.Length > 0)
                    {
                        TR_Q1_DMO.Visible = true;
                        disableFileds("FOLLOWUP1", false);
                        TR_Q1_DCMO.Visible = hidQ1_dcmoStatus.Value.Length > 0 ? true : false;
                        TR_Q1_MO.Visible = hidQ1_moStatus.Value.Length > 0 ? true : false;
                    }

                    if (hidQ2_dmoStatus.Value.Length > 0)
                    {
                        TR_Q2_DMO.Visible = true;
                        disableFileds("FOLLOWUP2", false);
                        TR_Q2_DCMO.Visible = hidQ2_dcmoStatus.Value.Length > 0 ? true : false;
                        TR_Q2_MO.Visible = hidQ2_moStatus.Value.Length > 0 ? true : false;
                    }

                    if (hidQ3_dmoStatus.Value.Length > 0)
                    {
                        TR_Q3_DMO.Visible = true;
                        disableFileds("FOLLOWUP3", false);
                        TR_Q3_DCMO.Visible = hidQ3_dcmoStatus.Value.Length > 0 ? true : false;
                        TR_Q3_MO.Visible = hidQ3_moStatus.Value.Length > 0 ? true : false;
                    }

                    if (Session["userrole"].ToString().ToLower().Equals("highend dmo"))
                    {
                        disableFileds("FOLLOWUP4", false);
                        btnSubmit.Visible = false;

                        if (String.IsNullOrEmpty(hidQ4_dmoStatus.Value.Trim().ToString()) || (!String.IsNullOrEmpty(hidQ4_dmoStatus.Value.Trim().ToString()) && !quater.Equals(ViewState["CURRENT_QUARTER"].ToString())))
                        {
                            disableFileds("FOLLOWUP4", true);
                            btnSubmit.Visible = true;
                        }
                        if (!String.IsNullOrEmpty(hidQ4_dmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ4_dcmoStatus.Value.Trim().ToString()) && quater.Equals(ViewState["CURRENT_QUARTER"].ToString()))
                        {
                            TR_Q4_DCMO.Visible = true;
                            if (hidQ4_dcmoStatus.Value.Trim().ToString().ToLower().Equals("no"))
                            {
                                disableFileds("FOLLOWUP4", true);
                                Q4_DCMO_ddlStatus.Enabled = false;
                                Q4_DCMO_txtRemarks.Enabled = false;
                                btnSubmit.Visible = true;
                            }
                        }
                        if (!String.IsNullOrEmpty(hidQ4_dmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ4_dcmoStatus.Value.Trim().ToString()) && !String.IsNullOrEmpty(hidQ4_moStatus.Value.Trim().ToString()) && quater.Equals(ViewState["CURRENT_QUARTER"].ToString()))
                        {
                            TR_Q4_DCMO.Visible = true;
                            TR_Q4_MO.Visible = true;

                            disableFileds("FOLLOWUP4", false);
                        }
                    }
                }


            }
        }


        if (Session["userrole"].ToString().ToLower().Equals("highend dcmo"))
        {
            btnSubmit.Visible = false;
            TR_Q1_DMO.Visible = TR_Q2_DMO.Visible = TR_Q3_DMO.Visible = TR_Q4_DMO.Visible = false;
            TR_Q1_DCMO.Visible = TR_Q2_DCMO.Visible = TR_Q3_DCMO.Visible = TR_Q4_DCMO.Visible = false;
            TR_Q1_MO.Visible = TR_Q2_MO.Visible = TR_Q3_MO.Visible = TR_Q4_MO.Visible = false;

            if (quater.Equals("FOLLOWUP1"))
            {

                if (!String.IsNullOrEmpty(hidQ1_dmoStatus.Value))
                {
                    TR_Q1_DMO.Visible = true;
                    disableFileds("FOLLOWUP1", false);

                    if (String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ1_moStatus.Value))
                    {
                        TR_Q1_DCMO.Visible = true;
                        Q1_DCMO_ddlStatus.Enabled = true;
                        Q1_DCMO_txtRemarks.Enabled = true;
                        btnSubmit.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ1_dcmoStatus.Value))
                    {
                        TR_Q1_DCMO.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ1_moStatus.Value))
                    {
                        TR_Q1_MO.Visible = true;
                    }
                }
            }

            if (quater.Equals("FOLLOWUP2"))
            {
                TR_Q1_DMO.Visible = !String.IsNullOrEmpty(hidQ1_dmoStatus.Value) ? true : false;

                TR_Q1_DCMO.Visible = !String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) ? true : false;

                TR_Q1_MO.Visible = !String.IsNullOrEmpty(hidQ1_moStatus.Value) ? true : false;

                if (!String.IsNullOrEmpty(hidQ2_dmoStatus.Value))
                {
                    TR_Q2_DMO.Visible = true;
                    disableFileds("FOLLOWUP1", false);
                    disableFileds("FOLLOWUP2", false);

                    if (String.IsNullOrEmpty(hidQ2_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ2_moStatus.Value))
                    {
                        TR_Q2_DCMO.Visible = true;
                        Q2_DCMO_ddlStatus.Enabled = true;
                        Q2_DCMO_txtRemarks.Enabled = true;
                        btnSubmit.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ2_dcmoStatus.Value))
                    {
                        TR_Q2_DCMO.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ2_moStatus.Value))
                    {
                        TR_Q2_MO.Visible = true;
                    }
                }
            }


            if (quater.Equals("FOLLOWUP3"))
            {
                TR_Q1_DMO.Visible = !String.IsNullOrEmpty(hidQ1_dmoStatus.Value) ? true : false;
                TR_Q2_DMO.Visible = !String.IsNullOrEmpty(hidQ2_dmoStatus.Value) ? true : false;

                TR_Q1_DCMO.Visible = !String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) ? true : false;
                TR_Q2_DCMO.Visible = !String.IsNullOrEmpty(hidQ2_dcmoStatus.Value) ? true : false;

                TR_Q1_MO.Visible = !String.IsNullOrEmpty(hidQ1_moStatus.Value) ? true : false;
                TR_Q2_MO.Visible = !String.IsNullOrEmpty(hidQ2_moStatus.Value) ? true : false;

                if (!String.IsNullOrEmpty(hidQ3_dmoStatus.Value))
                {
                    TR_Q3_DMO.Visible = true;
                    disableFileds("FOLLOWUP1", false);
                    disableFileds("FOLLOWUP2", false);
                    disableFileds("FOLLOWUP3", false);

                    if (String.IsNullOrEmpty(hidQ3_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ3_moStatus.Value))
                    {                        
                        TR_Q3_DCMO.Visible = true;
                        Q3_DCMO_ddlStatus.Enabled = true;
                        Q3_DCMO_txtRemarks.Enabled = true;
                        btnSubmit.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ3_dcmoStatus.Value))
                    {
                        TR_Q3_DCMO.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ3_moStatus.Value))
                    {
                        TR_Q3_MO.Visible = true;
                    }
                }
            }


            if (quater.Equals("FOLLOWUP4"))
            {
                TR_Q1_DMO.Visible = !String.IsNullOrEmpty(hidQ1_dmoStatus.Value) ? true : false;
                TR_Q2_DMO.Visible = !String.IsNullOrEmpty(hidQ2_dmoStatus.Value) ? true : false;
                TR_Q3_DMO.Visible = !String.IsNullOrEmpty(hidQ3_dmoStatus.Value) ? true : false;

                TR_Q1_DCMO.Visible = !String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) ? true : false;
                TR_Q2_DCMO.Visible = !String.IsNullOrEmpty(hidQ2_dcmoStatus.Value) ? true : false;
                TR_Q3_DCMO.Visible = !String.IsNullOrEmpty(hidQ3_dcmoStatus.Value) ? true : false;

                TR_Q1_MO.Visible = !String.IsNullOrEmpty(hidQ1_moStatus.Value) ? true : false;
                TR_Q2_MO.Visible = !String.IsNullOrEmpty(hidQ2_moStatus.Value) ? true : false;
                TR_Q3_MO.Visible = !String.IsNullOrEmpty(hidQ3_moStatus.Value) ? true : false;


                if (!String.IsNullOrEmpty(hidQ4_dmoStatus.Value))
                {
                    TR_Q4_DMO.Visible = true;
                    disableFileds("FOLLOWUP1", false);
                    disableFileds("FOLLOWUP2", false);
                    disableFileds("FOLLOWUP3", false);
                    disableFileds("FOLLOWUP4", false);

                    if (String.IsNullOrEmpty(hidQ4_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ4_moStatus.Value))
                    {
                        TR_Q4_DCMO.Visible = true;
                        Q4_DCMO_ddlStatus.Enabled = true;
                        Q4_DCMO_txtRemarks.Enabled = true;
                        btnSubmit.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ4_dcmoStatus.Value))
                    {
                        TR_Q4_DCMO.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ4_moStatus.Value))
                    {
                        TR_Q4_MO.Visible = true;
                    }
                }
            }
        }

        if (Session["userrole"].ToString().ToLower().Equals("highend mo"))
        {
            btnSubmit.Visible = false;
            TR_Q1_DMO.Visible = TR_Q2_DMO.Visible = TR_Q3_DMO.Visible = TR_Q4_DMO.Visible = false;
            TR_Q1_DCMO.Visible = TR_Q2_DCMO.Visible = TR_Q3_DCMO.Visible = TR_Q4_DCMO.Visible = false;
            TR_Q1_MO.Visible = TR_Q2_MO.Visible = TR_Q3_MO.Visible = TR_Q4_MO.Visible = false;

            if (quater.Equals("FOLLOWUP1"))
            {                
                if (!String.IsNullOrEmpty(hidQ1_dcmoStatus.Value))
                {
                    TR_Q1_DMO.Visible = true;
                    TR_Q1_DCMO.Visible = true;
                    disableFileds("FOLLOWUP1", false);

                    if (String.IsNullOrEmpty(hidQ1_moStatus.Value) && hidQ1_dcmoStatus.Value.ToLower().Equals("yes"))
                    {
                        TR_Q1_MO.Visible = true;
                        Q1_MO_ddlStatus.Enabled = true;
                        Q1_MO_txtRemarks.Enabled = true;
                        Q1_MO_txtApprovedAmount.Enabled = false;
                        Q1_MO_txtPaymentReleasedDate.Disabled = false;
                        btnSubmit.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ2_moStatus.Value))
                    {
                        TR_Q1_MO.Visible = true;
                    }
                }
            }

            if (quater.Equals("FOLLOWUP2"))
            {

                TR_Q1_DMO.Visible = !String.IsNullOrEmpty(hidQ1_dmoStatus.Value) ? true : false;

                TR_Q1_DCMO.Visible = !String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) ? true : false;

                TR_Q1_MO.Visible = !String.IsNullOrEmpty(hidQ1_moStatus.Value) ? true : false;

                if (!String.IsNullOrEmpty(hidQ2_dcmoStatus.Value))
                {
                    TR_Q2_DMO.Visible = true;
                    TR_Q2_DCMO.Visible = true;
                    disableFileds("FOLLOWUP1", false);
                    disableFileds("FOLLOWUP2", false);

                    if (String.IsNullOrEmpty(hidQ2_moStatus.Value) && hidQ2_dcmoStatus.Value.ToLower().Equals("yes"))
                    {
                        TR_Q2_MO.Visible = true;
                        Q2_MO_ddlStatus.Enabled = true;
                        Q2_MO_txtRemarks.Enabled = true;
                        Q2_MO_txtApprovedAmount.Enabled = false;
                        Q2_MO_txtPaymentReleasedDate.Disabled = false;
                        btnSubmit.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ2_moStatus.Value))
                    {
                        TR_Q2_MO.Visible = true;
                    }
                }
            }

            if (quater.Equals("FOLLOWUP3"))
            {

                TR_Q1_DMO.Visible = !String.IsNullOrEmpty(hidQ1_dmoStatus.Value) ? true : false;
                TR_Q2_DMO.Visible = !String.IsNullOrEmpty(hidQ2_dmoStatus.Value) ? true : false;

                TR_Q1_DCMO.Visible = !String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) ? true : false;
                TR_Q2_DCMO.Visible = !String.IsNullOrEmpty(hidQ2_dcmoStatus.Value) ? true : false;

                TR_Q1_MO.Visible = !String.IsNullOrEmpty(hidQ1_moStatus.Value) ? true : false;
                TR_Q2_MO.Visible = !String.IsNullOrEmpty(hidQ2_moStatus.Value) ? true : false;

                if (!String.IsNullOrEmpty(hidQ3_dcmoStatus.Value))
                {
                    TR_Q3_DMO.Visible = true;
                    TR_Q3_DCMO.Visible = true;
                    disableFileds("FOLLOWUP1", false);
                    disableFileds("FOLLOWUP2", false);
                    disableFileds("FOLLOWUP3", false);

                    if (String.IsNullOrEmpty(hidQ3_moStatus.Value) && hidQ3_dcmoStatus.Value.ToLower().Equals("yes"))
                    {
                        TR_Q3_MO.Visible = true;
                        Q3_MO_ddlStatus.Enabled = true;
                        Q3_MO_txtRemarks.Enabled = true;
                        Q3_MO_txtApprovedAmount.Enabled = false;
                        Q3_MO_txtPaymentReleasedDate.Disabled = false;
                        btnSubmit.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ3_moStatus.Value))
                    {
                        TR_Q3_MO.Visible = true;
                    }
                }
            }

            if (quater.Equals("FOLLOWUP4"))
            {
                TR_Q1_DMO.Visible = !String.IsNullOrEmpty(hidQ1_dmoStatus.Value) ? true : false;
                TR_Q2_DMO.Visible = !String.IsNullOrEmpty(hidQ2_dmoStatus.Value) ? true : false;
                TR_Q3_DMO.Visible = !String.IsNullOrEmpty(hidQ3_dmoStatus.Value) ? true : false;

                TR_Q1_DCMO.Visible = !String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) ? true : false;
                TR_Q2_DCMO.Visible = !String.IsNullOrEmpty(hidQ2_dcmoStatus.Value) ? true : false;
                TR_Q3_DCMO.Visible = !String.IsNullOrEmpty(hidQ3_dcmoStatus.Value) ? true : false;

                TR_Q1_MO.Visible = !String.IsNullOrEmpty(hidQ1_moStatus.Value) ? true : false;
                TR_Q2_MO.Visible = !String.IsNullOrEmpty(hidQ2_moStatus.Value) ? true : false;
                TR_Q3_MO.Visible = !String.IsNullOrEmpty(hidQ3_moStatus.Value) ? true : false;

                if (!String.IsNullOrEmpty(hidQ4_dcmoStatus.Value))
                {
                    TR_Q4_DMO.Visible = true;
                    TR_Q4_DCMO.Visible = true;
                    disableFileds("FOLLOWUP1", false);
                    disableFileds("FOLLOWUP2", false);
                    disableFileds("FOLLOWUP3", false);
                    disableFileds("FOLLOWUP4", false);

                    if (String.IsNullOrEmpty(hidQ4_moStatus.Value) && hidQ4_dcmoStatus.Value.ToLower().Equals("yes"))
                    {
                        TR_Q4_MO.Visible = true;
                        Q4_MO_ddlStatus.Enabled = true;
                        Q4_MO_txtRemarks.Enabled = true;
                        Q4_MO_txtApprovedAmount.Enabled = false;
                        Q4_MO_txtPaymentReleasedDate.Disabled = false;
                        btnSubmit.Visible = true;
                    }

                    if (!String.IsNullOrEmpty(hidQ4_moStatus.Value))
                    {
                        TR_Q4_MO.Visible = true;
                    }
                }
            }
        }

        if (Session["userrole"].ToString().ToLower().Equals("highend dmo"))
        {
            if (!quater.Equals(ViewState["CURRENT_QUARTER"].ToString()) && !((String.IsNullOrEmpty(hidQ1_dmoStatus.Value) && String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ1_moStatus.Value)) || (!String.IsNullOrEmpty(hidQ1_dmoStatus.Value) && (hidQ1_dcmoStatus.Value.ToLower().Equals("yes")) && hidQ1_moStatus.Value.ToLower().Equals("approved"))))
            {
                lblMessage.Text = "Previous followup not yet over";
                btnSubmit.Visible = false;
                TR_Q2_DMO.Visible = false;
                TR_Q2_DCMO.Visible = false;
                TR_Q2_MO.Visible = false;
            }
            else if (!quater.Equals(ViewState["CURRENT_QUARTER"].ToString()) && !((String.IsNullOrEmpty(hidQ2_dmoStatus.Value) && String.IsNullOrEmpty(hidQ2_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ2_moStatus.Value)) || (!String.IsNullOrEmpty(hidQ2_dmoStatus.Value) && (hidQ2_dcmoStatus.Value.ToLower().Equals("yes")) && hidQ2_moStatus.Value.ToLower().Equals("approved"))))
            {
                lblMessage.Text = "Previous followup not yet over";
                btnSubmit.Visible = false;
                TR_Q3_DMO.Visible = false;
                TR_Q3_DCMO.Visible = false;
                TR_Q3_MO.Visible = false;
            }
            else if (!quater.Equals(ViewState["CURRENT_QUARTER"].ToString()) && !((String.IsNullOrEmpty(hidQ3_dmoStatus.Value) && String.IsNullOrEmpty(hidQ3_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ3_moStatus.Value)) || (!String.IsNullOrEmpty(hidQ3_dmoStatus.Value) && (hidQ3_dcmoStatus.Value.ToLower().Equals("yes")) && hidQ3_moStatus.Value.ToLower().Equals("approved"))))
            {
                lblMessage.Text = "Previous followup not yet over";
                btnSubmit.Visible = false;
                TR_Q4_DMO.Visible = false;
                TR_Q4_DCMO.Visible = false;
                TR_Q4_MO.Visible = false;
            }

            TR_Q1_DCMO.Visible = !String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) ? true : false;
            TR_Q2_DCMO.Visible = !String.IsNullOrEmpty(hidQ2_dcmoStatus.Value) ? true : false;
            TR_Q3_DCMO.Visible = !String.IsNullOrEmpty(hidQ3_dcmoStatus.Value) ? true : false;
            TR_Q4_DCMO.Visible = !String.IsNullOrEmpty(hidQ4_dcmoStatus.Value) ? true : false;

            TR_Q1_MO.Visible = !String.IsNullOrEmpty(hidQ1_moStatus.Value) ? true : false;
            TR_Q2_MO.Visible = !String.IsNullOrEmpty(hidQ2_moStatus.Value) ? true : false;
            TR_Q3_MO.Visible = !String.IsNullOrEmpty(hidQ3_moStatus.Value) ? true : false;
            TR_Q4_MO.Visible = !String.IsNullOrEmpty(hidQ4_moStatus.Value) ? true : false;
        }


        //lblMessage.Text = ViewState["CURRENT_QUARTER"].ToString()  + "-" + hidQ1_dmoStatus.Value + "-" + hidQ1_dcmoStatus.Value + "-" + hidQ1_moStatus.Value;
    }
    
    private void disableFileds(string currerntStatus, bool flag)
    {
        if (currerntStatus.Equals("FOLLOWUP4"))
        {
            Q4_txtVisitDate.Disabled = !flag;
            Q4_ddlhour.Enabled = flag;
            Q4_TxtMin.Enabled = flag;
            Q4_ddlampm.Enabled = flag;
            Q4_txtRequestedAmount.Enabled = false;
            Q4_ddlDischargetype.Enabled = flag;
            Q4_txtRemarks.Enabled = flag;
            Q4_fupUploadFiles1.Enabled = flag;
            Q4_fupUploadFiles2.Enabled = flag;
            Q4_fupUploadFiles3.Enabled = flag;
            Q4_fupUploadFiles4.Enabled = flag;
            Q4_fupUploadFiles5.Enabled = flag;
            Q4_txtUploadFilesRemarks1.Enabled = flag;
            Q4_txtUploadFilesRemarks2.Enabled = flag;
            Q4_txtUploadFilesRemarks3.Enabled = flag;
            Q4_txtUploadFilesRemarks4.Enabled = flag;
            Q4_txtUploadFilesRemarks5.Enabled = flag;
            Q4_FileVideo1.Enabled = flag;
            Q4_FileVideo2.Enabled = flag;
            Q4_txtVideoRemarks1.Disabled = !flag;
            Q4_txtVideoRemarks2.Disabled = !flag;
            disableGrid(GVFollowup4, flag);

            Q4_DCMO_ddlStatus.Enabled = flag;
            Q4_DCMO_txtRemarks.Enabled = flag;

            Q4_MO_ddlStatus.Enabled = flag;
            Q4_MO_txtRemarks.Enabled = flag;
            Q4_MO_txtApprovedAmount.Enabled = flag;
            Q4_MO_txtPaymentReleasedDate.Disabled = !flag;
        }
        else if (currerntStatus.Equals("FOLLOWUP3"))
        {
            Q3_txtVisitDate.Disabled = !flag;
            Q3_ddlhour.Enabled = flag;
            Q3_TxtMin.Enabled = flag;
            Q3_ddlampm.Enabled = flag;
            Q3_txtRequestedAmount.Enabled = false;
            Q3_ddlDischargetype.Enabled = flag;
            Q3_txtRemarks.Enabled = flag;
            Q3_fupUploadFiles1.Enabled = flag;
            Q3_fupUploadFiles2.Enabled = flag;
            Q3_fupUploadFiles3.Enabled = flag;
            Q3_fupUploadFiles4.Enabled = flag;
            Q3_fupUploadFiles5.Enabled = flag;
            Q3_txtUploadFilesRemarks1.Enabled = flag;
            Q3_txtUploadFilesRemarks2.Enabled = flag;
            Q3_txtUploadFilesRemarks3.Enabled = flag;
            Q3_txtUploadFilesRemarks4.Enabled = flag;
            Q3_txtUploadFilesRemarks5.Enabled = flag;
            Q3_FileVideo1.Enabled = flag;
            Q3_FileVideo2.Enabled = flag;
            Q3_txtVideoRemarks1.Disabled = !flag;
            Q3_txtVideoRemarks2.Disabled = !flag;
            disableGrid(GVFollowup3, flag);

            Q3_DCMO_ddlStatus.Enabled = flag;
            Q3_DCMO_txtRemarks.Enabled = flag;

            Q3_MO_ddlStatus.Enabled = flag;
            Q3_MO_txtRemarks.Enabled = flag;
            Q3_MO_txtApprovedAmount.Enabled = flag;
            Q3_MO_txtPaymentReleasedDate.Disabled = !flag;
        }
        else if (currerntStatus.Equals("FOLLOWUP2"))
        {
            Q2_txtVisitDate.Disabled = !flag;
            Q2_ddlhour.Enabled = flag;
            Q2_TxtMin.Enabled = flag;
            Q2_ddlampm.Enabled = flag;
            Q2_txtRequestedAmount.Enabled = false;
            Q2_ddlDischargetype.Enabled = flag;
            Q2_txtRemarks.Enabled = flag;
            Q2_fupUploadFiles1.Enabled = flag;
            Q2_fupUploadFiles2.Enabled = flag;
            Q2_fupUploadFiles3.Enabled = flag;
            Q2_fupUploadFiles4.Enabled = flag;
            Q2_fupUploadFiles5.Enabled = flag;
            Q2_txtUploadFilesRemarks1.Enabled = flag;
            Q2_txtUploadFilesRemarks2.Enabled = flag;
            Q2_txtUploadFilesRemarks3.Enabled = flag;
            Q2_txtUploadFilesRemarks4.Enabled = flag;
            Q2_txtUploadFilesRemarks5.Enabled = flag;
            Q2_FileVideo1.Enabled = flag;
            Q2_FileVideo2.Enabled = flag;
            Q2_txtVideoRemarks1.Disabled = !flag;
            Q2_txtVideoRemarks2.Disabled = !flag;
            disableGrid(GVFollowup2, flag);

            Q2_DCMO_ddlStatus.Enabled = flag;
            Q2_DCMO_txtRemarks.Enabled = flag;

            Q2_MO_ddlStatus.Enabled = flag;
            Q2_MO_txtRemarks.Enabled = flag;
            Q2_MO_txtApprovedAmount.Enabled = flag;
            Q2_MO_txtPaymentReleasedDate.Disabled = !flag;
        }
        else if (currerntStatus.Equals("FOLLOWUP1"))
        {
            Q1_txtVisitDate.Disabled = !flag;
            Q1_ddlhour.Enabled = flag;
            Q1_TxtMin.Enabled = flag;
            Q1_ddlampm.Enabled = flag;
            Q1_txtRequestedAmount.Enabled = false;
            Q1_ddlDischargetype.Enabled = flag;
            Q1_txtRemarks.Enabled = flag;
            Q1_fupUploadFiles1.Enabled = flag;
            Q1_fupUploadFiles2.Enabled = flag;
            Q1_fupUploadFiles3.Enabled = flag;
            Q1_fupUploadFiles4.Enabled = flag;
            Q1_fupUploadFiles5.Enabled = flag;
            Q1_txtUploadFilesRemarks1.Enabled = flag;
            Q1_txtUploadFilesRemarks2.Enabled = flag;
            Q1_txtUploadFilesRemarks3.Enabled = flag;
            Q1_txtUploadFilesRemarks4.Enabled = flag;
            Q1_txtUploadFilesRemarks5.Enabled = flag;
            Q1_FileVideo1.Enabled = flag;
            Q1_FileVideo2.Enabled = flag;
            Q1_txtVideoRemarks1.Disabled = !flag;
            Q1_txtVideoRemarks2.Disabled = !flag;
            disableGrid(GVFollowup1, flag);

            Q1_DCMO_ddlStatus.Enabled = flag;
            Q1_DCMO_txtRemarks.Enabled = flag;

            Q1_MO_ddlStatus.Enabled = flag;
            Q1_MO_txtRemarks.Enabled = flag;
            Q1_MO_txtApprovedAmount.Enabled = false;
            Q1_MO_txtPaymentReleasedDate.Disabled = !flag;
        }

    }

    private void DisableControls(string currerntStatus, string dmoStatus, string pmStatus, string moStatus)
    {
        //btnDraftSave.Visible = false;      

        if (string.IsNullOrEmpty(currerntStatus))
        {
            TR_Q2_DMO.Visible = TR_Q3_DMO.Visible = TR_Q4_DMO.Visible = false;
            TR_Q1_Uiic_PM.Visible = TR_Q2_Uiic_PM.Visible = TR_Q3_Uiic_PM.Visible = TR_Q4_Uiic_PM.Visible = false;
            TR_Q1_DCMO.Visible = TR_Q2_DCMO.Visible = TR_Q3_DCMO.Visible = TR_Q4_DCMO.Visible = false;
            TR_Q1_MO.Visible = TR_Q2_MO.Visible = TR_Q3_MO.Visible = TR_Q4_MO.Visible = false;
        }
     

        #region "QUARTER1"       
        if (currerntStatus.Equals("FOLLOWUP1"))
        {
            TR_Q2_DMO.Visible = TR_Q3_DMO.Visible = TR_Q4_DMO.Visible = false;
            TR_Q2_DCMO.Visible = TR_Q3_DCMO.Visible = TR_Q4_DCMO.Visible = false;
            TR_Q2_Uiic_PM.Visible = TR_Q3_Uiic_PM.Visible = TR_Q4_Uiic_PM.Visible = false;
            TR_Q2_MO.Visible = TR_Q3_MO.Visible = TR_Q4_MO.Visible = false;

            btnSubmit.Visible = false;
            Q1_txtVisitDate.Disabled = true;
            Q1_ddlhour.Enabled = false;
            Q1_TxtMin.Enabled = false;
            Q1_ddlampm.Enabled = false;
            Q1_txtRequestedAmount.Enabled = false;
            Q1_ddlDischargetype.Enabled = false;

            if (Session["userrole"].ToString().ToLower().Equals("highend dmo"))
            {
                TR_Q1_DCMO.Visible = Q1_DCMO_txtRemarks.Text.Trim().Length > 0 ? true : false;
                TR_Q1_MO.Visible = Q1_MO_txtRemarks.Text.Trim().Length > 0 ? true : false;

                Q1_Uiic_PM_ddlStatus.Enabled = false;
                Q1_Uiic_PM_txtRemarks.Enabled = false;

                Q1_DCMO_ddlStatus.Enabled = false;
                Q1_DCMO_txtRemarks.Enabled = false;

                Q1_MO_ddlStatus.Enabled = false;
                Q1_MO_txtRemarks.Enabled = false;
                Q1_MO_txtApprovedAmount.Enabled = false;
                Q1_MO_txtPaymentReleasedDate.Disabled = true;

                if (String.IsNullOrEmpty(dmoStatus) || pmStatus.ToLower().Equals("no"))
                {
                    btnSubmit.Visible = true;

                    Q1_txtRemarks.Enabled = true;
                    Q1_fupUploadFiles1.Enabled = true;
                    Q1_fupUploadFiles2.Enabled = true;
                    Q1_fupUploadFiles3.Enabled = true;
                    Q1_fupUploadFiles4.Enabled = true;
                    Q1_fupUploadFiles5.Enabled = true;
                    Q1_txtUploadFilesRemarks1.Enabled = true;
                    Q1_txtUploadFilesRemarks2.Enabled = true;
                    Q1_txtUploadFilesRemarks3.Enabled = true;
                    Q1_txtUploadFilesRemarks4.Enabled = true;
                    Q1_txtUploadFilesRemarks5.Enabled = true;
                    Q1_FileVideo1.Enabled = true;
                    Q1_FileVideo2.Enabled = true;
                    Q1_txtVideoRemarks1.Disabled = false;
                    Q1_txtVideoRemarks2.Disabled = false;
                    disableGrid(GVFollowup1, true);

                }
                else
                {
                    btnSubmit.Visible = false;

                    Q1_txtRemarks.Enabled = false;
                    Q1_fupUploadFiles1.Enabled = false;
                    Q1_fupUploadFiles2.Enabled = false;
                    Q1_fupUploadFiles3.Enabled = false;
                    Q1_fupUploadFiles4.Enabled = false;
                    Q1_fupUploadFiles5.Enabled = false;
                    Q1_txtUploadFilesRemarks1.Enabled = false;
                    Q1_txtUploadFilesRemarks2.Enabled = false;
                    Q1_txtUploadFilesRemarks3.Enabled = false;
                    Q1_txtUploadFilesRemarks4.Enabled = false;
                    Q1_txtUploadFilesRemarks5.Enabled = false;
                    Q1_FileVideo1.Enabled = false;
                    Q1_FileVideo2.Enabled = false;
                    Q1_txtVideoRemarks1.Disabled = true;
                    Q1_txtVideoRemarks2.Disabled = true;
                    disableGrid(GVFollowup1, false);

                    if (!String.IsNullOrEmpty(moStatus) && moStatus.ToLower().Equals("approved"))
                    {
                        TR_Q2_DMO.Visible = true;
                        btnSubmit.Visible = true;
                    }
                }

                if(Q1_ddlDischargetype.SelectedIndex > 0 &&  Q1_ddlDischargetype.SelectedItem.Text.ToLower() == "death")
                {
                    TR_Q2_DMO.Visible = false;
                    btnSubmit.Visible = false;
                }
            }

            if (Session["userrole"].ToString().ToLower().Equals("highend dcmo"))
            {
                TR_Q1_DCMO.Visible = Q1_DCMO_txtRemarks.Text.Trim().Length > 0 ? true : false;
                TR_Q1_MO.Visible = Q1_MO_txtRemarks.Text.Trim().Length > 0 ? true : false;

                Q1_txtRemarks.Enabled = false;
                Q1_fupUploadFiles1.Enabled = false;
                Q1_fupUploadFiles2.Enabled = false;
                Q1_fupUploadFiles3.Enabled = false;
                Q1_fupUploadFiles4.Enabled = false;
                Q1_fupUploadFiles5.Enabled = false;
                Q1_txtUploadFilesRemarks1.Enabled = false;
                Q1_txtUploadFilesRemarks2.Enabled = false;
                Q1_txtUploadFilesRemarks3.Enabled = false;
                Q1_txtUploadFilesRemarks4.Enabled = false;
                Q1_txtUploadFilesRemarks5.Enabled = false;
                Q1_FileVideo1.Enabled = false;
                Q1_FileVideo2.Enabled = false;
                Q1_txtVideoRemarks1.Disabled = true;
                Q1_txtVideoRemarks2.Disabled = true;
                Q1_MO_ddlStatus.Enabled = false;
                Q1_MO_txtRemarks.Enabled = false;
                Q1_MO_txtApprovedAmount.Enabled = false;
                Q1_MO_txtPaymentReleasedDate.Disabled = true;

                if (String.IsNullOrEmpty(pmStatus))
                {
                    btnSubmit.Visible = true;
                    TR_Q1_DCMO.Visible = true;
                    Q1_DCMO_ddlStatus.Enabled = true;
                    Q1_DCMO_txtRemarks.Enabled = true;
                }
                else
                {
                    btnSubmit.Visible = false;
                    Q1_DCMO_ddlStatus.Enabled = false;
                    Q1_DCMO_txtRemarks.Enabled = false;
                }
            }

            if (Session["userrole"].ToString().ToLower().Equals("highend mo"))
            {
                TR_Q1_DCMO.Visible = Q1_DCMO_txtRemarks.Text.Trim().Length > 0 ? true : false;
                TR_Q1_MO.Visible = Q1_MO_txtRemarks.Text.Trim().Length > 0 ? true : false;

                Q1_txtRemarks.Enabled = false;
                Q1_fupUploadFiles1.Enabled = false;
                Q1_fupUploadFiles2.Enabled = false;
                Q1_fupUploadFiles3.Enabled = false;
                Q1_fupUploadFiles4.Enabled = false;
                Q1_fupUploadFiles5.Enabled = false;
                Q1_txtUploadFilesRemarks1.Enabled = false;
                Q1_txtUploadFilesRemarks2.Enabled = false;
                Q1_txtUploadFilesRemarks3.Enabled = false;
                Q1_txtUploadFilesRemarks4.Enabled = false;
                Q1_txtUploadFilesRemarks5.Enabled = false;
                Q1_FileVideo1.Enabled = false;
                Q1_FileVideo2.Enabled = false;
                Q1_txtVideoRemarks1.Disabled = true;
                Q1_txtVideoRemarks2.Disabled = true;
                Q1_DCMO_ddlStatus.Enabled = false;
                Q1_DCMO_txtRemarks.Enabled = false;

                if (String.IsNullOrEmpty(moStatus) && pmStatus.ToLower().Equals("document inorder"))
                {
                    TR_Q1_MO.Visible = true;
                    btnSubmit.Visible = true;

                    Q1_MO_ddlStatus.Enabled = true;
                    Q1_MO_txtRemarks.Enabled = true;
                    Q1_MO_txtApprovedAmount.Enabled = false;
                    Q1_MO_txtPaymentReleasedDate.Disabled = false;
                }
                else
                {
                    btnSubmit.Visible = false;

                    Q1_MO_ddlStatus.Enabled = false;
                    Q1_MO_txtRemarks.Enabled = false;
                    Q1_MO_txtApprovedAmount.Enabled = false;
                    Q1_MO_txtPaymentReleasedDate.Disabled = true;
                }
            }
        }
        #endregion

        #region "QUARTER2"
        if (currerntStatus.Equals("FOLLOWUP2"))
        {
            TR_Q3_DMO.Visible = TR_Q4_DMO.Visible = false;
            TR_Q3_DCMO.Visible = TR_Q4_DCMO.Visible = false;
            TR_Q3_MO.Visible = TR_Q4_MO.Visible = false;

            Q1_txtVisitDate.Disabled = true;
            Q1_ddlhour.Enabled = false;
            Q1_TxtMin.Enabled = false;
            Q1_ddlampm.Enabled = false;
            Q1_txtRequestedAmount.Enabled = false;
            Q1_ddlDischargetype.Enabled = false;

            Q1_txtRemarks.Enabled = false;
            Q1_fupUploadFiles1.Enabled = false;
            Q1_fupUploadFiles2.Enabled = false;
            Q1_fupUploadFiles3.Enabled = false;
            Q1_fupUploadFiles4.Enabled = false;
            Q1_fupUploadFiles5.Enabled = false;
            Q1_txtUploadFilesRemarks1.Enabled = false;
            Q1_txtUploadFilesRemarks2.Enabled = false;
            Q1_txtUploadFilesRemarks3.Enabled = false;
            Q1_txtUploadFilesRemarks4.Enabled = false;
            Q1_txtUploadFilesRemarks5.Enabled = false;
            Q1_FileVideo1.Enabled = false;
            Q1_FileVideo2.Enabled = false;
            Q1_txtVideoRemarks1.Disabled = true;
            Q1_txtVideoRemarks2.Disabled = true;
            disableGrid(GVFollowup1, false);
            Q1_DCMO_ddlStatus.Enabled = false;
            Q1_DCMO_txtRemarks.Enabled = false;

            Q1_MO_ddlStatus.Enabled = false;
            Q1_MO_txtRemarks.Enabled = false;
            Q1_MO_txtApprovedAmount.Enabled = false;
            Q1_MO_txtPaymentReleasedDate.Disabled = true;


            btnSubmit.Visible = false;
            Q2_txtVisitDate.Disabled = true;
            Q2_ddlhour.Enabled = false;
            Q2_TxtMin.Enabled = false;
            Q2_ddlampm.Enabled = false;
            Q2_txtRequestedAmount.Enabled = false;
            Q2_ddlDischargetype.Enabled = false;

            TR_Q2_DCMO.Visible = Q2_DCMO_txtRemarks.Text.Trim().Length > 0 ? true : false;
            TR_Q2_MO.Visible = Q2_MO_txtRemarks.Text.Trim().Length > 0 ? true : false;

            if (Session["userrole"].ToString().ToLower().Equals("highend dmo"))
            {               

                Q2_DCMO_ddlStatus.Enabled = false;
                Q2_DCMO_txtRemarks.Enabled = false;

                Q2_MO_ddlStatus.Enabled = false;
                Q2_MO_txtRemarks.Enabled = false;
                Q2_MO_txtApprovedAmount.Enabled = false;
                Q2_MO_txtPaymentReleasedDate.Disabled = true;

                if (String.IsNullOrEmpty(dmoStatus) || pmStatus.ToLower().Equals("document pending"))
                {
                    btnSubmit.Visible = true;

                    Q2_txtRemarks.Enabled = true;
                    Q2_fupUploadFiles1.Enabled = true;
                    Q2_fupUploadFiles2.Enabled = true;
                    Q2_fupUploadFiles3.Enabled = true;
                    Q2_fupUploadFiles4.Enabled = true;
                    Q2_fupUploadFiles5.Enabled = true;
                    Q2_txtUploadFilesRemarks1.Enabled = true;
                    Q2_txtUploadFilesRemarks2.Enabled = true;
                    Q2_txtUploadFilesRemarks3.Enabled = true;
                    Q2_txtUploadFilesRemarks4.Enabled = true;
                    Q2_txtUploadFilesRemarks5.Enabled = true;
                    Q2_FileVideo1.Enabled = true;
                    Q2_FileVideo2.Enabled = true;
                    Q2_txtVideoRemarks1.Disabled = false;
                    Q2_txtVideoRemarks2.Disabled = false;

                    disableGrid(GVFollowup2, true);
                }
                else
                {
                    btnSubmit.Visible = false;

                    Q2_txtRemarks.Enabled = false;
                    Q2_fupUploadFiles1.Enabled = false;
                    Q2_fupUploadFiles2.Enabled = false;
                    Q2_fupUploadFiles3.Enabled = false;
                    Q2_fupUploadFiles4.Enabled = false;
                    Q2_fupUploadFiles5.Enabled = false;
                    Q2_txtUploadFilesRemarks1.Enabled = false;
                    Q2_txtUploadFilesRemarks2.Enabled = false;
                    Q2_txtUploadFilesRemarks3.Enabled = false;
                    Q2_txtUploadFilesRemarks4.Enabled = false;
                    Q2_txtUploadFilesRemarks5.Enabled = false;
                    Q2_FileVideo1.Enabled = false;
                    Q2_FileVideo2.Enabled = false;
                    Q2_txtVideoRemarks1.Disabled = true;
                    Q2_txtVideoRemarks2.Disabled = true;
                    disableGrid(GVFollowup2, false);
                    if (!String.IsNullOrEmpty(moStatus) && moStatus.ToLower().Equals("approved"))
                    {
                        TR_Q3_DMO.Visible = true;
                        btnSubmit.Visible = true;
                    }
                }

                if (Q2_ddlDischargetype.SelectedIndex > 0 && Q2_ddlDischargetype.SelectedItem.Text.ToLower() == "death")
                {
                    TR_Q3_DMO.Visible = false;
                    btnSubmit.Visible = false;
                }
            }

            if (Session["userrole"].ToString().ToLower().Equals("highend dcmo"))
            {
              
                Q2_txtRemarks.Enabled = false;
                Q2_fupUploadFiles1.Enabled = false;
                Q2_fupUploadFiles2.Enabled = false;
                Q2_fupUploadFiles3.Enabled = false;
                Q2_fupUploadFiles4.Enabled = false;
                Q2_fupUploadFiles5.Enabled = false;
                Q2_txtUploadFilesRemarks1.Enabled = false;
                Q2_txtUploadFilesRemarks2.Enabled = false;
                Q2_txtUploadFilesRemarks3.Enabled = false;
                Q2_txtUploadFilesRemarks4.Enabled = false;
                Q2_txtUploadFilesRemarks5.Enabled = false;
                Q2_FileVideo1.Enabled = false;
                Q2_FileVideo2.Enabled = false;
                Q2_txtVideoRemarks1.Disabled = true;
                Q2_txtVideoRemarks2.Disabled = true;
                Q2_MO_ddlStatus.Enabled = false;
                Q2_MO_txtRemarks.Enabled = false;
                Q2_MO_txtApprovedAmount.Enabled = false;
                Q2_MO_txtPaymentReleasedDate.Disabled = true;

                if (String.IsNullOrEmpty(pmStatus))
                {
                    btnSubmit.Visible = true;
                    TR_Q2_DCMO.Visible = true;
                    Q2_DCMO_ddlStatus.Enabled = true;
                    Q2_DCMO_txtRemarks.Enabled = true;
                }
                else
                {
                    btnSubmit.Visible = false;
                    Q2_DCMO_ddlStatus.Enabled = false;
                    Q2_DCMO_txtRemarks.Enabled = false;
                }
            }

            if (Session["userrole"].ToString().ToLower().Equals("highend mo"))
            {
               
                Q2_txtRemarks.Enabled = false;
                Q2_fupUploadFiles1.Enabled = false;
                Q2_fupUploadFiles2.Enabled = false;
                Q2_fupUploadFiles3.Enabled = false;
                Q2_fupUploadFiles4.Enabled = false;
                Q2_fupUploadFiles5.Enabled = false;
                Q2_txtUploadFilesRemarks1.Enabled = false;
                Q2_txtUploadFilesRemarks2.Enabled = false;
                Q2_txtUploadFilesRemarks3.Enabled = false;
                Q2_txtUploadFilesRemarks4.Enabled = false;
                Q2_txtUploadFilesRemarks5.Enabled = false;
                Q2_FileVideo1.Enabled = false;
                Q2_FileVideo2.Enabled = false;
                Q2_txtVideoRemarks1.Disabled = true;
                Q2_txtVideoRemarks2.Disabled = true;
                Q2_DCMO_ddlStatus.Enabled = false;
                Q2_DCMO_txtRemarks.Enabled = false;

                if (String.IsNullOrEmpty(moStatus) && pmStatus.ToLower().Equals("document inorder"))
                {
                    TR_Q2_MO.Visible = true;
                    btnSubmit.Visible = true;

                    Q2_MO_ddlStatus.Enabled = true;
                    Q2_MO_txtRemarks.Enabled = true;
                    Q2_MO_txtApprovedAmount.Enabled = true;
                    Q2_MO_txtPaymentReleasedDate.Disabled = false;
                }
                else
                {
                    btnSubmit.Visible = false;

                    Q2_MO_ddlStatus.Enabled = false;
                    Q2_MO_txtRemarks.Enabled = false;
                    Q2_MO_txtApprovedAmount.Enabled = false;
                    Q2_MO_txtPaymentReleasedDate.Disabled = true;
                }
            }
        }
        #endregion

        #region "QUARTER3"
        if (currerntStatus.Equals("FOLLOWUP3"))
        {
            TR_Q4_DMO.Visible = false;
            TR_Q4_MO.Visible = false;

            Q1_txtVisitDate.Disabled = true;
            Q1_ddlhour.Enabled = false;
            Q1_TxtMin.Enabled = false;
            Q1_ddlampm.Enabled = false;
            Q1_txtRequestedAmount.Enabled = false;
            Q1_ddlDischargetype.Enabled = false;

            Q1_txtRemarks.Enabled = false;
            Q1_fupUploadFiles1.Enabled = false;
            Q1_fupUploadFiles2.Enabled = false;
            Q1_fupUploadFiles3.Enabled = false;
            Q1_fupUploadFiles4.Enabled = false;
            Q1_fupUploadFiles5.Enabled = false;
            Q1_txtUploadFilesRemarks1.Enabled = false;
            Q1_txtUploadFilesRemarks2.Enabled = false;
            Q1_txtUploadFilesRemarks3.Enabled = false;
            Q1_txtUploadFilesRemarks4.Enabled = false;
            Q1_txtUploadFilesRemarks5.Enabled = false;
            Q1_FileVideo1.Enabled = false;
            Q1_FileVideo2.Enabled = false;
            Q1_txtVideoRemarks1.Disabled = true;
            Q1_txtVideoRemarks2.Disabled = true;
            disableGrid(GVFollowup1, false);
            Q1_DCMO_ddlStatus.Enabled = false;
            Q1_DCMO_txtRemarks.Enabled = false;

            Q1_MO_ddlStatus.Enabled = false;
            Q1_MO_txtRemarks.Enabled = false;
            Q1_MO_txtApprovedAmount.Enabled = false;
            Q1_MO_txtPaymentReleasedDate.Disabled = true;

            //q2
            Q2_txtVisitDate.Disabled = true;
            Q2_ddlhour.Enabled = false;
            Q2_TxtMin.Enabled = false;
            Q2_ddlampm.Enabled = false;
            Q2_txtRequestedAmount.Enabled = false;
            Q2_ddlDischargetype.Enabled = false;

            Q2_txtRemarks.Enabled = false;
            Q2_fupUploadFiles1.Enabled = false;
            Q2_fupUploadFiles2.Enabled = false;
            Q2_fupUploadFiles3.Enabled = false;
            Q2_fupUploadFiles4.Enabled = false;
            Q2_fupUploadFiles5.Enabled = false;
            Q2_txtUploadFilesRemarks1.Enabled = false;
            Q2_txtUploadFilesRemarks2.Enabled = false;
            Q2_txtUploadFilesRemarks3.Enabled = false;
            Q2_txtUploadFilesRemarks4.Enabled = false;
            Q2_txtUploadFilesRemarks5.Enabled = false;
            Q2_FileVideo1.Enabled = false;
            Q2_FileVideo2.Enabled = false;
            Q2_txtVideoRemarks1.Disabled = true;
            Q2_txtVideoRemarks2.Disabled = true;
            disableGrid(GVFollowup2, false);
            Q2_DCMO_ddlStatus.Enabled = false;
            Q2_DCMO_txtRemarks.Enabled = false;

            Q2_MO_ddlStatus.Enabled = false;
            Q2_MO_txtRemarks.Enabled = false;
            Q2_MO_txtApprovedAmount.Enabled = false;
            Q2_MO_txtPaymentReleasedDate.Disabled = true;

            //q3
            btnSubmit.Visible = false;
            Q3_txtVisitDate.Disabled = true;
            Q3_ddlhour.Enabled = false;
            Q3_TxtMin.Enabled = false;
            Q3_ddlampm.Enabled = false;
            Q3_txtRequestedAmount.Enabled = false;
            Q3_ddlDischargetype.Enabled = false;

           
            TR_Q3_DCMO.Visible = Q3_DCMO_txtRemarks.Text.Trim().Length > 0 ? true : false;
            TR_Q3_MO.Visible = Q3_MO_txtRemarks.Text.Trim().Length > 0 ? true : false;

            if (Session["userrole"].ToString().ToLower().Equals("highend dmo"))
            {

                Q3_DCMO_ddlStatus.Enabled = false;
                Q3_DCMO_txtRemarks.Enabled = false;

                Q3_MO_ddlStatus.Enabled = false;
                Q3_MO_txtRemarks.Enabled = false;
                Q3_MO_txtApprovedAmount.Enabled = false;
                Q3_MO_txtPaymentReleasedDate.Disabled = true;

                if (String.IsNullOrEmpty(dmoStatus) || pmStatus.ToLower().Equals("document pending"))
                {
                    btnSubmit.Visible = true;

                    Q3_txtRemarks.Enabled = true;
                    Q3_fupUploadFiles1.Enabled = true;
                    Q3_fupUploadFiles2.Enabled = true;
                    Q3_fupUploadFiles3.Enabled = true;
                    Q3_fupUploadFiles4.Enabled = true;
                    Q3_fupUploadFiles5.Enabled = true;
                    Q3_txtUploadFilesRemarks1.Enabled = true;
                    Q3_txtUploadFilesRemarks2.Enabled = true;
                    Q3_txtUploadFilesRemarks3.Enabled = true;
                    Q3_txtUploadFilesRemarks4.Enabled = true;
                    Q3_txtUploadFilesRemarks5.Enabled = true;
                    Q3_FileVideo1.Enabled = true;
                    Q3_FileVideo2.Enabled = true;
                    Q3_txtVideoRemarks1.Disabled = false;
                    Q3_txtVideoRemarks2.Disabled = false;
                    disableGrid(GVFollowup3, true);
                }
                else
                {
                    btnSubmit.Visible = false;

                    Q3_txtRemarks.Enabled = false;
                    Q3_fupUploadFiles1.Enabled = false;
                    Q3_fupUploadFiles2.Enabled = false;
                    Q3_fupUploadFiles3.Enabled = false;
                    Q3_fupUploadFiles4.Enabled = false;
                    Q3_fupUploadFiles5.Enabled = false;
                    Q3_txtUploadFilesRemarks1.Enabled = false;
                    Q3_txtUploadFilesRemarks2.Enabled = false;
                    Q3_txtUploadFilesRemarks3.Enabled = false;
                    Q3_txtUploadFilesRemarks4.Enabled = false;
                    Q3_txtUploadFilesRemarks5.Enabled = false;
                    Q3_FileVideo1.Enabled = false;
                    Q3_FileVideo2.Enabled = false;
                    Q3_txtVideoRemarks1.Disabled = true;
                    Q3_txtVideoRemarks2.Disabled = true;
                    disableGrid(GVFollowup3, false);
                    if (!String.IsNullOrEmpty(moStatus) && moStatus.ToLower().Equals("approved"))
                    {
                        TR_Q4_DMO.Visible = true;
                        btnSubmit.Visible = true;
                    }
                }

                if (Q4_ddlDischargetype.SelectedIndex > 0 && Q4_ddlDischargetype.SelectedItem.Text.ToLower() == "death")
                {
                    TR_Q4_DMO.Visible = false;
                    btnSubmit.Visible = false;
                }
            }

            if (Session["userrole"].ToString().ToLower().Equals("highend dcmo"))
            { 

                Q3_txtRemarks.Enabled = false;
                Q3_fupUploadFiles1.Enabled = false;
                Q3_fupUploadFiles2.Enabled = false;
                Q3_fupUploadFiles3.Enabled = false;
                Q3_fupUploadFiles4.Enabled = false;
                Q3_fupUploadFiles5.Enabled = false;
                Q3_txtUploadFilesRemarks1.Enabled = false;
                Q3_txtUploadFilesRemarks2.Enabled = false;
                Q3_txtUploadFilesRemarks3.Enabled = false;
                Q3_txtUploadFilesRemarks4.Enabled = false;
                Q3_txtUploadFilesRemarks5.Enabled = false;
                Q3_FileVideo1.Enabled = false;
                Q3_FileVideo2.Enabled = false;
                Q3_txtVideoRemarks1.Disabled = true;
                Q3_txtVideoRemarks2.Disabled = true;
                Q3_MO_ddlStatus.Enabled = false;
                Q3_MO_txtRemarks.Enabled = false;
                Q3_MO_txtApprovedAmount.Enabled = false;
                Q3_MO_txtPaymentReleasedDate.Disabled = true;

                if (String.IsNullOrEmpty(pmStatus))
                {
                    btnSubmit.Visible = true;
                    TR_Q3_DCMO.Visible = true;
                    Q3_DCMO_ddlStatus.Enabled = true;
                    Q3_DCMO_txtRemarks.Enabled = true;
                }
                else
                {
                    btnSubmit.Visible = false;
                    Q3_DCMO_ddlStatus.Enabled = false;
                    Q3_DCMO_txtRemarks.Enabled = false;
                }
            }

            if (Session["userrole"].ToString().ToLower().Equals("highend mo"))
            {
                Q3_txtRemarks.Enabled = false;
                Q3_fupUploadFiles1.Enabled = false;
                Q3_fupUploadFiles2.Enabled = false;
                Q3_fupUploadFiles3.Enabled = false;
                Q3_fupUploadFiles4.Enabled = false;
                Q3_fupUploadFiles5.Enabled = false;
                Q3_txtUploadFilesRemarks1.Enabled = false;
                Q3_txtUploadFilesRemarks2.Enabled = false;
                Q3_txtUploadFilesRemarks3.Enabled = false;
                Q3_txtUploadFilesRemarks4.Enabled = false;
                Q3_txtUploadFilesRemarks5.Enabled = false;
                Q3_FileVideo1.Enabled = false;
                Q3_FileVideo2.Enabled = false;
                Q3_txtVideoRemarks1.Disabled = true;
                Q3_txtVideoRemarks2.Disabled = true;
                Q3_DCMO_ddlStatus.Enabled = false;
                Q3_DCMO_txtRemarks.Enabled = false;

                if (String.IsNullOrEmpty(moStatus) && pmStatus.ToLower().Equals("document inorder"))
                {
                    TR_Q3_MO.Visible = true;
                    btnSubmit.Visible = true;

                    Q3_MO_ddlStatus.Enabled = true;
                    Q3_MO_txtRemarks.Enabled = true;
                    Q3_MO_txtApprovedAmount.Enabled = true;
                    Q3_MO_txtPaymentReleasedDate.Disabled = false;
                }
                else
                {
                    btnSubmit.Visible = false;

                    Q3_MO_ddlStatus.Enabled = false;
                    Q3_MO_txtRemarks.Enabled = false;
                    Q3_MO_txtApprovedAmount.Enabled = false;
                    Q3_MO_txtPaymentReleasedDate.Disabled = true;
                }
            }
        }
        #endregion

        #region "QUARTER4"
        if (currerntStatus.Equals("FOLLOWUP4"))
        {
            Q1_txtVisitDate.Disabled = true;
            Q1_ddlhour.Enabled = false;
            Q1_TxtMin.Enabled = false;
            Q1_ddlampm.Enabled = false;
            Q1_txtRequestedAmount.Enabled = false;
            Q1_ddlDischargetype.Enabled = false;

            Q1_txtRemarks.Enabled = false;
            Q1_fupUploadFiles1.Enabled = false;
            Q1_fupUploadFiles2.Enabled = false;
            Q1_fupUploadFiles3.Enabled = false;
            Q1_fupUploadFiles4.Enabled = false;
            Q1_fupUploadFiles5.Enabled = false;
            Q1_txtUploadFilesRemarks1.Enabled = false;
            Q1_txtUploadFilesRemarks2.Enabled = false;
            Q1_txtUploadFilesRemarks3.Enabled = false;
            Q1_txtUploadFilesRemarks4.Enabled = false;
            Q1_txtUploadFilesRemarks5.Enabled = false;
            Q1_FileVideo1.Enabled = false;
            Q1_FileVideo2.Enabled = false;
            Q1_txtVideoRemarks1.Disabled = true;
            Q1_txtVideoRemarks2.Disabled = true;
            disableGrid(GVFollowup1, false);
            Q1_DCMO_ddlStatus.Enabled = false;
            Q1_DCMO_txtRemarks.Enabled = false;

            Q1_MO_ddlStatus.Enabled = false;
            Q1_MO_txtRemarks.Enabled = false;
            Q1_MO_txtApprovedAmount.Enabled = false;
            Q1_MO_txtPaymentReleasedDate.Disabled = true;

            //q2
            Q2_txtVisitDate.Disabled = true;
            Q2_ddlhour.Enabled = false;
            Q2_TxtMin.Enabled = false;
            Q2_ddlampm.Enabled = false;
            Q2_txtRequestedAmount.Enabled = false;
            Q2_ddlDischargetype.Enabled = false;

            Q2_txtRemarks.Enabled = false;
            Q2_fupUploadFiles1.Enabled = false;
            Q2_fupUploadFiles2.Enabled = false;
            Q2_fupUploadFiles3.Enabled = false;
            Q2_fupUploadFiles4.Enabled = false;
            Q2_fupUploadFiles5.Enabled = false;
            Q2_txtUploadFilesRemarks1.Enabled = false;
            Q2_txtUploadFilesRemarks2.Enabled = false;
            Q2_txtUploadFilesRemarks3.Enabled = false;
            Q2_txtUploadFilesRemarks4.Enabled = false;
            Q2_txtUploadFilesRemarks5.Enabled = false;
            Q2_FileVideo1.Enabled = false;
            Q2_FileVideo2.Enabled = false;
            Q2_txtVideoRemarks1.Disabled = true;
            Q2_txtVideoRemarks2.Disabled = true;
            disableGrid(GVFollowup2, false);
            Q2_DCMO_ddlStatus.Enabled = false;
            Q2_DCMO_txtRemarks.Enabled = false;

            Q2_MO_ddlStatus.Enabled = false;
            Q2_MO_txtRemarks.Enabled = false;
            Q2_MO_txtApprovedAmount.Enabled = false;
            Q2_MO_txtPaymentReleasedDate.Disabled = true;

            //q3 
            Q3_txtVisitDate.Disabled = true;
            Q3_ddlhour.Enabled = false;
            Q3_TxtMin.Enabled = false;
            Q3_ddlampm.Enabled = false;
            Q3_txtRequestedAmount.Enabled = false;
            Q3_ddlDischargetype.Enabled = false;

            Q3_txtRemarks.Enabled = false;
            Q3_fupUploadFiles1.Enabled = false;
            Q3_fupUploadFiles2.Enabled = false;
            Q3_fupUploadFiles3.Enabled = false;
            Q3_fupUploadFiles4.Enabled = false;
            Q3_fupUploadFiles5.Enabled = false;
            Q3_txtUploadFilesRemarks1.Enabled = false;
            Q3_txtUploadFilesRemarks2.Enabled = false;
            Q3_txtUploadFilesRemarks3.Enabled = false;
            Q3_txtUploadFilesRemarks4.Enabled = false;
            Q3_txtUploadFilesRemarks5.Enabled = false;
            Q3_FileVideo1.Enabled = false;
            Q3_FileVideo2.Enabled = false;
            Q3_txtVideoRemarks1.Disabled = true;
            Q3_txtVideoRemarks2.Disabled = true;
            disableGrid(GVFollowup3, false);
            Q3_DCMO_ddlStatus.Enabled = false;
            Q3_DCMO_txtRemarks.Enabled = false;

            Q3_MO_ddlStatus.Enabled = false;
            Q3_MO_txtRemarks.Enabled = false;
            Q3_MO_txtApprovedAmount.Enabled = false;
            Q3_MO_txtPaymentReleasedDate.Disabled = true;

            //q4
            btnSubmit.Visible = false;
            Q4_txtVisitDate.Disabled = true;
            Q4_ddlhour.Enabled = false;
            Q4_TxtMin.Enabled = false;
            Q4_ddlampm.Enabled = false;
            Q4_txtRequestedAmount.Enabled = false;
            Q4_ddlDischargetype.Enabled = false;
            
            if (Session["userrole"].ToString().ToLower().Equals("highend dmo"))
            {
                
                Q4_DCMO_ddlStatus.Enabled = false;
                Q4_DCMO_txtRemarks.Enabled = false;

                Q4_MO_ddlStatus.Enabled = false;
                Q4_MO_txtRemarks.Enabled = false;
                Q4_MO_txtApprovedAmount.Enabled = false;
                Q4_MO_txtPaymentReleasedDate.Disabled = true;

                if (String.IsNullOrEmpty(dmoStatus) || pmStatus.ToLower().Equals("document pending"))
                {
                    btnSubmit.Visible = true;

                    Q4_txtRemarks.Enabled = true;
                    Q4_fupUploadFiles1.Enabled = true;
                    Q4_fupUploadFiles2.Enabled = true;
                    Q4_fupUploadFiles3.Enabled = true;
                    Q4_fupUploadFiles4.Enabled = true;
                    Q4_fupUploadFiles5.Enabled = true;
                    Q4_txtUploadFilesRemarks1.Enabled = true;
                    Q4_txtUploadFilesRemarks2.Enabled = true;
                    Q4_txtUploadFilesRemarks3.Enabled = true;
                    Q4_txtUploadFilesRemarks4.Enabled = true;
                    Q4_txtUploadFilesRemarks5.Enabled = true;
                    Q4_FileVideo1.Enabled = true;
                    Q4_FileVideo2.Enabled = true;
                    Q4_txtVideoRemarks1.Disabled = false;
                    Q4_txtVideoRemarks2.Disabled = false;
                    disableGrid(GVFollowup4, true);
                }
                else
                {
                    btnSubmit.Visible = false;

                    Q4_txtRemarks.Enabled = false;
                    Q4_fupUploadFiles1.Enabled = false;
                    Q4_fupUploadFiles2.Enabled = false;
                    Q4_fupUploadFiles3.Enabled = false;
                    Q4_fupUploadFiles4.Enabled = false;
                    Q4_fupUploadFiles5.Enabled = false;
                    Q4_txtUploadFilesRemarks1.Enabled = false;
                    Q4_txtUploadFilesRemarks2.Enabled = false;
                    Q4_txtUploadFilesRemarks3.Enabled = false;
                    Q4_txtUploadFilesRemarks4.Enabled = false;
                    Q4_txtUploadFilesRemarks5.Enabled = false;
                    Q4_FileVideo1.Enabled = false;
                    Q4_FileVideo2.Enabled = false;
                    Q4_txtVideoRemarks1.Disabled = true;
                    Q4_txtVideoRemarks2.Disabled = true;
                    disableGrid(GVFollowup4, false);
                    if (!String.IsNullOrEmpty(moStatus) && moStatus.ToLower().Equals("approved"))
                    {
                        TR_Q4_DMO.Visible = true;
                        btnSubmit.Visible = true;
                    }
                }

                if (Q4_ddlDischargetype.SelectedIndex > 0 && Q4_ddlDischargetype.SelectedItem.Text.ToLower() == "death")
                {
                    TR_Q4_DMO.Visible = false;
                    btnSubmit.Visible = false;
                }
            }

            if (Session["userrole"].ToString().ToLower().Equals("highend dcmo"))
            {
             
                Q4_txtRemarks.Enabled = false;
                Q4_fupUploadFiles1.Enabled = false;
                Q4_fupUploadFiles2.Enabled = false;
                Q4_fupUploadFiles3.Enabled = false;
                Q4_fupUploadFiles4.Enabled = false;
                Q4_fupUploadFiles5.Enabled = false;
                Q4_txtUploadFilesRemarks1.Enabled = false;
                Q4_txtUploadFilesRemarks2.Enabled = false;
                Q4_txtUploadFilesRemarks3.Enabled = false;
                Q4_txtUploadFilesRemarks4.Enabled = false;
                Q4_txtUploadFilesRemarks5.Enabled = false;
                Q4_FileVideo1.Enabled = false;
                Q4_FileVideo2.Enabled = false;
                Q4_txtVideoRemarks1.Disabled = true;
                Q4_txtVideoRemarks2.Disabled = true;
                Q4_MO_ddlStatus.Enabled = false;
                Q4_MO_txtRemarks.Enabled = false;
                Q4_MO_txtApprovedAmount.Enabled = false;
                Q4_MO_txtPaymentReleasedDate.Disabled = true;

                if (String.IsNullOrEmpty(pmStatus))
                {
                    btnSubmit.Visible = true;
                    TR_Q4_DCMO.Visible = true;
                    Q4_DCMO_ddlStatus.Enabled = true;
                    Q4_DCMO_txtRemarks.Enabled = true;
                }
                else
                {
                    btnSubmit.Visible = false;
                    Q4_DCMO_ddlStatus.Enabled = false;
                    Q4_DCMO_txtRemarks.Enabled = false;
                }
            }

            if (Session["userrole"].ToString().ToLower().Equals("highend mo"))
            {
              
                Q4_txtRemarks.Enabled = false;
                Q4_fupUploadFiles1.Enabled = false;
                Q4_fupUploadFiles2.Enabled = false;
                Q4_fupUploadFiles3.Enabled = false;
                Q4_fupUploadFiles4.Enabled = false;
                Q4_fupUploadFiles5.Enabled = false;
                Q4_txtUploadFilesRemarks1.Enabled = false;
                Q4_txtUploadFilesRemarks2.Enabled = false;
                Q4_txtUploadFilesRemarks3.Enabled = false;
                Q4_txtUploadFilesRemarks4.Enabled = false;
                Q4_txtUploadFilesRemarks5.Enabled = false;
                Q4_FileVideo1.Enabled = false;
                Q4_FileVideo2.Enabled = false;
                Q4_txtVideoRemarks1.Disabled = true;
                Q4_txtVideoRemarks2.Disabled = true;
                Q4_DCMO_ddlStatus.Enabled = false;
                Q4_DCMO_txtRemarks.Enabled = false;

                if (String.IsNullOrEmpty(moStatus) && pmStatus.ToLower().Equals("document inorder"))
                {
                    TR_Q4_MO.Visible = true;
                    btnSubmit.Visible = true;

                    Q4_MO_ddlStatus.Enabled = true;
                    Q4_MO_txtRemarks.Enabled = true;
                    Q4_MO_txtApprovedAmount.Enabled = true;
                    Q4_MO_txtPaymentReleasedDate.Disabled = false;
                }
                else
                {
                    btnSubmit.Visible = false;

                    Q4_MO_ddlStatus.Enabled = false;
                    Q4_MO_txtRemarks.Enabled = false;
                    Q4_MO_txtApprovedAmount.Enabled = false;
                    Q4_MO_txtPaymentReleasedDate.Disabled = true;
                }
            }
        }
        #endregion


        //if (Session["userrole"].ToString().ToLower().Equals("highend dmo"))
        //{
        //    if (lblSurgeryDate.Text.Trim().Length > 0)
        //    {
        //        string[] strDate = lblSurgeryDate.Text.Trim().Split(' ');
        //        DateTime suDate;
        //        string fSurgeryDate = strDate[0];
        //        if (DateTime.TryParseExact(fSurgeryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out suDate))
        //        {
        //            Int32 duration = 0;
        //            Int32.TryParse(hidFollowup1Duration.Value.Trim(), out duration);
        //            DateTime modifiedDatetime = suDate.AddMonths(duration);
        //            if (!(suDate >= DateTime.Now && suDate <= modifiedDatetime))
        //            {
        //                TR_Q1_DMO.Visible = false;                        
        //            }
        //        }
        //    }
        //}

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
                }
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

    protected void LbDocumentDownload_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            string fileMsg = fBAL.downloadFileFromEntry(Response, "PREAUTH", filename);
            if (!fileMsg.Equals("downloaded"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + fileMsg + "');", true);
            }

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

    private void FillDraftDetails(string refno)
    {
        objHighEndBAL = new HighEndBAL();
        DataSet highEndDs = new DataSet();
        DataTable dt = new DataTable();
        DataTable dtHistory = new DataTable();

        try
        {
            string historyid = Request.QueryString["historyid"] != null ? QueryStringModule.DecryptParam("historyid", Request.QueryString["historyid"].ToString()) : "0";
            highEndDs = objHighEndBAL.GetHighEndFollowupDisplay(refno, historyid);

            #region "PATIENT DETAILS"
            dt = highEndDs.Tables[0];
            if (dt.Rows.Count >0)
            {
                DataRow drpatientinfo = dt.Rows[0];
                //patientinfo details
                TextBox1.Text = drpatientinfo["PR_Name"].ToString();
                TextBox2.Text = drpatientinfo["PR_TPAID"].ToString();
                TextBox3.Text = drpatientinfo["EMPLOYEENAME"].ToString();
                TextBox4.Text = drpatientinfo["pr_polno"].ToString();
                TextBox5.Text = drpatientinfo["IP_OPNO"].ToString();
                LblHospital.Text = drpatientinfo["HOSPNAME"].ToString();
                LblPayerZone.Text = drpatientinfo["TPAZONE"].ToString();
                lbladmittime.Text = drpatientinfo["ADATE"].ToString();
                Label1.Text = Convert.ToString(drpatientinfo["DISCHARGEDATE"]);
                LblDischargeType.Text = Convert.ToString(drpatientinfo["DISCHARGETYPE"]);
                lblSurgeryDate.Text = !String.IsNullOrEmpty(drpatientinfo["SURGERY_DATE"].ToString()) ?  Convert.ToString(drpatientinfo["SURGERY_DATE"]) : string.Empty;
                hidCreatedDate.Value = drpatientinfo["CLAIMPROTIME"].ToString();
                if (!String.IsNullOrEmpty(drpatientinfo["EnrolmentType"].ToString()))
                {
                    lblEnrolmentTypeDesc.Text = Convert.ToString(drpatientinfo["EnrolementTypeDescDisp"]).Trim();
                    hidEnrolmentType.Value = Convert.ToString(drpatientinfo["EnrolmentType"]).Trim();
                }
                else
                {
                    lblEnrolmentTypeDesc.Text = "None";
                    hidEnrolmentType.Value = "0";
                }
                lblAadhaarSeeding.Text = drpatientinfo["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(drpatientinfo["AadhaarSeeding"]).Trim();


                if (drpatientinfo["PKGNAME_CODE"].ToString().Length > 2)
                {
                    lblPackage1_Name.Text = drpatientinfo["PKGNAME_CODE"].ToString();
                    lblPackage1_Rate.Text = drpatientinfo["PACKAGE_RATE1"].ToString();
                    lblPackage1_Cycle.Text = drpatientinfo["PACKAGE_CYCLE1"].ToString();
                    hidFollowup1Duration.Value = drpatientinfo["DURATION_MONTHS_FOLLOWUP1"].ToString();
                    hidFollowup2Duration.Value = drpatientinfo["DURATION_MONTHS_FOLLOWUP2"].ToString();
                    hidFollowup3Duration.Value = drpatientinfo["DURATION_MONTHS_FOLLOWUP3"].ToString();
                    hidFollowup4Duration.Value = drpatientinfo["DURATION_MONTHS_FOLLOWUP4"].ToString();

                    Q1_txtRequestedAmount.Text = drpatientinfo["REQUEST_AMOUNT_FOLLOWUP1"].ToString();
                    Q2_txtRequestedAmount.Text = drpatientinfo["REQUEST_AMOUNT_FOLLOWUP2"].ToString();
                    Q3_txtRequestedAmount.Text = drpatientinfo["REQUEST_AMOUNT_FOLLOWUP3"].ToString();
                    Q4_txtRequestedAmount.Text = drpatientinfo["REQUEST_AMOUNT_FOLLOWUP4"].ToString();
                    hidCommitteePackageRate.Text = !String.IsNullOrEmpty(drpatientinfo["COMMITTEE_PACKAGE_RATE"].ToString()) ? drpatientinfo["COMMITTEE_PACKAGE_RATE"].ToString() : "0";
                }

            }
            #endregion
            
            #region "HISTORY DETAILS"
            if (highEndDs.Tables[1].Rows.Count > 0)
            {
                dtHistory = highEndDs.Tables[1];
                HistoryGridView.DataSource = dtHistory;
                HistoryGridView.DataBind();
            }
            #endregion

            #region "QUARTER 1"            
            dt = highEndDs.Tables[2];
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];
                btnSubmit.Text = "Update";

                ViewState["HID"] = drow["HISTORYID"].ToString();
                ViewState["QUARTER1_SUBMITTED_STATUS"] = drow["QUARTER1_SUBMITTED_STATUS"].ToString();
                ViewState["QUARTER"] = drow["CURRENT_QUARTER"].ToString();
                ViewState["QUARTER1_DCMO_STATUS"] = drow["QUARTER1_DCMO_STATUS"].ToString();
                ViewState["QUARTER1_UIIC_PM_STATUS"] = drow["QUARTER1_UIIC_PM_STATUS"].ToString();
                ViewState["QUARTER1_MO_STATUS"] = drow["QUARTER1_MO_STATUS"].ToString();

                hidQ1.Value = drow["CURRENT_QUARTER"].ToString();
                hidQ1_dmoStatus.Value = drow["QUARTER1_SUBMITTED_STATUS"].ToString();
                hidQ1_dcmoStatus.Value = drow["QUARTER1_DCMO_STATUS"].ToString();
                hidQ1_pmStatus.Value = drow["QUARTER1_UIIC_PM_STATUS"].ToString();
                hidQ1_moStatus.Value = drow["QUARTER1_MO_STATUS"].ToString();

                string visitdt = Convert.ToDateTime(drow["QUARTER1_VISIT_DATE"].ToString()).ToString("dd/MM/yyyy hh:mm tt");
                string[] DisDate = visitdt.Trim().Split(' ');
                Q1_txtVisitDate.Value = DisDate[0];
                if (DisDate.Length > 2)
                {
                    if (Q1_ddlampm.Items.FindByText(DisDate[2]) != null)
                    {
                        Q1_ddlampm.Items.FindByText(DisDate[2]).Selected = true;
                    }
                    string[] time = DisDate[1].Split(':');
                    if (Q1_ddlhour.Items.FindByText(time[0]) != null)
                    {
                        Q1_ddlhour.Items.FindByText(time[0]).Selected = true;
                    }
                    Q1_TxtMin.Text = time[1];
                }

                double result = 0;
                double.TryParse(drow["QUARTER1_REQUESTED_AMOUNT"].ToString(), out result);
                Q1_txtRequestedAmount.Text = result.ToString();

                if (Q1_ddlDischargetype.Items.FindByText(drow["QUARTER1_DISCHARGE_TYPE"].ToString().Trim()) != null)
                {
                    Q1_ddlDischargetype.ClearSelection();
                    Q1_ddlDischargetype.Items.FindByText(drow["QUARTER1_DISCHARGE_TYPE"].ToString().Trim()).Selected = true;
                }

                Q1_txtRemarks.Text = drow["QUARTER1_REMARKS"].ToString();

                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE1"].ToString()))
                {
                    Q1_LBFile1.Text = drow["QUARTER1_UPLOAD_FILE1"].ToString();
                    Q1_fupUploadFiles1.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE2"].ToString()))
                {
                    Q1_LBFile2.Text = drow["QUARTER1_UPLOAD_FILE2"].ToString();
                    Q1_fupUploadFiles2.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE3"].ToString()))
                {
                    Q1_LBFile3.Text = drow["QUARTER1_UPLOAD_FILE3"].ToString();
                    Q1_fupUploadFiles3.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE4"].ToString()))
                {
                    Q1_LBFile4.Text = drow["QUARTER1_UPLOAD_FILE4"].ToString();
                    Q1_fupUploadFiles4.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE5"].ToString()))
                {
                    Q1_LBFile5.Text = drow["QUARTER1_UPLOAD_FILE5"].ToString();
                    Q1_fupUploadFiles5.Enabled = false;
                }

                Q1_txtUploadFilesRemarks1.Text = drow["QUARTER1_UPLOAD_FILE1_REMARKS"].ToString();
                Q1_txtUploadFilesRemarks2.Text = drow["QUARTER1_UPLOAD_FILE2_REMARKS"].ToString();
                Q1_txtUploadFilesRemarks3.Text = drow["QUARTER1_UPLOAD_FILE3_REMARKS"].ToString();
                Q1_txtUploadFilesRemarks4.Text = drow["QUARTER1_UPLOAD_FILE4_REMARKS"].ToString();
                Q1_txtUploadFilesRemarks5.Text = drow["QUARTER1_UPLOAD_FILE5_REMARKS"].ToString();


                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_VIDEDO1"].ToString()))
                {
                    Q1_lblFileVideo1.Text = drow["QUARTER1_UPLOAD_VIDEDO1"].ToString();
                    Q1_FileVideo1.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_VIDEDO2"].ToString()))
                {
                    Q1_lblFileVideo2.Text = drow["QUARTER1_UPLOAD_VIDEDO2"].ToString();
                    Q1_FileVideo2.Enabled = false;
                }

                Q1_txtVideoRemarks1.Value = drow["QUARTER1_UPLOAD_VIDEDO1_REMARKS"].ToString();
                Q1_txtVideoRemarks2.Value = drow["QUARTER1_UPLOAD_VIDEDO2_REMARKS"].ToString();

                //Uiic Project Manager
                if (Q1_Uiic_PM_ddlStatus.Items.FindByText(drow["QUARTER1_UIIC_PM_STATUS"].ToString().Trim()) != null)
                {
                    Q1_Uiic_PM_ddlStatus.ClearSelection();
                    Q1_Uiic_PM_ddlStatus.Items.FindByText(drow["QUARTER1_UIIC_PM_STATUS"].ToString().Trim()).Selected = true;
                }
                Q1_Uiic_PM_txtRemarks.Text = drow["QUARTER1_UIIC_PM_REMARKS"].ToString();

                //DCMO
                if (Q1_DCMO_ddlStatus.Items.FindByText(drow["QUARTER1_DCMO_STATUS"].ToString().Trim()) != null)
                {
                    Q1_DCMO_ddlStatus.ClearSelection();
                    Q1_DCMO_ddlStatus.Items.FindByText(drow["QUARTER1_DCMO_STATUS"].ToString().Trim()).Selected = true;
                }
                Q1_DCMO_txtRemarks.Text = drow["QUARTER1_DCMO_REMARKS"].ToString();

                //MO
                if (Q1_MO_ddlStatus.Items.FindByText(drow["QUARTER1_MO_STATUS"].ToString().Trim()) != null)
                {
                    Q1_MO_ddlStatus.ClearSelection();
                    Q1_MO_ddlStatus.Items.FindByText(drow["QUARTER1_MO_STATUS"].ToString().Trim()).Selected = true;
                }
                Q1_MO_txtRemarks.Text = drow["QUARTER1_MO_REMARKS"].ToString();

                double result_MO = 0;
                double.TryParse(drow["QUARTER1_MO_APPROVED_AMOUNT"].ToString(), out result_MO);
                Q1_MO_txtApprovedAmount.Text = result_MO > 0 ? result_MO.ToString() : Q1_txtRequestedAmount.Text;

                string paymentReleasedDate = !String.IsNullOrEmpty(drow["QUARTER1_MO_PAYMENT_RELEASED_DATE"].ToString()) ? Convert.ToDateTime(drow["QUARTER1_MO_PAYMENT_RELEASED_DATE"].ToString()).ToString("dd/MM/yyyy") : DateTime.Now.ToString("dd/MM/yyyy");
                Q1_MO_txtPaymentReleasedDate.Value = paymentReleasedDate.ToString();                      
            }
            #endregion

            #region "QUARTER 2"
            dt = highEndDs.Tables[3];
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];
                btnSubmit.Text = "Update";

                ViewState["HID"] = drow["HISTORYID"].ToString();
                ViewState["QUARTER1_SUBMITTED_STATUS"] = drow["QUARTER1_SUBMITTED_STATUS"].ToString();
                ViewState["QUARTER"] = drow["CURRENT_QUARTER"].ToString();
                ViewState["QUARTER1_DCMO_STATUS"] = drow["QUARTER1_DCMO_STATUS"].ToString();
                ViewState["QUARTER1_UIIC_PM_STATUS"] = drow["QUARTER1_UIIC_PM_STATUS"].ToString();
                ViewState["QUARTER1_MO_STATUS"] = drow["QUARTER1_MO_STATUS"].ToString();

                hidQ2.Value = drow["CURRENT_QUARTER"].ToString();
                hidQ2_dmoStatus.Value = drow["QUARTER1_SUBMITTED_STATUS"].ToString();
                hidQ2_dcmoStatus.Value = drow["QUARTER1_DCMO_STATUS"].ToString();
                hidQ2_pmStatus.Value = drow["QUARTER1_UIIC_PM_STATUS"].ToString();
                hidQ2_moStatus.Value = drow["QUARTER1_MO_STATUS"].ToString();

                string visitdt = Convert.ToDateTime(drow["QUARTER1_VISIT_DATE"].ToString()).ToString("dd/MM/yyyy hh:mm tt");
                string[] DisDate = visitdt.Trim().Split(' ');
                Q2_txtVisitDate.Value = DisDate[0];
                if (DisDate.Length > 2)
                {
                    if (Q2_ddlampm.Items.FindByText(DisDate[2]) != null)
                    {
                        Q2_ddlampm.Items.FindByText(DisDate[2]).Selected = true;
                    }
                    string[] time = DisDate[1].Split(':');
                    if (Q2_ddlhour.Items.FindByText(time[0]) != null)
                    {
                        Q2_ddlhour.Items.FindByText(time[0]).Selected = true;
                    }
                    Q2_TxtMin.Text = time[1];
                }

                double result = 0;
                double.TryParse(drow["QUARTER1_REQUESTED_AMOUNT"].ToString(), out result);
                Q2_txtRequestedAmount.Text = result.ToString();

                if (Q2_ddlDischargetype.Items.FindByText(drow["QUARTER1_DISCHARGE_TYPE"].ToString().Trim()) != null)
                {
                    Q2_ddlDischargetype.ClearSelection();
                    Q2_ddlDischargetype.Items.FindByText(drow["QUARTER1_DISCHARGE_TYPE"].ToString().Trim()).Selected = true;
                }

                Q2_txtRemarks.Text = drow["QUARTER1_REMARKS"].ToString();

                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE1"].ToString()))
                {
                    Q2_LBFile1.Text = drow["QUARTER1_UPLOAD_FILE1"].ToString();
                    Q2_fupUploadFiles1.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE2"].ToString()))
                {
                    Q2_LBFile2.Text = drow["QUARTER1_UPLOAD_FILE2"].ToString();
                    Q2_fupUploadFiles2.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE3"].ToString()))
                {
                    Q2_LBFile3.Text = drow["QUARTER1_UPLOAD_FILE3"].ToString();
                    Q2_fupUploadFiles3.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE4"].ToString()))
                {
                    Q2_LBFile4.Text = drow["QUARTER1_UPLOAD_FILE4"].ToString();
                    Q2_fupUploadFiles4.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE5"].ToString()))
                {
                    Q2_LBFile5.Text = drow["QUARTER1_UPLOAD_FILE5"].ToString();
                    Q2_fupUploadFiles5.Enabled = false;
                }

                Q2_txtUploadFilesRemarks1.Text = drow["QUARTER1_UPLOAD_FILE1_REMARKS"].ToString();
                Q2_txtUploadFilesRemarks2.Text = drow["QUARTER1_UPLOAD_FILE2_REMARKS"].ToString();
                Q2_txtUploadFilesRemarks3.Text = drow["QUARTER1_UPLOAD_FILE3_REMARKS"].ToString();
                Q2_txtUploadFilesRemarks4.Text = drow["QUARTER1_UPLOAD_FILE4_REMARKS"].ToString();
                Q2_txtUploadFilesRemarks5.Text = drow["QUARTER1_UPLOAD_FILE5_REMARKS"].ToString();


                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_VIDEDO1"].ToString()))
                {
                    Q2_lblFileVideo1.Text = drow["QUARTER1_UPLOAD_VIDEDO1"].ToString();
                    Q2_FileVideo1.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_VIDEDO2"].ToString()))
                {
                    Q2_lblFileVideo2.Text = drow["QUARTER1_UPLOAD_VIDEDO2"].ToString();
                    Q2_FileVideo2.Enabled = false;
                }

                Q2_txtVideoRemarks1.Value = drow["QUARTER1_UPLOAD_VIDEDO1_REMARKS"].ToString();
                Q2_txtVideoRemarks2.Value = drow["QUARTER1_UPLOAD_VIDEDO2_REMARKS"].ToString();

                //Uiic Project Manager
                if (Q2_Uiic_PM_ddlStatus.Items.FindByText(drow["QUARTER1_UIIC_PM_STATUS"].ToString().Trim()) != null)
                {
                    Q2_Uiic_PM_ddlStatus.ClearSelection();
                    Q2_Uiic_PM_ddlStatus.Items.FindByText(drow["QUARTER1_UIIC_PM_STATUS"].ToString().Trim()).Selected = true;
                }
                Q2_Uiic_PM_txtRemarks.Text = drow["QUARTER1_UIIC_PM_REMARKS"].ToString();

                //DCMO
                if (Q2_DCMO_ddlStatus.Items.FindByText(drow["QUARTER1_DCMO_STATUS"].ToString().Trim()) != null)
                {
                    Q2_DCMO_ddlStatus.ClearSelection();
                    Q2_DCMO_ddlStatus.Items.FindByText(drow["QUARTER1_DCMO_STATUS"].ToString().Trim()).Selected = true;
                }
                Q2_DCMO_txtRemarks.Text = drow["QUARTER1_DCMO_REMARKS"].ToString();

                //MO
                if (Q2_MO_ddlStatus.Items.FindByText(drow["QUARTER1_MO_STATUS"].ToString().Trim()) != null)
                {
                    Q2_MO_ddlStatus.ClearSelection();
                    Q2_MO_ddlStatus.Items.FindByText(drow["QUARTER1_MO_STATUS"].ToString().Trim()).Selected = true;
                }
                Q2_MO_txtRemarks.Text = drow["QUARTER1_MO_REMARKS"].ToString();

                double result_MO = 0;
                double.TryParse(drow["QUARTER1_MO_APPROVED_AMOUNT"].ToString(), out result_MO);
                Q2_MO_txtApprovedAmount.Text = result_MO > 0 ? result_MO.ToString() : Q2_txtRequestedAmount.Text;

                string paymentReleasedDate = !String.IsNullOrEmpty(drow["QUARTER1_MO_PAYMENT_RELEASED_DATE"].ToString()) ? Convert.ToDateTime(drow["QUARTER1_MO_PAYMENT_RELEASED_DATE"].ToString()).ToString("dd/MM/yyyy") : DateTime.Now.ToString("dd/MM/yyyy");
                Q2_MO_txtPaymentReleasedDate.Value = paymentReleasedDate.ToString();
            }

            #endregion

            #region "QUARTER 3"
            dt = highEndDs.Tables[4];
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];
                btnSubmit.Text = "Update";

                ViewState["HID"] = drow["HISTORYID"].ToString();
                ViewState["QUARTER1_SUBMITTED_STATUS"] = drow["QUARTER1_SUBMITTED_STATUS"].ToString();
                ViewState["QUARTER"] = drow["CURRENT_QUARTER"].ToString();
                ViewState["QUARTER1_DCMO_STATUS"] = drow["QUARTER1_DCMO_STATUS"].ToString();
                ViewState["QUARTER1_UIIC_PM_STATUS"] = drow["QUARTER1_UIIC_PM_STATUS"].ToString();
                ViewState["QUARTER1_MO_STATUS"] = drow["QUARTER1_MO_STATUS"].ToString();

                hidQ3.Value = drow["CURRENT_QUARTER"].ToString();
                hidQ3_dmoStatus.Value = drow["QUARTER1_SUBMITTED_STATUS"].ToString();
                hidQ3_dcmoStatus.Value = drow["QUARTER1_DCMO_STATUS"].ToString();
                hidQ3_pmStatus.Value = drow["QUARTER1_UIIC_PM_STATUS"].ToString();
                hidQ3_moStatus.Value = drow["QUARTER1_MO_STATUS"].ToString();

                string visitdt = Convert.ToDateTime(drow["QUARTER1_VISIT_DATE"].ToString()).ToString("dd/MM/yyyy hh:mm tt");
                string[] DisDate = visitdt.Trim().Split(' ');
                Q3_txtVisitDate.Value = DisDate[0];
                if (DisDate.Length > 2)
                {
                    if (Q3_ddlampm.Items.FindByText(DisDate[2]) != null)
                    {
                        Q3_ddlampm.Items.FindByText(DisDate[2]).Selected = true;
                    }
                    string[] time = DisDate[1].Split(':');
                    if (Q3_ddlhour.Items.FindByText(time[0]) != null)
                    {
                        Q3_ddlhour.Items.FindByText(time[0]).Selected = true;
                    }
                    Q3_TxtMin.Text = time[1];
                }

                double result = 0;
                double.TryParse(drow["QUARTER1_REQUESTED_AMOUNT"].ToString(), out result);
                Q3_txtRequestedAmount.Text = result.ToString();

                if (Q3_ddlDischargetype.Items.FindByText(drow["QUARTER1_DISCHARGE_TYPE"].ToString().Trim()) != null)
                {
                    Q3_ddlDischargetype.ClearSelection();
                    Q3_ddlDischargetype.Items.FindByText(drow["QUARTER1_DISCHARGE_TYPE"].ToString().Trim()).Selected = true;
                }

                Q3_txtRemarks.Text = drow["QUARTER1_REMARKS"].ToString();

                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE1"].ToString()))
                {
                    Q3_LBFile1.Text = drow["QUARTER1_UPLOAD_FILE1"].ToString();
                    Q3_fupUploadFiles1.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE2"].ToString()))
                {
                    Q3_LBFile2.Text = drow["QUARTER1_UPLOAD_FILE2"].ToString();
                    Q3_fupUploadFiles2.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE3"].ToString()))
                {
                    Q3_LBFile3.Text = drow["QUARTER1_UPLOAD_FILE3"].ToString();
                    Q3_fupUploadFiles3.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE4"].ToString()))
                {
                    Q3_LBFile4.Text = drow["QUARTER1_UPLOAD_FILE4"].ToString();
                    Q3_fupUploadFiles4.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE5"].ToString()))
                {
                    Q3_LBFile5.Text = drow["QUARTER1_UPLOAD_FILE5"].ToString();
                    Q3_fupUploadFiles5.Enabled = false;
                }

                Q3_txtUploadFilesRemarks1.Text = drow["QUARTER1_UPLOAD_FILE1_REMARKS"].ToString();
                Q3_txtUploadFilesRemarks2.Text = drow["QUARTER1_UPLOAD_FILE2_REMARKS"].ToString();
                Q3_txtUploadFilesRemarks3.Text = drow["QUARTER1_UPLOAD_FILE3_REMARKS"].ToString();
                Q3_txtUploadFilesRemarks4.Text = drow["QUARTER1_UPLOAD_FILE4_REMARKS"].ToString();
                Q3_txtUploadFilesRemarks5.Text = drow["QUARTER1_UPLOAD_FILE5_REMARKS"].ToString();


                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_VIDEDO1"].ToString()))
                {
                    Q3_lblFileVideo1.Text = drow["QUARTER1_UPLOAD_VIDEDO1"].ToString();
                    Q3_FileVideo1.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_VIDEDO2"].ToString()))
                {
                    Q3_lblFileVideo2.Text = drow["QUARTER1_UPLOAD_VIDEDO2"].ToString();
                    Q3_FileVideo2.Enabled = false;
                }

                Q3_txtVideoRemarks1.Value = drow["QUARTER1_UPLOAD_VIDEDO1_REMARKS"].ToString();
                Q3_txtVideoRemarks2.Value = drow["QUARTER1_UPLOAD_VIDEDO2_REMARKS"].ToString();

                //Uiic Project Manager
                if (Q3_Uiic_PM_ddlStatus.Items.FindByText(drow["QUARTER1_UIIC_PM_STATUS"].ToString().Trim()) != null)
                {
                    Q3_Uiic_PM_ddlStatus.ClearSelection();
                    Q3_Uiic_PM_ddlStatus.Items.FindByText(drow["QUARTER1_UIIC_PM_STATUS"].ToString().Trim()).Selected = true;
                }
                Q3_Uiic_PM_txtRemarks.Text = drow["QUARTER1_UIIC_PM_REMARKS"].ToString();

                // DCMO
                if (Q3_DCMO_ddlStatus.Items.FindByText(drow["QUARTER1_DCMO_STATUS"].ToString().Trim()) != null)
                {
                    Q3_DCMO_ddlStatus.ClearSelection();
                    Q3_DCMO_ddlStatus.Items.FindByText(drow["QUARTER1_DCMO_STATUS"].ToString().Trim()).Selected = true;
                }
                Q3_DCMO_txtRemarks.Text = drow["QUARTER1_DCMO_REMARKS"].ToString();

                //MO
                if (Q3_MO_ddlStatus.Items.FindByText(drow["QUARTER1_MO_STATUS"].ToString().Trim()) != null)
                {
                    Q3_MO_ddlStatus.ClearSelection();
                    Q3_MO_ddlStatus.Items.FindByText(drow["QUARTER1_MO_STATUS"].ToString().Trim()).Selected = true;
                }
                Q3_MO_txtRemarks.Text = drow["QUARTER1_MO_REMARKS"].ToString();

                double result_MO = 0;
                double.TryParse(drow["QUARTER1_MO_APPROVED_AMOUNT"].ToString(), out result_MO);
                Q3_MO_txtApprovedAmount.Text = result_MO > 0 ? result_MO.ToString() : Q3_txtRequestedAmount.Text;

                string paymentReleasedDate = !String.IsNullOrEmpty(drow["QUARTER1_MO_PAYMENT_RELEASED_DATE"].ToString()) ? Convert.ToDateTime(drow["QUARTER1_MO_PAYMENT_RELEASED_DATE"].ToString()).ToString("dd/MM/yyyy") : DateTime.Now.ToString("dd/MM/yyyy");
                Q3_MO_txtPaymentReleasedDate.Value = paymentReleasedDate.ToString();

            }
            #endregion

            #region "QUATER 4"
            dt = highEndDs.Tables[5];
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];
                btnSubmit.Text = "Update";

                ViewState["HID"] = drow["HISTORYID"].ToString();
                ViewState["QUARTER1_SUBMITTED_STATUS"] = drow["QUARTER1_SUBMITTED_STATUS"].ToString();
                ViewState["QUARTER"] = drow["CURRENT_QUARTER"].ToString();
                ViewState["QUARTER1_DCMO_STATUS"] = drow["QUARTER1_DCMO_STATUS"].ToString();
                ViewState["QUARTER1_UIIC_PM_STATUS"] = drow["QUARTER1_UIIC_PM_STATUS"].ToString();
                ViewState["QUARTER1_MO_STATUS"] = drow["QUARTER1_MO_STATUS"].ToString();

                hidQ4.Value = drow["CURRENT_QUARTER"].ToString();
                hidQ4_dmoStatus.Value = drow["QUARTER1_SUBMITTED_STATUS"].ToString();
                hidQ4_dcmoStatus.Value = drow["QUARTER1_DCMO_STATUS"].ToString();
                hidQ4_pmStatus.Value = drow["QUARTER1_UIIC_PM_STATUS"].ToString();
                hidQ4_moStatus.Value = drow["QUARTER1_MO_STATUS"].ToString();

                string visitdt = Convert.ToDateTime(drow["QUARTER1_VISIT_DATE"].ToString()).ToString("dd/MM/yyyy hh:mm tt");
                string[] DisDate = visitdt.Trim().Split(' ');
                Q4_txtVisitDate.Value = DisDate[0];
                if (DisDate.Length > 2)
                {
                    if (Q4_ddlampm.Items.FindByText(DisDate[2]) != null)
                    {
                        Q4_ddlampm.Items.FindByText(DisDate[2]).Selected = true;
                    }
                    string[] time = DisDate[1].Split(':');
                    if (Q4_ddlhour.Items.FindByText(time[0]) != null)
                    {
                        Q4_ddlhour.Items.FindByText(time[0]).Selected = true;
                    }
                    Q4_TxtMin.Text = time[1];
                }

                double result = 0;
                double.TryParse(drow["QUARTER1_REQUESTED_AMOUNT"].ToString(), out result);
                Q4_txtRequestedAmount.Text = result.ToString();

                if (Q4_ddlDischargetype.Items.FindByText(drow["QUARTER1_DISCHARGE_TYPE"].ToString().Trim()) != null)
                {
                    Q4_ddlDischargetype.ClearSelection();
                    Q4_ddlDischargetype.Items.FindByText(drow["QUARTER1_DISCHARGE_TYPE"].ToString().Trim()).Selected = true;
                }

                Q4_txtRemarks.Text = drow["QUARTER1_REMARKS"].ToString();

                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE1"].ToString()))
                {
                    Q4_LBFile1.Text = drow["QUARTER1_UPLOAD_FILE1"].ToString();
                    Q4_fupUploadFiles1.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE2"].ToString()))
                {
                    Q4_LBFile2.Text = drow["QUARTER1_UPLOAD_FILE2"].ToString();
                    Q4_fupUploadFiles2.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE3"].ToString()))
                {
                    Q4_LBFile3.Text = drow["QUARTER1_UPLOAD_FILE3"].ToString();
                    Q4_fupUploadFiles3.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE4"].ToString()))
                {
                    Q4_LBFile4.Text = drow["QUARTER1_UPLOAD_FILE4"].ToString();
                    Q4_fupUploadFiles4.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_FILE5"].ToString()))
                {
                    Q4_LBFile5.Text = drow["QUARTER1_UPLOAD_FILE5"].ToString();
                    Q4_fupUploadFiles5.Enabled = false;
                }

                Q4_txtUploadFilesRemarks1.Text = drow["QUARTER1_UPLOAD_FILE1_REMARKS"].ToString();
                Q4_txtUploadFilesRemarks2.Text = drow["QUARTER1_UPLOAD_FILE2_REMARKS"].ToString();
                Q4_txtUploadFilesRemarks3.Text = drow["QUARTER1_UPLOAD_FILE3_REMARKS"].ToString();
                Q4_txtUploadFilesRemarks4.Text = drow["QUARTER1_UPLOAD_FILE4_REMARKS"].ToString();
                Q4_txtUploadFilesRemarks5.Text = drow["QUARTER1_UPLOAD_FILE5_REMARKS"].ToString();


                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_VIDEDO1"].ToString()))
                {
                    Q4_lblFileVideo1.Text = drow["QUARTER1_UPLOAD_VIDEDO1"].ToString();
                    Q4_FileVideo1.Enabled = false;
                }
                if (!String.IsNullOrEmpty(drow["QUARTER1_UPLOAD_VIDEDO2"].ToString()))
                {
                    Q4_lblFileVideo2.Text = drow["QUARTER1_UPLOAD_VIDEDO2"].ToString();
                    Q4_FileVideo2.Enabled = false;
                }

                Q4_txtVideoRemarks1.Value = drow["QUARTER1_UPLOAD_VIDEDO1_REMARKS"].ToString();
                Q4_txtVideoRemarks2.Value = drow["QUARTER1_UPLOAD_VIDEDO2_REMARKS"].ToString();

                //Uiic Project Manager
                if (Q4_Uiic_PM_ddlStatus.Items.FindByText(drow["QUARTER1_UIIC_PM_STATUS"].ToString().Trim()) != null)
                {
                    Q4_Uiic_PM_ddlStatus.ClearSelection();
                    Q4_Uiic_PM_ddlStatus.Items.FindByText(drow["QUARTER1_UIIC_PM_STATUS"].ToString().Trim()).Selected = true;
                }
                Q4_Uiic_PM_txtRemarks.Text = drow["QUARTER1_UIIC_PM_REMARKS"].ToString();

                //MO
                if (Q4_MO_ddlStatus.Items.FindByText(drow["QUARTER1_MO_STATUS"].ToString().Trim()) != null)
                {
                    Q4_MO_ddlStatus.ClearSelection();
                    Q4_MO_ddlStatus.Items.FindByText(drow["QUARTER1_MO_STATUS"].ToString().Trim()).Selected = true;
                }
                Q4_MO_txtRemarks.Text = drow["QUARTER1_MO_REMARKS"].ToString();

                // DCMO
                if (Q4_DCMO_ddlStatus.Items.FindByText(drow["QUARTER1_DCMO_STATUS"].ToString().Trim()) != null)
                {
                    Q4_DCMO_ddlStatus.ClearSelection();
                    Q4_DCMO_ddlStatus.Items.FindByText(drow["QUARTER1_DCMO_STATUS"].ToString().Trim()).Selected = true;
                }
                Q4_DCMO_txtRemarks.Text = drow["QUARTER1_DCMO_REMARKS"].ToString();

                double result_MO = 0;
                double.TryParse(drow["QUARTER1_MO_APPROVED_AMOUNT"].ToString(), out result_MO);
                Q4_MO_txtApprovedAmount.Text = result_MO > 0 ? result_MO.ToString() : Q4_txtRequestedAmount.Text;

                string paymentReleasedDate = !String.IsNullOrEmpty(drow["QUARTER1_MO_PAYMENT_RELEASED_DATE"].ToString()) ? Convert.ToDateTime(drow["QUARTER1_MO_PAYMENT_RELEASED_DATE"].ToString()).ToString("dd/MM/yyyy") : DateTime.Now.ToString("dd/MM/yyyy");
                Q4_MO_txtPaymentReleasedDate.Value = paymentReleasedDate.ToString();

            }
            #endregion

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
            Response.Redirect("HighEndFollowupInbox.aspx");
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

    private bool FinalValidation(string quarter)
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (quarter.Equals("FOLLOWUP1"))
        {

            if (Q1_txtVisitDate.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Visit Date and Time.');", true);
                return false;
            }
            if (Q1_txtVisitDate.Value.Trim().Length > 0)
            {
                DateTime Sdate;
                string dformat = "dd/MM/yyyy h:m tt";

                Q1_TxtMin.Text = Q1_TxtMin.Text.Trim().Length == 0 ? "0" : Q1_TxtMin.Text.Trim();
                Q1_TxtMin.Text = Convert.ToInt32(Q1_TxtMin.Text) < 0 ? "0" : Q1_TxtMin.Text;
                Q1_TxtMin.Text = Convert.ToInt32(Q1_TxtMin.Text) > 59 ? "59" : Q1_TxtMin.Text;
                string ddDate = Q1_txtVisitDate.Value.Trim() + " " + Q1_ddlhour.SelectedValue + ":" + Q1_TxtMin.Text.Trim() + " " + Q1_ddlampm.SelectedItem.Text;
                if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit Date format is wrong.');", true);
                    return false;
                }


                DateTime curDate;
                string cDate = DateTime.Now.ToString(dformat);
                if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                {
                }
                if (Sdate > curDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit date should be less than or equal to current date.');", true);
                    return false;
                }

                if (lblSurgeryDate.Text.Trim().Length > 0)
                {
                    string[] strDate = lblSurgeryDate.Text.Trim().Split(' ');
                    DateTime suDate;
                    string fSurgeryDate = strDate[0];
                    if (DateTime.TryParseExact(fSurgeryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out suDate))
                    {
                        if (suDate > Sdate)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit date should be greater than surgery date.');", true);
                            return false;
                        }
                    }
                }
            }

            double result = 0;
            if (Q1_txtRequestedAmount.Text.Trim().Length > 0)
            {
                if (!double.TryParse(Q1_txtRequestedAmount.Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Requested Amount in numbers.');", true);
                    return false;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Requested Amount.');", true);
                return false;
            }

            if (Q1_ddlDischargetype.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Discharge type.');", true);
                return false;
            }

            if (lblSurgeryDate.Text.Trim().Length > 0)
            {
                string[] strDate = lblSurgeryDate.Text.Trim().Split(' ');
                DateTime suDate;
                string fSurgeryDate = strDate[0];
                if (DateTime.TryParseExact(fSurgeryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out suDate))
                {
                    Int32 duration = 0;
                    Int32.TryParse(hidFollowup1Duration.Value.Trim(), out duration);
                    DateTime modifiedDatetime = suDate.AddMonths(duration);

                    DateTime currentDate = DateTime.Now;
                    if (!(suDate <= currentDate && modifiedDatetime >= currentDate ))
                    {
                        lblMessage.Text = "Case cannot be submitted after " + duration + " months of surgery date.";
                        return false;
                    }
                }
            }


            if (Q1_txtUploadFilesRemarks1.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Q1_txtUploadFilesRemarks1.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Upload Remarks 1.";
                return false;
            }
            if (Q1_txtUploadFilesRemarks2.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Q1_txtUploadFilesRemarks2.Text.Trim()))
            {
                lblMessage.Text = specialCharError + " in Upload Remarks 2.";
                return false;
            }

            GridView[] gvViews = new GridView[] { GVFollowup1 };
            string[] gvViewsText = new string[] { "Remarks" };
            for (int i = 0; i < gvViews.Length; i++)
            {
                int gViewsRow = 1;
                foreach (GridViewRow row in gvViews[i].Rows)
                {
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    if (TxtRem.Text.Trim().Length > 0)
                    {
                        if (!objHelperBAL.checkSpecialChar(TxtRem.Text.Trim()))
                        {
                            lblMessage.Text = specialCharError + " in Remarks" + gViewsRow + " " + gvViewsText[i] + ".";
                            return false;
                        }
                    }

                    gViewsRow++;
                }
            }

            string uploadError = fBAL.ValidateGridViewFiles(GVFollowup1, UploadFileMaxSize);
            if (!String.IsNullOrEmpty(uploadError))
            {
                lblMessage.Text = uploadError;
                return false;
            }

        }
        else if (quarter.Equals("FOLLOWUP2"))
        {
            if(!((String.IsNullOrEmpty(hidQ1_dmoStatus.Value) && String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ1_moStatus.Value)) || (!String.IsNullOrEmpty(hidQ1_dmoStatus.Value) && (hidQ1_dcmoStatus.Value.ToLower().Equals("yes")) && hidQ1_moStatus.Value.ToLower().Equals("approved"))))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Previous followup not yet over.');", true);
                return false;
            }

            if (Q2_txtVisitDate.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Visit Date and Time.');", true);
                return false;
            }
            if (Q2_txtVisitDate.Value.Trim().Length > 0)
            {
                DateTime Sdate;
                string dformat = "dd/MM/yyyy h:m tt";

                Q2_TxtMin.Text = Q2_TxtMin.Text.Trim().Length == 0 ? "0" : Q2_TxtMin.Text.Trim();
                Q2_TxtMin.Text = Convert.ToInt32(Q2_TxtMin.Text) < 0 ? "0" : Q2_TxtMin.Text;
                Q2_TxtMin.Text = Convert.ToInt32(Q2_TxtMin.Text) > 59 ? "59" : Q2_TxtMin.Text;
                string ddDate = Q2_txtVisitDate.Value.Trim() + " " + Q2_ddlhour.SelectedValue + ":" + Q2_TxtMin.Text.Trim() + " " + Q2_ddlampm.SelectedItem.Text;
                if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit Date format is wrong.');", true);
                    return false;
                }

                DateTime curDate;
                string cDate = DateTime.Now.ToString(dformat);
                if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                {
                }
                if (Sdate > curDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit date should be less than or equal to current date.');", true);
                    return false;
                }

                if (lblSurgeryDate.Text.Trim().Length > 0)
                {
                    string[] strDate = lblSurgeryDate.Text.Trim().Split(' ');
                    DateTime suDate;
                    string fSurgeryDate = strDate[0];
                    if (DateTime.TryParseExact(fSurgeryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out suDate))
                    {
                        if (suDate > Sdate)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit date should be greater than surgery date.');", true);
                            return false;
                        }
                    }
                }
            }

            double result = 0;
            if (Q2_txtRequestedAmount.Text.Trim().Length > 0)
            {
                if (!double.TryParse(Q2_txtRequestedAmount.Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Requested Amount in numbers.');", true);
                    return false;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Requested Amount.');", true);
                return false;
            }

            if (Q2_ddlDischargetype.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Discharge type.');", true);
                return false;
            }

            if (lblSurgeryDate.Text.Trim().Length > 0)
            {
                string[] strDate = lblSurgeryDate.Text.Trim().Split(' ');
                DateTime suDate;
                string fSurgeryDate = strDate[0];
                if (DateTime.TryParseExact(fSurgeryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out suDate))
                {
                    Int32 duration = 0;
                    Int32.TryParse(hidFollowup2Duration.Value.Trim(), out duration);
                    DateTime modifiedDatetime = suDate.AddMonths(duration);
                    DateTime currentDate = DateTime.Now;
                    if (!(suDate <= currentDate && modifiedDatetime >= currentDate))
                    {
                        lblMessage.Text = "Case cannot be submitted after " + duration + " months of surgery date.";
                        return false;
                    }
                }
            }

            GridView[] gvViews = new GridView[] { GVFollowup2 };
            string[] gvViewsText = new string[] { "Remarks" };
            for (int i = 0; i < gvViews.Length; i++)
            {
                int gViewsRow = 1;
                foreach (GridViewRow row in gvViews[i].Rows)
                {
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    if (TxtRem.Text.Trim().Length > 0)
                    {
                        if (!objHelperBAL.checkSpecialChar(TxtRem.Text.Trim()))
                        {
                            lblMessage.Text = specialCharError + " in Remarks" + gViewsRow + " " + gvViewsText[i] + ".";
                            return false;
                        }
                    }

                    gViewsRow++;
                }
            }

            string uploadError = fBAL.ValidateGridViewFiles(GVFollowup2, UploadFileMaxSize);
            if (!String.IsNullOrEmpty(uploadError))
            {
                lblMessage.Text = uploadError;
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP3"))
        {

            if (!((String.IsNullOrEmpty(hidQ1_dmoStatus.Value) && String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ1_moStatus.Value)) || (!String.IsNullOrEmpty(hidQ1_dmoStatus.Value) && (hidQ1_dcmoStatus.Value.ToLower().Equals("yes")) && hidQ1_moStatus.Value.ToLower().Equals("approved"))))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Previous followup not yet over.');", true);
                return false;
            }
            else if (!((String.IsNullOrEmpty(hidQ2_dmoStatus.Value) && String.IsNullOrEmpty(hidQ2_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ2_moStatus.Value)) || (!String.IsNullOrEmpty(hidQ2_dmoStatus.Value) && (hidQ2_dcmoStatus.Value.ToLower().Equals("yes")) && hidQ2_moStatus.Value.ToLower().Equals("approved"))))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Previous followup not yet over.');", true);
                return false;
            }

            if (Q3_txtVisitDate.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Visit Date and Time.');", true);
                return false;
            }
            if (Q3_txtVisitDate.Value.Trim().Length > 0)
            {
                DateTime Sdate;
                string dformat = "dd/MM/yyyy h:m tt";

                Q3_TxtMin.Text = Q3_TxtMin.Text.Trim().Length == 0 ? "0" : Q3_TxtMin.Text.Trim();
                Q3_TxtMin.Text = Convert.ToInt32(Q3_TxtMin.Text) < 0 ? "0" : Q3_TxtMin.Text;
                Q3_TxtMin.Text = Convert.ToInt32(Q3_TxtMin.Text) > 59 ? "59" : Q3_TxtMin.Text;
                string ddDate = Q3_txtVisitDate.Value.Trim() + " " + Q3_ddlhour.SelectedValue + ":" + Q3_TxtMin.Text.Trim() + " " + Q3_ddlampm.SelectedItem.Text;
                if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit Date format is wrong.');", true);
                    return false;
                }

                DateTime curDate;
                string cDate = DateTime.Now.ToString(dformat);
                if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                {
                }
                if (Sdate > curDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit date should be less than or equal to current date.');", true);
                    return false;
                }

                if (lblSurgeryDate.Text.Trim().Length > 0)
                {
                    string[] strDate = lblSurgeryDate.Text.Trim().Split(' ');
                    DateTime suDate;
                    string fSurgeryDate = strDate[0];
                    if (DateTime.TryParseExact(fSurgeryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out suDate))
                    {
                        if (suDate > Sdate)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit date should be greater than surgery date.');", true);
                            return false;
                        }
                    }
                }

            }

            double result = 0;
            if (Q3_txtRequestedAmount.Text.Trim().Length > 0)
            {
                if (!double.TryParse(Q3_txtRequestedAmount.Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Requested Amount in numbers.');", true);
                    return false;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Requested Amount.');", true);
                return false;
            }

            if (Q3_ddlDischargetype.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Discharge type.');", true);
                return false;
            }

            if (lblSurgeryDate.Text.Trim().Length > 0)
            {
                string[] strDate = lblSurgeryDate.Text.Trim().Split(' ');
                DateTime suDate;
                string fSurgeryDate = strDate[0];
                if (DateTime.TryParseExact(fSurgeryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out suDate))
                {
                    Int32 duration = 0;
                    Int32.TryParse(hidFollowup3Duration.Value.Trim(), out duration);
                    DateTime modifiedDatetime = suDate.AddMonths(duration);
                    DateTime currentDate = DateTime.Now;
                    if (!(suDate <= currentDate && modifiedDatetime >= currentDate))
                    {
                        lblMessage.Text = "Case cannot be submitted after " + duration + " months of surgery date.";
                        return false;
                    }
                }
            }

            GridView[] gvViews = new GridView[] { GVFollowup3 };
            string[] gvViewsText = new string[] { "Remarks" };
            for (int i = 0; i < gvViews.Length; i++)
            {
                int gViewsRow = 1;
                foreach (GridViewRow row in gvViews[i].Rows)
                {
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    if (TxtRem.Text.Trim().Length > 0)
                    {
                        if (!objHelperBAL.checkSpecialChar(TxtRem.Text.Trim()))
                        {
                            lblMessage.Text = specialCharError + " in Remarks" + gViewsRow + " " + gvViewsText[i] + ".";
                            return false;
                        }
                    }

                    gViewsRow++;
                }
            }

            string uploadError = fBAL.ValidateGridViewFiles(GVFollowup3, UploadFileMaxSize);
            if (!String.IsNullOrEmpty(uploadError))
            {
                lblMessage.Text = uploadError;
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP4"))
        {

            if (!((String.IsNullOrEmpty(hidQ1_dmoStatus.Value) && String.IsNullOrEmpty(hidQ1_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ1_moStatus.Value)) || (!String.IsNullOrEmpty(hidQ1_dmoStatus.Value) && (hidQ1_dcmoStatus.Value.ToLower().Equals("yes")) && hidQ1_moStatus.Value.ToLower().Equals("approved"))))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Previous followup not yet over.');", true);
                return false;
            }
            else if (!((String.IsNullOrEmpty(hidQ2_dmoStatus.Value) && String.IsNullOrEmpty(hidQ2_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ2_moStatus.Value)) || (!String.IsNullOrEmpty(hidQ2_dmoStatus.Value) && (hidQ2_dcmoStatus.Value.ToLower().Equals("yes")) && hidQ2_moStatus.Value.ToLower().Equals("approved"))))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Previous followup not yet over.');", true);
                return false;
            }
            else if (!((String.IsNullOrEmpty(hidQ3_dmoStatus.Value) && String.IsNullOrEmpty(hidQ3_dcmoStatus.Value) && String.IsNullOrEmpty(hidQ3_moStatus.Value)) || (!String.IsNullOrEmpty(hidQ3_dmoStatus.Value) && (hidQ3_dcmoStatus.Value.ToLower().Equals("yes")) && hidQ3_moStatus.Value.ToLower().Equals("approved"))))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Previous followup not yet over.');", true);
                return false;
            }

            if (Q4_txtVisitDate.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Visit Date and Time.');", true);
                return false;
            }
            if (Q4_txtVisitDate.Value.Trim().Length > 0)
            {
                DateTime Sdate;
                string dformat = "dd/MM/yyyy h:m tt";

                Q4_TxtMin.Text = Q4_TxtMin.Text.Trim().Length == 0 ? "0" : Q4_TxtMin.Text.Trim();
                Q4_TxtMin.Text = Convert.ToInt32(Q4_TxtMin.Text) < 0 ? "0" : Q4_TxtMin.Text;
                Q4_TxtMin.Text = Convert.ToInt32(Q4_TxtMin.Text) > 59 ? "59" : Q4_TxtMin.Text;
                string ddDate = Q4_txtVisitDate.Value.Trim() + " " + Q4_ddlhour.SelectedValue + ":" + Q4_TxtMin.Text.Trim() + " " + Q4_ddlampm.SelectedItem.Text;
                if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit Date format is wrong.');", true);
                    return false;
                }

                DateTime curDate;
                string cDate = DateTime.Now.ToString(dformat);
                if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                {
                }
                if (Sdate > curDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit date should be less than or equal to current date.');", true);
                    return false;
                }

                if (lblSurgeryDate.Text.Trim().Length > 0)
                {
                    string[] strDate = lblSurgeryDate.Text.Trim().Split(' ');
                    DateTime suDate;
                    string fSurgeryDate = strDate[0];
                    if (DateTime.TryParseExact(fSurgeryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out suDate))
                    {
                        if (suDate > Sdate)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visit date should be greater than surgery date.');", true);
                            return false;
                        }
                    }
                }
            }

            double result = 0;
            if (Q4_txtRequestedAmount.Text.Trim().Length > 0)
            {
                if (!double.TryParse(Q4_txtRequestedAmount.Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Requested Amount in numbers.');", true);
                    return false;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Requested Amount.');", true);
                return false;
            }

            if (Q4_ddlDischargetype.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Discharge type.');", true);
                return false;
            }

            if (lblSurgeryDate.Text.Trim().Length > 0)
            {
                string[] strDate = lblSurgeryDate.Text.Trim().Split(' ');
                DateTime suDate;
                string fSurgeryDate = strDate[0];
                if (DateTime.TryParseExact(fSurgeryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out suDate))
                {
                    Int32 duration = 0;
                    Int32.TryParse(hidFollowup4Duration.Value.Trim(), out duration);
                    DateTime modifiedDatetime = suDate.AddMonths(duration);
                    DateTime currentDate = DateTime.Now;
                    if (!(suDate <= currentDate && modifiedDatetime >= currentDate))
                    {
                        lblMessage.Text = "Case cannot be submitted after " + duration + " months of surgery date.";
                        return false;
                    }
                }
            }

            GridView[] gvViews = new GridView[] { GVFollowup4 };
            string[] gvViewsText = new string[] { "Remarks" };
            for (int i = 0; i < gvViews.Length; i++)
            {
                int gViewsRow = 1;
                foreach (GridViewRow row in gvViews[i].Rows)
                {
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    if (TxtRem.Text.Trim().Length > 0)
                    {
                        if (!objHelperBAL.checkSpecialChar(TxtRem.Text.Trim()))
                        {
                            lblMessage.Text = specialCharError + " in Remarks" + gViewsRow + " " + gvViewsText[i] + ".";
                            return false;
                        }
                    }

                    gViewsRow++;
                }
            }

            string uploadError = fBAL.ValidateGridViewFiles(GVFollowup4, UploadFileMaxSize);
            if (!String.IsNullOrEmpty(uploadError))
            {
                lblMessage.Text = uploadError;
                return false;
            }
        }        

        return true;
    }

    private bool FinalValidationByUiicPM(string quarter)
    {
        if (quarter.Equals("FOLLOWUP1"))
        {           

            if (Q1_Uiic_PM_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Status.');", true);
                return false;
            }

            if (Q1_Uiic_PM_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP2"))
        {

            if (Q2_Uiic_PM_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Status.');", true);
                return false;
            }

            if (Q2_Uiic_PM_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP3"))
        {

            if (Q3_Uiic_PM_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Status.');", true);
                return false;
            }

            if (Q3_Uiic_PM_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP4"))
        {

            if (Q4_Uiic_PM_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Status.');", true);
                return false;
            }

            if (Q4_Uiic_PM_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        return true;
    }

    private bool FinalValidationByDCMO(string quarter)
    {
        if (quarter.Equals("FOLLOWUP1"))
        {

            if (Q1_DCMO_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Patient visited for follow-up.');", true);
                return false;
            }

            if (Q1_DCMO_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP2"))
        {

            if (Q2_DCMO_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Patient visited for follow-up.');", true);
                return false;
            }

            if (Q2_DCMO_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP3"))
        {

            if (Q3_DCMO_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Patient visited for follow-up.');", true);
                return false;
            }

            if (Q3_DCMO_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP4"))
        {

            if (Q4_DCMO_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Patient visited for follow-up.');", true);
                return false;
            }

            if (Q4_DCMO_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        return true;
    }

    private bool FinalValidationByMO(string quarter)
    {
        if (quarter.Equals("FOLLOWUP1"))
        {
           
            if (Q1_MO_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Status.');", true);
                return false;
            }

            double result = 0;
            if (Q1_MO_txtApprovedAmount.Text.Trim().Length > 0)
            {
                if (!double.TryParse(Q1_MO_txtApprovedAmount.Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount in numbers.');", true);
                    return false;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount.');", true);
                return false;
            }

            if (Q1_MO_txtPaymentReleasedDate.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Payment Released Date.');", true);
                return false;
            }
            if (Q1_MO_txtPaymentReleasedDate.Value.Trim().Length > 0)
            {
                DateTime Sdate;
                string dformat = "dd/MM/yyyy";

                string ddDate = Q1_MO_txtPaymentReleasedDate.Value.Trim();
                if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Payment Released Date format is wrong.');", true);
                    return false;
                }

                DateTime curDate;
                string cDate = DateTime.Now.ToString(dformat);
                if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                {
                }
                if (Sdate > curDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Payment Released Date should be less than or equal to current date.');", true);
                    return false;
                }
            }

            if (Q1_MO_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP2"))
        {

            if (Q2_MO_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Status.');", true);
                return false;
            }

            double result = 0;
            if (Q2_MO_txtApprovedAmount.Text.Trim().Length > 0)
            {
                if (!double.TryParse(Q2_MO_txtApprovedAmount.Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount in numbers.');", true);
                    return false;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount.');", true);
                return false;
            }

            if (Q2_MO_txtPaymentReleasedDate.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Payment Released Date.');", true);
                return false;
            }
            if (Q2_MO_txtPaymentReleasedDate.Value.Trim().Length > 0)
            {
                DateTime Sdate;
                string dformat = "dd/MM/yyyy";

                string ddDate = Q2_MO_txtPaymentReleasedDate.Value.Trim();
                if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Payment Released Date format is wrong.');", true);
                    return false;
                }

                DateTime curDate;
                string cDate = DateTime.Now.ToString(dformat);
                if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                {
                }
                if (Sdate > curDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Payment Released Date should be less than or equal to current date.');", true);
                    return false;
                }
            }

            if (Q2_MO_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP3"))
        {

            if (Q3_MO_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Status.');", true);
                return false;
            }

            double result = 0;
            if (Q3_MO_txtApprovedAmount.Text.Trim().Length > 0)
            {
                if (!double.TryParse(Q3_MO_txtApprovedAmount.Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount in numbers.');", true);
                    return false;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount.');", true);
                return false;
            }

            if (Q3_MO_txtPaymentReleasedDate.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Payment Released Date.');", true);
                return false;
            }
            if (Q3_MO_txtPaymentReleasedDate.Value.Trim().Length > 0)
            {
                DateTime Sdate;
                string dformat = "dd/MM/yyyy";

                string ddDate = Q3_MO_txtPaymentReleasedDate.Value.Trim();
                if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Payment Released Date format is wrong.');", true);
                    return false;
                }

                DateTime curDate;
                string cDate = DateTime.Now.ToString(dformat);
                if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                {
                }
                if (Sdate > curDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Payment Released Date should be less than or equal to current date.');", true);
                    return false;
                }
            }

            if (Q3_MO_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }
        else if (quarter.Equals("FOLLOWUP4"))
        {

            if (Q4_MO_ddlStatus.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Status.');", true);
                return false;
            }

            double result = 0;
            if (Q4_MO_txtApprovedAmount.Text.Trim().Length > 0)
            {
                if (!double.TryParse(Q4_MO_txtApprovedAmount.Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount in numbers.');", true);
                    return false;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Approved Amount.');", true);
                return false;
            }

            if (Q4_MO_txtPaymentReleasedDate.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Payment Released Date.');", true);
                return false;
            }
            if (Q4_MO_txtPaymentReleasedDate.Value.Trim().Length > 0)
            {
                DateTime Sdate;
                string dformat = "dd/MM/yyyy";

                string ddDate = Q4_MO_txtPaymentReleasedDate.Value.Trim();
                if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Payment Released Date format is wrong.');", true);
                    return false;
                }

                DateTime curDate;
                string cDate = DateTime.Now.ToString(dformat);
                if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                {
                }
                if (Sdate > curDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Payment Released Date should be less than or equal to current date.');", true);
                    return false;
                }
            }

            if (Q4_MO_txtRemarks.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Remarks.');", true);
                return false;
            }
        }

        return true;
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            string current_Quarter =  userrole.ToLower().ToString().Equals("highend dmo") ?  ViewState["CURRENT_QUARTER"].ToString() : ViewState["QUARTER"].ToString();
            string dmoStatus = string.Empty;
            string dcmoStatus = string.Empty;
            string pmStatus = string.Empty;
            string moStatus = string.Empty;

            if (current_Quarter.Equals("FOLLOWUP1"))
            {
                dmoStatus = hidQ1_dmoStatus.Value.Trim().ToString();
                dcmoStatus = hidQ1_dcmoStatus.Value.Trim().ToString();
                pmStatus = hidQ1_pmStatus.Value.Trim().ToString();
                moStatus = hidQ1_moStatus.Value.Trim().ToString();
            }
            if (current_Quarter.Equals("FOLLOWUP2"))
            {
                dmoStatus = hidQ2_dmoStatus.Value.Trim().ToString();
                dcmoStatus = hidQ2_dcmoStatus.Value.Trim().ToString();
                pmStatus = hidQ2_pmStatus.Value.Trim().ToString();
                moStatus = hidQ2_moStatus.Value.Trim().ToString();
            }
            if (current_Quarter.Equals("FOLLOWUP3"))
            {
                dmoStatus = hidQ3_dmoStatus.Value.Trim().ToString();
                dcmoStatus = hidQ3_dcmoStatus.Value.Trim().ToString();
                pmStatus = hidQ3_pmStatus.Value.Trim().ToString();
                moStatus = hidQ3_moStatus.Value.Trim().ToString();
            }
            if (current_Quarter.Equals("FOLLOWUP4"))
            {
                dmoStatus = hidQ4_dmoStatus.Value.Trim().ToString();
                dcmoStatus = hidQ4_dcmoStatus.Value.Trim().ToString();
                pmStatus = hidQ4_pmStatus.Value.Trim().ToString();
                moStatus = hidQ4_moStatus.Value.Trim().ToString();
            }

            if (userrole.ToLower().ToString().Equals("highend dmo"))
            {
                if (String.IsNullOrEmpty(dmoStatus))
                {
                    saveData(current_Quarter);
                }
                else if (!String.IsNullOrEmpty(dmoStatus) && !String.IsNullOrEmpty(dcmoStatus) && dcmoStatus.ToLower().Equals("no"))
                {
                    saveData(current_Quarter);
                }
            }
            //else if (userrole.ToLower().ToString().Equals("highend uiic project manager"))
            //{
            //    if (!String.IsNullOrEmpty(dmoStatus) && String.IsNullOrEmpty(pmStatus) && String.IsNullOrEmpty(moStatus))
            //    {
            //        saveDataByUiicPM(current_Quarter);
            //    }
            //}
            else if (userrole.ToLower().ToString().Equals("highend dcmo"))
            {
                if (!String.IsNullOrEmpty(dmoStatus) && String.IsNullOrEmpty(dcmoStatus) && String.IsNullOrEmpty(moStatus))
                {
                    saveDataByDCMO(current_Quarter);
                }
            }
            else if (userrole.ToLower().ToString().Equals("highend mo"))
            {
                if (!String.IsNullOrEmpty(dmoStatus) && !String.IsNullOrEmpty(dcmoStatus) && dcmoStatus.ToLower().Equals("yes"))
                {
                    saveDataByMO(current_Quarter);
                }                
            }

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

    private string[] UploadDocumentFile(FileUpload[] FileUploadDoc, string reffno, string documentType)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[5];
        string strFilename = string.Empty;
      
        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                string SaveLocation = fBAL.getUploadPath("PREAUTH");
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                if (reffno.Length < 3)
                {
                    reffno = hidRefno.Value;
                }

                string hid = "1";
                Int64 num = 0;
                if (ViewState["HID"] != null && Int64.TryParse(ViewState["HID"].ToString(), out num))
                {
                    hid = (num + 1).ToString();
                }

                strFilename = reffno + "_" + hid + "_" + documentType + "_" + strFilename;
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

    private string[] UploadDocumentVideo(FileUpload[] FileUploadDoc, string reffno, string documentType)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[5];
        string strFilename = string.Empty;

        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                string SaveLocation = fBAL.getUploadPath("PREAUTH");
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
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }
                if ((FileUploadDoc[i].PostedFile.ContentLength > 0) && (FileUploadDoc[i].PostedFile.ContentLength < VideoUploadFileMaxSize))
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

    protected void saveData(string quarter)
    {
        objHighEndFollowupBO = new HighEndFollowupBO();
        objHighEndBAL = new HighEndBAL();
        objMasterTypeBAL = new MasterTypeBAL();
        objHelperBAL = new HelperBAL();

        string Remark1 = "";
        string Remark2 = "";
        string Remark3 = "";
        string Remark4 = "";
        string Remark5 = "";

        string[] ArrFileNames = new string[5];
        string[] ArrVideoNames = new string[2];
        string refnoprefix = "";
        string mastertypedata = "POLYN";

        string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        string tpacode = ViewState["DP_PayerCode"] != null ? ViewState["DP_PayerCode"].ToString() : string.Empty;
        try
        {
            if (!String.IsNullOrEmpty(tpacode))
            {
                if (FinalValidation(quarter))
                {
                    refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet(mastertypedata, tpacode);
                    if (refnoprefix.Length <= 10)
                    {
                        if (!objHelperBAL.CheckBlackList(refnoprefix))
                        {
                            if (!String.IsNullOrEmpty(refno))
                            {
                                DataTable dtFiles = null;

                                #region "QUARTER1"                               
                                if (quarter.Equals("FOLLOWUP1"))
                                {
                                    string Remarks_Q1 = Q1_txtRemarks.Text.Trim();
                                    if (Remarks_Q1.Length > 500)
                                    {
                                        Remarks_Q1 = Remarks_Q1.Substring(0, 500);
                                    }

                                    objHighEndFollowupBO.REFNO = refno;
                                    //objHighEndFollowupBO.HISTORYID = "1";
                                    objHighEndFollowupBO.TPACODE = tpacode;
                                    objHighEndFollowupBO.COMMITEERATE = hidCommitteePackageRate.Text;
                                    objHighEndFollowupBO.Q1_REMARKS = Remarks_Q1;
                                    objHighEndFollowupBO.CURRENT_QUARTER = "FOLLOWUP1";
                                    objHighEndFollowupBO.Q1_SUBMITTED_STATUS = "SUBMITTED";
                                    objHighEndFollowupBO.Q1_SUBMITTED_BY = Session["userid"].ToString();

                                    string vistitdate = Q1_txtVisitDate.Value.Trim() + " " + Q1_ddlhour.SelectedValue + ":" + Q1_TxtMin.Text.Trim() + " " + Q1_ddlampm.SelectedItem.Text;
                                    objHighEndFollowupBO.QUARTER1_VISIT_DATE = vistitdate;
                                    objHighEndFollowupBO.QUARTER1_REQUESTED_AMOUNT = !String.IsNullOrEmpty(Q1_txtRequestedAmount.Text.Trim()) ? Q1_txtRequestedAmount.Text.Trim() : "0";
                                    objHighEndFollowupBO.QUARTER1_DISCHARGE_TYPE = Q1_ddlDischargetype.SelectedIndex > 0 ? Q1_ddlDischargetype.SelectedItem.ToString() : string.Empty;

                                    hidRefno.Value = refno;
                                    FileUpload[] FileUploadDoc = new FileUpload[5] { Q1_fupUploadFiles1, Q1_fupUploadFiles2, Q1_fupUploadFiles3, Q1_fupUploadFiles4, Q1_fupUploadFiles5 };
                                    ArrFileNames = UploadDocumentFile(FileUploadDoc, refno, "HFF_F1");
                                    if (Convert.ToString(ArrFileNames[0]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = Convert.ToString(ArrFileNames[0]);
                                    }
                                    else if (Q1_LBFile1.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = Q1_LBFile1.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[1]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = Convert.ToString(ArrFileNames[1]);
                                    }
                                    else if (Q1_LBFile2.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = Q1_LBFile2.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = "";
                                    }


                                    if (Convert.ToString(ArrFileNames[2]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = Convert.ToString(ArrFileNames[2]);
                                    }
                                    else if (Q1_LBFile3.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = Q1_LBFile3.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[3]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = Convert.ToString(ArrFileNames[3]);
                                    }
                                    else if (Q1_LBFile4.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = Q1_LBFile4.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[4]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = Convert.ToString(ArrFileNames[4]);
                                    }
                                    else if (Q1_LBFile5.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = Q1_LBFile5.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = "";
                                    }

                                    Remark1 = Q1_txtUploadFilesRemarks1.Text.Trim();
                                    if (Remark1.Length > 500)
                                    {
                                        Remark1 = Remark1.Substring(0, 500);
                                    }
                                    Remark2 = Q1_txtUploadFilesRemarks2.Text.Trim();
                                    if (Remark2.Length > 500)
                                    {
                                        Remark2 = Remark2.Substring(0, 500);
                                    }
                                    Remark3 = Q1_txtUploadFilesRemarks3.Text.Trim();
                                    if (Remark3.Length > 500)
                                    {
                                        Remark3 = Remark3.Substring(0, 500);
                                    }
                                    Remark4 = Q1_txtUploadFilesRemarks4.Text.Trim();
                                    if (Remark4.Length > 500)
                                    {
                                        Remark4 = Remark4.Substring(0, 500);
                                    }
                                    Remark5 = Q1_txtUploadFilesRemarks5.Text.Trim();
                                    if (Remark5.Length > 500)
                                    {
                                        Remark5 = Remark5.Substring(0, 500);
                                    }

                                    objHighEndFollowupBO.Q1_UPLOAD_FILE1_REMARKS = Remark1;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE2_REMARKS = Remark2;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE3_REMARKS = Remark3;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE4_REMARKS = Remark4;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE5_REMARKS = Remark5;


                                    FileUpload[] FileUploadVideo = new FileUpload[2] { Q1_FileVideo1, Q1_FileVideo2 };
                                    ArrVideoNames = UploadDocumentVideo(FileUploadVideo, refno, "HFV_Q1");
                                    if (Convert.ToString(ArrVideoNames[0]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = Convert.ToString(ArrVideoNames[0]);
                                    }
                                    else if (Q1_lblFileVideo1.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = Q1_lblFileVideo1.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = "";
                                    }

                                    if (Convert.ToString(ArrVideoNames[1]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = Convert.ToString(ArrVideoNames[1]);
                                    }
                                    else if (Q1_lblFileVideo2.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = Q1_lblFileVideo2.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = "";
                                    }

                                    Remark1 = Q1_txtVideoRemarks1.Value.Trim();
                                    if (Remark1.Length > 500)
                                    {
                                        Remark1 = Remark1.Substring(0, 500);
                                    }
                                    Remark2 = Q1_txtVideoRemarks2.Value.Trim();
                                    if (Remark2.Length > 500)
                                    {
                                        Remark2 = Remark2.Substring(0, 500);
                                    }
                                    objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1_REMARKS = Remark1;
                                    objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2_REMARKS = Remark2;

                                    dtFiles = saveGrid_Files(refno, "HF1", GVFollowup1);
                                }
                                #endregion
                                
                                #region "QUARTER2"                               
                                if (quarter.Equals("FOLLOWUP2"))
                                {
                                    string Remarks_Q2 = Q2_txtRemarks.Text.Trim();
                                    if (Remarks_Q2.Length > 500)
                                    {
                                        Remarks_Q2 = Remarks_Q2.Substring(0, 500);
                                    }

                                    objHighEndFollowupBO.REFNO = refno;
                                    objHighEndFollowupBO.TPACODE = tpacode;
                                    objHighEndFollowupBO.COMMITEERATE = hidCommitteePackageRate.Text;
                                    objHighEndFollowupBO.CURRENT_QUARTER = "FOLLOWUP2";
                                    objHighEndFollowupBO.Q1_REMARKS = Remarks_Q2;
                                    objHighEndFollowupBO.Q1_SUBMITTED_STATUS = "SUBMITTED";
                                    objHighEndFollowupBO.Q1_SUBMITTED_BY = Session["userid"].ToString();

                                    string vistitdate = Q2_txtVisitDate.Value.Trim() + " " + Q2_ddlhour.SelectedValue + ":" + Q2_TxtMin.Text.Trim() + " " + Q2_ddlampm.SelectedItem.Text;
                                    objHighEndFollowupBO.QUARTER1_VISIT_DATE = vistitdate;
                                    objHighEndFollowupBO.QUARTER1_REQUESTED_AMOUNT = !String.IsNullOrEmpty(Q2_txtRequestedAmount.Text.Trim()) ? Q2_txtRequestedAmount.Text.Trim() : "0";
                                    objHighEndFollowupBO.QUARTER1_DISCHARGE_TYPE = Q2_ddlDischargetype.SelectedIndex > 0 ? Q2_ddlDischargetype.SelectedItem.ToString() : string.Empty;

                                    hidRefno.Value = refno;
                                    FileUpload[] FileUploadDoc = new FileUpload[5] { Q2_fupUploadFiles1, Q2_fupUploadFiles2, Q2_fupUploadFiles3, Q2_fupUploadFiles4, Q2_fupUploadFiles5 };
                                    ArrFileNames = UploadDocumentFile(FileUploadDoc, refno, "HFF_F2");
                                    if (Convert.ToString(ArrFileNames[0]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = Convert.ToString(ArrFileNames[0]);
                                    }
                                    else if (Q2_LBFile1.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = Q2_LBFile1.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[1]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = Convert.ToString(ArrFileNames[1]);
                                    }
                                    else if (Q2_LBFile2.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = Q2_LBFile2.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = "";
                                    }


                                    if (Convert.ToString(ArrFileNames[2]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = Convert.ToString(ArrFileNames[2]);
                                    }
                                    else if (Q2_LBFile3.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = Q2_LBFile3.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[3]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = Convert.ToString(ArrFileNames[3]);
                                    }
                                    else if (Q2_LBFile4.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = Q2_LBFile4.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[4]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = Convert.ToString(ArrFileNames[4]);
                                    }
                                    else if (Q2_LBFile5.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = Q2_LBFile5.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = "";
                                    }

                                    Remark1 = Q2_txtUploadFilesRemarks1.Text.Trim();
                                    if (Remark1.Length > 500)
                                    {
                                        Remark1 = Remark1.Substring(0, 500);
                                    }
                                    Remark2 = Q2_txtUploadFilesRemarks2.Text.Trim();
                                    if (Remark2.Length > 500)
                                    {
                                        Remark2 = Remark2.Substring(0, 500);
                                    }
                                    Remark3 = Q2_txtUploadFilesRemarks3.Text.Trim();
                                    if (Remark3.Length > 500)
                                    {
                                        Remark3 = Remark3.Substring(0, 500);
                                    }
                                    Remark4 = Q2_txtUploadFilesRemarks4.Text.Trim();
                                    if (Remark4.Length > 500)
                                    {
                                        Remark4 = Remark4.Substring(0, 500);
                                    }
                                    Remark5 = Q2_txtUploadFilesRemarks5.Text.Trim();
                                    if (Remark5.Length > 500)
                                    {
                                        Remark5 = Remark5.Substring(0, 500);
                                    }

                                    objHighEndFollowupBO.Q1_UPLOAD_FILE1_REMARKS = Remark1;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE2_REMARKS = Remark2;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE3_REMARKS = Remark3;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE4_REMARKS = Remark4;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE5_REMARKS = Remark5;


                                    FileUpload[] FileUploadVideo = new FileUpload[2] { Q2_FileVideo1, Q2_FileVideo2 };
                                    ArrVideoNames = UploadDocumentVideo(FileUploadVideo, refno, "HFV_Q1");
                                    if (Convert.ToString(ArrVideoNames[0]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = Convert.ToString(ArrVideoNames[0]);
                                    }
                                    else if (Q2_lblFileVideo1.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = Q2_lblFileVideo1.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = "";
                                    }

                                    if (Convert.ToString(ArrVideoNames[1]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = Convert.ToString(ArrVideoNames[1]);
                                    }
                                    else if (Q2_lblFileVideo2.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = Q2_lblFileVideo2.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = "";
                                    }


                                    Remark1 = Q2_txtVideoRemarks1.Value.Trim();
                                    if (Remark1.Length > 500)
                                    {
                                        Remark1 = Remark1.Substring(0, 500);
                                    }
                                    Remark2 = Q2_txtVideoRemarks2.Value.Trim();
                                    if (Remark2.Length > 500)
                                    {
                                        Remark2 = Remark2.Substring(0, 500);
                                    }
                                    objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1_REMARKS = Remark1;
                                    objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2_REMARKS = Remark2;

                                    dtFiles = saveGrid_Files(refno, "HF2", GVFollowup2);
                                }
                                #endregion

                                #region "QUARTER3"                               
                                if (quarter.Equals("FOLLOWUP3"))
                                {
                                    string Remarks_Q3 = Q3_txtRemarks.Text.Trim();
                                    if (Remarks_Q3.Length > 500)
                                    {
                                        Remarks_Q3 = Remarks_Q3.Substring(0, 500);
                                    }

                                    objHighEndFollowupBO.REFNO = refno;
                                    objHighEndFollowupBO.TPACODE = tpacode;
                                    objHighEndFollowupBO.COMMITEERATE = hidCommitteePackageRate.Text;
                                    objHighEndFollowupBO.CURRENT_QUARTER = "FOLLOWUP3";
                                    objHighEndFollowupBO.Q1_REMARKS = Remarks_Q3;
                                    objHighEndFollowupBO.Q1_SUBMITTED_STATUS = "SUBMITTED";
                                    objHighEndFollowupBO.Q1_SUBMITTED_BY = Session["userid"].ToString();

                                    string vistitdate = Q3_txtVisitDate.Value.Trim() + " " + Q3_ddlhour.SelectedValue + ":" + Q3_TxtMin.Text.Trim() + " " + Q3_ddlampm.SelectedItem.Text;
                                    objHighEndFollowupBO.QUARTER1_VISIT_DATE = vistitdate;
                                    objHighEndFollowupBO.QUARTER1_REQUESTED_AMOUNT = !String.IsNullOrEmpty(Q3_txtRequestedAmount.Text.Trim()) ? Q3_txtRequestedAmount.Text.Trim() : "0";
                                    objHighEndFollowupBO.QUARTER1_DISCHARGE_TYPE = Q3_ddlDischargetype.SelectedIndex > 0 ? Q3_ddlDischargetype.SelectedItem.ToString() : string.Empty;

                                    hidRefno.Value = refno;
                                    FileUpload[] FileUploadDoc = new FileUpload[5] { Q3_fupUploadFiles1, Q3_fupUploadFiles2, Q3_fupUploadFiles3, Q3_fupUploadFiles4, Q3_fupUploadFiles5 };
                                    ArrFileNames = UploadDocumentFile(FileUploadDoc, refno, "HFF_F3");
                                    if (Convert.ToString(ArrFileNames[0]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = Convert.ToString(ArrFileNames[0]);
                                    }
                                    else if (Q3_LBFile1.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = Q3_LBFile1.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[1]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = Convert.ToString(ArrFileNames[1]);
                                    }
                                    else if (Q3_LBFile2.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = Q3_LBFile2.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = "";
                                    }


                                    if (Convert.ToString(ArrFileNames[2]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = Convert.ToString(ArrFileNames[2]);
                                    }
                                    else if (Q3_LBFile3.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = Q3_LBFile3.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[3]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = Convert.ToString(ArrFileNames[3]);
                                    }
                                    else if (Q3_LBFile4.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = Q3_LBFile4.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[4]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = Convert.ToString(ArrFileNames[4]);
                                    }
                                    else if (Q3_LBFile5.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = Q3_LBFile5.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = "";
                                    }

                                    Remark1 = Q3_txtUploadFilesRemarks1.Text.Trim();
                                    if (Remark1.Length > 500)
                                    {
                                        Remark1 = Remark1.Substring(0, 500);
                                    }
                                    Remark2 = Q3_txtUploadFilesRemarks2.Text.Trim();
                                    if (Remark2.Length > 500)
                                    {
                                        Remark2 = Remark2.Substring(0, 500);
                                    }
                                    Remark3 = Q3_txtUploadFilesRemarks3.Text.Trim();
                                    if (Remark3.Length > 500)
                                    {
                                        Remark3 = Remark3.Substring(0, 500);
                                    }
                                    Remark4 = Q3_txtUploadFilesRemarks4.Text.Trim();
                                    if (Remark4.Length > 500)
                                    {
                                        Remark4 = Remark4.Substring(0, 500);
                                    }
                                    Remark5 = Q3_txtUploadFilesRemarks5.Text.Trim();
                                    if (Remark5.Length > 500)
                                    {
                                        Remark5 = Remark5.Substring(0, 500);
                                    }

                                    objHighEndFollowupBO.Q1_UPLOAD_FILE1_REMARKS = Remark1;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE2_REMARKS = Remark2;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE3_REMARKS = Remark3;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE4_REMARKS = Remark4;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE5_REMARKS = Remark5;


                                    FileUpload[] FileUploadVideo = new FileUpload[2] { Q3_FileVideo1, Q3_FileVideo2 };
                                    ArrVideoNames = UploadDocumentVideo(FileUploadVideo, refno, "HFV_Q1");
                                    if (Convert.ToString(ArrVideoNames[0]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = Convert.ToString(ArrVideoNames[0]);
                                    }
                                    else if (Q3_lblFileVideo1.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = Q3_lblFileVideo1.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = "";
                                    }

                                    if (Convert.ToString(ArrVideoNames[1]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = Convert.ToString(ArrVideoNames[1]);
                                    }
                                    else if (Q3_lblFileVideo2.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = Q3_lblFileVideo2.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = "";
                                    }


                                    Remark1 = Q3_txtVideoRemarks1.Value.Trim();
                                    if (Remark1.Length > 500)
                                    {
                                        Remark1 = Remark1.Substring(0, 500);
                                    }
                                    Remark2 = Q3_txtVideoRemarks2.Value.Trim();
                                    if (Remark2.Length > 500)
                                    {
                                        Remark2 = Remark2.Substring(0, 500);
                                    }
                                    objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1_REMARKS = Remark1;
                                    objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2_REMARKS = Remark2;

                                    dtFiles = saveGrid_Files(refno, "HF3", GVFollowup3);
                                }
                                #endregion

                                #region "QUARTER4"                               
                                if (quarter.Equals("FOLLOWUP4"))
                                {
                                    string Remarks_Q4 = Q4_txtRemarks.Text.Trim();
                                    if (Remarks_Q4.Length > 500)
                                    {
                                        Remarks_Q4 = Remarks_Q4.Substring(0, 500);
                                    }

                                    objHighEndFollowupBO.REFNO = refno;
                                    objHighEndFollowupBO.TPACODE = tpacode;
                                    objHighEndFollowupBO.COMMITEERATE = hidCommitteePackageRate.Text;
                                    objHighEndFollowupBO.CURRENT_QUARTER = "FOLLOWUP4";
                                    objHighEndFollowupBO.Q1_REMARKS = Remarks_Q4;
                                    objHighEndFollowupBO.Q1_SUBMITTED_STATUS = "SUBMITTED";
                                    objHighEndFollowupBO.Q1_SUBMITTED_BY = Session["userid"].ToString();

                                    string vistitdate = Q4_txtVisitDate.Value.Trim() + " " + Q4_ddlhour.SelectedValue + ":" + Q4_TxtMin.Text.Trim() + " " + Q4_ddlampm.SelectedItem.Text;
                                    objHighEndFollowupBO.QUARTER1_VISIT_DATE = vistitdate;
                                    objHighEndFollowupBO.QUARTER1_REQUESTED_AMOUNT = !String.IsNullOrEmpty(Q4_txtRequestedAmount.Text.Trim()) ? Q4_txtRequestedAmount.Text.Trim() : "0";
                                    objHighEndFollowupBO.QUARTER1_DISCHARGE_TYPE = Q4_ddlDischargetype.SelectedIndex > 0 ? Q4_ddlDischargetype.SelectedItem.ToString() : string.Empty;

                                    hidRefno.Value = refno;
                                    FileUpload[] FileUploadDoc = new FileUpload[5] { Q4_fupUploadFiles1, Q4_fupUploadFiles2, Q4_fupUploadFiles3, Q4_fupUploadFiles4, Q4_fupUploadFiles5 };
                                    ArrFileNames = UploadDocumentFile(FileUploadDoc, refno, "HFF_F4");
                                    if (Convert.ToString(ArrFileNames[0]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = Convert.ToString(ArrFileNames[0]);
                                    }
                                    else if (Q4_LBFile1.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = Q4_LBFile1.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE1 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[1]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = Convert.ToString(ArrFileNames[1]);
                                    }
                                    else if (Q4_LBFile2.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = Q4_LBFile2.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE2 = "";
                                    }


                                    if (Convert.ToString(ArrFileNames[2]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = Convert.ToString(ArrFileNames[2]);
                                    }
                                    else if (Q4_LBFile3.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = Q4_LBFile3.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE3 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[3]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = Convert.ToString(ArrFileNames[3]);
                                    }
                                    else if (Q4_LBFile4.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = Q4_LBFile4.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE4 = "";
                                    }

                                    if (Convert.ToString(ArrFileNames[4]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = Convert.ToString(ArrFileNames[4]);
                                    }
                                    else if (Q4_LBFile5.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = Q4_LBFile5.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_FILE5 = "";
                                    }

                                    Remark1 = Q4_txtUploadFilesRemarks1.Text.Trim();
                                    if (Remark1.Length > 500)
                                    {
                                        Remark1 = Remark1.Substring(0, 500);
                                    }
                                    Remark2 = Q4_txtUploadFilesRemarks2.Text.Trim();
                                    if (Remark2.Length > 500)
                                    {
                                        Remark2 = Remark2.Substring(0, 500);
                                    }
                                    Remark3 = Q4_txtUploadFilesRemarks3.Text.Trim();
                                    if (Remark3.Length > 500)
                                    {
                                        Remark3 = Remark3.Substring(0, 500);
                                    }
                                    Remark4 = Q4_txtUploadFilesRemarks4.Text.Trim();
                                    if (Remark4.Length > 500)
                                    {
                                        Remark4 = Remark4.Substring(0, 500);
                                    }
                                    Remark5 = Q4_txtUploadFilesRemarks5.Text.Trim();
                                    if (Remark5.Length > 500)
                                    {
                                        Remark5 = Remark5.Substring(0, 500);
                                    }

                                    objHighEndFollowupBO.Q1_UPLOAD_FILE1_REMARKS = Remark1;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE2_REMARKS = Remark2;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE3_REMARKS = Remark3;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE4_REMARKS = Remark4;
                                    objHighEndFollowupBO.Q1_UPLOAD_FILE5_REMARKS = Remark5;


                                    FileUpload[] FileUploadVideo = new FileUpload[2] { Q4_FileVideo1, Q4_FileVideo2 };
                                    ArrVideoNames = UploadDocumentVideo(FileUploadVideo, refno, "HFV_Q1");
                                    if (Convert.ToString(ArrVideoNames[0]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = Convert.ToString(ArrVideoNames[0]);
                                    }
                                    else if (Q4_lblFileVideo1.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = Q4_lblFileVideo1.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1 = "";
                                    }

                                    if (Convert.ToString(ArrVideoNames[1]) != null)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = Convert.ToString(ArrVideoNames[1]);
                                    }
                                    else if (Q4_lblFileVideo2.Text.Length > 0)
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = Q4_lblFileVideo2.Text.Trim();
                                    }
                                    else
                                    {
                                        objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2 = "";
                                    }


                                    Remark1 = Q4_txtVideoRemarks1.Value.Trim();
                                    if (Remark1.Length > 500)
                                    {
                                        Remark1 = Remark1.Substring(0, 500);
                                    }
                                    Remark2 = Q4_txtVideoRemarks2.Value.Trim();
                                    if (Remark2.Length > 500)
                                    {
                                        Remark2 = Remark2.Substring(0, 500);
                                    }
                                    objHighEndFollowupBO.Q1_UPLOAD_VIDEDO1_REMARKS = Remark1;
                                    objHighEndFollowupBO.Q1_UPLOAD_VIDEDO2_REMARKS = Remark2;

                                    dtFiles = saveGrid_Files(refno, "HF4", GVFollowup4);
                                }
                                #endregion
             

                                string refid = objHighEndBAL.SaveHighEndFollowup(objHighEndFollowupBO, refnoprefix, dtFiles);

                                if (!String.IsNullOrEmpty(refid))
                                {
                                    Session["msg"] = "HighEnd Followup Info. Has Been Submitted For RefNo: " + refid + ".";
                                }
                                else
                                {
                                    Session["msg"] = "HighEnd Followup Info. not updated.";
                                }
                            }
                            else
                            {
                                Session["msg"] = "HighEnd Followup cannot be saved now, please try after some time";
                            }
                            Response.Redirect("HighEndFollowupInbox.aspx");
                        }

                        lblMessage.Text = "Please enter POLICY YEAR NUMBER PREFIX master without special characters.";
                        return;
                    }
                    lblMessage.Text = "POLICY YEAR NUMBER PREFIX should be less than or equal to 10 characters ";
                }
            }
            else
            {
                lblMessage.Text = "Invalid Case";
            }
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

    private void saveDataByUiicPM(string quarter)
    {
        try
        {
            string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            objHighEndFollowupBO = new HighEndFollowupBO();
            objHighEndBAL = new HighEndBAL();

            if (FinalValidationByUiicPM(quarter))
            {
                if (!String.IsNullOrEmpty(refno))
                {
                    if (quarter.Equals("FOLLOWUP1"))
                    {
                        string Remark1 = Q1_Uiic_PM_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_UIIC_PM_STATUS = Q1_Uiic_PM_ddlStatus.SelectedIndex > 0 ? Q1_Uiic_PM_ddlStatus.SelectedItem.Text.ToString() : string.Empty;
                        objHighEndFollowupBO.Q1_UIIC_PM_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_UIIC_PM_BY = Session["userid"].ToString();
                    }
                    else if (quarter.Equals("FOLLOWUP2"))
                    {
                        string Remark1 = Q2_Uiic_PM_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_UIIC_PM_STATUS = Q2_Uiic_PM_ddlStatus.SelectedIndex > 0 ? Q2_Uiic_PM_ddlStatus.SelectedItem.Text.ToString() : string.Empty;
                        objHighEndFollowupBO.Q1_UIIC_PM_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_UIIC_PM_BY = Session["userid"].ToString();
                    }
                    else if (quarter.Equals("FOLLOWUP3"))
                    {
                        string Remark1 = Q3_Uiic_PM_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_UIIC_PM_STATUS = Q3_Uiic_PM_ddlStatus.SelectedIndex > 0 ? Q3_Uiic_PM_ddlStatus.SelectedItem.Text.ToString() : string.Empty;
                        objHighEndFollowupBO.Q1_UIIC_PM_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_UIIC_PM_BY = Session["userid"].ToString();
                    }
                    else if (quarter.Equals("FOLLOWUP4"))
                    {
                        string Remark1 = Q4_Uiic_PM_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_UIIC_PM_STATUS = Q4_Uiic_PM_ddlStatus.SelectedIndex > 0 ? Q4_Uiic_PM_ddlStatus.SelectedItem.Text.ToString() : string.Empty;
                        objHighEndFollowupBO.Q1_UIIC_PM_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_UIIC_PM_BY = Session["userid"].ToString();
                    }

                    objHighEndBAL.SaveHighEndFollowupByUiicPM(Session["userrole"].ToString(), objHighEndFollowupBO);
                    Session["msg"] = "HighEnd Followup Info. Has Been Submitted For RefNo: " + refno + ".";
                    Response.Redirect("HighEndFollowupInbox.aspx");
                }
            }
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

    private void saveDataByDCMO(string quarter)
    {
        try
        {

            string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            objHighEndFollowupBO = new HighEndFollowupBO();
            objHighEndBAL = new HighEndBAL();

            if (FinalValidationByDCMO(quarter))
            {
                if (!String.IsNullOrEmpty(refno))
                {
                    if (quarter.Equals("FOLLOWUP1"))
                    {
                        string Remark1 = Q1_DCMO_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_DCMO_STATUS = Q1_DCMO_ddlStatus.SelectedIndex > 0 ? Q1_DCMO_ddlStatus.SelectedItem.Text.ToString() : string.Empty;
                        objHighEndFollowupBO.Q1_DCMO_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_DCMO_BY = Session["userid"].ToString();
                    }
                    else if (quarter.Equals("FOLLOWUP2"))
                    {
                        string Remark1 = Q2_DCMO_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_DCMO_STATUS = Q2_DCMO_ddlStatus.SelectedIndex > 0 ? Q2_DCMO_ddlStatus.SelectedItem.Text.ToString() : string.Empty;
                        objHighEndFollowupBO.Q1_DCMO_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_DCMO_BY = Session["userid"].ToString();
                    }
                    else if (quarter.Equals("FOLLOWUP3"))
                    {
                        string Remark1 = Q3_DCMO_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_DCMO_STATUS = Q3_DCMO_ddlStatus.SelectedIndex > 0 ? Q3_DCMO_ddlStatus.SelectedItem.Text.ToString() : string.Empty;
                        objHighEndFollowupBO.Q1_DCMO_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_DCMO_BY = Session["userid"].ToString();
                    }
                    else if (quarter.Equals("FOLLOWUP4"))
                    {
                        string Remark1 = Q4_DCMO_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_DCMO_STATUS = Q4_DCMO_ddlStatus.SelectedIndex > 0 ? Q4_DCMO_ddlStatus.SelectedItem.Text.ToString() : string.Empty;
                        objHighEndFollowupBO.Q1_DCMO_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_DCMO_BY = Session["userid"].ToString();
                    }

                    objHighEndBAL.SaveHighEndFollowupByDCMO(Session["userrole"].ToString(), objHighEndFollowupBO);
                    Session["msg"] = "HighEnd Followup Info. Has Been Submitted For RefNo: " + refno + ".";
                    Response.Redirect("HighEndFollowupInbox.aspx");
                }
            }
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

    private void saveDataByMO(string quarter)
    {
        try
        {
            string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            objHighEndFollowupBO = new HighEndFollowupBO();
            objHighEndBAL = new HighEndBAL();

            if (FinalValidationByMO(quarter))
            {
                if (!String.IsNullOrEmpty(refno))
                {
                    if (quarter.Equals("FOLLOWUP1"))
                    {
                        string Remark1 = Q1_MO_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_MO_STATUS = Q1_MO_ddlStatus.SelectedIndex > 0 ? Q1_MO_ddlStatus.SelectedItem.Text.ToString() : string.Empty; ;
                        objHighEndFollowupBO.Q1_MO_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_MO_APPROVED_AMOUNT = !String.IsNullOrEmpty(Q1_MO_txtApprovedAmount.Text.Trim()) ? Q1_MO_txtApprovedAmount.Text.Trim() : "0";
                        objHighEndFollowupBO.Q1_MO_PAYMENT_RELEASED_DATE = !String.IsNullOrEmpty(Q1_MO_txtPaymentReleasedDate.Value.Trim()) ? Q1_MO_txtPaymentReleasedDate.Value.Trim() : string.Empty;
                        objHighEndFollowupBO.Q1_MO_BY = Session["userid"].ToString();
                    }
                    else if (quarter.Equals("FOLLOWUP2"))
                    {
                        string Remark1 = Q2_MO_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_MO_STATUS = Q2_MO_ddlStatus.SelectedIndex > 0 ? Q2_MO_ddlStatus.SelectedItem.Text.ToString() : string.Empty; ;
                        objHighEndFollowupBO.Q1_MO_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_MO_APPROVED_AMOUNT = !String.IsNullOrEmpty(Q2_MO_txtApprovedAmount.Text.Trim()) ? Q2_MO_txtApprovedAmount.Text.Trim() : "0";
                        objHighEndFollowupBO.Q1_MO_PAYMENT_RELEASED_DATE = !String.IsNullOrEmpty(Q2_MO_txtPaymentReleasedDate.Value.Trim()) ? Q2_MO_txtPaymentReleasedDate.Value.Trim() : string.Empty;
                        objHighEndFollowupBO.Q1_MO_BY = Session["userid"].ToString();
                    }
                    else if (quarter.Equals("FOLLOWUP3"))
                    {
                        string Remark1 = Q3_MO_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_MO_STATUS = Q3_MO_ddlStatus.SelectedIndex > 0 ? Q3_MO_ddlStatus.SelectedItem.Text.ToString() : string.Empty; ;
                        objHighEndFollowupBO.Q1_MO_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_MO_APPROVED_AMOUNT = !String.IsNullOrEmpty(Q3_MO_txtApprovedAmount.Text.Trim()) ? Q3_MO_txtApprovedAmount.Text.Trim() : "0";
                        objHighEndFollowupBO.Q1_MO_PAYMENT_RELEASED_DATE = !String.IsNullOrEmpty(Q3_MO_txtPaymentReleasedDate.Value.Trim()) ? Q3_MO_txtPaymentReleasedDate.Value.Trim() : string.Empty;
                        objHighEndFollowupBO.Q1_MO_BY = Session["userid"].ToString();
                    }
                    else if (quarter.Equals("FOLLOWUP4"))
                    {
                        string Remark1 = Q2_MO_txtRemarks.Text.Trim();
                        if (Remark1.Length > 500)
                        {
                            Remark1 = Remark1.Substring(0, 500);
                        }

                        objHighEndFollowupBO.REFNO = refno;
                        objHighEndFollowupBO.Q1_MO_STATUS = Q4_MO_ddlStatus.SelectedIndex > 0 ? Q4_MO_ddlStatus.SelectedItem.Text.ToString() : string.Empty; ;
                        objHighEndFollowupBO.Q1_MO_REMARKS = Remark1;
                        objHighEndFollowupBO.Q1_MO_APPROVED_AMOUNT = !String.IsNullOrEmpty(Q4_MO_txtApprovedAmount.Text.Trim()) ? Q4_MO_txtApprovedAmount.Text.Trim() : "0";
                        objHighEndFollowupBO.Q1_MO_PAYMENT_RELEASED_DATE = !String.IsNullOrEmpty(Q4_MO_txtPaymentReleasedDate.Value.Trim()) ? Q4_MO_txtPaymentReleasedDate.Value.Trim() : string.Empty;
                        objHighEndFollowupBO.Q1_MO_BY = Session["userid"].ToString();
                    }

                    objHighEndBAL.SaveHighEndFollowupByMO(Session["userrole"].ToString(), objHighEndFollowupBO);
                    Session["msg"] = "HighEnd Followup Info. Has Been Submitted For RefNo: " + refno + ".";
                    Response.Redirect("HighEndFollowupInbox.aspx");
                }
            }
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

    #region Investigation Document

    protected void fillGrid_Files(string refno)
    {
        try
        {
            string entitycode = ViewState["DP_PayerCode"] != null ? ViewState["DP_PayerCode"].ToString() : string.Empty;
                       
            DataTable dt = fBAL.GetInvestigationDocumentSetting(entitycode, "FOLLOWUP1", "HighEnd DMO", "ALL", "FILE", refno);
            td_grid_file_header1.Visible = dt.Rows.Count == 0 ? false : true;
            tr_fileupload_new1.Visible = true;
            GVFollowup1.DataSource = dt;
            GVFollowup1.DataBind();
                       
            dt = fBAL.GetInvestigationDocumentSetting(entitycode, "FOLLOWUP2", "HighEnd DMO", "ALL", "FILE", refno);
            td_grid_file_header2.Visible = dt.Rows.Count == 0 ? false : true;
            tr_fileupload_new2.Visible = true;
            GVFollowup2.DataSource = dt;
            GVFollowup2.DataBind();

            dt = fBAL.GetInvestigationDocumentSetting(entitycode, "FOLLOWUP3", "HighEnd DMO", "ALL", "FILE", refno);
            td_grid_file_header3.Visible = dt.Rows.Count == 0 ? false : true;
            tr_fileupload_new3.Visible = true;
            GVFollowup3.DataSource = dt;
            GVFollowup3.DataBind();

            dt = fBAL.GetInvestigationDocumentSetting(entitycode, "FOLLOWUP4", "HighEnd DMO", "ALL", "FILE", refno);
            td_grid_file_header4.Visible = dt.Rows.Count == 0 ? false : true;
            tr_fileupload_new4.Visible = true;
            GVFollowup4.DataSource = dt;
            GVFollowup4.DataBind();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("fillGrid_Files ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("fillGrid_Files ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GVFiles_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkUpload = e.Row.Cells[2].FindControl("lblDocument1") as LinkButton;
            ScriptManager.GetCurrent(this).RegisterPostBackControl(lnkUpload);
        }
    }


    protected void GVFiles_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblMandatory = (Label)e.Row.FindControl("lblDocumentMandatory");
                    HiddenField hidMandatory = (HiddenField)e.Row.FindControl("hidDocumentMandatory");
                    if (hidMandatory.Value == "Y")
                        lblMandatory.Text = "*";

                    CheckBox chkProc = (CheckBox)e.Row.FindControl("checkAvailable");
                    if (chkProc.ToolTip.ToString().Equals("1"))
                        chkProc.Checked = true;
                    else
                        chkProc.Checked = false;
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("GVFiles_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("GVFiles_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected DataTable saveGrid_Files(string refno, string followup, GridView gv)
    {
        string fileUploadModule = "PREAUTH";
        DataTable dtFiles = null;
        dtFiles = new DataTable();
        dtFiles.Columns.Add("AVAILABLE");
        dtFiles.Columns.Add("DOCUMENT1");
        dtFiles.Columns.Add("REMARKS");
        dtFiles.Columns.Add("INVESTIGATION_DOCUMENT_SETTING_ID", System.Type.GetType("System.Int64"));
        dtFiles.Columns.Add("ENTITYCODE");
        dtFiles.Columns.Add("MODULE");
        dtFiles.Columns.Add("USERROLE");
        dtFiles.Columns.Add("PROCEDURENAME");
        dtFiles.Columns.Add("FILETYPE");
        dtFiles.Columns.Add("ROWORDER", System.Type.GetType("System.Int32"));
        dtFiles.Columns.Add("SIZE_IN_BYTES", System.Type.GetType("System.Int64"));
        dtFiles.Columns.Add("DOCUMENT_TITLE");
        dtFiles.Columns.Add("DOCUMENT_DESCRIPTION");
        dtFiles.Columns.Add("MANDATORY");
        dtFiles.Columns.Add("ACTIVE");
        int hid = 0;

        foreach (GridViewRow row in gv.Rows)
        {
            Label lblDocTitle = ((Label)row.FindControl("lblDocumentTitle"));
            Label lblDocDesc = ((Label)row.FindControl("lblDocumentDescription"));
            HiddenField hidSize = ((HiddenField)row.FindControl("hidFileSize"));
            HiddenField hidFType = ((HiddenField)row.FindControl("hidFileType"));
            HiddenField hidOrder = ((HiddenField)row.FindControl("hidRowOrder"));
            HiddenField hidMandatory = ((HiddenField)row.FindControl("hidDocumentMandatory"));
            CheckBox chkAvail = (CheckBox)row.FindControl("checkAvailable");
            LinkButton lnkFile = ((LinkButton)row.FindControl("lblDocument1"));
            FileUpload fileDoc = ((FileUpload)row.FindControl("fbDocument1"));
            FileUpload[] gvFileUploadDoc = new FileUpload[1] { fileDoc };
            TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

            DataRow dr = dtFiles.NewRow();

            if (chkAvail.Checked == true)
                dr["AVAILABLE"] = "1";
            else
                dr["AVAILABLE"] = "0";

            string[] AFileNames = new string[1];
            string[] ArrLabelNames = new string[1];
            ArrLabelNames[0] = followup + "_" + lblDocTitle.Text.ToString() + "_" + (row.RowIndex + 1);
            Int32.TryParse(hidSize.Value.Trim(), out UploadFileMaxSize);

            Int32.TryParse(gv.DataKeys[row.RowIndex].Values[6].ToString(), out hid);

            AFileNames = fBAL.UploadFiles(fileUploadModule, UploadFileMaxSize, gvFileUploadDoc, ArrLabelNames, refno, (hid + 1).ToString());
            if (fileDoc.PostedFile.FileName.Length > 1)
            {
                dr["DOCUMENT1"] = AFileNames[0].ToString();
            }
            else
            {
                dr["DOCUMENT1"] = lnkFile.Text;
            }
            dr["REMARKS"] = TxtRem.Text;

            dr["INVESTIGATION_DOCUMENT_SETTING_ID"] = gv.DataKeys[row.RowIndex].Values[0].ToString();
            dr["ENTITYCODE"] = gv.DataKeys[row.RowIndex].Values[1].ToString();
            dr["MODULE"] = gv.DataKeys[row.RowIndex].Values[2].ToString();
            dr["USERROLE"] = gv.DataKeys[row.RowIndex].Values[3].ToString();
            dr["PROCEDURENAME"] = gv.DataKeys[row.RowIndex].Values[4].ToString();
            dr["FILETYPE"] = hidFType.Value.Trim();
            dr["ROWORDER"] = hidOrder.Value.Trim();
            dr["SIZE_IN_BYTES"] = hidSize.Value.Trim();
            dr["DOCUMENT_TITLE"] = lblDocTitle.Text.Trim();
            dr["DOCUMENT_DESCRIPTION"] = lblDocDesc.Text.Trim();
            dr["MANDATORY"] = hidMandatory.Value.Trim();
            dr["ACTIVE"] = gv.DataKeys[row.RowIndex].Values[5].ToString();

            dtFiles.Rows.Add(dr);
        }
        return dtFiles;
    }
    #endregion
}