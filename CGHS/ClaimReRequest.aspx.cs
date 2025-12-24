/*'**************************************************************************************************
'   File Name			: ClaimReRequest.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Claim Re-Request Page Details
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 25/02/2011           Bipin Kumar             Created
 * 27/07/2011           Shyjith.KV              Migrated to sqlserver
' **************************************************************************************************/

using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
//using com.healthsprint.hsint;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.Threading;

public partial class CGHS_ClaimReRequest : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ClaimsBAL objClaimsBAL = null;
    MemberBAL objMemberBal = null;
    HelperBAL objHelperBAL = null;
    string[] FileArr = new string[20];
    string[] FileVidArr = new string[5];
    int CacheExp = 10;
    string refno = "";
    // Added by Karthi download / upload on  23-04-2014
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int VideoUploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["VideoUploadFile_MaxSize"]);
    int Uploadinmb = 0;
    int Viduploadinmb = 0;
    MasterTypeBAL objMasterTypeBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
	int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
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
                Page.Form.Attributes.Add("enctype", "multipart/form-data");
                // Added by karthi 28/04/2014
                ViewState["upload_size"] = UploadFileMaxSize.ToString();
                ViewState["vid_upload_size"] = VideoUploadFileMaxSize.ToString();
				ViewState["upload_filelength"] = upload_filelength.ToString();
                // Added by Karthi  on  28-04-2014
                Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
                Viduploadinmb = ((VideoUploadFileMaxSize / 1024) / 1024);
                lblDischarge.Text = "only in pdf, gif, jpeg and jpg files, Size < " + Uploadinmb + " MB";
                lblupl_1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
                lblupl_2.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
                lblupl_3.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
                lblupl_4.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
                lblvidupl_1.Text = "only in avi, flv, wmv, mp4, mkv, mpg and 3gp files, Size < " + Viduploadinmb + " MB";

                Lblmsg.Text = "";
                objHelperBAL = new HelperBAL();
                if (!IsPostBack)
                {
                    if (Request.QueryString["refno"] != null)
                    {
                        ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());                        
                    }

                    BTNsubmit.Attributes.Add("onclick", "javascript:return validate();");
                    TxtClaimBillAmt.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtClaimBillAmt.Attributes.Add("onpaste", "JavaScript:return false;");

                    ddlDischargetype.Items.AddRange(objHelperBAL.GetDischargeType());
                    FillImplantOption(); //Added by Nithya on 30/6/2015 - stent
                    FillImplantType(); 
                    ViewState["redirectURL"] = string.Empty;
                    if (Request.UrlReferrer != null)
                    {
                        ViewState["redirectURL"] = Request.UrlReferrer.AbsoluteUri;
                        //appErr.Err_Log_Write("claims request url ->  " + ViewState["redirectURL"].ToString());
                        display();

                    }

                    //Added by Nithya on 15/5/2015 - Freeze Buttons
                    if (Request.QueryString["refno"] != null)
                    {
                        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        freezeButtons(DP_refno);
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
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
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
    protected void lnkUploadFileImplants_Command(object sender, CommandEventArgs e)
    {
        try
        {
            string filename = string.Empty;
            string cmd = e.CommandArgument.ToString();
            if (cmd == "lnkUploadFileImplants")
            {
                filename = lnkUploadFileImplants.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants2")
            {
                filename = lnkUploadFileImplants2.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants3")
            {
                filename = lnkUploadFileImplants3.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants4")
            {
                filename = lnkUploadFileImplants4.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants5")
            {
                filename = lnkUploadFileImplants5.Text.Trim();
                Download_Click(filename);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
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
                        BTNsubmit.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("CLAIMS", filename);   //added by Karthick on 15-12-2014 - file upload download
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server');", true);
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
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("FillImplantOption ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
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
            appErr.Err_Log_Write("FillImplantType ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
        finally
        {

        }
    }
    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            saveReRequestData();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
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
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
    }

    protected void saveReRequestData()
    {
        try
        {
            if (Validate())
            {
                //FillFileUploadLabel();
                //SaveData();

                refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                objClaimsBAL = new ClaimsBAL();
                DataTable getDT = new DataTable();
                getDT = objClaimsBAL.GetTPADetails(refno);
                if (getDT.Rows.Count > 0)
                {
                    DataRow odrtpa = getDT.Rows[0];
                    if (odrtpa["CLAIMRESPSTATUS"].ToString().Length > 3)
                    {
                        FillFileUploadLabel();
                        SaveData();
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
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("saveReRequestData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("saveReRequestData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
    }
   
    protected void optTreatmentType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtSurgeryDate.Value = "";
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
    }

    //Added by Nithya on 25/3/2014 - - Implants Used
    protected void optImplantsUsed_PreRender(object sender, EventArgs e)
    {
        optImplantsUsed.Items[0].Attributes.Add("onclick", "setTimeout('__doPostBack(\\'optImplantsUsed$0\\',\\'\\')', 0)");
        optImplantsUsed.Items[1].Attributes.Add("onclick", "setTimeout('__doPostBack(\\'optImplantsUsed$1\\',\\'\\')', 1)");
    }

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

            lnkUploadFileImplants.Text = "";
            lnkUploadFileImplants2.Text = "";
            lnkUploadFileImplants3.Text = "";
            lnkUploadFileImplants4.Text = "";
            lnkUploadFileImplants5.Text = "";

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
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("optImplantsUsed_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("optImplantsUsed_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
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

            lnkUploadFileImplants.Text = "";
            lnkUploadFileImplants2.Text = "";
            lnkUploadFileImplants3.Text = "";
            lnkUploadFileImplants4.Text = "";
            lnkUploadFileImplants5.Text = "";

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
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ddlImplantsOption_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ddlImplantsOption_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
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

            lnkUploadFileImplants.Text = "";
            lnkUploadFileImplants2.Text = "";
            lnkUploadFileImplants3.Text = "";
            lnkUploadFileImplants4.Text = "";
            lnkUploadFileImplants5.Text = "";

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
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ddlImplantsCount_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ddlImplantsCount_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void display()
    {
        DataTable dtpatientinfo = null;
        try
        {
            objClaimsBAL = new ClaimsBAL();
            objMemberBal = new MemberBAL();
            dtpatientinfo = new DataTable();
            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string memberid = string.Empty;
            String historyid = "";
            if ((refno.Length > 3) && (refno.Length < 31))
            {
                if ((refno.Contains("'")) || (refno.Contains("--")) || (refno.Contains(";")))
                {
                    Session["msg"] = "Invalid Ref No.";
                    Response.Redirect(ViewState["redirectURL"].ToString());
                }
                else
                {
                    string view = Session["getview"].ToString();
                    dtpatientinfo = objClaimsBAL.GetViewValues(view, refno);
                    if (dtpatientinfo.Rows.Count > 0)
                    {
                        DataRow drpatientinfo = dtpatientinfo.Rows[0];
                        LBLRefId.Text = refno.ToString();

                        //Added for pmjay
                        ViewState["TPACODE"] = drpatientinfo["TPACODE"].ToString();                       
                        ViewState["treatingDoctorRegNo"] = drpatientinfo["PATIENTID"].ToString();
                        ViewState["treatingDoctorName"] = drpatientinfo["TREATDOCTOR"].ToString();
                        ViewState["treatingDoctorQualification"] = drpatientinfo["TREATDOCTOR_DESIGN"].ToString();
                        ViewState["AadhaarSeeding"] = Convert.ToString(drpatientinfo["AadhaarSeeding"]).Trim();

                        //Added By Pmjay - 16/11/2020
                        hidpreauthamt.Value = drpatientinfo["TOTALAPPAMOUNT"].ToString();
                        hidTotalClaimAmount.Value = drpatientinfo["CLAIMAPPAMOUNT"].ToString();
                        LblPayerZone.Text = drpatientinfo["TPAZONE"].ToString();
                        lblDateOfBirth.Text = drpatientinfo["date_of_birth1"].ToString();
                        LblVillage.Text = drpatientinfo["VILLAGE"].ToString();
                        LblDistrict.Text = drpatientinfo["DISTRICT"].ToString();
                        LblCity.Text = drpatientinfo["CITY"].ToString();
                        LblPostalCode.Text = drpatientinfo["POSTCODE"].ToString();

                        fillDoctorDetails();
                        if (drpatientinfo["pkgname_code"].ToString().Length > 2)
                        {
                            ViewState["PACKAGE_PRO"] = drpatientinfo["pkgname_code"].ToString();
                            ViewState["PACKAGE_RATE"] = drpatientinfo["PACKAGE_RATE1"].ToString();
                        }
                        if (drpatientinfo["PACKAGE_PROC2"].ToString().Length > 2)
                        {
                            ViewState["PACKAGE_PROC2"] = drpatientinfo["PACKAGE_PROC2"].ToString();
                            ViewState["PACKAGE_RATE2"] = drpatientinfo["PACKAGE_RATE2"].ToString();
                        }
                        if (drpatientinfo["PACKAGE_PROC3"].ToString().Length > 2)
                        {
                            ViewState["PACKAGE_PROC3"] = drpatientinfo["PACKAGE_PROC3"].ToString();
                            ViewState["PACKAGE_RATE3"] = drpatientinfo["PACKAGE_RATE3"].ToString();
                        }
                        if (drpatientinfo["PACKAGE_PROC4"].ToString().Length > 2)
                        {
                            ViewState["PACKAGE_PROC4"] = drpatientinfo["PACKAGE_PROC4"].ToString();
                            ViewState["PACKAGE_RATE4"] = drpatientinfo["PACKAGE_RATE4"].ToString();
                        }
                        if (drpatientinfo["PACKAGE_PROC5"].ToString().Length > 2)
                        {
                            ViewState["PACKAGE_PROC5"] = drpatientinfo["PACKAGE_PROC5"].ToString();
                            ViewState["PACKAGE_RATE5"] = drpatientinfo["PACKAGE_RATE5"].ToString();
                        }
                        if (drpatientinfo["FirstPreAuthSubmit1"] != DBNull.Value)
                        {
                            lblFirstSubmitTime.Text = drpatientinfo["FirstPreAuthSubmit1"].ToString();
                        }

                        lblpname.Text = drpatientinfo["pr_name"].ToString();
                        lblage.Text = drpatientinfo["pr_age"].ToString();
                        lblsex.Text = drpatientinfo["pr_sex"].ToString();
                        lblcorporate.Text = drpatientinfo["pr_corp"].ToString();
                        lblcid.Text = drpatientinfo["pr_corpid"].ToString();
                        lbltpa.Text = drpatientinfo["pr_tpa"].ToString();
                        lbltpaid.Text = drpatientinfo["pr_tpaid"].ToString();
                        lblpolno.Text = drpatientinfo["pr_polno"].ToString();
                        lblpoltype.Text = drpatientinfo["pr_poltype"].ToString();
                        lbladdr.Text = drpatientinfo["pr_add"].ToString();
                        lblmobile.Text = drpatientinfo["pr_mobile"].ToString();
                        lblmail.Text = drpatientinfo["pr_mailid"].ToString();
                        lblempname.Text = drpatientinfo["EMPLOYEENAME"].ToString();
                        if (drpatientinfo["discharge_type"].ToString().Trim().Length > 3)
                        {
                            ddlDischargetype.ClearSelection();
                            ddlDischargetype.Items.FindByText(drpatientinfo["discharge_type"].ToString()).Selected = true;
                        }
                        memberid = (drpatientinfo["PR_TPAID"] != null ? drpatientinfo["PR_TPAID"].ToString() : "");

                        string[] Relation = drpatientinfo["RELATION"].ToString().Split('|');

                        if (Relation.Length == 2)
                        {
                            lblrelation.Text = Relation[1];
                        }
                        else
                        {
                            lblrelation.Text = drpatientinfo["RELATION"].ToString();
                        }

                        TxtDocName1.Text = drpatientinfo["TREATDOCTOR1"].ToString();
                        if (ddlDocDesign1.Items.FindByText(drpatientinfo["TREATDOCTOR_DESIGN1"].ToString()) != null)
                        {
                            ddlDocDesign1.ClearSelection();
                            ddlDocDesign1.Items.FindByText(drpatientinfo["TREATDOCTOR_DESIGN1"].ToString()).Selected = true;
                        }
                        txtregno1.Value = drpatientinfo["DOCREGNO1"].ToString();
                        txtdphone1.Value = drpatientinfo["DOCPHNNO1"].ToString();

                        TxtDocName2.Text = drpatientinfo["TREATDOCTOR2"].ToString();
                        if (ddlDocDesign2.Items.FindByText(drpatientinfo["TREATDOCTOR_DESIGN2"].ToString()) != null)
                        {
                            ddlDocDesign2.ClearSelection();
                            ddlDocDesign2.Items.FindByText(drpatientinfo["TREATDOCTOR_DESIGN2"].ToString()).Selected = true;
                        }
                        txtregno2.Value = drpatientinfo["DOCREGNO2"].ToString();
                        txtdphone2.Value = drpatientinfo["DOCPHNNO2"].ToString();

                        TxtDocName3.Text = drpatientinfo["TREATDOCTOR3"].ToString();
                        if (ddlDocDesign3.Items.FindByText(drpatientinfo["TREATDOCTOR_DESIGN3"].ToString()) != null)
                        {
                            ddlDocDesign3.ClearSelection();
                            ddlDocDesign3.Items.FindByText(drpatientinfo["TREATDOCTOR_DESIGN3"].ToString()).Selected = true;
                        }
                        txtregno3.Value = drpatientinfo["DOCREGNO3"].ToString();
                        txtdphone3.Value = drpatientinfo["DOCPHNNO3"].ToString();


                        lblpreqno.Text = drpatientinfo["REFNO"].ToString();
                        LBLIPNo.Text = drpatientinfo["IP_OPNO"].ToString();
                        //Added by Nithya on 24/11/2014 - enrolment type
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
                        //Added by Karthick Aadhar Card No on 19/01/2015
                        //LblAadharCardNo.Text = drpatientinfo["AADHAR_CARD_NO"].ToString();
                        //Added by Nithya on 25/3/2014 - Implants Used

                        tbl_ImplantsOption.Visible = false;
                        tbl_ImplantsStent.Visible = false;

                        tr_implants.Visible = false;
                        tr_implants1.Visible = false;
                        tr_implants2.Visible = false;
                        tr_implants3.Visible = false;
                        tr_implants4.Visible = false;
                        tr_implants5.Visible = false;

                        ddlImplantsOption.ClearSelection(); ddlImplantsOption.SelectedIndex = 0;
                        ddlImplantsCount.ClearSelection(); ddlImplantsCount.SelectedIndex = 0;

                        ddlImplantsType.ClearSelection();  ddlImplantsType.SelectedIndex = 0;
                        ddlImplantsType2.ClearSelection(); ddlImplantsType2.SelectedIndex = 0;
                        ddlImplantsType3.ClearSelection(); ddlImplantsType3.SelectedIndex = 0;
                        ddlImplantsType4.ClearSelection(); ddlImplantsType4.SelectedIndex = 0;
                        ddlImplantsType5.ClearSelection(); ddlImplantsType5.SelectedIndex = 0;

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

                        if (drpatientinfo["IMPLANTSUSED"].ToString() == "Y")
                        {
                            optImplantsUsed.SelectedIndex = 0;
                            if (ddlImplantsOption.Items.FindByText(drpatientinfo["IMPLANTSOPTION"].ToString()) != null)
                            {
                                ddlImplantsOption.ClearSelection();
                                ddlImplantsOption.Items.FindByText(Convert.ToString(drpatientinfo["IMPLANTSOPTION"])).Selected = true;
                            }
                            if (ddlImplantsCount.Items.FindByValue(drpatientinfo["IMPLANTSCOUNT"].ToString()) != null)
                            {
                                ddlImplantsCount.ClearSelection();
                                ddlImplantsCount.Items.FindByValue(Convert.ToString(drpatientinfo["IMPLANTSCOUNT"])).Selected = true;
                            }
                            if (ddlImplantsType.Items.FindByText(drpatientinfo["IMPLANTSTYPE"].ToString()) != null)
                            {
                                ddlImplantsType.ClearSelection();
                                ddlImplantsType.Items.FindByText(Convert.ToString(drpatientinfo["IMPLANTSTYPE"])).Selected = true;
                            }

                            txtImplantsName.Text = Convert.ToString(drpatientinfo["IMPLANTSNAME"]);
                            txtImplantsBarCodeNo.Text = Convert.ToString(drpatientinfo["IMPLANTSBARCODE"]);
                            txtImplantsExpiryDate.Text = drpatientinfo["IMPLANTSEXPIRYDATE"].ToString().Length > 10 ? Convert.ToDateTime(drpatientinfo["IMPLANTSEXPIRYDATE"]).ToString("dd/MM/yyyy") : string.Empty;
                            lnkUploadFileImplants.Text = Convert.ToString(drpatientinfo["IMPLANTSBARCODEFILE"]);


                            if (ddlImplantsType2.Items.FindByText(drpatientinfo["IMPLANTSTYPE2"].ToString()) != null)
                            {
                                ddlImplantsType2.ClearSelection();
                                ddlImplantsType2.Items.FindByText(Convert.ToString(drpatientinfo["IMPLANTSTYPE2"])).Selected = true;
                            }                           
                            txtImplantsName2.Text = Convert.ToString(drpatientinfo["IMPLANTSNAME2"]);
                            txtImplantsBarCodeNo2.Text = Convert.ToString(drpatientinfo["IMPLANTSBARCODE2"]);
                            txtImplantsExpiryDate2.Text = drpatientinfo["IMPLANTSEXPIRYDATE2"].ToString().Length > 10 ? Convert.ToDateTime(drpatientinfo["IMPLANTSEXPIRYDATE2"]).ToString("dd/MM/yyyy") : string.Empty;
                            lnkUploadFileImplants2.Text = Convert.ToString(drpatientinfo["IMPLANTSBARCODEFILE2"]);

                            if (ddlImplantsType3.Items.FindByText(drpatientinfo["IMPLANTSTYPE3"].ToString()) != null)
                            {
                                ddlImplantsType3.ClearSelection();
                                ddlImplantsType3.Items.FindByText(Convert.ToString(drpatientinfo["IMPLANTSTYPE3"])).Selected = true;
                            }    
                            txtImplantsName3.Text = Convert.ToString(drpatientinfo["IMPLANTSNAME3"]);
                            txtImplantsBarCodeNo3.Text = Convert.ToString(drpatientinfo["IMPLANTSBARCODE3"]);
                            txtImplantsExpiryDate3.Text = drpatientinfo["IMPLANTSEXPIRYDATE3"].ToString().Length > 10 ? Convert.ToDateTime(drpatientinfo["IMPLANTSEXPIRYDATE3"]).ToString("dd/MM/yyyy") : string.Empty;
                            lnkUploadFileImplants3.Text = Convert.ToString(drpatientinfo["IMPLANTSBARCODEFILE3"]);

                            if (ddlImplantsType4.Items.FindByText(drpatientinfo["IMPLANTSTYPE4"].ToString()) != null)
                            {
                                ddlImplantsType4.ClearSelection();
                                ddlImplantsType4.Items.FindByText(Convert.ToString(drpatientinfo["IMPLANTSTYPE4"])).Selected = true;
                            }
                            txtImplantsName4.Text = Convert.ToString(drpatientinfo["IMPLANTSNAME4"]);
                            txtImplantsBarCodeNo4.Text = Convert.ToString(drpatientinfo["IMPLANTSBARCODE4"]);
                            txtImplantsExpiryDate4.Text = drpatientinfo["IMPLANTSEXPIRYDATE4"].ToString().Length > 10 ? Convert.ToDateTime(drpatientinfo["IMPLANTSEXPIRYDATE4"]).ToString("dd/MM/yyyy") : string.Empty;
                            lnkUploadFileImplants4.Text = Convert.ToString(drpatientinfo["IMPLANTSBARCODEFILE4"]);

                            if (ddlImplantsType5.Items.FindByText(drpatientinfo["IMPLANTSTYPE5"].ToString()) != null)
                            {
                                ddlImplantsType5.ClearSelection();
                                ddlImplantsType5.Items.FindByText(Convert.ToString(drpatientinfo["IMPLANTSTYPE5"])).Selected = true;
                            }
                            txtImplantsName5.Text = Convert.ToString(drpatientinfo["IMPLANTSNAME5"]);
                            txtImplantsBarCodeNo5.Text = Convert.ToString(drpatientinfo["IMPLANTSBARCODE5"]);
                            txtImplantsExpiryDate5.Text = drpatientinfo["IMPLANTSEXPIRYDATE5"].ToString().Length > 10 ? Convert.ToDateTime(drpatientinfo["IMPLANTSEXPIRYDATE5"]).ToString("dd/MM/yyyy") : string.Empty;
                            lnkUploadFileImplants5.Text = Convert.ToString(drpatientinfo["IMPLANTSBARCODEFILE5"]);

                            if (drpatientinfo["IMPLANTSOPTION"].ToString().ToLower() == "stent")
                            {
                                tbl_ImplantsOption.Visible = true;
                                tbl_ImplantsStent.Visible = true;

                                if (drpatientinfo["IMPLANTSCOUNT"].ToString() == "1" || drpatientinfo["IMPLANTSCOUNT"].ToString() == "2" || drpatientinfo["IMPLANTSCOUNT"].ToString() == "3" || drpatientinfo["IMPLANTSCOUNT"].ToString() == "4" || drpatientinfo["IMPLANTSCOUNT"].ToString() == "5")
                                {
                                    tr_implants.Visible = true;
                                    tr_implants1.Visible = true;
                                }
                                if (drpatientinfo["IMPLANTSCOUNT"].ToString() == "2" || drpatientinfo["IMPLANTSCOUNT"].ToString() == "3" || drpatientinfo["IMPLANTSCOUNT"].ToString() == "4" || drpatientinfo["IMPLANTSCOUNT"].ToString() == "5")
                                {
                                    tr_implants2.Visible = true;
                                }
                                if (drpatientinfo["IMPLANTSCOUNT"].ToString() == "3" || drpatientinfo["IMPLANTSCOUNT"].ToString() == "4" || drpatientinfo["IMPLANTSCOUNT"].ToString() == "5")
                                {
                                    tr_implants3.Visible = true;
                                }
                                if (drpatientinfo["IMPLANTSCOUNT"].ToString() == "4" || drpatientinfo["IMPLANTSCOUNT"].ToString() == "5")
                                {
                                    tr_implants4.Visible = true;
                                }
                                if (drpatientinfo["IMPLANTSCOUNT"].ToString() == "5")
                                {
                                    tr_implants5.Visible = true;
                                }
                            }
                            else if (drpatientinfo["IMPLANTSOPTION"].ToString().ToLower() == "other implant")
                            {
                                tbl_ImplantsOption.Visible = true;
                                tbl_ImplantsStent.Visible = false;
                                tr_implants.Visible = true;
                                tr_implants1.Visible = true;
                                tr_implants2.Visible = true;
                                tr_implants3.Visible = true;
                                tr_implants4.Visible = true;
                                tr_implants5.Visible = true;
                            }

                        }
                        else if (drpatientinfo["IMPLANTSUSED"].ToString() == "N")
                        {
                            optImplantsUsed.SelectedIndex = 1;
                            //ddlImplantsType.ClearSelection();
                            //ddlImplantsType.SelectedIndex = 0;

                            //txtImplantsName.Text = string.Empty;
                            //tbl_implants.Visible = false;
                        }
                        else
                        {
                            optImplantsUsed.ClearSelection();
                            //ddlImplantsType.ClearSelection();
                            //ddlImplantsType.SelectedIndex = 0;

                            txtImplantsName.Text = string.Empty;
                            //tbl_implants.Visible = false;
                        }
                        //END

                        //Claim Status stuff
                        string claimstatus = string.Empty;

                        if (drpatientinfo["claimstatus"] != null) claimstatus = drpatientinfo["claimstatus"].ToString();

                        if (claimstatus.Contains("DENIED"))
                        {
                            ViewState["status"] = "RECONSIDER";
                        }
                        if (claimstatus.Contains("NEED MORE INFO"))
                        {
                            ViewState["status"] = "INFO SUBMITTED";
                        }                      
                        
                        if (claimstatus.Contains("SUBMITTED"))
                        {
                            ViewState["status"] = "SUBMITTED";
                        }

                        //Discharge Summary Information
                        TextPolicyno.Text = drpatientinfo["PR_POLNO"].ToString();

                        //Displaying Admission Date
                        string admdate = drpatientinfo["ADATE"].ToString();
                        string[] adate = admdate.Split(' ');
                        txtFromDate.Value = adate[0];

                        if (adate.Length > 2)
                        {
                            if (ddlampm.Items.FindByText(adate[2]) != null)
                            {
                                ddlampm.Items.FindByText(adate[2]).Selected = true;
                            }
                            string[] time = adate[1].Split(':');
                            if (ddlhour.Items.FindByText(time[0]) != null)
                            {
                                ddlhour.Items.FindByText(time[0]).Selected = true;
                            }
                            TxtMin.Text = time[1];
                        }

                        //Displaying FinalDiag & Total Claimed Bill Amount
                        string[] st = new string[2];
                        st = objClaimsBAL.GetBilltotFianalDaig(refno);
                        if (st != null)
                        {
                            TextFinalDiag.Text = (st[0].ToString() == null ? "" : st[0].ToString());
                            TxtClaimBillAmt.Text = (st[1].ToString() == null ? "" : st[1].ToString());
                        }

                        //Displaying DischargeDate &  Procedure Desc & surgery date
                        string[] st1 = new string[3];
                        st1 = objClaimsBAL.GetDischargedateProceduredescription(refno);
                        if (st1 != null)
                        {
                            //string DischargeDate = drClaimInfo["DISCHARGEDATE"].ToString();
                            string DischargeDate = st1[0].ToString();
                            string[] DisDate = DischargeDate.Split(' ');
                            txtToDate.Value = DisDate[0];

                            if (DisDate.Length > 2)
                            {
                                if (ddlampm2.Items.FindByText(DisDate[2]) != null)
                                {
                                    ddlampm2.Items.FindByText(DisDate[2]).Selected = true;
                                }
                                string[] time = DisDate[1].Split(':');
                                if (ddlhour2.Items.FindByText(time[0]) != null)
                                {
                                    ddlhour2.Items.FindByText(time[0]).Selected = true;
                                }
                                Txtmin2.Text = time[1];
                            }
                            TextProcedureDesc.Text = st1[1].ToString();

                            //Surgery Date
                            optTreatmentType.ClearSelection();
                            if (st1[2].ToString().ToLower() == "medical management")
                            {
                                optTreatmentType.SelectedIndex = 0;
                            }
                            else if (st1[2].ToString().ToLower() == "surgical management")
                            {
                                optTreatmentType.SelectedIndex = 1;
                            }

                            string surgeryDate = st1[3].ToString();
                            string[] SDate = surgeryDate.Split(' ');
                            txtSurgeryDate.Value = SDate[0];
                            if (SDate.Length > 2)
                            {
                                if (ddlSurgeryAmPm.Items.FindByText(SDate[2]) != null)
                                {
                                    ddlSurgeryAmPm.Items.FindByText(SDate[2]).Selected = true;
                                }
                                string[] time = SDate[1].Split(':');
                                string sHour = time[0];
                                int numSHour;
                                if (int.TryParse(sHour, out numSHour))
                                {
                                    if (ddlSurgeryHour.Items.FindByText(numSHour.ToString()) != null)
                                    {
                                        ddlSurgeryHour.Items.FindByText(numSHour.ToString()).Selected = true;
                                    }
                                }
                                TxtSurgeryMin.Text = time[1];
                            }

                        }
                        //Displaying Employee/ Primary Insured/ Main Member Name 
                        ViewState["memberid"] = memberid;
			if (memberid.Trim().Length > 2)
			{
                        	string strMemberId = objMemberBal.GetMemberName(memberid);
	                        TextPholder.Text = strMemberId;
			}
            historyid = drpatientinfo["CLAIM_HIST_TABLE_SZ"].ToString();
                    }
                }
            }
            ClaimHistoryTableBO objClaimHistoryTableBO = new ClaimHistoryTableBO();
            objClaimHistoryTableBO = objClaimsBAL.GetSelectedClaimHistoryData(refno, historyid);
		ViewState["DISCHARGE_CONFIRM"] = "";
            if (objClaimHistoryTableBO.DISCHARGE_FILE.Length > 3)
            {
                txtremark1.Value = objClaimHistoryTableBO.DISCHARGE_REMARKS;
                //File1.Disabled = true;
                //txtremark1.Visible = false;
                lblDischargeFile.Text = objClaimHistoryTableBO.DISCHARGE_FILE;
                ViewState["DISCHARGE_CONFIRM"] = objClaimHistoryTableBO.DISCHARGE_CONFIRM;
                txtFollowUpDate.Value = objClaimHistoryTableBO.FOLLOWUPDATE;

                if (objClaimHistoryTableBO.HIGHENDDRUG.ToString().ToLower() == "yes")
                {
                    optHighendDrug.SelectedIndex = 0;
                }
                else if (objClaimHistoryTableBO.HIGHENDDRUG.ToString().ToLower() == "no")
                {
                    optHighendDrug.SelectedIndex = 1;
                }

                if (objClaimHistoryTableBO.INVESTIGATION.ToString().ToLower() == "yes")
                {
                    OptInvestigation.SelectedIndex = 0;
                }
                else if (objClaimHistoryTableBO.INVESTIGATION.ToString().ToLower() == "no")
                {
                    OptInvestigation.SelectedIndex = 1;
                }
            }

            FillClaimsUploadGridView();

        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("display ->  " + refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
        finally
        {
            if (dtpatientinfo != null) dtpatientinfo.Dispose();
        }
    }

    protected void lbldownloads_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton b = (LinkButton)sender;
            string filename = b.Text.Trim();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("lbldownloads_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("lbldownloads_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
    }

    private void FillClaimsUploadGridView()
    {
        DataTable gridDt = null;
        DataTable dtVideo = null;
        DataTable dt = null;
        try
        {
            objClaimsBAL = new ClaimsBAL();
            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            gridDt = new DataTable();
            dtVideo = new DataTable();
            dt = new DataTable();

            gridDt.Columns.Add("uploadedfiles");
            gridDt.Columns.Add("remarks");

            dtVideo.Columns.Add("uploadedfiles");
            dtVideo.Columns.Add("remarks");

            dt = objClaimsBAL.GetClaimUplodedFile(refno);

            DataRow Odr = dt.Rows[0];

            if (Odr["FILE1"].ToString().Length > 3)
            {
                FileArr[0] = Odr["FILE1"].ToString();
                txtremark1.Value = Odr["REMARKS1"].ToString();
                File1.Enabled = false;
                txtremark1.Visible = false;
                lbFile1.Text = Odr["FILE1"].ToString();
            }
            else
            {
                FileArr[0] = "";
            }
            if (Odr["FILE2"].ToString().Length > 3)
            {
                FileArr[1] = Odr["FILE2"].ToString();
                txtremark2.Value = Odr["REMARKS2"].ToString();
                File2.Enabled = false;
                txtremark2.Visible = false;
                lbFile2.Text = Odr["FILE2"].ToString();
            }
            else
            {
                FileArr[1] = "";
            }
            if (Odr["FILE3"].ToString().Length > 3)
            {
                FileArr[2] = Odr["FILE3"].ToString();
                txtremark3.Value = Odr["REMARKS3"].ToString();
                File3.Enabled = false;
                txtremark3.Visible = false;
                lbFile3.Text = Odr["FILE3"].ToString();
            }
            else
            {
                FileArr[2] = "";
            }
            if (Odr["FILE4"].ToString().Length > 3)
            {
                FileArr[3] = Odr["FILE4"].ToString();
                txtremark4.Value = Odr["REMARKS4"].ToString();
                File4.Enabled = false;
                txtremark4.Visible = false;
                lbFile4.Text = Odr["FILE4"].ToString();
            }
            else
            {
                FileArr[3] = "";
            }
            if (Odr["FILE5"].ToString().Length > 3)
            {
                FileArr[4] = Odr["FILE5"].ToString();
                txtremark5.Value = Odr["REMARKS5"].ToString();
                File5.Enabled = false;
                txtremark5.Visible = false;
                lbFile5.Text = Odr["FILE5"].ToString();
            }
            else
            {
                FileArr[4] = "";
            }

            if (Odr["FILE6"].ToString().Length > 3)
            {
                FileArr[5] = Odr["FILE6"].ToString();
                txtremark6.Value = Odr["REMARKS6"].ToString();
                File6.Enabled = false;
                txtremark6.Visible = false;
                lbFile6.Text = Odr["FILE6"].ToString();
            }
            else
            {
                FileArr[5] = "";
            }
            if (Odr["FILE7"].ToString().Length > 3)
            {
                FileArr[6] = Odr["FILE7"].ToString();
                txtremark7.Value = Odr["REMARKS7"].ToString();
                File7.Enabled = false;
                txtremark7.Visible = false;
                lbFile7.Text = Odr["FILE7"].ToString();
            }
            else
            {
                FileArr[6] = "";
            }
            if (Odr["FILE8"].ToString().Length > 3)
            {
                FileArr[7] = Odr["FILE8"].ToString();
                txtremark8.Value = Odr["REMARKS8"].ToString();
                File8.Enabled = false;
                txtremark8.Visible = false;
                lbFile8.Text = Odr["FILE8"].ToString();
            }
            else
            {
                FileArr[7] = "";
            }
            if (Odr["FILE9"].ToString().Length > 3)
            {
                FileArr[8] = Odr["FILE9"].ToString();
                txtremark9.Value = Odr["REMARKS9"].ToString();
                File9.Enabled = false;
                txtremark9.Visible = false;
                lbFile9.Text = Odr["FILE9"].ToString();
            }
            else
            {
                FileArr[8] = "";
            }
            if (Odr["FILE10"].ToString().Length > 3)
            {
                FileArr[9] = Odr["FILE10"].ToString();
                txtremark10.Value = Odr["REMARKS10"].ToString();
                File10.Enabled = false;
                txtremark10.Visible = false;
                lbFile10.Text = Odr["FILE10"].ToString();
            }
            else
            {
                FileArr[9] = "";
            }
            if (Odr["FILE11"].ToString().Length > 3)
            {
                FileArr[10] = Odr["FILE11"].ToString();
                txtremark11.Value = Odr["REMARKS11"].ToString();
                File11.Enabled = false;
                txtremark11.Visible = false;
                lbFile11.Text = Odr["FILE11"].ToString();
            }
            else
            {
                FileArr[10] = "";
            }
            
            if (Odr["FILE12"].ToString().Length > 3)
            {
                FileArr[11] = Odr["FILE12"].ToString();
                txtremark12.Value = Odr["REMARKS12"].ToString();
                File12.Enabled = false;
                txtremark12.Visible = false;
                lbFile12.Text = Odr["FILE12"].ToString();
            }
            else
            {
                FileArr[11] = "";
            }
            if (Odr["FILE13"].ToString().Length > 3)
            {
                FileArr[12] = Odr["FILE13"].ToString();
                txtremark13.Value = Odr["REMARKS13"].ToString();
                File13.Enabled = false;
                txtremark13.Visible = false;
                lbFile13.Text = Odr["FILE13"].ToString();
            }
            else
            {
                FileArr[12] = "";
            }
            if (Odr["FILE14"].ToString().Length > 3)
            {
                FileArr[13] = Odr["FILE14"].ToString();
                txtremark14.Value = Odr["REMARKS14"].ToString();
                File14.Enabled = false;
                txtremark14.Visible = false;
                lbFile14.Text = Odr["FILE14"].ToString();
            }
            else
            {
                FileArr[13] = "";
            }
            if (Odr["FILE15"].ToString().Length > 3)
            {
                FileArr[14] = Odr["FILE15"].ToString();
                txtremark15.Value = Odr["REMARKS15"].ToString();
                File15.Enabled = false;
                txtremark15.Visible = false;
                lbFile15.Text = Odr["FILE15"].ToString();
            }
            else
            {
                FileArr[14] = "";
            }

            if (Odr["FILE16"].ToString().Length > 3)
            {
                FileArr[15] = Odr["FILE16"].ToString();
                txtremark16.Value = Odr["REMARKS16"].ToString();
                File16.Enabled = false;
                //txtremark16.Disabled = true;
                txtremark16.Visible = false;
                lbFile16.Text = Odr["FILE16"].ToString();
            }
            else
            {
                FileArr[15] = "";
            }
            if (Odr["FILE17"].ToString().Length > 3)
            {
                FileArr[16] = Odr["FILE17"].ToString();
                txtremark17.Value = Odr["REMARKS17"].ToString();
                File17.Enabled = false;
                //txtremark17.Disabled = true;
                txtremark17.Visible = false;
                lbFile17.Text = Odr["FILE17"].ToString();
            }
            else
            {
                FileArr[16] = "";
            }
            if (Odr["FILE18"].ToString().Length > 3)
            {
                FileArr[17] = Odr["FILE18"].ToString();
                txtremark18.Value = Odr["REMARKS18"].ToString();
                File18.Enabled = false;
                //txtremark18.Disabled = true;
                txtremark18.Visible = false;
                lbFile18.Text = Odr["FILE18"].ToString();
            }
            else
            {
                FileArr[17] = "";
            }
            if (Odr["FILE19"].ToString().Length > 3)
            {
                FileArr[18] = Odr["FILE19"].ToString();
                txtremark19.Value = Odr["REMARKS19"].ToString();
                File19.Enabled = false;
                //txtremark19.Disabled = true;
                txtremark19.Visible = false;
                lbFile19.Text = Odr["FILE19"].ToString();
            }
            else
            {
                FileArr[18] = "";
            }
            if (Odr["FILE20"].ToString().Length > 3)
            {
                FileArr[19] = Odr["FILE20"].ToString();
                txtremark20.Value = Odr["REMARKS20"].ToString();
                File20.Enabled = false;
                //txtremark20.Disabled = true;
                txtremark20.Visible = false;
                lbFile20.Text = Odr["FILE20"].ToString();
            }
            else
            {
                FileArr[19] = "";
            }


            if (Odr["FILE21"].ToString().Length > 3)
            {
                FileVidArr[0] = Odr["FILE21"].ToString();
                txtVideoRemarks1.Value = Odr["REMARKS21"].ToString();
                FileVideo1.Enabled = false;
                //txtremark20.Disabled = true;
                txtVideoRemarks1.Visible = false;
                lbvidFile1.Text = Odr["FILE21"].ToString();
            }
            else
            {
                FileVidArr[0] = "";
            }
            if (Odr["FILE22"].ToString().Length > 3)
            {
                FileVidArr[1] = Odr["FILE22"].ToString();
                txtVideoRemarks2.Value = Odr["REMARKS22"].ToString();
                FileVideo2.Enabled = false;
                //txtremark20.Disabled = true;
                txtVideoRemarks2.Visible = false;
                lbvidFile2.Text = Odr["FILE22"].ToString();
            }
            else
            {
                FileVidArr[1] = "";
            }
            if (Odr["FILE23"].ToString().Length > 3)
            {
                FileVidArr[2] = Odr["FILE23"].ToString();
                txtVideoRemarks3.Value = Odr["REMARKS23"].ToString();
                FileVideo3.Enabled = false;
                //txtremark20.Disabled = true;
                txtVideoRemarks3.Visible = false;
                lbvidFile3.Text = Odr["FILE23"].ToString();
            }
            else
            {
                FileVidArr[2] = "";
            }
            if (Odr["FILE24"].ToString().Length > 3)
            {
                FileVidArr[3] = Odr["FILE24"].ToString();
                txtVideoRemarks4.Value = Odr["REMARKS24"].ToString();
                FileVideo4.Enabled = false;
                //txtremark20.Disabled = true;
                txtVideoRemarks4.Visible = false;
                lbvidFile4.Text = Odr["FILE24"].ToString();
            }
            else
            {
                FileVidArr[3] = "";
            }
            if (Odr["FILE25"].ToString().Length > 3)
            {
                FileVidArr[4] = Odr["FILE25"].ToString();
                txtVideoRemarks5.Value = Odr["REMARKS25"].ToString();
                FileVideo5.Enabled = false;
                //txtremark20.Disabled = true;
                txtVideoRemarks5.Visible = false;
                lbvidFile5.Text = Odr["FILE25"].ToString();
            }
            else
            {
                FileVidArr[4] = "";
            }


            ViewState["FileArr"] = FileArr;
            ViewState["FileVideoArr"] = FileVidArr;

            string[] FileUpload = new string[45];
            string[] remarksArr = new string[45];

            for (int i = 36; i <= 40; i++)
            {
                string buff = Odr[i].ToString();
                int last = buff.LastIndexOf(@"\");
                int length = buff.Length;
                FileUpload[i - 1] = buff.Substring(last + 1, (length - last) - 1);
            }
            for (int i = 31; i <= 35; i++)
            {
                remarksArr[i + 4] = Odr[i].ToString();
            }
            for (int i = 0; i < 45; i++)
            {
                if (!(((FileUpload[i] == null) || (FileUpload[i] == ""))))
                {
                    string[] tempArr =  { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                }
            }
            GridViewShowUploadedFiles1.DataSource = gridDt;
            GridViewShowUploadedFiles1.DataBind();

            string[] FileVideoUpload = new string[50];
            string[] remarksVideoArr = new string[50];

            for (int i = 41; i <= 45; i++)
            {
                string buff = Odr[i].ToString();
                int last = buff.LastIndexOf(@"\");
                int length = buff.Length;
                FileVideoUpload[i - 1] = buff.Substring(last + 1, (length - last) - 1);
            }
            for (int i = 46; i <= 50; i++)
            {
                remarksVideoArr[i - 6] = Odr[i].ToString();
            }
            for (int i = 0; i < 50; i++)
            {
                if (!((FileVideoUpload[i] == null) || (FileVideoUpload[i] == "")))
                {
                    string[] tempArr =  { FileVideoUpload[i], remarksVideoArr[i] };
                    dtVideo.LoadDataRow(tempArr, true);
                }
            }
            GVUploadedVideoFiles.DataSource = dtVideo;
            GVUploadedVideoFiles.DataBind();

        }
	catch (ThreadAbortException ex)
        {
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("FillClaimsUploadGridView() ->  " + refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
        finally
        {
            if (gridDt != null) gridDt.Dispose();
            if (dtVideo != null) dtVideo.Dispose();
            if (dt != null) dt.Dispose();
        }
    }

    private void SaveData()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        PatientInfoDetailsBO objPatientInfoDetailsBO = null;
        ClaimsBrowserBO objClaimsBrowserBO = null;
        TpaClaimInfoBO objTpaClaimInfoBO = null;
        ExtendedClaimsBO objExtendedClaimsBO = null;
        HospitalDetailsBO objHospitalDetailsBO = null;
        NewEntityBAL entityBAL = new NewEntityBAL();
        string[] ArrFileNames = new string[5];
        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        try
        {
            objPatientInfoDetailsBO = new PatientInfoDetailsBO();
            objClaimsBrowserBO = new ClaimsBrowserBO();
            objTpaClaimInfoBO = new TpaClaimInfoBO();
            objExtendedClaimsBO = new ExtendedClaimsBO();
            objHospitalDetailsBO = new HospitalDetailsBO();

            objClaimsBAL = new ClaimsBAL();

            
            string MemberID = ViewState["memberid"].ToString();
            string MemberName = TextPholder.Text.Trim();
            string PolicyNo = TextPolicyno.Text.Trim();
            string AdmissionDate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            string DischargeDate = txtToDate.Value.Trim() + " " + ddlhour2.SelectedValue + ":" + Txtmin2.Text.Trim() + " " + ddlampm2.SelectedItem.Text;
            string TotalClaimedbillAmount = TxtClaimBillAmt.Text.Trim();
            string FinalDiagnosis = TextFinalDiag.Text.Trim();
            if (FinalDiagnosis.Length > 2000)
            {
                FinalDiagnosis = FinalDiagnosis.Substring(0, 2000);
            }
            string ProcDesc = TextProcedureDesc.Text.Trim();
            if (ProcDesc.Length > 1000)
            {
                ProcDesc = ProcDesc.Substring(0, 1000);
            }

            objPatientInfoDetailsBO.REFNO = refno;
            objPatientInfoDetailsBO.PR_NAME = MemberName;
            objPatientInfoDetailsBO.PR_POLNO = PolicyNo;
            objPatientInfoDetailsBO.TPACODE = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : string.Empty;
            objTpaClaimInfoBO.CLAIMSUBMITBY = Session["userid"].ToString();
            objTpaClaimInfoBO.DISCHARGEDATE = DischargeDate;
            objTpaClaimInfoBO.FOLLOWUPDATE = txtFollowUpDate.Value.Trim();
            objTpaClaimInfoBO.PROCEDUREDESC = ProcDesc;
            objExtendedClaimsBO.FINALDIAG = FinalDiagnosis;
            objExtendedClaimsBO.BILLTOT = TotalClaimedbillAmount;

            //Added by Nithya on 16/06/2016 - Surgery Date
            objTpaClaimInfoBO.TREATMENT_TYPE = optTreatmentType.SelectedItem.Text;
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
                    objTpaClaimInfoBO.SURGERYDATE = Sdate.ToString();
                }
                else
                {
                    objTpaClaimInfoBO.SURGERYDATE = string.Empty;
                }
            }
            else
            {
                objTpaClaimInfoBO.SURGERYDATE = string.Empty;
            }

            objClaimsBrowserBO.FILE1 = FileArr[0];
            objClaimsBrowserBO.FILE2 = FileArr[1];
            objClaimsBrowserBO.FILE3 = FileArr[2];
            objClaimsBrowserBO.FILE4 = FileArr[3];
            objClaimsBrowserBO.FILE5 = FileArr[4];
            objClaimsBrowserBO.FILE6 = FileArr[5];
            objClaimsBrowserBO.FILE7 = FileArr[6];
            objClaimsBrowserBO.FILE8 = FileArr[7];
            objClaimsBrowserBO.FILE9 = FileArr[8];
            objClaimsBrowserBO.FILE10 = FileArr[9];
            objClaimsBrowserBO.FILE11 = FileArr[10];
            objClaimsBrowserBO.FILE12 = FileArr[11];
            objClaimsBrowserBO.FILE13 = FileArr[12];
            objClaimsBrowserBO.FILE14 = FileArr[13];
            objClaimsBrowserBO.FILE15 = FileArr[14];
            objClaimsBrowserBO.FILE16 = FileArr[15];
            objClaimsBrowserBO.FILE17 = FileArr[16];
            objClaimsBrowserBO.FILE18 = FileArr[17];
            objClaimsBrowserBO.FILE19 = FileArr[18];
            objClaimsBrowserBO.FILE20 = FileArr[19];

            objClaimsBrowserBO.REMARKS1 = txtremark1.Value;
            objClaimsBrowserBO.REMARKS2 = txtremark2.Value;
            objClaimsBrowserBO.REMARKS3 = txtremark3.Value;
            objClaimsBrowserBO.REMARKS4 = txtremark4.Value;
            objClaimsBrowserBO.REMARKS5 = txtremark5.Value;
            objClaimsBrowserBO.REMARKS6 = txtremark6.Value;
            objClaimsBrowserBO.REMARKS7 = txtremark7.Value;
            objClaimsBrowserBO.REMARKS8 = txtremark8.Value;
            objClaimsBrowserBO.REMARKS9 = txtremark9.Value;
            objClaimsBrowserBO.REMARKS10 = txtremark10.Value;
            objClaimsBrowserBO.REMARKS11 = txtremark11.Value;
            objClaimsBrowserBO.REMARKS12 = txtremark12.Value;
            objClaimsBrowserBO.REMARKS13 = txtremark13.Value;
            objClaimsBrowserBO.REMARKS14 = txtremark14.Value;
            objClaimsBrowserBO.REMARKS15 = txtremark15.Value;

            objClaimsBrowserBO.REMARKS16 = txtremark16.Value;
            objClaimsBrowserBO.REMARKS17 = txtremark17.Value;
            objClaimsBrowserBO.REMARKS18 = txtremark18.Value;
            objClaimsBrowserBO.REMARKS19 = txtremark19.Value;
            objClaimsBrowserBO.REMARKS20 = txtremark20.Value;

            objClaimsBrowserBO.FILE21 = FileVidArr[0];
            objClaimsBrowserBO.FILE22 = FileVidArr[1];
            objClaimsBrowserBO.FILE23 = FileVidArr[2];
            objClaimsBrowserBO.FILE24 = FileVidArr[3];
            objClaimsBrowserBO.FILE25 = FileVidArr[4];

            objClaimsBrowserBO.REMARKS21 = txtVideoRemarks1.Value;
            objClaimsBrowserBO.REMARKS22 = txtVideoRemarks2.Value;
            objClaimsBrowserBO.REMARKS23 = txtVideoRemarks3.Value;
            objClaimsBrowserBO.REMARKS24 = txtVideoRemarks4.Value;
            objClaimsBrowserBO.REMARKS25 = txtVideoRemarks5.Value;

            objHospitalDetailsBO.ADATE = AdmissionDate;
            if (ddlDischargetype.SelectedIndex > 0)
            {
                objExtendedClaimsBO.DISCHARGE_TYPE = ddlDischargetype.SelectedItem.ToString();
            }

            //Added by Nithya on 25/3/2014 - Implants Used
            if (optImplantsUsed.SelectedValue.ToString().ToLower() == "y")
            {
                objExtendedClaimsBO.IMPLANTSUSED = "Y";
                objExtendedClaimsBO.IMPLANTSTYPE = Convert.ToInt32(ddlImplantsType.SelectedItem.Value) > 0 ? ddlImplantsType.SelectedItem.Text.ToString() : string.Empty;
                objExtendedClaimsBO.IMPLANTSNAME = txtImplantsName.Text;

                objExtendedClaimsBO.IMPLANTSOPTION = ddlImplantsOption.SelectedItem.Text;
                objExtendedClaimsBO.IMPLANTSCOUNT = Convert.ToInt32(ddlImplantsCount.SelectedItem.Value);
                objExtendedClaimsBO.IMPLANTSBARCODE = txtImplantsBarCodeNo.Text.ToString();

                DateTime expDate;
                if (txtImplantsExpiryDate.Text.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtImplantsExpiryDate.Text.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate))
                    {
                    }
                    objExtendedClaimsBO.IMPLANTSEXPIRYDATE = expDate.ToString();
                }
                else
                {
                    objExtendedClaimsBO.IMPLANTSEXPIRYDATE = string.Empty;
                }


                FileUpload[] FileUploadDoc = new FileUpload[5] { UploadFileImplants, UploadFileImplants2, UploadFileImplants3, UploadFileImplants4, UploadFileImplants5 };
                ArrFileNames = UploadDocument(FileUploadDoc, refno, "BarCode");
                if (Convert.ToString(ArrFileNames[0]) != null)
                {
                    objExtendedClaimsBO.IMPLANTSBARCODEFILE = Convert.ToString(ArrFileNames[0]);
                }
                else
                {
                    objExtendedClaimsBO.IMPLANTSBARCODEFILE = lnkUploadFileImplants.Text.ToString();
                }

                objExtendedClaimsBO.IMPLANTSTYPE2 = Convert.ToInt32(ddlImplantsType2.SelectedItem.Value) > 0 ? ddlImplantsType2.SelectedItem.Text.ToString() : string.Empty;
                objExtendedClaimsBO.IMPLANTSNAME2 = txtImplantsName2.Text;
                objExtendedClaimsBO.IMPLANTSBARCODE2 = txtImplantsBarCodeNo2.Text.ToString();
                DateTime expDate2;
                if (txtImplantsExpiryDate2.Text.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtImplantsExpiryDate2.Text.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate2))
                    {
                    }
                    objExtendedClaimsBO.IMPLANTSEXPIRYDATE2 = expDate2.ToString();
                }
                else
                {
                    objExtendedClaimsBO.IMPLANTSEXPIRYDATE2 = string.Empty;
                }
                if (Convert.ToString(ArrFileNames[1]) != null)
                {
                    objExtendedClaimsBO.IMPLANTSBARCODEFILE2 = Convert.ToString(ArrFileNames[1]);
                }
                else
                {
                    objExtendedClaimsBO.IMPLANTSBARCODEFILE2 = lnkUploadFileImplants2.Text.ToString();
                }

                objExtendedClaimsBO.IMPLANTSTYPE3 = Convert.ToInt32(ddlImplantsType3.SelectedItem.Value) > 0 ? ddlImplantsType3.SelectedItem.Text.ToString() : string.Empty;
                objExtendedClaimsBO.IMPLANTSNAME3 = txtImplantsName3.Text;
                objExtendedClaimsBO.IMPLANTSBARCODE3 = txtImplantsBarCodeNo3.Text.ToString();
                DateTime expDate3;
                if (txtImplantsExpiryDate3.Text.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtImplantsExpiryDate3.Text.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate3))
                    {
                    }
                    objExtendedClaimsBO.IMPLANTSEXPIRYDATE3 = expDate3.ToString();
                }
                else
                {
                    objExtendedClaimsBO.IMPLANTSEXPIRYDATE3 = string.Empty;
                }
                if (Convert.ToString(ArrFileNames[2]) != null)
                {
                    objExtendedClaimsBO.IMPLANTSBARCODEFILE3 = Convert.ToString(ArrFileNames[2]);
                }
                else
                {
                    objExtendedClaimsBO.IMPLANTSBARCODEFILE3 = lnkUploadFileImplants3.Text.ToString();
                }


                objExtendedClaimsBO.IMPLANTSTYPE4 = Convert.ToInt32(ddlImplantsType4.SelectedItem.Value) > 0 ? ddlImplantsType4.SelectedItem.Text.ToString() : string.Empty;
                objExtendedClaimsBO.IMPLANTSNAME4 = txtImplantsName4.Text;
                objExtendedClaimsBO.IMPLANTSBARCODE4 = txtImplantsBarCodeNo4.Text.ToString();
                DateTime expDate4;
                if (txtImplantsExpiryDate4.Text.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtImplantsExpiryDate4.Text.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate4))
                    {
                    }
                    objExtendedClaimsBO.IMPLANTSEXPIRYDATE4 = expDate4.ToString();
                }
                else
                {
                    objExtendedClaimsBO.IMPLANTSEXPIRYDATE4 = string.Empty;
                }
                if (Convert.ToString(ArrFileNames[3]) != null)
                {
                    objExtendedClaimsBO.IMPLANTSBARCODEFILE4 = Convert.ToString(ArrFileNames[3]);
                }
                else
                {
                    objExtendedClaimsBO.IMPLANTSBARCODEFILE4 = lnkUploadFileImplants4.Text.ToString();
                }

                objExtendedClaimsBO.IMPLANTSTYPE5 = Convert.ToInt32(ddlImplantsType5.SelectedItem.Value) > 0 ? ddlImplantsType5.SelectedItem.Text.ToString() : string.Empty;
                objExtendedClaimsBO.IMPLANTSNAME5 = txtImplantsName5.Text;
                objExtendedClaimsBO.IMPLANTSBARCODE5 = txtImplantsBarCodeNo5.Text.ToString();
                DateTime expDate5;
                if (txtImplantsExpiryDate5.Text.Length > 0)
                {
                    string dformat = "dd/MM/yyyy";
                    string ddDate = txtImplantsExpiryDate5.Text.Trim();
                    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate5))
                    {
                    }
                    objExtendedClaimsBO.IMPLANTSEXPIRYDATE5 = expDate5.ToString();
                }
                else
                {
                    objExtendedClaimsBO.IMPLANTSEXPIRYDATE5 = string.Empty;
                }
                if (Convert.ToString(ArrFileNames[4]) != null)
                {
                    objExtendedClaimsBO.IMPLANTSBARCODEFILE5 = Convert.ToString(ArrFileNames[4]);
                }
                else
                {
                    objExtendedClaimsBO.IMPLANTSBARCODEFILE5 = lnkUploadFileImplants5.Text.ToString();
                }
            }
            else
            {
                objExtendedClaimsBO.IMPLANTSUSED = "N";
                objExtendedClaimsBO.IMPLANTSOPTION = string.Empty;
                objExtendedClaimsBO.IMPLANTSCOUNT = 0;
                //objExtendedClaimsBO.IMPLANTSTYPE = string.Empty;
                //objExtendedClaimsBO.IMPLANTSNAME = string.Empty;
            }
            //END
            
            string status = Convert.ToString(ViewState["status"]);
            string[] ArrFileDischarge = new string[1];
            FileUpload[] FileUploadDischarge = new FileUpload[1] { ftpUploadFiles1 };
            ArrFileDischarge = UploadDocument(FileUploadDischarge, refno, "UDR");
            ClaimHistoryTableBO objClaimHistoryTableBO = new ClaimHistoryTableBO();
            if (Convert.ToString(ArrFileDischarge[0]) != null)
            {
                objClaimHistoryTableBO.DISCHARGE_FILE = Convert.ToString(ArrFileDischarge[0]);
            }
            else
            {
                objClaimHistoryTableBO.DISCHARGE_FILE = lblDischargeFile.Text.ToString();
            }
            objClaimHistoryTableBO.DISCHARGE_REMARKS = txtDischargeRemarks.Text.Trim();

            if (ViewState["DISCHARGE_CONFIRM"].ToString().Equals("Y"))
            {
                objClaimHistoryTableBO.DISCHARGE_CONFIRM = "Y";
            }

            objClaimHistoryTableBO.TREATDOCTOR1 = TxtDocName1.Text.Trim();
            objClaimHistoryTableBO.TREATDOCTOR_DESIGN1 = ddlDocDesign1.SelectedItem.Text.Trim();
            objClaimHistoryTableBO.DOCREGNO1 = txtregno1.Value.Trim();
            objClaimHistoryTableBO.DOCPHNNO1 = txtdphone1.Value.Trim();
            objClaimHistoryTableBO.TREATDOCTOR2 = TxtDocName2.Text.Trim();
            objClaimHistoryTableBO.TREATDOCTOR_DESIGN2 = ddlDocDesign2.SelectedItem.Text.Trim();
            objClaimHistoryTableBO.DOCREGNO2 = txtregno2.Value.Trim();
            objClaimHistoryTableBO.DOCPHNNO2 = txtdphone2.Value.Trim();
            objClaimHistoryTableBO.TREATDOCTOR3 = TxtDocName3.Text.Trim();
            objClaimHistoryTableBO.TREATDOCTOR_DESIGN3 = ddlDocDesign3.SelectedItem.Text.Trim();
            objClaimHistoryTableBO.DOCREGNO3 = txtregno3.Value.Trim();
            objClaimHistoryTableBO.DOCPHNNO3 = txtdphone3.Value.Trim();
            objClaimHistoryTableBO.HIGHENDDRUG = optHighendDrug.SelectedValue.ToString();
            objClaimHistoryTableBO.INVESTIGATION = OptInvestigation.SelectedValue.ToString();

            #region PmJay Transaction
            string jsonPmjay = string.Empty;
            string jsonPmjayNew = string.Empty;
            string HospGrupCode = string.Empty;
            DataTable dtGrpHopcode = new DataTable();

            PmJayBAL ObjPmJayHospGrupBAL = new PmJayBAL();
            dtGrpHopcode = ObjPmJayHospGrupBAL.getHospgrupcode(Convert.ToString(Session["entitycode"]));

            if (dtGrpHopcode.Rows.Count > 0)
            {
                DataRow row = dtGrpHopcode.Rows[0];
                HospGrupCode = Convert.ToString(row["MapperCode"].ToString());
            }
            else
            {
                HospGrupCode = Convert.ToString(Session["entitycode"]);
            }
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
                PmJayTranBO.stateTrnId = refno;
                PmJayTranBO.hospitalId = HospGrupCode;
                PmJayTranBO.nhpmBeneficiaryId = lbltpaid.Text;
                PmJayTranBO.nhpmBeneficiarySrcId = lblpolno.Text;
                PmJayTranBO.nhpmSchemeRenewalId = lbltpaid.Text;
                PmJayTranBO.nhpmBeneficiaryFamilyId = lbltpaid.Text;
                PmJayTranBO.nhpmPatientName = lblpname.Text;
                PmJayTranBO.nhpmPatientAge = !String.IsNullOrEmpty(lblage.Text.Trim()) ? lblage.Text.Trim() : "0";
                PmJayTranBO.nhpmPatientGender = !String.IsNullOrEmpty(lblsex.Text.Trim()) ? lblsex.Text.Trim() : string.Empty;
                PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                PmJayTranBO.nhpmDiagnosisName = objExtendedClaimsBO.FINALDIAG;

                string format = "dd/MM/yyyy h:m tt";
                DateTime aDate;
                string admdate = objHospitalDetailsBO.ADATE;
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);

                if (txtSurgeryDate.Value.Length > 0)
                {
                    DateTime tDate;
                    string ddDate = txtSurgeryDate.Value.Trim() + " " + ddlSurgeryHour.SelectedValue + ":" + TxtSurgeryMin.Text.Trim() + " " + ddlSurgeryAmPm.SelectedItem.Text;
                    if (DateTime.TryParseExact(ddDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                    {
                    }
                    PmJayTranBO.treatmentDate = tDate.ToString(pmjayDateFormat);
                }
                else
                {
                    PmJayTranBO.treatmentDate = aDate.ToString(pmjayDateFormat);
                }

                DateTime dDate;
                string dcdate = objTpaClaimInfoBO.DISCHARGEDATE;
                if (DateTime.TryParseExact(dcdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                {
                }
                PmJayTranBO.dischargeDate = dDate.ToString(pmjayDateFormat);

                PmJayTranBO.treatingDoctorRegNo = ViewState["treatingDoctorRegNo"] != null ? ViewState["treatingDoctorRegNo"].ToString() : string.Empty;
                PmJayTranBO.treatingDoctorName = ViewState["treatingDoctorName"] != null ? ViewState["treatingDoctorName"].ToString() : string.Empty;
                PmJayTranBO.treatingDoctorQualification = ViewState["treatingDoctorQualification"] != null ? ViewState["treatingDoctorQualification"].ToString() : string.Empty;
                PmJayTranBO.trnAmount = objExtendedClaimsBO.BILLTOT;
                PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("CLAIMS", status);
                PmJayTranBO.trnEventDate = trnDate;
                PmJayTranBO.trnDetails = "no";
                PmJayTranBO.aadharVerifiedYN = ViewState["AadhaarSeeding"] != null ? ViewState["AadhaarSeeding"].ToString() : "N";
                PmJayTranBO.enhancementFlag = "N";

                PmJayTranBO.PACKAGE_PRO = ViewState["PACKAGE_PRO"] != null ? ViewState["PACKAGE_PRO"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_RATE = ViewState["PACKAGE_RATE"] != null ? ViewState["PACKAGE_RATE"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_PROC2 = ViewState["PACKAGE_PROC2"] != null ? ViewState["PACKAGE_PROC2"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_RATE2 = ViewState["PACKAGE_RATE2"] != null ? ViewState["PACKAGE_RATE2"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_PROC3 = ViewState["PACKAGE_PROC3"] != null ? ViewState["PACKAGE_PROC3"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_RATE3 = ViewState["PACKAGE_RATE3"] != null ? ViewState["PACKAGE_RATE3"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_PROC4 = ViewState["PACKAGE_PROC4"] != null ? ViewState["PACKAGE_PROC4"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_RATE4 = ViewState["PACKAGE_RATE4"] != null ? ViewState["PACKAGE_RATE4"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_PROC5 = ViewState["PACKAGE_PROC5"] != null ? ViewState["PACKAGE_PROC5"].ToString() : string.Empty;
                PmJayTranBO.PACKAGE_RATE5 = ViewState["PACKAGE_RATE5"] != null ? ViewState["PACKAGE_RATE5"].ToString() : string.Empty;

                PmJayTranBO.tpaCode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : string.Empty;
                PmJayTranBO.userId = Convert.ToString(Session["userid"]);
                PmJayTranBO.cmchistnStatus = status;
                jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);

                #region "PMJAY New API"
                PmJayTransactionNewBO PmJayTranNewBO = new PmJayTransactionNewBO();
                PmJayTranNewBO.stateTrnId = refno;
                PmJayTranNewBO.patientName = lblpname.Text;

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
                if (DateTime.TryParseExact(objHospitalDetailsBO.ADATE, "dd/MM/yyyy h:m tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out adDate))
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
                PmJayTranNewBO.billAmount = objExtendedClaimsBO.BILLTOT;
                PmJayTranNewBO.billDate = String.Empty;
                PmJayTranNewBO.totalClaimAmount = hidTotalClaimAmount.Value.Trim();
                PmJayTranNewBO.insuranceApprovedAmount = hidpreauthamt.Value.Trim();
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
            objClaimHistoryTableBO.trnEventDate = trnDate;
            if (refno.Contains("T") == true)
            {
                string pmjay_reff_no = objClaimsBAL.ClaimReRequestSave_RTA(objPatientInfoDetailsBO, objClaimsBrowserBO, objTpaClaimInfoBO, objExtendedClaimsBO, objHospitalDetailsBO, objClaimHistoryTableBO, MemberID, status, PmJayTranBO, jsonPmjay, jsonPmjayNew);
                if (pmjay_reff_no.Length > 0)
                {
                    ObjPmJayBAL.testTransactionService("CLAIMS", PmJayTranBO, pmjay_reff_no);
                }
            }

            else
            {
                string pmjay_reff_no = objClaimsBAL.ClaimReRequestSave(objPatientInfoDetailsBO, objClaimsBrowserBO, objTpaClaimInfoBO, objExtendedClaimsBO, objHospitalDetailsBO, objClaimHistoryTableBO, MemberID, status, PmJayTranBO, jsonPmjay, jsonPmjayNew);
                if (pmjay_reff_no.Length > 0)
                {
                    ObjPmJayBAL.testTransactionService("CLAIMS", PmJayTranBO, pmjay_reff_no);
                }
            }           

            Session["msg"] = "Re-Request for  " + lblpname.Text + " is Submitted to " + lbltpa.Text + "";
            Response.Redirect("~/PPN/Hospital/UI/HospitalClaimInbox.aspx");
        }
        //catch(Exception ex)
        //{
        //    objClaimsBAL = null;
        //}
        catch (ThreadAbortException ex)
        {
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("SaveData ->  "  + refno  + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
        finally
        {
            objClaimsBAL = null;
            entityBAL = null;
        }
    }
    private string[] UploadDocument(FileUpload[] FileUploadDoc, string reffno, string uploadType )
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[5];
        string strFilename = string.Empty;
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        int hid = objClaimsBAL.GetClaimsHistoryId(reffno);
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
                strFilename = reffno + "_" + hid + "_" + uploadType + "_" + strFilename;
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
    private void FillFileUploadLabel()
    {
		objClaimsBAL = new ClaimsBAL();
        string refNo = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
		int hid = objClaimsBAL.GetClaimsHistoryId(refNo);
        # region File Upload
        string SaveLocationDir = fBAL.getUploadPath("CLAIMS"); //added by Karthick on 15-12-2014 - file upload download
        FileArr = (string[])ViewState["FileArr"];
        FileVidArr = (string[])ViewState["FileVideoArr"];

        if (File1.Enabled)
        {
            if ((File1.PostedFile != null) && (File1.PostedFile.ContentLength > 0))
            {
                //LBLFile1.Text = File1.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File1.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UDS_" + localPath;
                File1.PostedFile.SaveAs(SaveLocation);
                FileArr[0] = refNo + "_" + hid + "_UDS_" + localPath;
            }
        }

        if (File2.Enabled)
        {
            if ((File2.PostedFile != null) && (File2.PostedFile.ContentLength > 0))
            {
                //LBLFile2.Text = File2.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File2.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UDS_" + localPath;
                File2.PostedFile.SaveAs(SaveLocation);
                FileArr[1] = refNo + "_" + hid + "_UDS_" + localPath;
            }
        }

        if (File3.Enabled)
        {
            if ((File3.PostedFile != null) && (File3.PostedFile.ContentLength > 0))
            {
                //LBLFile3.Text = File3.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File3.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UDS_" + localPath;
                File3.PostedFile.SaveAs(SaveLocation);
                FileArr[2] = refNo + "_" + hid + "_UDS_" + localPath;
            }
        }

        if (File4.Enabled)
        {
            if ((File4.PostedFile != null) && (File4.PostedFile.ContentLength > 0))
            {
                //LBLFile4.Text = File4.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File4.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UDS_" + localPath;
                File4.PostedFile.SaveAs(SaveLocation);
                FileArr[3] = refNo + "_" + hid + "_UDS_" + localPath;
            }
        }

        if (File5.Enabled)
        {
            if ((File5.PostedFile != null) && (File5.PostedFile.ContentLength > 0))
            {
                //LBLFile5.Text = File5.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File5.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UDS_" + localPath;
                File5.PostedFile.SaveAs(SaveLocation);
                FileArr[4] = refNo + "_" + hid + "_UDS_" + localPath;
            }
        }

        if (File6.Enabled)
        {
            if ((File6.PostedFile != null) && (File6.PostedFile.ContentLength > 0))
            {
                //LBLFile6.Text = File6.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File6.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UIR_" + localPath;
                File6.PostedFile.SaveAs(SaveLocation);
                FileArr[5] = refNo + "_" + hid + "_UIR_" + localPath;
            }
        }

        if (File7.Enabled)
        {
            if ((File7.PostedFile != null) && (File7.PostedFile.ContentLength > 0))
            {
                //LBLFile7.Text = File7.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File7.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UIR_" + localPath;
                File7.PostedFile.SaveAs(SaveLocation);
                FileArr[6] = refNo + "_" + hid + "_UIR_" + localPath;
            }
        }

        if (File8.Enabled)
        {
            if ((File8.PostedFile != null) && (File8.PostedFile.ContentLength > 0))
            {
                //LBLFile8.Text = File8.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File8.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UIR_" + localPath;
                File8.PostedFile.SaveAs(SaveLocation);
                FileArr[7] = refNo + "_" + hid + "_UIR_" + localPath;
            }
        }

        if (File9.Enabled)
        {
            if ((File9.PostedFile != null) && (File9.PostedFile.ContentLength > 0))
            {
                //LBLFile9.Text = File9.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File9.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UIR_" + localPath;
                File9.PostedFile.SaveAs(SaveLocation);
                FileArr[8] = refNo + "_" + hid + "_UIR_" + localPath;
            }
        }

        if (File10.Enabled)
        {
            if ((File10.PostedFile != null) && (File10.PostedFile.ContentLength > 0))
            {
                //LBLFile10.Text = File10.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File10.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UIR_" + localPath;
                File10.PostedFile.SaveAs(SaveLocation);
                FileArr[9] = refNo + "_" + hid + "_UIR_" + localPath;
            }
        }

        if (File11.Enabled)
        {
            if ((File11.PostedFile != null) && (File11.PostedFile.ContentLength > 0))
            {
                //LBLFile11.Text = File11.PostedFile1.File1Name;
                string message = System.IO.Path.GetFileName(File11.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UBP_" + localPath;
                File11.PostedFile.SaveAs(SaveLocation);
                FileArr[10] = refNo + "_" + hid + "_UBP_" + localPath;
            }
        }

        if (File12.Enabled)
        {
            if ((File12.PostedFile != null) && (File12.PostedFile.ContentLength > 0))
            {
                //LBLFile12.Text = File12.PostedFile1.File1Name;
                string message = System.IO.Path.GetFileName(File12.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UBP_" + localPath;
                File12.PostedFile.SaveAs(SaveLocation);
                FileArr[11] = refNo + "_" + hid + "_UBP_" + localPath;
            }
        }

        if (File13.Enabled)
        {
            if ((File13.PostedFile != null) && (File13.PostedFile.ContentLength > 0))
            {
                //LBLFile13.Text = File13.PostedFile1.File1Name;
                string message = System.IO.Path.GetFileName(File13.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UBP_" + localPath;
                File13.PostedFile.SaveAs(SaveLocation);
                FileArr[12] = refNo + "_" + hid + "_UBP_" + localPath;
            }
        }

        if (File14.Enabled)
        {
            if ((File14.PostedFile != null) && (File14.PostedFile.ContentLength > 0))
            {
                //LBLFile14.Text = File14.PostedFile1.File1Name;
                string message = System.IO.Path.GetFileName(File14.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UBP_" + localPath;
                File14.PostedFile.SaveAs(SaveLocation);
                FileArr[13] = refNo + "_" + hid + "_UBP_" + localPath;
            }
        }

        if (File15.Enabled)
        {
            if ((File15.PostedFile != null) && (File15.PostedFile.ContentLength > 0))
            {
                //LBLFile15.Text = File15.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File15.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UBP_" + localPath;
                File15.PostedFile.SaveAs(SaveLocation);
                FileArr[14] = refNo + "_" + hid + "_UBP_" + localPath;
            }
        }


        if (File16.Enabled)
        {
            if ((File16.PostedFile != null) && (File16.PostedFile.ContentLength > 0))
            {
                //LBLFile16.Text = File16.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File16.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_URE_" + localPath;
                File16.PostedFile.SaveAs(SaveLocation);
                FileArr[15] = refNo + "_" + hid + "_URE_" + localPath;
            }
        }

        if (File17.Enabled)
        {
            if ((File17.PostedFile != null) && (File17.PostedFile.ContentLength > 0))
            {
                //LBLFile17.Text = File17.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File17.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_URE_" + localPath;
                File17.PostedFile.SaveAs(SaveLocation);
                FileArr[16] = refNo + "_" + hid + "_URE_" + localPath;
            }
        }

        if (File18.Enabled)
        {
            if ((File18.PostedFile != null) && (File18.PostedFile.ContentLength > 0))
            {
                //LBLFile18.Text = File18.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File18.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_URE_" + localPath;
                File18.PostedFile.SaveAs(SaveLocation);
                FileArr[17] = refNo + "_" + hid + "_URE_" + localPath;
            }
        }

        if (File19.Enabled)
        {
            if ((File19.PostedFile != null) && (File19.PostedFile.ContentLength > 0))
            {
                //LBLFile19.Text = File19.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File19.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_URE_" + localPath;
                File19.PostedFile.SaveAs(SaveLocation);
                FileArr[18] = refNo + "_" + hid + "_URE_" + localPath;
            }
        }

        if (File20.Enabled)
        {
            if ((File20.PostedFile != null) && (File20.PostedFile.ContentLength > 0))
            {
                //LBLFile20.Text = File20.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(File20.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_URE_" + localPath;
                File20.PostedFile.SaveAs(SaveLocation);
                FileArr[19] = refNo + "_" + hid + "_URE_" + localPath;
            }
        }

        if (FileVideo1.Enabled)
        {
            if ((FileVideo1.PostedFile != null) && (FileVideo1.PostedFile.ContentLength > 0))
            {
                //LBLFile20.Text = File20.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(FileVideo1.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UVF_" + localPath;
                FileVideo1.PostedFile.SaveAs(SaveLocation);
                FileVidArr[0] = refNo + "_" + hid + "_UVF_" + localPath;
            }
        }

        if (FileVideo2.Enabled)
        {
            if ((FileVideo2.PostedFile != null) && (FileVideo2.PostedFile.ContentLength > 0))
            {
                //LBLFile20.Text = File20.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(FileVideo2.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UVF_" + localPath;
                FileVideo2.PostedFile.SaveAs(SaveLocation);
                FileVidArr[1] = refNo + "_" + hid + "_UVF_" + localPath;
            }
        }

        if (FileVideo3.Enabled)
        {
            if ((FileVideo3.PostedFile != null) && (FileVideo3.PostedFile.ContentLength > 0))
            {
                //LBLFile20.Text = File20.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(FileVideo3.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UVF_" + localPath;
                FileVideo3.PostedFile.SaveAs(SaveLocation);
                FileVidArr[2] = refNo + "_" + hid + "_UVF_" + localPath;
            }
        }

        if (FileVideo4.Enabled)
        {
            if ((FileVideo4.PostedFile != null) && (FileVideo4.PostedFile.ContentLength > 0))
            {
                //LBLFile20.Text = File20.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(FileVideo4.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UVF_" + localPath;
                FileVideo4.PostedFile.SaveAs(SaveLocation);
                FileVidArr[3] = refNo + "_" + hid + "_UVF_" + localPath;
            }
        }

        if (FileVideo5.Enabled)
        {
            if ((FileVideo5.PostedFile != null) && (FileVideo5.PostedFile.ContentLength > 0))
            {
                //LBLFile20.Text = File20.PostedFile.FileName;
                string message = System.IO.Path.GetFileName(FileVideo5.PostedFile.FileName);
                int last = message.LastIndexOf(@"\");
                int length = message.Length;
                string localPath = message.Substring(last + 1, (length - last) - 1);
                localPath = objUnZipFile.ReplaceSpecialCharacters(localPath);
                string SaveLocation = SaveLocationDir + refNo + "_" + hid + "_UVF_" + localPath;
                FileVideo5.PostedFile.SaveAs(SaveLocation);
                FileVidArr[4] = refNo + "_" + hid + "_UVF_" + localPath;
            }
        }

        ViewState["FileArr"] = FileArr;
        ViewState["FileVideoArr"] = FileVidArr;
        #endregion
    }

    private bool Validate()
    {
        bool Validate = false;
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();        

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
            string admDateFormated = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            if (DateTime.TryParseExact(admDateFormated, admformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out admDate))
            {
            }
            DateTime disDate;
            string disformat = "dd/MM/yyyy h:m tt";
            string disDateFormated = txtToDate.Value.Trim() + " " + ddlhour2.SelectedValue + ":" + Txtmin2.Text.Trim() + " " + ddlampm2.SelectedItem.Text;
            if (DateTime.TryParseExact(disDateFormated, disformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out disDate))
            {
            }
            //if (surDate < admDate)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Surgery Date should be Greater than or equal to Admission date');", true);
            //    return false;
            //}
            //if (surDate > disDate)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Surgery Date should be Less than or equal to Discharge date');", true);
            //    return false;
            //}
            if (surDate < admDate || surDate > disDate)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Date of surgery should be between Date of Admission and Date of Discharge.');", true);
                return false;
            }
        }

        FileUpload[] fileControls = {File1, File2, File3, File4, File5,File6, File7, File8, File9, File10,File11, File12, File13, File14, File15, File16, File17, File18, File19, File20 };
        //Upload file validation
        //Added by karthi on 28/04/2014 - upload video files
        for (int i = 0; i < 20; i++)
        {
            if (fileControls[i].PostedFile != null)
            {
                string chkname = System.IO.Path.GetFileName(fileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    //added by Karthick on 25-06-2015 - file upload validation same file name
                    for (int k = 0; k < 20; k++)
                    {
                        if (i != k && fileControls[k].PostedFile != null)
                        {
                            if (fileControls[i].PostedFile.FileName.ToLower().Equals(fileControls[k].PostedFile.FileName.ToLower()))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName contains " + fileControls[k].PostedFile.FileName + " dupliacte...');", true);
                                return false;
                            }
                        }
                    }
                    if (fileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + fileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...');", true);
                        return false;
                    }	
                    if ((fileControls[i].PostedFile.ContentLength > 0) && (fileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(fileControls[i].PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(fileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpeg and jpg File Format is Allowed. Please check file " +  fileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB');", true);
                        return false;
                    }
                }
            }
        }

        //Lblmsg.Text = "Please Upload atleast One File";
        //for (int i = 0; i < 20; i++)
        //{
        //    if ((fileControls[i].PostedFile != null) && (fileControls[i].PostedFile.ContentLength > 0))
        //    {
        //        Lblmsg.Text = "";
        //        Validate = true;
        //        break;
        //    }
        //}
        int intDisabledFile = 0;
        for (int i = 0; i < 20; i++)
        {
            if (fileControls[i].Enabled == false)  
            {
                intDisabledFile++;
            }
        }
        if (intDisabledFile == 20)
        {
            Validate = true;
        }


        if (intDisabledFile != 20)
        {
            bool uploadflag = false;
            for (int i = 0; i < 20; i++)
            {
                if ((fileControls[i].PostedFile != null) && (fileControls[i].PostedFile.ContentLength > 3))
                {
                    uploadflag = true;
                    Validate = true;
                    break;
                }
            }
            //if (uploadflag == false)
            //{

            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File is not uploaded it's optional if needed please upload... ');", true);
            //    return false;
            //}
            Validate = true;
        }
        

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
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName contains " + VideofileControls[k].PostedFile.FileName + " dupliacte... ');", true);
                                return false;
                            }
                        }
                    }
                    if (VideofileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + VideofileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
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
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Viduploadinmb + " MB');", true);
                        return false;
                    }
                }
            }
        }
        ////Upload file validation
        //Lblmsg.Text = "Please Upload atleast One File";
        //for (int i = 0; i < 5; i++)
        //{
        //    if ((VideofileControls[i].PostedFile != null) && (VideofileControls[i].PostedFile.ContentLength > 0))
        //    {
        //        Lblmsg.Text = "";
        //        Validate = true;
        //        break;
        //    }
        //}
        //int intDisabledVideoFile = 0;
        //for (int i = 0; i < 5; i++)
        //{
        //    if (VideofileControls[i].Disabled == true)
        //    {
        //        intDisabledVideoFile++;
        //    }
        //}
        //if (intDisabledVideoFile == 5)
        //{
        //    Validate = true;
        //}
        if (TxtDocName1.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocName1.Text.Trim()))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( " + specialCharError + " in Treating Doctor (Dr).);", true);
            return false;
        }
        if (ddlDocDesign1.SelectedIndex == 0) //Added by Nithya on 02/03/2017
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Doctor Designation.');", true);
            return false;
        }

        if (txtregno1.Value.Trim().Length < 3)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Doctor Registration No.');", true);
            txtregno1.Focus();
            return false;
        }
        if (txtregno1.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno1.Value.Trim()))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( " + specialCharError + " in Doctor Registration No.');", true);
            return false;
        }

        if (txtdphone1.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdphone1.Value.Trim()))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( " + specialCharError + " in Doctor's Phone No.);", true);
            return false;
        }

        if (TxtDocName2.Text.Trim().Length > 0 || txtregno2.Value.Trim().Length > 0 || ddlDocDesign2.SelectedIndex != 0)
        {
            if (TxtDocName2.Text.Trim().Length < 3) //remove else by Nithya on 26/8/2014
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Treating Doctor Name2.');", true);
                return false;
            }
            if (TxtDocName2.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocName2.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Treating Doctor2 (Dr).); ", true);
                return false;
            }
            if (ddlDocDesign2.SelectedIndex == 0) //Added by Nithya on 02/03/2017
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Doctor Designation 2.');", true);
                return false;
            }
            if (txtregno2.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Doctor Registration No 2.');", true);
                txtregno2.Focus();
                return false;
            }
            if (txtregno2.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno2.Value.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Doctor Registration No 2.);", true);
                return false;
            }
        }
        if (txtdphone2.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdphone2.Value.Trim()))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Doctor's Phone No 2.);", true);
            return false;
        }
        if (TxtDocName3.Text.Trim().Length > 0 || txtregno3.Value.Trim().Length > 0 || ddlDocDesign3.SelectedIndex != 0)
        {
            if (TxtDocName3.Text.Trim().Length < 3) //remove else by Nithya on 26/8/2014
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Treating Doctor Name3.');", true);
                return false;
            }
            if (TxtDocName3.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocName3.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Treating Doctor3 (Dr).); ", true);
                return false;
            }
            if (ddlDocDesign3.SelectedIndex == 0) //Added by Nithya on 02/03/2017
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Doctor Designation 3.');", true);
                return false;
            }
            if (txtregno3.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Doctor Registration No 3.');", true);
                txtregno3.Focus();
                return false;
            }
            if (txtregno3.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno3.Value.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Doctor Registration No 3.);", true);
                return false;
            }
        }
        if (txtdphone3.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdphone3.Value.Trim()))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(" + specialCharError + " in Doctor's Phone No 3.);", true);
            return false;
        }

        if (txtFromDate.Value.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Admission Date";
            return false;
        }
        else if (txtToDate.Value.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Discharge Date";
            return false;
        }
        ////else if (TextPholder.Text.Trim().Length < 3)
        ////{
        ////    Lblmsg.Text = "Please Enter Main Member Name";
        ////    Validate = false;
        ////}
        else if (TextPolicyno.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Policy Number";
            return false;
        }
        else if (TextFinalDiag.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Final Diagnosis";
            return false;
        }

        if (txtToDate.Value.Trim().Length > 3)
        {
            DateTime Sdate;
            string dformat = "dd/MM/yyyy h:m tt";

            Txtmin2.Text = Txtmin2.Text.Trim().Length == 0 ? "0" : Txtmin2.Text.Trim();
            Txtmin2.Text = Convert.ToInt32(Txtmin2.Text) < 0 ? "0" : Txtmin2.Text;
            Txtmin2.Text = Convert.ToInt32(Txtmin2.Text) > 59 ? "59" : Txtmin2.Text;
            string ddDate = txtToDate.Value.Trim() + " " + ddlhour2.SelectedValue + ":" + Txtmin2.Text.Trim() + " " + ddlampm2.SelectedItem.Text;
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out Sdate))
            {
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Discharge Date format is wrong ');", true);
                return false;
            }
        }

        if (txtFromDate.Value.Length > 5 && txtToDate.Value.Length > 5)
        {
            DateTime admDate;
            string admformat = "dd/MM/yyyy h:m tt";
            string admDateFormated = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            if (DateTime.TryParseExact(admDateFormated, admformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out admDate))
            {
            }
            DateTime disDate;
            string disformat = "dd/MM/yyyy h:m tt";
            string disDateFormated = txtToDate.Value.Trim() + " " + ddlhour2.SelectedValue + ":" + Txtmin2.Text.Trim() + " " + ddlampm2.SelectedItem.Text;
            if (DateTime.TryParseExact(disDateFormated, disformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out disDate))
            {
            }
            if (disDate < admDate)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Discharge Date should be greater than Admission Date.');", true);
                return false;
            }
        }

        if (txtFollowUpDate.Value.Length > 5)
        {
            string dformat = "dd/MM/yyyy";
            DateTime dDate;
            string ddDate = txtFollowUpDate.Value.Trim();
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
            {
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Followup Date format is wrong ');", true);
                return false;
            }
        }
        if (!(optTreatmentType.SelectedValue.ToLower() == "m" || optTreatmentType.SelectedValue.ToLower() == "s"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Treatement Type ');", true);
            return false;
        }
        if (optTreatmentType.SelectedValue.ToLower() == "s")
        {
            if (txtSurgeryDate.Value.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Surgery Date and Time ');", true);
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Surgery Date format is wrong ');", true);
                    return false;
                }
            }
        }

        //Added by Nithya on 25/3/2014 - Implants Used
        if (optImplantsUsed.SelectedValue.ToLower() != "y" && optImplantsUsed.SelectedValue.ToLower() != "n")
        {
            Lblmsg.Text = "Please select Implants Used'";
            return false;
        }
        if (optImplantsUsed.SelectedValue.ToLower() == "y")
        {
                        /*if (ddlImplantsType.SelectedValue == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Implants Type');", true);
                return false;
            }
            if (txtImplantsName.Text.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Implants Name/Brand Name/Model');", true);
                return false;
            }*/
            //END

            if (ddlImplantsOption.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Implants option ');", true);
                ddlImplantsOption.Focus();
                return false;
            }
            if (ddlImplantsOption.SelectedItem.Text.ToLower() == "stent" || ddlImplantsOption.SelectedItem.Text.ToLower() == "other implant")
            {
                if (ddlImplantsCount.SelectedIndex == 0 && ddlImplantsOption.SelectedItem.Text.ToLower() == "stent")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select No of Stend Used ');", true);
                    ddlImplantsCount.Focus();
                    return false;
                }

                int cnt = ddlImplantsOption.SelectedItem.Text.ToLower() == "other implant" ? 1 : ddlImplantsCount.SelectedIndex;
                DropDownList[] imptype = new DropDownList[5] { ddlImplantsType, ddlImplantsType2, ddlImplantsType3, ddlImplantsType4, ddlImplantsType5 };
                TextBox[] impname = new TextBox[5] { txtImplantsName, txtImplantsName2, txtImplantsName3, txtImplantsName4, txtImplantsName5 };
                TextBox[] impbarcode = new TextBox[5] { txtImplantsBarCodeNo, txtImplantsBarCodeNo2, txtImplantsBarCodeNo3, txtImplantsBarCodeNo4, txtImplantsBarCodeNo5 };
                TextBox[] impexpdate = new TextBox[5] { txtImplantsExpiryDate, txtImplantsExpiryDate2, txtImplantsExpiryDate3, txtImplantsExpiryDate4, txtImplantsExpiryDate5 };
                FileUpload[] upfileControls = new FileUpload[5] { UploadFileImplants, UploadFileImplants2, UploadFileImplants3, UploadFileImplants4, UploadFileImplants5 };
                LinkButton[] lnkfileControls = { lnkUploadFileImplants, lnkUploadFileImplants2, lnkUploadFileImplants3, lnkUploadFileImplants4, lnkUploadFileImplants5 };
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
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select implants type " + (i + 1) + " ');", true);
                        return false;
                    }
                    if (impname[i].Text.Trim().Length == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter Name/Brand Name/Model " + (i + 1) + " ');", true);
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
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter Bar Code Number " + (i + 1) + " ');", true);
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
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select Expiry Date" + (i + 1) + " ');", true);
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
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Expiry Date" + (i + 1) + " should be greater than current date');", true);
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
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Expiry date" + (i + 1) + " should be greater than or equal to surgery date ');", true);
                                return false;
                            }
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
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded Bar Code Image or Sticker Name " + upfileControls[i].PostedFile.FileName + " is dupliacted ');", true);
                                        return false;
                                    }
                                }
                            }
		                    if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
		                    {
		                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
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
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded Bar Code Image or Sticker With Size Less Than or Equal to " + Uploadinmb + " MB');", true);
                                return false;
                            }
                        }
                        else
                        {
                            if (lnkfileControls[i].Text.Length == 0)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload Bar Code Image or Sticker ');", true);
                                return false;
                            }
                        }
                    }
                    else
                    {
                        if (lnkfileControls[i].Text.Length == 0)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload Bar Code Image or Sticker ');", true);
                            return false;
                        }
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
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Expiry date" + (i + 1) + " should be greater than current date ');", true);
                            return false;
                        }
                    }
                }


            }           


           
        }
        //END

        TextBox[] spChar = new TextBox[] { TextPholder, TextPolicyno, TextFinalDiag, TextProcedureDesc, txtDischargeRemarks };
        string[] spCharText = new string[] { "Employee/ Primary Insured/ Main Member Name", "Policy No./Family Card No", "Final Diagnosis", "Procedure description", "Discharge Summary Remarks" };
        for (int i = 0; i < spChar.Length; i++)
        {
            if (spChar[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(spChar[i].Text.Trim()))
                {
                    Lblmsg.Text = specialCharError + " in " + spCharText[i] + ".";
                    return false;
                }
            }
        }

        double result = 0;
        if (TxtClaimBillAmt.Text.Trim().Length > 0)
        {
            if (!double.TryParse(TxtClaimBillAmt.Text.Trim(), out result))
            {
                Lblmsg.Text = "Enter Total Claimed Bill Amount in numbers.";
                return false;
            }
        }

        HtmlInputText[] spRemarks = new HtmlInputText[] { txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8, txtremark9, txtremark10, txtremark11, txtremark12, txtremark13, txtremark14, txtremark15, txtremark16, txtremark17, txtremark18, txtremark19, txtremark20, txtVideoRemarks1, txtVideoRemarks2, txtVideoRemarks3, txtVideoRemarks4, txtVideoRemarks5 };
        string[] spRemarksText = new string[] { "Upload Claim Reports 1", "Upload Claim Reports 2", "Upload Claim Reports 3", "Upload Claim Reports 4", "Upload Claim Reports 5", "Upload Investigation Reports 1", "Upload Investigation Reports 2", "Upload Investigation Reports 3", "Upload Investigation Reports 4", "Upload Investigation Reports 5", "Upload Bills & Prescriptions 1", "Upload Bills & Prescriptions 2", "Upload Bills & Prescriptions 3", "Upload Bills & Prescriptions 4", "Upload Bills & Prescriptions 5", "More Information 1", "More Information 2", "More Information 3", "More Information 4", "More Information 5", "Upload Video Files 1", "Upload Video Files 2", "Upload Video Files 3", "Upload Video Files 4", "Upload Video Files 5" };
        for (int i = 0; i < spRemarks.Length; i++)
        {
            if (spRemarks[i].Value.Trim().Length > 0 && spRemarks[i].Visible == true)
            {
                if (!objHelperBAL.checkSpecialChar(spRemarks[i].Value.Trim()))
                {
                    Lblmsg.Text = specialCharError + " in " + spRemarksText[i] + ".";
                    return false;
                }
            }
        }
         
            string disname = "";
            disname = System.IO.Path.GetFileName(ftpUploadFiles1.PostedFile.FileName);
            if (disname != "")
            {


                if (ftpUploadFiles1.PostedFile.FileName.Length > upload_filelength)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + ftpUploadFiles1.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                    return false;
                }
                if ((ftpUploadFiles1.PostedFile.ContentLength > 0) && (ftpUploadFiles1.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    //string fileExt = System.IO.Path.GetExtension(ftpUploadFiles1.PostedFile.FileName);
                    if (objUnZipFile.CheckFileExtension(ftpUploadFiles1) == false)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only PDF,JPEG and JPG File Format is Allowed. Please check file " + ftpUploadFiles1.PostedFile.FileName + ".');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Discharge Summary File Size Less Than or Equal to " + Uploadinmb + " MB');", true);
                    return false;
                }
            }
            
        
        return Validate;
    }
    #endregion
}
