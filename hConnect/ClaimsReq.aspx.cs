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
using System.Threading;
using System.Globalization;
public partial class CGHS_CGHS_AuthorizationReq : System.Web.UI.Page
{
    NewEntityBAL objNewEntityBAL = null;
    PackageBAL  objPackageBAL=null;
    ReImbursementClaimsBAL objReImbursementClaimsBAL = null;
    HelperBAL objHelperBAL = new HelperBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);   

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("SessionExpiredhCon.htm");
        }
        if (!IsPostBack)
        {
            BtnSubmit.Attributes.Add("onclick", "return FinalValidation();");
            txtage.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txtmobile.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            PostalCodeTB.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txttcost.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            ddlsex.Attributes.Add("Onchange", "javascript:return ShowHideMaternity();");
            TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
            txtmail.Attributes.Add("onBlur", "javascript:EmailIDChk();");
            txtbankmicr.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

            txtdfee.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            TxtSurgeonFees.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            TxtNursCharge.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            TxtOTcharge.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            TxtICUCharge.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txtrrent.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            TxtImplantCharge.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txticharge.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txtmedicine.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txtothers.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
            txtexpen.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

            File0.Attributes.Add("OnChange", "javascript:FileExtValidate();");
            File1.Attributes.Add("OnChange", "javascript:FileExtValidate();");
            File2.Attributes.Add("OnChange", "javascript:FileExtValidate();");
            File3.Attributes.Add("OnChange", "javascript:FileExtValidate();");
            File4.Attributes.Add("OnChange", "javascript:FileExtValidate();");
            File5.Attributes.Add("OnChange", "javascript:FileExtValidate();");
            TxtHospName.Attributes.Add("OnKeyPress", "javascript:ClearHospcode();");
            BtnUpload.Attributes.Add("onclick", "return BtnUploadValidate();");
            GetAffiliatedPayer();  // For Retail, It should be HS affiliated Payers
            //  DdlPackageRate.DataBind();

            string claimtype = Convert.ToString(Request.QueryString["ctype"]);

            if (claimtype.Equals("OP"))
            {
                TR_provdiag.Visible = false;
                TR_provdiag1.Visible = false;
                TR_provdiag2.Visible = false;
                TR_provdiag3.Visible = false;
                TR_TreatmentLine.Visible = false;
                TR_TreatmentLine1.Visible = false;
                TR_TreatmentLine2.Visible = false;
                TR_TreatmentLine3.Visible = false;
                TR_TreatmentLine4.Visible = false;
                TR_TreatmentLine5.Visible = false;
                TR_ClinicalFind.Visible = false;
                TR_BP.Visible = false;
                TR_Pre.Visible = false;
                TR_Pre1.Visible = false;
                TR_Pre2.Visible = false;
                TR_Pre3.Visible = false;
                TR_Pre4.Visible = false;
                TR_Pre5.Visible = false;
                TR_Pre6.Visible = false;
                TR_Pre7.Visible = false;
                TR_Roomtype.Visible = false;
                TR_Implant.Visible = false;
                TR_Roomrent.Visible = false;
                TRVisitType.Visible = true;
                TR_SurgeonFee.Visible = false;
                TR_OTCharge.Visible = false;
            }

            if (Request.QueryString["refno"] != null)
            {
                string followup = "n";
                if (Request.QueryString["follow"] != null)
                {
                    followup = Request.QueryString["follow"].ToString();
                }
                //DivTPARes.Visible = true;
                TR_AddNewFile.Visible = true;
                TR_FileHeaderRow.Visible = false;
                TR_File1.Visible = false;
                TR_File2.Visible = false;
                TR_File3.Visible = false;
                TR_File4.Visible = false;
                TR_File5.Visible = false;
                BtnSubmit.Text = "Update";
                DdlPayer.Visible = false;
                LblPayer.Visible = true;
                string refno = Convert.ToString(Request.QueryString["refno"]);
                MessageLBL.Text = claimtype + " Claim: " + refno;
                FillClaimDetails();
            }
            else
            {
                MessageLBL.Text = "New " + claimtype + " Claim";
                HistoryGridView.Visible = false;
            }
        }

    }

    protected void View_PackageRate_Click(object sender, EventArgs e)
    {
        string payercode = Session["entitycode"].ToString();
        string providercode = DdlPayer.SelectedValue;
        string providername = DdlPayer.SelectedItem.Text;
        if (Check_PackageRateAvailable(payercode, providercode))
        {            
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"TPAViewPackageRate.aspx?Providercode=" + providercode + "&Providername=" + providername + "\",'popup_window','width=1100,height=600,scrollbars=yes,resizable=yes','popup_window.focus()');", true);            
        }
        else
        {            
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Rate for " + providername + " is Not Available !');", true);            
        }
    }

    private bool Check_PackageRateAvailable(string payercode, string providercode)
    {
        objPackageBAL = new PackageBAL();
       // string select_string = "select PAYER,PROVIDER FROM PACKAGERATE_DATA1 where PAYER='" + payercode + "' AND PROVIDER='" + providercode + "'";
        
        //OracleCommand cmd = new OracleCommand(select_string, conn);

        try
        {
            //conn.Open();
           // OracleDataReader odr = cmd.ExecuteReader();
            bool odrData = objPackageBAL.Check_PackageRateAvailable(payercode, providercode);
           
            return odrData;
        }
        finally
        {
           
        }
    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            UpdateToDataBase();
        }
    }

    protected void DdlPayer_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DdlPayer.SelectedIndex > 0)
        {
            fillZone(DdlPayer.SelectedValue);
        }      
    }

    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        string orderid = Request.QueryString["refno"].ToString();
        string SaveLocationDir = ConfigurationManager.AppSettings["ClaimReImbFiles"] + "\\";
        string filename = "";
        string SaveLocation = "";
        string filerem = "";
        bool isupload = false;
        if (File0.HasFile)
        {
            filename = System.IO.Path.GetFileName(File0.PostedFile.FileName);
            if (filename.Contains("&"))
            {
                filename = filename.Replace("&", "_");
            }
            if (filename.Contains("'"))
            {
                filename = filename.Replace("&", "_");
            }          
            if (filename.Contains("|"))
            {
                filename = filename.Replace("|", "_");
            }
            if ((File0.PostedFile.ContentLength > 0) && (File0.PostedFile.ContentLength < UploadFileMaxSize))
            {
                filename = orderid + filename;
                SaveLocation = SaveLocationDir + filename;
                File0.PostedFile.SaveAs(SaveLocation);
                filerem = txtremark0.Text.Trim();
                isupload = true;
            }
            else
            {
                filename = "";
              //  LblFileUpload.Text = "File " + FileUpload4.PostedFile.FileName + " Cannot be Upload...Size Should be Less Than 4MB !";
            }
        }
        
        if (isupload)
        {            
            DataTable Filedt = new DataTable();
            if (ViewState["Filedata"] != null)
            {
                Filedt = (DataTable)ViewState["Filedata"];
            }
            else
            {
                Filedt.Columns.Add("FILENAME");
                Filedt.Columns.Add("REMARKS");
            }            
            DataRow newrow = Filedt.NewRow();
            newrow["FILENAME"] = filename;
            newrow["REMARKS"] = filerem;
            Filedt.Rows.Add(newrow);
            
            //LblFileUpload.Text = "File " + filename + " is Saved !!"; ;

            GVUploadedFiles.DataSource = Filedt;
            GVUploadedFiles.DataBind();
            ViewState["Filedata"] = Filedt;
            txtremark0.Text = "";

        }
    }

    protected void GridViewFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
        string fixedpath = ConfigurationManager.AppSettings["ClaimReImbFiles"] + "\\";
        string buff = GVUploadedFiles.SelectedRow.Cells[0].Text;
        int buff1 = GVUploadedFiles.SelectedIndex;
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

            MessageLBL.Text = "This file does not exist.";

        }
    }

    private void UpdateToDataBase()
    {
        string reqType = "";
        ClaimReimburseBO objClaimReimburseBO = new ClaimReimburseBO();
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL(); 
       

        bool emailSend = false;
        //bool isTrue = false;
        string tpaname = Convert.ToString(Session["entityname"]);
        string TPACode = Convert.ToString(Session["entitycode"]);
        string hospName = TxtHospName.Text.Trim();
        string hospCode = HidHospcode.Value.Trim();
        if (hospCode.Length < 3)
        {
            hospCode = "OTHERS";
        }
        string Userid = Convert.ToString(Session["userid"]);
        string pname = txtpname.Value.Trim();

        string tpazone = DDLtpaZone.SelectedItem.Text.Trim();
        string dispensary = "";

        string to = txtmail.Value.Trim();
        string tomobile = txtmobile.Value.Trim();

        string appamnt = "";
        string address = txtaddr.Value.Trim();
        if (address.Length > 75)
        {
            address = address.Substring(0, 75);
        }
        string inscompcode = "";
        if (DdlInsComp.SelectedIndex > 0)
        {
            inscompcode = DdlInsComp.SelectedValue;
        }
        string pdiagnosis1 = txtpdiagnosis1.Text.Trim();
        if (pdiagnosis1.Length > 500)
        {
            pdiagnosis1 = pdiagnosis1.Substring(0, 500);
        }
        string diffDiag = txtpdiagnosis2.Text.Trim();
        if (diffDiag.Length > 500)
        {
            diffDiag = diffDiag.Substring(0, 500);
        }
        string claimtype = Convert.ToString(Request.QueryString["ctype"]).Trim();
   
        string claimstatus = "";

        if (Request.QueryString["refno"] != null)
        {
            reqType = "UPDATE";
            claimstatus = Convert.ToString(ViewState["newclaimstatus"]);
            TPACode = Convert.ToString(ViewState["payercode"]);
            tpaname = LblPayer.Text;
            //InsCmd = new OracleCommand("CLAIMREIMBURSE_UPDATE", conn);   
            //string tparesponse = Convert.ToString(ViewState["tparesponse"]);            
            //claimstatus = Convert.ToString(ViewState["newclaimstatus"]);
            //TPACode = Convert.ToString(ViewState["payercode"]);
            //tpaname = LblPayer.Text;           
        }
        else
        {
            reqType = "REQUEST";
            claimstatus = "SUBMITTED";
            //InsCmd = new OracleCommand("CLAIMREIMBURSE_REQUEST", conn);
            //claimstatus = "SUBMITTED";
            //TPACode = DdlPayer.SelectedValue;
            //tpaname = DdlPayer.SelectedItem.Text;
        }

        objClaimReimburseBO.CLAIMTYPE = claimtype;
        objClaimReimburseBO.PR_NAME = pname;
        objClaimReimburseBO.PR_SEX = ddlsex.SelectedItem.Text;
        objClaimReimburseBO.PR_AGE = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
        objClaimReimburseBO.PR_CORP = txtcorporate.Value.Trim();
        objClaimReimburseBO.EMPLOYEENAME = txtEmpName.Value.Trim();
        objClaimReimburseBO.PR_TPA = tpaname;
        objClaimReimburseBO.PR_TPACODE = TPACode;
        objClaimReimburseBO.PR_TPAID = txttpaid.Value.Trim();
        objClaimReimburseBO.TPAZONE = DDLtpaZone.SelectedItem.Text;
        objClaimReimburseBO.RELATION = txtrelation.Value.Trim();

        objClaimReimburseBO.TOKEN_VAL = TxtCGHSCardValidity.Text.Trim();
        objClaimReimburseBO.PR_CORPID = txtEmpID.Value.Trim();
        objClaimReimburseBO.PR_MOBILE = txtmobile.Value.Trim();
        objClaimReimburseBO.PR_PHONE = TxtPhone.Value.Trim();
        objClaimReimburseBO.PR_POLTYPE = txtcardtype.Text.Trim();
        objClaimReimburseBO.PR_POLNO = txtpolno.Value.Trim();
        objClaimReimburseBO.PR_IPOPNO = txtpolno.Value.Trim();
        objClaimReimburseBO.PR_ADD = address;
        objClaimReimburseBO.PR_EMAIL = txtmail.Value.Trim();

        objClaimReimburseBO.PR_LOC = CityTB.Text.Trim();
        objClaimReimburseBO.PR_PINCODE = PostalCodeTB.Text.Trim();
        objClaimReimburseBO.PR_COUNTRY = CountryTB.Text.Trim();
        objClaimReimburseBO.PR_INSCOMP = inscompcode;

        objClaimReimburseBO.HOSPNAME = hospName;
        objClaimReimburseBO.HOSPCODE = hospCode;
        objClaimReimburseBO.HOSP_PHONE = TxtProviderPhone.Text.Trim();
        objClaimReimburseBO.HOSP_ADDRESS = txthospadd.Text.Trim();

        objClaimReimburseBO.HOSP_LOC = txthospcity.Text.Trim();
        objClaimReimburseBO.PR_BANK = txtbankname.Text.Trim();
        objClaimReimburseBO.PR_MICRCODE = txtbankmicr.Text.Trim();
        objClaimReimburseBO.PR_ACCNO = txtbankac.Text.Trim();

        objClaimReimburseBO.BANK_LOC = txtbankcity.Text.Trim();
        objClaimReimburseBO.ADAILMENT = txtailment.Value.Trim();
        objClaimReimburseBO.DURADAILMENT = txtdofpail.Value.Trim();
        objClaimReimburseBO.EARHISOFAILMENT = txtehistory.Value.Trim();
        objClaimReimburseBO.RELAVANTCLINFIND = txtcfinding.Value.Trim();
        string anypredis = Convert.ToString(rbPredis.SelectedValue) + "-" + TxtComplication.Text.Trim();
        objClaimReimburseBO.ANYPREDIS = anypredis;

        objClaimReimburseBO.PDIAGNOSIS1 = pdiagnosis1;
        objClaimReimburseBO.ICD1 = TxtICD1.Text.Trim();

        objClaimReimburseBO.PDIAGNOSIS2 = diffDiag;
        objClaimReimburseBO.ICD2 = TxtICD2.Text.Trim();
        objClaimReimburseBO.INVESTIGATION = txtinvest.Value.Trim();
        objClaimReimburseBO.CPTCODE1 = TxtCPT1.Text.Trim();

        objClaimReimburseBO.INTENSIVECARE = txtintensive.Value.Trim();
        objClaimReimburseBO.CPTCODE2 = TxtCPT2.Text.Trim();
        objClaimReimburseBO.MEDICALMANGEMENT = txtmedical.Value.Trim();
        objClaimReimburseBO.CPTCODE3 = TxtCPT3.Text.Trim();

        objClaimReimburseBO.SURGICALMANAGEMENT = txtsmanage.Value.Trim();
        objClaimReimburseBO.CPTCODE4 = TxtCPT4.Text.Trim();
        objClaimReimburseBO.OTHERTREATMENT = txtprothers.Value.Trim();
        objClaimReimburseBO.CPTCODE5 = TxtCPT5.Text.Trim();

        objClaimReimburseBO.BP = txtBP.Text.Trim();
        objClaimReimburseBO.CSV = txtCVS.Text.Trim();
        objClaimReimburseBO.PA = txtPA.Text.Trim();
        objClaimReimburseBO.RS = txtRS.Text.Trim();

        string hyperten = Convert.ToString(rbHT.SelectedValue) + "-" + txtHT.Text.Trim();
        objClaimReimburseBO.HYPERTENSION = hyperten;

        string diabetics = Convert.ToString(rbDiabetic.SelectedValue) + "-" + txtDiabetic.Text.Trim();
        objClaimReimburseBO.DIABETICS = diabetics;
        string heart = Convert.ToString(rbHeart.SelectedValue) + "-" + txtHeart.Text.Trim().Replace("-", " ");
        objClaimReimburseBO.HEARTDISEASE = heart;
        string copd = Convert.ToString(rbCOPD.SelectedValue) + "-" + txtcopd.Text.Trim();
        objClaimReimburseBO.COPD = copd;

        string std = Convert.ToString(rbSTD.SelectedValue) + "-" + txtstd.Text.Trim();
        objClaimReimburseBO.STD = std;
        string asthma = Convert.ToString(rbAsthama.SelectedValue) + "-" + txtAsthama.Text.Trim();
        objClaimReimburseBO.ASTHMA = asthma;
        string others = Convert.ToString(rbDiseases.SelectedValue) + "-" + txtDiseases.Text.Trim();
        objClaimReimburseBO.OTHERDISEAS = others;

        string alcohol = Convert.ToString(rbDrugsIntox.SelectedValue) + "-" + txtAlcoholDrug.Text.Trim();
        objClaimReimburseBO.ALCOHOL_DRUGS = alcohol;
        objClaimReimburseBO.G = txtg.Value.Trim();
        objClaimReimburseBO.P = txtp.Value.Trim();
        objClaimReimburseBO.L = txtl.Value.Trim();
        objClaimReimburseBO.A = txta.Value.Trim();

        objClaimReimburseBO.LMP = txtlmp.Value.Trim();
        objClaimReimburseBO.EDD = txtedd.Value.Trim();
        objClaimReimburseBO.EXPECTED = Convert.ToString(ddlexpected.SelectedItem.Text);
        objClaimReimburseBO.CAUSEOFINJURY = txtinjuri.Value.Trim();
        objClaimReimburseBO.DATEOFINJURY = txtinjurydate.Text.Trim();
        objClaimReimburseBO.FIR = Convert.ToString(rbDocCer.SelectedValue);

        string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
        string disdate = "";
        if (txtToDate.Value.Trim().Length > 5)
        {
            disdate = txtToDate.Value.Trim() + " " + DdlHour1.SelectedValue + ":" + TxtMin1.Text.Trim() + " " + DdlAMPM1.SelectedItem.Text;
        }

        string roomno = TxtRoomNo.Text.Trim().Replace("|", "");
        string bedno = TxtBedNo.Text.Trim().Replace("|", "");
        string roomtype = TxtRoomType.Value.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
        if (roomtype.Length > 50)
        {
            roomtype = roomtype.Substring(0, 50);
        }

        objClaimReimburseBO.ADATE = addate;
        objClaimReimburseBO.DDATE = disdate;

        objClaimReimburseBO.ROOMTYPE = roomtype;
        objClaimReimburseBO.TREATDOCTOR = TxtDocName.Text.Trim();
        objClaimReimburseBO.DOCFEES = txtdfee.Value.Trim();
        objClaimReimburseBO.DOCPHONE = txtdphone.Value.Trim();

        objClaimReimburseBO.DOC_REGNO = txtregno.Value.Trim();
        objClaimReimburseBO.IMPLANTNAME = TxtImplantName.Text.Trim();
        objClaimReimburseBO.DURSTAY = txtdurstay.Value.Trim();
        objClaimReimburseBO.ROOMRENT = txtrrent.Value.Trim();

        objClaimReimburseBO.MEDICINE = txtmedicine.Value.Trim();
        objClaimReimburseBO.SEREXPENCIES = txtexpen.Value.Trim();
        objClaimReimburseBO.INVCHARGES = txticharge.Value.Trim();
        objClaimReimburseBO.OTHERCHARGES = txtothers.Value.Trim();

        string packagename = "";
        string packagerate = "";
        if (TxtPackage.Text.Trim().Length > 3)
        {
            if (TxtSelrate.Value.Trim().Length > 0)
            {
                packagename = TxtPackage.Text.Trim();
                packagerate = TxtSelrate.Value.Trim();
            }
        }
        objClaimReimburseBO.PACKAGE_PRO = packagename;
        objClaimReimburseBO.PACKAGE_RATE = packagerate;
        objClaimReimburseBO.TREATMENTCOST = Convert.ToDecimal(txttcost.Value.Trim());
        objClaimReimburseBO.TCINWORDS = Txttcostwords.Text.Trim();

        string caseheet = txtcasheet.Value.Trim();
        if (caseheet.Length > 1000)
        {
            caseheet = caseheet.Substring(0, 1000);
        }

        objClaimReimburseBO.CASESHEET = caseheet;
        objClaimReimburseBO.USERID = Userid;
        objClaimReimburseBO.CUS_REQUEST = claimstatus;
        objClaimReimburseBO.CLAIMSTATUS = claimstatus;
        //new fields
        objClaimReimburseBO.HOSPREGNO = TxtHospRegno.Text.Trim();
        objClaimReimburseBO.HOSPSIZE = TxtHospSize.Text.Trim();
        objClaimReimburseBO.IMPLANTCHARGES = TxtImplantCharge.Text.Trim();
        objClaimReimburseBO.SURGEONFEES = TxtSurgeonFees.Text.Trim();

        objClaimReimburseBO.NURSECHARGES = TxtNursCharge.Text.Trim();
        objClaimReimburseBO.ICUCAP = TxtICUCharge.Value.Trim();
        objClaimReimburseBO.OTCHARGE = TxtOTcharge.Value.Trim();

        string enclosure = "";
        foreach (ListItem item in ChkBoxCheckList.Items)
        {
            if (item.Selected)
            {
                enclosure = enclosure + item.Text + "|";
            }
        }
        objClaimReimburseBO.ENCLOSEDDOC = enclosure;

        string visittype = "";
        if (claimtype.Equals("OP"))
        {
            visittype = Convert.ToString(RdoVisitType.SelectedValue);
        }
        objClaimReimburseBO.VISITTYPE = visittype;

        string Reffno = "";
        if (Request.QueryString["refno"] != null)
        {

            string uploadfile = "";
            string fileremarks = "";
            if (ViewState["Filedata"] != null)
            {
                DataTable filedt = (DataTable)ViewState["Filedata"];
                foreach (DataRow row in filedt.Rows)
                {
                    uploadfile = uploadfile + row["FILENAME"].ToString() + "|";
                    fileremarks = fileremarks + row["REMARKS"].ToString() + "|";
                }
            }
            objClaimReimburseBO.FILES = uploadfile;
            objClaimReimburseBO.FILE_REMARKS = fileremarks;
            objClaimReimburseBO.REFNO = Convert.ToString(Request.QueryString["refno"]);
        }
        else
        {
            //Reffno = new OracleParameter("@REFF_NO", OracleDbType.Varchar2);
            //Reffno.Direction = ParameterDirection.Output;
            //Reffno.Size = 30;
            //InsCmd.Parameters.Add(Reffno);
        }

        string message = "";
        try
        {
            string reff_no = string.Empty;
            reff_no = objReImbursementClaimsBAL.ReImbursementRequestUpdate(objClaimReimburseBO, reqType);
            //isTrue = true;
            //conn.Open();
            //txn = conn.BeginTransaction();
            //InsCmd.ExecuteNonQuery();            
            //txn.Commit();
            //conn.Close();

            if (Request.QueryString["refno"] != null)
            {
                message = "Request For  " + txtpname.Value + " Is Updated ... ";
                emailSend = true;
            }
            else
            {
                message = "Request For  " + txtpname.Value + " Is Submitted To " + DdlPayer.SelectedItem.Text + " ... ";
                 //reff_no = Reffno;
                if (reff_no.Length > 3)
                {
                    FileUpload[] FileCtrl = new FileUpload[5] { File1, File2, File3, File4, File5 };
                    TextBox[] FileRem = new TextBox[5] { txtremark1, txtremark2, txtremark3, txtremark4, txtremark5 };
                    string SaveLocationDir = ConfigurationManager.AppSettings["ClaimReImbFiles"] + "\\";

                    string filename = "";
                    string uploadfile = "";
                    string filerem = "";
                    string uploadfilerem = "";
                    string SaveLocation = "";

                    try
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            if (FileCtrl[i].HasFile)
                            {
                                filename = System.IO.Path.GetFileName(FileCtrl[i].PostedFile.FileName);
                                filerem = FileRem[i].Text.Trim();
                                if (filerem.Contains("|"))
                                {
                                    filerem = filerem.Replace("|", "");
                                }
                                if (filename.Contains("|"))
                                {
                                    filename = filename.Replace("|", "_");
                                }
                                if (filename.Contains("&"))
                                {
                                    filename = filename.Replace("&", "_");
                                }
                                if (filename.Contains("'"))
                                {
                                    filename = filename.Replace("'", "");
                                }
                                filename = reff_no + filename;
                                if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize))
                                {
                                    SaveLocation = SaveLocationDir + filename;
                                    FileCtrl[i].PostedFile.SaveAs(SaveLocation);
                                    uploadfile = uploadfile + filename + "|";
                                    uploadfilerem = uploadfilerem + filerem + "|";
                                }
                                else
                                {
                                    filename = "";
                                    message = message + " File " + FileCtrl[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than 5MB !";
                                }

                            }
                        }

                        objReImbursementClaimsBAL.UpdateClaimReImbusementUploadedFile(reff_no, uploadfile, uploadfilerem);
                        //InsCmd = new OracleCommand("Claimreimburse_File", conn);
                        //InsCmd.CommandType = CommandType.StoredProcedure;
                        //InsCmd.Parameters.Add("vrefno", reff_no);
                        //InsCmd.Parameters.Add("vFILES", uploadfile);
                        //InsCmd.Parameters.Add("vFILE_REMARKS", uploadfilerem);
                        //conn.Open();
                        //InsCmd.ExecuteNonQuery();
                        //conn.Close();
                        //InsCmd.Dispose();
                        emailSend = true;

                    }
                    finally
                    {                        
                        if (!emailSend)
                        {
                            message = message + " But File Upload transaction is failed Please check uploaded file data in Re-Request webform !!";
                        }

                    }
                }
            }

        }
        catch (System.Exception ex)
        {
            //txn.Rollback();
            message = "Your Request could not be submitted. Please check the data and Re-Submit !!";
            // message = ex.Message;

        }
        finally
        {
            MessageLBL.Text = message;

            Session["msg"] = message;
            if (emailSend)
                Server.Transfer("Claims.aspx");
        }

    }

    private bool FinalValidation()
    {
        string ctype = Convert.ToString(Request.QueryString["ctype"]);

        if (txtpname.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Patient Name !!";
            return false;
        }
        else if (txtage.Value.Trim().Length < 1)
        {
            MessageLBL.Text = "Please Enter Age !!";
            return false;
        }
        else if ((DdlPayer.SelectedIndex < 1) && (Request.QueryString["refno"] == null))
        {
            MessageLBL.Text = "Please Select a Payer !!";
            return false;
        }
        else if (DDLtpaZone.SelectedIndex < 1)
        {
            MessageLBL.Text = "Please Select Payer Zone !!";
            return false;
        }
        else if (txttpaid.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Payer/TPA/CGHS/ECHS Id  !!";
            return false;
        }
        else if (txtmobile.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Mobile No. !!";
            return false;
        }
        else if (txtpolno.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Policy No. !!";
            return false;
        }
        else if (txtaddr.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Address !!";
            return false;
        }
        else if (CityTB.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter City !!";
            return false;
        }
        else if (txtailment.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Admission Ailment !!";
            return false;
        }
        else if (PostalCodeTB.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter pincode !!";
            return false;
        }
        else if (TxtHospName.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Hoapital name !!";
            return false;
        }
        else if (txthospcity.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Hospital location !!";
            return false;
        }
        else if (txtFromDate.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Admission Date !!";
            return false;
        }
        else if (TxtDocName.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Doctor Name !!";
            return false;
        }

        else
        {
            return true;
        }

    }

    private void fillZone(string payercode)
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        try
        {
           
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            DDLtpaZone.Items.Insert(i, "Select Zone");
            DDLtpaZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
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
                DDLtpaZone.Items.Insert(0, "Select Zone");
                DDLtpaZone.Items[0].Value = "0";
            }
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }

    }

    private void FillClaimDetails()
    {
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        string refno = Convert.ToString(Request.QueryString["refno"]);

        //string sql = "select * from CLAIM_REIMBURSE where REFNO='" + refno + "'";                
        //OracleDataAdapter adpt = new OracleDataAdapter(sql, conn);
        DataTable claimdt = new DataTable();
        claimdt = objReImbursementClaimsBAL.FillRerequestDetails(refno);

        if (claimdt.Rows.Count > 0)
        {
            DataRow odr = claimdt.Rows[0];

            txtpname.Value = odr["PR_NAME"].ToString();


            string[] age = odr["PR_AGE"].ToString().Split(' ');
            txtage.Value = age[0];
            if (age.Length > 1)
            {
                if (DDlage.Items.FindByText(age[1]) != null)
                {
                    DDlage.Items.FindByText(age[1]).Selected = true;
                }
            }
            if (ddlsex.Items.FindByText(odr["PR_SEX"].ToString()) != null)
            {
                ddlsex.Items.FindByText(odr["PR_SEX"].ToString()).Selected = true;
            }
            LblPayer.Text = odr["PR_TPA"].ToString();
            ViewState["payercode"] = odr["PR_TPACODE"].ToString();
            fillZone(odr["PR_TPACODE"].ToString());
            if (DDLtpaZone.Items.FindByText(odr["TPAZONE"].ToString()) != null)
            {
                DDLtpaZone.Items.FindByText(odr["TPAZONE"].ToString()).Selected = true;
            }
            txttpaid.Value = odr["PR_TPAID"].ToString();
            TxtCGHSCardValidity.Text = odr["TOKEN_VAL"].ToString();
            TXTIPNum.Value = odr["PR_IPOPNO"].ToString();
            txtmobile.Value = odr["PR_MOBILE"].ToString();
            TxtPhone.Value = odr["PR_PHONE"].ToString();
            txtaddr.Value = odr["PR_ADD"].ToString();
            CityTB.Text = odr["PR_LOC"].ToString();
            CountryTB.Text = odr["PR_COUNTRY"].ToString();
            txtcorporate.Value = odr["PR_CORP"].ToString();
            txtEmpName.Value = odr["EMPLOYEENAME"].ToString();
            txtrelation.Value = odr["RELATION"].ToString();
            txtEmpID.Value = odr["PR_CORPID"].ToString();
            if (DdlInsComp.Items.FindByValue(odr["PR_INSCOMP"].ToString()) != null)
            {
                DdlInsComp.Items.FindByValue(odr["PR_INSCOMP"].ToString()).Selected = true;
            }
            txtpolno.Value = odr["PR_POLNO"].ToString();
            txtmail.Value = odr["PR_EMAIL"].ToString();
            PostalCodeTB.Text = odr["PR_PINCODE"].ToString();
            txtcardtype.Text = odr["PR_POLTYPE"].ToString();

            TxtHospName.Text = odr["HOSPNAME"].ToString();
            HidHospcode.Value = odr["HOSPCODE"].ToString();
            TxtProviderPhone.Text = odr["HOSP_PHONE"].ToString();
            txthospadd.Text = odr["HOSP_ADDRESS"].ToString();
            txthospcity.Text = odr["HOSP_LOC"].ToString();
            txtbankname.Text = odr["PR_BANK"].ToString();
            txtbankmicr.Text = odr["PR_MICRCODE"].ToString();
            txtbankac.Text = odr["PR_ACCNO"].ToString();
            txtbankcity.Text = odr["BANK_LOC"].ToString();

            txtailment.Value = odr["ADAILMENT"].ToString();
            txtdofpail.Value = odr["DURADAILMENT"].ToString();
            txtehistory.Value = odr["EARHISOFAILMENT"].ToString();
            txtcfinding.Value = odr["RELAVANTCLINFIND"].ToString();

            char[] ch = new char[] { '-' };
            string[] temArr = odr["ANYPREDIS"].ToString().Split(ch, 2);
            rbPredis.ClearSelection();
            if (rbPredis.Items.FindByValue(temArr[0].Trim()) != null)
            {
                rbPredis.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                rbPredis.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                TxtComplication.Text = temArr[1];
            }
            txtpdiagnosis1.Text = odr["PDIAGNOSIS1"].ToString();
            txtpdiagnosis2.Text = odr["PDIAGNOSIS2"].ToString();
            TxtICD1.Text = odr["ICD1"].ToString();
            TxtICD2.Text = odr["ICD2"].ToString();

            txtinvest.Value = odr["INVESTIGATION"].ToString();
            txtintensive.Value = odr["INTENSIVECARE"].ToString();
            txtmedical.Value = odr["MEDICALMANGEMENT"].ToString();
            txtsmanage.Value = odr["SURGICALMANAGEMENT"].ToString();
            txtprothers.Value = odr["OTHERTREATMENT"].ToString();
            TxtCPT1.Text = odr["CPTCODE1"].ToString();
            TxtCPT2.Text = odr["CPTCODE2"].ToString();
            TxtCPT3.Text = odr["CPTCODE3"].ToString();
            TxtCPT4.Text = odr["CPTCODE4"].ToString();
            TxtCPT5.Text = odr["CPTCODE5"].ToString();

            txtBP.Text = odr["BP"].ToString();
            txtCVS.Text = odr["CSV"].ToString();
            txtPA.Text = odr["PA"].ToString();
            txtRS.Text = odr["RS"].ToString();


            rbHT.ClearSelection();
            temArr = odr["HYPERTENSION"].ToString().Split(ch, 2);
            if (rbHT.Items.FindByValue(temArr[0].Trim()) != null)
            {
                rbHT.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                rbHT.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                txtHT.Text = temArr[1];
            }

            rbDiabetic.ClearSelection();
            temArr = odr["DIABETICS"].ToString().Split(ch, 2);
            if (rbDiabetic.Items.FindByValue(temArr[0].Trim()) != null)
            {
                rbDiabetic.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                rbDiabetic.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                txtDiabetic.Text = temArr[1];
            }

            rbHeart.ClearSelection();
            temArr = odr["HEARTDISEASE"].ToString().Split(ch, 2);
            if (rbHeart.Items.FindByValue(temArr[0].Trim()) != null)
            {
                rbHeart.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                rbHeart.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                txtHeart.Text = temArr[1];
            }
            rbCOPD.ClearSelection();
            temArr = odr["COPD"].ToString().Split(ch, 2);
            if (rbCOPD.Items.FindByValue(temArr[0].Trim()) != null)
            {
                rbCOPD.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                rbCOPD.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                txtcopd.Text = temArr[1];
            }

            rbSTD.ClearSelection();
            temArr = odr["STD"].ToString().Split(ch, 2);
            if (rbSTD.Items.FindByValue(temArr[0].Trim()) != null)
            {
                rbSTD.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                rbSTD.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                txtstd.Text = temArr[1];
            }
            rbAsthama.ClearSelection();
            temArr = odr["ASTHMA"].ToString().Split(ch, 2);
            if (rbAsthama.Items.FindByValue(temArr[0].Trim()) != null)
            {
                rbAsthama.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                rbAsthama.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                txtAsthama.Text = temArr[1];
            }

            rbDiseases.ClearSelection();
            temArr = odr["OTHERDISEAS"].ToString().Split(ch, 2);
            if (rbDiseases.Items.FindByValue(temArr[0].Trim()) != null)
            {
                rbDiseases.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                rbDiseases.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                txtDiseases.Text = temArr[1];
            }

            txtg.Value = odr["G"].ToString();
            txtp.Value = odr["P"].ToString();
            txtl.Value = odr["L"].ToString();
            txta.Value = odr["A"].ToString();
            txtlmp.Value = odr["LMP"].ToString();
            txtedd.Value = odr["EDD"].ToString();
            if (ddlexpected.Items.FindByText(odr["EXPECTED"].ToString()) != null)
            {
                ddlexpected.Items.FindByText(odr["EXPECTED"].ToString()).Selected = true;
            }
            txtinjuri.Value = odr["CAUSEOFINJURY"].ToString();
            txtinjurydate.Text = odr["DATEOFINJURY"].ToString().Replace("12:00:00 AM", "");
            rbDrugsIntox.ClearSelection();
            temArr = odr["ALCOHOL_DRUGS"].ToString().Split(ch, 2);
            if (rbDrugsIntox.Items.FindByValue(temArr[0].Trim()) != null)
            {
                rbDrugsIntox.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            if (temArr.Length == 2)
            {
                txtAlcoholDrug.Text = temArr[1];
            }

            rbDocCer.ClearSelection();
            if (rbDocCer.Items.FindByValue(odr["FIR"].ToString()) != null)
            {
                rbDocCer.Items.FindByValue(odr["FIR"].ToString()).Selected = true;
            }

            string admdate = odr["ADATE"].ToString().Trim();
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

            admdate = odr["DDATE"].ToString().Trim();
            adate = admdate.Split(' ');
            txtToDate.Value = adate[0];
            if (adate.Length > 2)
            {
                if (DdlAMPM1.Items.FindByText(adate[2]) != null)
                {
                    DdlAMPM1.Items.FindByText(adate[2]).Selected = true;
                }
                string[] time = adate[1].Split(':');
                if (DdlHour1.Items.FindByText(time[0]) != null)
                {
                    DdlHour1.Items.FindByText(time[0]).Selected = true;
                }
                TxtMin1.Text = time[1];
            }

            string[] roomtype = odr["ROOMTYPE"].ToString().Split('|');

            TxtRoomType.Value = roomtype[0];
            TxtRoomNo.Text = roomtype[1];
            TxtBedNo.Text = roomtype[2];

            TxtDocName.Text = odr["TREATDOCTOR"].ToString();
            txtregno.Value = odr["DOC_REGNO"].ToString();
            txtdphone.Value = odr["DOCPHONE"].ToString();
            txtdfee.Value = odr["DOCFEES"].ToString();
            TxtImplantName.Text = odr["IMPLANTNAME"].ToString();
            txtrrent.Value = odr["ROOMRENT"].ToString();
            txtdurstay.Value = odr["DURSTAY"].ToString();
            txtmedicine.Value = odr["MEDICINE"].ToString();
            txticharge.Value = odr["INVCHARGES"].ToString();
            txtexpen.Value = odr["SEREXPENCIES"].ToString();
            txtothers.Value = odr["OTHERCHARGES"].ToString();
            txttcost.Value = odr["TREATMENTCOST"].ToString();
            Txttcostwords.Text = odr["TCINWORDS"].ToString();
            txtcasheet.Value = odr["CASESHEET"].ToString();

            // new fields
            TxtHospRegno.Text = odr["HOSPREGNO"].ToString();
            TxtHospSize.Text = odr["HOSPSIZE"].ToString();
            TxtImplantCharge.Text = odr["IMPLANTCHARGES"].ToString();
            TxtSurgeonFees.Text = odr["SURGEONFEES"].ToString();
            TxtNursCharge.Text = odr["NURSECHARGES"].ToString();
            string[] chklist = odr["ENCLOSEDDOC"].ToString().Split('|');
            TxtOTcharge.Value = odr["OTCHARGE"].ToString();
            TxtICUCharge.Value = odr["ICUCAP"].ToString();

            for (int i = 0; i < chklist.Length; i++)
            {
                foreach (ListItem item in ChkBoxCheckList.Items)
                {
                    if (item.Text.Equals(chklist[i]))
                    {
                        item.Selected = true;
                        break;
                    }
                }
            }
            RdoVisitType.ClearSelection();
            if (RdoVisitType.Items.FindByValue(odr["VISITTYPE"].ToString()) != null)
            {
                RdoVisitType.Items.FindByValue(odr["VISITTYPE"].ToString()).Selected = true;
            }
            else
            {
                RdoVisitType.Items[0].Selected = true;
            }

            //bind upload files
            string uploadedfiles = odr["FILES"].ToString().Trim();
            string fileremarks = odr["FILE_REMARKS"].ToString().Trim();
            if (uploadedfiles.Length > 3)
            {
                string[] upfiles = uploadedfiles.Split('|');
                string[] remarks = fileremarks.Split('|');

                DataTable Filedt = new DataTable();
                Filedt.Columns.Add("FILENAME");
                Filedt.Columns.Add("REMARKS");
                for (int i = 0; i < upfiles.Length; i++)
                {
                    if (upfiles[i].Length > 3)
                    {
                        DataRow newrow = Filedt.NewRow();
                        newrow["FILENAME"] = upfiles[i];
                        newrow["REMARKS"] = remarks[i];
                        Filedt.Rows.Add(newrow);
                    }
                }
                GVUploadedFiles.DataSource = Filedt;
                GVUploadedFiles.DataBind();
                ViewState["Filedata"] = Filedt;
            }



            if (odr["CLAIMSTATUS"].ToString().Equals("CANCELLED"))
            {
                BtnSubmit.Visible = false;
                BtnUpload.Visible = false;
                File0.Visible = false;
                txtremark0.Visible = false;
                if (odr["CANCEL_REM"].ToString().Length > 3)
                {
                    LblCancelRem.Text = "Cancellation Remarks: " + odr["CANCEL_REM"].ToString() + "; Cancelled By " + odr["CANCELBY"].ToString();
                }

            }
            if (odr["TPARESPONSE"].ToString().Length > 3)
            {
                DivTPARes.Visible = true;
                lblClaimStatus.Text = odr["CLAIMSTATUS"].ToString();

                lblClaimapprovedBy.Text = odr["APPROVEDBY"].ToString().Trim();

                lblClaimNum.Text = odr["CLAIMNO"].ToString().Trim();
                lblClaimappamt.Text = odr["APPAMOUNT"].ToString().Trim();
                lblClaimamtinwords.Text = odr["APPAMOUNTWORDS"].ToString().Trim();
                lblClaimroomrent.Text = odr["TPAROOMRENT"].ToString().Trim();
                lbldoctorsfee.Text = odr["TPADOCTORFEE"].ToString().Trim();
                lblclaimothers.Text = odr["TPAOTHERCAPS"].ToString().Trim();
                lblClaimremarks.Text = odr["REMARKS"].ToString().Trim();

                string tparesponse = odr["TPARESPONSE"].ToString();
                if (tparesponse.Equals("APPROVED"))
                {
                    BtnSubmit.Visible = false;
                    BtnUpload.Visible = false;
                    File0.Visible = false;
                    txtremark0.Visible = false;
                }
                else if (tparesponse.Equals("DENIED"))
                {
                    ViewState["newclaimstatus"] = "RECONSIDER";
                }
                else if (tparesponse.Equals("NEED MORE INFO"))
                {
                    ViewState["newclaimstatus"] = "INFO SUBMITTED";
                }
            }
            else
            {
                DivTPARes.Visible = false;
            }

            //sql = "SELECT HID,CUS_REQUEST,refno,claimtype,CLAIMSTATUS,TPARESPONSE,TO_CHAR(DATETIME,'dd/MM/yyyy HH12:MI:SS AM') DATETIME,TO_CHAR(AUTHORIZEDTIME,'dd/MM/yyyy HH12:MI:SS AM') AUTHORIZEDTIME,TOTALAPPAMOUNT,approvedby FROM CLAIM_REIMBURSE_HIST where REFNO='" + refno + "' order by HID asc";
            //adpt = new OracleDataAdapter(sql, conn);
            claimdt = new DataTable();
            claimdt = objReImbursementClaimsBAL.FillReImbursementHistory(refno);
            //adpt.Fill(claimdt);
            HistoryGridView.DataSource = claimdt;
            HistoryGridView.DataBind();

        }
    
       

    }

    private void GetAffiliatedPayer()
    {
        objNewEntityBAL = new NewEntityBAL();
        objHelperBAL = new HelperBAL();
        DdlPayer.Items.AddRange(objHelperBAL.GetAffClaimReImburser());

        if (Application["AllInsuranceCompany"] == null)
        {
            Application["AllInsuranceCompany"] = objNewEntityBAL.GetALLInsuranceCompany();
        }
        DataTable AffDt = (DataTable)Application["AllInsuranceCompany"];
        DdlInsComp.DataSource = AffDt;
        DdlInsComp.DataTextField = AffDt.Columns[1].ToString();
        DdlInsComp.DataValueField = AffDt.Columns[0].ToString();
        DdlInsComp.DataBind();
        DdlInsComp.Items.Insert(0, "Select Insurance Comp.");

    }
}
