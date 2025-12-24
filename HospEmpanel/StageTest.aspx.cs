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
using System.Globalization;
using System.Text;
using System.Threading;
using System.IO;
using RN.CLAIM_MODEL;
using System.Collections.Generic;

public partial class HospEmpanel_StageTest : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    //HelperBAL objHelperBAL = new HelperBAL();
    HelperDateUI objHelperDateUI = null;
    BanksBAL objBanksBAL = null;
    PackageBAL objPackageBAL = null;
    //HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    //HospitalEmpanelPackageRateListBAL objHospitalEmpanelPackageRateListBAL = null;

    HEM_Model objRehabilitationDetails = null;


    HospEmpanelRehabBO objHospEmpanelRehabBO = null;
    HospEmpanelRehab1BO objHospEmpanelRehab1BO = null;
    HospEmpanelRehab2BO objHospEmpanelRehab2BO = null;
    HospEmpanelRehab3BO objHospEmpanelRehab3BO = null;
    int cachexp = 5;
    string DefaultPayerCode = ConfigurationManager.AppSettings["DefaultPayerCode"].ToString();
    string DefaultPayerSchemeCode = ConfigurationManager.AppSettings["DefaultPayerSchemeCode"].ToString();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Uploadinmb = 0;
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
    UnZipFile objUnZipFile = new UnZipFile();
    Err_Log appErr = new Err_Log();
    string[] filename = new string[8];
    DownloadBAL fBAL = new DownloadBAL();
    string SaveLocation = "";
    string specialCharError = "";
    string Temppath = ConfigurationManager.AppSettings["TempFolder"];
    string userRole = string.Empty;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        Rbt.Visible = false;
        RbtDoc.Visible = false;
        RbtInfra.Visible = false;
        RbtStaff.Visible = false;
        RbtOthStaf.Visible = false;
        RbtOccTher.Visible = false;
        RbtPhy.Visible = false;
        RbtSpeech.Visible = false;
        RbtSplEdu.Visible = false;
        RbtSenInt.Visible = false;
        RbtNeucon.Visible = false;
        RbtIntellDis.Visible = false;
        RbtPlay.Visible = false;
        RbtCMCHISReq.Visible = false;

        ViewState["upload_size"] = UploadFileMaxSize.ToString();
        ViewState["upload_filelength"] = upload_filelength.ToString();
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        //lblfileupload1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        //lblfileupload2.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        //lblfileupload3.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        //lblfileupload4.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        //lblfileupload5.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        //lblfileupload6.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        //lblfileupload7.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        //lblfileupload8.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";


        if (!IsPostBack)
        {
            if (Request.QueryString["refno"] != null)
            {
                objRehabilitationDetails = new HEM_Model();
                string strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                string strHid = string.Empty;
                if (objRehabilitationDetails.CheckBlackList(strRefno) != true)
                {
                    userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
                    ViewState["REFNO"] = strRefno;
                    if (Request.QueryString["HID"] != null)
                    {
                        strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString()); //Request.QueryString["HID"].ToString();
                    }
                    else
                    {
                        strHid = objRehabilitationDetails.GetHidwithdraft(strRefno);
                        strHid = strHid.Trim('"');
                    }
                    ViewState["HID"] = Convert.ToString(strHid);

                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Kindly note down refno " + Convert.ToString(ViewState["REFNO"]) + " for your reference')", true);
                    
                    GetEmpanelmentData(strRefno, strHid);
                    GetRehabilitationData(strRefno, strHid);
                }
                else
                {
                    divmessage.Attributes.Add("class", "alert alert-danger"); lblmsg.Text = "Invalid Ref Id.";
                }
            }
            else
            {
                Response.Redirect(QueryStringModule.Encrypt("Stage1.aspx?payercode=T_18193&payerschemecode=116935"));
            }
        }
        //Vicky {File Upload Logic}
        try
        {
            if (RadioButtonList1.SelectedValue == "Y")
            {
                Rbt.Visible = true;
                RbtDoc.Visible = true;
                RbtInfra.Visible = true;
                RbtStaff.Visible = true;
                RbtOthStaf.Visible = true;
                RbtOccTher.Visible = true;
                RbtPhy.Visible = true;
                RbtSpeech.Visible = true;
                RbtSplEdu.Visible = true;
                RbtSenInt.Visible = true;
                RbtNeucon.Visible = true;
                RbtIntellDis.Visible = true;
                RbtPlay.Visible = true;
                RbtCMCHISReq.Visible = true;
            }
            else
            {
                Rbt.Visible = false;
                RbtDoc.Visible = false;
                RbtInfra.Visible = false;
                RbtStaff.Visible = false;
                RbtOthStaf.Visible = false;
                RbtOccTher.Visible = false;
                RbtPhy.Visible = false;
                RbtSpeech.Visible = false;
                RbtSplEdu.Visible = false;
                RbtSenInt.Visible = false;
                RbtNeucon.Visible = false;
                RbtIntellDis.Visible = false;
                RbtPlay.Visible = false;
                RbtCMCHISReq.Visible = false;
            }

            #region Session-FileUpload1
            if (Session["fileupload1"] == null && fileupload1.HasFile)
            {
                Session["fileupload1"] = fileupload1;
                lbl_fileupload1.Text = fileupload1.FileName;
                fileupload1.SaveAs(Temppath + @"\" + fileupload1.FileName);
            }
            else if (Session["fileupload1"] != null && (!fileupload1.HasFile))
            {
                fileupload1 = (FileUpload)Session["fileupload1"];
                lbl_fileupload1.Text = fileupload1.FileName;
            }
            else if (fileupload1.HasFile)
            {
                Session["fileupload1"] = fileupload1;
                lbl_fileupload1.Text = fileupload1.FileName;
            }
            #endregion
            #region Session-fileupload2
            if (Session["fileupload2"] == null && fileupload2.HasFile)
            {
                Session["fileupload2"] = fileupload2;
                lbl_fileupload2.Text = fileupload2.FileName;
                fileupload2.SaveAs(Temppath + @"\" + fileupload2.FileName);
            }
            else if (Session["fileupload2"] != null && (!fileupload2.HasFile))
            {
                fileupload2 = (FileUpload)Session["fileupload2"];
                lbl_fileupload2.Text = fileupload2.FileName;
            }
            else if (fileupload2.HasFile)
            {
                Session["fileupload2"] = fileupload2;
                lbl_fileupload2.Text = fileupload2.FileName;
            }
            #endregion
            #region Session-fileupload3
            if (Session["fileupload3"] == null && fileupload3.HasFile)
            {
                Session["fileupload3"] = fileupload3;
                lbl_fileupload3.Text = fileupload3.FileName;
                fileupload3.SaveAs(Temppath + @"\" + fileupload3.FileName);
            }
            else if (Session["fileupload3"] != null && (!fileupload3.HasFile))
            {
                fileupload3 = (FileUpload)Session["fileupload3"];
                lbl_fileupload3.Text = fileupload3.FileName;
            }
            else if (fileupload3.HasFile)
            {
                Session["fileupload3"] = fileupload3;
                lbl_fileupload3.Text = fileupload3.FileName;
            }
            #endregion
            #region Session-fileupload4
            if (Session["fileupload4"] == null && fileupload4.HasFile)
            {
                Session["fileupload4"] = fileupload4;
                lbl_fileupload4.Text = fileupload4.FileName;
                fileupload4.SaveAs(Temppath + @"\" + fileupload4.FileName);
            }
            else if (Session["fileupload4"] != null && (!fileupload4.HasFile))
            {
                fileupload4 = (FileUpload)Session["fileupload4"];
                lbl_fileupload4.Text = fileupload4.FileName;
            }
            else if (fileupload4.HasFile)
            {
                Session["fileupload4"] = fileupload4;
                lbl_fileupload4.Text = fileupload4.FileName;
            }
            #endregion
            #region Session-fileupload5
            if (Session["fileupload5"] == null && fileupload5.HasFile)
            {
                Session["fileupload5"] = fileupload5;
                lbl_fileupload5.Text = fileupload5.FileName;
                fileupload5.SaveAs(Temppath + @"\" + fileupload5.FileName);
            }
            else if (Session["fileupload5"] != null && (!fileupload5.HasFile))
            {
                fileupload5 = (FileUpload)Session["fileupload5"];
                lbl_fileupload5.Text = fileupload5.FileName;
            }
            else if (fileupload5.HasFile)
            {
                Session["fileupload5"] = fileupload5;
                lbl_fileupload5.Text = fileupload5.FileName;
            }
            #endregion
            #region Session-fileupload6
            if (Session["fileupload6"] == null && fileupload6.HasFile)
            {
                Session["fileupload6"] = fileupload6;
                lbl_fileupload6.Text = fileupload6.FileName;
                fileupload6.SaveAs(Temppath + @"\" + fileupload6.FileName);
            }
            else if (Session["fileupload6"] != null && (!fileupload6.HasFile))
            {
                fileupload6 = (FileUpload)Session["fileupload6"];
                lbl_fileupload6.Text = fileupload6.FileName;
            }
            else if (fileupload6.HasFile)
            {
                Session["fileupload6"] = fileupload6;
                lbl_fileupload6.Text = fileupload6.FileName;
            }
            #endregion
            #region Session-fileupload7
            if (Session["fileupload7"] == null && fileupload7.HasFile)
            {
                Session["fileupload7"] = fileupload7;
                lbl_fileupload7.Text = fileupload7.FileName;
                fileupload7.SaveAs(Temppath + @"\" + fileupload7.FileName);
            }
            else if (Session["fileupload7"] != null && (!fileupload7.HasFile))
            {
                fileupload7 = (FileUpload)Session["fileupload7"];
                lbl_fileupload7.Text = fileupload7.FileName;
            }
            else if (fileupload7.HasFile)
            {
                Session["fileupload7"] = fileupload7;
                lbl_fileupload7.Text = fileupload7.FileName;
            }
            #endregion
            #region Session-fileupload8
            if (Session["fileupload8"] == null && fileupload8.HasFile)
            {
                Session["fileupload8"] = fileupload8;
                lbl_fileupload8.Text = fileupload8.FileName;
                fileupload8.SaveAs(Temppath + @"\" + fileupload8.FileName);
            }
            else if (Session["fileupload8"] != null && (!fileupload8.HasFile))
            {
                fileupload8 = (FileUpload)Session["fileupload8"];
                lbl_fileupload8.Text = fileupload8.FileName;
            }
            else if (fileupload8.HasFile)
            {
                Session["fileupload8"] = fileupload8;
                lbl_fileupload8.Text = fileupload8.FileName;
            }
            #endregion
        }
        catch (Exception ex)
        {

        }
    }
    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Y")
        {
            Rbt.Visible = true;
            RbtDoc.Visible = true;
            RbtInfra.Visible = true;
            RbtStaff.Visible = true;
            RbtOthStaf.Visible = true;
            RbtOccTher.Visible = true;
            RbtPhy.Visible = true;
            RbtSpeech.Visible = true;
            RbtSplEdu.Visible = true;
            RbtSenInt.Visible = true;
            RbtNeucon.Visible = true;
            RbtIntellDis.Visible = true;
            RbtPlay.Visible = true;
            RbtCMCHISReq.Visible = true;
        }
        else
        {
            Rbt.Visible = false;
            RbtDoc.Visible = false;
            RbtInfra.Visible = false;
            RbtStaff.Visible = false;
            RbtOthStaf.Visible = false;
            RbtOccTher.Visible = false;
            RbtPhy.Visible = false;
            RbtSpeech.Visible = false;
            RbtSplEdu.Visible = false;
            RbtSenInt.Visible = false;
            RbtNeucon.Visible = false;
            RbtIntellDis.Visible = false;
            RbtPlay.Visible = false;
            RbtCMCHISReq.Visible = false;
        }
    }
    protected void BtnBack_Click(object sender, EventArgs e)
    {
        //Response.Redirect("~/HospEmpanel/Stage1.aspx");
        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=3") + "'; </script>");
        ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString() + "&HID=" + ViewState["HID"].ToString()) + "&page=3") + "'; </script>");
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        try
        {
            objHospEmpanelRehabBO = new HospEmpanelRehabBO();
            objHospEmpanelRehab1BO = new HospEmpanelRehab1BO();
            objHospEmpanelRehab2BO = new HospEmpanelRehab2BO();
            objHospEmpanelRehab3BO = new HospEmpanelRehab3BO();

            objRehabilitationDetails = new HEM_Model();
            string message = "";
            string refno = Convert.ToString(ViewState["REFNO"]);
            string hid = Convert.ToString(ViewState["HID"]);

            string RehaStatus = RadioButtonList1.SelectedValue;

            if (RehaStatus == "Y")
            {
                if (FinalValidation())
                {
                    string cachkey = "EmpanelProviderStatus_" + refno + "_" + hid;
                    if (Cache[cachkey] == null)
                    {
                        GetCurrentStatus(refno, hid);
                    }

                    string strCurrentStatus = (String)Cache[cachkey];
                    strCurrentStatus = strCurrentStatus.Replace("\\", "").Trim('"');

                    #region Rehabilitation Therapy Eligibility
                    objHospEmpanelRehabBO.Elig_Society_NGO = RadioButtonList2.SelectedValue;
                    objHospEmpanelRehabBO.Elig_Dept_Rehab = RadioButtonList3.SelectedValue;
                    objHospEmpanelRehabBO.Elig_expe_specf_domain = RadioButtonList4.SelectedValue;
                    #endregion

                    #region Doc For Eligibility
                    objHospEmpanelRehabBO.DocElig_Society_8A = RadioButtonList5.SelectedValue;
                    objHospEmpanelRehabBO.DocElig_list_benf = RadioButtonList9.SelectedValue;
                    objHospEmpanelRehabBO.DocElig_anna_report = RadioButtonList6.SelectedValue;
                    objHospEmpanelRehabBO.DocElig_Det_Infra = RadioButtonList7.SelectedValue;
                    objHospEmpanelRehabBO.DocElig_Det_Staff = RadioButtonList13.SelectedValue;
                    #endregion

                    #region Infra Requirement
                    objHospEmpanelRehabBO.InfraReq_En_Wait = RadioButtonList10.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Psy_Assess = RadioButtonList12.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Child_Frd = RadioButtonList15.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Dis_Brd = RadioButtonList17.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Gender_Specf = RadioButtonList19.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Ply_Area = RadioButtonList21.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Ramp = RadioButtonList23.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_speak_sys = RadioButtonList25.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Fir_Safe = RadioButtonList27.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Sep_Therapy = RadioButtonList11.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Age_Chair = RadioButtonList14.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Cupboards = RadioButtonList16.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Flooring = RadioButtonList18.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Height = RadioButtonList20.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Racks = RadioButtonList22.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Signages = RadioButtonList24.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Water = RadioButtonList26.SelectedValue;
                    objHospEmpanelRehabBO.InfraReq_Recent_Fire = RadioButtonList28.SelectedValue;
                    #endregion

                    #region Rehabilitation Staff
                    objHospEmpanelRehabBO.Reh_Staf_MD_PMR = RadioButtonList29.SelectedValue;
                    objHospEmpanelRehabBO.Reh_Staf_Occup = RadioButtonList31.SelectedValue;
                    objHospEmpanelRehabBO.Reh_Staf_spl_edu = RadioButtonList33.SelectedValue;
                    objHospEmpanelRehabBO.Reh_Staf_Med_Doc = RadioButtonList35.SelectedValue;
                    objHospEmpanelRehabBO.Reh_Staf_Neuro = RadioButtonList37.SelectedValue;
                    objHospEmpanelRehabBO.Reh_Staf_physio = RadioButtonList30.SelectedValue;
                    objHospEmpanelRehabBO.Reh_Staf_speech_lang = RadioButtonList32.SelectedValue;
                    objHospEmpanelRehabBO.Reh_Staf_vocat = RadioButtonList34.SelectedValue;
                    objHospEmpanelRehabBO.Reh_Staf_Paedi = RadioButtonList36.SelectedValue;
                    #endregion

                    #region Other staff
                    objHospEmpanelRehabBO.Othe_Staf_un_Head = RadioButtonList38.SelectedValue;
                    objHospEmpanelRehabBO.Othe_Staf_clr_Staf = RadioButtonList40.SelectedValue;
                    objHospEmpanelRehabBO.Othe_Staf_securt = RadioButtonList42.SelectedValue;
                    objHospEmpanelRehabBO.Othe_Staf_Soc_Wrk = RadioButtonList39.SelectedValue;
                    objHospEmpanelRehabBO.Othe_Staf_HusKeep = RadioButtonList41.SelectedValue;
                    objHospEmpanelRehabBO.REFNO = refno;
                    objHospEmpanelRehabBO.HID = hid;
                    #endregion

                    #region Occupational Therapy
                    objHospEmpanelRehab2BO.Occ_Ther_Thr_Ball = RadioButtonList43.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_Bol_2f = RadioButtonList45.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_prone = RadioButtonList47.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_kaye = RadioButtonList49.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_bol_swg = RadioButtonList51.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_splint = RadioButtonList53.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_cut_out = RadioButtonList55.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_squ_toy = RadioButtonList57.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_sft_toy = RadioButtonList59.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_peg_brd = RadioButtonList61.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_gait = RadioButtonList63.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_plast_sp = RadioButtonList65.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_stain_steel = RadioButtonList67.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_led_lght = RadioButtonList69.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_row_mach = RadioButtonList71.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_shld_wheel = RadioButtonList73.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_cer_pal = RadioButtonList75.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_multi_act = RadioButtonList77.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_adl_brd_lock = RadioButtonList79.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_grip_ex = RadioButtonList81.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_pronat = RadioButtonList83.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_ank_exce = RadioButtonList85.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_post_trn = RadioButtonList87.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_wrt_roll = RadioButtonList89.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_ther_6f = RadioButtonList44.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_small_roll = RadioButtonList46.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_bal_brd = RadioButtonList48.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_tramp = RadioButtonList50.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_wood_ben = RadioButtonList52.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_spl_chair = RadioButtonList54.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_small_rat = RadioButtonList56.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_puj_bell = RadioButtonList58.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_thera_put = RadioButtonList60.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_ball_pool = RadioButtonList62.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_thick_hand = RadioButtonList64.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_plst_glss = RadioButtonList66.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_spot_cup = RadioButtonList68.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_bal_beam = RadioButtonList70.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_dex_ther = RadioButtonList72.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_sand_unt = RadioButtonList74.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_corner_chr = RadioButtonList76.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_adl_brd_button = RadioButtonList78.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_gym = RadioButtonList80.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_pyrd = RadioButtonList82.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_rpe_pull = RadioButtonList84.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_med_ball = RadioButtonList86.SelectedValue;
                    objHospEmpanelRehab2BO.Occ_Ther_foot_rck = RadioButtonList88.SelectedValue;
                    #endregion

                    #region Physiotherapy
                    objHospEmpanelRehab2BO.phy_phy_mat = RadioButtonList90.SelectedValue;
                    objHospEmpanelRehab2BO.phy_wgt_jack = RadioButtonList92.SelectedValue;
                    objHospEmpanelRehab2BO.phy_act_fun = RadioButtonList94.SelectedValue;
                    objHospEmpanelRehab2BO.phy_squ_tble = RadioButtonList96.SelectedValue;
                    objHospEmpanelRehab2BO.phy_trpd_dex = RadioButtonList98.SelectedValue;
                    objHospEmpanelRehab2BO.phy_prll_ball = RadioButtonList100.SelectedValue;
                    objHospEmpanelRehab2BO.phy_stand_frm = RadioButtonList102.SelectedValue;
                    objHospEmpanelRehab2BO.phy_para_wax = RadioButtonList104.SelectedValue;
                    objHospEmpanelRehab2BO.phy_wegt_buff = RadioButtonList106.SelectedValue;
                    objHospEmpanelRehab2BO.phy_ladd_over = RadioButtonList108.SelectedValue;
                    objHospEmpanelRehab2BO.phy_stat_cy = RadioButtonList110.SelectedValue;
                    objHospEmpanelRehab2BO.phy_mar_wheel = RadioButtonList112.SelectedValue;
                    objHospEmpanelRehab2BO.phy_bas_exc = RadioButtonList114.SelectedValue;
                    objHospEmpanelRehab2BO.phy_wrt_hand = RadioButtonList116.SelectedValue;
                    objHospEmpanelRehab2BO.phy_ank_exc = RadioButtonList118.SelectedValue;
                    objHospEmpanelRehab2BO.phy_quad_exc = RadioButtonList120.SelectedValue;
                    objHospEmpanelRehab2BO.phy_hot_cold = RadioButtonList122.SelectedValue;
                    objHospEmpanelRehab2BO.phy_chir_dev = RadioButtonList124.SelectedValue;
                    objHospEmpanelRehab2BO.phy_moto_int = RadioButtonList126.SelectedValue;
                    objHospEmpanelRehab2BO.phy_int_lcd = RadioButtonList128.SelectedValue;
                    objHospEmpanelRehab2BO.phy_ult_lcd = RadioButtonList130.SelectedValue;
                    objHospEmpanelRehab2BO.phy_weg_blnk_2kg = RadioButtonList91.SelectedValue;
                    objHospEmpanelRehab2BO.phy_small_roll_13_3 = RadioButtonList93.SelectedValue;
                    objHospEmpanelRehab2BO.phy_vest_swg = RadioButtonList95.SelectedValue;
                    objHospEmpanelRehab2BO.phy_stand_table = RadioButtonList97.SelectedValue;
                    objHospEmpanelRehab2BO.phy_walk = RadioButtonList99.SelectedValue;
                    objHospEmpanelRehab2BO.phy_cere = RadioButtonList101.SelectedValue;
                    objHospEmpanelRehab2BO.phy_floor_sit = RadioButtonList103.SelectedValue;
                    objHospEmpanelRehab2BO.phy_IR_UVR = RadioButtonList105.SelectedValue;
                    objHospEmpanelRehab2BO.phy_mobi_stab = RadioButtonList107.SelectedValue;
                    objHospEmpanelRehab2BO.phy_reci_pall = RadioButtonList109.SelectedValue;
                    objHospEmpanelRehab2BO.phy_cont_pass = RadioButtonList111.SelectedValue;
                    objHospEmpanelRehab2BO.phy_bas_equip = RadioButtonList113.SelectedValue;
                    objHospEmpanelRehab2BO.phy_shld_exce = RadioButtonList115.SelectedValue;
                    objHospEmpanelRehab2BO.phy_sup_exc = RadioButtonList117.SelectedValue;
                    objHospEmpanelRehab2BO.phy_electr_mus = RadioButtonList119.SelectedValue;
                    objHospEmpanelRehab2BO.phy_sand_bag = RadioButtonList121.SelectedValue;
                    objHospEmpanelRehab2BO.phy_stan_sit = RadioButtonList123.SelectedValue;
                    objHospEmpanelRehab2BO.phy_shrt_dial = RadioButtonList125.SelectedValue;
                    objHospEmpanelRehab2BO.phy_moist_heat = RadioButtonList127.SelectedValue;
                    objHospEmpanelRehab2BO.phy_laser_ther = RadioButtonList129.SelectedValue;
                    objHospEmpanelRehab2BO.phy_contrat = RadioButtonList131.SelectedValue;
                    #endregion

                    #region Speech Therapy
                    objHospEmpanelRehab2BO.Sph_Thry_sph_laug = RadioButtonList132.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_sph_thry_room = RadioButtonList134.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_room_shuld = RadioButtonList136.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_vaghmi = RadioButtonList138.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_spir = RadioButtonList140.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_electro = RadioButtonList142.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_dual_mir = RadioButtonList144.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_aud_mir = RadioButtonList146.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_toys_ess = RadioButtonList148.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_mirror = RadioButtonList150.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_flash_crd = RadioButtonList152.SelectedValue;
                    //objHospEmpanelRehab2BO.Sph_Thry_common = RadioButtonList154.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_toy_mat = RadioButtonList154.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_fing_pup = RadioButtonList156.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_pret_ply_kit = RadioButtonList158.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_prg_mont = RadioButtonList133.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_room_adq = RadioButtonList135.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_sund_proof = RadioButtonList137.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_syst_anly = RadioButtonList139.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_nasmo = RadioButtonList141.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_pit_pip = RadioButtonList143.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_lar_ther = RadioButtonList145.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_vide_rcrd = RadioButtonList147.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_ton_press = RadioButtonList149.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_torche = RadioButtonList151.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_pic_charts = RadioButtonList153.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_sound_make = RadioButtonList155.SelectedValue;
                    objHospEmpanelRehab2BO.Sph_Thry_draw_sund = RadioButtonList157.SelectedValue;
                    #endregion

                    #region Special Education
                    objHospEmpanelRehab2BO.spl_edu_pin_mirr = RadioButtonList159.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_led = RadioButtonList160.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_sund_act = RadioButtonList162.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_opt_fib = RadioButtonList164.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_blue_led_150 = RadioButtonList166.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_rotat_drum = RadioButtonList168.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_chime_frame = RadioButtonList170.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_bol_swg = RadioButtonList172.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_tyre_swing = RadioButtonList8.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_rhy_rock = RadioButtonList175.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_ball_pool = RadioButtonList177.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_bean_bag = RadioButtonList179.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_sim_puzzle = RadioButtonList181.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_chrt_fizzle = RadioButtonList183.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_ear_memory = RadioButtonList185.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_fire_ball = RadioButtonList161.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_led_bubb = RadioButtonList163.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_blue_led = RadioButtonList165.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_bubble_tub = RadioButtonList167.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_led_bubble = RadioButtonList169.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_mirror_chime = RadioButtonList171.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_plat_swing = RadioButtonList173.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_rope_lad = RadioButtonList174.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_bal_brds = RadioButtonList176.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_tune = RadioButtonList178.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_real_size = RadioButtonList180.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_build_blck = RadioButtonList182.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_good_habit = RadioButtonList184.SelectedValue;
                    objHospEmpanelRehab2BO.spl_edu_stry_tell = RadioButtonList186.SelectedValue;
                    objHospEmpanelRehab2BO.refno = refno;
                    objHospEmpanelRehab2BO.hid = hid;
                    #endregion

                    #region Sensory Integration
                    objHospEmpanelRehab1BO.Sen_Intg_sensory_intr = RadioButtonList187.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_wall_mount = RadioButtonList189.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_smell_integr = RadioButtonList191.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_interactive_touch = RadioButtonList193.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_brush_touch = RadioButtonList195.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_color_beat = RadioButtonList197.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_dance_light = RadioButtonList199.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_vibra_bdy = RadioButtonList201.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_inter_lock = RadioButtonList203.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_floorsim = RadioButtonList188.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_material_sound = RadioButtonList190.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_visual_sen = RadioButtonList192.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_sen_motor = RadioButtonList194.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_scooter_brd = RadioButtonList196.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_adp_stool = RadioButtonList198.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_radium = RadioButtonList200.SelectedValue;
                    objHospEmpanelRehab1BO.Sen_Intg_visual_toys = RadioButtonList202.SelectedValue;
                    #endregion

                    #region Neurological Conditioning CP
                    objHospEmpanelRehab1BO.neuro_log_treat_equip = RadioButtonList205.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_bol = RadioButtonList207.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_para_craw = RadioButtonList209.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_par_small = RadioButtonList211.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_elbow = RadioButtonList204.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_adl_train_dum = RadioButtonList214.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_adl_mtech = RadioButtonList216.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_door = RadioButtonList218.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_dum_dress = RadioButtonList220.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_toy = RadioButtonList222.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_swivel = RadioButtonList224.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_reach = RadioButtonList226.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_adaptive = RadioButtonList228.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_pop = RadioButtonList230.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_little = RadioButtonList232.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_soft_ball = RadioButtonList234.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_co_eletric = RadioButtonList236.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_little_big = RadioButtonList238.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_check_brd = RadioButtonList240.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_sand_water = RadioButtonList242.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_therband = RadioButtonList244.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_dura_foam = RadioButtonList246.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_edu_water = RadioButtonList248.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_edu_pic = RadioButtonList250.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_stamp_veg = RadioButtonList252.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_stamp_wild = RadioButtonList254.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_stamp_transport = RadioButtonList256.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_edu_wooden = RadioButtonList258.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_grown_plant = RadioButtonList260.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_foot = RadioButtonList262.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_lack = RadioButtonList264.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_footstep = RadioButtonList266.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_season = RadioButtonList268.SelectedValue;

                    objHospEmpanelRehab1BO.neuro_log_pro_wedg = RadioButtonList206.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_stan_frame = RadioButtonList208.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_recip = RadioButtonList210.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_elbow_crut = RadioButtonList212.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_bean_bag = RadioButtonList213.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_adl_train_door = RadioButtonList215.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_dress_frame = RadioButtonList217.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_cloth_clip = RadioButtonList219.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_gar_diff = RadioButtonList221.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_rock_bottom = RadioButtonList223.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_pen_hold = RadioButtonList225.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_plate = RadioButtonList227.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_peg = RadioButtonList229.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_clay = RadioButtonList231.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_coin = RadioButtonList233.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_hand_exce = RadioButtonList235.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_mag_peg = RadioButtonList237.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_cont_pass = RadioButtonList239.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_fin_ext = RadioButtonList241.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_ball = RadioButtonList243.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_brd_50 = RadioButtonList245.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_spl_6col = RadioButtonList247.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_flash = RadioButtonList249.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_clk_frame = RadioButtonList251.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_stamp_frt = RadioButtonList253.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_stamp_dom = RadioButtonList255.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_wood_num = RadioButtonList257.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_day_brid = RadioButtonList259.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_hadprnt = RadioButtonList261.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_odd = RadioButtonList263.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_daily_kit = RadioButtonList265.SelectedValue;
                    objHospEmpanelRehab1BO.neuro_log_fest_stry = RadioButtonList267.SelectedValue;

                    #endregion

                    #region Intellectual Disabilities
                    objHospEmpanelRehab1BO.IntllDis_wood_59_20 = RadioButtonList269.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_spl_des_6 = RadioButtonList270.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_1flash = RadioButtonList272.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_clk_face = RadioButtonList274.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_stamp_frt = RadioButtonList276.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_stamp_dom = RadioButtonList278.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_wood_num = RadioButtonList280.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_daybride = RadioButtonList282.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_hndprnt = RadioButtonList284.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_odd_even = RadioButtonList286.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_foot_20_shape = RadioButtonList288.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_wear = RadioButtonList290.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_25word = RadioButtonList292.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_daily = RadioButtonList294.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_filp_chrt = RadioButtonList296.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_manul = RadioButtonList298.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_grade = RadioButtonList300.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_tech_learn = RadioButtonList302.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_grade_level = RadioButtonList304.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_fun_asse = RadioButtonList306.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_develp_screen = RadioButtonList308.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_ind_scale = RadioButtonList310.SelectedValue;

                    objHospEmpanelRehab1BO.IntllDis_edu_water = RadioButtonList271.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_edu_pic = RadioButtonList273.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_stamp_veg = RadioButtonList275.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_stamp_wild = RadioButtonList277.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_stamp_trans = RadioButtonList279.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_edu_wood = RadioButtonList281.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_grw_plant = RadioButtonList283.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_foot_11_20 = RadioButtonList285.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_lack_3 = RadioButtonList287.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_fest_sqz = RadioButtonList289.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_25_pic = RadioButtonList291.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_25_word = RadioButtonList292.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_mod_chair = RadioButtonList295.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_wordbook = RadioButtonList297.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_stick = RadioButtonList299.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_geo_shape = RadioButtonList301.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_cai = RadioButtonList303.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_GLAD = RadioButtonList305.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_MISIC = RadioButtonList307.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_VSMS = RadioButtonList309.SelectedValue;
                    objHospEmpanelRehab1BO.IntllDis_CARS = RadioButtonList311.SelectedValue;
                    objHospEmpanelRehab1BO.refNo = refno;
                    objHospEmpanelRehab1BO.hid = hid;

                    #endregion

                    #region Play Area
                    objHospEmpanelRehab3BO.ply_area_out = RadioButtonList312.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_slid = RadioButtonList314.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_tunn = RadioButtonList316.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_othr_toy = RadioButtonList318.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_wall_mount = RadioButtonList320.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_wall_test = RadioButtonList322.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_diff_sund = RadioButtonList324.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_crawl = RadioButtonList326.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_floor = RadioButtonList328.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_magic = RadioButtonList330.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_skit = RadioButtonList332.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_swig = RadioButtonList313.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_see = RadioButtonList315.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_tric = RadioButtonList317.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_ply_indoor = RadioButtonList319.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_wall_color = RadioButtonList321.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_abacus = RadioButtonList323.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_ball_pool = RadioButtonList325.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_stand_frame = RadioButtonList327.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_kid_tricy = RadioButtonList329.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_inter_lock = RadioButtonList331.SelectedValue;
                    objHospEmpanelRehab3BO.ply_area_facemask = RadioButtonList333.SelectedValue;

                    #endregion

                    #region CMCHIS EMPANELLED CENTRE SPECIFIC REQUIREMENTS
                    objHospEmpanelRehab3BO.cmchis_empan_desk = RadioButtonList334.SelectedValue;
                    objHospEmpanelRehab3BO.cmchis_empan_scan = RadioButtonList336.SelectedValue;
                    objHospEmpanelRehab3BO.cmchis_empan_station = RadioButtonList338.SelectedValue;
                    objHospEmpanelRehab3BO.cmchis_empan_poll_cer = RadioButtonList340.SelectedValue;
                    objHospEmpanelRehab3BO.cmchis_empan_othr_stat = RadioButtonList342.SelectedValue;
                    objHospEmpanelRehab3BO.cmchis_empan_comp_int = RadioButtonList335.SelectedValue;
                    objHospEmpanelRehab3BO.cmchis_empan_bio_device = RadioButtonList337.SelectedValue;
                    objHospEmpanelRehab3BO.cmchis_empan_bulid_plan = RadioButtonList339.SelectedValue;
                    objHospEmpanelRehab3BO.cmchis_empan_lift = RadioButtonList341.SelectedValue;
                    objHospEmpanelRehab3BO.refno = refno;
                    objHospEmpanelRehab3BO.hid = hid;

                    #endregion

                    //string SaveLocationDir = fBAL.getUploadPath_sec_empan("EMPAN");
                    string SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
                    string SaveLocation = "";
                    string currentDate = DateTime.Now.ToString("dd-MM-yy");
                    string currentTime = DateTime.Now.ToString("HHmmss");

                    FileUpload[] FileCtrl = { fileupload1, fileupload2, fileupload3, fileupload4, fileupload5, fileupload6, fileupload7, fileupload8 };

                    for (int i = 0; i < 8; i++)
                    {
                        if (FileCtrl[i].HasFile)
                        {
                            if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize))
                            {
                                string strFileId = refno + "_" + hid + "_" + "_" + currentDate + "_" + currentTime + "_RehaDoc_"+i;
                                string originalFileName = Path.GetFileName(FileCtrl[i].PostedFile.FileName);
                                string sanitizedFileName = objUnZipFile.ReplaceSpecialCharacters(originalFileName);
                                string fileExt = Path.GetExtension(sanitizedFileName);
                                string finalFileName = strFileId;

                                if (finalFileName.Length > 200)
                                {
                                    finalFileName = finalFileName.Substring(0, 196) + "...";
                                }

                                string tempFilePath = Path.Combine(Temppath, sanitizedFileName);
                                string finalFilePath = Path.Combine(SaveLocationDir,finalFileName + "_" + sanitizedFileName);
                                if (!Directory.Exists(Temppath))
                                {
                                    Directory.CreateDirectory(Temppath);
                                }

                                FileCtrl[i].SaveAs(tempFilePath);
                                if (!Directory.Exists(SaveLocationDir))
                                {
                                    Directory.CreateDirectory(SaveLocationDir);
                                }

                                if (File.Exists(finalFilePath))
                                {
                                    File.Delete(finalFilePath); 
                                }

                                File.Move(tempFilePath, finalFilePath);
                                filename[i] = finalFileName +"_"+sanitizedFileName;
                                SaveLocation = finalFilePath;
                            }
                            else
                            {
                                filename[i] = "";
                                message = message + " File " + FileCtrl[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than " + Uploadinmb + " MB !";
                            }
                        }
                        else
                        {
                            filename[i] = "";
                        }
                    }



                    string PDF1 = filename[0];
                    string PDF2 = filename[1];
                    string PDF3 = filename[2];
                    string PDF4 = filename[3];
                    string PDF5 = filename[4];
                    string PDF6 = filename[5];
                    string PDF7 = filename[6];
                    string PDF8 = filename[7];

                    objHospEmpanelRehabBO.pdf1 = string.IsNullOrEmpty(filename[0]) ? lblfileupload1.Text : filename[0];
                    objHospEmpanelRehabBO.pdf2 = string.IsNullOrEmpty(filename[1]) ? lblfileupload2.Text : filename[1];
                    objHospEmpanelRehabBO.pdf3 = string.IsNullOrEmpty(filename[2]) ? lblfileupload3.Text : filename[2];
                    objHospEmpanelRehabBO.pdf4 = string.IsNullOrEmpty(filename[3]) ? lblfileupload4.Text : filename[3];
                    objHospEmpanelRehabBO.pdf5 = string.IsNullOrEmpty(filename[4]) ? lblfileupload5.Text : filename[4];
                    objHospEmpanelRehabBO.pdf6 = string.IsNullOrEmpty(filename[5]) ? lblfileupload6.Text : filename[5];
                    objHospEmpanelRehabBO.pdf7 = string.IsNullOrEmpty(filename[6]) ? lblfileupload7.Text : filename[6];
                    objHospEmpanelRehabBO.pdf8 = string.IsNullOrEmpty(filename[7]) ? lblfileupload8.Text : filename[7];




                    #region DataTable Elig & doc & infra & staff & other
                    DataTable dtHospEmp = new DataTable();
                    //dtHospEmp.Columns.Add("PDF1");
                    //dtHospEmp.Columns.Add("PDF2");
                    //dtHospEmp.Columns.Add("PDF3");
                    //dtHospEmp.Columns.Add("PDF4");
                    //dtHospEmp.Columns.Add("PDF5");
                    //dtHospEmp.Columns.Add("PDF6");
                    //dtHospEmp.Columns.Add("PDF7");
                    //dtHospEmp.Columns.Add("PDF8");

                    dtHospEmp.Columns.Add("Elig_Society_NGO");
                    dtHospEmp.Columns.Add("Elig_Dept_Rehab");
                    dtHospEmp.Columns.Add("Elig_expe_specf_domain");

                    dtHospEmp.Columns.Add("DocElig_Society_8A");
                    dtHospEmp.Columns.Add("DocElig_list_benf");
                    dtHospEmp.Columns.Add("DocElig_anna_report");
                    dtHospEmp.Columns.Add("DocElig_Det_Infra");
                    dtHospEmp.Columns.Add("DocElig_Det_Staff");

                    dtHospEmp.Columns.Add("InfraReq_En_Wait");
                    dtHospEmp.Columns.Add("InfraReq_Psy_Assess");
                    dtHospEmp.Columns.Add("InfraReq_Child_Frd");
                    dtHospEmp.Columns.Add("InfraReq_Dis_Brd");
                    dtHospEmp.Columns.Add("InfraReq_Gender_Specf");
                    dtHospEmp.Columns.Add("InfraReq_Ply_Area");
                    dtHospEmp.Columns.Add("InfraReq_Ramp");
                    dtHospEmp.Columns.Add("InfraReq_speak_sys");
                    dtHospEmp.Columns.Add("InfraReq_Fir_Safe");
                    dtHospEmp.Columns.Add("InfraReq_Sep_Therapy");
                    dtHospEmp.Columns.Add("InfraReq_Age_Chair");
                    dtHospEmp.Columns.Add("InfraReq_Cupboards");
                    dtHospEmp.Columns.Add("InfraReq_Flooring");
                    dtHospEmp.Columns.Add("InfraReq_Height");
                    dtHospEmp.Columns.Add("InfraReq_Racks");
                    dtHospEmp.Columns.Add("InfraReq_Signages");
                    dtHospEmp.Columns.Add("InfraReq_Water");
                    dtHospEmp.Columns.Add("InfraReq_Recent_Fire");

                    dtHospEmp.Columns.Add("Reh_Staf_MD_PMR");
                    dtHospEmp.Columns.Add("Reh_Staf_Occup");
                    dtHospEmp.Columns.Add("Reh_Staf_spl_edu");
                    dtHospEmp.Columns.Add("Reh_Staf_Med_Doc");
                    dtHospEmp.Columns.Add("Reh_Staf_Neuro");
                    dtHospEmp.Columns.Add("Reh_Staf_physio");
                    dtHospEmp.Columns.Add("Reh_Staf_speech_lang");
                    dtHospEmp.Columns.Add("Reh_Staf_vocat");
                    dtHospEmp.Columns.Add("Reh_Staf_Paedi");

                    dtHospEmp.Columns.Add("Othe_Staf_un_Head");
                    dtHospEmp.Columns.Add("Othe_Staf_clr_Staf");
                    dtHospEmp.Columns.Add("Othe_Staf_securt");
                    dtHospEmp.Columns.Add("Othe_Staf_Soc_Wrk");
                    dtHospEmp.Columns.Add("Othe_Staf_HusKeep");

                    DataRow drHospEmp = dtHospEmp.NewRow();
                    drHospEmp["Elig_Society_NGO"] = objHospEmpanelRehabBO.Elig_Society_NGO;
                    drHospEmp["Elig_Dept_Rehab"] = objHospEmpanelRehabBO.Elig_Dept_Rehab;
                    drHospEmp["Elig_expe_specf_domain"] = objHospEmpanelRehabBO.Elig_expe_specf_domain;

                    drHospEmp["DocElig_Society_8A"] = objHospEmpanelRehabBO.DocElig_Society_8A;
                    drHospEmp["DocElig_list_benf"] = objHospEmpanelRehabBO.DocElig_list_benf;
                    drHospEmp["DocElig_anna_report"] = objHospEmpanelRehabBO.DocElig_anna_report;
                    drHospEmp["DocElig_Det_Infra"] = objHospEmpanelRehabBO.DocElig_Det_Infra;
                    drHospEmp["DocElig_Det_Staff"] = objHospEmpanelRehabBO.DocElig_Det_Staff;

                    drHospEmp["InfraReq_En_Wait"] = objHospEmpanelRehabBO.InfraReq_En_Wait;
                    drHospEmp["InfraReq_Psy_Assess"] = objHospEmpanelRehabBO.InfraReq_Psy_Assess;
                    drHospEmp["InfraReq_Child_Frd"] = objHospEmpanelRehabBO.InfraReq_Child_Frd;
                    drHospEmp["InfraReq_Dis_Brd"] = objHospEmpanelRehabBO.InfraReq_Dis_Brd;
                    drHospEmp["InfraReq_Gender_Specf"] = objHospEmpanelRehabBO.InfraReq_Gender_Specf;
                    drHospEmp["InfraReq_Ply_Area"] = objHospEmpanelRehabBO.InfraReq_Ply_Area;
                    drHospEmp["InfraReq_Ramp"] = objHospEmpanelRehabBO.InfraReq_Ramp;
                    drHospEmp["InfraReq_speak_sys"] = objHospEmpanelRehabBO.InfraReq_speak_sys;
                    drHospEmp["InfraReq_Fir_Safe"] = objHospEmpanelRehabBO.InfraReq_Fir_Safe;
                    drHospEmp["InfraReq_Sep_Therapy"] = objHospEmpanelRehabBO.InfraReq_Sep_Therapy;
                    drHospEmp["InfraReq_Age_Chair"] = objHospEmpanelRehabBO.InfraReq_Age_Chair;
                    drHospEmp["InfraReq_Cupboards"] = objHospEmpanelRehabBO.InfraReq_Cupboards;
                    drHospEmp["InfraReq_Flooring"] = objHospEmpanelRehabBO.InfraReq_Flooring;
                    drHospEmp["InfraReq_Height"] = objHospEmpanelRehabBO.InfraReq_Height;
                    drHospEmp["InfraReq_Racks"] = objHospEmpanelRehabBO.InfraReq_Racks;
                    drHospEmp["InfraReq_Signages"] = objHospEmpanelRehabBO.InfraReq_Signages;
                    drHospEmp["InfraReq_Water"] = objHospEmpanelRehabBO.InfraReq_Water;
                    drHospEmp["InfraReq_Recent_Fire"] = objHospEmpanelRehabBO.InfraReq_Recent_Fire;

                    drHospEmp["Reh_Staf_MD_PMR"] = objHospEmpanelRehabBO.Reh_Staf_MD_PMR;
                    drHospEmp["Reh_Staf_Occup"] = objHospEmpanelRehabBO.Reh_Staf_Occup;
                    drHospEmp["Reh_Staf_spl_edu"] = objHospEmpanelRehabBO.Reh_Staf_spl_edu;
                    drHospEmp["Reh_Staf_Med_Doc"] = objHospEmpanelRehabBO.Reh_Staf_Med_Doc;
                    drHospEmp["Reh_Staf_Neuro"] = objHospEmpanelRehabBO.Reh_Staf_Neuro;
                    drHospEmp["Reh_Staf_physio"] = objHospEmpanelRehabBO.Reh_Staf_physio;
                    drHospEmp["Reh_Staf_speech_lang"] = objHospEmpanelRehabBO.Reh_Staf_speech_lang;
                    drHospEmp["Reh_Staf_vocat"] = objHospEmpanelRehabBO.Reh_Staf_vocat;
                    drHospEmp["Reh_Staf_Paedi"] = objHospEmpanelRehabBO.Reh_Staf_Paedi;

                    drHospEmp["Othe_Staf_un_Head"] = objHospEmpanelRehabBO.Othe_Staf_un_Head;
                    drHospEmp["Othe_Staf_clr_Staf"] = objHospEmpanelRehabBO.Othe_Staf_clr_Staf;
                    drHospEmp["Othe_Staf_securt"] = objHospEmpanelRehabBO.Othe_Staf_securt;
                    drHospEmp["Othe_Staf_Soc_Wrk"] = objHospEmpanelRehabBO.Othe_Staf_Soc_Wrk;
                    drHospEmp["Othe_Staf_HusKeep"] = objHospEmpanelRehabBO.Othe_Staf_HusKeep;
                    dtHospEmp.Rows.Add(drHospEmp);
                    #endregion

                    DataTable dt = new DataTable();
                    objHospEmpanelRehabBO.REFNO = refno;
                    objHospEmpanelRehabBO.HID = hid;

                    string empanelmentcachkey = "EmpanelData_" + refno + "_" + hid;
                    string approverstatus = string.Empty;
                    string verifierstatus = string.Empty;
                    string validatorstatus = string.Empty;
                    if (HttpRuntime.Cache[empanelmentcachkey] != null)
                    {
                        dynamic cachedData = HttpRuntime.Cache[empanelmentcachkey];

                        if (cachedData != null)
                        {
                            var columnValues = cachedData.GetType().GetProperty("columnValues").GetValue(cachedData, null);

                            List<Dictionary<string, string>> columnValuesList = columnValues as List<Dictionary<string, string>>;

                            if (columnValuesList != null)
                            {
                                foreach (var rowValues in columnValuesList)
                                {
                                    approverstatus = rowValues["APPROVE_STATUS"];
                                    verifierstatus = rowValues["VERIFIER_STATUS"];
                                    validatorstatus = rowValues["VALIDATOR_STATUS"];
                                }
                            }
                        }

                    }

                    if (strCurrentStatus.Equals("NEED MORE INFO") || strCurrentStatus.Equals("DENIED") || (strCurrentStatus.Equals("APPROVED") && approverstatus.Equals("APPROVED") && verifierstatus.Equals("VERIFIED")) || (validatorstatus.Equals("VALIDATED") || string.IsNullOrEmpty(validatorstatus)))
                    {
                        if (!strCurrentStatus.Equals("DRAFT"))
                        {
                            DataTable dtTableMed = new DataTable();
                            DataTable dtTableFunct = new DataTable();
                            DataTable dtTableSpec = new DataTable();
                            DataTable dtCategories = new DataTable();
                            DataTable dtCritical = new DataTable();
                            DataTable dtEquipment = new DataTable();
                            DataTable dtTablePast = new DataTable();
                            DataTable dtSpecialists = new DataTable();
                            DataTable dtOtStaff = new DataTable();
                            NewHistoryDetails newHistoryDetails = new NewHistoryDetails();
                            newHistoryDetails.RehabBO = objHospEmpanelRehabBO;
                            newHistoryDetails.Rehab1BO = objHospEmpanelRehab1BO;
                            newHistoryDetails.Rehab2BO = objHospEmpanelRehab2BO;
                            newHistoryDetails.Rehab3BO = objHospEmpanelRehab3BO;


                            objRehabilitationDetails.InsertRehabdetails(objHospEmpanelRehabBO);


                            #region occ & phy & speech & spl
                            DataTable dt1HospEmp = new DataTable();
                            dt1HospEmp.Columns.Add("Occ_Ther_Thr_Ball");
                            dt1HospEmp.Columns.Add("Occ_Ther_Bol_2f");
                            dt1HospEmp.Columns.Add("Occ_Ther_prone");
                            dt1HospEmp.Columns.Add("Occ_Ther_kaye");
                            dt1HospEmp.Columns.Add("Occ_Ther_bol_swg");
                            dt1HospEmp.Columns.Add("Occ_Ther_splint");
                            dt1HospEmp.Columns.Add("Occ_Ther_cut_out");
                            dt1HospEmp.Columns.Add("Occ_Ther_squ_toy");
                            dt1HospEmp.Columns.Add("Occ_Ther_sft_toy");
                            dt1HospEmp.Columns.Add("Occ_Ther_peg_brd");
                            dt1HospEmp.Columns.Add("Occ_Ther_gait");
                            dt1HospEmp.Columns.Add("Occ_Ther_plast_sp");
                            dt1HospEmp.Columns.Add("Occ_Ther_stain_steel");
                            dt1HospEmp.Columns.Add("Occ_Ther_led_lght");
                            dt1HospEmp.Columns.Add("Occ_Ther_row_mach");
                            dt1HospEmp.Columns.Add("Occ_Ther_shld_wheel");
                            dt1HospEmp.Columns.Add("Occ_Ther_cer_pal");
                            dt1HospEmp.Columns.Add("Occ_Ther_multi_act");
                            dt1HospEmp.Columns.Add("Occ_Ther_adl_brd_lock");
                            dt1HospEmp.Columns.Add("Occ_Ther_grip_ex");
                            dt1HospEmp.Columns.Add("Occ_Ther_pronat");
                            dt1HospEmp.Columns.Add("Occ_Ther_ank_exce");
                            dt1HospEmp.Columns.Add("Occ_Ther_post_trn");
                            dt1HospEmp.Columns.Add("Occ_Ther_wrt_roll");
                            dt1HospEmp.Columns.Add("Occ_Ther_ther_6f");
                            dt1HospEmp.Columns.Add("Occ_Ther_small_roll");
                            dt1HospEmp.Columns.Add("Occ_Ther_bal_brd");
                            dt1HospEmp.Columns.Add("Occ_Ther_tramp");
                            dt1HospEmp.Columns.Add("Occ_Ther_wood_ben");
                            dt1HospEmp.Columns.Add("Occ_Ther_spl_chair");
                            dt1HospEmp.Columns.Add("Occ_Ther_small_rat");
                            dt1HospEmp.Columns.Add("Occ_Ther_puj_bell");
                            dt1HospEmp.Columns.Add("Occ_Ther_thera_put");
                            dt1HospEmp.Columns.Add("Occ_Ther_ball_pool");
                            dt1HospEmp.Columns.Add("Occ_Ther_thick_hand");
                            dt1HospEmp.Columns.Add("Occ_Ther_plst_glss");
                            dt1HospEmp.Columns.Add("Occ_Ther_spot_cup");
                            dt1HospEmp.Columns.Add("Occ_Ther_bal_beam");
                            dt1HospEmp.Columns.Add("Occ_Ther_dex_ther");
                            dt1HospEmp.Columns.Add("Occ_Ther_sand_unt");
                            dt1HospEmp.Columns.Add("Occ_Ther_corner_chr");
                            dt1HospEmp.Columns.Add("Occ_Ther_adl_brd_button");
                            dt1HospEmp.Columns.Add("Occ_Ther_gym");
                            dt1HospEmp.Columns.Add("Occ_Ther_pyrd");
                            dt1HospEmp.Columns.Add("Occ_Ther_rpe_pull");
                            dt1HospEmp.Columns.Add("Occ_Ther_med_ball");
                            dt1HospEmp.Columns.Add("Occ_Ther_foot_rck");

                            dt1HospEmp.Columns.Add("phy_phy_mat");
                            dt1HospEmp.Columns.Add("phy_wgt_jack");
                            dt1HospEmp.Columns.Add("phy_act_fun");
                            dt1HospEmp.Columns.Add("phy_squ_tble");
                            dt1HospEmp.Columns.Add("phy_trpd_dex");
                            dt1HospEmp.Columns.Add("phy_prll_ball");
                            dt1HospEmp.Columns.Add("phy_stand_frm");
                            dt1HospEmp.Columns.Add("phy_para_wax");
                            dt1HospEmp.Columns.Add("phy_wegt_buff");
                            dt1HospEmp.Columns.Add("phy_ladd_over");
                            dt1HospEmp.Columns.Add("phy_stat_cy");
                            dt1HospEmp.Columns.Add("phy_mar_wheel");
                            dt1HospEmp.Columns.Add("phy_bas_exc");
                            dt1HospEmp.Columns.Add("phy_wrt_hand");
                            dt1HospEmp.Columns.Add("phy_ank_exc");
                            dt1HospEmp.Columns.Add("phy_quad_exc");
                            dt1HospEmp.Columns.Add("phy_hot_cold");
                            dt1HospEmp.Columns.Add("phy_chir_dev");
                            dt1HospEmp.Columns.Add("phy_moto_int");
                            dt1HospEmp.Columns.Add("phy_int_lcd");
                            dt1HospEmp.Columns.Add("phy_ult_lcd");
                            dt1HospEmp.Columns.Add("phy_weg_blnk_2kg");
                            dt1HospEmp.Columns.Add("phy_small_roll_13_3");
                            dt1HospEmp.Columns.Add("phy_vest_swg");
                            dt1HospEmp.Columns.Add("phy_stand_table");
                            dt1HospEmp.Columns.Add("phy_walk");
                            dt1HospEmp.Columns.Add("phy_cere");
                            dt1HospEmp.Columns.Add("phy_floor_sit");
                            dt1HospEmp.Columns.Add("phy_IR_UVR");
                            dt1HospEmp.Columns.Add("phy_mobi_stab");
                            dt1HospEmp.Columns.Add("phy_reci_pall");
                            dt1HospEmp.Columns.Add("phy_cont_pass");
                            dt1HospEmp.Columns.Add("phy_bas_equip");
                            dt1HospEmp.Columns.Add("phy_shld_exce");
                            dt1HospEmp.Columns.Add("phy_sup_exc");
                            dt1HospEmp.Columns.Add("phy_electr_mus");
                            dt1HospEmp.Columns.Add("phy_sand_bag");
                            dt1HospEmp.Columns.Add("phy_stan_sit");
                            dt1HospEmp.Columns.Add("phy_shrt_dial");
                            dt1HospEmp.Columns.Add("phy_moist_heat");
                            dt1HospEmp.Columns.Add("phy_laser_ther");
                            dt1HospEmp.Columns.Add("phy_contrat");

                            dt1HospEmp.Columns.Add("Sph_Thry_sph_laug");
                            dt1HospEmp.Columns.Add("Sph_Thry_sph_thry_room");
                            dt1HospEmp.Columns.Add("Sph_Thry_room_shuld");
                            dt1HospEmp.Columns.Add("Sph_Thry_vaghmi");
                            dt1HospEmp.Columns.Add("Sph_Thry_spir");
                            dt1HospEmp.Columns.Add("Sph_Thry_electro");
                            dt1HospEmp.Columns.Add("Sph_Thry_dual_mir");
                            dt1HospEmp.Columns.Add("Sph_Thry_aud_mir");
                            dt1HospEmp.Columns.Add("Sph_Thry_toys_ess");
                            dt1HospEmp.Columns.Add("Sph_Thry_mirror");
                            dt1HospEmp.Columns.Add("Sph_Thry_flash_crd");
                            //dt1HospEmp.Columns.Add("Sph_Thry_common");
                            dt1HospEmp.Columns.Add("Sph_Thry_toy_mat");
                            dt1HospEmp.Columns.Add("Sph_Thry_fing_pup");
                            dt1HospEmp.Columns.Add("Sph_Thry_pret_ply_kit");
                            dt1HospEmp.Columns.Add("Sph_Thry_prg_mont");
                            dt1HospEmp.Columns.Add("Sph_Thry_room_adq");
                            dt1HospEmp.Columns.Add("Sph_Thry_sund_proof");
                            dt1HospEmp.Columns.Add("Sph_Thry_syst_anly");
                            dt1HospEmp.Columns.Add("Sph_Thry_nasmo");
                            dt1HospEmp.Columns.Add("Sph_Thry_pit_pip");
                            dt1HospEmp.Columns.Add("Sph_Thry_lar_ther");
                            dt1HospEmp.Columns.Add("Sph_Thry_vide_rcrd");
                            dt1HospEmp.Columns.Add("Sph_Thry_ton_press");
                            dt1HospEmp.Columns.Add("Sph_Thry_torche");
                            dt1HospEmp.Columns.Add("Sph_Thry_pic_charts");
                            dt1HospEmp.Columns.Add("Sph_Thry_sound_make");
                            dt1HospEmp.Columns.Add("Sph_Thry_draw_sund");

                            dt1HospEmp.Columns.Add("spl_edu_pin_mirr");
                            dt1HospEmp.Columns.Add("spl_edu_led");
                            dt1HospEmp.Columns.Add("spl_edu_sund_act");
                            dt1HospEmp.Columns.Add("spl_edu_opt_fib");
                            dt1HospEmp.Columns.Add("spl_edu_blue_led_150");
                            dt1HospEmp.Columns.Add("spl_edu_rotat_drum");
                            dt1HospEmp.Columns.Add("spl_edu_chime_frame");
                            dt1HospEmp.Columns.Add("spl_edu_bol_swg");
                            dt1HospEmp.Columns.Add("spl_edu_tyre_swing");
                            dt1HospEmp.Columns.Add("spl_edu_rhy_rock");
                            dt1HospEmp.Columns.Add("spl_edu_ball_pool");
                            dt1HospEmp.Columns.Add("spl_edu_bean_bag");
                            dt1HospEmp.Columns.Add("spl_edu_sim_puzzle");
                            dt1HospEmp.Columns.Add("spl_edu_chrt_fizzle");
                            dt1HospEmp.Columns.Add("spl_edu_ear_memory");
                            dt1HospEmp.Columns.Add("spl_edu_fire_ball");
                            dt1HospEmp.Columns.Add("spl_edu_led_bubb");
                            dt1HospEmp.Columns.Add("spl_edu_blue_led");
                            dt1HospEmp.Columns.Add("spl_edu_bubble_tub");
                            dt1HospEmp.Columns.Add("spl_edu_led_bubble");
                            dt1HospEmp.Columns.Add("spl_edu_mirror_chime");
                            dt1HospEmp.Columns.Add("spl_edu_plat_swing");
                            dt1HospEmp.Columns.Add("spl_edu_rope_lad");
                            dt1HospEmp.Columns.Add("spl_edu_bal_brds");
                            dt1HospEmp.Columns.Add("spl_edu_tune");
                            dt1HospEmp.Columns.Add("spl_edu_real_size");
                            dt1HospEmp.Columns.Add("spl_edu_build_blck");
                            dt1HospEmp.Columns.Add("spl_edu_good_habit");
                            dt1HospEmp.Columns.Add("spl_edu_stry_tell");

                            DataRow dr1HospEmp = dt1HospEmp.NewRow();
                            dr1HospEmp["Occ_Ther_Thr_Ball"] = objHospEmpanelRehab2BO.Occ_Ther_Thr_Ball;
                            dr1HospEmp["Occ_Ther_Bol_2f"] = objHospEmpanelRehab2BO.Occ_Ther_Bol_2f;
                            dr1HospEmp["Occ_Ther_prone"] = objHospEmpanelRehab2BO.Occ_Ther_prone;
                            dr1HospEmp["Occ_Ther_kaye"] = objHospEmpanelRehab2BO.Occ_Ther_kaye;
                            dr1HospEmp["Occ_Ther_bol_swg"] = objHospEmpanelRehab2BO.Occ_Ther_bol_swg;
                            dr1HospEmp["Occ_Ther_splint"] = objHospEmpanelRehab2BO.Occ_Ther_splint;
                            dr1HospEmp["Occ_Ther_cut_out"] = objHospEmpanelRehab2BO.Occ_Ther_cut_out;
                            dr1HospEmp["Occ_Ther_squ_toy"] = objHospEmpanelRehab2BO.Occ_Ther_squ_toy;
                            dr1HospEmp["Occ_Ther_sft_toy"] = objHospEmpanelRehab2BO.Occ_Ther_sft_toy;
                            dr1HospEmp["Occ_Ther_peg_brd"] = objHospEmpanelRehab2BO.Occ_Ther_peg_brd;
                            dr1HospEmp["Occ_Ther_gait"] = objHospEmpanelRehab2BO.Occ_Ther_gait;
                            dr1HospEmp["Occ_Ther_plast_sp"] = objHospEmpanelRehab2BO.Occ_Ther_plast_sp;
                            dr1HospEmp["Occ_Ther_stain_steel"] = objHospEmpanelRehab2BO.Occ_Ther_stain_steel;
                            dr1HospEmp["Occ_Ther_led_lght"] = objHospEmpanelRehab2BO.Occ_Ther_led_lght;
                            dr1HospEmp["Occ_Ther_row_mach"] = objHospEmpanelRehab2BO.Occ_Ther_row_mach;
                            dr1HospEmp["Occ_Ther_shld_wheel"] = objHospEmpanelRehab2BO.Occ_Ther_shld_wheel;
                            dr1HospEmp["Occ_Ther_cer_pal"] = objHospEmpanelRehab2BO.Occ_Ther_cer_pal;
                            dr1HospEmp["Occ_Ther_multi_act"] = objHospEmpanelRehab2BO.Occ_Ther_multi_act;
                            dr1HospEmp["Occ_Ther_adl_brd_lock"] = objHospEmpanelRehab2BO.Occ_Ther_adl_brd_lock;
                            dr1HospEmp["Occ_Ther_grip_ex"] = objHospEmpanelRehab2BO.Occ_Ther_grip_ex;
                            dr1HospEmp["Occ_Ther_pronat"] = objHospEmpanelRehab2BO.Occ_Ther_pronat;
                            dr1HospEmp["Occ_Ther_ank_exce"] = objHospEmpanelRehab2BO.Occ_Ther_ank_exce;
                            dr1HospEmp["Occ_Ther_post_trn"] = objHospEmpanelRehab2BO.Occ_Ther_post_trn;
                            dr1HospEmp["Occ_Ther_wrt_roll"] = objHospEmpanelRehab2BO.Occ_Ther_wrt_roll;
                            dr1HospEmp["Occ_Ther_ther_6f"] = objHospEmpanelRehab2BO.Occ_Ther_ther_6f;
                            dr1HospEmp["Occ_Ther_small_roll"] = objHospEmpanelRehab2BO.Occ_Ther_small_roll;
                            dr1HospEmp["Occ_Ther_bal_brd"] = objHospEmpanelRehab2BO.Occ_Ther_bal_brd;
                            dr1HospEmp["Occ_Ther_tramp"] = objHospEmpanelRehab2BO.Occ_Ther_tramp;
                            dr1HospEmp["Occ_Ther_wood_ben"] = objHospEmpanelRehab2BO.Occ_Ther_wood_ben;
                            dr1HospEmp["Occ_Ther_spl_chair"] = objHospEmpanelRehab2BO.Occ_Ther_spl_chair;
                            dr1HospEmp["Occ_Ther_small_rat"] = objHospEmpanelRehab2BO.Occ_Ther_small_rat;
                            dr1HospEmp["Occ_Ther_puj_bell"] = objHospEmpanelRehab2BO.Occ_Ther_puj_bell;
                            dr1HospEmp["Occ_Ther_thera_put"] = objHospEmpanelRehab2BO.Occ_Ther_thera_put;
                            dr1HospEmp["Occ_Ther_ball_pool"] = objHospEmpanelRehab2BO.Occ_Ther_ball_pool;
                            dr1HospEmp["Occ_Ther_thick_hand"] = objHospEmpanelRehab2BO.Occ_Ther_thick_hand;
                            dr1HospEmp["Occ_Ther_plst_glss"] = objHospEmpanelRehab2BO.Occ_Ther_plst_glss;
                            dr1HospEmp["Occ_Ther_spot_cup"] = objHospEmpanelRehab2BO.Occ_Ther_spot_cup;
                            dr1HospEmp["Occ_Ther_bal_beam"] = objHospEmpanelRehab2BO.Occ_Ther_bal_beam;
                            dr1HospEmp["Occ_Ther_dex_ther"] = objHospEmpanelRehab2BO.Occ_Ther_dex_ther;
                            dr1HospEmp["Occ_Ther_sand_unt"] = objHospEmpanelRehab2BO.Occ_Ther_sand_unt;
                            dr1HospEmp["Occ_Ther_corner_chr"] = objHospEmpanelRehab2BO.Occ_Ther_corner_chr;
                            dr1HospEmp["Occ_Ther_adl_brd_button"] = objHospEmpanelRehab2BO.Occ_Ther_adl_brd_button;
                            dr1HospEmp["Occ_Ther_gym"] = objHospEmpanelRehab2BO.Occ_Ther_gym;
                            dr1HospEmp["Occ_Ther_pyrd"] = objHospEmpanelRehab2BO.Occ_Ther_pyrd;
                            dr1HospEmp["Occ_Ther_rpe_pull"] = objHospEmpanelRehab2BO.Occ_Ther_rpe_pull;
                            dr1HospEmp["Occ_Ther_med_ball"] = objHospEmpanelRehab2BO.Occ_Ther_med_ball;
                            dr1HospEmp["Occ_Ther_foot_rck"] = objHospEmpanelRehab2BO.Occ_Ther_foot_rck;

                            dr1HospEmp["phy_phy_mat"] = objHospEmpanelRehab2BO.phy_phy_mat;
                            dr1HospEmp["phy_wgt_jack"] = objHospEmpanelRehab2BO.phy_wgt_jack;
                            dr1HospEmp["phy_act_fun"] = objHospEmpanelRehab2BO.phy_act_fun;
                            dr1HospEmp["phy_squ_tble"] = objHospEmpanelRehab2BO.phy_squ_tble;
                            dr1HospEmp["phy_trpd_dex"] = objHospEmpanelRehab2BO.phy_trpd_dex;
                            dr1HospEmp["phy_prll_ball"] = objHospEmpanelRehab2BO.phy_prll_ball;
                            dr1HospEmp["phy_stand_frm"] = objHospEmpanelRehab2BO.phy_stand_frm;
                            dr1HospEmp["phy_para_wax"] = objHospEmpanelRehab2BO.phy_para_wax;
                            dr1HospEmp["phy_wegt_buff"] = objHospEmpanelRehab2BO.phy_wegt_buff;
                            dr1HospEmp["phy_ladd_over"] = objHospEmpanelRehab2BO.phy_ladd_over;
                            dr1HospEmp["phy_stat_cy"] = objHospEmpanelRehab2BO.phy_stat_cy;
                            dr1HospEmp["phy_mar_wheel"] = objHospEmpanelRehab2BO.phy_mar_wheel;
                            dr1HospEmp["phy_bas_exc"] = objHospEmpanelRehab2BO.phy_bas_exc;
                            dr1HospEmp["phy_wrt_hand"] = objHospEmpanelRehab2BO.phy_wrt_hand;
                            dr1HospEmp["phy_ank_exc"] = objHospEmpanelRehab2BO.phy_ank_exc;
                            dr1HospEmp["phy_quad_exc"] = objHospEmpanelRehab2BO.phy_quad_exc;
                            dr1HospEmp["phy_hot_cold"] = objHospEmpanelRehab2BO.phy_hot_cold;
                            dr1HospEmp["phy_chir_dev"] = objHospEmpanelRehab2BO.phy_chir_dev;
                            dr1HospEmp["phy_moto_int"] = objHospEmpanelRehab2BO.phy_moto_int;
                            dr1HospEmp["phy_int_lcd"] = objHospEmpanelRehab2BO.phy_int_lcd;
                            dr1HospEmp["phy_ult_lcd"] = objHospEmpanelRehab2BO.phy_ult_lcd;
                            dr1HospEmp["phy_weg_blnk_2kg"] = objHospEmpanelRehab2BO.phy_weg_blnk_2kg;
                            dr1HospEmp["phy_small_roll_13_3"] = objHospEmpanelRehab2BO.phy_small_roll_13_3;
                            dr1HospEmp["phy_vest_swg"] = objHospEmpanelRehab2BO.phy_vest_swg;
                            dr1HospEmp["phy_stand_table"] = objHospEmpanelRehab2BO.phy_stand_table;
                            dr1HospEmp["phy_walk"] = objHospEmpanelRehab2BO.phy_walk;
                            dr1HospEmp["phy_cere"] = objHospEmpanelRehab2BO.phy_cere;
                            dr1HospEmp["phy_floor_sit"] = objHospEmpanelRehab2BO.phy_floor_sit;
                            dr1HospEmp["phy_IR_UVR"] = objHospEmpanelRehab2BO.phy_IR_UVR;
                            dr1HospEmp["phy_mobi_stab"] = objHospEmpanelRehab2BO.phy_mobi_stab;
                            dr1HospEmp["phy_reci_pall"] = objHospEmpanelRehab2BO.phy_reci_pall;
                            dr1HospEmp["phy_cont_pass"] = objHospEmpanelRehab2BO.phy_cont_pass;
                            dr1HospEmp["phy_bas_equip"] = objHospEmpanelRehab2BO.phy_bas_equip;
                            dr1HospEmp["phy_shld_exce"] = objHospEmpanelRehab2BO.phy_shld_exce;
                            dr1HospEmp["phy_sup_exc"] = objHospEmpanelRehab2BO.phy_sup_exc;
                            dr1HospEmp["phy_electr_mus"] = objHospEmpanelRehab2BO.phy_electr_mus;
                            dr1HospEmp["phy_sand_bag"] = objHospEmpanelRehab2BO.phy_sand_bag;
                            dr1HospEmp["phy_stan_sit"] = objHospEmpanelRehab2BO.phy_stan_sit;
                            dr1HospEmp["phy_shrt_dial"] = objHospEmpanelRehab2BO.phy_shrt_dial;
                            dr1HospEmp["phy_moist_heat"] = objHospEmpanelRehab2BO.phy_moist_heat;
                            dr1HospEmp["phy_laser_ther"] = objHospEmpanelRehab2BO.phy_laser_ther;
                            dr1HospEmp["phy_contrat"] = objHospEmpanelRehab2BO.phy_contrat;

                            dr1HospEmp["Sph_Thry_sph_laug"] = objHospEmpanelRehab2BO.Sph_Thry_sph_laug;
                            dr1HospEmp["Sph_Thry_sph_thry_room"] = objHospEmpanelRehab2BO.Sph_Thry_sph_thry_room;
                            dr1HospEmp["Sph_Thry_room_shuld"] = objHospEmpanelRehab2BO.Sph_Thry_room_shuld;
                            dr1HospEmp["Sph_Thry_vaghmi"] = objHospEmpanelRehab2BO.Sph_Thry_vaghmi;
                            dr1HospEmp["Sph_Thry_spir"] = objHospEmpanelRehab2BO.Sph_Thry_spir;
                            dr1HospEmp["Sph_Thry_electro"] = objHospEmpanelRehab2BO.Sph_Thry_electro;
                            dr1HospEmp["Sph_Thry_dual_mir"] = objHospEmpanelRehab2BO.Sph_Thry_dual_mir;
                            dr1HospEmp["Sph_Thry_aud_mir"] = objHospEmpanelRehab2BO.Sph_Thry_aud_mir;
                            dr1HospEmp["Sph_Thry_toys_ess"] = objHospEmpanelRehab2BO.Sph_Thry_toys_ess;
                            dr1HospEmp["Sph_Thry_mirror"] = objHospEmpanelRehab2BO.Sph_Thry_mirror;
                            dr1HospEmp["Sph_Thry_flash_crd"] = objHospEmpanelRehab2BO.Sph_Thry_flash_crd;
                            dr1HospEmp["Sph_Thry_toy_mat"] = objHospEmpanelRehab2BO.Sph_Thry_toy_mat;
                            dr1HospEmp["Sph_Thry_fing_pup"] = objHospEmpanelRehab2BO.Sph_Thry_fing_pup;
                            dr1HospEmp["Sph_Thry_pret_ply_kit"] = objHospEmpanelRehab2BO.Sph_Thry_pret_ply_kit;
                            dr1HospEmp["Sph_Thry_prg_mont"] = objHospEmpanelRehab2BO.Sph_Thry_prg_mont;
                            dr1HospEmp["Sph_Thry_room_adq"] = objHospEmpanelRehab2BO.Sph_Thry_room_adq;
                            dr1HospEmp["Sph_Thry_sund_proof"] = objHospEmpanelRehab2BO.Sph_Thry_sund_proof;
                            dr1HospEmp["Sph_Thry_syst_anly"] = objHospEmpanelRehab2BO.Sph_Thry_syst_anly;
                            dr1HospEmp["Sph_Thry_nasmo"] = objHospEmpanelRehab2BO.Sph_Thry_nasmo;
                            dr1HospEmp["Sph_Thry_pit_pip"] = objHospEmpanelRehab2BO.Sph_Thry_pit_pip;
                            dr1HospEmp["Sph_Thry_lar_ther"] = objHospEmpanelRehab2BO.Sph_Thry_lar_ther;
                            dr1HospEmp["Sph_Thry_vide_rcrd"] = objHospEmpanelRehab2BO.Sph_Thry_vide_rcrd;
                            dr1HospEmp["Sph_Thry_ton_press"] = objHospEmpanelRehab2BO.Sph_Thry_ton_press;
                            dr1HospEmp["Sph_Thry_torche"] = objHospEmpanelRehab2BO.Sph_Thry_torche;
                            dr1HospEmp["Sph_Thry_pic_charts"] = objHospEmpanelRehab2BO.Sph_Thry_pic_charts;
                            dr1HospEmp["Sph_Thry_sound_make"] = objHospEmpanelRehab2BO.Sph_Thry_sound_make;
                            dr1HospEmp["Sph_Thry_draw_sund"] = objHospEmpanelRehab2BO.Sph_Thry_draw_sund;

                            dr1HospEmp["spl_edu_pin_mirr"] = objHospEmpanelRehab2BO.spl_edu_pin_mirr;
                            dr1HospEmp["spl_edu_led"] = objHospEmpanelRehab2BO.spl_edu_led;
                            dr1HospEmp["spl_edu_sund_act"] = objHospEmpanelRehab2BO.spl_edu_sund_act;
                            dr1HospEmp["spl_edu_opt_fib"] = objHospEmpanelRehab2BO.spl_edu_opt_fib;
                            dr1HospEmp["spl_edu_blue_led_150"] = objHospEmpanelRehab2BO.spl_edu_blue_led_150;
                            dr1HospEmp["spl_edu_rotat_drum"] = objHospEmpanelRehab2BO.spl_edu_rotat_drum;
                            dr1HospEmp["spl_edu_chime_frame"] = objHospEmpanelRehab2BO.spl_edu_chime_frame;
                            dr1HospEmp["spl_edu_bol_swg"] = objHospEmpanelRehab2BO.spl_edu_bol_swg;
                            dr1HospEmp["spl_edu_tyre_swing"] = objHospEmpanelRehab2BO.spl_edu_tyre_swing;
                            dr1HospEmp["spl_edu_rhy_rock"] = objHospEmpanelRehab2BO.spl_edu_rhy_rock;
                            dr1HospEmp["spl_edu_ball_pool"] = objHospEmpanelRehab2BO.spl_edu_ball_pool;
                            dr1HospEmp["spl_edu_bean_bag"] = objHospEmpanelRehab2BO.spl_edu_bean_bag;
                            dr1HospEmp["spl_edu_sim_puzzle"] = objHospEmpanelRehab2BO.spl_edu_sim_puzzle;
                            dr1HospEmp["spl_edu_chrt_fizzle"] = objHospEmpanelRehab2BO.spl_edu_chrt_fizzle;
                            dr1HospEmp["spl_edu_ear_memory"] = objHospEmpanelRehab2BO.spl_edu_ear_memory;
                            dr1HospEmp["spl_edu_fire_ball"] = objHospEmpanelRehab2BO.spl_edu_fire_ball;
                            dr1HospEmp["spl_edu_led_bubb"] = objHospEmpanelRehab2BO.spl_edu_led_bubb;
                            dr1HospEmp["spl_edu_blue_led"] = objHospEmpanelRehab2BO.spl_edu_blue_led;
                            dr1HospEmp["spl_edu_bubble_tub"] = objHospEmpanelRehab2BO.spl_edu_bubble_tub;
                            dr1HospEmp["spl_edu_led_bubble"] = objHospEmpanelRehab2BO.spl_edu_led_bubble;
                            dr1HospEmp["spl_edu_mirror_chime"] = objHospEmpanelRehab2BO.spl_edu_mirror_chime;
                            dr1HospEmp["spl_edu_plat_swing"] = objHospEmpanelRehab2BO.spl_edu_plat_swing;
                            dr1HospEmp["spl_edu_rope_lad"] = objHospEmpanelRehab2BO.spl_edu_rope_lad;
                            dr1HospEmp["spl_edu_bal_brds"] = objHospEmpanelRehab2BO.spl_edu_bal_brds;
                            dr1HospEmp["spl_edu_tune"] = objHospEmpanelRehab2BO.spl_edu_tune;
                            dr1HospEmp["spl_edu_real_size"] = objHospEmpanelRehab2BO.spl_edu_real_size;
                            dr1HospEmp["spl_edu_build_blck"] = objHospEmpanelRehab2BO.spl_edu_build_blck;
                            dr1HospEmp["spl_edu_good_habit"] = objHospEmpanelRehab2BO.spl_edu_good_habit;
                            dr1HospEmp["spl_edu_stry_tell"] = objHospEmpanelRehab2BO.spl_edu_stry_tell;
                            dt1HospEmp.Rows.Add(dt1HospEmp);

                            #endregion
                            DataTable dt1 = new DataTable();
                            //objHospitalEmpanelmentBAL.InsertRehabdetails1(dt1HospEmp, refno, hid);
                            objRehabilitationDetails.InsertRehabdetails1(objHospEmpanelRehab2BO);

                            #region sensor & neru & intel
                            DataTable dt2HospEmp = new DataTable();
                            dt2HospEmp.Columns.Add("Sen_Intg_sensory_intr");
                            dt2HospEmp.Columns.Add("Sen_Intg_wall_mount");
                            dt2HospEmp.Columns.Add("Sen_Intg_smell_integr");
                            dt2HospEmp.Columns.Add("Sen_Intg_interactive_touch");
                            dt2HospEmp.Columns.Add("Sen_Intg_brush_touch");
                            dt2HospEmp.Columns.Add("Sen_Intg_color_beat");
                            dt2HospEmp.Columns.Add("Sen_Intg_dance_light");
                            dt2HospEmp.Columns.Add("Sen_Intg_vibra_bdy");
                            dt2HospEmp.Columns.Add("Sen_Intg_inter_lock");
                            dt2HospEmp.Columns.Add("Sen_Intg_floorsim");
                            dt2HospEmp.Columns.Add("Sen_Intg_material_sound");
                            dt2HospEmp.Columns.Add("Sen_Intg_visual_sen");
                            dt2HospEmp.Columns.Add("Sen_Intg_sen_motor");
                            dt2HospEmp.Columns.Add("Sen_Intg_scooter_brd");
                            dt2HospEmp.Columns.Add("Sen_Intg_adp_stool");
                            dt2HospEmp.Columns.Add("Sen_Intg_radium");
                            dt2HospEmp.Columns.Add("Sen_Intg_visual_toys");

                            dt2HospEmp.Columns.Add("neuro_log_treat_equip");
                            dt2HospEmp.Columns.Add("neuro_log_bol");
                            dt2HospEmp.Columns.Add("neuro_log_para_craw");
                            dt2HospEmp.Columns.Add("neuro_log_par_small");
                            dt2HospEmp.Columns.Add("neuro_log_elbow");
                            dt2HospEmp.Columns.Add("neuro_log_adl_train_dum");
                            dt2HospEmp.Columns.Add("neuro_log_adl_mtech");
                            dt2HospEmp.Columns.Add("neuro_log_door");
                            dt2HospEmp.Columns.Add("neuro_log_dum_dress");
                            dt2HospEmp.Columns.Add("neuro_log_toy");
                            dt2HospEmp.Columns.Add("neuro_log_swivel");
                            dt2HospEmp.Columns.Add("neuro_log_reach");
                            dt2HospEmp.Columns.Add("neuro_log_adaptive");
                            dt2HospEmp.Columns.Add("neuro_log_pop");
                            dt2HospEmp.Columns.Add("neuro_log_little");
                            dt2HospEmp.Columns.Add("neuro_log_soft_ball");
                            dt2HospEmp.Columns.Add("neuro_log_co_eletric");
                            dt2HospEmp.Columns.Add("neuro_log_little_big");
                            dt2HospEmp.Columns.Add("neuro_log_check_brd");
                            dt2HospEmp.Columns.Add("neuro_log_sand_water");
                            dt2HospEmp.Columns.Add("neuro_log_therband");
                            dt2HospEmp.Columns.Add("neuro_log_dura_foam");
                            dt2HospEmp.Columns.Add("neuro_log_edu_water");
                            dt2HospEmp.Columns.Add("neuro_log_edu_pic");
                            dt2HospEmp.Columns.Add("neuro_log_stamp_veg");
                            dt2HospEmp.Columns.Add("neuro_log_stamp_wild");
                            dt2HospEmp.Columns.Add("neuro_log_stamp_transport");
                            dt2HospEmp.Columns.Add("neuro_log_edu_wooden");
                            dt2HospEmp.Columns.Add("neuro_log_grown_plant");
                            dt2HospEmp.Columns.Add("neuro_log_foot");
                            dt2HospEmp.Columns.Add("neuro_log_lack");
                            dt2HospEmp.Columns.Add("neuro_log_footstep");
                            dt2HospEmp.Columns.Add("neuro_log_season");

                            dt2HospEmp.Columns.Add("neuro_log_pro_wedg");
                            dt2HospEmp.Columns.Add("neuro_log_stan_frame");
                            dt2HospEmp.Columns.Add("neuro_log_recip");
                            dt2HospEmp.Columns.Add("neuro_log_elbow_crut");
                            dt2HospEmp.Columns.Add("neuro_log_bean_bag");
                            dt2HospEmp.Columns.Add("neuro_log_adl_train_door");
                            dt2HospEmp.Columns.Add("neuro_log_dress_frame");
                            dt2HospEmp.Columns.Add("neuro_log_cloth_clip");
                            dt2HospEmp.Columns.Add("neuro_log_gar_diff");
                            dt2HospEmp.Columns.Add("neuro_log_rock_bottom");
                            dt2HospEmp.Columns.Add("neuro_log_pen_hold");
                            dt2HospEmp.Columns.Add("neuro_log_plate");
                            dt2HospEmp.Columns.Add("neuro_log_peg");
                            dt2HospEmp.Columns.Add("neuro_log_clay");
                            dt2HospEmp.Columns.Add("neuro_log_coin");
                            dt2HospEmp.Columns.Add("neuro_log_hand_exce");
                            dt2HospEmp.Columns.Add("neuro_log_mag_peg");
                            dt2HospEmp.Columns.Add("neuro_log_cont_pass");
                            dt2HospEmp.Columns.Add("neuro_log_fin_ext");
                            dt2HospEmp.Columns.Add("neuro_log_ball");
                            dt2HospEmp.Columns.Add("neuro_log_brd_50");
                            dt2HospEmp.Columns.Add("neuro_log_spl_6col");
                            dt2HospEmp.Columns.Add("neuro_log_flash");
                            dt2HospEmp.Columns.Add("neuro_log_clk_frame");
                            dt2HospEmp.Columns.Add("neuro_log_stamp_frt");
                            dt2HospEmp.Columns.Add("neuro_log_stamp_dom");
                            dt2HospEmp.Columns.Add("neuro_log_wood_num");
                            dt2HospEmp.Columns.Add("neuro_log_day_brid");
                            dt2HospEmp.Columns.Add("neuro_log_hadprnt");
                            dt2HospEmp.Columns.Add("neuro_log_odd");
                            dt2HospEmp.Columns.Add("neuro_log_daily_kit");
                            dt2HospEmp.Columns.Add("neuro_log_fest_stry");

                            dt2HospEmp.Columns.Add("IntllDis_wood_59_20");
                            dt2HospEmp.Columns.Add("IntllDis_spl_des_6");
                            dt2HospEmp.Columns.Add("IntllDis_1flash");
                            dt2HospEmp.Columns.Add("IntllDis_clk_face");
                            dt2HospEmp.Columns.Add("IntllDis_stamp_frt");
                            dt2HospEmp.Columns.Add("IntllDis_stamp_dom");
                            dt2HospEmp.Columns.Add("IntllDis_wood_num");
                            dt2HospEmp.Columns.Add("IntllDis_daybride");
                            dt2HospEmp.Columns.Add("IntllDis_hndprnt");
                            dt2HospEmp.Columns.Add("IntllDis_odd_even");
                            dt2HospEmp.Columns.Add("IntllDis_foot_20_shape");
                            dt2HospEmp.Columns.Add("IntllDis_wear");
                            dt2HospEmp.Columns.Add("IntllDis_25word");
                            dt2HospEmp.Columns.Add("IntllDis_daily");
                            dt2HospEmp.Columns.Add("IntllDis_filp_chrt");
                            dt2HospEmp.Columns.Add("IntllDis_manul");
                            dt2HospEmp.Columns.Add("IntllDis_grade");
                            dt2HospEmp.Columns.Add("IntllDis_tech_learn");
                            dt2HospEmp.Columns.Add("IntllDis_grade_level");
                            dt2HospEmp.Columns.Add("IntllDis_fun_asse");
                            dt2HospEmp.Columns.Add("IntllDis_develp_screen");
                            dt2HospEmp.Columns.Add("IntllDis_ind_scale");

                            dt2HospEmp.Columns.Add("IntllDis_edu_water");
                            dt2HospEmp.Columns.Add("IntllDis_edu_pic");
                            dt2HospEmp.Columns.Add("IntllDis_stamp_veg");
                            dt2HospEmp.Columns.Add("IntllDis_stamp_wild");
                            dt2HospEmp.Columns.Add("IntllDis_stamp_trans");
                            dt2HospEmp.Columns.Add("IntllDis_edu_wood");
                            dt2HospEmp.Columns.Add("IntllDis_grw_plant");
                            dt2HospEmp.Columns.Add("IntllDis_foot_11_20");
                            dt2HospEmp.Columns.Add("IntllDis_lack_3");
                            dt2HospEmp.Columns.Add("IntllDis_fest_sqz");
                            dt2HospEmp.Columns.Add("IntllDis_25_pic");
                            dt2HospEmp.Columns.Add("IntllDis_25_word");
                            dt2HospEmp.Columns.Add("IntllDis_mod_chair");
                            dt2HospEmp.Columns.Add("IntllDis_wordbook");
                            dt2HospEmp.Columns.Add("IntllDis_stick");
                            dt2HospEmp.Columns.Add("IntllDis_geo_shape");
                            dt2HospEmp.Columns.Add("IntllDis_cai");
                            dt2HospEmp.Columns.Add("IntllDis_GLAD");
                            dt2HospEmp.Columns.Add("IntllDis_MISIC");
                            dt2HospEmp.Columns.Add("IntllDis_VSMS");
                            dt2HospEmp.Columns.Add("IntllDis_CARS");

                            DataRow dr2HospEmp = dt2HospEmp.NewRow();
                            dr2HospEmp["Sen_Intg_sensory_intr"] = objHospEmpanelRehab1BO.Sen_Intg_sensory_intr;
                            dr2HospEmp["Sen_Intg_wall_mount"] = objHospEmpanelRehab1BO.Sen_Intg_wall_mount;
                            dr2HospEmp["Sen_Intg_smell_integr"] = objHospEmpanelRehab1BO.Sen_Intg_smell_integr;
                            dr2HospEmp["Sen_Intg_interactive_touch"] = objHospEmpanelRehab1BO.Sen_Intg_interactive_touch;
                            dr2HospEmp["Sen_Intg_brush_touch"] = objHospEmpanelRehab1BO.Sen_Intg_brush_touch;
                            dr2HospEmp["Sen_Intg_color_beat"] = objHospEmpanelRehab1BO.Sen_Intg_color_beat;
                            dr2HospEmp["Sen_Intg_dance_light"] = objHospEmpanelRehab1BO.Sen_Intg_dance_light;
                            dr2HospEmp["Sen_Intg_vibra_bdy"] = objHospEmpanelRehab1BO.Sen_Intg_vibra_bdy;
                            dr2HospEmp["Sen_Intg_inter_lock"] = objHospEmpanelRehab1BO.Sen_Intg_inter_lock;
                            dr2HospEmp["Sen_Intg_floorsim"] = objHospEmpanelRehab1BO.Sen_Intg_floorsim;
                            dr2HospEmp["Sen_Intg_material_sound"] = objHospEmpanelRehab1BO.Sen_Intg_material_sound;
                            dr2HospEmp["Sen_Intg_visual_sen"] = objHospEmpanelRehab1BO.Sen_Intg_visual_sen;
                            dr2HospEmp["Sen_Intg_sen_motor"] = objHospEmpanelRehab1BO.Sen_Intg_sen_motor;
                            dr2HospEmp["Sen_Intg_scooter_brd"] = objHospEmpanelRehab1BO.Sen_Intg_scooter_brd;
                            dr2HospEmp["Sen_Intg_adp_stool"] = objHospEmpanelRehab1BO.Sen_Intg_adp_stool;
                            dr2HospEmp["Sen_Intg_radium"] = objHospEmpanelRehab1BO.Sen_Intg_radium;
                            dr2HospEmp["Sen_Intg_visual_toys"] = objHospEmpanelRehab1BO.Sen_Intg_visual_toys;

                            dr2HospEmp["neuro_log_treat_equip"] = objHospEmpanelRehab1BO.neuro_log_treat_equip;
                            dr2HospEmp["neuro_log_bol"] = objHospEmpanelRehab1BO.neuro_log_bol;
                            dr2HospEmp["neuro_log_para_craw"] = objHospEmpanelRehab1BO.neuro_log_para_craw;
                            dr2HospEmp["neuro_log_par_small"] = objHospEmpanelRehab1BO.neuro_log_par_small;
                            dr2HospEmp["neuro_log_elbow"] = objHospEmpanelRehab1BO.neuro_log_elbow;
                            dr2HospEmp["neuro_log_adl_train_dum"] = objHospEmpanelRehab1BO.neuro_log_adl_train_dum;
                            dr2HospEmp["neuro_log_adl_mtech"] = objHospEmpanelRehab1BO.neuro_log_adl_mtech;
                            dr2HospEmp["neuro_log_door"] = objHospEmpanelRehab1BO.neuro_log_door;
                            dr2HospEmp["neuro_log_dum_dress"] = objHospEmpanelRehab1BO.neuro_log_dum_dress;
                            dr2HospEmp["neuro_log_toy"] = objHospEmpanelRehab1BO.neuro_log_toy;
                            dr2HospEmp["neuro_log_swivel"] = objHospEmpanelRehab1BO.neuro_log_swivel;
                            dr2HospEmp["neuro_log_reach"] = objHospEmpanelRehab1BO.neuro_log_reach;
                            dr2HospEmp["neuro_log_adaptive"] = objHospEmpanelRehab1BO.neuro_log_adaptive;
                            dr2HospEmp["neuro_log_pop"] = objHospEmpanelRehab1BO.neuro_log_pop;
                            dr2HospEmp["neuro_log_little"] = objHospEmpanelRehab1BO.neuro_log_little;
                            dr2HospEmp["neuro_log_soft_ball"] = objHospEmpanelRehab1BO.neuro_log_soft_ball;
                            dr2HospEmp["neuro_log_co_eletric"] = objHospEmpanelRehab1BO.neuro_log_co_eletric;
                            dr2HospEmp["neuro_log_little_big"] = objHospEmpanelRehab1BO.neuro_log_little_big;
                            dr2HospEmp["neuro_log_check_brd"] = objHospEmpanelRehab1BO.neuro_log_check_brd;
                            dr2HospEmp["neuro_log_sand_water"] = objHospEmpanelRehab1BO.neuro_log_sand_water;
                            dr2HospEmp["neuro_log_therband"] = objHospEmpanelRehab1BO.neuro_log_therband;
                            dr2HospEmp["neuro_log_dura_foam"] = objHospEmpanelRehab1BO.neuro_log_dura_foam;
                            dr2HospEmp["neuro_log_edu_water"] = objHospEmpanelRehab1BO.neuro_log_edu_water;
                            dr2HospEmp["neuro_log_edu_pic"] = objHospEmpanelRehab1BO.neuro_log_edu_pic;
                            dr2HospEmp["neuro_log_stamp_veg"] = objHospEmpanelRehab1BO.neuro_log_stamp_veg;
                            dr2HospEmp["neuro_log_stamp_wild"] = objHospEmpanelRehab1BO.neuro_log_stamp_wild;
                            dr2HospEmp["neuro_log_stamp_transport"] = objHospEmpanelRehab1BO.neuro_log_stamp_transport;
                            dr2HospEmp["neuro_log_edu_wooden"] = objHospEmpanelRehab1BO.neuro_log_edu_wooden;
                            dr2HospEmp["neuro_log_grown_plant"] = objHospEmpanelRehab1BO.neuro_log_grown_plant;
                            dr2HospEmp["neuro_log_foot"] = objHospEmpanelRehab1BO.neuro_log_foot;
                            dr2HospEmp["neuro_log_lack"] = objHospEmpanelRehab1BO.neuro_log_lack;
                            dr2HospEmp["neuro_log_footstep"] = objHospEmpanelRehab1BO.neuro_log_footstep;
                            dr2HospEmp["neuro_log_season"] = objHospEmpanelRehab1BO.neuro_log_season;

                            dr2HospEmp["neuro_log_pro_wedg"] = objHospEmpanelRehab1BO.neuro_log_pro_wedg;
                            dr2HospEmp["neuro_log_stan_frame"] = objHospEmpanelRehab1BO.neuro_log_stan_frame;
                            dr2HospEmp["neuro_log_recip"] = objHospEmpanelRehab1BO.neuro_log_recip;
                            dr2HospEmp["neuro_log_elbow_crut"] = objHospEmpanelRehab1BO.neuro_log_elbow_crut;
                            dr2HospEmp["neuro_log_bean_bag"] = objHospEmpanelRehab1BO.neuro_log_bean_bag;
                            dr2HospEmp["neuro_log_adl_train_door"] = objHospEmpanelRehab1BO.neuro_log_adl_train_door;
                            dr2HospEmp["neuro_log_dress_frame"] = objHospEmpanelRehab1BO.neuro_log_dress_frame;
                            dr2HospEmp["neuro_log_cloth_clip"] = objHospEmpanelRehab1BO.neuro_log_cloth_clip;
                            dr2HospEmp["neuro_log_gar_diff"] = objHospEmpanelRehab1BO.neuro_log_gar_diff;
                            dr2HospEmp["neuro_log_rock_bottom"] = objHospEmpanelRehab1BO.neuro_log_rock_bottom;
                            dr2HospEmp["neuro_log_pen_hold"] = objHospEmpanelRehab1BO.neuro_log_pen_hold;
                            dr2HospEmp["neuro_log_plate"] = objHospEmpanelRehab1BO.neuro_log_plate;
                            dr2HospEmp["neuro_log_peg"] = objHospEmpanelRehab1BO.neuro_log_peg;
                            dr2HospEmp["neuro_log_clay"] = objHospEmpanelRehab1BO.neuro_log_clay;
                            dr2HospEmp["neuro_log_coin"] = objHospEmpanelRehab1BO.neuro_log_coin;
                            dr2HospEmp["neuro_log_hand_exce"] = objHospEmpanelRehab1BO.neuro_log_hand_exce;
                            dr2HospEmp["neuro_log_mag_peg"] = objHospEmpanelRehab1BO.neuro_log_mag_peg;
                            dr2HospEmp["neuro_log_cont_pass"] = objHospEmpanelRehab1BO.neuro_log_cont_pass;
                            dr2HospEmp["neuro_log_fin_ext"] = objHospEmpanelRehab1BO.neuro_log_fin_ext;
                            dr2HospEmp["neuro_log_ball"] = objHospEmpanelRehab1BO.neuro_log_ball;
                            dr2HospEmp["neuro_log_brd_50"] = objHospEmpanelRehab1BO.neuro_log_brd_50;
                            dr2HospEmp["neuro_log_spl_6col"] = objHospEmpanelRehab1BO.neuro_log_spl_6col;
                            dr2HospEmp["neuro_log_flash"] = objHospEmpanelRehab1BO.neuro_log_flash;
                            dr2HospEmp["neuro_log_clk_frame"] = objHospEmpanelRehab1BO.neuro_log_clk_frame;
                            dr2HospEmp["neuro_log_stamp_frt"] = objHospEmpanelRehab1BO.neuro_log_stamp_frt;
                            dr2HospEmp["neuro_log_stamp_dom"] = objHospEmpanelRehab1BO.neuro_log_stamp_dom;
                            dr2HospEmp["neuro_log_wood_num"] = objHospEmpanelRehab1BO.neuro_log_wood_num;
                            dr2HospEmp["neuro_log_day_brid"] = objHospEmpanelRehab1BO.neuro_log_day_brid;
                            dr2HospEmp["neuro_log_hadprnt"] = objHospEmpanelRehab1BO.neuro_log_hadprnt;
                            dr2HospEmp["neuro_log_odd"] = objHospEmpanelRehab1BO.neuro_log_odd;
                            dr2HospEmp["neuro_log_daily_kit"] = objHospEmpanelRehab1BO.neuro_log_daily_kit;
                            dr2HospEmp["neuro_log_fest_stry"] = objHospEmpanelRehab1BO.neuro_log_fest_stry;

                            dr2HospEmp["IntllDis_wood_59_20"] = objHospEmpanelRehab1BO.IntllDis_wood_59_20;
                            dr2HospEmp["IntllDis_spl_des_6"] = objHospEmpanelRehab1BO.IntllDis_spl_des_6;
                            dr2HospEmp["IntllDis_1flash"] = objHospEmpanelRehab1BO.IntllDis_1flash;
                            dr2HospEmp["IntllDis_clk_face"] = objHospEmpanelRehab1BO.IntllDis_clk_face;
                            dr2HospEmp["IntllDis_stamp_frt"] = objHospEmpanelRehab1BO.IntllDis_stamp_frt;
                            dr2HospEmp["IntllDis_stamp_dom"] = objHospEmpanelRehab1BO.IntllDis_stamp_dom;
                            dr2HospEmp["IntllDis_wood_num"] = objHospEmpanelRehab1BO.IntllDis_wood_num;
                            dr2HospEmp["IntllDis_daybride"] = objHospEmpanelRehab1BO.IntllDis_daybride;
                            dr2HospEmp["IntllDis_hndprnt"] = objHospEmpanelRehab1BO.IntllDis_hndprnt;
                            dr2HospEmp["IntllDis_odd_even"] = objHospEmpanelRehab1BO.IntllDis_odd_even;
                            dr2HospEmp["IntllDis_foot_20_shape"] = objHospEmpanelRehab1BO.IntllDis_foot_20_shape;
                            dr2HospEmp["IntllDis_wear"] = objHospEmpanelRehab1BO.IntllDis_wear;
                            dr2HospEmp["IntllDis_25word"] = objHospEmpanelRehab1BO.IntllDis_25word;
                            dr2HospEmp["IntllDis_daily"] = objHospEmpanelRehab1BO.IntllDis_daily;
                            dr2HospEmp["IntllDis_filp_chrt"] = objHospEmpanelRehab1BO.IntllDis_filp_chrt;
                            dr2HospEmp["IntllDis_manul"] = objHospEmpanelRehab1BO.IntllDis_manul;
                            dr2HospEmp["IntllDis_grade"] = objHospEmpanelRehab1BO.IntllDis_grade;
                            dr2HospEmp["IntllDis_tech_learn"] = objHospEmpanelRehab1BO.IntllDis_tech_learn;
                            dr2HospEmp["IntllDis_grade_level"] = objHospEmpanelRehab1BO.IntllDis_grade_level;
                            dr2HospEmp["IntllDis_fun_asse"] = objHospEmpanelRehab1BO.IntllDis_fun_asse;
                            dr2HospEmp["IntllDis_develp_screen"] = objHospEmpanelRehab1BO.IntllDis_develp_screen;
                            dr2HospEmp["IntllDis_ind_scale"] = objHospEmpanelRehab1BO.IntllDis_ind_scale;

                            dr2HospEmp["IntllDis_edu_water"] = objHospEmpanelRehab1BO.IntllDis_edu_water;
                            dr2HospEmp["IntllDis_edu_pic"] = objHospEmpanelRehab1BO.IntllDis_edu_pic;
                            dr2HospEmp["IntllDis_stamp_veg"] = objHospEmpanelRehab1BO.IntllDis_stamp_veg;
                            dr2HospEmp["IntllDis_stamp_wild"] = objHospEmpanelRehab1BO.IntllDis_stamp_wild;
                            dr2HospEmp["IntllDis_stamp_trans"] = objHospEmpanelRehab1BO.IntllDis_stamp_trans;
                            dr2HospEmp["IntllDis_edu_wood"] = objHospEmpanelRehab1BO.IntllDis_edu_wood;
                            dr2HospEmp["IntllDis_grw_plant"] = objHospEmpanelRehab1BO.IntllDis_grw_plant;
                            dr2HospEmp["IntllDis_foot_11_20"] = objHospEmpanelRehab1BO.IntllDis_foot_11_20;
                            dr2HospEmp["IntllDis_lack_3"] = objHospEmpanelRehab1BO.IntllDis_lack_3;
                            dr2HospEmp["IntllDis_fest_sqz"] = objHospEmpanelRehab1BO.IntllDis_fest_sqz;
                            dr2HospEmp["IntllDis_25_pic"] = objHospEmpanelRehab1BO.IntllDis_25_pic;
                            dr2HospEmp["IntllDis_25_word"] = objHospEmpanelRehab1BO.IntllDis_25_word;
                            dr2HospEmp["IntllDis_mod_chair"] = objHospEmpanelRehab1BO.IntllDis_mod_chair;
                            dr2HospEmp["IntllDis_wordbook"] = objHospEmpanelRehab1BO.IntllDis_wordbook;
                            dr2HospEmp["IntllDis_stick"] = objHospEmpanelRehab1BO.IntllDis_stick;
                            dr2HospEmp["IntllDis_geo_shape"] = objHospEmpanelRehab1BO.IntllDis_geo_shape;
                            dr2HospEmp["IntllDis_cai"] = objHospEmpanelRehab1BO.IntllDis_cai;
                            dr2HospEmp["IntllDis_GLAD"] = objHospEmpanelRehab1BO.IntllDis_GLAD;
                            dr2HospEmp["IntllDis_MISIC"] = objHospEmpanelRehab1BO.IntllDis_MISIC;
                            dr2HospEmp["IntllDis_VSMS"] = objHospEmpanelRehab1BO.IntllDis_VSMS;
                            dr2HospEmp["IntllDis_CARS"] = objHospEmpanelRehab1BO.IntllDis_CARS;
                            dt2HospEmp.Rows.Add(dr2HospEmp);

                            #endregion

                            DataTable dt2 = new DataTable();
                            //objHospitalEmpanelmentBAL.InsertRehabdetails2(dt2HospEmp, refno, hid);
                            objRehabilitationDetails.InsertRehabdetails2(objHospEmpanelRehab1BO);

                            #region Table play & CMCHIS
                            DataTable dt3HospEmp = new DataTable();
                            dt3HospEmp.Columns.Add("ply_area_out");
                            dt3HospEmp.Columns.Add("ply_area_slid");
                            dt3HospEmp.Columns.Add("ply_area_tunn");
                            dt3HospEmp.Columns.Add("ply_area_othr_toy");
                            dt3HospEmp.Columns.Add("ply_area_wall_mount");
                            dt3HospEmp.Columns.Add("ply_area_wall_test");
                            dt3HospEmp.Columns.Add("ply_area_diff_sund");
                            dt3HospEmp.Columns.Add("ply_area_crawl");
                            dt3HospEmp.Columns.Add("ply_area_floor");
                            dt3HospEmp.Columns.Add("ply_area_magic");
                            dt3HospEmp.Columns.Add("ply_area_skit");
                            dt3HospEmp.Columns.Add("ply_area_swig");
                            dt3HospEmp.Columns.Add("ply_area_see");
                            dt3HospEmp.Columns.Add("ply_area_tric");
                            dt3HospEmp.Columns.Add("ply_area_ply_indoor");
                            dt3HospEmp.Columns.Add("ply_area_wall_color");
                            dt3HospEmp.Columns.Add("ply_area_abacus");
                            dt3HospEmp.Columns.Add("ply_area_ball_pool");
                            dt3HospEmp.Columns.Add("ply_area_stand_frame");
                            dt3HospEmp.Columns.Add("ply_area_kid_tricy");
                            dt3HospEmp.Columns.Add("ply_area_inter_lock");
                            dt3HospEmp.Columns.Add("ply_area_facemask");

                            dt3HospEmp.Columns.Add("cmchis_empan_desk");
                            dt3HospEmp.Columns.Add("cmchis_empan_scan");
                            dt3HospEmp.Columns.Add("cmchis_empan_station");
                            dt3HospEmp.Columns.Add("cmchis_empan_poll_cer");
                            dt3HospEmp.Columns.Add("cmchis_empan_othr_stat");
                            dt3HospEmp.Columns.Add("cmchis_empan_comp_int");
                            dt3HospEmp.Columns.Add("cmchis_empan_bio_device");
                            dt3HospEmp.Columns.Add("cmchis_empan_bulid_plan");
                            dt3HospEmp.Columns.Add("cmchis_empan_lift");

                            DataRow dr3HospEmp = dt3HospEmp.NewRow();
                            dr3HospEmp["ply_area_out"] = objHospEmpanelRehab3BO.ply_area_out;
                            dr3HospEmp["ply_area_slid"] = objHospEmpanelRehab3BO.ply_area_slid;
                            dr3HospEmp["ply_area_tunn"] = objHospEmpanelRehab3BO.ply_area_tunn;
                            dr3HospEmp["ply_area_othr_toy"] = objHospEmpanelRehab3BO.ply_area_othr_toy;
                            dr3HospEmp["ply_area_wall_mount"] = objHospEmpanelRehab3BO.ply_area_wall_mount;
                            dr3HospEmp["ply_area_wall_test"] = objHospEmpanelRehab3BO.ply_area_wall_test;
                            dr3HospEmp["ply_area_diff_sund"] = objHospEmpanelRehab3BO.ply_area_diff_sund;
                            dr3HospEmp["ply_area_crawl"] = objHospEmpanelRehab3BO.ply_area_crawl;
                            dr3HospEmp["ply_area_floor"] = objHospEmpanelRehab3BO.ply_area_floor;
                            dr3HospEmp["ply_area_magic"] = objHospEmpanelRehab3BO.ply_area_magic;
                            dr3HospEmp["ply_area_skit"] = objHospEmpanelRehab3BO.ply_area_skit;
                            dr3HospEmp["ply_area_swig"] = objHospEmpanelRehab3BO.ply_area_swig;
                            dr3HospEmp["ply_area_see"] = objHospEmpanelRehab3BO.ply_area_see;
                            dr3HospEmp["ply_area_tric"] = objHospEmpanelRehab3BO.ply_area_tric;
                            dr3HospEmp["ply_area_ply_indoor"] = objHospEmpanelRehab3BO.ply_area_ply_indoor;
                            dr3HospEmp["ply_area_wall_color"] = objHospEmpanelRehab3BO.ply_area_wall_color;
                            dr3HospEmp["ply_area_abacus"] = objHospEmpanelRehab3BO.ply_area_abacus;
                            dr3HospEmp["ply_area_ball_pool"] = objHospEmpanelRehab3BO.ply_area_ball_pool;
                            dr3HospEmp["ply_area_stand_frame"] = objHospEmpanelRehab3BO.ply_area_stand_frame;
                            dr3HospEmp["ply_area_kid_tricy"] = objHospEmpanelRehab3BO.ply_area_kid_tricy;
                            dr3HospEmp["ply_area_inter_lock"] = objHospEmpanelRehab3BO.ply_area_inter_lock;
                            dr3HospEmp["ply_area_facemask"] = objHospEmpanelRehab3BO.ply_area_facemask;

                            dr3HospEmp["cmchis_empan_desk"] = objHospEmpanelRehab3BO.cmchis_empan_desk;
                            dr3HospEmp["cmchis_empan_scan"] = objHospEmpanelRehab3BO.cmchis_empan_scan;
                            dr3HospEmp["cmchis_empan_station"] = objHospEmpanelRehab3BO.cmchis_empan_station;
                            dr3HospEmp["cmchis_empan_poll_cer"] = objHospEmpanelRehab3BO.cmchis_empan_poll_cer;
                            dr3HospEmp["cmchis_empan_othr_stat"] = objHospEmpanelRehab3BO.cmchis_empan_othr_stat;
                            dr3HospEmp["cmchis_empan_comp_int"] = objHospEmpanelRehab3BO.cmchis_empan_comp_int;
                            dr3HospEmp["cmchis_empan_bio_device"] = objHospEmpanelRehab3BO.cmchis_empan_bio_device;
                            dr3HospEmp["cmchis_empan_bulid_plan"] = objHospEmpanelRehab3BO.cmchis_empan_bulid_plan;
                            dr3HospEmp["cmchis_empan_lift"] = objHospEmpanelRehab3BO.cmchis_empan_lift;
                            dt3HospEmp.Rows.Add(dr3HospEmp);


                            #endregion

                            DataTable dt3 = new DataTable();
                            //objHospitalEmpanelmentBAL.InsertRehabdetails3(dt3HospEmp, refno, hid);
                            objRehabilitationDetails.InsertRehabdetails3(objHospEmpanelRehab3BO);
                            //objRehabilitationDetails.Create_NewHistory_Id(newHistoryDetails, dtTableMed, dtTableFunct, dtTableSpec, dtCategories, dtCritical, dtEquipment, dtTablePast, dtSpecialists, dtOtStaff);
                            divmessage.Attributes.Add("class", "alert alert-success");
                            lblmsg.Text = "Hospital Empanelment Request is  Saved. Ref No is " + ViewState["REFNO"].ToString();
                            //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=5") + "'; </script>");

                            string url = "Stage1.aspx?refno=" + refno + "&HID=" + hid;
                            string encryptedUrl = QueryStringModule.Encrypt(url);
                            encryptedUrl = encryptedUrl + "&page=5";
                            ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");



                        }
                        else
                        {
                            objRehabilitationDetails.InsertRehabdetails(objHospEmpanelRehabBO);

                            #region occ & phy & speech & spl
                            DataTable dt1HospEmp = new DataTable();
                            dt1HospEmp.Columns.Add("Occ_Ther_Thr_Ball");
                            dt1HospEmp.Columns.Add("Occ_Ther_Bol_2f");
                            dt1HospEmp.Columns.Add("Occ_Ther_prone");
                            dt1HospEmp.Columns.Add("Occ_Ther_kaye");
                            dt1HospEmp.Columns.Add("Occ_Ther_bol_swg");
                            dt1HospEmp.Columns.Add("Occ_Ther_splint");
                            dt1HospEmp.Columns.Add("Occ_Ther_cut_out");
                            dt1HospEmp.Columns.Add("Occ_Ther_squ_toy");
                            dt1HospEmp.Columns.Add("Occ_Ther_sft_toy");
                            dt1HospEmp.Columns.Add("Occ_Ther_peg_brd");
                            dt1HospEmp.Columns.Add("Occ_Ther_gait");
                            dt1HospEmp.Columns.Add("Occ_Ther_plast_sp");
                            dt1HospEmp.Columns.Add("Occ_Ther_stain_steel");
                            dt1HospEmp.Columns.Add("Occ_Ther_led_lght");
                            dt1HospEmp.Columns.Add("Occ_Ther_row_mach");
                            dt1HospEmp.Columns.Add("Occ_Ther_shld_wheel");
                            dt1HospEmp.Columns.Add("Occ_Ther_cer_pal");
                            dt1HospEmp.Columns.Add("Occ_Ther_multi_act");
                            dt1HospEmp.Columns.Add("Occ_Ther_adl_brd_lock");
                            dt1HospEmp.Columns.Add("Occ_Ther_grip_ex");
                            dt1HospEmp.Columns.Add("Occ_Ther_pronat");
                            dt1HospEmp.Columns.Add("Occ_Ther_ank_exce");
                            dt1HospEmp.Columns.Add("Occ_Ther_post_trn");
                            dt1HospEmp.Columns.Add("Occ_Ther_wrt_roll");
                            dt1HospEmp.Columns.Add("Occ_Ther_ther_6f");
                            dt1HospEmp.Columns.Add("Occ_Ther_small_roll");
                            dt1HospEmp.Columns.Add("Occ_Ther_bal_brd");
                            dt1HospEmp.Columns.Add("Occ_Ther_tramp");
                            dt1HospEmp.Columns.Add("Occ_Ther_wood_ben");
                            dt1HospEmp.Columns.Add("Occ_Ther_spl_chair");
                            dt1HospEmp.Columns.Add("Occ_Ther_small_rat");
                            dt1HospEmp.Columns.Add("Occ_Ther_puj_bell");
                            dt1HospEmp.Columns.Add("Occ_Ther_thera_put");
                            dt1HospEmp.Columns.Add("Occ_Ther_ball_pool");
                            dt1HospEmp.Columns.Add("Occ_Ther_thick_hand");
                            dt1HospEmp.Columns.Add("Occ_Ther_plst_glss");
                            dt1HospEmp.Columns.Add("Occ_Ther_spot_cup");
                            dt1HospEmp.Columns.Add("Occ_Ther_bal_beam");
                            dt1HospEmp.Columns.Add("Occ_Ther_dex_ther");
                            dt1HospEmp.Columns.Add("Occ_Ther_sand_unt");
                            dt1HospEmp.Columns.Add("Occ_Ther_corner_chr");
                            dt1HospEmp.Columns.Add("Occ_Ther_adl_brd_button");
                            dt1HospEmp.Columns.Add("Occ_Ther_gym");
                            dt1HospEmp.Columns.Add("Occ_Ther_pyrd");
                            dt1HospEmp.Columns.Add("Occ_Ther_rpe_pull");
                            dt1HospEmp.Columns.Add("Occ_Ther_med_ball");
                            dt1HospEmp.Columns.Add("Occ_Ther_foot_rck");

                            dt1HospEmp.Columns.Add("phy_phy_mat");
                            dt1HospEmp.Columns.Add("phy_wgt_jack");
                            dt1HospEmp.Columns.Add("phy_act_fun");
                            dt1HospEmp.Columns.Add("phy_squ_tble");
                            dt1HospEmp.Columns.Add("phy_trpd_dex");
                            dt1HospEmp.Columns.Add("phy_prll_ball");
                            dt1HospEmp.Columns.Add("phy_stand_frm");
                            dt1HospEmp.Columns.Add("phy_para_wax");
                            dt1HospEmp.Columns.Add("phy_wegt_buff");
                            dt1HospEmp.Columns.Add("phy_ladd_over");
                            dt1HospEmp.Columns.Add("phy_stat_cy");
                            dt1HospEmp.Columns.Add("phy_mar_wheel");
                            dt1HospEmp.Columns.Add("phy_bas_exc");
                            dt1HospEmp.Columns.Add("phy_wrt_hand");
                            dt1HospEmp.Columns.Add("phy_ank_exc");
                            dt1HospEmp.Columns.Add("phy_quad_exc");
                            dt1HospEmp.Columns.Add("phy_hot_cold");
                            dt1HospEmp.Columns.Add("phy_chir_dev");
                            dt1HospEmp.Columns.Add("phy_moto_int");
                            dt1HospEmp.Columns.Add("phy_int_lcd");
                            dt1HospEmp.Columns.Add("phy_ult_lcd");
                            dt1HospEmp.Columns.Add("phy_weg_blnk_2kg");
                            dt1HospEmp.Columns.Add("phy_small_roll_13_3");
                            dt1HospEmp.Columns.Add("phy_vest_swg");
                            dt1HospEmp.Columns.Add("phy_stand_table");
                            dt1HospEmp.Columns.Add("phy_walk");
                            dt1HospEmp.Columns.Add("phy_cere");
                            dt1HospEmp.Columns.Add("phy_floor_sit");
                            dt1HospEmp.Columns.Add("phy_IR_UVR");
                            dt1HospEmp.Columns.Add("phy_mobi_stab");
                            dt1HospEmp.Columns.Add("phy_reci_pall");
                            dt1HospEmp.Columns.Add("phy_cont_pass");
                            dt1HospEmp.Columns.Add("phy_bas_equip");
                            dt1HospEmp.Columns.Add("phy_shld_exce");
                            dt1HospEmp.Columns.Add("phy_sup_exc");
                            dt1HospEmp.Columns.Add("phy_electr_mus");
                            dt1HospEmp.Columns.Add("phy_sand_bag");
                            dt1HospEmp.Columns.Add("phy_stan_sit");
                            dt1HospEmp.Columns.Add("phy_shrt_dial");
                            dt1HospEmp.Columns.Add("phy_moist_heat");
                            dt1HospEmp.Columns.Add("phy_laser_ther");
                            dt1HospEmp.Columns.Add("phy_contrat");

                            dt1HospEmp.Columns.Add("Sph_Thry_sph_laug");
                            dt1HospEmp.Columns.Add("Sph_Thry_sph_thry_room");
                            dt1HospEmp.Columns.Add("Sph_Thry_room_shuld");
                            dt1HospEmp.Columns.Add("Sph_Thry_vaghmi");
                            dt1HospEmp.Columns.Add("Sph_Thry_spir");
                            dt1HospEmp.Columns.Add("Sph_Thry_electro");
                            dt1HospEmp.Columns.Add("Sph_Thry_dual_mir");
                            dt1HospEmp.Columns.Add("Sph_Thry_aud_mir");
                            dt1HospEmp.Columns.Add("Sph_Thry_toys_ess");
                            dt1HospEmp.Columns.Add("Sph_Thry_mirror");
                            dt1HospEmp.Columns.Add("Sph_Thry_flash_crd");
                            //dt1HospEmp.Columns.Add("Sph_Thry_common");
                            dt1HospEmp.Columns.Add("Sph_Thry_toy_mat");
                            dt1HospEmp.Columns.Add("Sph_Thry_fing_pup");
                            dt1HospEmp.Columns.Add("Sph_Thry_pret_ply_kit");
                            dt1HospEmp.Columns.Add("Sph_Thry_prg_mont");
                            dt1HospEmp.Columns.Add("Sph_Thry_room_adq");
                            dt1HospEmp.Columns.Add("Sph_Thry_sund_proof");
                            dt1HospEmp.Columns.Add("Sph_Thry_syst_anly");
                            dt1HospEmp.Columns.Add("Sph_Thry_nasmo");
                            dt1HospEmp.Columns.Add("Sph_Thry_pit_pip");
                            dt1HospEmp.Columns.Add("Sph_Thry_lar_ther");
                            dt1HospEmp.Columns.Add("Sph_Thry_vide_rcrd");
                            dt1HospEmp.Columns.Add("Sph_Thry_ton_press");
                            dt1HospEmp.Columns.Add("Sph_Thry_torche");
                            dt1HospEmp.Columns.Add("Sph_Thry_pic_charts");
                            dt1HospEmp.Columns.Add("Sph_Thry_sound_make");
                            dt1HospEmp.Columns.Add("Sph_Thry_draw_sund");

                            dt1HospEmp.Columns.Add("spl_edu_pin_mirr");
                            dt1HospEmp.Columns.Add("spl_edu_led");
                            dt1HospEmp.Columns.Add("spl_edu_sund_act");
                            dt1HospEmp.Columns.Add("spl_edu_opt_fib");
                            dt1HospEmp.Columns.Add("spl_edu_blue_led_150");
                            dt1HospEmp.Columns.Add("spl_edu_rotat_drum");
                            dt1HospEmp.Columns.Add("spl_edu_chime_frame");
                            dt1HospEmp.Columns.Add("spl_edu_bol_swg");
                            dt1HospEmp.Columns.Add("spl_edu_tyre_swing");
                            dt1HospEmp.Columns.Add("spl_edu_rhy_rock");
                            dt1HospEmp.Columns.Add("spl_edu_ball_pool");
                            dt1HospEmp.Columns.Add("spl_edu_bean_bag");
                            dt1HospEmp.Columns.Add("spl_edu_sim_puzzle");
                            dt1HospEmp.Columns.Add("spl_edu_chrt_fizzle");
                            dt1HospEmp.Columns.Add("spl_edu_ear_memory");
                            dt1HospEmp.Columns.Add("spl_edu_fire_ball");
                            dt1HospEmp.Columns.Add("spl_edu_led_bubb");
                            dt1HospEmp.Columns.Add("spl_edu_blue_led");
                            dt1HospEmp.Columns.Add("spl_edu_bubble_tub");
                            dt1HospEmp.Columns.Add("spl_edu_led_bubble");
                            dt1HospEmp.Columns.Add("spl_edu_mirror_chime");
                            dt1HospEmp.Columns.Add("spl_edu_plat_swing");
                            dt1HospEmp.Columns.Add("spl_edu_rope_lad");
                            dt1HospEmp.Columns.Add("spl_edu_bal_brds");
                            dt1HospEmp.Columns.Add("spl_edu_tune");
                            dt1HospEmp.Columns.Add("spl_edu_real_size");
                            dt1HospEmp.Columns.Add("spl_edu_build_blck");
                            dt1HospEmp.Columns.Add("spl_edu_good_habit");
                            dt1HospEmp.Columns.Add("spl_edu_stry_tell");

                            DataRow dr1HospEmp = dt1HospEmp.NewRow();
                            dr1HospEmp["Occ_Ther_Thr_Ball"] = objHospEmpanelRehab2BO.Occ_Ther_Thr_Ball;
                            dr1HospEmp["Occ_Ther_Bol_2f"] = objHospEmpanelRehab2BO.Occ_Ther_Bol_2f;
                            dr1HospEmp["Occ_Ther_prone"] = objHospEmpanelRehab2BO.Occ_Ther_prone;
                            dr1HospEmp["Occ_Ther_kaye"] = objHospEmpanelRehab2BO.Occ_Ther_kaye;
                            dr1HospEmp["Occ_Ther_bol_swg"] = objHospEmpanelRehab2BO.Occ_Ther_bol_swg;
                            dr1HospEmp["Occ_Ther_splint"] = objHospEmpanelRehab2BO.Occ_Ther_splint;
                            dr1HospEmp["Occ_Ther_cut_out"] = objHospEmpanelRehab2BO.Occ_Ther_cut_out;
                            dr1HospEmp["Occ_Ther_squ_toy"] = objHospEmpanelRehab2BO.Occ_Ther_squ_toy;
                            dr1HospEmp["Occ_Ther_sft_toy"] = objHospEmpanelRehab2BO.Occ_Ther_sft_toy;
                            dr1HospEmp["Occ_Ther_peg_brd"] = objHospEmpanelRehab2BO.Occ_Ther_peg_brd;
                            dr1HospEmp["Occ_Ther_gait"] = objHospEmpanelRehab2BO.Occ_Ther_gait;
                            dr1HospEmp["Occ_Ther_plast_sp"] = objHospEmpanelRehab2BO.Occ_Ther_plast_sp;
                            dr1HospEmp["Occ_Ther_stain_steel"] = objHospEmpanelRehab2BO.Occ_Ther_stain_steel;
                            dr1HospEmp["Occ_Ther_led_lght"] = objHospEmpanelRehab2BO.Occ_Ther_led_lght;
                            dr1HospEmp["Occ_Ther_row_mach"] = objHospEmpanelRehab2BO.Occ_Ther_row_mach;
                            dr1HospEmp["Occ_Ther_shld_wheel"] = objHospEmpanelRehab2BO.Occ_Ther_shld_wheel;
                            dr1HospEmp["Occ_Ther_cer_pal"] = objHospEmpanelRehab2BO.Occ_Ther_cer_pal;
                            dr1HospEmp["Occ_Ther_multi_act"] = objHospEmpanelRehab2BO.Occ_Ther_multi_act;
                            dr1HospEmp["Occ_Ther_adl_brd_lock"] = objHospEmpanelRehab2BO.Occ_Ther_adl_brd_lock;
                            dr1HospEmp["Occ_Ther_grip_ex"] = objHospEmpanelRehab2BO.Occ_Ther_grip_ex;
                            dr1HospEmp["Occ_Ther_pronat"] = objHospEmpanelRehab2BO.Occ_Ther_pronat;
                            dr1HospEmp["Occ_Ther_ank_exce"] = objHospEmpanelRehab2BO.Occ_Ther_ank_exce;
                            dr1HospEmp["Occ_Ther_post_trn"] = objHospEmpanelRehab2BO.Occ_Ther_post_trn;
                            dr1HospEmp["Occ_Ther_wrt_roll"] = objHospEmpanelRehab2BO.Occ_Ther_wrt_roll;
                            dr1HospEmp["Occ_Ther_ther_6f"] = objHospEmpanelRehab2BO.Occ_Ther_ther_6f;
                            dr1HospEmp["Occ_Ther_small_roll"] = objHospEmpanelRehab2BO.Occ_Ther_small_roll;
                            dr1HospEmp["Occ_Ther_bal_brd"] = objHospEmpanelRehab2BO.Occ_Ther_bal_brd;
                            dr1HospEmp["Occ_Ther_tramp"] = objHospEmpanelRehab2BO.Occ_Ther_tramp;
                            dr1HospEmp["Occ_Ther_wood_ben"] = objHospEmpanelRehab2BO.Occ_Ther_wood_ben;
                            dr1HospEmp["Occ_Ther_spl_chair"] = objHospEmpanelRehab2BO.Occ_Ther_spl_chair;
                            dr1HospEmp["Occ_Ther_small_rat"] = objHospEmpanelRehab2BO.Occ_Ther_small_rat;
                            dr1HospEmp["Occ_Ther_puj_bell"] = objHospEmpanelRehab2BO.Occ_Ther_puj_bell;
                            dr1HospEmp["Occ_Ther_thera_put"] = objHospEmpanelRehab2BO.Occ_Ther_thera_put;
                            dr1HospEmp["Occ_Ther_ball_pool"] = objHospEmpanelRehab2BO.Occ_Ther_ball_pool;
                            dr1HospEmp["Occ_Ther_thick_hand"] = objHospEmpanelRehab2BO.Occ_Ther_thick_hand;
                            dr1HospEmp["Occ_Ther_plst_glss"] = objHospEmpanelRehab2BO.Occ_Ther_plst_glss;
                            dr1HospEmp["Occ_Ther_spot_cup"] = objHospEmpanelRehab2BO.Occ_Ther_spot_cup;
                            dr1HospEmp["Occ_Ther_bal_beam"] = objHospEmpanelRehab2BO.Occ_Ther_bal_beam;
                            dr1HospEmp["Occ_Ther_dex_ther"] = objHospEmpanelRehab2BO.Occ_Ther_dex_ther;
                            dr1HospEmp["Occ_Ther_sand_unt"] = objHospEmpanelRehab2BO.Occ_Ther_sand_unt;
                            dr1HospEmp["Occ_Ther_corner_chr"] = objHospEmpanelRehab2BO.Occ_Ther_corner_chr;
                            dr1HospEmp["Occ_Ther_adl_brd_button"] = objHospEmpanelRehab2BO.Occ_Ther_adl_brd_button;
                            dr1HospEmp["Occ_Ther_gym"] = objHospEmpanelRehab2BO.Occ_Ther_gym;
                            dr1HospEmp["Occ_Ther_pyrd"] = objHospEmpanelRehab2BO.Occ_Ther_pyrd;
                            dr1HospEmp["Occ_Ther_rpe_pull"] = objHospEmpanelRehab2BO.Occ_Ther_rpe_pull;
                            dr1HospEmp["Occ_Ther_med_ball"] = objHospEmpanelRehab2BO.Occ_Ther_med_ball;
                            dr1HospEmp["Occ_Ther_foot_rck"] = objHospEmpanelRehab2BO.Occ_Ther_foot_rck;

                            dr1HospEmp["phy_phy_mat"] = objHospEmpanelRehab2BO.phy_phy_mat;
                            dr1HospEmp["phy_wgt_jack"] = objHospEmpanelRehab2BO.phy_wgt_jack;
                            dr1HospEmp["phy_act_fun"] = objHospEmpanelRehab2BO.phy_act_fun;
                            dr1HospEmp["phy_squ_tble"] = objHospEmpanelRehab2BO.phy_squ_tble;
                            dr1HospEmp["phy_trpd_dex"] = objHospEmpanelRehab2BO.phy_trpd_dex;
                            dr1HospEmp["phy_prll_ball"] = objHospEmpanelRehab2BO.phy_prll_ball;
                            dr1HospEmp["phy_stand_frm"] = objHospEmpanelRehab2BO.phy_stand_frm;
                            dr1HospEmp["phy_para_wax"] = objHospEmpanelRehab2BO.phy_para_wax;
                            dr1HospEmp["phy_wegt_buff"] = objHospEmpanelRehab2BO.phy_wegt_buff;
                            dr1HospEmp["phy_ladd_over"] = objHospEmpanelRehab2BO.phy_ladd_over;
                            dr1HospEmp["phy_stat_cy"] = objHospEmpanelRehab2BO.phy_stat_cy;
                            dr1HospEmp["phy_mar_wheel"] = objHospEmpanelRehab2BO.phy_mar_wheel;
                            dr1HospEmp["phy_bas_exc"] = objHospEmpanelRehab2BO.phy_bas_exc;
                            dr1HospEmp["phy_wrt_hand"] = objHospEmpanelRehab2BO.phy_wrt_hand;
                            dr1HospEmp["phy_ank_exc"] = objHospEmpanelRehab2BO.phy_ank_exc;
                            dr1HospEmp["phy_quad_exc"] = objHospEmpanelRehab2BO.phy_quad_exc;
                            dr1HospEmp["phy_hot_cold"] = objHospEmpanelRehab2BO.phy_hot_cold;
                            dr1HospEmp["phy_chir_dev"] = objHospEmpanelRehab2BO.phy_chir_dev;
                            dr1HospEmp["phy_moto_int"] = objHospEmpanelRehab2BO.phy_moto_int;
                            dr1HospEmp["phy_int_lcd"] = objHospEmpanelRehab2BO.phy_int_lcd;
                            dr1HospEmp["phy_ult_lcd"] = objHospEmpanelRehab2BO.phy_ult_lcd;
                            dr1HospEmp["phy_weg_blnk_2kg"] = objHospEmpanelRehab2BO.phy_weg_blnk_2kg;
                            dr1HospEmp["phy_small_roll_13_3"] = objHospEmpanelRehab2BO.phy_small_roll_13_3;
                            dr1HospEmp["phy_vest_swg"] = objHospEmpanelRehab2BO.phy_vest_swg;
                            dr1HospEmp["phy_stand_table"] = objHospEmpanelRehab2BO.phy_stand_table;
                            dr1HospEmp["phy_walk"] = objHospEmpanelRehab2BO.phy_walk;
                            dr1HospEmp["phy_cere"] = objHospEmpanelRehab2BO.phy_cere;
                            dr1HospEmp["phy_floor_sit"] = objHospEmpanelRehab2BO.phy_floor_sit;
                            dr1HospEmp["phy_IR_UVR"] = objHospEmpanelRehab2BO.phy_IR_UVR;
                            dr1HospEmp["phy_mobi_stab"] = objHospEmpanelRehab2BO.phy_mobi_stab;
                            dr1HospEmp["phy_reci_pall"] = objHospEmpanelRehab2BO.phy_reci_pall;
                            dr1HospEmp["phy_cont_pass"] = objHospEmpanelRehab2BO.phy_cont_pass;
                            dr1HospEmp["phy_bas_equip"] = objHospEmpanelRehab2BO.phy_bas_equip;
                            dr1HospEmp["phy_shld_exce"] = objHospEmpanelRehab2BO.phy_shld_exce;
                            dr1HospEmp["phy_sup_exc"] = objHospEmpanelRehab2BO.phy_sup_exc;
                            dr1HospEmp["phy_electr_mus"] = objHospEmpanelRehab2BO.phy_electr_mus;
                            dr1HospEmp["phy_sand_bag"] = objHospEmpanelRehab2BO.phy_sand_bag;
                            dr1HospEmp["phy_stan_sit"] = objHospEmpanelRehab2BO.phy_stan_sit;
                            dr1HospEmp["phy_shrt_dial"] = objHospEmpanelRehab2BO.phy_shrt_dial;
                            dr1HospEmp["phy_moist_heat"] = objHospEmpanelRehab2BO.phy_moist_heat;
                            dr1HospEmp["phy_laser_ther"] = objHospEmpanelRehab2BO.phy_laser_ther;
                            dr1HospEmp["phy_contrat"] = objHospEmpanelRehab2BO.phy_contrat;

                            dr1HospEmp["Sph_Thry_sph_laug"] = objHospEmpanelRehab2BO.Sph_Thry_sph_laug;
                            dr1HospEmp["Sph_Thry_sph_thry_room"] = objHospEmpanelRehab2BO.Sph_Thry_sph_thry_room;
                            dr1HospEmp["Sph_Thry_room_shuld"] = objHospEmpanelRehab2BO.Sph_Thry_room_shuld;
                            dr1HospEmp["Sph_Thry_vaghmi"] = objHospEmpanelRehab2BO.Sph_Thry_vaghmi;
                            dr1HospEmp["Sph_Thry_spir"] = objHospEmpanelRehab2BO.Sph_Thry_spir;
                            dr1HospEmp["Sph_Thry_electro"] = objHospEmpanelRehab2BO.Sph_Thry_electro;
                            dr1HospEmp["Sph_Thry_dual_mir"] = objHospEmpanelRehab2BO.Sph_Thry_dual_mir;
                            dr1HospEmp["Sph_Thry_aud_mir"] = objHospEmpanelRehab2BO.Sph_Thry_aud_mir;
                            dr1HospEmp["Sph_Thry_toys_ess"] = objHospEmpanelRehab2BO.Sph_Thry_toys_ess;
                            dr1HospEmp["Sph_Thry_mirror"] = objHospEmpanelRehab2BO.Sph_Thry_mirror;
                            dr1HospEmp["Sph_Thry_flash_crd"] = objHospEmpanelRehab2BO.Sph_Thry_flash_crd;
                            dr1HospEmp["Sph_Thry_toy_mat"] = objHospEmpanelRehab2BO.Sph_Thry_toy_mat;
                            dr1HospEmp["Sph_Thry_fing_pup"] = objHospEmpanelRehab2BO.Sph_Thry_fing_pup;
                            dr1HospEmp["Sph_Thry_pret_ply_kit"] = objHospEmpanelRehab2BO.Sph_Thry_pret_ply_kit;
                            dr1HospEmp["Sph_Thry_prg_mont"] = objHospEmpanelRehab2BO.Sph_Thry_prg_mont;
                            dr1HospEmp["Sph_Thry_room_adq"] = objHospEmpanelRehab2BO.Sph_Thry_room_adq;
                            dr1HospEmp["Sph_Thry_sund_proof"] = objHospEmpanelRehab2BO.Sph_Thry_sund_proof;
                            dr1HospEmp["Sph_Thry_syst_anly"] = objHospEmpanelRehab2BO.Sph_Thry_syst_anly;
                            dr1HospEmp["Sph_Thry_nasmo"] = objHospEmpanelRehab2BO.Sph_Thry_nasmo;
                            dr1HospEmp["Sph_Thry_pit_pip"] = objHospEmpanelRehab2BO.Sph_Thry_pit_pip;
                            dr1HospEmp["Sph_Thry_lar_ther"] = objHospEmpanelRehab2BO.Sph_Thry_lar_ther;
                            dr1HospEmp["Sph_Thry_vide_rcrd"] = objHospEmpanelRehab2BO.Sph_Thry_vide_rcrd;
                            dr1HospEmp["Sph_Thry_ton_press"] = objHospEmpanelRehab2BO.Sph_Thry_ton_press;
                            dr1HospEmp["Sph_Thry_torche"] = objHospEmpanelRehab2BO.Sph_Thry_torche;
                            dr1HospEmp["Sph_Thry_pic_charts"] = objHospEmpanelRehab2BO.Sph_Thry_pic_charts;
                            dr1HospEmp["Sph_Thry_sound_make"] = objHospEmpanelRehab2BO.Sph_Thry_sound_make;
                            dr1HospEmp["Sph_Thry_draw_sund"] = objHospEmpanelRehab2BO.Sph_Thry_draw_sund;

                            dr1HospEmp["spl_edu_pin_mirr"] = objHospEmpanelRehab2BO.spl_edu_pin_mirr;
                            dr1HospEmp["spl_edu_led"] = objHospEmpanelRehab2BO.spl_edu_led;
                            dr1HospEmp["spl_edu_sund_act"] = objHospEmpanelRehab2BO.spl_edu_sund_act;
                            dr1HospEmp["spl_edu_opt_fib"] = objHospEmpanelRehab2BO.spl_edu_opt_fib;
                            dr1HospEmp["spl_edu_blue_led_150"] = objHospEmpanelRehab2BO.spl_edu_blue_led_150;
                            dr1HospEmp["spl_edu_rotat_drum"] = objHospEmpanelRehab2BO.spl_edu_rotat_drum;
                            dr1HospEmp["spl_edu_chime_frame"] = objHospEmpanelRehab2BO.spl_edu_chime_frame;
                            dr1HospEmp["spl_edu_bol_swg"] = objHospEmpanelRehab2BO.spl_edu_bol_swg;
                            dr1HospEmp["spl_edu_tyre_swing"] = objHospEmpanelRehab2BO.spl_edu_tyre_swing;
                            dr1HospEmp["spl_edu_rhy_rock"] = objHospEmpanelRehab2BO.spl_edu_rhy_rock;
                            dr1HospEmp["spl_edu_ball_pool"] = objHospEmpanelRehab2BO.spl_edu_ball_pool;
                            dr1HospEmp["spl_edu_bean_bag"] = objHospEmpanelRehab2BO.spl_edu_bean_bag;
                            dr1HospEmp["spl_edu_sim_puzzle"] = objHospEmpanelRehab2BO.spl_edu_sim_puzzle;
                            dr1HospEmp["spl_edu_chrt_fizzle"] = objHospEmpanelRehab2BO.spl_edu_chrt_fizzle;
                            dr1HospEmp["spl_edu_ear_memory"] = objHospEmpanelRehab2BO.spl_edu_ear_memory;
                            dr1HospEmp["spl_edu_fire_ball"] = objHospEmpanelRehab2BO.spl_edu_fire_ball;
                            dr1HospEmp["spl_edu_led_bubb"] = objHospEmpanelRehab2BO.spl_edu_led_bubb;
                            dr1HospEmp["spl_edu_blue_led"] = objHospEmpanelRehab2BO.spl_edu_blue_led;
                            dr1HospEmp["spl_edu_bubble_tub"] = objHospEmpanelRehab2BO.spl_edu_bubble_tub;
                            dr1HospEmp["spl_edu_led_bubble"] = objHospEmpanelRehab2BO.spl_edu_led_bubble;
                            dr1HospEmp["spl_edu_mirror_chime"] = objHospEmpanelRehab2BO.spl_edu_mirror_chime;
                            dr1HospEmp["spl_edu_plat_swing"] = objHospEmpanelRehab2BO.spl_edu_plat_swing;
                            dr1HospEmp["spl_edu_rope_lad"] = objHospEmpanelRehab2BO.spl_edu_rope_lad;
                            dr1HospEmp["spl_edu_bal_brds"] = objHospEmpanelRehab2BO.spl_edu_bal_brds;
                            dr1HospEmp["spl_edu_tune"] = objHospEmpanelRehab2BO.spl_edu_tune;
                            dr1HospEmp["spl_edu_real_size"] = objHospEmpanelRehab2BO.spl_edu_real_size;
                            dr1HospEmp["spl_edu_build_blck"] = objHospEmpanelRehab2BO.spl_edu_build_blck;
                            dr1HospEmp["spl_edu_good_habit"] = objHospEmpanelRehab2BO.spl_edu_good_habit;
                            dr1HospEmp["spl_edu_stry_tell"] = objHospEmpanelRehab2BO.spl_edu_stry_tell;
                            dt1HospEmp.Rows.Add(dt1HospEmp);

                            #endregion

                            DataTable dt1 = new DataTable();
                            //objHospitalEmpanelmentBAL.InsertRehabdetails1(dt1HospEmp, refno, hid);
                            objRehabilitationDetails.InsertRehabdetails1(objHospEmpanelRehab2BO);

                            #region sensor & neru & intel
                            DataTable dt2HospEmp = new DataTable();
                            dt2HospEmp.Columns.Add("Sen_Intg_sensory_intr");
                            dt2HospEmp.Columns.Add("Sen_Intg_wall_mount");
                            dt2HospEmp.Columns.Add("Sen_Intg_smell_integr");
                            dt2HospEmp.Columns.Add("Sen_Intg_interactive_touch");
                            dt2HospEmp.Columns.Add("Sen_Intg_brush_touch");
                            dt2HospEmp.Columns.Add("Sen_Intg_color_beat");
                            dt2HospEmp.Columns.Add("Sen_Intg_dance_light");
                            dt2HospEmp.Columns.Add("Sen_Intg_vibra_bdy");
                            dt2HospEmp.Columns.Add("Sen_Intg_inter_lock");
                            dt2HospEmp.Columns.Add("Sen_Intg_floorsim");
                            dt2HospEmp.Columns.Add("Sen_Intg_material_sound");
                            dt2HospEmp.Columns.Add("Sen_Intg_visual_sen");
                            dt2HospEmp.Columns.Add("Sen_Intg_sen_motor");
                            dt2HospEmp.Columns.Add("Sen_Intg_scooter_brd");
                            dt2HospEmp.Columns.Add("Sen_Intg_adp_stool");
                            dt2HospEmp.Columns.Add("Sen_Intg_radium");
                            dt2HospEmp.Columns.Add("Sen_Intg_visual_toys");

                            dt2HospEmp.Columns.Add("neuro_log_treat_equip");
                            dt2HospEmp.Columns.Add("neuro_log_bol");
                            dt2HospEmp.Columns.Add("neuro_log_para_craw");
                            dt2HospEmp.Columns.Add("neuro_log_par_small");
                            dt2HospEmp.Columns.Add("neuro_log_elbow");
                            dt2HospEmp.Columns.Add("neuro_log_adl_train_dum");
                            dt2HospEmp.Columns.Add("neuro_log_adl_mtech");
                            dt2HospEmp.Columns.Add("neuro_log_door");
                            dt2HospEmp.Columns.Add("neuro_log_dum_dress");
                            dt2HospEmp.Columns.Add("neuro_log_toy");
                            dt2HospEmp.Columns.Add("neuro_log_swivel");
                            dt2HospEmp.Columns.Add("neuro_log_reach");
                            dt2HospEmp.Columns.Add("neuro_log_adaptive");
                            dt2HospEmp.Columns.Add("neuro_log_pop");
                            dt2HospEmp.Columns.Add("neuro_log_little");
                            dt2HospEmp.Columns.Add("neuro_log_soft_ball");
                            dt2HospEmp.Columns.Add("neuro_log_co_eletric");
                            dt2HospEmp.Columns.Add("neuro_log_little_big");
                            dt2HospEmp.Columns.Add("neuro_log_check_brd");
                            dt2HospEmp.Columns.Add("neuro_log_sand_water");
                            dt2HospEmp.Columns.Add("neuro_log_therband");
                            dt2HospEmp.Columns.Add("neuro_log_dura_foam");
                            dt2HospEmp.Columns.Add("neuro_log_edu_water");
                            dt2HospEmp.Columns.Add("neuro_log_edu_pic");
                            dt2HospEmp.Columns.Add("neuro_log_stamp_veg");
                            dt2HospEmp.Columns.Add("neuro_log_stamp_wild");
                            dt2HospEmp.Columns.Add("neuro_log_stamp_transport");
                            dt2HospEmp.Columns.Add("neuro_log_edu_wooden");
                            dt2HospEmp.Columns.Add("neuro_log_grown_plant");
                            dt2HospEmp.Columns.Add("neuro_log_foot");
                            dt2HospEmp.Columns.Add("neuro_log_lack");
                            dt2HospEmp.Columns.Add("neuro_log_footstep");
                            dt2HospEmp.Columns.Add("neuro_log_season");

                            dt2HospEmp.Columns.Add("neuro_log_pro_wedg");
                            dt2HospEmp.Columns.Add("neuro_log_stan_frame");
                            dt2HospEmp.Columns.Add("neuro_log_recip");
                            dt2HospEmp.Columns.Add("neuro_log_elbow_crut");
                            dt2HospEmp.Columns.Add("neuro_log_bean_bag");
                            dt2HospEmp.Columns.Add("neuro_log_adl_train_door");
                            dt2HospEmp.Columns.Add("neuro_log_dress_frame");
                            dt2HospEmp.Columns.Add("neuro_log_cloth_clip");
                            dt2HospEmp.Columns.Add("neuro_log_gar_diff");
                            dt2HospEmp.Columns.Add("neuro_log_rock_bottom");
                            dt2HospEmp.Columns.Add("neuro_log_pen_hold");
                            dt2HospEmp.Columns.Add("neuro_log_plate");
                            dt2HospEmp.Columns.Add("neuro_log_peg");
                            dt2HospEmp.Columns.Add("neuro_log_clay");
                            dt2HospEmp.Columns.Add("neuro_log_coin");
                            dt2HospEmp.Columns.Add("neuro_log_hand_exce");
                            dt2HospEmp.Columns.Add("neuro_log_mag_peg");
                            dt2HospEmp.Columns.Add("neuro_log_cont_pass");
                            dt2HospEmp.Columns.Add("neuro_log_fin_ext");
                            dt2HospEmp.Columns.Add("neuro_log_ball");
                            dt2HospEmp.Columns.Add("neuro_log_brd_50");
                            dt2HospEmp.Columns.Add("neuro_log_spl_6col");
                            dt2HospEmp.Columns.Add("neuro_log_flash");
                            dt2HospEmp.Columns.Add("neuro_log_clk_frame");
                            dt2HospEmp.Columns.Add("neuro_log_stamp_frt");
                            dt2HospEmp.Columns.Add("neuro_log_stamp_dom");
                            dt2HospEmp.Columns.Add("neuro_log_wood_num");
                            dt2HospEmp.Columns.Add("neuro_log_day_brid");
                            dt2HospEmp.Columns.Add("neuro_log_hadprnt");
                            dt2HospEmp.Columns.Add("neuro_log_odd");
                            dt2HospEmp.Columns.Add("neuro_log_daily_kit");
                            dt2HospEmp.Columns.Add("neuro_log_fest_stry");

                            dt2HospEmp.Columns.Add("IntllDis_wood_59_20");
                            dt2HospEmp.Columns.Add("IntllDis_spl_des_6");
                            dt2HospEmp.Columns.Add("IntllDis_1flash");
                            dt2HospEmp.Columns.Add("IntllDis_clk_face");
                            dt2HospEmp.Columns.Add("IntllDis_stamp_frt");
                            dt2HospEmp.Columns.Add("IntllDis_stamp_dom");
                            dt2HospEmp.Columns.Add("IntllDis_wood_num");
                            dt2HospEmp.Columns.Add("IntllDis_daybride");
                            dt2HospEmp.Columns.Add("IntllDis_hndprnt");
                            dt2HospEmp.Columns.Add("IntllDis_odd_even");
                            dt2HospEmp.Columns.Add("IntllDis_foot_20_shape");
                            dt2HospEmp.Columns.Add("IntllDis_wear");
                            dt2HospEmp.Columns.Add("IntllDis_25word");
                            dt2HospEmp.Columns.Add("IntllDis_daily");
                            dt2HospEmp.Columns.Add("IntllDis_filp_chrt");
                            dt2HospEmp.Columns.Add("IntllDis_manul");
                            dt2HospEmp.Columns.Add("IntllDis_grade");
                            dt2HospEmp.Columns.Add("IntllDis_tech_learn");
                            dt2HospEmp.Columns.Add("IntllDis_grade_level");
                            dt2HospEmp.Columns.Add("IntllDis_fun_asse");
                            dt2HospEmp.Columns.Add("IntllDis_develp_screen");
                            dt2HospEmp.Columns.Add("IntllDis_ind_scale");

                            dt2HospEmp.Columns.Add("IntllDis_edu_water");
                            dt2HospEmp.Columns.Add("IntllDis_edu_pic");
                            dt2HospEmp.Columns.Add("IntllDis_stamp_veg");
                            dt2HospEmp.Columns.Add("IntllDis_stamp_wild");
                            dt2HospEmp.Columns.Add("IntllDis_stamp_trans");
                            dt2HospEmp.Columns.Add("IntllDis_edu_wood");
                            dt2HospEmp.Columns.Add("IntllDis_grw_plant");
                            dt2HospEmp.Columns.Add("IntllDis_foot_11_20");
                            dt2HospEmp.Columns.Add("IntllDis_lack_3");
                            dt2HospEmp.Columns.Add("IntllDis_fest_sqz");
                            dt2HospEmp.Columns.Add("IntllDis_25_pic");
                            dt2HospEmp.Columns.Add("IntllDis_25_word");
                            dt2HospEmp.Columns.Add("IntllDis_mod_chair");
                            dt2HospEmp.Columns.Add("IntllDis_wordbook");
                            dt2HospEmp.Columns.Add("IntllDis_stick");
                            dt2HospEmp.Columns.Add("IntllDis_geo_shape");
                            dt2HospEmp.Columns.Add("IntllDis_cai");
                            dt2HospEmp.Columns.Add("IntllDis_GLAD");
                            dt2HospEmp.Columns.Add("IntllDis_MISIC");
                            dt2HospEmp.Columns.Add("IntllDis_VSMS");
                            dt2HospEmp.Columns.Add("IntllDis_CARS");

                            DataRow dr2HospEmp = dt2HospEmp.NewRow();
                            dr2HospEmp["Sen_Intg_sensory_intr"] = objHospEmpanelRehab1BO.Sen_Intg_sensory_intr;
                            dr2HospEmp["Sen_Intg_wall_mount"] = objHospEmpanelRehab1BO.Sen_Intg_wall_mount;
                            dr2HospEmp["Sen_Intg_smell_integr"] = objHospEmpanelRehab1BO.Sen_Intg_smell_integr;
                            dr2HospEmp["Sen_Intg_interactive_touch"] = objHospEmpanelRehab1BO.Sen_Intg_interactive_touch;
                            dr2HospEmp["Sen_Intg_brush_touch"] = objHospEmpanelRehab1BO.Sen_Intg_brush_touch;
                            dr2HospEmp["Sen_Intg_color_beat"] = objHospEmpanelRehab1BO.Sen_Intg_color_beat;
                            dr2HospEmp["Sen_Intg_dance_light"] = objHospEmpanelRehab1BO.Sen_Intg_dance_light;
                            dr2HospEmp["Sen_Intg_vibra_bdy"] = objHospEmpanelRehab1BO.Sen_Intg_vibra_bdy;
                            dr2HospEmp["Sen_Intg_inter_lock"] = objHospEmpanelRehab1BO.Sen_Intg_inter_lock;
                            dr2HospEmp["Sen_Intg_floorsim"] = objHospEmpanelRehab1BO.Sen_Intg_floorsim;
                            dr2HospEmp["Sen_Intg_material_sound"] = objHospEmpanelRehab1BO.Sen_Intg_material_sound;
                            dr2HospEmp["Sen_Intg_visual_sen"] = objHospEmpanelRehab1BO.Sen_Intg_visual_sen;
                            dr2HospEmp["Sen_Intg_sen_motor"] = objHospEmpanelRehab1BO.Sen_Intg_sen_motor;
                            dr2HospEmp["Sen_Intg_scooter_brd"] = objHospEmpanelRehab1BO.Sen_Intg_scooter_brd;
                            dr2HospEmp["Sen_Intg_adp_stool"] = objHospEmpanelRehab1BO.Sen_Intg_adp_stool;
                            dr2HospEmp["Sen_Intg_radium"] = objHospEmpanelRehab1BO.Sen_Intg_radium;
                            dr2HospEmp["Sen_Intg_visual_toys"] = objHospEmpanelRehab1BO.Sen_Intg_visual_toys;

                            dr2HospEmp["neuro_log_treat_equip"] = objHospEmpanelRehab1BO.neuro_log_treat_equip;
                            dr2HospEmp["neuro_log_bol"] = objHospEmpanelRehab1BO.neuro_log_bol;
                            dr2HospEmp["neuro_log_para_craw"] = objHospEmpanelRehab1BO.neuro_log_para_craw;
                            dr2HospEmp["neuro_log_par_small"] = objHospEmpanelRehab1BO.neuro_log_par_small;
                            dr2HospEmp["neuro_log_elbow"] = objHospEmpanelRehab1BO.neuro_log_elbow;
                            dr2HospEmp["neuro_log_adl_train_dum"] = objHospEmpanelRehab1BO.neuro_log_adl_train_dum;
                            dr2HospEmp["neuro_log_adl_mtech"] = objHospEmpanelRehab1BO.neuro_log_adl_mtech;
                            dr2HospEmp["neuro_log_door"] = objHospEmpanelRehab1BO.neuro_log_door;
                            dr2HospEmp["neuro_log_dum_dress"] = objHospEmpanelRehab1BO.neuro_log_dum_dress;
                            dr2HospEmp["neuro_log_toy"] = objHospEmpanelRehab1BO.neuro_log_toy;
                            dr2HospEmp["neuro_log_swivel"] = objHospEmpanelRehab1BO.neuro_log_swivel;
                            dr2HospEmp["neuro_log_reach"] = objHospEmpanelRehab1BO.neuro_log_reach;
                            dr2HospEmp["neuro_log_adaptive"] = objHospEmpanelRehab1BO.neuro_log_adaptive;
                            dr2HospEmp["neuro_log_pop"] = objHospEmpanelRehab1BO.neuro_log_pop;
                            dr2HospEmp["neuro_log_little"] = objHospEmpanelRehab1BO.neuro_log_little;
                            dr2HospEmp["neuro_log_soft_ball"] = objHospEmpanelRehab1BO.neuro_log_soft_ball;
                            dr2HospEmp["neuro_log_co_eletric"] = objHospEmpanelRehab1BO.neuro_log_co_eletric;
                            dr2HospEmp["neuro_log_little_big"] = objHospEmpanelRehab1BO.neuro_log_little_big;
                            dr2HospEmp["neuro_log_check_brd"] = objHospEmpanelRehab1BO.neuro_log_check_brd;
                            dr2HospEmp["neuro_log_sand_water"] = objHospEmpanelRehab1BO.neuro_log_sand_water;
                            dr2HospEmp["neuro_log_therband"] = objHospEmpanelRehab1BO.neuro_log_therband;
                            dr2HospEmp["neuro_log_dura_foam"] = objHospEmpanelRehab1BO.neuro_log_dura_foam;
                            dr2HospEmp["neuro_log_edu_water"] = objHospEmpanelRehab1BO.neuro_log_edu_water;
                            dr2HospEmp["neuro_log_edu_pic"] = objHospEmpanelRehab1BO.neuro_log_edu_pic;
                            dr2HospEmp["neuro_log_stamp_veg"] = objHospEmpanelRehab1BO.neuro_log_stamp_veg;
                            dr2HospEmp["neuro_log_stamp_wild"] = objHospEmpanelRehab1BO.neuro_log_stamp_wild;
                            dr2HospEmp["neuro_log_stamp_transport"] = objHospEmpanelRehab1BO.neuro_log_stamp_transport;
                            dr2HospEmp["neuro_log_edu_wooden"] = objHospEmpanelRehab1BO.neuro_log_edu_wooden;
                            dr2HospEmp["neuro_log_grown_plant"] = objHospEmpanelRehab1BO.neuro_log_grown_plant;
                            dr2HospEmp["neuro_log_foot"] = objHospEmpanelRehab1BO.neuro_log_foot;
                            dr2HospEmp["neuro_log_lack"] = objHospEmpanelRehab1BO.neuro_log_lack;
                            dr2HospEmp["neuro_log_footstep"] = objHospEmpanelRehab1BO.neuro_log_footstep;
                            dr2HospEmp["neuro_log_season"] = objHospEmpanelRehab1BO.neuro_log_season;

                            dr2HospEmp["neuro_log_pro_wedg"] = objHospEmpanelRehab1BO.neuro_log_pro_wedg;
                            dr2HospEmp["neuro_log_stan_frame"] = objHospEmpanelRehab1BO.neuro_log_stan_frame;
                            dr2HospEmp["neuro_log_recip"] = objHospEmpanelRehab1BO.neuro_log_recip;
                            dr2HospEmp["neuro_log_elbow_crut"] = objHospEmpanelRehab1BO.neuro_log_elbow_crut;
                            dr2HospEmp["neuro_log_bean_bag"] = objHospEmpanelRehab1BO.neuro_log_bean_bag;
                            dr2HospEmp["neuro_log_adl_train_door"] = objHospEmpanelRehab1BO.neuro_log_adl_train_door;
                            dr2HospEmp["neuro_log_dress_frame"] = objHospEmpanelRehab1BO.neuro_log_dress_frame;
                            dr2HospEmp["neuro_log_cloth_clip"] = objHospEmpanelRehab1BO.neuro_log_cloth_clip;
                            dr2HospEmp["neuro_log_gar_diff"] = objHospEmpanelRehab1BO.neuro_log_gar_diff;
                            dr2HospEmp["neuro_log_rock_bottom"] = objHospEmpanelRehab1BO.neuro_log_rock_bottom;
                            dr2HospEmp["neuro_log_pen_hold"] = objHospEmpanelRehab1BO.neuro_log_pen_hold;
                            dr2HospEmp["neuro_log_plate"] = objHospEmpanelRehab1BO.neuro_log_plate;
                            dr2HospEmp["neuro_log_peg"] = objHospEmpanelRehab1BO.neuro_log_peg;
                            dr2HospEmp["neuro_log_clay"] = objHospEmpanelRehab1BO.neuro_log_clay;
                            dr2HospEmp["neuro_log_coin"] = objHospEmpanelRehab1BO.neuro_log_coin;
                            dr2HospEmp["neuro_log_hand_exce"] = objHospEmpanelRehab1BO.neuro_log_hand_exce;
                            dr2HospEmp["neuro_log_mag_peg"] = objHospEmpanelRehab1BO.neuro_log_mag_peg;
                            dr2HospEmp["neuro_log_cont_pass"] = objHospEmpanelRehab1BO.neuro_log_cont_pass;
                            dr2HospEmp["neuro_log_fin_ext"] = objHospEmpanelRehab1BO.neuro_log_fin_ext;
                            dr2HospEmp["neuro_log_ball"] = objHospEmpanelRehab1BO.neuro_log_ball;
                            dr2HospEmp["neuro_log_brd_50"] = objHospEmpanelRehab1BO.neuro_log_brd_50;
                            dr2HospEmp["neuro_log_spl_6col"] = objHospEmpanelRehab1BO.neuro_log_spl_6col;
                            dr2HospEmp["neuro_log_flash"] = objHospEmpanelRehab1BO.neuro_log_flash;
                            dr2HospEmp["neuro_log_clk_frame"] = objHospEmpanelRehab1BO.neuro_log_clk_frame;
                            dr2HospEmp["neuro_log_stamp_frt"] = objHospEmpanelRehab1BO.neuro_log_stamp_frt;
                            dr2HospEmp["neuro_log_stamp_dom"] = objHospEmpanelRehab1BO.neuro_log_stamp_dom;
                            dr2HospEmp["neuro_log_wood_num"] = objHospEmpanelRehab1BO.neuro_log_wood_num;
                            dr2HospEmp["neuro_log_day_brid"] = objHospEmpanelRehab1BO.neuro_log_day_brid;
                            dr2HospEmp["neuro_log_hadprnt"] = objHospEmpanelRehab1BO.neuro_log_hadprnt;
                            dr2HospEmp["neuro_log_odd"] = objHospEmpanelRehab1BO.neuro_log_odd;
                            dr2HospEmp["neuro_log_daily_kit"] = objHospEmpanelRehab1BO.neuro_log_daily_kit;
                            dr2HospEmp["neuro_log_fest_stry"] = objHospEmpanelRehab1BO.neuro_log_fest_stry;

                            dr2HospEmp["IntllDis_wood_59_20"] = objHospEmpanelRehab1BO.IntllDis_wood_59_20;
                            dr2HospEmp["IntllDis_spl_des_6"] = objHospEmpanelRehab1BO.IntllDis_spl_des_6;
                            dr2HospEmp["IntllDis_1flash"] = objHospEmpanelRehab1BO.IntllDis_1flash;
                            dr2HospEmp["IntllDis_clk_face"] = objHospEmpanelRehab1BO.IntllDis_clk_face;
                            dr2HospEmp["IntllDis_stamp_frt"] = objHospEmpanelRehab1BO.IntllDis_stamp_frt;
                            dr2HospEmp["IntllDis_stamp_dom"] = objHospEmpanelRehab1BO.IntllDis_stamp_dom;
                            dr2HospEmp["IntllDis_wood_num"] = objHospEmpanelRehab1BO.IntllDis_wood_num;
                            dr2HospEmp["IntllDis_daybride"] = objHospEmpanelRehab1BO.IntllDis_daybride;
                            dr2HospEmp["IntllDis_hndprnt"] = objHospEmpanelRehab1BO.IntllDis_hndprnt;
                            dr2HospEmp["IntllDis_odd_even"] = objHospEmpanelRehab1BO.IntllDis_odd_even;
                            dr2HospEmp["IntllDis_foot_20_shape"] = objHospEmpanelRehab1BO.IntllDis_foot_20_shape;
                            dr2HospEmp["IntllDis_wear"] = objHospEmpanelRehab1BO.IntllDis_wear;
                            dr2HospEmp["IntllDis_25word"] = objHospEmpanelRehab1BO.IntllDis_25word;
                            dr2HospEmp["IntllDis_daily"] = objHospEmpanelRehab1BO.IntllDis_daily;
                            dr2HospEmp["IntllDis_filp_chrt"] = objHospEmpanelRehab1BO.IntllDis_filp_chrt;
                            dr2HospEmp["IntllDis_manul"] = objHospEmpanelRehab1BO.IntllDis_manul;
                            dr2HospEmp["IntllDis_grade"] = objHospEmpanelRehab1BO.IntllDis_grade;
                            dr2HospEmp["IntllDis_tech_learn"] = objHospEmpanelRehab1BO.IntllDis_tech_learn;
                            dr2HospEmp["IntllDis_grade_level"] = objHospEmpanelRehab1BO.IntllDis_grade_level;
                            dr2HospEmp["IntllDis_fun_asse"] = objHospEmpanelRehab1BO.IntllDis_fun_asse;
                            dr2HospEmp["IntllDis_develp_screen"] = objHospEmpanelRehab1BO.IntllDis_develp_screen;
                            dr2HospEmp["IntllDis_ind_scale"] = objHospEmpanelRehab1BO.IntllDis_ind_scale;

                            dr2HospEmp["IntllDis_edu_water"] = objHospEmpanelRehab1BO.IntllDis_edu_water;
                            dr2HospEmp["IntllDis_edu_pic"] = objHospEmpanelRehab1BO.IntllDis_edu_pic;
                            dr2HospEmp["IntllDis_stamp_veg"] = objHospEmpanelRehab1BO.IntllDis_stamp_veg;
                            dr2HospEmp["IntllDis_stamp_wild"] = objHospEmpanelRehab1BO.IntllDis_stamp_wild;
                            dr2HospEmp["IntllDis_stamp_trans"] = objHospEmpanelRehab1BO.IntllDis_stamp_trans;
                            dr2HospEmp["IntllDis_edu_wood"] = objHospEmpanelRehab1BO.IntllDis_edu_wood;
                            dr2HospEmp["IntllDis_grw_plant"] = objHospEmpanelRehab1BO.IntllDis_grw_plant;
                            dr2HospEmp["IntllDis_foot_11_20"] = objHospEmpanelRehab1BO.IntllDis_foot_11_20;
                            dr2HospEmp["IntllDis_lack_3"] = objHospEmpanelRehab1BO.IntllDis_lack_3;
                            dr2HospEmp["IntllDis_fest_sqz"] = objHospEmpanelRehab1BO.IntllDis_fest_sqz;
                            dr2HospEmp["IntllDis_25_pic"] = objHospEmpanelRehab1BO.IntllDis_25_pic;
                            dr2HospEmp["IntllDis_25_word"] = objHospEmpanelRehab1BO.IntllDis_25_word;
                            dr2HospEmp["IntllDis_mod_chair"] = objHospEmpanelRehab1BO.IntllDis_mod_chair;
                            dr2HospEmp["IntllDis_wordbook"] = objHospEmpanelRehab1BO.IntllDis_wordbook;
                            dr2HospEmp["IntllDis_stick"] = objHospEmpanelRehab1BO.IntllDis_stick;
                            dr2HospEmp["IntllDis_geo_shape"] = objHospEmpanelRehab1BO.IntllDis_geo_shape;
                            dr2HospEmp["IntllDis_cai"] = objHospEmpanelRehab1BO.IntllDis_cai;
                            dr2HospEmp["IntllDis_GLAD"] = objHospEmpanelRehab1BO.IntllDis_GLAD;
                            dr2HospEmp["IntllDis_MISIC"] = objHospEmpanelRehab1BO.IntllDis_MISIC;
                            dr2HospEmp["IntllDis_VSMS"] = objHospEmpanelRehab1BO.IntllDis_VSMS;
                            dr2HospEmp["IntllDis_CARS"] = objHospEmpanelRehab1BO.IntllDis_CARS;
                            dt2HospEmp.Rows.Add(dr2HospEmp);

                            #endregion

                            DataTable dt2 = new DataTable();
                            //objHospitalEmpanelmentBAL.InsertRehabdetails2(dt2HospEmp, refno, hid);
                            objRehabilitationDetails.InsertRehabdetails2(objHospEmpanelRehab1BO);

                            #region Table play & CMCHIS
                            DataTable dt3HospEmp = new DataTable();
                            dt3HospEmp.Columns.Add("ply_area_out");
                            dt3HospEmp.Columns.Add("ply_area_slid");
                            dt3HospEmp.Columns.Add("ply_area_tunn");
                            dt3HospEmp.Columns.Add("ply_area_othr_toy");
                            dt3HospEmp.Columns.Add("ply_area_wall_mount");
                            dt3HospEmp.Columns.Add("ply_area_wall_test");
                            dt3HospEmp.Columns.Add("ply_area_diff_sund");
                            dt3HospEmp.Columns.Add("ply_area_crawl");
                            dt3HospEmp.Columns.Add("ply_area_floor");
                            dt3HospEmp.Columns.Add("ply_area_magic");
                            dt3HospEmp.Columns.Add("ply_area_skit");
                            dt3HospEmp.Columns.Add("ply_area_swig");
                            dt3HospEmp.Columns.Add("ply_area_see");
                            dt3HospEmp.Columns.Add("ply_area_tric");
                            dt3HospEmp.Columns.Add("ply_area_ply_indoor");
                            dt3HospEmp.Columns.Add("ply_area_wall_color");
                            dt3HospEmp.Columns.Add("ply_area_abacus");
                            dt3HospEmp.Columns.Add("ply_area_ball_pool");
                            dt3HospEmp.Columns.Add("ply_area_stand_frame");
                            dt3HospEmp.Columns.Add("ply_area_kid_tricy");
                            dt3HospEmp.Columns.Add("ply_area_inter_lock");
                            dt3HospEmp.Columns.Add("ply_area_facemask");

                            dt3HospEmp.Columns.Add("cmchis_empan_desk");
                            dt3HospEmp.Columns.Add("cmchis_empan_scan");
                            dt3HospEmp.Columns.Add("cmchis_empan_station");
                            dt3HospEmp.Columns.Add("cmchis_empan_poll_cer");
                            dt3HospEmp.Columns.Add("cmchis_empan_othr_stat");
                            dt3HospEmp.Columns.Add("cmchis_empan_comp_int");
                            dt3HospEmp.Columns.Add("cmchis_empan_bio_device");
                            dt3HospEmp.Columns.Add("cmchis_empan_bulid_plan");
                            dt3HospEmp.Columns.Add("cmchis_empan_lift");

                            DataRow dr3HospEmp = dt3HospEmp.NewRow();
                            dr3HospEmp["ply_area_out"] = objHospEmpanelRehab3BO.ply_area_out;
                            dr3HospEmp["ply_area_slid"] = objHospEmpanelRehab3BO.ply_area_slid;
                            dr3HospEmp["ply_area_tunn"] = objHospEmpanelRehab3BO.ply_area_tunn;
                            dr3HospEmp["ply_area_othr_toy"] = objHospEmpanelRehab3BO.ply_area_othr_toy;
                            dr3HospEmp["ply_area_wall_mount"] = objHospEmpanelRehab3BO.ply_area_wall_mount;
                            dr3HospEmp["ply_area_wall_test"] = objHospEmpanelRehab3BO.ply_area_wall_test;
                            dr3HospEmp["ply_area_diff_sund"] = objHospEmpanelRehab3BO.ply_area_diff_sund;
                            dr3HospEmp["ply_area_crawl"] = objHospEmpanelRehab3BO.ply_area_crawl;
                            dr3HospEmp["ply_area_floor"] = objHospEmpanelRehab3BO.ply_area_floor;
                            dr3HospEmp["ply_area_magic"] = objHospEmpanelRehab3BO.ply_area_magic;
                            dr3HospEmp["ply_area_skit"] = objHospEmpanelRehab3BO.ply_area_skit;
                            dr3HospEmp["ply_area_swig"] = objHospEmpanelRehab3BO.ply_area_swig;
                            dr3HospEmp["ply_area_see"] = objHospEmpanelRehab3BO.ply_area_see;
                            dr3HospEmp["ply_area_tric"] = objHospEmpanelRehab3BO.ply_area_tric;
                            dr3HospEmp["ply_area_ply_indoor"] = objHospEmpanelRehab3BO.ply_area_ply_indoor;
                            dr3HospEmp["ply_area_wall_color"] = objHospEmpanelRehab3BO.ply_area_wall_color;
                            dr3HospEmp["ply_area_abacus"] = objHospEmpanelRehab3BO.ply_area_abacus;
                            dr3HospEmp["ply_area_ball_pool"] = objHospEmpanelRehab3BO.ply_area_ball_pool;
                            dr3HospEmp["ply_area_stand_frame"] = objHospEmpanelRehab3BO.ply_area_stand_frame;
                            dr3HospEmp["ply_area_kid_tricy"] = objHospEmpanelRehab3BO.ply_area_kid_tricy;
                            dr3HospEmp["ply_area_inter_lock"] = objHospEmpanelRehab3BO.ply_area_inter_lock;
                            dr3HospEmp["ply_area_facemask"] = objHospEmpanelRehab3BO.ply_area_facemask;

                            dr3HospEmp["cmchis_empan_desk"] = objHospEmpanelRehab3BO.cmchis_empan_desk;
                            dr3HospEmp["cmchis_empan_scan"] = objHospEmpanelRehab3BO.cmchis_empan_scan;
                            dr3HospEmp["cmchis_empan_station"] = objHospEmpanelRehab3BO.cmchis_empan_station;
                            dr3HospEmp["cmchis_empan_poll_cer"] = objHospEmpanelRehab3BO.cmchis_empan_poll_cer;
                            dr3HospEmp["cmchis_empan_othr_stat"] = objHospEmpanelRehab3BO.cmchis_empan_othr_stat;
                            dr3HospEmp["cmchis_empan_comp_int"] = objHospEmpanelRehab3BO.cmchis_empan_comp_int;
                            dr3HospEmp["cmchis_empan_bio_device"] = objHospEmpanelRehab3BO.cmchis_empan_bio_device;
                            dr3HospEmp["cmchis_empan_bulid_plan"] = objHospEmpanelRehab3BO.cmchis_empan_bulid_plan;
                            dr3HospEmp["cmchis_empan_lift"] = objHospEmpanelRehab3BO.cmchis_empan_lift;
                            dt3HospEmp.Rows.Add(dr3HospEmp);


                            #endregion

                            DataTable dt3 = new DataTable();
                            //objHospitalEmpanelmentBAL.InsertRehabdetails3(dt3HospEmp, refno, hid);
                            objRehabilitationDetails.InsertRehabdetails3(objHospEmpanelRehab3BO);

                            //Response.Redirect(QueryStringModule.Encrypt("Stage4.aspx?refno=" + ViewState["REFNO"].ToString()));
                            ClearDetails();
                            // ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=5") + "'; </script>");

                            string url = "Stage1.aspx?refno=" + refno + "&HID=" + hid;
                            string encryptedUrl = QueryStringModule.Encrypt(url);
                            encryptedUrl = encryptedUrl + "&page=5";
                            ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");

                        }
                    }
                }
            }
            else
            {
                //Response.Redirect(QueryStringModule.Encrypt("Stage4.aspx?refno=" + ViewState["REFNO"].ToString()));
                ClearDetails();
                //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=5") + "'; </script>");

                string url = "Stage1.aspx?refno=" + refno + "&HID=" + hid;
                string encryptedUrl = QueryStringModule.Encrypt(url);
                encryptedUrl = encryptedUrl + "&page=5";
                ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");

            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {

            divmessage.Attributes.Add("class", "alert alert-danger"); lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSave_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {

            divmessage.Attributes.Add("class", "alert alert-danger"); lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSave_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    //protected void BtnSave_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        objHospEmpanelRehabBO = new HospEmpanelRehabBO();
    //        objHospEmpanelRehab1BO = new HospEmpanelRehab1BO();
    //        objHospEmpanelRehab2BO = new HospEmpanelRehab2BO();
    //        objHospEmpanelRehab3BO = new HospEmpanelRehab3BO();

    //        objRehabilitationDetails = new HEM_Model();
    //        string message = "";

    //        string RehaStatus = RadioButtonList1.SelectedValue;

    //        if (RehaStatus == "Y")
    //        {
    //            if (FinalValidation())
    //            {

    //                #region Rehabilitation Therapy Eligibility
    //                objHospEmpanelRehabBO.Elig_Society_NGO = RadioButtonList2.SelectedValue;
    //                objHospEmpanelRehabBO.Elig_Dept_Rehab = RadioButtonList3.SelectedValue;
    //                objHospEmpanelRehabBO.Elig_expe_specf_domain = RadioButtonList4.SelectedValue;
    //                #endregion

    //                #region Doc For Eligibility
    //                objHospEmpanelRehabBO.DocElig_Society_8A = RadioButtonList5.SelectedValue;
    //                objHospEmpanelRehabBO.DocElig_list_benf = RadioButtonList9.SelectedValue;
    //                objHospEmpanelRehabBO.DocElig_anna_report = RadioButtonList6.SelectedValue;
    //                objHospEmpanelRehabBO.DocElig_Det_Infra = RadioButtonList7.SelectedValue;
    //                objHospEmpanelRehabBO.DocElig_Det_Staff = RadioButtonList13.SelectedValue;
    //                #endregion

    //                #region Infra Requirement
    //                objHospEmpanelRehabBO.InfraReq_En_Wait = RadioButtonList10.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Psy_Assess = RadioButtonList12.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Child_Frd = RadioButtonList15.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Dis_Brd = RadioButtonList17.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Gender_Specf = RadioButtonList19.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Ply_Area = RadioButtonList21.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Ramp = RadioButtonList23.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_speak_sys = RadioButtonList25.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Fir_Safe = RadioButtonList27.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Sep_Therapy = RadioButtonList11.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Age_Chair = RadioButtonList14.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Cupboards = RadioButtonList16.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Flooring = RadioButtonList18.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Height = RadioButtonList20.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Racks = RadioButtonList22.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Signages = RadioButtonList24.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Water = RadioButtonList26.SelectedValue;
    //                objHospEmpanelRehabBO.InfraReq_Recent_Fire = RadioButtonList28.SelectedValue;
    //                #endregion

    //                #region Rehabilitation Staff
    //                objHospEmpanelRehabBO.Reh_Staf_MD_PMR = RadioButtonList29.SelectedValue;
    //                objHospEmpanelRehabBO.Reh_Staf_Occup = RadioButtonList31.SelectedValue;
    //                objHospEmpanelRehabBO.Reh_Staf_spl_edu = RadioButtonList33.SelectedValue;
    //                objHospEmpanelRehabBO.Reh_Staf_Med_Doc = RadioButtonList35.SelectedValue;
    //                objHospEmpanelRehabBO.Reh_Staf_Neuro = RadioButtonList37.SelectedValue;
    //                objHospEmpanelRehabBO.Reh_Staf_physio = RadioButtonList30.SelectedValue;
    //                objHospEmpanelRehabBO.Reh_Staf_speech_lang = RadioButtonList32.SelectedValue;
    //                objHospEmpanelRehabBO.Reh_Staf_vocat = RadioButtonList34.SelectedValue;
    //                objHospEmpanelRehabBO.Reh_Staf_Paedi = RadioButtonList36.SelectedValue;
    //                #endregion

    //                #region Other staff
    //                objHospEmpanelRehabBO.Othe_Staf_un_Head = RadioButtonList38.SelectedValue;
    //                objHospEmpanelRehabBO.Othe_Staf_clr_Staf = RadioButtonList40.SelectedValue;
    //                objHospEmpanelRehabBO.Othe_Staf_securt = RadioButtonList42.SelectedValue;
    //                objHospEmpanelRehabBO.Othe_Staf_Soc_Wrk = RadioButtonList39.SelectedValue;
    //                objHospEmpanelRehabBO.Othe_Staf_HusKeep = RadioButtonList41.SelectedValue;
    //                #endregion

    //                #region Occupational Therapy
    //                objHospEmpanelRehab2BO.Occ_Ther_Thr_Ball = RadioButtonList43.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_Bol_2f = RadioButtonList45.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_prone = RadioButtonList47.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_kaye = RadioButtonList49.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_bol_swg = RadioButtonList51.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_splint = RadioButtonList53.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_cut_out = RadioButtonList55.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_squ_toy = RadioButtonList57.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_sft_toy = RadioButtonList59.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_peg_brd = RadioButtonList61.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_gait = RadioButtonList63.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_plast_sp = RadioButtonList65.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_stain_steel = RadioButtonList67.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_led_lght = RadioButtonList69.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_row_mach = RadioButtonList71.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_shld_wheel = RadioButtonList73.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_cer_pal = RadioButtonList75.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_multi_act = RadioButtonList77.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_adl_brd_lock = RadioButtonList79.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_grip_ex = RadioButtonList81.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_pronat = RadioButtonList83.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_ank_exce = RadioButtonList85.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_post_trn = RadioButtonList87.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_wrt_roll = RadioButtonList89.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_ther_6f = RadioButtonList44.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_small_roll = RadioButtonList46.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_bal_brd = RadioButtonList48.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_tramp = RadioButtonList50.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_wood_ben = RadioButtonList52.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_spl_chair = RadioButtonList54.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_small_rat = RadioButtonList56.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_puj_bell = RadioButtonList58.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_thera_put = RadioButtonList60.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_ball_pool = RadioButtonList62.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_thick_hand = RadioButtonList64.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_plst_glss = RadioButtonList66.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_spot_cup = RadioButtonList68.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_bal_beam = RadioButtonList70.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_dex_ther = RadioButtonList72.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_sand_unt = RadioButtonList74.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_corner_chr = RadioButtonList76.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_adl_brd_button = RadioButtonList78.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_gym = RadioButtonList80.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_pyrd = RadioButtonList82.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_rpe_pull = RadioButtonList84.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_med_ball = RadioButtonList86.SelectedValue;
    //                objHospEmpanelRehab2BO.Occ_Ther_foot_rck = RadioButtonList88.SelectedValue;
    //                #endregion

    //                #region Physiotherapy
    //                objHospEmpanelRehab2BO.phy_phy_mat = RadioButtonList90.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_wgt_jack = RadioButtonList92.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_act_fun = RadioButtonList94.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_squ_tble = RadioButtonList96.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_trpd_dex = RadioButtonList98.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_prll_ball = RadioButtonList100.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_stand_frm = RadioButtonList102.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_para_wax = RadioButtonList104.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_wegt_buff = RadioButtonList106.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_ladd_over = RadioButtonList108.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_stat_cy = RadioButtonList110.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_mar_wheel = RadioButtonList112.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_bas_exc = RadioButtonList114.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_wrt_hand = RadioButtonList116.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_ank_exc = RadioButtonList118.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_quad_exc = RadioButtonList120.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_hot_cold = RadioButtonList122.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_chir_dev = RadioButtonList124.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_moto_int = RadioButtonList126.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_int_lcd = RadioButtonList128.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_ult_lcd = RadioButtonList130.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_weg_blnk_2kg = RadioButtonList91.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_small_roll_13_3 = RadioButtonList93.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_vest_swg = RadioButtonList95.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_stand_table = RadioButtonList97.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_walk = RadioButtonList99.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_cere = RadioButtonList101.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_floor_sit = RadioButtonList103.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_IR_UVR = RadioButtonList105.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_mobi_stab = RadioButtonList107.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_reci_pall = RadioButtonList109.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_cont_pass = RadioButtonList111.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_bas_equip = RadioButtonList113.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_shld_exce = RadioButtonList115.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_sup_exc = RadioButtonList117.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_electr_mus = RadioButtonList119.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_sand_bag = RadioButtonList121.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_stan_sit = RadioButtonList123.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_shrt_dial = RadioButtonList125.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_moist_heat = RadioButtonList127.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_laser_ther = RadioButtonList129.SelectedValue;
    //                objHospEmpanelRehab2BO.phy_contrat = RadioButtonList131.SelectedValue;
    //                #endregion

    //                #region Speech Therapy
    //                objHospEmpanelRehab2BO.Sph_Thry_sph_laug = RadioButtonList132.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_sph_thry_room = RadioButtonList134.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_room_shuld = RadioButtonList136.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_vaghmi = RadioButtonList138.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_spir = RadioButtonList140.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_electro = RadioButtonList142.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_dual_mir = RadioButtonList144.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_aud_mir = RadioButtonList146.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_toys_ess = RadioButtonList148.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_mirror = RadioButtonList150.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_flash_crd = RadioButtonList152.SelectedValue;
    //                //objHospEmpanelRehab2BO.Sph_Thry_common = RadioButtonList154.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_toy_mat = RadioButtonList154.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_fing_pup = RadioButtonList156.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_pret_ply_kit = RadioButtonList158.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_prg_mont = RadioButtonList133.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_room_adq = RadioButtonList135.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_sund_proof = RadioButtonList137.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_syst_anly = RadioButtonList139.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_nasmo = RadioButtonList141.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_pit_pip = RadioButtonList143.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_lar_ther = RadioButtonList145.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_vide_rcrd = RadioButtonList147.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_ton_press = RadioButtonList149.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_torche = RadioButtonList151.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_pic_charts = RadioButtonList153.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_sound_make = RadioButtonList155.SelectedValue;
    //                objHospEmpanelRehab2BO.Sph_Thry_draw_sund = RadioButtonList157.SelectedValue;
    //                #endregion

    //                #region Special Education
    //                objHospEmpanelRehab2BO.spl_edu_pin_mirr = RadioButtonList159.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_led = RadioButtonList160.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_sund_act = RadioButtonList162.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_opt_fib = RadioButtonList164.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_blue_led_150 = RadioButtonList166.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_rotat_drum = RadioButtonList168.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_chime_frame = RadioButtonList170.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_bol_swg = RadioButtonList172.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_tyre_swing = RadioButtonList8.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_rhy_rock = RadioButtonList175.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_ball_pool = RadioButtonList177.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_bean_bag = RadioButtonList179.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_sim_puzzle = RadioButtonList181.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_chrt_fizzle = RadioButtonList183.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_ear_memory = RadioButtonList185.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_fire_ball = RadioButtonList161.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_led_bubb = RadioButtonList163.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_blue_led = RadioButtonList165.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_bubble_tub = RadioButtonList167.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_led_bubble = RadioButtonList169.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_mirror_chime = RadioButtonList171.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_plat_swing = RadioButtonList173.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_rope_lad = RadioButtonList174.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_bal_brds = RadioButtonList176.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_tune = RadioButtonList178.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_real_size = RadioButtonList180.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_build_blck = RadioButtonList182.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_good_habit = RadioButtonList184.SelectedValue;
    //                objHospEmpanelRehab2BO.spl_edu_stry_tell = RadioButtonList186.SelectedValue;
    //                #endregion

    //                #region Sensory Integration
    //                objHospEmpanelRehab1BO.Sen_Intg_sensory_intr = RadioButtonList187.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_wall_mount = RadioButtonList189.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_smell_integr = RadioButtonList191.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_interactive_touch = RadioButtonList193.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_brush_touch = RadioButtonList195.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_color_beat = RadioButtonList197.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_dance_light = RadioButtonList199.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_vibra_bdy = RadioButtonList201.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_inter_lock = RadioButtonList203.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_floorsim = RadioButtonList188.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_material_sound = RadioButtonList190.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_visual_sen = RadioButtonList192.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_sen_motor = RadioButtonList194.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_scooter_brd = RadioButtonList196.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_adp_stool = RadioButtonList198.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_radium = RadioButtonList200.SelectedValue;
    //                objHospEmpanelRehab1BO.Sen_Intg_visual_toys = RadioButtonList202.SelectedValue;
    //                #endregion

    //                #region Neurological Conditioning CP
    //                objHospEmpanelRehab1BO.neuro_log_treat_equip = RadioButtonList205.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_bol = RadioButtonList207.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_para_craw = RadioButtonList209.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_par_small = RadioButtonList211.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_elbow = RadioButtonList204.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_adl_train_dum = RadioButtonList214.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_adl_mtech = RadioButtonList216.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_door = RadioButtonList218.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_dum_dress = RadioButtonList220.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_toy = RadioButtonList222.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_swivel = RadioButtonList224.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_reach = RadioButtonList226.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_adaptive = RadioButtonList228.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_pop = RadioButtonList230.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_little = RadioButtonList232.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_soft_ball = RadioButtonList234.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_co_eletric = RadioButtonList236.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_little_big = RadioButtonList238.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_check_brd = RadioButtonList240.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_sand_water = RadioButtonList242.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_therband = RadioButtonList244.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_dura_foam = RadioButtonList246.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_edu_water = RadioButtonList248.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_edu_pic = RadioButtonList250.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_stamp_veg = RadioButtonList252.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_stamp_wild = RadioButtonList254.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_stamp_transport = RadioButtonList256.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_edu_wooden = RadioButtonList258.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_grown_plant = RadioButtonList260.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_foot = RadioButtonList262.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_lack = RadioButtonList264.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_footstep = RadioButtonList266.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_season = RadioButtonList268.SelectedValue;

    //                objHospEmpanelRehab1BO.neuro_log_pro_wedg = RadioButtonList206.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_stan_frame = RadioButtonList208.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_recip = RadioButtonList210.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_elbow_crut = RadioButtonList212.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_bean_bag = RadioButtonList213.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_adl_train_door = RadioButtonList215.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_dress_frame = RadioButtonList217.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_cloth_clip = RadioButtonList219.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_gar_diff = RadioButtonList221.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_rock_bottom = RadioButtonList223.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_pen_hold = RadioButtonList225.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_plate = RadioButtonList227.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_peg = RadioButtonList229.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_clay = RadioButtonList231.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_coin = RadioButtonList233.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_hand_exce = RadioButtonList235.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_mag_peg = RadioButtonList237.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_cont_pass = RadioButtonList239.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_fin_ext = RadioButtonList241.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_ball = RadioButtonList243.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_brd_50 = RadioButtonList245.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_spl_6col = RadioButtonList247.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_flash = RadioButtonList249.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_clk_frame = RadioButtonList251.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_stamp_frt = RadioButtonList253.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_stamp_dom = RadioButtonList255.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_wood_num = RadioButtonList257.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_day_brid = RadioButtonList259.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_hadprnt = RadioButtonList261.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_odd = RadioButtonList263.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_daily_kit = RadioButtonList265.SelectedValue;
    //                objHospEmpanelRehab1BO.neuro_log_fest_stry = RadioButtonList267.SelectedValue;

    //                #endregion

    //                #region Intellectual Disabilities
    //                objHospEmpanelRehab1BO.IntllDis_wood_59_20 = RadioButtonList269.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_spl_des_6 = RadioButtonList270.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_1flash = RadioButtonList272.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_clk_face = RadioButtonList274.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_stamp_frt = RadioButtonList276.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_stamp_dom = RadioButtonList278.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_wood_num = RadioButtonList280.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_daybride = RadioButtonList282.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_hndprnt = RadioButtonList284.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_odd_even = RadioButtonList286.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_foot_20_shape = RadioButtonList288.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_wear = RadioButtonList290.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_25word = RadioButtonList292.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_daily = RadioButtonList294.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_filp_chrt = RadioButtonList296.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_manul = RadioButtonList298.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_grade = RadioButtonList300.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_tech_learn = RadioButtonList302.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_grade_level = RadioButtonList304.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_fun_asse = RadioButtonList306.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_develp_screen = RadioButtonList308.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_ind_scale = RadioButtonList310.SelectedValue;

    //                objHospEmpanelRehab1BO.IntllDis_edu_water = RadioButtonList271.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_edu_pic = RadioButtonList273.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_stamp_veg = RadioButtonList275.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_stamp_wild = RadioButtonList277.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_stamp_trans = RadioButtonList279.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_edu_wood = RadioButtonList281.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_grw_plant = RadioButtonList283.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_foot_11_20 = RadioButtonList285.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_lack_3 = RadioButtonList287.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_fest_sqz = RadioButtonList289.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_25_pic = RadioButtonList291.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_25_word = RadioButtonList292.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_mod_chair = RadioButtonList295.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_wordbook = RadioButtonList297.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_stick = RadioButtonList299.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_geo_shape = RadioButtonList301.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_cai = RadioButtonList303.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_GLAD = RadioButtonList305.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_MISIC = RadioButtonList307.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_VSMS = RadioButtonList309.SelectedValue;
    //                objHospEmpanelRehab1BO.IntllDis_CARS = RadioButtonList311.SelectedValue;

    //                #endregion

    //                #region Play Area
    //                objHospEmpanelRehab3BO.ply_area_out = RadioButtonList312.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_slid = RadioButtonList314.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_tunn = RadioButtonList316.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_othr_toy = RadioButtonList318.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_wall_mount = RadioButtonList320.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_wall_test = RadioButtonList322.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_diff_sund = RadioButtonList324.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_crawl = RadioButtonList326.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_floor = RadioButtonList328.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_magic = RadioButtonList330.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_skit = RadioButtonList332.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_swig = RadioButtonList313.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_see = RadioButtonList315.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_tric = RadioButtonList317.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_ply_indoor = RadioButtonList319.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_wall_color = RadioButtonList321.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_abacus = RadioButtonList323.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_ball_pool = RadioButtonList325.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_stand_frame = RadioButtonList327.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_kid_tricy = RadioButtonList329.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_inter_lock = RadioButtonList331.SelectedValue;
    //                objHospEmpanelRehab3BO.ply_area_facemask = RadioButtonList333.SelectedValue;

    //                #endregion

    //                #region CMCHIS EMPANELLED CENTRE SPECIFIC REQUIREMENTS
    //                objHospEmpanelRehab3BO.cmchis_empan_desk = RadioButtonList334.SelectedValue;
    //                objHospEmpanelRehab3BO.cmchis_empan_scan = RadioButtonList336.SelectedValue;
    //                objHospEmpanelRehab3BO.cmchis_empan_station = RadioButtonList338.SelectedValue;
    //                objHospEmpanelRehab3BO.cmchis_empan_poll_cer = RadioButtonList340.SelectedValue;
    //                objHospEmpanelRehab3BO.cmchis_empan_othr_stat = RadioButtonList342.SelectedValue;
    //                objHospEmpanelRehab3BO.cmchis_empan_comp_int = RadioButtonList335.SelectedValue;
    //                objHospEmpanelRehab3BO.cmchis_empan_bio_device = RadioButtonList337.SelectedValue;
    //                objHospEmpanelRehab3BO.cmchis_empan_bulid_plan = RadioButtonList339.SelectedValue;
    //                objHospEmpanelRehab3BO.cmchis_empan_lift = RadioButtonList341.SelectedValue;

    //                #endregion

    //                string SaveLocationDir = fBAL.getUploadPath_sec_empan("EMPAN");
    //                string SaveLocation = "";

    //                FileUpload[] FileCtrl = { fileupload1, fileupload2, fileupload3, fileupload4, fileupload5, fileupload6, fileupload7, fileupload8 };

    //                for (int i = 0; i < 8; i++)
    //                {
    //                    if (FileCtrl[i].HasFile)
    //                    {
    //                        filename[i] = System.IO.Path.GetFileName(FileCtrl[i].PostedFile.FileName);
    //                        filename[i] = objUnZipFile.ReplaceSpecialCharacters(filename[i]);

    //                        filename[i] = "1_" + filename[i];
    //                        if (File.Exists(Temppath + @"\" + FileCtrl[i].FileName))
    //                        {
    //                            File.Move(Temppath + @"\" + FileCtrl[i].FileName, SaveLocationDir);
    //                        }
    //                        else if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize))
    //                        {
    //                            SaveLocation = SaveLocationDir + filename[i];
    //                            FileCtrl[i].PostedFile.SaveAs(SaveLocation);
    //                        }
    //                        else
    //                        {
    //                            filename[i] = "";
    //                            message = message + " File " + FileCtrl[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than " + Uploadinmb + " MB !";
    //                        }
    //                    }
    //                    else
    //                    {
    //                        filename[i] = "";
    //                    }
    //                }

    //                string PDF1 = filename[0];
    //                string PDF2 = filename[1];
    //                string PDF3 = filename[2];
    //                string PDF4 = filename[2];
    //                string PDF5 = filename[2];
    //                string PDF6 = filename[2];
    //                string PDF7 = filename[2];
    //                string PDF8 = filename[2];

    //                string refno = Convert.ToString(ViewState["REFNO"]);
    //                string hid = Convert.ToString(ViewState["HID"]);

    //                #region DataTable Elig & doc & infra & staff & other
    //                DataTable dtHospEmp = new DataTable();
    //                //dtHospEmp.Columns.Add("PDF1");
    //                //dtHospEmp.Columns.Add("PDF2");
    //                //dtHospEmp.Columns.Add("PDF3");
    //                //dtHospEmp.Columns.Add("PDF4");
    //                //dtHospEmp.Columns.Add("PDF5");
    //                //dtHospEmp.Columns.Add("PDF6");
    //                //dtHospEmp.Columns.Add("PDF7");
    //                //dtHospEmp.Columns.Add("PDF8");

    //                dtHospEmp.Columns.Add("Elig_Society_NGO");
    //                dtHospEmp.Columns.Add("Elig_Dept_Rehab");
    //                dtHospEmp.Columns.Add("Elig_expe_specf_domain");

    //                dtHospEmp.Columns.Add("DocElig_Society_8A");
    //                dtHospEmp.Columns.Add("DocElig_list_benf");
    //                dtHospEmp.Columns.Add("DocElig_anna_report");
    //                dtHospEmp.Columns.Add("DocElig_Det_Infra");
    //                dtHospEmp.Columns.Add("DocElig_Det_Staff");

    //                dtHospEmp.Columns.Add("InfraReq_En_Wait");
    //                dtHospEmp.Columns.Add("InfraReq_Psy_Assess");
    //                dtHospEmp.Columns.Add("InfraReq_Child_Frd");
    //                dtHospEmp.Columns.Add("InfraReq_Dis_Brd");
    //                dtHospEmp.Columns.Add("InfraReq_Gender_Specf");
    //                dtHospEmp.Columns.Add("InfraReq_Ply_Area");
    //                dtHospEmp.Columns.Add("InfraReq_Ramp");
    //                dtHospEmp.Columns.Add("InfraReq_speak_sys");
    //                dtHospEmp.Columns.Add("InfraReq_Fir_Safe");
    //                dtHospEmp.Columns.Add("InfraReq_Sep_Therapy");
    //                dtHospEmp.Columns.Add("InfraReq_Age_Chair");
    //                dtHospEmp.Columns.Add("InfraReq_Cupboards");
    //                dtHospEmp.Columns.Add("InfraReq_Flooring");
    //                dtHospEmp.Columns.Add("InfraReq_Height");
    //                dtHospEmp.Columns.Add("InfraReq_Racks");
    //                dtHospEmp.Columns.Add("InfraReq_Signages");
    //                dtHospEmp.Columns.Add("InfraReq_Water");
    //                dtHospEmp.Columns.Add("InfraReq_Recent_Fire");

    //                dtHospEmp.Columns.Add("Reh_Staf_MD_PMR");
    //                dtHospEmp.Columns.Add("Reh_Staf_Occup");
    //                dtHospEmp.Columns.Add("Reh_Staf_spl_edu");
    //                dtHospEmp.Columns.Add("Reh_Staf_Med_Doc");
    //                dtHospEmp.Columns.Add("Reh_Staf_Neuro");
    //                dtHospEmp.Columns.Add("Reh_Staf_physio");
    //                dtHospEmp.Columns.Add("Reh_Staf_speech_lang");
    //                dtHospEmp.Columns.Add("Reh_Staf_vocat");
    //                dtHospEmp.Columns.Add("Reh_Staf_Paedi");

    //                dtHospEmp.Columns.Add("Othe_Staf_un_Head");
    //                dtHospEmp.Columns.Add("Othe_Staf_clr_Staf");
    //                dtHospEmp.Columns.Add("Othe_Staf_securt");
    //                dtHospEmp.Columns.Add("Othe_Staf_Soc_Wrk");
    //                dtHospEmp.Columns.Add("Othe_Staf_HusKeep");

    //                DataRow drHospEmp = dtHospEmp.NewRow();
    //                drHospEmp["Elig_Society_NGO"] = objHospEmpanelRehabBO.Elig_Society_NGO;
    //                drHospEmp["Elig_Dept_Rehab"] = objHospEmpanelRehabBO.Elig_Dept_Rehab;
    //                drHospEmp["Elig_expe_specf_domain"] = objHospEmpanelRehabBO.Elig_expe_specf_domain;

    //                drHospEmp["DocElig_Society_8A"] = objHospEmpanelRehabBO.DocElig_Society_8A;
    //                drHospEmp["DocElig_list_benf"] = objHospEmpanelRehabBO.DocElig_list_benf;
    //                drHospEmp["DocElig_anna_report"] = objHospEmpanelRehabBO.DocElig_anna_report;
    //                drHospEmp["DocElig_Det_Infra"] = objHospEmpanelRehabBO.DocElig_Det_Infra;
    //                drHospEmp["DocElig_Det_Staff"] = objHospEmpanelRehabBO.DocElig_Det_Staff;

    //                drHospEmp["InfraReq_En_Wait"] = objHospEmpanelRehabBO.InfraReq_En_Wait;
    //                drHospEmp["InfraReq_Psy_Assess"] = objHospEmpanelRehabBO.InfraReq_Psy_Assess;
    //                drHospEmp["InfraReq_Child_Frd"] = objHospEmpanelRehabBO.InfraReq_Child_Frd;
    //                drHospEmp["InfraReq_Dis_Brd"] = objHospEmpanelRehabBO.InfraReq_Dis_Brd;
    //                drHospEmp["InfraReq_Gender_Specf"] = objHospEmpanelRehabBO.InfraReq_Gender_Specf;
    //                drHospEmp["InfraReq_Ply_Area"] = objHospEmpanelRehabBO.InfraReq_Ply_Area;
    //                drHospEmp["InfraReq_Ramp"] = objHospEmpanelRehabBO.InfraReq_Ramp;
    //                drHospEmp["InfraReq_speak_sys"] = objHospEmpanelRehabBO.InfraReq_speak_sys;
    //                drHospEmp["InfraReq_Fir_Safe"] = objHospEmpanelRehabBO.InfraReq_Fir_Safe;
    //                drHospEmp["InfraReq_Sep_Therapy"] = objHospEmpanelRehabBO.InfraReq_Sep_Therapy;
    //                drHospEmp["InfraReq_Age_Chair"] = objHospEmpanelRehabBO.InfraReq_Age_Chair;
    //                drHospEmp["InfraReq_Cupboards"] = objHospEmpanelRehabBO.InfraReq_Cupboards;
    //                drHospEmp["InfraReq_Flooring"] = objHospEmpanelRehabBO.InfraReq_Flooring;
    //                drHospEmp["InfraReq_Height"] = objHospEmpanelRehabBO.InfraReq_Height;
    //                drHospEmp["InfraReq_Racks"] = objHospEmpanelRehabBO.InfraReq_Racks;
    //                drHospEmp["InfraReq_Signages"] = objHospEmpanelRehabBO.InfraReq_Signages;
    //                drHospEmp["InfraReq_Water"] = objHospEmpanelRehabBO.InfraReq_Water;
    //                drHospEmp["InfraReq_Recent_Fire"] = objHospEmpanelRehabBO.InfraReq_Recent_Fire;

    //                drHospEmp["Reh_Staf_MD_PMR"] = objHospEmpanelRehabBO.Reh_Staf_MD_PMR;
    //                drHospEmp["Reh_Staf_Occup"] = objHospEmpanelRehabBO.Reh_Staf_Occup;
    //                drHospEmp["Reh_Staf_spl_edu"] = objHospEmpanelRehabBO.Reh_Staf_spl_edu;
    //                drHospEmp["Reh_Staf_Med_Doc"] = objHospEmpanelRehabBO.Reh_Staf_Med_Doc;
    //                drHospEmp["Reh_Staf_Neuro"] = objHospEmpanelRehabBO.Reh_Staf_Neuro;
    //                drHospEmp["Reh_Staf_physio"] = objHospEmpanelRehabBO.Reh_Staf_physio;
    //                drHospEmp["Reh_Staf_speech_lang"] = objHospEmpanelRehabBO.Reh_Staf_speech_lang;
    //                drHospEmp["Reh_Staf_vocat"] = objHospEmpanelRehabBO.Reh_Staf_vocat;
    //                drHospEmp["Reh_Staf_Paedi"] = objHospEmpanelRehabBO.Reh_Staf_Paedi;

    //                drHospEmp["Othe_Staf_un_Head"] = objHospEmpanelRehabBO.Othe_Staf_un_Head;
    //                drHospEmp["Othe_Staf_clr_Staf"] = objHospEmpanelRehabBO.Othe_Staf_clr_Staf;
    //                drHospEmp["Othe_Staf_securt"] = objHospEmpanelRehabBO.Othe_Staf_securt;
    //                drHospEmp["Othe_Staf_Soc_Wrk"] = objHospEmpanelRehabBO.Othe_Staf_Soc_Wrk;
    //                drHospEmp["Othe_Staf_HusKeep"] = objHospEmpanelRehabBO.Othe_Staf_HusKeep;
    //                dtHospEmp.Rows.Add(drHospEmp);
    //                #endregion

    //                DataTable dt = new DataTable();
    //                objRehabilitationDetails.InsertRehabdetails(dtHospEmp, refno, hid, PDF1, PDF2, PDF3, PDF4, PDF5, PDF6, PDF7, PDF8); //sachin

    //                #region occ & phy & speech & spl
    //                DataTable dt1HospEmp = new DataTable();
    //                dt1HospEmp.Columns.Add("Occ_Ther_Thr_Ball");
    //                dt1HospEmp.Columns.Add("Occ_Ther_Bol_2f");
    //                dt1HospEmp.Columns.Add("Occ_Ther_prone");
    //                dt1HospEmp.Columns.Add("Occ_Ther_kaye");
    //                dt1HospEmp.Columns.Add("Occ_Ther_bol_swg");
    //                dt1HospEmp.Columns.Add("Occ_Ther_splint");
    //                dt1HospEmp.Columns.Add("Occ_Ther_cut_out");
    //                dt1HospEmp.Columns.Add("Occ_Ther_squ_toy");
    //                dt1HospEmp.Columns.Add("Occ_Ther_sft_toy");
    //                dt1HospEmp.Columns.Add("Occ_Ther_peg_brd");
    //                dt1HospEmp.Columns.Add("Occ_Ther_gait");
    //                dt1HospEmp.Columns.Add("Occ_Ther_plast_sp");
    //                dt1HospEmp.Columns.Add("Occ_Ther_stain_steel");
    //                dt1HospEmp.Columns.Add("Occ_Ther_led_lght");
    //                dt1HospEmp.Columns.Add("Occ_Ther_row_mach");
    //                dt1HospEmp.Columns.Add("Occ_Ther_shld_wheel");
    //                dt1HospEmp.Columns.Add("Occ_Ther_cer_pal");
    //                dt1HospEmp.Columns.Add("Occ_Ther_multi_act");
    //                dt1HospEmp.Columns.Add("Occ_Ther_adl_brd_lock");
    //                dt1HospEmp.Columns.Add("Occ_Ther_grip_ex");
    //                dt1HospEmp.Columns.Add("Occ_Ther_pronat");
    //                dt1HospEmp.Columns.Add("Occ_Ther_ank_exce");
    //                dt1HospEmp.Columns.Add("Occ_Ther_post_trn");
    //                dt1HospEmp.Columns.Add("Occ_Ther_wrt_roll");
    //                dt1HospEmp.Columns.Add("Occ_Ther_ther_6f");
    //                dt1HospEmp.Columns.Add("Occ_Ther_small_roll");
    //                dt1HospEmp.Columns.Add("Occ_Ther_bal_brd");
    //                dt1HospEmp.Columns.Add("Occ_Ther_tramp");
    //                dt1HospEmp.Columns.Add("Occ_Ther_wood_ben");
    //                dt1HospEmp.Columns.Add("Occ_Ther_spl_chair");
    //                dt1HospEmp.Columns.Add("Occ_Ther_small_rat");
    //                dt1HospEmp.Columns.Add("Occ_Ther_puj_bell");
    //                dt1HospEmp.Columns.Add("Occ_Ther_thera_put");
    //                dt1HospEmp.Columns.Add("Occ_Ther_ball_pool");
    //                dt1HospEmp.Columns.Add("Occ_Ther_thick_hand");
    //                dt1HospEmp.Columns.Add("Occ_Ther_plst_glss");
    //                dt1HospEmp.Columns.Add("Occ_Ther_spot_cup");
    //                dt1HospEmp.Columns.Add("Occ_Ther_bal_beam");
    //                dt1HospEmp.Columns.Add("Occ_Ther_dex_ther");
    //                dt1HospEmp.Columns.Add("Occ_Ther_sand_unt");
    //                dt1HospEmp.Columns.Add("Occ_Ther_corner_chr");
    //                dt1HospEmp.Columns.Add("Occ_Ther_adl_brd_button");
    //                dt1HospEmp.Columns.Add("Occ_Ther_gym");
    //                dt1HospEmp.Columns.Add("Occ_Ther_pyrd");
    //                dt1HospEmp.Columns.Add("Occ_Ther_rpe_pull");
    //                dt1HospEmp.Columns.Add("Occ_Ther_med_ball");
    //                dt1HospEmp.Columns.Add("Occ_Ther_foot_rck");

    //                dt1HospEmp.Columns.Add("phy_phy_mat");
    //                dt1HospEmp.Columns.Add("phy_wgt_jack");
    //                dt1HospEmp.Columns.Add("phy_act_fun");
    //                dt1HospEmp.Columns.Add("phy_squ_tble");
    //                dt1HospEmp.Columns.Add("phy_trpd_dex");
    //                dt1HospEmp.Columns.Add("phy_prll_ball");
    //                dt1HospEmp.Columns.Add("phy_stand_frm");
    //                dt1HospEmp.Columns.Add("phy_para_wax");
    //                dt1HospEmp.Columns.Add("phy_wegt_buff");
    //                dt1HospEmp.Columns.Add("phy_ladd_over");
    //                dt1HospEmp.Columns.Add("phy_stat_cy");
    //                dt1HospEmp.Columns.Add("phy_mar_wheel");
    //                dt1HospEmp.Columns.Add("phy_bas_exc");
    //                dt1HospEmp.Columns.Add("phy_wrt_hand");
    //                dt1HospEmp.Columns.Add("phy_ank_exc");
    //                dt1HospEmp.Columns.Add("phy_quad_exc");
    //                dt1HospEmp.Columns.Add("phy_hot_cold");
    //                dt1HospEmp.Columns.Add("phy_chir_dev");
    //                dt1HospEmp.Columns.Add("phy_moto_int");
    //                dt1HospEmp.Columns.Add("phy_int_lcd");
    //                dt1HospEmp.Columns.Add("phy_ult_lcd");
    //                dt1HospEmp.Columns.Add("phy_weg_blnk_2kg");
    //                dt1HospEmp.Columns.Add("phy_small_roll_13_3");
    //                dt1HospEmp.Columns.Add("phy_vest_swg");
    //                dt1HospEmp.Columns.Add("phy_stand_table");
    //                dt1HospEmp.Columns.Add("phy_walk");
    //                dt1HospEmp.Columns.Add("phy_cere");
    //                dt1HospEmp.Columns.Add("phy_floor_sit");
    //                dt1HospEmp.Columns.Add("phy_IR_UVR");
    //                dt1HospEmp.Columns.Add("phy_mobi_stab");
    //                dt1HospEmp.Columns.Add("phy_reci_pall");
    //                dt1HospEmp.Columns.Add("phy_cont_pass");
    //                dt1HospEmp.Columns.Add("phy_bas_equip");
    //                dt1HospEmp.Columns.Add("phy_shld_exce");
    //                dt1HospEmp.Columns.Add("phy_sup_exc");
    //                dt1HospEmp.Columns.Add("phy_electr_mus");
    //                dt1HospEmp.Columns.Add("phy_sand_bag");
    //                dt1HospEmp.Columns.Add("phy_stan_sit");
    //                dt1HospEmp.Columns.Add("phy_shrt_dial");
    //                dt1HospEmp.Columns.Add("phy_moist_heat");
    //                dt1HospEmp.Columns.Add("phy_laser_ther");
    //                dt1HospEmp.Columns.Add("phy_contrat");

    //                dt1HospEmp.Columns.Add("Sph_Thry_sph_laug");
    //                dt1HospEmp.Columns.Add("Sph_Thry_sph_thry_room");
    //                dt1HospEmp.Columns.Add("Sph_Thry_room_shuld");
    //                dt1HospEmp.Columns.Add("Sph_Thry_vaghmi");
    //                dt1HospEmp.Columns.Add("Sph_Thry_spir");
    //                dt1HospEmp.Columns.Add("Sph_Thry_electro");
    //                dt1HospEmp.Columns.Add("Sph_Thry_dual_mir");
    //                dt1HospEmp.Columns.Add("Sph_Thry_aud_mir");
    //                dt1HospEmp.Columns.Add("Sph_Thry_toys_ess");
    //                dt1HospEmp.Columns.Add("Sph_Thry_mirror");
    //                dt1HospEmp.Columns.Add("Sph_Thry_flash_crd");
    //                //dt1HospEmp.Columns.Add("Sph_Thry_common");
    //                dt1HospEmp.Columns.Add("Sph_Thry_toy_mat");
    //                dt1HospEmp.Columns.Add("Sph_Thry_fing_pup");
    //                dt1HospEmp.Columns.Add("Sph_Thry_pret_ply_kit");
    //                dt1HospEmp.Columns.Add("Sph_Thry_prg_mont");
    //                dt1HospEmp.Columns.Add("Sph_Thry_room_adq");
    //                dt1HospEmp.Columns.Add("Sph_Thry_sund_proof");
    //                dt1HospEmp.Columns.Add("Sph_Thry_syst_anly");
    //                dt1HospEmp.Columns.Add("Sph_Thry_nasmo");
    //                dt1HospEmp.Columns.Add("Sph_Thry_pit_pip");
    //                dt1HospEmp.Columns.Add("Sph_Thry_lar_ther");
    //                dt1HospEmp.Columns.Add("Sph_Thry_vide_rcrd");
    //                dt1HospEmp.Columns.Add("Sph_Thry_ton_press");
    //                dt1HospEmp.Columns.Add("Sph_Thry_torche");
    //                dt1HospEmp.Columns.Add("Sph_Thry_pic_charts");
    //                dt1HospEmp.Columns.Add("Sph_Thry_sound_make");
    //                dt1HospEmp.Columns.Add("Sph_Thry_draw_sund");

    //                dt1HospEmp.Columns.Add("spl_edu_pin_mirr");
    //                dt1HospEmp.Columns.Add("spl_edu_led");
    //                dt1HospEmp.Columns.Add("spl_edu_sund_act");
    //                dt1HospEmp.Columns.Add("spl_edu_opt_fib");
    //                dt1HospEmp.Columns.Add("spl_edu_blue_led_150");
    //                dt1HospEmp.Columns.Add("spl_edu_rotat_drum");
    //                dt1HospEmp.Columns.Add("spl_edu_chime_frame");
    //                dt1HospEmp.Columns.Add("spl_edu_bol_swg");
    //                dt1HospEmp.Columns.Add("spl_edu_tyre_swing");
    //                dt1HospEmp.Columns.Add("spl_edu_rhy_rock");
    //                dt1HospEmp.Columns.Add("spl_edu_ball_pool");
    //                dt1HospEmp.Columns.Add("spl_edu_bean_bag");
    //                dt1HospEmp.Columns.Add("spl_edu_sim_puzzle");
    //                dt1HospEmp.Columns.Add("spl_edu_chrt_fizzle");
    //                dt1HospEmp.Columns.Add("spl_edu_ear_memory");
    //                dt1HospEmp.Columns.Add("spl_edu_fire_ball");
    //                dt1HospEmp.Columns.Add("spl_edu_led_bubb");
    //                dt1HospEmp.Columns.Add("spl_edu_blue_led");
    //                dt1HospEmp.Columns.Add("spl_edu_bubble_tub");
    //                dt1HospEmp.Columns.Add("spl_edu_led_bubble");
    //                dt1HospEmp.Columns.Add("spl_edu_mirror_chime");
    //                dt1HospEmp.Columns.Add("spl_edu_plat_swing");
    //                dt1HospEmp.Columns.Add("spl_edu_rope_lad");
    //                dt1HospEmp.Columns.Add("spl_edu_bal_brds");
    //                dt1HospEmp.Columns.Add("spl_edu_tune");
    //                dt1HospEmp.Columns.Add("spl_edu_real_size");
    //                dt1HospEmp.Columns.Add("spl_edu_build_blck");
    //                dt1HospEmp.Columns.Add("spl_edu_good_habit");
    //                dt1HospEmp.Columns.Add("spl_edu_stry_tell");

    //                DataRow dr1HospEmp = dt1HospEmp.NewRow();
    //                dr1HospEmp["Occ_Ther_Thr_Ball"] = objHospEmpanelRehab2BO.Occ_Ther_Thr_Ball;
    //                dr1HospEmp["Occ_Ther_Bol_2f"] = objHospEmpanelRehab2BO.Occ_Ther_Bol_2f;
    //                dr1HospEmp["Occ_Ther_prone"] = objHospEmpanelRehab2BO.Occ_Ther_prone;
    //                dr1HospEmp["Occ_Ther_kaye"] = objHospEmpanelRehab2BO.Occ_Ther_kaye;
    //                dr1HospEmp["Occ_Ther_bol_swg"] = objHospEmpanelRehab2BO.Occ_Ther_bol_swg;
    //                dr1HospEmp["Occ_Ther_splint"] = objHospEmpanelRehab2BO.Occ_Ther_splint;
    //                dr1HospEmp["Occ_Ther_cut_out"] = objHospEmpanelRehab2BO.Occ_Ther_cut_out;
    //                dr1HospEmp["Occ_Ther_squ_toy"] = objHospEmpanelRehab2BO.Occ_Ther_squ_toy;
    //                dr1HospEmp["Occ_Ther_sft_toy"] = objHospEmpanelRehab2BO.Occ_Ther_sft_toy;
    //                dr1HospEmp["Occ_Ther_peg_brd"] = objHospEmpanelRehab2BO.Occ_Ther_peg_brd;
    //                dr1HospEmp["Occ_Ther_gait"] = objHospEmpanelRehab2BO.Occ_Ther_gait;
    //                dr1HospEmp["Occ_Ther_plast_sp"] = objHospEmpanelRehab2BO.Occ_Ther_plast_sp;
    //                dr1HospEmp["Occ_Ther_stain_steel"] = objHospEmpanelRehab2BO.Occ_Ther_stain_steel;
    //                dr1HospEmp["Occ_Ther_led_lght"] = objHospEmpanelRehab2BO.Occ_Ther_led_lght;
    //                dr1HospEmp["Occ_Ther_row_mach"] = objHospEmpanelRehab2BO.Occ_Ther_row_mach;
    //                dr1HospEmp["Occ_Ther_shld_wheel"] = objHospEmpanelRehab2BO.Occ_Ther_shld_wheel;
    //                dr1HospEmp["Occ_Ther_cer_pal"] = objHospEmpanelRehab2BO.Occ_Ther_cer_pal;
    //                dr1HospEmp["Occ_Ther_multi_act"] = objHospEmpanelRehab2BO.Occ_Ther_multi_act;
    //                dr1HospEmp["Occ_Ther_adl_brd_lock"] = objHospEmpanelRehab2BO.Occ_Ther_adl_brd_lock;
    //                dr1HospEmp["Occ_Ther_grip_ex"] = objHospEmpanelRehab2BO.Occ_Ther_grip_ex;
    //                dr1HospEmp["Occ_Ther_pronat"] = objHospEmpanelRehab2BO.Occ_Ther_pronat;
    //                dr1HospEmp["Occ_Ther_ank_exce"] = objHospEmpanelRehab2BO.Occ_Ther_ank_exce;
    //                dr1HospEmp["Occ_Ther_post_trn"] = objHospEmpanelRehab2BO.Occ_Ther_post_trn;
    //                dr1HospEmp["Occ_Ther_wrt_roll"] = objHospEmpanelRehab2BO.Occ_Ther_wrt_roll;
    //                dr1HospEmp["Occ_Ther_ther_6f"] = objHospEmpanelRehab2BO.Occ_Ther_ther_6f;
    //                dr1HospEmp["Occ_Ther_small_roll"] = objHospEmpanelRehab2BO.Occ_Ther_small_roll;
    //                dr1HospEmp["Occ_Ther_bal_brd"] = objHospEmpanelRehab2BO.Occ_Ther_bal_brd;
    //                dr1HospEmp["Occ_Ther_tramp"] = objHospEmpanelRehab2BO.Occ_Ther_tramp;
    //                dr1HospEmp["Occ_Ther_wood_ben"] = objHospEmpanelRehab2BO.Occ_Ther_wood_ben;
    //                dr1HospEmp["Occ_Ther_spl_chair"] = objHospEmpanelRehab2BO.Occ_Ther_spl_chair;
    //                dr1HospEmp["Occ_Ther_small_rat"] = objHospEmpanelRehab2BO.Occ_Ther_small_rat;
    //                dr1HospEmp["Occ_Ther_puj_bell"] = objHospEmpanelRehab2BO.Occ_Ther_puj_bell;
    //                dr1HospEmp["Occ_Ther_thera_put"] = objHospEmpanelRehab2BO.Occ_Ther_thera_put;
    //                dr1HospEmp["Occ_Ther_ball_pool"] = objHospEmpanelRehab2BO.Occ_Ther_ball_pool;
    //                dr1HospEmp["Occ_Ther_thick_hand"] = objHospEmpanelRehab2BO.Occ_Ther_thick_hand;
    //                dr1HospEmp["Occ_Ther_plst_glss"] = objHospEmpanelRehab2BO.Occ_Ther_plst_glss;
    //                dr1HospEmp["Occ_Ther_spot_cup"] = objHospEmpanelRehab2BO.Occ_Ther_spot_cup;
    //                dr1HospEmp["Occ_Ther_bal_beam"] = objHospEmpanelRehab2BO.Occ_Ther_bal_beam;
    //                dr1HospEmp["Occ_Ther_dex_ther"] = objHospEmpanelRehab2BO.Occ_Ther_dex_ther;
    //                dr1HospEmp["Occ_Ther_sand_unt"] = objHospEmpanelRehab2BO.Occ_Ther_sand_unt;
    //                dr1HospEmp["Occ_Ther_corner_chr"] = objHospEmpanelRehab2BO.Occ_Ther_corner_chr;
    //                dr1HospEmp["Occ_Ther_adl_brd_button"] = objHospEmpanelRehab2BO.Occ_Ther_adl_brd_button;
    //                dr1HospEmp["Occ_Ther_gym"] = objHospEmpanelRehab2BO.Occ_Ther_gym;
    //                dr1HospEmp["Occ_Ther_pyrd"] = objHospEmpanelRehab2BO.Occ_Ther_pyrd;
    //                dr1HospEmp["Occ_Ther_rpe_pull"] = objHospEmpanelRehab2BO.Occ_Ther_rpe_pull;
    //                dr1HospEmp["Occ_Ther_med_ball"] = objHospEmpanelRehab2BO.Occ_Ther_med_ball;
    //                dr1HospEmp["Occ_Ther_foot_rck"] = objHospEmpanelRehab2BO.Occ_Ther_foot_rck;

    //                dr1HospEmp["phy_phy_mat"] = objHospEmpanelRehab2BO.phy_phy_mat;
    //                dr1HospEmp["phy_wgt_jack"] = objHospEmpanelRehab2BO.phy_wgt_jack;
    //                dr1HospEmp["phy_act_fun"] = objHospEmpanelRehab2BO.phy_act_fun;
    //                dr1HospEmp["phy_squ_tble"] = objHospEmpanelRehab2BO.phy_squ_tble;
    //                dr1HospEmp["phy_trpd_dex"] = objHospEmpanelRehab2BO.phy_trpd_dex;
    //                dr1HospEmp["phy_prll_ball"] = objHospEmpanelRehab2BO.phy_prll_ball;
    //                dr1HospEmp["phy_stand_frm"] = objHospEmpanelRehab2BO.phy_stand_frm;
    //                dr1HospEmp["phy_para_wax"] = objHospEmpanelRehab2BO.phy_para_wax;
    //                dr1HospEmp["phy_wegt_buff"] = objHospEmpanelRehab2BO.phy_wegt_buff;
    //                dr1HospEmp["phy_ladd_over"] = objHospEmpanelRehab2BO.phy_ladd_over;
    //                dr1HospEmp["phy_stat_cy"] = objHospEmpanelRehab2BO.phy_stat_cy;
    //                dr1HospEmp["phy_mar_wheel"] = objHospEmpanelRehab2BO.phy_mar_wheel;
    //                dr1HospEmp["phy_bas_exc"] = objHospEmpanelRehab2BO.phy_bas_exc;
    //                dr1HospEmp["phy_wrt_hand"] = objHospEmpanelRehab2BO.phy_wrt_hand;
    //                dr1HospEmp["phy_ank_exc"] = objHospEmpanelRehab2BO.phy_ank_exc;
    //                dr1HospEmp["phy_quad_exc"] = objHospEmpanelRehab2BO.phy_quad_exc;
    //                dr1HospEmp["phy_hot_cold"] = objHospEmpanelRehab2BO.phy_hot_cold;
    //                dr1HospEmp["phy_chir_dev"] = objHospEmpanelRehab2BO.phy_chir_dev;
    //                dr1HospEmp["phy_moto_int"] = objHospEmpanelRehab2BO.phy_moto_int;
    //                dr1HospEmp["phy_int_lcd"] = objHospEmpanelRehab2BO.phy_int_lcd;
    //                dr1HospEmp["phy_ult_lcd"] = objHospEmpanelRehab2BO.phy_ult_lcd;
    //                dr1HospEmp["phy_weg_blnk_2kg"] = objHospEmpanelRehab2BO.phy_weg_blnk_2kg;
    //                dr1HospEmp["phy_small_roll_13_3"] = objHospEmpanelRehab2BO.phy_small_roll_13_3;
    //                dr1HospEmp["phy_vest_swg"] = objHospEmpanelRehab2BO.phy_vest_swg;
    //                dr1HospEmp["phy_stand_table"] = objHospEmpanelRehab2BO.phy_stand_table;
    //                dr1HospEmp["phy_walk"] = objHospEmpanelRehab2BO.phy_walk;
    //                dr1HospEmp["phy_cere"] = objHospEmpanelRehab2BO.phy_cere;
    //                dr1HospEmp["phy_floor_sit"] = objHospEmpanelRehab2BO.phy_floor_sit;
    //                dr1HospEmp["phy_IR_UVR"] = objHospEmpanelRehab2BO.phy_IR_UVR;
    //                dr1HospEmp["phy_mobi_stab"] = objHospEmpanelRehab2BO.phy_mobi_stab;
    //                dr1HospEmp["phy_reci_pall"] = objHospEmpanelRehab2BO.phy_reci_pall;
    //                dr1HospEmp["phy_cont_pass"] = objHospEmpanelRehab2BO.phy_cont_pass;
    //                dr1HospEmp["phy_bas_equip"] = objHospEmpanelRehab2BO.phy_bas_equip;
    //                dr1HospEmp["phy_shld_exce"] = objHospEmpanelRehab2BO.phy_shld_exce;
    //                dr1HospEmp["phy_sup_exc"] = objHospEmpanelRehab2BO.phy_sup_exc;
    //                dr1HospEmp["phy_electr_mus"] = objHospEmpanelRehab2BO.phy_electr_mus;
    //                dr1HospEmp["phy_sand_bag"] = objHospEmpanelRehab2BO.phy_sand_bag;
    //                dr1HospEmp["phy_stan_sit"] = objHospEmpanelRehab2BO.phy_stan_sit;
    //                dr1HospEmp["phy_shrt_dial"] = objHospEmpanelRehab2BO.phy_shrt_dial;
    //                dr1HospEmp["phy_moist_heat"] = objHospEmpanelRehab2BO.phy_moist_heat;
    //                dr1HospEmp["phy_laser_ther"] = objHospEmpanelRehab2BO.phy_laser_ther;
    //                dr1HospEmp["phy_contrat"] = objHospEmpanelRehab2BO.phy_contrat;

    //                dr1HospEmp["Sph_Thry_sph_laug"] = objHospEmpanelRehab2BO.Sph_Thry_sph_laug;
    //                dr1HospEmp["Sph_Thry_sph_thry_room"] = objHospEmpanelRehab2BO.Sph_Thry_sph_thry_room;
    //                dr1HospEmp["Sph_Thry_room_shuld"] = objHospEmpanelRehab2BO.Sph_Thry_room_shuld;
    //                dr1HospEmp["Sph_Thry_vaghmi"] = objHospEmpanelRehab2BO.Sph_Thry_vaghmi;
    //                dr1HospEmp["Sph_Thry_spir"] = objHospEmpanelRehab2BO.Sph_Thry_spir;
    //                dr1HospEmp["Sph_Thry_electro"] = objHospEmpanelRehab2BO.Sph_Thry_electro;
    //                dr1HospEmp["Sph_Thry_dual_mir"] = objHospEmpanelRehab2BO.Sph_Thry_dual_mir;
    //                dr1HospEmp["Sph_Thry_aud_mir"] = objHospEmpanelRehab2BO.Sph_Thry_aud_mir;
    //                dr1HospEmp["Sph_Thry_toys_ess"] = objHospEmpanelRehab2BO.Sph_Thry_toys_ess;
    //                dr1HospEmp["Sph_Thry_mirror"] = objHospEmpanelRehab2BO.Sph_Thry_mirror;
    //                dr1HospEmp["Sph_Thry_flash_crd"] = objHospEmpanelRehab2BO.Sph_Thry_flash_crd;
    //                dr1HospEmp["Sph_Thry_toy_mat"] = objHospEmpanelRehab2BO.Sph_Thry_toy_mat;
    //                dr1HospEmp["Sph_Thry_fing_pup"] = objHospEmpanelRehab2BO.Sph_Thry_fing_pup;
    //                dr1HospEmp["Sph_Thry_pret_ply_kit"] = objHospEmpanelRehab2BO.Sph_Thry_pret_ply_kit;
    //                dr1HospEmp["Sph_Thry_prg_mont"] = objHospEmpanelRehab2BO.Sph_Thry_prg_mont;
    //                dr1HospEmp["Sph_Thry_room_adq"] = objHospEmpanelRehab2BO.Sph_Thry_room_adq;
    //                dr1HospEmp["Sph_Thry_sund_proof"] = objHospEmpanelRehab2BO.Sph_Thry_sund_proof;
    //                dr1HospEmp["Sph_Thry_syst_anly"] = objHospEmpanelRehab2BO.Sph_Thry_syst_anly;
    //                dr1HospEmp["Sph_Thry_nasmo"] = objHospEmpanelRehab2BO.Sph_Thry_nasmo;
    //                dr1HospEmp["Sph_Thry_pit_pip"] = objHospEmpanelRehab2BO.Sph_Thry_pit_pip;
    //                dr1HospEmp["Sph_Thry_lar_ther"] = objHospEmpanelRehab2BO.Sph_Thry_lar_ther;
    //                dr1HospEmp["Sph_Thry_vide_rcrd"] = objHospEmpanelRehab2BO.Sph_Thry_vide_rcrd;
    //                dr1HospEmp["Sph_Thry_ton_press"] = objHospEmpanelRehab2BO.Sph_Thry_ton_press;
    //                dr1HospEmp["Sph_Thry_torche"] = objHospEmpanelRehab2BO.Sph_Thry_torche;
    //                dr1HospEmp["Sph_Thry_pic_charts"] = objHospEmpanelRehab2BO.Sph_Thry_pic_charts;
    //                dr1HospEmp["Sph_Thry_sound_make"] = objHospEmpanelRehab2BO.Sph_Thry_sound_make;
    //                dr1HospEmp["Sph_Thry_draw_sund"] = objHospEmpanelRehab2BO.Sph_Thry_draw_sund;

    //                dr1HospEmp["spl_edu_pin_mirr"] = objHospEmpanelRehab2BO.spl_edu_pin_mirr;
    //                dr1HospEmp["spl_edu_led"] = objHospEmpanelRehab2BO.spl_edu_led;
    //                dr1HospEmp["spl_edu_sund_act"] = objHospEmpanelRehab2BO.spl_edu_sund_act;
    //                dr1HospEmp["spl_edu_opt_fib"] = objHospEmpanelRehab2BO.spl_edu_opt_fib;
    //                dr1HospEmp["spl_edu_blue_led_150"] = objHospEmpanelRehab2BO.spl_edu_blue_led_150;
    //                dr1HospEmp["spl_edu_rotat_drum"] = objHospEmpanelRehab2BO.spl_edu_rotat_drum;
    //                dr1HospEmp["spl_edu_chime_frame"] = objHospEmpanelRehab2BO.spl_edu_chime_frame;
    //                dr1HospEmp["spl_edu_bol_swg"] = objHospEmpanelRehab2BO.spl_edu_bol_swg;
    //                dr1HospEmp["spl_edu_tyre_swing"] = objHospEmpanelRehab2BO.spl_edu_tyre_swing;
    //                dr1HospEmp["spl_edu_rhy_rock"] = objHospEmpanelRehab2BO.spl_edu_rhy_rock;
    //                dr1HospEmp["spl_edu_ball_pool"] = objHospEmpanelRehab2BO.spl_edu_ball_pool;
    //                dr1HospEmp["spl_edu_bean_bag"] = objHospEmpanelRehab2BO.spl_edu_bean_bag;
    //                dr1HospEmp["spl_edu_sim_puzzle"] = objHospEmpanelRehab2BO.spl_edu_sim_puzzle;
    //                dr1HospEmp["spl_edu_chrt_fizzle"] = objHospEmpanelRehab2BO.spl_edu_chrt_fizzle;
    //                dr1HospEmp["spl_edu_ear_memory"] = objHospEmpanelRehab2BO.spl_edu_ear_memory;
    //                dr1HospEmp["spl_edu_fire_ball"] = objHospEmpanelRehab2BO.spl_edu_fire_ball;
    //                dr1HospEmp["spl_edu_led_bubb"] = objHospEmpanelRehab2BO.spl_edu_led_bubb;
    //                dr1HospEmp["spl_edu_blue_led"] = objHospEmpanelRehab2BO.spl_edu_blue_led;
    //                dr1HospEmp["spl_edu_bubble_tub"] = objHospEmpanelRehab2BO.spl_edu_bubble_tub;
    //                dr1HospEmp["spl_edu_led_bubble"] = objHospEmpanelRehab2BO.spl_edu_led_bubble;
    //                dr1HospEmp["spl_edu_mirror_chime"] = objHospEmpanelRehab2BO.spl_edu_mirror_chime;
    //                dr1HospEmp["spl_edu_plat_swing"] = objHospEmpanelRehab2BO.spl_edu_plat_swing;
    //                dr1HospEmp["spl_edu_rope_lad"] = objHospEmpanelRehab2BO.spl_edu_rope_lad;
    //                dr1HospEmp["spl_edu_bal_brds"] = objHospEmpanelRehab2BO.spl_edu_bal_brds;
    //                dr1HospEmp["spl_edu_tune"] = objHospEmpanelRehab2BO.spl_edu_tune;
    //                dr1HospEmp["spl_edu_real_size"] = objHospEmpanelRehab2BO.spl_edu_real_size;
    //                dr1HospEmp["spl_edu_build_blck"] = objHospEmpanelRehab2BO.spl_edu_build_blck;
    //                dr1HospEmp["spl_edu_good_habit"] = objHospEmpanelRehab2BO.spl_edu_good_habit;
    //                dr1HospEmp["spl_edu_stry_tell"] = objHospEmpanelRehab2BO.spl_edu_stry_tell;
    //                dt1HospEmp.Rows.Add(dt1HospEmp);

    //                #endregion

    //                DataTable dt1 = new DataTable();
    //                objRehabilitationDetails.InsertRehabdetails1(dt1HospEmp, refno, hid);

    //                #region sensor & neru & intel
    //                DataTable dt2HospEmp = new DataTable();
    //                dt2HospEmp.Columns.Add("Sen_Intg_sensory_intr");
    //                dt2HospEmp.Columns.Add("Sen_Intg_wall_mount");
    //                dt2HospEmp.Columns.Add("Sen_Intg_smell_integr");
    //                dt2HospEmp.Columns.Add("Sen_Intg_interactive_touch");
    //                dt2HospEmp.Columns.Add("Sen_Intg_brush_touch");
    //                dt2HospEmp.Columns.Add("Sen_Intg_color_beat");
    //                dt2HospEmp.Columns.Add("Sen_Intg_dance_light");
    //                dt2HospEmp.Columns.Add("Sen_Intg_vibra_bdy");
    //                dt2HospEmp.Columns.Add("Sen_Intg_inter_lock");
    //                dt2HospEmp.Columns.Add("Sen_Intg_floorsim");
    //                dt2HospEmp.Columns.Add("Sen_Intg_material_sound");
    //                dt2HospEmp.Columns.Add("Sen_Intg_visual_sen");
    //                dt2HospEmp.Columns.Add("Sen_Intg_sen_motor");
    //                dt2HospEmp.Columns.Add("Sen_Intg_scooter_brd");
    //                dt2HospEmp.Columns.Add("Sen_Intg_adp_stool");
    //                dt2HospEmp.Columns.Add("Sen_Intg_radium");
    //                dt2HospEmp.Columns.Add("Sen_Intg_visual_toys");

    //                dt2HospEmp.Columns.Add("neuro_log_treat_equip");
    //                dt2HospEmp.Columns.Add("neuro_log_bol");
    //                dt2HospEmp.Columns.Add("neuro_log_para_craw");
    //                dt2HospEmp.Columns.Add("neuro_log_par_small");
    //                dt2HospEmp.Columns.Add("neuro_log_elbow");
    //                dt2HospEmp.Columns.Add("neuro_log_adl_train_dum");
    //                dt2HospEmp.Columns.Add("neuro_log_adl_mtech");
    //                dt2HospEmp.Columns.Add("neuro_log_door");
    //                dt2HospEmp.Columns.Add("neuro_log_dum_dress");
    //                dt2HospEmp.Columns.Add("neuro_log_toy");
    //                dt2HospEmp.Columns.Add("neuro_log_swivel");
    //                dt2HospEmp.Columns.Add("neuro_log_reach");
    //                dt2HospEmp.Columns.Add("neuro_log_adaptive");
    //                dt2HospEmp.Columns.Add("neuro_log_pop");
    //                dt2HospEmp.Columns.Add("neuro_log_little");
    //                dt2HospEmp.Columns.Add("neuro_log_soft_ball");
    //                dt2HospEmp.Columns.Add("neuro_log_co_eletric");
    //                dt2HospEmp.Columns.Add("neuro_log_little_big");
    //                dt2HospEmp.Columns.Add("neuro_log_check_brd");
    //                dt2HospEmp.Columns.Add("neuro_log_sand_water");
    //                dt2HospEmp.Columns.Add("neuro_log_therband");
    //                dt2HospEmp.Columns.Add("neuro_log_dura_foam");
    //                dt2HospEmp.Columns.Add("neuro_log_edu_water");
    //                dt2HospEmp.Columns.Add("neuro_log_edu_pic");
    //                dt2HospEmp.Columns.Add("neuro_log_stamp_veg");
    //                dt2HospEmp.Columns.Add("neuro_log_stamp_wild");
    //                dt2HospEmp.Columns.Add("neuro_log_stamp_transport");
    //                dt2HospEmp.Columns.Add("neuro_log_edu_wooden");
    //                dt2HospEmp.Columns.Add("neuro_log_grown_plant");
    //                dt2HospEmp.Columns.Add("neuro_log_foot");
    //                dt2HospEmp.Columns.Add("neuro_log_lack");
    //                dt2HospEmp.Columns.Add("neuro_log_footstep");
    //                dt2HospEmp.Columns.Add("neuro_log_season");

    //                dt2HospEmp.Columns.Add("neuro_log_pro_wedg");
    //                dt2HospEmp.Columns.Add("neuro_log_stan_frame");
    //                dt2HospEmp.Columns.Add("neuro_log_recip");
    //                dt2HospEmp.Columns.Add("neuro_log_elbow_crut");
    //                dt2HospEmp.Columns.Add("neuro_log_bean_bag");
    //                dt2HospEmp.Columns.Add("neuro_log_adl_train_door");
    //                dt2HospEmp.Columns.Add("neuro_log_dress_frame");
    //                dt2HospEmp.Columns.Add("neuro_log_cloth_clip");
    //                dt2HospEmp.Columns.Add("neuro_log_gar_diff");
    //                dt2HospEmp.Columns.Add("neuro_log_rock_bottom");
    //                dt2HospEmp.Columns.Add("neuro_log_pen_hold");
    //                dt2HospEmp.Columns.Add("neuro_log_plate");
    //                dt2HospEmp.Columns.Add("neuro_log_peg");
    //                dt2HospEmp.Columns.Add("neuro_log_clay");
    //                dt2HospEmp.Columns.Add("neuro_log_coin");
    //                dt2HospEmp.Columns.Add("neuro_log_hand_exce");
    //                dt2HospEmp.Columns.Add("neuro_log_mag_peg");
    //                dt2HospEmp.Columns.Add("neuro_log_cont_pass");
    //                dt2HospEmp.Columns.Add("neuro_log_fin_ext");
    //                dt2HospEmp.Columns.Add("neuro_log_ball");
    //                dt2HospEmp.Columns.Add("neuro_log_brd_50");
    //                dt2HospEmp.Columns.Add("neuro_log_spl_6col");
    //                dt2HospEmp.Columns.Add("neuro_log_flash");
    //                dt2HospEmp.Columns.Add("neuro_log_clk_frame");
    //                dt2HospEmp.Columns.Add("neuro_log_stamp_frt");
    //                dt2HospEmp.Columns.Add("neuro_log_stamp_dom");
    //                dt2HospEmp.Columns.Add("neuro_log_wood_num");
    //                dt2HospEmp.Columns.Add("neuro_log_day_brid");
    //                dt2HospEmp.Columns.Add("neuro_log_hadprnt");
    //                dt2HospEmp.Columns.Add("neuro_log_odd");
    //                dt2HospEmp.Columns.Add("neuro_log_daily_kit");
    //                dt2HospEmp.Columns.Add("neuro_log_fest_stry");

    //                dt2HospEmp.Columns.Add("IntllDis_wood_59_20");
    //                dt2HospEmp.Columns.Add("IntllDis_spl_des_6");
    //                dt2HospEmp.Columns.Add("IntllDis_1flash");
    //                dt2HospEmp.Columns.Add("IntllDis_clk_face");
    //                dt2HospEmp.Columns.Add("IntllDis_stamp_frt");
    //                dt2HospEmp.Columns.Add("IntllDis_stamp_dom");
    //                dt2HospEmp.Columns.Add("IntllDis_wood_num");
    //                dt2HospEmp.Columns.Add("IntllDis_daybride");
    //                dt2HospEmp.Columns.Add("IntllDis_hndprnt");
    //                dt2HospEmp.Columns.Add("IntllDis_odd_even");
    //                dt2HospEmp.Columns.Add("IntllDis_foot_20_shape");
    //                dt2HospEmp.Columns.Add("IntllDis_wear");
    //                dt2HospEmp.Columns.Add("IntllDis_25word");
    //                dt2HospEmp.Columns.Add("IntllDis_daily");
    //                dt2HospEmp.Columns.Add("IntllDis_filp_chrt");
    //                dt2HospEmp.Columns.Add("IntllDis_manul");
    //                dt2HospEmp.Columns.Add("IntllDis_grade");
    //                dt2HospEmp.Columns.Add("IntllDis_tech_learn");
    //                dt2HospEmp.Columns.Add("IntllDis_grade_level");
    //                dt2HospEmp.Columns.Add("IntllDis_fun_asse");
    //                dt2HospEmp.Columns.Add("IntllDis_develp_screen");
    //                dt2HospEmp.Columns.Add("IntllDis_ind_scale");

    //                dt2HospEmp.Columns.Add("IntllDis_edu_water");
    //                dt2HospEmp.Columns.Add("IntllDis_edu_pic");
    //                dt2HospEmp.Columns.Add("IntllDis_stamp_veg");
    //                dt2HospEmp.Columns.Add("IntllDis_stamp_wild");
    //                dt2HospEmp.Columns.Add("IntllDis_stamp_trans");
    //                dt2HospEmp.Columns.Add("IntllDis_edu_wood");
    //                dt2HospEmp.Columns.Add("IntllDis_grw_plant");
    //                dt2HospEmp.Columns.Add("IntllDis_foot_11_20");
    //                dt2HospEmp.Columns.Add("IntllDis_lack_3");
    //                dt2HospEmp.Columns.Add("IntllDis_fest_sqz");
    //                dt2HospEmp.Columns.Add("IntllDis_25_pic");
    //                dt2HospEmp.Columns.Add("IntllDis_25_word");
    //                dt2HospEmp.Columns.Add("IntllDis_mod_chair");
    //                dt2HospEmp.Columns.Add("IntllDis_wordbook");
    //                dt2HospEmp.Columns.Add("IntllDis_stick");
    //                dt2HospEmp.Columns.Add("IntllDis_geo_shape");
    //                dt2HospEmp.Columns.Add("IntllDis_cai");
    //                dt2HospEmp.Columns.Add("IntllDis_GLAD");
    //                dt2HospEmp.Columns.Add("IntllDis_MISIC");
    //                dt2HospEmp.Columns.Add("IntllDis_VSMS");
    //                dt2HospEmp.Columns.Add("IntllDis_CARS");

    //                DataRow dr2HospEmp = dt2HospEmp.NewRow();
    //                dr2HospEmp["Sen_Intg_sensory_intr"] = objHospEmpanelRehab1BO.Sen_Intg_sensory_intr;
    //                dr2HospEmp["Sen_Intg_wall_mount"] = objHospEmpanelRehab1BO.Sen_Intg_wall_mount;
    //                dr2HospEmp["Sen_Intg_smell_integr"] = objHospEmpanelRehab1BO.Sen_Intg_smell_integr;
    //                dr2HospEmp["Sen_Intg_interactive_touch"] = objHospEmpanelRehab1BO.Sen_Intg_interactive_touch;
    //                dr2HospEmp["Sen_Intg_brush_touch"] = objHospEmpanelRehab1BO.Sen_Intg_brush_touch;
    //                dr2HospEmp["Sen_Intg_color_beat"] = objHospEmpanelRehab1BO.Sen_Intg_color_beat;
    //                dr2HospEmp["Sen_Intg_dance_light"] = objHospEmpanelRehab1BO.Sen_Intg_dance_light;
    //                dr2HospEmp["Sen_Intg_vibra_bdy"] = objHospEmpanelRehab1BO.Sen_Intg_vibra_bdy;
    //                dr2HospEmp["Sen_Intg_inter_lock"] = objHospEmpanelRehab1BO.Sen_Intg_inter_lock;
    //                dr2HospEmp["Sen_Intg_floorsim"] = objHospEmpanelRehab1BO.Sen_Intg_floorsim;
    //                dr2HospEmp["Sen_Intg_material_sound"] = objHospEmpanelRehab1BO.Sen_Intg_material_sound;
    //                dr2HospEmp["Sen_Intg_visual_sen"] = objHospEmpanelRehab1BO.Sen_Intg_visual_sen;
    //                dr2HospEmp["Sen_Intg_sen_motor"] = objHospEmpanelRehab1BO.Sen_Intg_sen_motor;
    //                dr2HospEmp["Sen_Intg_scooter_brd"] = objHospEmpanelRehab1BO.Sen_Intg_scooter_brd;
    //                dr2HospEmp["Sen_Intg_adp_stool"] = objHospEmpanelRehab1BO.Sen_Intg_adp_stool;
    //                dr2HospEmp["Sen_Intg_radium"] = objHospEmpanelRehab1BO.Sen_Intg_radium;
    //                dr2HospEmp["Sen_Intg_visual_toys"] = objHospEmpanelRehab1BO.Sen_Intg_visual_toys;

    //                dr2HospEmp["neuro_log_treat_equip"] = objHospEmpanelRehab1BO.neuro_log_treat_equip;
    //                dr2HospEmp["neuro_log_bol"] = objHospEmpanelRehab1BO.neuro_log_bol;
    //                dr2HospEmp["neuro_log_para_craw"] = objHospEmpanelRehab1BO.neuro_log_para_craw;
    //                dr2HospEmp["neuro_log_par_small"] = objHospEmpanelRehab1BO.neuro_log_par_small;
    //                dr2HospEmp["neuro_log_elbow"] = objHospEmpanelRehab1BO.neuro_log_elbow;
    //                dr2HospEmp["neuro_log_adl_train_dum"] = objHospEmpanelRehab1BO.neuro_log_adl_train_dum;
    //                dr2HospEmp["neuro_log_adl_mtech"] = objHospEmpanelRehab1BO.neuro_log_adl_mtech;
    //                dr2HospEmp["neuro_log_door"] = objHospEmpanelRehab1BO.neuro_log_door;
    //                dr2HospEmp["neuro_log_dum_dress"] = objHospEmpanelRehab1BO.neuro_log_dum_dress;
    //                dr2HospEmp["neuro_log_toy"] = objHospEmpanelRehab1BO.neuro_log_toy;
    //                dr2HospEmp["neuro_log_swivel"] = objHospEmpanelRehab1BO.neuro_log_swivel;
    //                dr2HospEmp["neuro_log_reach"] = objHospEmpanelRehab1BO.neuro_log_reach;
    //                dr2HospEmp["neuro_log_adaptive"] = objHospEmpanelRehab1BO.neuro_log_adaptive;
    //                dr2HospEmp["neuro_log_pop"] = objHospEmpanelRehab1BO.neuro_log_pop;
    //                dr2HospEmp["neuro_log_little"] = objHospEmpanelRehab1BO.neuro_log_little;
    //                dr2HospEmp["neuro_log_soft_ball"] = objHospEmpanelRehab1BO.neuro_log_soft_ball;
    //                dr2HospEmp["neuro_log_co_eletric"] = objHospEmpanelRehab1BO.neuro_log_co_eletric;
    //                dr2HospEmp["neuro_log_little_big"] = objHospEmpanelRehab1BO.neuro_log_little_big;
    //                dr2HospEmp["neuro_log_check_brd"] = objHospEmpanelRehab1BO.neuro_log_check_brd;
    //                dr2HospEmp["neuro_log_sand_water"] = objHospEmpanelRehab1BO.neuro_log_sand_water;
    //                dr2HospEmp["neuro_log_therband"] = objHospEmpanelRehab1BO.neuro_log_therband;
    //                dr2HospEmp["neuro_log_dura_foam"] = objHospEmpanelRehab1BO.neuro_log_dura_foam;
    //                dr2HospEmp["neuro_log_edu_water"] = objHospEmpanelRehab1BO.neuro_log_edu_water;
    //                dr2HospEmp["neuro_log_edu_pic"] = objHospEmpanelRehab1BO.neuro_log_edu_pic;
    //                dr2HospEmp["neuro_log_stamp_veg"] = objHospEmpanelRehab1BO.neuro_log_stamp_veg;
    //                dr2HospEmp["neuro_log_stamp_wild"] = objHospEmpanelRehab1BO.neuro_log_stamp_wild;
    //                dr2HospEmp["neuro_log_stamp_transport"] = objHospEmpanelRehab1BO.neuro_log_stamp_transport;
    //                dr2HospEmp["neuro_log_edu_wooden"] = objHospEmpanelRehab1BO.neuro_log_edu_wooden;
    //                dr2HospEmp["neuro_log_grown_plant"] = objHospEmpanelRehab1BO.neuro_log_grown_plant;
    //                dr2HospEmp["neuro_log_foot"] = objHospEmpanelRehab1BO.neuro_log_foot;
    //                dr2HospEmp["neuro_log_lack"] = objHospEmpanelRehab1BO.neuro_log_lack;
    //                dr2HospEmp["neuro_log_footstep"] = objHospEmpanelRehab1BO.neuro_log_footstep;
    //                dr2HospEmp["neuro_log_season"] = objHospEmpanelRehab1BO.neuro_log_season;

    //                dr2HospEmp["neuro_log_pro_wedg"] = objHospEmpanelRehab1BO.neuro_log_pro_wedg;
    //                dr2HospEmp["neuro_log_stan_frame"] = objHospEmpanelRehab1BO.neuro_log_stan_frame;
    //                dr2HospEmp["neuro_log_recip"] = objHospEmpanelRehab1BO.neuro_log_recip;
    //                dr2HospEmp["neuro_log_elbow_crut"] = objHospEmpanelRehab1BO.neuro_log_elbow_crut;
    //                dr2HospEmp["neuro_log_bean_bag"] = objHospEmpanelRehab1BO.neuro_log_bean_bag;
    //                dr2HospEmp["neuro_log_adl_train_door"] = objHospEmpanelRehab1BO.neuro_log_adl_train_door;
    //                dr2HospEmp["neuro_log_dress_frame"] = objHospEmpanelRehab1BO.neuro_log_dress_frame;
    //                dr2HospEmp["neuro_log_cloth_clip"] = objHospEmpanelRehab1BO.neuro_log_cloth_clip;
    //                dr2HospEmp["neuro_log_gar_diff"] = objHospEmpanelRehab1BO.neuro_log_gar_diff;
    //                dr2HospEmp["neuro_log_rock_bottom"] = objHospEmpanelRehab1BO.neuro_log_rock_bottom;
    //                dr2HospEmp["neuro_log_pen_hold"] = objHospEmpanelRehab1BO.neuro_log_pen_hold;
    //                dr2HospEmp["neuro_log_plate"] = objHospEmpanelRehab1BO.neuro_log_plate;
    //                dr2HospEmp["neuro_log_peg"] = objHospEmpanelRehab1BO.neuro_log_peg;
    //                dr2HospEmp["neuro_log_clay"] = objHospEmpanelRehab1BO.neuro_log_clay;
    //                dr2HospEmp["neuro_log_coin"] = objHospEmpanelRehab1BO.neuro_log_coin;
    //                dr2HospEmp["neuro_log_hand_exce"] = objHospEmpanelRehab1BO.neuro_log_hand_exce;
    //                dr2HospEmp["neuro_log_mag_peg"] = objHospEmpanelRehab1BO.neuro_log_mag_peg;
    //                dr2HospEmp["neuro_log_cont_pass"] = objHospEmpanelRehab1BO.neuro_log_cont_pass;
    //                dr2HospEmp["neuro_log_fin_ext"] = objHospEmpanelRehab1BO.neuro_log_fin_ext;
    //                dr2HospEmp["neuro_log_ball"] = objHospEmpanelRehab1BO.neuro_log_ball;
    //                dr2HospEmp["neuro_log_brd_50"] = objHospEmpanelRehab1BO.neuro_log_brd_50;
    //                dr2HospEmp["neuro_log_spl_6col"] = objHospEmpanelRehab1BO.neuro_log_spl_6col;
    //                dr2HospEmp["neuro_log_flash"] = objHospEmpanelRehab1BO.neuro_log_flash;
    //                dr2HospEmp["neuro_log_clk_frame"] = objHospEmpanelRehab1BO.neuro_log_clk_frame;
    //                dr2HospEmp["neuro_log_stamp_frt"] = objHospEmpanelRehab1BO.neuro_log_stamp_frt;
    //                dr2HospEmp["neuro_log_stamp_dom"] = objHospEmpanelRehab1BO.neuro_log_stamp_dom;
    //                dr2HospEmp["neuro_log_wood_num"] = objHospEmpanelRehab1BO.neuro_log_wood_num;
    //                dr2HospEmp["neuro_log_day_brid"] = objHospEmpanelRehab1BO.neuro_log_day_brid;
    //                dr2HospEmp["neuro_log_hadprnt"] = objHospEmpanelRehab1BO.neuro_log_hadprnt;
    //                dr2HospEmp["neuro_log_odd"] = objHospEmpanelRehab1BO.neuro_log_odd;
    //                dr2HospEmp["neuro_log_daily_kit"] = objHospEmpanelRehab1BO.neuro_log_daily_kit;
    //                dr2HospEmp["neuro_log_fest_stry"] = objHospEmpanelRehab1BO.neuro_log_fest_stry;

    //                dr2HospEmp["IntllDis_wood_59_20"] = objHospEmpanelRehab1BO.IntllDis_wood_59_20;
    //                dr2HospEmp["IntllDis_spl_des_6"] = objHospEmpanelRehab1BO.IntllDis_spl_des_6;
    //                dr2HospEmp["IntllDis_1flash"] = objHospEmpanelRehab1BO.IntllDis_1flash;
    //                dr2HospEmp["IntllDis_clk_face"] = objHospEmpanelRehab1BO.IntllDis_clk_face;
    //                dr2HospEmp["IntllDis_stamp_frt"] = objHospEmpanelRehab1BO.IntllDis_stamp_frt;
    //                dr2HospEmp["IntllDis_stamp_dom"] = objHospEmpanelRehab1BO.IntllDis_stamp_dom;
    //                dr2HospEmp["IntllDis_wood_num"] = objHospEmpanelRehab1BO.IntllDis_wood_num;
    //                dr2HospEmp["IntllDis_daybride"] = objHospEmpanelRehab1BO.IntllDis_daybride;
    //                dr2HospEmp["IntllDis_hndprnt"] = objHospEmpanelRehab1BO.IntllDis_hndprnt;
    //                dr2HospEmp["IntllDis_odd_even"] = objHospEmpanelRehab1BO.IntllDis_odd_even;
    //                dr2HospEmp["IntllDis_foot_20_shape"] = objHospEmpanelRehab1BO.IntllDis_foot_20_shape;
    //                dr2HospEmp["IntllDis_wear"] = objHospEmpanelRehab1BO.IntllDis_wear;
    //                dr2HospEmp["IntllDis_25word"] = objHospEmpanelRehab1BO.IntllDis_25word;
    //                dr2HospEmp["IntllDis_daily"] = objHospEmpanelRehab1BO.IntllDis_daily;
    //                dr2HospEmp["IntllDis_filp_chrt"] = objHospEmpanelRehab1BO.IntllDis_filp_chrt;
    //                dr2HospEmp["IntllDis_manul"] = objHospEmpanelRehab1BO.IntllDis_manul;
    //                dr2HospEmp["IntllDis_grade"] = objHospEmpanelRehab1BO.IntllDis_grade;
    //                dr2HospEmp["IntllDis_tech_learn"] = objHospEmpanelRehab1BO.IntllDis_tech_learn;
    //                dr2HospEmp["IntllDis_grade_level"] = objHospEmpanelRehab1BO.IntllDis_grade_level;
    //                dr2HospEmp["IntllDis_fun_asse"] = objHospEmpanelRehab1BO.IntllDis_fun_asse;
    //                dr2HospEmp["IntllDis_develp_screen"] = objHospEmpanelRehab1BO.IntllDis_develp_screen;
    //                dr2HospEmp["IntllDis_ind_scale"] = objHospEmpanelRehab1BO.IntllDis_ind_scale;

    //                dr2HospEmp["IntllDis_edu_water"] = objHospEmpanelRehab1BO.IntllDis_edu_water;
    //                dr2HospEmp["IntllDis_edu_pic"] = objHospEmpanelRehab1BO.IntllDis_edu_pic;
    //                dr2HospEmp["IntllDis_stamp_veg"] = objHospEmpanelRehab1BO.IntllDis_stamp_veg;
    //                dr2HospEmp["IntllDis_stamp_wild"] = objHospEmpanelRehab1BO.IntllDis_stamp_wild;
    //                dr2HospEmp["IntllDis_stamp_trans"] = objHospEmpanelRehab1BO.IntllDis_stamp_trans;
    //                dr2HospEmp["IntllDis_edu_wood"] = objHospEmpanelRehab1BO.IntllDis_edu_wood;
    //                dr2HospEmp["IntllDis_grw_plant"] = objHospEmpanelRehab1BO.IntllDis_grw_plant;
    //                dr2HospEmp["IntllDis_foot_11_20"] = objHospEmpanelRehab1BO.IntllDis_foot_11_20;
    //                dr2HospEmp["IntllDis_lack_3"] = objHospEmpanelRehab1BO.IntllDis_lack_3;
    //                dr2HospEmp["IntllDis_fest_sqz"] = objHospEmpanelRehab1BO.IntllDis_fest_sqz;
    //                dr2HospEmp["IntllDis_25_pic"] = objHospEmpanelRehab1BO.IntllDis_25_pic;
    //                dr2HospEmp["IntllDis_25_word"] = objHospEmpanelRehab1BO.IntllDis_25_word;
    //                dr2HospEmp["IntllDis_mod_chair"] = objHospEmpanelRehab1BO.IntllDis_mod_chair;
    //                dr2HospEmp["IntllDis_wordbook"] = objHospEmpanelRehab1BO.IntllDis_wordbook;
    //                dr2HospEmp["IntllDis_stick"] = objHospEmpanelRehab1BO.IntllDis_stick;
    //                dr2HospEmp["IntllDis_geo_shape"] = objHospEmpanelRehab1BO.IntllDis_geo_shape;
    //                dr2HospEmp["IntllDis_cai"] = objHospEmpanelRehab1BO.IntllDis_cai;
    //                dr2HospEmp["IntllDis_GLAD"] = objHospEmpanelRehab1BO.IntllDis_GLAD;
    //                dr2HospEmp["IntllDis_MISIC"] = objHospEmpanelRehab1BO.IntllDis_MISIC;
    //                dr2HospEmp["IntllDis_VSMS"] = objHospEmpanelRehab1BO.IntllDis_VSMS;
    //                dr2HospEmp["IntllDis_CARS"] = objHospEmpanelRehab1BO.IntllDis_CARS;
    //                dt2HospEmp.Rows.Add(dr2HospEmp);

    //                #endregion

    //                DataTable dt2 = new DataTable();
    //                objRehabilitationDetails.InsertRehabdetails2(dt2HospEmp, refno, hid);

    //                #region Table play & CMCHIS
    //                DataTable dt3HospEmp = new DataTable();
    //                dt3HospEmp.Columns.Add("ply_area_out");
    //                dt3HospEmp.Columns.Add("ply_area_slid");
    //                dt3HospEmp.Columns.Add("ply_area_tunn");
    //                dt3HospEmp.Columns.Add("ply_area_othr_toy");
    //                dt3HospEmp.Columns.Add("ply_area_wall_mount");
    //                dt3HospEmp.Columns.Add("ply_area_wall_test");
    //                dt3HospEmp.Columns.Add("ply_area_diff_sund");
    //                dt3HospEmp.Columns.Add("ply_area_crawl");
    //                dt3HospEmp.Columns.Add("ply_area_floor");
    //                dt3HospEmp.Columns.Add("ply_area_magic");
    //                dt3HospEmp.Columns.Add("ply_area_skit");
    //                dt3HospEmp.Columns.Add("ply_area_swig");
    //                dt3HospEmp.Columns.Add("ply_area_see");
    //                dt3HospEmp.Columns.Add("ply_area_tric");
    //                dt3HospEmp.Columns.Add("ply_area_ply_indoor");
    //                dt3HospEmp.Columns.Add("ply_area_wall_color");
    //                dt3HospEmp.Columns.Add("ply_area_abacus");
    //                dt3HospEmp.Columns.Add("ply_area_ball_pool");
    //                dt3HospEmp.Columns.Add("ply_area_stand_frame");
    //                dt3HospEmp.Columns.Add("ply_area_kid_tricy");
    //                dt3HospEmp.Columns.Add("ply_area_inter_lock");
    //                dt3HospEmp.Columns.Add("ply_area_facemask");

    //                dt3HospEmp.Columns.Add("cmchis_empan_desk");
    //                dt3HospEmp.Columns.Add("cmchis_empan_scan");
    //                dt3HospEmp.Columns.Add("cmchis_empan_station");
    //                dt3HospEmp.Columns.Add("cmchis_empan_poll_cer");
    //                dt3HospEmp.Columns.Add("cmchis_empan_othr_stat");
    //                dt3HospEmp.Columns.Add("cmchis_empan_comp_int");
    //                dt3HospEmp.Columns.Add("cmchis_empan_bio_device");
    //                dt3HospEmp.Columns.Add("cmchis_empan_bulid_plan");
    //                dt3HospEmp.Columns.Add("cmchis_empan_lift");

    //                DataRow dr3HospEmp = dt3HospEmp.NewRow();
    //                dr3HospEmp["ply_area_out"] = objHospEmpanelRehab3BO.ply_area_out;
    //                dr3HospEmp["ply_area_slid"] = objHospEmpanelRehab3BO.ply_area_slid;
    //                dr3HospEmp["ply_area_tunn"] = objHospEmpanelRehab3BO.ply_area_tunn;
    //                dr3HospEmp["ply_area_othr_toy"] = objHospEmpanelRehab3BO.ply_area_othr_toy;
    //                dr3HospEmp["ply_area_wall_mount"] = objHospEmpanelRehab3BO.ply_area_wall_mount;
    //                dr3HospEmp["ply_area_wall_test"] = objHospEmpanelRehab3BO.ply_area_wall_test;
    //                dr3HospEmp["ply_area_diff_sund"] = objHospEmpanelRehab3BO.ply_area_diff_sund;
    //                dr3HospEmp["ply_area_crawl"] = objHospEmpanelRehab3BO.ply_area_crawl;
    //                dr3HospEmp["ply_area_floor"] = objHospEmpanelRehab3BO.ply_area_floor;
    //                dr3HospEmp["ply_area_magic"] = objHospEmpanelRehab3BO.ply_area_magic;
    //                dr3HospEmp["ply_area_skit"] = objHospEmpanelRehab3BO.ply_area_skit;
    //                dr3HospEmp["ply_area_swig"] = objHospEmpanelRehab3BO.ply_area_swig;
    //                dr3HospEmp["ply_area_see"] = objHospEmpanelRehab3BO.ply_area_see;
    //                dr3HospEmp["ply_area_tric"] = objHospEmpanelRehab3BO.ply_area_tric;
    //                dr3HospEmp["ply_area_ply_indoor"] = objHospEmpanelRehab3BO.ply_area_ply_indoor;
    //                dr3HospEmp["ply_area_wall_color"] = objHospEmpanelRehab3BO.ply_area_wall_color;
    //                dr3HospEmp["ply_area_abacus"] = objHospEmpanelRehab3BO.ply_area_abacus;
    //                dr3HospEmp["ply_area_ball_pool"] = objHospEmpanelRehab3BO.ply_area_ball_pool;
    //                dr3HospEmp["ply_area_stand_frame"] = objHospEmpanelRehab3BO.ply_area_stand_frame;
    //                dr3HospEmp["ply_area_kid_tricy"] = objHospEmpanelRehab3BO.ply_area_kid_tricy;
    //                dr3HospEmp["ply_area_inter_lock"] = objHospEmpanelRehab3BO.ply_area_inter_lock;
    //                dr3HospEmp["ply_area_facemask"] = objHospEmpanelRehab3BO.ply_area_facemask;

    //                dr3HospEmp["cmchis_empan_desk"] = objHospEmpanelRehab3BO.cmchis_empan_desk;
    //                dr3HospEmp["cmchis_empan_scan"] = objHospEmpanelRehab3BO.cmchis_empan_scan;
    //                dr3HospEmp["cmchis_empan_station"] = objHospEmpanelRehab3BO.cmchis_empan_station;
    //                dr3HospEmp["cmchis_empan_poll_cer"] = objHospEmpanelRehab3BO.cmchis_empan_poll_cer;
    //                dr3HospEmp["cmchis_empan_othr_stat"] = objHospEmpanelRehab3BO.cmchis_empan_othr_stat;
    //                dr3HospEmp["cmchis_empan_comp_int"] = objHospEmpanelRehab3BO.cmchis_empan_comp_int;
    //                dr3HospEmp["cmchis_empan_bio_device"] = objHospEmpanelRehab3BO.cmchis_empan_bio_device;
    //                dr3HospEmp["cmchis_empan_bulid_plan"] = objHospEmpanelRehab3BO.cmchis_empan_bulid_plan;
    //                dr3HospEmp["cmchis_empan_lift"] = objHospEmpanelRehab3BO.cmchis_empan_lift;
    //                dt3HospEmp.Rows.Add(dr3HospEmp);


    //                #endregion

    //                DataTable dt3 = new DataTable();
    //                objRehabilitationDetails.InsertRehabdetails3(dt3HospEmp, refno, hid);

    //                //Response.Redirect(QueryStringModule.Encrypt("Stage4.aspx?refno=" + ViewState["REFNO"].ToString()));
    //                ClearDetails();
    //                ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=5") + "'; </script>");
    //            }
    //        }
    //        else
    //        {
    //            //Response.Redirect(QueryStringModule.Encrypt("Stage4.aspx?refno=" + ViewState["REFNO"].ToString()));
    //            ClearDetails();
    //            ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=5") + "'; </script>");
    //        }
    //    }
    //    catch (ThreadAbortException ex)
    //    {
    //    }
    //    catch (HttpException ex)
    //    {

    //        divmessage.Attributes.Add("class", "alert alert-danger"); lblmsg.Text = Err_Text;
    //        appErr.Err_Log_Write("BtnSave_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
    //    }
    //    catch (Exception ex)
    //    {

    //        divmessage.Attributes.Add("class", "alert alert-danger"); lblmsg.Text = Err_Text;
    //        appErr.Err_Log_Write("BtnSave_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
    //    }
    //}

    //private bool FinalValidation()
    //{
    //    #region ELIGIBILITY
    //    if (string.IsNullOrEmpty(RadioButtonList2.SelectedValue))
    //    {
    //        lblmsg.Text = "Please Select Society/ NGO/Trust/PWD/DDWAO.";
    //        RadioButtonList2.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList2.SelectedValue == "Y")
    //    {
    //        if ((fileupload1.PostedFile != null && fileupload1.PostedFile.FileName.Length == 0) && lblfileupload1.Text == "")
    //        {
    //            if (Session["fileupload1"] == null)
    //            {
    //                lblmsg.Text = "Please Upload Society/ NGO/Trust/PWD/DDWAO file.";
    //                fileupload1.Focus();
    //                return false;
    //            }
    //        }
    //    }
    //    if (string.IsNullOrEmpty(RadioButtonList3.SelectedValue))
    //    {
    //        lblmsg.Text = "Please Select Centre should be recommended by Department of Rehabilitation.";
    //        RadioButtonList3.Focus();
    //        return false;
    //    }

    //    if (RadioButtonList3.SelectedValue == "Y")
    //    {
    //        if ((fileupload2.PostedFile != null && fileupload2.PostedFile.FileName.Length == 0) && lblfileupload2.Text == "")
    //        {
    //            if (Session["fileupload2"] == null)
    //            {
    //                lblmsg.Text = "Please Upload Centre should be recommended by Department of Rehabilitation file.";
    //                fileupload2.Focus();
    //                return false;
    //            }
    //        }
    //    }
    //    if (RadioButtonList4.SelectedValue == "Y")
    //    {
    //        if ((fileupload3.PostedFile != null && fileupload3.PostedFile.FileName.Length == 0) && lblfileupload3.Text == "")
    //        {
    //            if (Session["fileupload3"] == null)
    //            {
    //                lblmsg.Text = "Please Upload Minimum 5 years’ experience in specific domain of rehabilitation file.";
    //                fileupload3.Focus();
    //                return false;
    //            }
    //        }
    //    }
    //    #endregion

    //    #region DOCUMENTS FOR ELIGIBILITY
    //    if (RadioButtonList5.SelectedValue == "Y")
    //    {
    //        if ((fileupload4.PostedFile != null && fileupload4.PostedFile.FileName.Length == 0) && lblfileupload4.Text == "")
    //        {
    //            if (Session["fileupload4"] == null)
    //            {
    //                lblmsg.Text = "Please Upload Society registration/renewal 80G/12A file.";
    //                fileupload4.Focus();
    //                return false;
    //            }
    //        }
    //    }

    //    if (RadioButtonList9.SelectedValue == "Y")
    //    {
    //        if ((fileupload5.PostedFile != null && fileupload5.PostedFile.FileName.Length == 0) && lblfileupload5.Text == "")
    //        {
    //            if (Session["fileupload5"] == null)
    //            {
    //                lblmsg.Text = "Please Upload List of beneficiaries file.";
    //                fileupload5.Focus();
    //                return false;
    //            }
    //        }
    //    }
    //    if (RadioButtonList6.SelectedValue == "Y")
    //    {
    //        if ((fileupload6.PostedFile != null && fileupload6.PostedFile.FileName.Length == 0) && lblfileupload6.Text == "")
    //        {
    //            if (Session["fileupload6"] == null)
    //            {
    //                lblmsg.Text = "Please Upload Annual report file.";
    //                fileupload6.Focus();
    //                return false;
    //            }
    //        }
    //    }
    //    if (RadioButtonList7.SelectedValue == "Y")
    //    {
    //        if ((fileupload7.PostedFile != null && fileupload7.PostedFile.FileName.Length == 0) && lblfileupload7.Text == "")
    //        {
    //            if (Session["fileupload7"] == null)
    //            {
    //                lblmsg.Text = "Please Upload Details of infrastructure file.";
    //                fileupload7.Focus();
    //                return false;
    //            }
    //        }
    //    }
    //    if (RadioButtonList13.SelectedValue == "Y")
    //    {
    //        if ((fileupload8.PostedFile != null && fileupload8.PostedFile.FileName.Length == 0) && lblfileupload8.Text == "")
    //        {
    //            if (Session["fileupload8"] == null)
    //            {
    //                lblmsg.Text = "Please Upload Details of staff / professionals file.";
    //                fileupload8.Focus();
    //                return false;
    //            }
    //        }
    //    }
    //    #endregion

    //    #region Infrastructure Requirements

    //    if (RadioButtonList10.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList10.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList11.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList11.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList12.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList12.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList14.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList14.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList15.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList15.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList16.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList16.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList17.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList17.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList18.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList18.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList19.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList19.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList20.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList20.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList21.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList21.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList22.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList22.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList23.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList23.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList24.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList24.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList25.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList25.Focus();
    //        return false;
    //    }
    //     if (RadioButtonList26.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList26.Focus();
    //        return false;
    //    }
    //      if (RadioButtonList26.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList26.Focus();
    //        return false;
    //    }
    //    if (RadioButtonList27.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList27.Focus();
    //        return false;
    //    }
    //     if (RadioButtonList28.SelectedValue != null)
    //    {
    //        lblmsg.Text = "Please Select Entry, Reception and waiting area.";
    //        RadioButtonList28.Focus();
    //        return false;
    //    }



    //    #endregion


    //    return true;
    //}


    private bool FinalValidation()
    {
        #region ELIGIBILITY

        if (string.IsNullOrEmpty(RadioButtonList2.SelectedValue))
        {
            lblmsg.Text = "Please select Society/ NGO/Trust/PWD/DDWAO.";
            RadioButtonList2.Focus();
            return false;
        }

        if (RadioButtonList2.SelectedValue == "Y" && string.IsNullOrEmpty(fileupload1.FileName) && string.IsNullOrEmpty(lblfileupload1.Text) && Session["fileupload1"] == null)
        {
            lblmsg.Text = "Please upload Society/ NGO/Trust/PWD/DDWAO file.";
            fileupload1.Focus();
            return false;
        }

        if (string.IsNullOrEmpty(RadioButtonList3.SelectedValue))
        {
            lblmsg.Text = "Please select if centre is recommended by Department of Rehabilitation.";
            RadioButtonList3.Focus();
            return false;
        }
        if (RadioButtonList3.SelectedValue == "Y" && string.IsNullOrEmpty(fileupload2.FileName) && string.IsNullOrEmpty(lblfileupload2.Text) && Session["fileupload2"] == null)
        {
            lblmsg.Text = "Please upload recommendation file from Department of Rehabilitation.";
            fileupload2.Focus();
            return false;
        }
        if (string.IsNullOrEmpty(RadioButtonList4.SelectedValue))
        {
            lblmsg.Text = "Please select Minimum 5 years’ experience in specific domain of rehabilitation .";
            RadioButtonList4.Focus();
            return false;
        }
        if (RadioButtonList4.SelectedValue == "Y" && string.IsNullOrEmpty(fileupload3.FileName) && string.IsNullOrEmpty(lblfileupload3.Text) && Session["fileupload3"] == null)
        {
            lblmsg.Text = "Please upload experience certificate (minimum 5 years).";
            fileupload3.Focus();
            return false;
        }

        #endregion

        #region DOCUMENTS FOR ELIGIBILITY

        if (RadioButtonList5.SelectedValue == "Y" && string.IsNullOrEmpty(fileupload4.FileName) && string.IsNullOrEmpty(lblfileupload4.Text) && Session["fileupload4"] == null)
        {
            lblmsg.Text = "Please upload Society registration/renewal 80G/12A file.";
            fileupload4.Focus();
            return false;
        }

        if (RadioButtonList9.SelectedValue == "Y" && string.IsNullOrEmpty(fileupload5.FileName) && string.IsNullOrEmpty(lblfileupload5.Text) && Session["fileupload5"] == null)
        {
            lblmsg.Text = "Please upload list of beneficiaries.";
            fileupload5.Focus();
            return false;
        }

        if (RadioButtonList6.SelectedValue == "Y" && string.IsNullOrEmpty(fileupload6.FileName) && string.IsNullOrEmpty(lblfileupload6.Text) && Session["fileupload6"] == null)
        {
            lblmsg.Text = "Please upload annual report.";
            fileupload6.Focus();
            return false;
        }

        if (RadioButtonList7.SelectedValue == "Y" && string.IsNullOrEmpty(fileupload7.FileName) && string.IsNullOrEmpty(lblfileupload7.Text) && Session["fileupload7"] == null)
        {
            lblmsg.Text = "Please upload infrastructure details.";
            fileupload7.Focus();
            return false;
        }

        if (RadioButtonList13.SelectedValue == "Y" && string.IsNullOrEmpty(fileupload8.FileName) && string.IsNullOrEmpty(lblfileupload8.Text) && Session["fileupload8"] == null)
        {
            lblmsg.Text = "Please upload staff/professionals details.";
            fileupload8.Focus();
            return false;
        }

        #endregion

        #region INFRASTRUCTURE REQUIREMENTS

        var infraRadioButtons = new[]
        {
        new { Rbl = RadioButtonList10, Message = "Please select Entry, Reception and Waiting Area." },
        new { Rbl = RadioButtonList11, Message = "Please select Accessibility and Toilet Facilities." },
        new { Rbl = RadioButtonList12, Message = "Please select Therapy Room availability." },
        new { Rbl = RadioButtonList14, Message = "Please select Vocational Training Area." },
        new { Rbl = RadioButtonList15, Message = "Please select Staff Room availability." },
        new { Rbl = RadioButtonList16, Message = "Please select Counseling Room availability." },
        new { Rbl = RadioButtonList17, Message = "Please select Sensory Integration Setup." },
        new { Rbl = RadioButtonList18, Message = "Please select Mobility Aids Facility." },
        new { Rbl = RadioButtonList19, Message = "Please select Drinking Water Facility." },
        new { Rbl = RadioButtonList20, Message = "Please select Power Backup Facility." },
        new { Rbl = RadioButtonList21, Message = "Please select CCTV Surveillance Facility." },
        new { Rbl = RadioButtonList22, Message = "Please select Internet Facility." },
        new { Rbl = RadioButtonList23, Message = "Please select Fire Safety Compliance." },
        new { Rbl = RadioButtonList24, Message = "Please select Library/Resource Material." },
        new { Rbl = RadioButtonList25, Message = "Please select Recreational Area." },
        new { Rbl = RadioButtonList26, Message = "Please select First Aid Room." },
        new { Rbl = RadioButtonList27, Message = "Please select Emergency Exit Signage." },
        new { Rbl = RadioButtonList28, Message = "Please select Cleanliness & Hygiene." },
    };

        foreach (var infra in infraRadioButtons)
        {
            if (string.IsNullOrEmpty(infra.Rbl.SelectedValue))
            {
                lblmsg.Text = infra.Message;
                infra.Rbl.Focus();
                return false;
            }
        }

        #endregion

        return true;

    }

    //Vicky
    private void ClearDetails()
    {
        if (Session["fileupload1"] != null)
        {
            Session.Remove("fileupload1");
            lbl_fileupload1.Text = "";
        }
        if (Session["fileupload2"] != null)
        {
            Session.Remove("fileupload2");
            lbl_fileupload2.Text = "";
        }
        if (Session["fileupload3"] != null)
        {
            Session.Remove("fileupload3");
            lbl_fileupload3.Text = "";
        }
        if (Session["fileupload4"] != null)
        {
            Session.Remove("fileupload4");
            lbl_fileupload4.Text = "";
        }
        if (Session["fileupload5"] != null)
        {
            Session.Remove("fileupload5");
            lbl_fileupload5.Text = "";
        }
        if (Session["fileupload6"] != null)
        {
            Session.Remove("fileupload6");
            lbl_fileupload6.Text = "";
        }
        if (Session["fileupload7"] != null)
        {
            Session.Remove("fileupload7");
            lbl_fileupload7.Text = "";
        }
        if (Session["fileupload8"] != null)
        {
            Session.Remove("fileupload8");
            lbl_fileupload8.Text = "";
        }
    }

    public void GetCurrentStatus(String strRefId, string strHid)
    {
        objRehabilitationDetails = new HEM_Model();
        try
        {
            objRehabilitationDetails.GetCurrentStatus(strRefId, strHid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void GetRehabilitationData(String strRefId, String strHid)
    {
        DataTable dtTable = null;
        dtTable = new DataTable();
        dtTable = objRehabilitationDetails.GetRehabilitationData(strRefId, strHid);
        if (dtTable.Rows.Count > 0)
        {
            DataRow dr = dtTable.Rows[0];
            RadioButtonList1.SelectedValue = "Y";
            RadioButtonList2.SelectedValue = dr["Elig_Society_NGO"].ToString().Trim();
            RadioButtonList3.SelectedValue = dr["Elig_Dept_Rehab"].ToString().Trim();
            RadioButtonList4.SelectedValue = dr["Elig_expe_specf_domain"].ToString().Trim();

            //lbl_fileupload1.Text = dr["fileupload1"].ToString().Trim();
            lblfileupload1.Text = dr["fileupload1"].ToString().Trim(); 

            //lbl_fileupload2.Text = dr["fileupload2"].ToString().Trim();
            lblfileupload2.Text = dr["fileupload2"].ToString().Trim();

            //lbl_fileupload3.Text = dr["fileupload3"].ToString().Trim();
            lblfileupload3.Text = dr["fileupload3"].ToString().Trim();


            RadioButtonList5.SelectedValue = dr["DocElig_Society_8A"].ToString().Trim();
            RadioButtonList9.SelectedValue = dr["DocElig_list_benf"].ToString().Trim();
            RadioButtonList6.SelectedValue = dr["DocElig_anna_report"].ToString().Trim();
            RadioButtonList7.SelectedValue = dr["DocElig_Det_Infra"].ToString().Trim();
            RadioButtonList13.SelectedValue = dr["DocElig_Det_Staff"].ToString().Trim();

           // lbl_fileupload4.Text = dr["fileupload4"].ToString().Trim();
            lblfileupload4.Text =  dr["fileupload4"].ToString().Trim();

           // lbl_fileupload5.Text = dr["fileupload5"].ToString().Trim();
            lblfileupload5.Text =  dr["fileupload5"].ToString().Trim();

          //  lbl_fileupload6.Text = dr["fileupload6"].ToString().Trim();
            lblfileupload6.Text =  dr["fileupload6"].ToString().Trim();

         //   lbl_fileupload7.Text = dr["fileupload7"].ToString().Trim();
            lblfileupload7.Text =  dr["fileupload7"].ToString().Trim();

           // lbl_fileupload8.Text = dr["fileupload8"].ToString().Trim();
            lblfileupload8.Text =  dr["fileupload8"].ToString().Trim();

            RadioButtonList10.SelectedValue = dr["InfraReq_En_Wait"].ToString().Trim();
            RadioButtonList11.SelectedValue = dr["InfraReq_Sep_Therapy"].ToString().Trim();
            RadioButtonList12.SelectedValue = dr["InfraReq_Psy_Assess"].ToString().Trim();
            RadioButtonList14.SelectedValue = dr["InfraReq_Age_Chair"].ToString().Trim();
            RadioButtonList15.SelectedValue = dr["InfraReq_Child_Frd"].ToString().Trim();
            RadioButtonList16.SelectedValue = dr["InfraReq_Cupboards"].ToString().Trim();
            RadioButtonList17.SelectedValue = dr["InfraReq_Dis_Brd"].ToString().Trim();   
            RadioButtonList18.SelectedValue = dr["InfraReq_Flooring"].ToString().Trim();
            RadioButtonList19.SelectedValue = dr["InfraReq_Gender_Specf"].ToString().Trim();
            RadioButtonList20.SelectedValue = dr["InfraReq_Height"].ToString().Trim();
            RadioButtonList21.SelectedValue = dr["InfraReq_Ply_Area"].ToString().Trim();
            RadioButtonList22.SelectedValue = dr["InfraReq_Racks"].ToString().Trim();
            RadioButtonList23.SelectedValue = dr["InfraReq_Ramp"].ToString().Trim();
            RadioButtonList24.SelectedValue = dr["InfraReq_Signages"].ToString().Trim();
            RadioButtonList25.SelectedValue = dr["InfraReq_speak_sys"].ToString().Trim();
            RadioButtonList26.SelectedValue = dr["InfraReq_Water"].ToString().Trim();
            RadioButtonList27.SelectedValue = dr["InfraReq_Fir_Safe"].ToString().Trim();
            RadioButtonList28.SelectedValue = dr["InfraReq_Recent_Fire"].ToString().Trim();

            RadioButtonList29.SelectedValue = dr["Reh_Staf_MD_PMR"].ToString().Trim();
            RadioButtonList30.SelectedValue = dr["Reh_Staf_physio"].ToString().Trim();
            RadioButtonList31.SelectedValue = dr["Reh_Staf_Occup"].ToString().Trim();
            RadioButtonList32.SelectedValue = dr["Reh_Staf_speech_lang"].ToString().Trim();
            RadioButtonList33.SelectedValue = dr["Reh_Staf_spl_edu"].ToString().Trim();
            RadioButtonList34.SelectedValue = dr["Reh_Staf_vocat"].ToString().Trim();
            RadioButtonList35.SelectedValue = dr["Reh_Staf_Med_Doc"].ToString().Trim();
            RadioButtonList36.SelectedValue = dr["Reh_Staf_Paedi"].ToString().Trim();
            RadioButtonList37.SelectedValue = dr["Reh_Staf_Neuro"].ToString().Trim();

            RadioButtonList38.SelectedValue = dr["Othe_Staf_un_Head"].ToString().Trim();
            RadioButtonList39.SelectedValue = dr["Othe_Staf_Soc_Wrk"].ToString().Trim();
            RadioButtonList40.SelectedValue = dr["Othe_Staf_clr_Staf"].ToString().Trim();
            RadioButtonList41.SelectedValue = dr["Othe_Staf_HusKeep"].ToString().Trim();
            RadioButtonList42.SelectedValue = dr["Othe_Staf_securt"].ToString().Trim();

            RadioButtonList43.SelectedValue = dr["Occ_Ther_Thr_Ball"].ToString().Trim();
            RadioButtonList45.SelectedValue = dr["Occ_Ther_Bol_2f"].ToString().Trim();
            RadioButtonList47.SelectedValue = dr["Occ_Ther_prone"].ToString().Trim();
            RadioButtonList49.SelectedValue = dr["Occ_Ther_kaye"].ToString().Trim();
            RadioButtonList51.SelectedValue = dr["Occ_Ther_bol_swg"].ToString().Trim();
            RadioButtonList53.SelectedValue = dr["Occ_Ther_splint"].ToString().Trim();
            RadioButtonList55.SelectedValue = dr["Occ_Ther_cut_out"].ToString().Trim();
            RadioButtonList57.SelectedValue = dr["Occ_Ther_squ_toy"].ToString().Trim();
            RadioButtonList59.SelectedValue = dr["Occ_Ther_sft_toy"].ToString().Trim();
            RadioButtonList61.SelectedValue = dr["Occ_Ther_peg_brd"].ToString().Trim();
            RadioButtonList63.SelectedValue = dr["Occ_Ther_gait"].ToString().Trim();
            RadioButtonList65.SelectedValue = dr["Occ_Ther_plast_sp"].ToString().Trim();
            RadioButtonList67.SelectedValue = dr["Occ_Ther_stain_steel"].ToString().Trim();
            RadioButtonList69.SelectedValue = dr["Occ_Ther_led_lght"].ToString().Trim();
            RadioButtonList71.SelectedValue = dr["Occ_Ther_row_mach"].ToString().Trim();
            RadioButtonList73.SelectedValue = dr["Occ_Ther_shld_wheel"].ToString().Trim();
            RadioButtonList75.SelectedValue = dr["Occ_Ther_cer_pal"].ToString().Trim();
            RadioButtonList77.SelectedValue = dr["Occ_Ther_multi_act"].ToString().Trim();
            RadioButtonList79.SelectedValue = dr["Occ_Ther_adl_brd_lock"].ToString().Trim();
            RadioButtonList81.SelectedValue = dr["Occ_Ther_grip_ex"].ToString().Trim();
            RadioButtonList83.SelectedValue = dr["Occ_Ther_pronat"].ToString().Trim();
            RadioButtonList85.SelectedValue = dr["Occ_Ther_ank_exce"].ToString().Trim();
            RadioButtonList87.SelectedValue = dr["Occ_Ther_post_trn"].ToString().Trim();
            RadioButtonList89.SelectedValue = dr["Occ_Ther_wrt_roll"].ToString().Trim();
            RadioButtonList44.SelectedValue = dr["Occ_Ther_ther_6f"].ToString().Trim();
            RadioButtonList46.SelectedValue = dr["Occ_Ther_small_roll"].ToString().Trim();
            RadioButtonList48.SelectedValue = dr["Occ_Ther_bal_brd"].ToString().Trim();
            RadioButtonList50.SelectedValue = dr["Occ_Ther_tramp"].ToString().Trim();
            RadioButtonList52.SelectedValue = dr["Occ_Ther_wood_ben"].ToString().Trim();
            RadioButtonList54.SelectedValue = dr["Occ_Ther_spl_chair"].ToString().Trim();
            RadioButtonList56.SelectedValue = dr["Occ_Ther_small_rat"].ToString().Trim();
            RadioButtonList58.SelectedValue = dr["Occ_Ther_puj_bell"].ToString().Trim();
            RadioButtonList60.SelectedValue = dr["Occ_Ther_thera_put"].ToString().Trim();
            RadioButtonList62.SelectedValue = dr["Occ_Ther_ball_pool"].ToString().Trim();
            RadioButtonList64.SelectedValue = dr["Occ_Ther_thick_hand"].ToString().Trim();
            RadioButtonList66.SelectedValue = dr["Occ_Ther_plst_glss"].ToString().Trim();
            RadioButtonList68.SelectedValue = dr["Occ_Ther_spot_cup"].ToString().Trim();
            RadioButtonList70.SelectedValue = dr["Occ_Ther_bal_beam"].ToString().Trim();
            RadioButtonList72.SelectedValue = dr["Occ_Ther_dex_ther"].ToString().Trim();
            RadioButtonList74.SelectedValue = dr["Occ_Ther_sand_unt"].ToString().Trim();
            RadioButtonList76.SelectedValue = dr["Occ_Ther_corner_chr"].ToString().Trim();
            RadioButtonList78.SelectedValue = dr["Occ_Ther_adl_brd_button"].ToString().Trim();
            RadioButtonList80.SelectedValue = dr["Occ_Ther_gym"].ToString().Trim();
            RadioButtonList82.SelectedValue = dr["Occ_Ther_pyrd"].ToString().Trim();
            RadioButtonList84.SelectedValue = dr["Occ_Ther_rpe_pull"].ToString().Trim();
            RadioButtonList86.SelectedValue = dr["Occ_Ther_med_ball"].ToString().Trim();
            RadioButtonList88.SelectedValue = dr["Occ_Ther_foot_rck"].ToString().Trim();

            RadioButtonList90.SelectedValue = dr["phy_phy_mat"].ToString().Trim();
            RadioButtonList92.SelectedValue = dr["phy_wgt_jack"].ToString().Trim();
            RadioButtonList94.SelectedValue = dr["phy_act_fun"].ToString().Trim();
            RadioButtonList96.SelectedValue = dr["phy_squ_tble"].ToString().Trim();
            RadioButtonList98.SelectedValue = dr["phy_trpd_dex"].ToString().Trim();
            RadioButtonList100.SelectedValue = dr["phy_prll_ball"].ToString().Trim();
            RadioButtonList102.SelectedValue = dr["phy_stand_frm"].ToString().Trim();
            RadioButtonList104.SelectedValue = dr["phy_para_wax"].ToString().Trim();
            RadioButtonList106.SelectedValue = dr["phy_wegt_buff"].ToString().Trim();
            RadioButtonList108.SelectedValue = dr["phy_ladd_over"].ToString().Trim();
            RadioButtonList110.SelectedValue = dr["phy_stat_cy"].ToString().Trim();
            RadioButtonList112.SelectedValue = dr["phy_mar_wheel"].ToString().Trim();
            RadioButtonList114.SelectedValue = dr["phy_bas_exc"].ToString().Trim();
            RadioButtonList116.SelectedValue = dr["phy_wrt_hand"].ToString().Trim();
            RadioButtonList118.SelectedValue = dr["phy_ank_exc"].ToString().Trim();
            RadioButtonList120.SelectedValue = dr["phy_quad_exc"].ToString().Trim();
            RadioButtonList122.SelectedValue = dr["phy_hot_cold"].ToString().Trim();
            RadioButtonList124.SelectedValue = dr["phy_chir_dev"].ToString().Trim();
            RadioButtonList126.SelectedValue = dr["phy_moto_int"].ToString().Trim();
            RadioButtonList128.SelectedValue = dr["phy_int_lcd"].ToString().Trim();
            RadioButtonList130.SelectedValue = dr["phy_ult_lcd"].ToString().Trim();
            RadioButtonList91.SelectedValue = dr["phy_weg_blnk_2kg"].ToString().Trim();
            RadioButtonList93.SelectedValue = dr["phy_small_roll_13_3"].ToString().Trim();
            RadioButtonList95.SelectedValue = dr["phy_vest_swg"].ToString().Trim();
            RadioButtonList97.SelectedValue = dr["phy_stand_table"].ToString().Trim();
            RadioButtonList99.SelectedValue = dr["phy_walk"].ToString().Trim();
            RadioButtonList101.SelectedValue = dr["phy_cere"].ToString().Trim();
            RadioButtonList103.SelectedValue = dr["phy_floor_sit"].ToString().Trim();
            RadioButtonList105.SelectedValue = dr["phy_IR_UVR"].ToString().Trim();
            RadioButtonList107.SelectedValue = dr["phy_mobi_stab"].ToString().Trim();
            RadioButtonList109.SelectedValue = dr["phy_reci_pall"].ToString().Trim();
            RadioButtonList111.SelectedValue = dr["phy_cont_pass"].ToString().Trim();
            RadioButtonList113.SelectedValue = dr["phy_bas_equip"].ToString().Trim();
            RadioButtonList115.SelectedValue = dr["phy_shld_exce"].ToString().Trim();
            RadioButtonList117.SelectedValue = dr["phy_sup_exc"].ToString().Trim();
            RadioButtonList119.SelectedValue = dr["phy_electr_mus"].ToString().Trim();
            RadioButtonList121.SelectedValue = dr["phy_sand_bag"].ToString().Trim();
            RadioButtonList123.SelectedValue = dr["phy_stan_sit"].ToString().Trim();
            RadioButtonList125.SelectedValue = dr["phy_shrt_dial"].ToString().Trim();
            RadioButtonList127.SelectedValue = dr["phy_moist_heat"].ToString().Trim();
            RadioButtonList129.SelectedValue = dr["phy_laser_ther"].ToString().Trim();
            RadioButtonList131.SelectedValue = dr["phy_contrat"].ToString().Trim();

            RadioButtonList132.SelectedValue = dr["Sph_Thry_sph_laug"].ToString().Trim();
            RadioButtonList134.SelectedValue = dr["Sph_Thry_sph_thry_room"].ToString().Trim();
            RadioButtonList136.SelectedValue = dr["Sph_Thry_room_shuld"].ToString().Trim();
            RadioButtonList138.SelectedValue = dr["Sph_Thry_vaghmi"].ToString().Trim();
            RadioButtonList140.SelectedValue = dr["Sph_Thry_spir"].ToString().Trim();
            RadioButtonList142.SelectedValue = dr["Sph_Thry_electro"].ToString().Trim();
            RadioButtonList144.SelectedValue = dr["Sph_Thry_dual_mir"].ToString().Trim();
            RadioButtonList146.SelectedValue = dr["Sph_Thry_aud_mir"].ToString().Trim();
            RadioButtonList148.SelectedValue = dr["Sph_Thry_toys_ess"].ToString().Trim();
            RadioButtonList150.SelectedValue = dr["Sph_Thry_mirror"].ToString().Trim();
            RadioButtonList152.SelectedValue = dr["Sph_Thry_flash_crd"].ToString().Trim();
            RadioButtonList154.SelectedValue = dr["Sph_Thry_toy_mat"].ToString().Trim(); // Common/toy_mat
            RadioButtonList156.SelectedValue = dr["Sph_Thry_fing_pup"].ToString().Trim();
            RadioButtonList158.SelectedValue = dr["Sph_Thry_pret_ply_kit"].ToString().Trim();
            RadioButtonList133.SelectedValue = dr["Sph_Thry_prg_mont"].ToString().Trim();
            RadioButtonList135.SelectedValue = dr["Sph_Thry_room_adq"].ToString().Trim();
            RadioButtonList137.SelectedValue = dr["Sph_Thry_sund_proof"].ToString().Trim();
            RadioButtonList139.SelectedValue = dr["Sph_Thry_syst_anly"].ToString().Trim();
            RadioButtonList141.SelectedValue = dr["Sph_Thry_nasmo"].ToString().Trim();
            RadioButtonList143.SelectedValue = dr["Sph_Thry_pit_pip"].ToString().Trim();
            RadioButtonList145.SelectedValue = dr["Sph_Thry_lar_ther"].ToString().Trim();
            RadioButtonList147.SelectedValue = dr["Sph_Thry_vide_rcrd"].ToString().Trim();
            RadioButtonList149.SelectedValue = dr["Sph_Thry_ton_press"].ToString().Trim();
            RadioButtonList151.SelectedValue = dr["Sph_Thry_torche"].ToString().Trim();
            RadioButtonList153.SelectedValue = dr["Sph_Thry_pic_charts"].ToString().Trim();
            RadioButtonList155.SelectedValue = dr["Sph_Thry_sound_make"].ToString().Trim();
            RadioButtonList157.SelectedValue = dr["Sph_Thry_draw_sund"].ToString().Trim();

            RadioButtonList159.SelectedValue = dr["spl_edu_pin_mirr"].ToString().Trim();
            RadioButtonList160.SelectedValue = dr["spl_edu_led"].ToString().Trim();
            RadioButtonList162.SelectedValue = dr["spl_edu_sund_act"].ToString().Trim();
            RadioButtonList164.SelectedValue = dr["spl_edu_opt_fib"].ToString().Trim();
            RadioButtonList166.SelectedValue = dr["spl_edu_blue_led_150"].ToString().Trim();
            RadioButtonList168.SelectedValue = dr["spl_edu_rotat_drum"].ToString().Trim();
            RadioButtonList170.SelectedValue = dr["spl_edu_chime_frame"].ToString().Trim();
            RadioButtonList172.SelectedValue = dr["spl_edu_bol_swg"].ToString().Trim();
            RadioButtonList8.SelectedValue = dr["spl_edu_tyre_swing"].ToString().Trim();
            RadioButtonList175.SelectedValue = dr["spl_edu_rhy_rock"].ToString().Trim();
            RadioButtonList177.SelectedValue = dr["spl_edu_ball_pool"].ToString().Trim();
            RadioButtonList179.SelectedValue = dr["spl_edu_bean_bag"].ToString().Trim();
            RadioButtonList181.SelectedValue = dr["spl_edu_sim_puzzle"].ToString().Trim();
            RadioButtonList183.SelectedValue = dr["spl_edu_chrt_fizzle"].ToString().Trim();
            RadioButtonList185.SelectedValue = dr["spl_edu_ear_memory"].ToString().Trim();
            RadioButtonList161.SelectedValue = dr["spl_edu_fire_ball"].ToString().Trim();
            RadioButtonList163.SelectedValue = dr["spl_edu_led_bubb"].ToString().Trim();
            RadioButtonList165.SelectedValue = dr["spl_edu_blue_led"].ToString().Trim();
            RadioButtonList167.SelectedValue = dr["spl_edu_bubble_tub"].ToString().Trim();
            RadioButtonList169.SelectedValue = dr["spl_edu_led_bubble"].ToString().Trim();
            RadioButtonList171.SelectedValue = dr["spl_edu_mirror_chime"].ToString().Trim();
            RadioButtonList173.SelectedValue = dr["spl_edu_plat_swing"].ToString().Trim();
            RadioButtonList174.SelectedValue = dr["spl_edu_rope_lad"].ToString().Trim();
            RadioButtonList176.SelectedValue = dr["spl_edu_bal_brds"].ToString().Trim();
            RadioButtonList178.SelectedValue = dr["spl_edu_tune"].ToString().Trim();
            RadioButtonList180.SelectedValue = dr["spl_edu_real_size"].ToString().Trim();
            RadioButtonList182.SelectedValue = dr["spl_edu_build_blck"].ToString().Trim();
            RadioButtonList184.SelectedValue = dr["spl_edu_good_habit"].ToString().Trim();
            RadioButtonList186.SelectedValue = dr["spl_edu_stry_tell"].ToString().Trim();

            RadioButtonList187.SelectedValue = dr["Sen_Intg_sensory_intr"].ToString().Trim();
            RadioButtonList189.SelectedValue = dr["Sen_Intg_wall_mount"].ToString().Trim();
            RadioButtonList191.SelectedValue = dr["Sen_Intg_smell_integr"].ToString().Trim();
            RadioButtonList193.SelectedValue = dr["Sen_Intg_interactive_touch"].ToString().Trim();
            RadioButtonList195.SelectedValue = dr["Sen_Intg_brush_touch"].ToString().Trim();
            RadioButtonList197.SelectedValue = dr["Sen_Intg_color_beat"].ToString().Trim();
            RadioButtonList199.SelectedValue = dr["Sen_Intg_dance_light"].ToString().Trim();
            RadioButtonList201.SelectedValue = dr["Sen_Intg_vibra_bdy"].ToString().Trim();
            RadioButtonList203.SelectedValue = dr["Sen_Intg_inter_lock"].ToString().Trim();
            RadioButtonList188.SelectedValue = dr["Sen_Intg_floorsim"].ToString().Trim();
            RadioButtonList190.SelectedValue = dr["Sen_Intg_material_sound"].ToString().Trim();
            RadioButtonList192.SelectedValue = dr["Sen_Intg_visual_sen"].ToString().Trim();
            RadioButtonList194.SelectedValue = dr["Sen_Intg_sen_motor"].ToString().Trim();
            RadioButtonList196.SelectedValue = dr["Sen_Intg_scooter_brd"].ToString().Trim();
            RadioButtonList198.SelectedValue = dr["Sen_Intg_adp_stool"].ToString().Trim();
            RadioButtonList200.SelectedValue = dr["Sen_Intg_radium"].ToString().Trim();
            RadioButtonList202.SelectedValue = dr["Sen_Intg_visual_toys"].ToString().Trim();


            RadioButtonList205.SelectedValue = dr["neuro_log_treat_equip"].ToString().Trim();
            RadioButtonList207.SelectedValue = dr["neuro_log_bol"].ToString().Trim();
            RadioButtonList209.SelectedValue = dr["neuro_log_para_craw"].ToString().Trim();
            RadioButtonList211.SelectedValue = dr["neuro_log_par_small"].ToString().Trim();
            RadioButtonList204.SelectedValue = dr["neuro_log_elbow"].ToString().Trim();
            RadioButtonList214.SelectedValue = dr["neuro_log_adl_train_dum"].ToString().Trim();
            RadioButtonList216.SelectedValue = dr["neuro_log_adl_mtech"].ToString().Trim();
            RadioButtonList218.SelectedValue = dr["neuro_log_door"].ToString().Trim();
            RadioButtonList220.SelectedValue = dr["neuro_log_dum_dress"].ToString().Trim();
            RadioButtonList222.SelectedValue = dr["neuro_log_toy"].ToString().Trim();
            RadioButtonList224.SelectedValue = dr["neuro_log_swivel"].ToString().Trim();
            RadioButtonList226.SelectedValue = dr["neuro_log_reach"].ToString().Trim();
            RadioButtonList228.SelectedValue = dr["neuro_log_adaptive"].ToString().Trim();
            RadioButtonList230.SelectedValue = dr["neuro_log_pop"].ToString().Trim();
            RadioButtonList232.SelectedValue = dr["neuro_log_little"].ToString().Trim();
            RadioButtonList234.SelectedValue = dr["neuro_log_soft_ball"].ToString().Trim();
            RadioButtonList236.SelectedValue = dr["neuro_log_co_eletric"].ToString().Trim();
            RadioButtonList238.SelectedValue = dr["neuro_log_little_big"].ToString().Trim();
            RadioButtonList240.SelectedValue = dr["neuro_log_check_brd"].ToString().Trim();
            RadioButtonList242.SelectedValue = dr["neuro_log_sand_water"].ToString().Trim();
            RadioButtonList244.SelectedValue = dr["neuro_log_therband"].ToString().Trim();
            RadioButtonList246.SelectedValue = dr["neuro_log_dura_foam"].ToString().Trim();
            RadioButtonList248.SelectedValue = dr["neuro_log_edu_water"].ToString().Trim();
            RadioButtonList250.SelectedValue = dr["neuro_log_edu_pic"].ToString().Trim();
            RadioButtonList252.SelectedValue = dr["neuro_log_stamp_veg"].ToString().Trim();
            RadioButtonList254.SelectedValue = dr["neuro_log_stamp_wild"].ToString().Trim();
            RadioButtonList256.SelectedValue = dr["neuro_log_stamp_transport"].ToString().Trim();
            RadioButtonList258.SelectedValue = dr["neuro_log_edu_wooden"].ToString().Trim();
            RadioButtonList260.SelectedValue = dr["neuro_log_grown_plant"].ToString().Trim();
            RadioButtonList262.SelectedValue = dr["neuro_log_foot"].ToString().Trim();
            RadioButtonList264.SelectedValue = dr["neuro_log_lack"].ToString().Trim();
            RadioButtonList266.SelectedValue = dr["neuro_log_footstep"].ToString().Trim();
            RadioButtonList268.SelectedValue = dr["neuro_log_season"].ToString().Trim();

            RadioButtonList206.SelectedValue = dr["neuro_log_pro_wedg"].ToString().Trim();
            RadioButtonList208.SelectedValue = dr["neuro_log_stan_frame"].ToString().Trim();
            RadioButtonList210.SelectedValue = dr["neuro_log_recip"].ToString().Trim();
            RadioButtonList212.SelectedValue = dr["neuro_log_elbow_crut"].ToString().Trim();
            RadioButtonList213.SelectedValue = dr["neuro_log_bean_bag"].ToString().Trim();
            RadioButtonList215.SelectedValue = dr["neuro_log_adl_train_door"].ToString().Trim();
            RadioButtonList217.SelectedValue = dr["neuro_log_dress_frame"].ToString().Trim();
            RadioButtonList219.SelectedValue = dr["neuro_log_cloth_clip"].ToString().Trim();
            RadioButtonList221.SelectedValue = dr["neuro_log_gar_diff"].ToString().Trim();
            RadioButtonList223.SelectedValue = dr["neuro_log_rock_bottom"].ToString().Trim();
            RadioButtonList225.SelectedValue = dr["neuro_log_pen_hold"].ToString().Trim();
            RadioButtonList227.SelectedValue = dr["neuro_log_plate"].ToString().Trim();
            RadioButtonList229.SelectedValue = dr["neuro_log_peg"].ToString().Trim();
            RadioButtonList231.SelectedValue = dr["neuro_log_clay"].ToString().Trim();
            RadioButtonList233.SelectedValue = dr["neuro_log_coin"].ToString().Trim();
            RadioButtonList235.SelectedValue = dr["neuro_log_hand_exce"].ToString().Trim();
            RadioButtonList237.SelectedValue = dr["neuro_log_mag_peg"].ToString().Trim();
            RadioButtonList239.SelectedValue = dr["neuro_log_cont_pass"].ToString().Trim();
            RadioButtonList241.SelectedValue = dr["neuro_log_fin_ext"].ToString().Trim();
            RadioButtonList243.SelectedValue = dr["neuro_log_ball"].ToString().Trim();
            RadioButtonList245.SelectedValue = dr["neuro_log_brd_50"].ToString().Trim();
            RadioButtonList247.SelectedValue = dr["neuro_log_spl_6col"].ToString().Trim();
            RadioButtonList249.SelectedValue = dr["neuro_log_flash"].ToString().Trim();
            RadioButtonList251.SelectedValue = dr["neuro_log_clk_frame"].ToString().Trim();
            RadioButtonList253.SelectedValue = dr["neuro_log_stamp_frt"].ToString().Trim();
            RadioButtonList255.SelectedValue = dr["neuro_log_stamp_dom"].ToString().Trim();
            RadioButtonList257.SelectedValue = dr["neuro_log_wood_num"].ToString().Trim();
            RadioButtonList259.SelectedValue = dr["neuro_log_day_brid"].ToString().Trim();
            RadioButtonList261.SelectedValue = dr["neuro_log_hadprnt"].ToString().Trim();
            RadioButtonList263.SelectedValue = dr["neuro_log_odd"].ToString().Trim();
            RadioButtonList265.SelectedValue = dr["neuro_log_daily_kit"].ToString().Trim();
            RadioButtonList267.SelectedValue = dr["neuro_log_fest_stry"].ToString().Trim();

            RadioButtonList269.SelectedValue = dr["IntllDis_wood_59_20"].ToString().Trim();
            RadioButtonList270.SelectedValue = dr["IntllDis_spl_des_6"].ToString().Trim();
            RadioButtonList272.SelectedValue = dr["IntllDis_1flash"].ToString().Trim();
            RadioButtonList274.SelectedValue = dr["IntllDis_clk_face"].ToString().Trim();
            RadioButtonList276.SelectedValue = dr["IntllDis_stamp_frt"].ToString().Trim();
            RadioButtonList278.SelectedValue = dr["IntllDis_stamp_dom"].ToString().Trim();
            RadioButtonList280.SelectedValue = dr["IntllDis_wood_num"].ToString().Trim();
            RadioButtonList282.SelectedValue = dr["IntllDis_daybride"].ToString().Trim();
            RadioButtonList284.SelectedValue = dr["IntllDis_hndprnt"].ToString().Trim();
            RadioButtonList286.SelectedValue = dr["IntllDis_odd_even"].ToString().Trim();
            RadioButtonList288.SelectedValue = dr["IntllDis_foot_20_shape"].ToString().Trim();
            RadioButtonList290.SelectedValue = dr["IntllDis_wear"].ToString().Trim();
            RadioButtonList292.SelectedValue = dr["IntllDis_25word"].ToString().Trim();
            RadioButtonList294.SelectedValue = dr["IntllDis_daily"].ToString().Trim();
            RadioButtonList296.SelectedValue = dr["IntllDis_filp_chrt"].ToString().Trim();
            RadioButtonList298.SelectedValue = dr["IntllDis_manul"].ToString().Trim();
            RadioButtonList300.SelectedValue = dr["IntllDis_grade"].ToString().Trim();
            RadioButtonList302.SelectedValue = dr["IntllDis_tech_learn"].ToString().Trim();
            RadioButtonList304.SelectedValue = dr["IntllDis_grade_level"].ToString().Trim();
            RadioButtonList306.SelectedValue = dr["IntllDis_fun_asse"].ToString().Trim();
            RadioButtonList308.SelectedValue = dr["IntllDis_develp_screen"].ToString().Trim();
            RadioButtonList310.SelectedValue = dr["IntllDis_ind_scale"].ToString().Trim();

            RadioButtonList271.SelectedValue = dr["IntllDis_edu_water"].ToString().Trim();
            RadioButtonList273.SelectedValue = dr["IntllDis_edu_pic"].ToString().Trim();
            RadioButtonList275.SelectedValue = dr["IntllDis_stamp_veg"].ToString().Trim();
            RadioButtonList277.SelectedValue = dr["IntllDis_stamp_wild"].ToString().Trim();
            RadioButtonList279.SelectedValue = dr["IntllDis_stamp_trans"].ToString().Trim();
            RadioButtonList281.SelectedValue = dr["IntllDis_edu_wood"].ToString().Trim();
            RadioButtonList283.SelectedValue = dr["IntllDis_grw_plant"].ToString().Trim();
            RadioButtonList285.SelectedValue = dr["IntllDis_foot_11_20"].ToString().Trim();
            RadioButtonList287.SelectedValue = dr["IntllDis_lack_3"].ToString().Trim();
            RadioButtonList289.SelectedValue = dr["IntllDis_fest_sqz"].ToString().Trim();
            RadioButtonList291.SelectedValue = dr["IntllDis_25_pic"].ToString().Trim();
            RadioButtonList292.SelectedValue = dr["IntllDis_25_word"].ToString().Trim();  
            RadioButtonList295.SelectedValue = dr["IntllDis_mod_chair"].ToString().Trim();
            RadioButtonList297.SelectedValue = dr["IntllDis_wordbook"].ToString().Trim();
            RadioButtonList299.SelectedValue = dr["IntllDis_stick"].ToString().Trim();
            RadioButtonList301.SelectedValue = dr["IntllDis_geo_shape"].ToString().Trim();
            RadioButtonList303.SelectedValue = dr["IntllDis_cai"].ToString().Trim();
            RadioButtonList305.SelectedValue = dr["IntllDis_GLAD"].ToString().Trim();
            RadioButtonList307.SelectedValue = dr["IntllDis_MISIC"].ToString().Trim();
            RadioButtonList309.SelectedValue = dr["IntllDis_VSMS"].ToString().Trim();
            RadioButtonList311.SelectedValue = dr["IntllDis_CARS"].ToString().Trim();

            RadioButtonList312.SelectedValue = dr["ply_area_out"].ToString().Trim();
            RadioButtonList314.SelectedValue = dr["ply_area_slid"].ToString().Trim();
            RadioButtonList316.SelectedValue = dr["ply_area_tunn"].ToString().Trim();
            RadioButtonList318.SelectedValue = dr["ply_area_othr_toy"].ToString().Trim();
            RadioButtonList320.SelectedValue = dr["ply_area_wall_mount"].ToString().Trim();
            RadioButtonList322.SelectedValue = dr["ply_area_wall_test"].ToString().Trim();
            RadioButtonList324.SelectedValue = dr["ply_area_diff_sund"].ToString().Trim();
            RadioButtonList326.SelectedValue = dr["ply_area_crawl"].ToString().Trim();
            RadioButtonList328.SelectedValue = dr["ply_area_floor"].ToString().Trim();
            RadioButtonList330.SelectedValue = dr["ply_area_magic"].ToString().Trim();
            RadioButtonList332.SelectedValue = dr["ply_area_skit"].ToString().Trim();
            RadioButtonList313.SelectedValue = dr["ply_area_swig"].ToString().Trim();
            RadioButtonList315.SelectedValue = dr["ply_area_see"].ToString().Trim();
            RadioButtonList317.SelectedValue = dr["ply_area_tric"].ToString().Trim();
            RadioButtonList319.SelectedValue = dr["ply_area_ply_indoor"].ToString().Trim();
            RadioButtonList321.SelectedValue = dr["ply_area_wall_color"].ToString().Trim();
            RadioButtonList323.SelectedValue = dr["ply_area_abacus"].ToString().Trim();
            RadioButtonList325.SelectedValue = dr["ply_area_ball_pool"].ToString().Trim();
            RadioButtonList327.SelectedValue = dr["ply_area_stand_frame"].ToString().Trim();
            RadioButtonList329.SelectedValue = dr["ply_area_kid_tricy"].ToString().Trim();
            RadioButtonList331.SelectedValue = dr["ply_area_inter_lock"].ToString().Trim();
            RadioButtonList333.SelectedValue = dr["ply_area_facemask"].ToString().Trim();

            RadioButtonList334.SelectedValue = dr["cmchis_empan_desk"].ToString().Trim();
            RadioButtonList336.SelectedValue = dr["cmchis_empan_scan"].ToString().Trim();
            RadioButtonList338.SelectedValue = dr["cmchis_empan_station"].ToString().Trim();
            RadioButtonList340.SelectedValue = dr["cmchis_empan_poll_cer"].ToString().Trim();
            RadioButtonList342.SelectedValue = dr["cmchis_empan_othr_stat"].ToString().Trim();
            RadioButtonList335.SelectedValue = dr["cmchis_empan_comp_int"].ToString().Trim();
            RadioButtonList337.SelectedValue = dr["cmchis_empan_bio_device"].ToString().Trim();
            RadioButtonList339.SelectedValue = dr["cmchis_empan_bulid_plan"].ToString().Trim();
            RadioButtonList341.SelectedValue = dr["cmchis_empan_lift"].ToString().Trim();

        }
        else
        {
            RadioButtonList1.SelectedValue = "N";
        }

        if (RadioButtonList1.SelectedValue == "Y")
        {
            Rbt.Visible = true;
            RbtDoc.Visible = true;
            RbtInfra.Visible = true;
            RbtStaff.Visible = true;
            RbtOthStaf.Visible = true;
            RbtOccTher.Visible = true;
            RbtPhy.Visible = true;
            RbtSpeech.Visible = true;
            RbtSplEdu.Visible = true;
            RbtSenInt.Visible = true;
            RbtNeucon.Visible = true;
            RbtIntellDis.Visible = true;
            RbtPlay.Visible = true;
            RbtCMCHISReq.Visible = true;
        }
        else
        {
            Rbt.Visible = false;
            RbtDoc.Visible = false;
            RbtInfra.Visible = false;
            RbtStaff.Visible = false;
            RbtOthStaf.Visible = false;
            RbtOccTher.Visible = false;
            RbtPhy.Visible = false;
            RbtSpeech.Visible = false;
            RbtSplEdu.Visible = false;
            RbtSenInt.Visible = false;
            RbtNeucon.Visible = false;
            RbtIntellDis.Visible = false;
            RbtPlay.Visible = false;
            RbtCMCHISReq.Visible = false;
        }

    }

    private void GetEmpanelmentData(String strRefId, String strHid)
    {
        string strCurrentStatus = string.Empty;
        string strPayerScheme = string.Empty;

        DataTable dtTable = null;
        dtTable = new DataTable();
        dtTable = objRehabilitationDetails.GetEmpanelmentData(strRefId, strHid);
        if (dtTable.Rows.Count > 0)
        {
            DataRow dr = dtTable.Rows[0];
            refno.InnerText = strRefId;

            ViewState["REFNO"] = hidBasicInfo.Value = Convert.ToString(strRefId);
            ViewState["HID"] = Convert.ToString(strHid);
            ViewState["PayerCode"] = Convert.ToString(dr["PAYER_CODE"].ToString());


            string status = dr["CURRENT_STATUS"].ToString().Trim();
            //if (status.Equals("SUBMITTED", StringComparison.OrdinalIgnoreCase))
            //if (status.Equals("SUBMITTED", StringComparison.OrdinalIgnoreCase) || status.Equals("UPGRADE", StringComparison.OrdinalIgnoreCase) || status.Equals("INFO SUBMITTED", StringComparison.OrdinalIgnoreCase))
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                ControlHelper.DisableControls(Page.Controls);
            }
        }
        if (userRole.Contains("DVC") || userRole.Contains("SVC"))
        {
            ControlHelper.DisableControls(Page.Controls);
        }
    }

    protected void LnkFile1_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            divmessage.Attributes.Add("class", "alert alert-danger");
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception." + ex.ToString();
            divmessage.Attributes.Add("class", "alert alert-danger");
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        string fixedpath = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
        string buff = Filename.ToString();
        string path = fixedpath + buff;
        System.IO.FileInfo file = new System.IO.FileInfo(path);

        if (file.Exists)
        {
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
            Response.AddHeader("Content-Length", file.Length.ToString());
            Response.ContentType = "application/octet-stream";
            Response.TransmitFile(file.FullName);
            Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
        }
    }



}

