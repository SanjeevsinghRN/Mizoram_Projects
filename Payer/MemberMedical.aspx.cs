using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class Payer_MemberMedical : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = new HelperBAL();
    MemberBAL objMemberBAL = null;
    DocsBAL objDocsBAL = null;
    #endregion

    #region PRIVATE EVENTS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                LBLMessage.Text = "";
                if (!IsPostBack)
                {
                    if (Request.QueryString["memberid"] != null)
                    {
                        DDLBloodGroup.Items.AddRange(objHelperBAL.GetBloodGroup());
                        TextBox[] BillAmnt = new TextBox[] { txtHTYEAR, txtHTMONTH, txtDiabeticYEAR, txtDiabeticMONTH, txtHEARTYEAR, txtHEARTMONTH, txtCOPDYEAR, txtCOPDMONTH, txtHIVYEAR, txtHIVMONTH, txtASThYEAR, txtASThMONTH, txtEpiYEAR, txtEpiMONTH, txtCanYEAR, txtCanMONTH, txtArtYEAR, txtArtMONTH, txtothYEAR, txtothMONTH, txtalcYEAR, txtalcMONTH, txtsmoYEAR, txtsmoMONTH };
                        for (int i = 0; i < BillAmnt.Length; i++)
                        {
                            BillAmnt[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                            BillAmnt[i].Attributes.Add("onpaste", "JavaScript:return false;");
                        }
                        rbHT.Attributes.Add("onclick", "javascript:RdoCliked('0');");
                        rbDiabetic.Attributes.Add("onclick", "javascript:RdoCliked('1');");
                        rbHeart.Attributes.Add("onclick", "javascript:RdoCliked('2');");
                        rbCOPD.Attributes.Add("onclick", "javascript:RdoCliked('3');");
                        rbSTD.Attributes.Add("onclick", "javascript:RdoCliked('4');");
                        rbAsthama.Attributes.Add("onclick", "javascript:RdoCliked('5');");
                        rbDiseases.Attributes.Add("onclick", "javascript:RdoCliked('6');");
                        rbDrugsIntox.Attributes.Add("onclick", "javascript:RdoCliked('7');");
                        RadEpilepsy.Attributes.Add("onclick", "javascript:RdoCliked('8');");
                        RadCancer.Attributes.Add("onclick", "javascript:RdoCliked('9');");
                        RadArthritis.Attributes.Add("onclick", "javascript:RdoCliked('10');");
                        RdoSmoking.Attributes.Add("onclick", "javascript:RdoCliked('11');");
                        FillMemberMedicalDetails();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnMedical_OnClick(object sender, EventArgs e)
    {
        PayerMembMedicalBO objMedicalBO = null;
        try
        {
            objMemberBAL = new MemberBAL();
            if (FinalValidation())
            {
                try
                {
                    objMedicalBO = new PayerMembMedicalBO();
                    string memberid = Convert.ToString(Request.QueryString["memberid"]);
                    objMedicalBO.MEMBERID = memberid;
                    string HTDATE = "";
                    int HTYEAR = 0;
                    int HTMONTH = 0;
                    int HTYEAR1 = 0;
                    if (rbHT.SelectedItem.Text.Trim() == "Yes")
                    {
                        if (txtHTYEAR.Text.Trim().Length > 0)
                        {
                            HTYEAR = Convert.ToInt32(txtHTYEAR.Text.Trim());
                        }
                        if (txtHTMONTH.Text.Trim().Length > 0)
                        {
                            HTMONTH = Convert.ToInt32(txtHTMONTH.Text.Trim());
                        }
                        HTYEAR1 = ((HTYEAR * 12) + HTMONTH);
                        HTDATE = DateTime.Now.AddMonths(-HTYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        HTDATE = "";
                    }
                    string ht = rbHT.SelectedItem.Text.Trim() + "-" + HTDATE + "-" + txtHT.Text.Trim().Replace("-", " ");
                    objMedicalBO.HT = ht;

                    int DiabeticYEAR = 0;
                    int DiabeticMONTH = 0;
                    int DiabeticYEAR1 = 0;
                    string DiabeticDATE = "";
                    if (rbDiabetic.SelectedItem.Text == "Yes")
                    {
                        if (txtDiabeticYEAR.Text.Trim().Length > 0)
                        {
                            DiabeticYEAR = Convert.ToInt32(txtDiabeticYEAR.Text.Trim());
                        }
                        if (txtDiabeticMONTH.Text.Trim().Length > 0)
                        {
                            DiabeticMONTH = Convert.ToInt32(txtDiabeticMONTH.Text.Trim());
                        }
                        DiabeticYEAR1 = ((DiabeticYEAR * 12) + DiabeticMONTH);
                        DiabeticDATE = DateTime.Now.AddMonths(-DiabeticYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        DiabeticDATE = "";
                    }
                    string diabetic = rbDiabetic.SelectedItem.Text.Trim() + "-" + DiabeticDATE + "-" + txtDiabetic.Text.Trim().Replace("-", " ");
                    objMedicalBO.DIABETIC = diabetic;

                    int HEARTYEAR = 0;
                    int HEARTMONTH = 0;
                    int HEARTYEAR1 = 0;
                    string HEARTDATE = "";
                    if (rbHeart.SelectedItem.Text == "Yes")
                    {
                        if (txtHEARTYEAR.Text.Trim().Length > 0)
                        {
                            HEARTYEAR = Convert.ToInt32(txtHEARTYEAR.Text.Trim());
                        }
                        if (txtHEARTMONTH.Text.Trim().Length > 0)
                        {
                            HEARTMONTH = Convert.ToInt32(txtHEARTMONTH.Text.Trim());
                        }
                        HEARTYEAR1 = ((HEARTYEAR * 12) + HEARTMONTH);
                        HEARTDATE = DateTime.Now.AddMonths(-HEARTYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        HEARTDATE = "";
                    }
                    string heart = rbHeart.SelectedItem.Text.Trim() + "-" + HEARTDATE + "-" + txtHeart.Text.Trim().Replace("-", " ");
                    objMedicalBO.HEART = heart;

                    int COPDYEAR = 0;
                    int COPDMONTH = 0;
                    int COPDYEAR1 = 0;
                    string COPDDATE = "";
                    if (rbCOPD.SelectedItem.Text == "Yes")
                    {
                        if (txtCOPDYEAR.Text.Trim().Length > 0)
                        {
                            COPDYEAR = Convert.ToInt32(txtCOPDYEAR.Text.Trim());
                        }
                        if (txtCOPDMONTH.Text.Trim().Length > 0)
                        {
                            COPDMONTH = Convert.ToInt32(txtCOPDMONTH.Text.Trim());
                        }
                        COPDYEAR1 = ((COPDYEAR * 12) + COPDMONTH);
                        COPDDATE = DateTime.Now.AddMonths(-COPDYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        COPDDATE = "";
                    }
                    string copd = rbCOPD.SelectedItem.Text.Trim() + "-" + COPDDATE + "-" + txtcopd.Text.Trim().Replace("-", " ");
                    objMedicalBO.COPD = copd;

                    int HIVYEAR = 0;
                    int HIVMONTH = 0;
                    int HIVYEAR1 = 0;
                    string HIVDATE = "";
                    if (rbSTD.SelectedItem.Text == "Yes")
                    {
                        if (txtHIVYEAR.Text.Trim().Length > 0)
                        {
                            HIVYEAR = Convert.ToInt32(txtHIVYEAR.Text.Trim());
                        }
                        if (txtHIVMONTH.Text.Trim().Length > 0)
                        {
                            HIVMONTH = Convert.ToInt32(txtHIVMONTH.Text.Trim());
                        }
                        HIVYEAR1 = ((HIVYEAR * 12) + HIVMONTH);
                        HIVDATE = DateTime.Now.AddMonths(-HIVYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        HIVDATE = "";
                    }
                    string std = rbSTD.SelectedItem.Text.Trim() + "-" + HIVDATE + " -" + txtstd.Text.Trim().Replace("-", " ");
                    objMedicalBO.STD = std;

                    int ASHYEAR = 0;
                    int ASHMONTH = 0;
                    int ASHYEAR1 = 0;
                    string ASHDATE = "";
                    if (rbAsthama.SelectedItem.Text == "Yes")
                    {
                        if (txtASThYEAR.Text.Trim().Length > 0)
                        {
                            ASHYEAR = Convert.ToInt32(txtASThYEAR.Text.Trim());
                        }
                        if (txtASThMONTH.Text.Trim().Length > 0)
                        {
                            ASHMONTH = Convert.ToInt32(txtASThMONTH.Text.Trim());
                        }
                        ASHYEAR1 = ((ASHYEAR * 12) + ASHMONTH);
                        ASHDATE = DateTime.Now.AddMonths(-ASHYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        ASHDATE = "";
                    }
                    string asthma = rbAsthama.SelectedItem.Text.Trim() + "-" + ASHDATE + " -" + txtAsthama.Text.Trim().Replace("-", " ");
                    objMedicalBO.ASTHMA = asthma;

                    int OTHEYEAR = 0;
                    int OTHEMONTH = 0;
                    int OTHEYEAR1 = 0;
                    string OTHEDATE = "";
                    if (rbDiseases.SelectedItem.Text == "Yes")
                    {
                        if (txtothYEAR.Text.Trim().Length > 0)
                        {
                            OTHEYEAR = Convert.ToInt32(txtothYEAR.Text.Trim());
                        }
                        if (txtothMONTH.Text.Trim().Length > 0)
                        {
                            OTHEMONTH = Convert.ToInt32(txtothMONTH.Text.Trim());
                        }
                        OTHEYEAR1 = ((OTHEYEAR * 12) + OTHEMONTH);
                        OTHEDATE = DateTime.Now.AddMonths(-OTHEYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        OTHEDATE = "";
                    }
                    string otherdis = rbDiseases.SelectedItem.Text.Trim() + "-" + OTHEDATE + " -" + txtDiseases.Text.Trim().Replace("-", " ");
                    objMedicalBO.OTHERDIS = otherdis;

                    int alcYEAR = 0;
                    int alcMONTH = 0;
                    int alcYEAR1 = 0;
                    string alcDATE = "";
                    if (rbDrugsIntox.SelectedItem.Text == "Yes")
                    {
                        if (txtalcYEAR.Text.Trim().Length > 0)
                        {
                            alcYEAR = Convert.ToInt32(txtalcYEAR.Text.Trim());
                        }
                        if (txtalcMONTH.Text.Trim().Length > 0)
                        {
                            alcMONTH = Convert.ToInt32(txtalcMONTH.Text.Trim());
                        }
                        alcYEAR1 = ((alcYEAR * 12) + alcMONTH);
                        alcDATE = DateTime.Now.AddMonths(-alcYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        alcDATE = "";
                    }
                    string alcoholdrug = rbDrugsIntox.SelectedItem.Text.Trim() + "-" + alcDATE + " -" + txtAlcoholDrug.Text.Trim().Replace("-", " ");
                    objMedicalBO.ALCOHOLDRUG = alcoholdrug;

                    string sp_rem = TxtRemarks.Text.Trim();
                    if (sp_rem.Length > 4000)
                    {
                        sp_rem = sp_rem.Substring(0, 4000);
                    }
                    objMedicalBO.SPECIAL_REM = sp_rem;

                    int EpiYEAR = 0;
                    int EpiMONTH = 0;
                    int EpiYEAR1 = 0;
                    string EpiDATE = "";
                    if (RadEpilepsy.SelectedItem.Text == "Yes")
                    {
                        if (txtEpiYEAR.Text.Trim().Length > 0)
                        {
                            EpiYEAR = Convert.ToInt32(txtEpiYEAR.Text.Trim());
                        }
                        if (txtEpiMONTH.Text.Trim().Length > 0)
                        {
                            EpiMONTH = Convert.ToInt32(txtEpiMONTH.Text.Trim());
                        }
                        EpiYEAR1 = ((EpiYEAR * 12) + EpiMONTH);
                        EpiDATE = DateTime.Now.AddMonths(-EpiYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        EpiDATE = "";
                    }
                    string RadEpilepsy1 = RadEpilepsy.SelectedItem.Text.Trim() + "-" + EpiDATE + " -" + TxtEpilepsy.Text.Trim().Replace("-", " ");
                    objMedicalBO.EPILEPSY = RadEpilepsy1;

                    int CANYEAR = 0;
                    int CANMONTH = 0;
                    int CANYEAR1 = 0;
                    string CANDATE = "";
                    if (RadCancer.SelectedItem.Text == "Yes")
                    {
                        if (txtCanYEAR.Text.Trim().Length > 0)
                        {
                            CANYEAR = Convert.ToInt32(txtCanYEAR.Text.Trim());
                        }
                        if (txtCanMONTH.Text.Trim().Length > 0)
                        {
                            CANMONTH = Convert.ToInt32(txtCanMONTH.Text.Trim());
                        }
                        CANYEAR1 = ((CANYEAR * 12) + CANMONTH);
                        CANDATE = DateTime.Now.AddMonths(-CANYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        CANDATE = "";
                    }
                    string Cancer = RadCancer.SelectedItem.Text.Trim() + "-" + CANDATE + " -" + TxtCancer.Text.Trim().Replace("-", " ");
                    objMedicalBO.CANCER = Cancer;

                    int ArtYEAR = 0;
                    int ArtMONTH = 0;
                    int ArtYEAR1 = 0;
                    string ArtDATE = "";
                    if (RadArthritis.SelectedItem.Text == "Yes")
                    {
                        if (txtArtYEAR.Text.Trim().Length > 0)
                        {
                            ArtYEAR = Convert.ToInt32(txtArtYEAR.Text.Trim());
                        }
                        if (txtArtMONTH.Text.Trim().Length > 0)
                        {
                            ArtMONTH = Convert.ToInt32(txtArtMONTH.Text.Trim());
                        }
                        ArtYEAR1 = ((ArtYEAR * 12) + ArtMONTH);
                        ArtDATE = DateTime.Now.AddMonths(-ArtYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        ArtDATE = "";
                    }
                    string Arthritis = RadArthritis.SelectedItem.Text.Trim() + "-" + ArtDATE + " -" + TxtArthritis.Text.Trim().Replace("-", " ");
                    objMedicalBO.ARTHRITIS = Arthritis;
                    objMedicalBO.CONGDISEASE = RadCongDis.SelectedItem.Text.Trim();
                    objMedicalBO.CONSANGMARRIAGE = RadConsangMarriage.SelectedItem.Text.Trim();

                    int smoYEAR = 0;
                    int smoMONTH = 0;
                    int smoYEAR1 = 0;
                    string smoDATE = "";
                    if (RdoSmoking.SelectedItem.Text == "Yes")
                    {
                        if (txtsmoYEAR.Text.Trim().Length > 0)
                        {
                            smoYEAR = Convert.ToInt32(txtsmoYEAR.Text.Trim());
                        }
                        if (txtsmoMONTH.Text.Trim().Length > 0)
                        {
                            smoMONTH = Convert.ToInt32(txtsmoMONTH.Text.Trim());
                        }
                        smoYEAR1 = ((smoYEAR * 12) + smoMONTH);
                        smoDATE = DateTime.Now.AddMonths(-smoYEAR1).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        smoDATE = "";
                    }
                    string Smoking = RdoSmoking.SelectedItem.Text.Trim() + "-" + smoDATE + " -" + TxtSmoking.Text.Trim().Replace("-", " ");
                    objMedicalBO.SMOKING = Smoking;


                    if (DDLBloodGroup.SelectedIndex > 0)
                    {
                        objMedicalBO.BLOODGROUP = DDLBloodGroup.SelectedItem.Text;

                    }
                    else
                    {
                        objMedicalBO.BLOODGROUP = "";
                    }

                    string INDENTIFICATION = Iremarks.Text.Trim();
                    if (INDENTIFICATION.Length > 500)
                    {
                        INDENTIFICATION = INDENTIFICATION.Substring(0, 500);
                    }
                    objMedicalBO.INDENTIFICATION_MARK = INDENTIFICATION;


                    string Medication = TxtPersAllergyMed.Text.Trim();
                    if (Medication.Length > 500)
                    {
                        Medication = Medication.Substring(0, 500);
                    }
                    objMedicalBO.ALERGIES_MED = Medication;


                    string Environment = TxtPersAllergyEnv.Text.Trim();
                    if (Environment.Length > 500)
                    {
                        Environment = Environment.Substring(0, 500);
                    }
                    objMedicalBO.ALERGIES_ENV = Environment;


                    string Food = TxtPersAllergyFood.Text.Trim();
                    if (Food.Length > 500)
                    {
                        Food = Food.Substring(0, 500);
                    }
                    objMedicalBO.ALERGIES_FOOD = Food;
                    objMedicalBO.HTDATE = txtHTYEAR.Text.Trim() + "|" + txtHTMONTH.Text.Trim();
                    objMedicalBO.DIABETICDATE = txtHTYEAR.Text.Trim() + "|" + txtHTMONTH.Text.Trim();
                    objMedicalBO.HEARTDATE = txtHEARTYEAR.Text.Trim() + "|" + txtHEARTMONTH.Text.Trim();

                    objMedicalBO.COPDDATE = txtCOPDYEAR.Text.Trim() + "|" + txtCOPDMONTH.Text.Trim();
                    objMedicalBO.STDDATE = txtHIVYEAR.Text.Trim() + "|" + txtHIVMONTH.Text.Trim();
                    objMedicalBO.ASTHMADATE = txtASThYEAR.Text.Trim() + "|" + txtASThMONTH.Text.Trim();
                    objMedicalBO.OTHERDISDATE = txtothYEAR.Text.Trim() + "|" + txtothMONTH.Text.Trim();

                    objMedicalBO.ALCOHOLDRUGDATE = txtalcYEAR.Text.Trim() + "|" + txtalcMONTH.Text.Trim();
                    objMedicalBO.EPILEPSYDATE = txtEpiYEAR.Text.Trim() + "|" + txtEpiMONTH.Text.Trim();
                    objMedicalBO.CANCERDATE = txtCanYEAR.Text.Trim() + "|" + txtCanMONTH.Text.Trim();
                    objMedicalBO.ARTHRITISDATE = txtArtYEAR.Text.Trim() + "|" + txtArtMONTH.Text.Trim();
                    objMedicalBO.SMOKINGDATE = txtsmoYEAR.Text.Trim() + "|" + txtsmoMONTH.Text.Trim();
                    objMemberBAL.PayerMemberMedicalUpdates(objMedicalBO);

                    string entitycode = Session["entitycode"].ToString();
                    string cachkey = entitycode + "_PayerAllMember";
                    Cache.Remove(cachkey);
                    LBLMessage.Text = "Member Medical Information is Updated !!";
                }
                catch (HttpException ex)
                {
                    LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
                }
                catch (System.Exception ex)
                {
                    LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
                }
                finally
                {
                    objMedicalBO = null;
                    objMemberBAL= null;
                }
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
        finally
        {
            objMemberBAL = null;
        }
    }
    
    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        objDocsBAL = new DocsBAL();
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"] + "\\";
        string filename = "";
        string fremarks = "";
        try
        {
            if (File0.HasFile)
            {
                string memberid = Convert.ToString(Request.QueryString["memberid"]);
                filename = System.IO.Path.GetFileName(File0.PostedFile.FileName);
                if (filename.Contains("&"))
                {
                    filename = filename.Replace("&", "_");
                }
                if (filename.Contains("'"))
                {
                    filename = filename.Replace("'", "_");
                }
                filename = memberid + filename;
                if ((File0.PostedFile.ContentLength > 0) && (File0.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocation + filename;
                    File0.PostedFile.SaveAs(SaveLocation);
                    fremarks = txtremark0.Text.Trim();
                    for (int i = 0; i < GVUploadedFiles.Rows.Count; i++)
                    {
                        GridViewRow row = GVUploadedFiles.Rows[i];
                        filename = filename + "|" + row.Cells[0].Text.Replace("&nbsp;", "").Trim();
                        fremarks = fremarks + "|" + row.Cells[1].Text.Replace("&nbsp;", "").Trim();
                    }
                    objDocsBAL.uploadMedicalDocs(filename, fremarks, memberid);
                    LBLMessage.Text = File0.FileName + " is Uploaded !!";
                   // FillMemberMedicalDetails();
                    txtremark0.Text = "";
                }
                else
                {
                    LBLMessage.Text = " File " + File0.FileName + " Cannot be Uploaded...Size Should be Less Than 5MB !!";
                }
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
        finally
        {
            objDocsBAL = null;
        }
    }
    
    protected void GVUploadedFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string fixedpath = ConfigurationManager.AppSettings["PayerMemberLocation"] + "\\";
            string buff = GVUploadedFiles.SelectedRow.Cells[0].Text;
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
                LBLMessage.Text = "This file does not exist.";
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There Seems to be an Exception. Please Inform the IT Team !! " + ex.ToString();
        }
    }
    #endregion

    #region PUBLIC METHODS
    private bool FinalValidation()
    {
        TextBox[] BillAmnt = new TextBox[] { txtHTYEAR, txtHTMONTH, txtDiabeticYEAR, txtDiabeticMONTH, txtHEARTYEAR, txtHEARTMONTH, txtCOPDYEAR, txtCOPDMONTH, txtHIVYEAR, txtHIVMONTH, txtASThYEAR, txtASThMONTH, txtEpiYEAR, txtEpiMONTH, txtCanYEAR, txtCanMONTH, txtArtYEAR, txtArtMONTH, txtothYEAR, txtothMONTH, txtalcYEAR, txtalcMONTH, txtsmoYEAR, txtsmoMONTH };
        TextBox[] txtMonth = new TextBox[] { txtHTMONTH, txtDiabeticMONTH, txtHEARTMONTH, txtCOPDMONTH, txtHIVMONTH, txtASThMONTH, txtEpiMONTH, txtCanMONTH, txtArtMONTH, txtothMONTH, txtalcMONTH, txtsmoMONTH };
        long result1;
        for (int i = 0; i < BillAmnt.Length; i++)
        {
            if (BillAmnt[i].Text.Trim().Length > 0)
            {
                if (!Int64.TryParse(BillAmnt[i].Text.Trim(), out result1))
                {
                    LBLMessage.Text = "Please Enter Years/Months value in Number !! ";
                    return false;
                }
            }
        }
        for (int j = 0; j < txtMonth.Length; j++)
        {
            if (txtMonth[j].Text.Trim().Length > 0)
            {
                if (int.Parse(txtMonth[j].Text.Trim()) >= 12)
                {
                    LBLMessage.Text = "Please Enter Valid Month( < 12) !! ";
                    return false;
                }
            }
        }
        return true;
    }
    
    private void FillMemberMedicalDetails()
    {

        DataTable MembDt = null;
        DataTable Filedt = null;
        try
        {
            MembDt = new DataTable();
            objMemberBAL = new MemberBAL();
            string memberid = Convert.ToString(Request.QueryString["memberid"]);
            MembDt = objMemberBAL.FillMemberMedicalDeatails(memberid);
            if (MembDt.Rows.Count > 0)
            {
                DataRow membrow = MembDt.Rows[0];
                rbHT.ClearSelection();
                string[] temp = membrow["HT"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    rbHT.ClearSelection();
                    if (rbHT.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbHT.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtHT.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    rbHT.ClearSelection();
                    if (rbHT.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbHT.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtHT.Text = temp[1];
                }
                temp = membrow["DIABETIC"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    rbDiabetic.ClearSelection();
                    if (rbDiabetic.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbDiabetic.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtDiabetic.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    rbDiabetic.ClearSelection();
                    if (rbDiabetic.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbDiabetic.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtDiabetic.Text = temp[1];
                }
                temp = membrow["HEART"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    rbHeart.ClearSelection();
                    if (rbHeart.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbHeart.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtHeart.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    rbHeart.ClearSelection();
                    if (rbHeart.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbHeart.Items.FindByText(temp[0].Trim()).Selected = true;
                    }

                    txtHeart.Text = temp[1];
                }
                temp = membrow["COPD"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    rbCOPD.ClearSelection();
                    if (rbCOPD.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbCOPD.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtcopd.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    rbCOPD.ClearSelection();
                    if (rbCOPD.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbCOPD.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtcopd.Text = temp[1];
                }
                temp = membrow["STD"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    rbSTD.ClearSelection();
                    if (rbSTD.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbSTD.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtstd.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    rbSTD.ClearSelection();
                    if (rbSTD.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbSTD.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtstd.Text = temp[1];
                }
                temp = membrow["ASTHMA"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    rbAsthama.ClearSelection();
                    if (rbAsthama.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbAsthama.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtAsthama.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    rbAsthama.ClearSelection();
                    if (rbAsthama.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbAsthama.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtAsthama.Text = temp[1];
                }
                temp = membrow["OTHERDIS"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    rbDiseases.ClearSelection();
                    if (rbDiseases.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbDiseases.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtDiseases.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    rbDiseases.ClearSelection();
                    if (rbDiseases.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbDiseases.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtDiseases.Text = temp[1];
                }
                temp = membrow["ALCOHOLDRUG"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    rbDrugsIntox.ClearSelection();
                    if (rbDrugsIntox.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbDrugsIntox.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtAlcoholDrug.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    rbDrugsIntox.ClearSelection();
                    if (rbDrugsIntox.Items.FindByText(temp[0].Trim()) != null)
                    {
                        rbDrugsIntox.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    txtAlcoholDrug.Text = temp[1];
                }
                temp = membrow["EPILEPSY"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    RadEpilepsy.ClearSelection();
                    if (RadEpilepsy.Items.FindByText(temp[0].Trim()) != null)
                    {
                        RadEpilepsy.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    TxtEpilepsy.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    RadEpilepsy.ClearSelection();
                    if (RadEpilepsy.Items.FindByText(temp[0].Trim()) != null)
                    {
                        RadEpilepsy.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    TxtEpilepsy.Text = temp[1];
                }
                temp = membrow["CANCER"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    RadCancer.ClearSelection();
                    if (RadCancer.Items.FindByText(temp[0].Trim()) != null)
                    {
                        RadCancer.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    TxtCancer.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    RadCancer.ClearSelection();
                    if (RadCancer.Items.FindByText(temp[0].Trim()) != null)
                    {
                        RadCancer.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    TxtCancer.Text = temp[1];
                }
                temp = membrow["ARTHRITIS"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    RadArthritis.ClearSelection();
                    if (RadArthritis.Items.FindByText(temp[0].Trim()) != null)
                    {
                        RadArthritis.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    TxtArthritis.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    RadArthritis.ClearSelection();
                    if (RadArthritis.Items.FindByText(temp[0].Trim()) != null)
                    {
                        RadArthritis.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    TxtArthritis.Text = temp[1];
                }
                temp = membrow["SMOKING"].ToString().Split('-');
                if (temp.Length > 2)
                {
                    RdoSmoking.ClearSelection();
                    if (RdoSmoking.Items.FindByText(temp[0].Trim()) != null)
                    {
                        RdoSmoking.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    TxtSmoking.Text = temp[2];
                }
                else if (temp.Length > 1)
                {
                    RdoSmoking.ClearSelection();
                    if (RdoSmoking.Items.FindByText(temp[0].Trim()) != null)
                    {
                        RdoSmoking.Items.FindByText(temp[0].Trim()).Selected = true;
                    }
                    TxtSmoking.Text = temp[1];
                }
                TxtPersAllergyMed.Text = membrow["ALERGIES_MED"].ToString();
                TxtPersAllergyEnv.Text = membrow["ALERGIES_ENV"].ToString();
                TxtPersAllergyFood.Text = membrow["ALERGIES_FOOD"].ToString();
                DDLBloodGroup.ClearSelection();
                if (DDLBloodGroup.Items.FindByText(membrow["BLOODGROUP"].ToString()) != null)
                {
                    DDLBloodGroup.Items.FindByText(membrow["BLOODGROUP"].ToString()).Selected = true;
                }
                RadCongDis.ClearSelection();
                if (RadCongDis.Items.FindByText(membrow["CONGDISEASE"].ToString()) != null)
                {
                    RadCongDis.Items.FindByText(membrow["CONGDISEASE"].ToString()).Selected = true;
                }
                RadConsangMarriage.ClearSelection();
                if (RadConsangMarriage.Items.FindByText(membrow["CONSANGMARRIAGE"].ToString()) != null)
                {
                    RadConsangMarriage.Items.FindByText(membrow["CONSANGMARRIAGE"].ToString()).Selected = true;
                }
                if (membrow["HTDATE"].ToString().Length > 1)
                {
                    txtHTYEAR.Text = membrow["HTDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtHTMONTH.Text = membrow["HTDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["DIABETICDATE"].ToString().Length > 1)
                {
                    txtDiabeticYEAR.Text = membrow["DIABETICDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtDiabeticMONTH.Text = membrow["DIABETICDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["HEARTDATE"].ToString().Length > 1)
                {
                    txtHEARTYEAR.Text = membrow["HEARTDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtHEARTMONTH.Text = membrow["HEARTDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["COPDDATE"].ToString().Length > 1)
                {
                    txtCOPDYEAR.Text = membrow["COPDDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtCOPDMONTH.Text = membrow["COPDDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["STDDATE"].ToString().Length > 1)
                {
                    txtHIVYEAR.Text = membrow["STDDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtHIVMONTH.Text = membrow["STDDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["ASTHMADATE"].ToString().Length > 1)
                {
                    txtASThYEAR.Text = membrow["ASTHMADATE"].ToString().Split('|').GetValue(0).ToString();
                    txtASThMONTH.Text = membrow["ASTHMADATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["EPILEPSYDATE"].ToString().Length > 1)
                {
                    txtEpiYEAR.Text = membrow["EPILEPSYDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtEpiMONTH.Text = membrow["EPILEPSYDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["CANCERDATE"].ToString().Length > 1)
                {
                    txtCanYEAR.Text = membrow["CANCERDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtCanMONTH.Text = membrow["CANCERDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["ARTHRITISDATE"].ToString().Length > 1)
                {
                    txtArtYEAR.Text = membrow["ARTHRITISDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtArtMONTH.Text = membrow["ARTHRITISDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["OTHERDISDATE"].ToString().Length > 1)
                {
                    txtothYEAR.Text = membrow["OTHERDISDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtothMONTH.Text = membrow["OTHERDISDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["ALCOHOLDRUGDATE"].ToString().Length > 1)
                {
                    txtalcYEAR.Text = membrow["ALCOHOLDRUGDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtalcMONTH.Text = membrow["ALCOHOLDRUGDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                if (membrow["SMOKINGDATE"].ToString().Length > 1)
                {
                    txtsmoYEAR.Text = membrow["SMOKINGDATE"].ToString().Split('|').GetValue(0).ToString();
                    txtsmoMONTH.Text = membrow["SMOKINGDATE"].ToString().Split('|').GetValue(1).ToString();
                }
                Iremarks.Text = membrow["INDENTIFICATION_MARK"].ToString();
                TxtRemarks.Text = membrow["SPECIAL_REM"].ToString();
                string uploadedfiles = membrow["REPORTFILE"].ToString().Trim();
                string fileremarks = membrow["FILEREM"].ToString().Trim();
                if (uploadedfiles.Length > 3)
                {
                    string[] upfiles = uploadedfiles.Split('|');
                    string[] remarks = fileremarks.Split('|');
                    Filedt = new DataTable();
                    Filedt.Columns.Add("FILENAME");
                    Filedt.Columns.Add("REMARKS");
                    for (int i = 0; i < upfiles.Length; i++)
                    {
                        DataRow newrow = Filedt.NewRow();
                        newrow["FILENAME"] = upfiles[i];
                        newrow["REMARKS"] = remarks[i];
                        Filedt.Rows.Add(newrow);
                    }
                    GVUploadedFiles.DataSource = Filedt;
                    GVUploadedFiles.DataBind();
                    ViewState["Filedata"] = Filedt;
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
         objMemberBAL = null;

         if(MembDt !=null) MembDt.Dispose();
         if (Filedt != null) Filedt.Dispose();
        }
    }
    #endregion
}
