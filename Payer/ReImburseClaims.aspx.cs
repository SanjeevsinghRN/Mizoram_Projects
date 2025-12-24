using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;

public partial class Payer_ReImburseClaims : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ReImbursementClaimsBAL objReImbursementClaimsBAL = null;
    MasterVillageBAL objMasterVillageBAL = null;
    MasterCardBAL objMasterCardBAL = null;
    FamilyMasterBAL objFamilyMasterBAL = null;
    HelperBAL objHelperBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    MemberBAL objMemberBAL = null;

    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            Server.ScriptTimeout = 200; //Http Execution Timeout

            if (!IsPostBack)
            {
                objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
                objMasterVillageBAL = new MasterVillageBAL();
                objMasterCardBAL = new MasterCardBAL();
                objFamilyMasterBAL = new FamilyMasterBAL();
                objHelperBAL = new HelperBAL();

                string entitytype =Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                if ((entitytype != "I") && (entitytype != "T"))
                {
                    Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
                }
                else
                {
                    CBLIllnessReasons.Attributes.Add("onClick", "return CheckBoxListSelect()");
                    TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    BtnSubmit.Attributes.Add("onclick", "javascript:return FinalValidation();");
                    ddlsex.Attributes.Add("Onchange", "javascript:return ShowHideMaternity();");
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    txtmail.Attributes.Add("onBlur", "javascript:EmailIDChk();");

                    HtmlInputText[] HtmlTextBox = new HtmlInputText[] { txtage, txtmobile, txttcost, txtdfee, TxtICUCharge, txtrrent, txticharge, txtmedicine, txtothers, txtexpen, Txtdutydoctor, TxtConsumables, TxtBedsidecharges, TxtAnesthesia, TxtAsstSurgeon, txtdurstay, txtdphone };
                    TextBox[] AspTextBox = new TextBox[] { PostalCodeTB, txtbankmicr, txtbankac, TxtSurgeonFees, TxtNursCharge, TxtImplantCharge, TxtDiet };
                    for (int i = 0; i < HtmlTextBox.Length; i++)
                    {
                        HtmlTextBox[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                        HtmlTextBox[i].Attributes.Add("OnPaste", "javascript:return false;");
                    }
                    for (int i = 0; i < AspTextBox.Length; i++)
                    {
                        AspTextBox[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                        AspTextBox[i].Attributes.Add("OnPaste", "javascript:return false;");
                    }

                    TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4 };
                    DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4 };
                    HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4 };
                    HtmlInputHidden[] txtHidPackage = new HtmlInputHidden[] { TxtHidRebind, TxtHidRebind1, TxtHidRebind2, TxtHidRebind3, TxtHidRebind4 };

                    for (int i = 0; i < txtPackage.Length; i++)
                    {
                        txtPackage[i].Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                        txtPackage[i].Attributes.Add("onkeyup", "javascript:ValidatePackageAval(" + txtPackage[i].ClientID + "," + txtHidPackage[i].ClientID + ",event);");
                        txtPackage[i].Attributes.Add("onBlur", "javascript:ValidatePackagename(" + txtPackage[i].ClientID + "," + ddlpackgeRate[i].ClientID + ");");
                        ddlpackgeRate[i].Attributes.Add("onchange", "javascript:GetSelRate(" + ddlpackgeRate[i].ClientID + "," + txtHidRate[i].ClientID + ");");
                        txtPackage[i].Attributes.Add("onpaste", "JavaScript:return false;");
                    }

                    File0.Attributes.Add("OnChange", "javascript:FileExtValidate();");
                    File1.Attributes.Add("OnChange", "javascript:FileExtValidate();");
                    File2.Attributes.Add("OnChange", "javascript:FileExtValidate();");
                    File3.Attributes.Add("OnChange", "javascript:FileExtValidate();");
                    File4.Attributes.Add("OnChange", "javascript:FileExtValidate();");
                    File5.Attributes.Add("OnChange", "javascript:FileExtValidate();");
                    TxtHospName.Attributes.Add("OnKeyPress", "javascript:ClearHospcode();");

                    HtmlTextBox = null;
                    AspTextBox = null;
                    txtPackage = null;
                    ddlpackgeRate = null;
                    txtHidRate = null;
                    txtHidPackage = null;

                    string cachekey = "";
                    string claimtype = Convert.ToString(Request.QueryString["ctype"]);
                    MessageLBL.Text = "New ReImbursement " + claimtype + " Claim";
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
                        TR_TypeOfAnesthesia.Visible = false;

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

                        TR_Epilepsy.Visible = false;
                        TR_Congenital.Visible = false;
                        TR_Cancer.Visible = false;
                        TR_Arthritis.Visible = false;

                        TR_Roomtype.Visible = false;
                        TR_Implant.Visible = false;
                        TR_Roomrent.Visible = false;
                        TRVisitType.Visible = true;
                        TR_SurgeonFee.Visible = false;
                        TR_OTCharge.Visible = false;
                        TR_ICU.Visible = false;
                    }
                    else if (claimtype.Equals("SP"))
                    {
                        TR_special.Visible = true;
                        MessageLBL.Text = "New ReImbursement Special Claim";

                        cachekey = entitycode + "_EnablePayerSpecialClaimType";
                        if (Cache[cachekey] == null)
                        {
                            objReImbursementClaimsBAL.GetPayerSpecialClaimType(entitycode);
                        }
                        if (Convert.ToString(Cache[cachekey]) == "Y")
                        {
                            cachekey = entitycode + "_PayerSpecialClaimType";
                            DataTable SpClaimDt = (DataTable)Cache[cachekey];

                            CBSpecialClaim.DataSource = SpClaimDt;
                            CBSpecialClaim.DataTextField = Convert.ToString(SpClaimDt.Columns["CLAIMTYPE"]);
                            CBSpecialClaim.DataValueField = Convert.ToString(SpClaimDt.Columns["CLAIMTYPEID"]);
                            CBSpecialClaim.DataBind();
                        }

                    }

                    FillInsComp();
                    DataTable dt = new DataTable();

                    cachekey = entitycode + "EnablePayerVillage";
                    if (Cache[cachekey] == null)
                    {
                        objMasterVillageBAL.GetPayerVillage(entitycode);
                    }
                    string villageenable = Convert.ToString(Cache[cachekey]);
                    if (villageenable == "Y")
                    {
                        TxtVillage.Visible = true;
                        TR_Village.Visible = true;
                    }
                    else
                    {
                        TxtVillage.Visible = false;
                    }

                    bool flag = false;

                    cachekey = entitycode + "EnablePayerCardType";
                    if (Cache[cachekey] == null)
                    {
                        objMasterCardBAL.GetCardType(entitycode);
                    }
                    string cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        flag = true;
                        cachekey = entitycode + "_PayerCardType";
                        if (Cache[cachekey] == null)
                        {
                            objMasterCardBAL.GetCardType(entitycode);
                        }

                        dt = (DataTable)Cache[cachekey];
                        DdlFamilyCardType.DataSource = dt;
                        DdlFamilyCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                        DdlFamilyCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlFamilyCardType.DataBind();

                        DdlFamilyCardType.Items.Insert(0, "Select CardType");
                        DdlFamilyCardType.Items[0].Value = "0";

                    }
                    else
                    {
                        DdlFamilyCardType.Visible = false;
                    }

                    cachekey = entitycode + "EnablePayerFamilyType";
                    if (Cache[cachekey] == null)
                    {
                        objFamilyMasterBAL.GetFamilyType(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        flag = true;
                        cachekey = entitycode + "_PayerFamilyType";
                        if (Cache[cachekey] == null)
                        {
                            objFamilyMasterBAL.GetFamilyType(entitycode);
                        }
                        dt = (DataTable)Cache[cachekey];
                        DdlFamilyType.DataSource = dt;
                        DdlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                        DdlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                        DdlFamilyType.DataBind();

                        DdlFamilyType.Items.Insert(0, "Select Family Type");
                        DdlFamilyType.Items[0].Value = "0";
                    }
                    else
                    {
                        DdlFamilyType.Visible = false;
                    }

                    DdlRelation.Items.AddRange(objHelperBAL.GetRelation());

                    CBLIllnessReasons.Items.AddRange(objHelperBAL.GetPresentIllnessCause());
                    CBLAnesthesiaType.Items.AddRange(objHelperBAL.GetTypeofAnesthesia());
                    if (Request.QueryString["memberid"] != null)
                    {
                        string memberid = Convert.ToString(Request.QueryString["memberid"]);
                        if (memberid.Length > 2 && memberid.Length < 50)
                        {
                            if (objHelperBAL.CheckBlackList(memberid))
                            {
                                MessageLBL.Text = "Invalid Member Id !!";
                            }
                            else
                            {
                                FillMemberDetails(memberid);
                                txtpolno.Attributes.Add("ReadOnly", "True");
                            }
                        }
                    }
                    else if (Request.QueryString["refno"] != null)
                    {
                        string refno = Convert.ToString(Request.QueryString["refno"]);
                        if (refno.Length > 2 && refno.Length < 50)
                        {
                            if (objHelperBAL.CheckBlackList(refno))
                            {
                                MessageLBL.Text = "Invalid  Refno !!";
                                HistoryGridView.Visible = false;
                            }
                            else
                            {
                                MessageLBL.Text = claimtype + " Claim: " + refno;
                                TR_AddNewFile.Visible = true;
                                TR_FileHeaderRow.Visible = false;
                                TR_File1.Visible = false;
                                TR_File2.Visible = false;
                                TR_File3.Visible = false;
                                TR_File4.Visible = false;
                                TR_File5.Visible = false;
                                BtnSubmit.Text = "Re-Request";
                                FillRerequestDetails(refno);
                                txtpolno.Disabled = true;
                                txttpaid.Enabled = false;
                                BtnMemberSearch.Visible = false;
                            }
                        }
                    }
                }
            }
        }
    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            UpdateToDataBase();
        }
    }

    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        string orderid = Convert.ToString( Request.QueryString["refno"]);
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
                filerem = txtremark0.Text.Trim().Replace("|", "");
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

            //LblFileUpload.Text = "File " + filename + " is Saved !!";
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
#endregion

    #region PRIVATE METHODS

    private void FillInsComp()
    {
        objNewEntityBAL = new NewEntityBAL();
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

    private void FillMemberDetails(string memberid)
    {
        DataTable MembDt = null;

        string entitycode = Convert.ToString(Session["entitycode"]);
        string entityname = Convert.ToString(Session["entityname"]);

        objMemberBAL = new MemberBAL();
        MembDt = new DataTable();
        MembDt = objMemberBAL.FillMemberReImbursementDetails(memberid, entitycode);
        if (MembDt.Rows.Count > 0)
        {
            DataRow odr = MembDt.Rows[0];

            txtpname.Text = Convert.ToString(odr["MEMBERNAME"]);

            if (odr["ISPRIMARY"].ToString() == "Y")
            {
                txtEmpName.Value = Convert.ToString(odr["MEMBERNAME"]);

            }
            else
            {
                txtEmpName.Value = GetEmployeeName(odr["POLICYNO"].ToString());
            }

            txtcorporate.Value = Convert.ToString(odr["CORPORATENAME"]);
            TxtCGHSCardValidity.Text = Convert.ToString(odr["CARDVALIDITY"]);
            txtEmpID.Value = Convert.ToString(odr["EMP_NO"]);
            string[] age = Convert.ToString(odr["AGE"]).Split(' ');
            if (age.Length == 2)
            {
                txtage.Value = age[0].Trim();
                if (DDlage.Items.FindByText(age[1].Trim()) != null)
                {
                    DDlage.Items.FindByText(age[1].Trim()).Selected = true;
                }
            }
            else if (age.Length == 1)
            {
                txtage.Value = age[0].Trim();
            }

            string gender = Convert.ToString(odr["GENDER"]);
            if (ddlsex.Items.FindByText(gender) != null)
            {
                ddlsex.Items.FindByText(gender).Selected = true;
            }

            if (DdlRelation.Items.FindByText(Convert.ToString(odr["RELATION_EMP"])) != null)
            {
                DdlRelation.ClearSelection();
                DdlRelation.Items.FindByText(Convert.ToString(odr["RELATION_EMP"])).Selected = true;
            }
            else if (DdlRelation.Items.FindByValue(Convert.ToString(odr["RELATIONID_EMP"])) != null)
            {
                DdlRelation.ClearSelection();
                DdlRelation.Items.FindByValue(Convert.ToString(odr["RELATIONID_EMP"])).Selected = true;
            }
            //if (DdlVillage.Items.FindByText(Convert.ToString(odr["MEMB_VILLAGE"])) != null)
            //{
            //    DdlVillage.ClearSelection();
            //    DdlVillage.Items.FindByText(Convert.ToString(odr["MEMB_VILLAGE"])).Selected = true;
            //}
            TxtVillage.Text = Convert.ToString(odr["MEMB_VILLAGE"]);

            if (DdlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])) != null)
            {
                DdlFamilyType.ClearSelection();
                DdlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])).Selected = true;
            }

            if (DdlFamilyCardType.Items.FindByText(Convert.ToString(odr["CARDTYPE"])) != null)
            {
                DdlFamilyCardType.ClearSelection();
                DdlFamilyCardType.Items.FindByText(Convert.ToString(odr["CARDTYPE"])).Selected = true;
            }

            if (DdlInsComp.Items.FindByValue(Convert.ToString(odr["INSURANCE"])) != null)
            {
                DdlInsComp.ClearSelection();
                DdlInsComp.Items.FindByValue(Convert.ToString(odr["INSURANCE"])).Selected = true;
            }


            LblPayer.Text = entityname;
            Lblpayerzone.Text = Convert.ToString(odr["BRANCHZONE"]);
            txttpaid.Text = Convert.ToString(odr["MEMBERID"]);
            ////DdlRelation.ClearSelection();
            ////DdlRelation.Items.FindByValue("M").Selected = true;
            txtmobile.Value = Convert.ToString(odr["MEMB_MOB"]);
            txtcardtype.Text = Convert.ToString(odr["POLICYNAME"]);
            txtpolno.Value = Convert.ToString(odr["POLICYNO"]);
            txtaddr.Value = Convert.ToString(odr["ADDRESS"]);
            txtmail.Value = Convert.ToString(odr["EMAIL"]);
            CityTB.Text = Convert.ToString(odr["CITY"]);
            CountryTB.Text = Convert.ToString(odr["COUNTRY"]);
            PostalCodeTB.Text = Convert.ToString(odr["PINCODE"]);

            string[] tempArr = Convert.ToString(odr["HT"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (rbHT.Items.FindByValue(tempArr[0]) != null)
                {
                    rbHT.ClearSelection();
                    rbHT.Items.FindByValue(tempArr[0]).Selected = true;
                }
                txtHT.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                txtHT.Text = Convert.ToString(odr["HT"]);
            }

            tempArr = Convert.ToString(odr["DIABETIC"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (rbDiabetic.Items.FindByValue(tempArr[0]) != null)
                {
                    rbDiabetic.ClearSelection();
                    rbDiabetic.Items.FindByValue(tempArr[0]).Selected = true;
                }
                txtDiabetic.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                txtDiabetic.Text = Convert.ToString(odr["DIABETIC"]);
            }

            tempArr = Convert.ToString(odr["HEART"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (rbHeart.Items.FindByValue(tempArr[0]) != null)
                {
                    rbHeart.ClearSelection();
                    rbHeart.Items.FindByValue(tempArr[0]).Selected = true;
                }
                txtHeart.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                txtHeart.Text = Convert.ToString(odr["HEART"]);
            }

            tempArr = Convert.ToString(odr["COPD"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (rbCOPD.Items.FindByValue(tempArr[0]) != null)
                {
                    rbCOPD.ClearSelection();
                    rbCOPD.Items.FindByValue(tempArr[0]).Selected = true;
                }
                txtcopd.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                txtcopd.Text = Convert.ToString(odr["COPD"]);
            }

            tempArr = Convert.ToString(odr["STD"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (rbSTD.Items.FindByValue(tempArr[0]) != null)
                {
                    rbSTD.ClearSelection();
                    rbSTD.Items.FindByValue(tempArr[0]).Selected = true;
                }
                txtstd.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                txtstd.Text = Convert.ToString(odr["STD"]);
            }

            tempArr = Convert.ToString(odr["ASTHMA"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (rbAsthama.Items.FindByValue(tempArr[0]) != null)
                {
                    rbAsthama.ClearSelection();
                    rbAsthama.Items.FindByValue(tempArr[0]).Selected = true;
                }
                txtAsthama.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                txtAsthama.Text = Convert.ToString(odr["ASTHMA"]);
            }

            tempArr = Convert.ToString(odr["EPILEPSY"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (RadEpilepsy.Items.FindByValue(tempArr[0]) != null)
                {
                    RadEpilepsy.ClearSelection();
                    RadEpilepsy.Items.FindByValue(tempArr[0]).Selected = true;
                }
                TxtEpilepsy.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                TxtEpilepsy.Text = Convert.ToString(odr["EPILEPSY"]);
            }

            tempArr = Convert.ToString(odr["CANCER"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (RadCancer.Items.FindByValue(tempArr[0]) != null)
                {
                    RadCancer.ClearSelection();
                    RadCancer.Items.FindByValue(tempArr[0]).Selected = true;
                }
                TxtCancer.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                TxtCancer.Text = Convert.ToString(odr["CANCER"]);
            }


            tempArr = Convert.ToString(odr["ARTHRITIS"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (RadArthritis.Items.FindByValue(tempArr[0]) != null)
                {
                    RadArthritis.ClearSelection();
                    RadArthritis.Items.FindByValue(tempArr[0]).Selected = true;
                }
                TxtArthritis.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                TxtArthritis.Text = Convert.ToString(odr["ARTHRITIS"]);
            }

            if (RadCongDis.Items.FindByValue(Convert.ToString(odr["CONGDISEASE"])) != null)
            {
                RadCongDis.ClearSelection();
                RadCongDis.Items.FindByValue(Convert.ToString(odr["CONGDISEASE"])).Selected = true;
            }

            if (RadConsangMarriage.Items.FindByValue(Convert.ToString(odr["CONSANGMARRIAGE"])) != null)
            {
                RadConsangMarriage.ClearSelection();
                RadConsangMarriage.Items.FindByValue(Convert.ToString(odr["CONSANGMARRIAGE"])).Selected = true;
            }
            tempArr = Convert.ToString(odr["OTHERDIS"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (rbDiseases.Items.FindByValue(tempArr[0]) != null)
                {
                    rbDiseases.ClearSelection();
                    rbDiseases.Items.FindByValue(tempArr[0]).Selected = true;
                }
                txtDiseases.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                txtDiseases.Text = Convert.ToString(odr["OTHERDIS"]);
            }

            tempArr = Convert.ToString(odr["ALCOHOLDRUG"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (rbDrugsIntox.Items.FindByValue(tempArr[0]) != null)
                {
                    rbDrugsIntox.ClearSelection();
                    rbDrugsIntox.Items.FindByValue(tempArr[0]).Selected = true;
                }
                txtAlcoholDrug.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                txtAlcoholDrug.Text = Convert.ToString(odr["ALCOHOLDRUG"]);
            }

            tempArr = Convert.ToString(odr["SMOKING"]).Split('-');
            if (tempArr.Length > 2)
            {
                if (RdoSmoking.Items.FindByValue(tempArr[0]) != null)
                {
                    RdoSmoking.ClearSelection();
                    RdoSmoking.Items.FindByValue(tempArr[0]).Selected = true;
                }
                TxtSmoking.Text = tempArr[1] + " " + tempArr[2];
            }
            else
            {
                TxtSmoking.Text = Convert.ToString(odr["SMOKING"]);
            }

        }
        MembDt.Dispose();
    }

    private void FillRerequestDetails(string refno)
    {
        //string refno = Convert.ToString(Request.QueryString["refno"]);

        //string sql = "select * from CLAIM_REIMBURSE where REFNO=?";
        //OleDbCommand cmd = new OleDbCommand(sql, conn);
        //cmd.Parameters.AddWithValue("@vrefno", refno);
        //OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
        //DataTable claimdt = new DataTable();
        //adpt.Fill(claimdt);

        DataTable claimdt = new DataTable();
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        claimdt = objReImbursementClaimsBAL.FillRerequestDetails(refno);

        if (claimdt.Rows.Count > 0)
        {
            DataRow odr = claimdt.Rows[0];
            string claimtype = odr["CLAIMTYPE"].ToString();

            txtpname.Text = odr["PR_NAME"].ToString();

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
            Lblpayerzone.Text = odr["TPAZONE"].ToString();

            //if (DdlVillage.Items.FindByText(odr["VILLAGE"].ToString()) != null)
            //{
            //    DdlVillage.Items.FindByText(odr["VILLAGE"].ToString()).Selected = true;
            //}
            TxtVillage.Text = Convert.ToString(odr["VILLAGE"]);

            if (DdlFamilyCardType.Items.FindByText(odr["FAMILYCARDTYPE"].ToString()) != null)
            {
                DdlFamilyCardType.Items.FindByText(odr["FAMILYCARDTYPE"].ToString()).Selected = true;
            }
            if (DdlFamilyType.Items.FindByText(odr["FAMILYTYPE"].ToString()) != null)
            {
                DdlFamilyType.Items.FindByText(odr["FAMILYTYPE"].ToString()).Selected = true;
            }

            txttpaid.Text = odr["PR_TPAID"].ToString();
            TxtCGHSCardValidity.Text = odr["TOKEN_VAL"].ToString();
            TXTIPNum.Value = odr["PR_IPOPNO"].ToString();
            txtmobile.Value = odr["PR_MOBILE"].ToString();
            TxtPhone.Value = odr["PR_PHONE"].ToString();
            txtaddr.Value = odr["PR_ADD"].ToString();
            CityTB.Text = odr["PR_LOC"].ToString();
            CountryTB.Text = odr["PR_COUNTRY"].ToString();
            txtcorporate.Value = odr["PR_CORP"].ToString();
            txtEmpName.Value = odr["EMPLOYEENAME"].ToString();

            string[] relation = odr["RELATION"].ToString().Split('|');
            if (relation.Length > 0)
            {
                if (DdlRelation.Items.FindByValue(relation[0]) != null)
                {
                    DdlRelation.Items.FindByValue(relation[0]).Selected = true;
                }
            }
            else
            {
                DdlRelation.Items.FindByValue("M").Selected = true;
            }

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


            string[] spClaimList = odr["SP_CLAIMTYPE"].ToString().Split('|');
            for (int i = 0; i < spClaimList.Length; i++)
            {
                foreach (ListItem item in CBSpecialClaim.Items)
                {
                    if (item.Text.Equals(spClaimList[i]))
                    {
                        item.Selected = true;
                        break;
                    }
                }
            }

            string[] CauseIllnesList = odr["PRESENTILLNESSDUETO"].ToString().Split('|');
            for (int i = 0; i < CauseIllnesList.Length; i++)
            {
                foreach (ListItem item in CBLIllnessReasons.Items)
                {
                    if (item.Text.Equals(CauseIllnesList[i]))
                    {
                        item.Selected = true;
                        break;
                    }
                }
            }

            string[] AnesthesiaList = odr["TYPEOFANESTHESIA"].ToString().Split('|');
            for (int i = 0; i < AnesthesiaList.Length; i++)
            {
                foreach (ListItem item in CBLAnesthesiaType.Items)
                {
                    if (item.Text.Equals(AnesthesiaList[i]))
                    {
                        item.Selected = true;
                        break;
                    }
                }
            }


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
            Txtpulse.Text = odr["PULSE"].ToString();
            TxtCNS.Text = odr["CNS"].ToString();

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


            RadEpilepsy.ClearSelection();
            temArr = odr["EPILEPSY"].ToString().Split(ch, 2);
            if (RadEpilepsy.Items.FindByValue(temArr[0].Trim()) != null)
            {
                RadEpilepsy.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                RadEpilepsy.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                TxtEpilepsy.Text = temArr[1];
            }

            RadCancer.ClearSelection();
            temArr = odr["CANCER"].ToString().Split(ch, 2);
            if (RadCancer.Items.FindByValue(temArr[0].Trim()) != null)
            {
                RadCancer.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                RadCancer.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                TxtCancer.Text = temArr[1];
            }

            RadArthritis.ClearSelection();
            temArr = odr["ARTHRITIS"].ToString().Split(ch, 2);
            if (RadArthritis.Items.FindByValue(temArr[0].Trim()) != null)
            {
                RadArthritis.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            else
            {
                RadArthritis.Items.FindByValue("Not Mentioned").Selected = true;
            }
            if (temArr.Length == 2)
            {
                TxtArthritis.Text = temArr[1];
            }

            if (RadCongDis.Items.FindByValue(odr["CONGENT_DISEASE"].ToString().Trim()) != null)
            {
                RadCongDis.ClearSelection();
                RadCongDis.Items.FindByValue(odr["CONGENT_DISEASE"].ToString().Trim()).Selected = true;
            }
            if (RadConsangMarriage.Items.FindByValue(odr["CONSANG_MARRIAGE"].ToString().Trim()) != null)
            {
                RadConsangMarriage.ClearSelection();
                RadConsangMarriage.Items.FindByValue(odr["CONSANG_MARRIAGE"].ToString().Trim()).Selected = true;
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

            temArr = odr["ALCOHOL_DRUGS"].ToString().Split(ch, 2);
            if (rbDrugsIntox.Items.FindByValue(temArr[0].Trim()) != null)
            {
                rbDrugsIntox.ClearSelection();
                rbDrugsIntox.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            if (temArr.Length == 2)
            {
                txtAlcoholDrug.Text = temArr[1];
            }

            temArr = odr["SMOKING"].ToString().Split(ch, 2);
            if (RdoSmoking.Items.FindByValue(temArr[0].Trim()) != null)
            {
                RdoSmoking.ClearSelection();
                RdoSmoking.Items.FindByValue(temArr[0].Trim()).Selected = true;
            }
            if (temArr.Length == 2)
            {
                TxtSmoking.Text = temArr[1];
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

            if (roomtype.Length == 3)
            {
                TxtRoomType.Value = roomtype[0];
                TxtRoomNo.Text = roomtype[1];
                TxtBedNo.Text = roomtype[2];
            }
            else
            {
                TxtRoomType.Value = roomtype[0];
            }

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

            Txtdutydoctor.Value = odr["DUTYDOC_CHARGES"].ToString();
            TxtAsstSurgeon.Value = odr["ASSTSURGEON_CHARGES"].ToString();
            TxtAnesthesia.Value = odr["ANESTHESIA_CHARGES"].ToString();
            TxtBedsidecharges.Value = odr["BEDSIDE_CHARGES"].ToString();
            TxtConsumables.Value = odr["CONSUMABLES_CHARGES"].ToString();
            TxtDiet.Text = odr["DIET_CHARGES"].ToString();


            // new fields
            TxtHospRegno.Text = odr["HOSPREGNO"].ToString();
            TxtHospSize.Text = odr["HOSPSIZE"].ToString();
            TxtImplantCharge.Text = odr["IMPLANTCHARGES"].ToString();
            TxtSurgeonFees.Text = odr["SURGEONFEES"].ToString();
            TxtNursCharge.Text = odr["NURSECHARGES"].ToString();
            string[] chklist = odr["ENCLOSEDDOC"].ToString().Split('|');
            //TxtOTcharge.Value = odr["OTCHARGE"].ToString();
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

            //package Rate   

            if ((odr["PACKAGE_PRO"].ToString().Length > 2) && (odr["PACKAGE_RATE"].ToString().Length > 0))
            {
                TxtPackage.Text = odr["PACKAGE_PRO"].ToString();

                DdlPackageRate.Items.Insert(0, "Select");
                DdlPackageRate.Items[0].Value = "Select";
                DdlPackageRate.Items.Insert(1, odr["PACKAGE_RATE"].ToString());
                DdlPackageRate.Items[1].Value = odr["PACKAGE_RATE"].ToString();
                DdlPackageRate.Items[1].Selected = true;
                TxtHidRebind.Value = odr["PACKAGE_RATE"].ToString();
                TxtSelrate.Value = odr["PACKAGE_RATE"].ToString();
            }
            if ((odr["PACKAGE_PROC2"].ToString().Length > 2) && (odr["PACKAGE_RATE2"].ToString().Length > 0))
            {
                TxtPackage1.Text = odr["PACKAGE_PROC2"].ToString();
                DdlPackageRat1.Items.Insert(0, "Select");
                DdlPackageRat1.Items[0].Value = "Select";
                DdlPackageRat1.Items.Insert(1, odr["PACKAGE_RATE2"].ToString());
                DdlPackageRat1.Items[1].Value = odr["PACKAGE_RATE2"].ToString();
                DdlPackageRat1.Items[1].Selected = true;
                TxtHidRebind1.Value = odr["PACKAGE_RATE2"].ToString();
                TxtSelrate1.Value = odr["PACKAGE_RATE2"].ToString();
            }

            if ((odr["PACKAGE_PROC3"].ToString().Length > 2) && (odr["PACKAGE_RATE3"].ToString().Length > 0))
            {
                TxtPackage2.Text = odr["PACKAGE_PROC3"].ToString();

                DdlPackageRat2.Items.Insert(0, "Select");
                DdlPackageRat2.Items[0].Value = "Select";
                DdlPackageRat2.Items.Insert(1, odr["PACKAGE_RATE3"].ToString());
                DdlPackageRat2.Items[1].Value = odr["PACKAGE_RATE3"].ToString();
                DdlPackageRat2.Items[1].Selected = true;
                TxtHidRebind2.Value = odr["PACKAGE_RATE3"].ToString();
                TxtSelrate2.Value = odr["PACKAGE_RATE3"].ToString();
            }

            if ((odr["PACKAGE_PROC4"].ToString().Length > 2) && (odr["PACKAGE_RATE4"].ToString().Length > 0))
            {
                TxtPackage3.Text = odr["PACKAGE_PROC4"].ToString();

                DdlPackageRat3.Items.Insert(0, "Select");
                DdlPackageRat3.Items[0].Value = "Select";
                DdlPackageRat3.Items.Insert(1, odr["PACKAGE_RATE4"].ToString());
                DdlPackageRat3.Items[1].Value = odr["PACKAGE_RATE4"].ToString();
                DdlPackageRat3.Items[1].Selected = true;
                TxtHidRebind3.Value = odr["PACKAGE_RATE4"].ToString();
                TxtSelrate3.Value = odr["PACKAGE_RATE4"].ToString();
            }

            if ((odr["PACKAGE_PROC5"].ToString().Length > 2) && (odr["PACKAGE_RATE5"].ToString().Length > 0))
            {
                TxtPackage4.Text = odr["PACKAGE_PROC5"].ToString();

                DdlPackageRat4.Items.Insert(0, "Select");
                DdlPackageRat4.Items[0].Value = "Select";
                DdlPackageRat4.Items.Insert(1, odr["PACKAGE_RATE5"].ToString());
                DdlPackageRat4.Items[1].Value = odr["PACKAGE_RATE5"].ToString();
                DdlPackageRat4.Items[1].Selected = true;
                TxtHidRebind4.Value = odr["PACKAGE_RATE5"].ToString();
                TxtSelrate4.Value = odr["PACKAGE_RATE5"].ToString();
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
            //adpt = new OleDbDataAdapter(sql, conn);
            //claimdt = new DataTable();
            //adpt.Fill(claimdt);
            claimdt = objReImbursementClaimsBAL.FillReImbursementHistory(refno);
            if (claimdt.Rows.Count > 0)
            {
                HistoryGridView.DataSource = claimdt;
                HistoryGridView.DataBind();
            }
        }
        claimdt.Dispose();

    }

    private void UpdateToDataBase()
    {
        ClaimReimburseBO objClaimReimburseBO = new ClaimReimburseBO();
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();

        bool emailSend = false;
        bool isTrue = false;
        string tpaname = Convert.ToString(Session["entityname"]);
        string TPACode = Convert.ToString(Session["entitycode"]);
        string hospName = TxtHospName.Text.Trim();
        string hospCode = HidHospcode.Value.Trim();
        if (hospCode.Length < 3)
        {
            hospCode = "OTHERS";
        }
        string Userid = Convert.ToString(Session["userid"]);
        string pname = txtpname.Text.Trim();

        string tpazone = Lblpayerzone.Text.Trim();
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

        string causeofinj = txtinjuri.Value.Trim();
        if (causeofinj.Length > 300)
        {
            causeofinj = causeofinj.Substring(0, 300);
        }
        string claimtype = Request.QueryString["ctype"];

        string claimstatus = "";
        string reqType = "";
        if (Request.QueryString["refno"] != null)
        {
            reqType = "UPDATE";
            claimstatus = Convert.ToString(ViewState["newclaimstatus"]);
            TPACode = Convert.ToString(ViewState["payercode"]);
            tpaname = LblPayer.Text;
        }
        else
        {
            reqType = "REQUEST";
            claimstatus = "SUBMITTED";
        }

        objClaimReimburseBO.CLAIMTYPE = claimtype;
        objClaimReimburseBO.PR_NAME = pname;
        objClaimReimburseBO.PR_SEX = ddlsex.SelectedItem.Text;
        objClaimReimburseBO.PR_AGE = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;

        objClaimReimburseBO.PR_CORP = txtcorporate.Value.Trim();
        objClaimReimburseBO.EMPLOYEENAME = txtEmpName.Value.Trim();
        objClaimReimburseBO.PR_TPA = tpaname;
        objClaimReimburseBO.PR_TPACODE = TPACode;

        objClaimReimburseBO.PR_TPAID = txttpaid.Text.Trim();
        objClaimReimburseBO.TPAZONE = Lblpayerzone.Text.Trim();
        string relation = "";
        if (DdlRelation.SelectedIndex > 0)
        {
            relation = DdlRelation.SelectedItem.Value + "|" + DdlRelation.SelectedItem.Text;
        }
        objClaimReimburseBO.RELATION = relation;
        objClaimReimburseBO.TOKEN_VAL = TxtCGHSCardValidity.Text.Trim();

        objClaimReimburseBO.PR_CORPID = txtEmpID.Value.Trim();
        objClaimReimburseBO.PR_MOBILE = txtmobile.Value.Trim();
        objClaimReimburseBO.PR_PHONE = TxtPhone.Value.Trim();
        objClaimReimburseBO.PR_POLTYPE = txtcardtype.Text.Trim();

        objClaimReimburseBO.PR_POLNO = txtpolno.Value.Trim();
        objClaimReimburseBO.PR_IPOPNO = TXTIPNum.Value.Trim();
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
        string anypredis = Convert.ToString(rbPredis.SelectedValue) + "-" + TxtComplication.Text.Trim().Replace("-", " ");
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

        string hyperten = Convert.ToString(rbHT.SelectedValue) + "-" + txtHT.Text.Trim().Replace("-", " ");
        objClaimReimburseBO.HYPERTENSION = hyperten;
        string diabetics = Convert.ToString(rbDiabetic.SelectedValue) + "-" + txtDiabetic.Text.Trim().Replace("-", " ");
        objClaimReimburseBO.DIABETICS = diabetics;
        string heart = Convert.ToString(rbHeart.SelectedValue) + "-" + txtHeart.Text.Trim().Replace("-", " ");
        objClaimReimburseBO.HEARTDISEASE = heart;
        string copd = Convert.ToString(rbCOPD.SelectedValue) + "-" + txtcopd.Text.Trim().Replace("-", " ");
        objClaimReimburseBO.COPD = copd;

        string std = Convert.ToString(rbSTD.SelectedValue) + "-" + txtstd.Text.Trim().Replace("-", " ");
        objClaimReimburseBO.STD = std;
        string asthma = Convert.ToString(rbAsthama.SelectedValue) + "-" + txtAsthama.Text.Trim().Replace("-", " ");
        objClaimReimburseBO.ASTHMA = asthma;
        string others = Convert.ToString(rbDiseases.SelectedValue) + "-" + txtDiseases.Text.Trim().Replace("-", " ");
        objClaimReimburseBO.OTHERDISEAS = others;
        string alcohol = Convert.ToString(rbDrugsIntox.SelectedValue) + "-" + txtAlcoholDrug.Text.Trim().Replace("-", " ");
        objClaimReimburseBO.ALCOHOL_DRUGS = alcohol;

        objClaimReimburseBO.G = txtg.Value.Trim();
        objClaimReimburseBO.P = txtp.Value.Trim();
        objClaimReimburseBO.L = txtl.Value.Trim();
        objClaimReimburseBO.A = txta.Value.Trim();

        objClaimReimburseBO.LMP = txtlmp.Value.Trim();
        objClaimReimburseBO.EDD = txtedd.Value.Trim();
        objClaimReimburseBO.EXPECTED = Convert.ToString(ddlexpected.SelectedItem.Text);
        objClaimReimburseBO.CAUSEOFINJURY = causeofinj;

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

        string casesheet = txtcasheet.Value.Trim();
        if (casesheet.Length > 1000)
        {
            casesheet = casesheet.Substring(0, 1000);
        }
        objClaimReimburseBO.CASESHEET = casesheet;
        objClaimReimburseBO.USERID = Userid;
        objClaimReimburseBO.CUS_REQUEST = claimstatus;
        objClaimReimburseBO.CLAIMSTATUS = claimstatus;

        objClaimReimburseBO.HOSPREGNO = TxtHospRegno.Text.Trim();
        objClaimReimburseBO.HOSPSIZE = TxtHospSize.Text.Trim();
        objClaimReimburseBO.IMPLANTCHARGES = TxtImplantCharge.Text.Trim();
        objClaimReimburseBO.SURGEONFEES = TxtSurgeonFees.Text.Trim();

        objClaimReimburseBO.NURSECHARGES = TxtNursCharge.Text.Trim();
        objClaimReimburseBO.ICUCAP = TxtICUCharge.Value.Trim();
        objClaimReimburseBO.OTCHARGE = txtexpen.Value.Trim();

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

        string village = "";
        string familycardtype = "";
        string familytype = "";
        if (TxtVillage.Text.Trim().Length > 0)
        {
            village = TxtVillage.Text.Trim();
        }
        if (DdlFamilyCardType.SelectedIndex > 0)
        {
            familycardtype = DdlFamilyCardType.SelectedItem.Text;
        }
        if (DdlFamilyType.SelectedIndex > 0)
        {
            familytype = DdlFamilyType.SelectedItem.Text;
        }

        string SpecialClaimType = "";
        foreach (ListItem item in CBSpecialClaim.Items)
        {
            if (item.Selected)
            {
                SpecialClaimType = SpecialClaimType + item.Text + "|";
            }
        }
        SpecialClaimType = SpecialClaimType.Trim('|');
        string IllnessCause = "";
        foreach (ListItem item in CBLIllnessReasons.Items)
        {
            if (item.Selected)
            {
                IllnessCause = IllnessCause + item.Text + "|";
            }
        }
        IllnessCause = IllnessCause.Trim('|');
        string typeofanesthesia = "";
        foreach (ListItem item in CBLAnesthesiaType.Items)
        {
            if (item.Selected)
            {
                typeofanesthesia = typeofanesthesia + item.Text + "|";
            }
        }
        typeofanesthesia = typeofanesthesia.Trim('|');

        string Epilepsy = Convert.ToString(RadEpilepsy.SelectedValue) + "-" + TxtEpilepsy.Text.Trim().Replace("-", " ");
        string Cancer = Convert.ToString(RadCancer.SelectedValue) + "-" + TxtCancer.Text.Trim().Replace("-", " ");
        string Arthritis = Convert.ToString(RadArthritis.SelectedValue) + "-" + TxtArthritis.Text.Trim().Replace("-", " ");
        string CongenitalDisease = RadCongDis.SelectedValue;
        string ConsanguineousMarriage = RadConsangMarriage.SelectedValue;
        string SmokingHistory = Convert.ToString(RdoSmoking.SelectedValue) + "-" + TxtSmoking.Text.Trim().Replace("-", " ");

        string dutydoccharge = Txtdutydoctor.Value.Trim();
        string ansthesia = TxtAnesthesia.Value.Trim();
        string asstsurgeonfee = TxtAsstSurgeon.Value.Trim();
        string BedSide = TxtBedsidecharges.Value.Trim();
        string consumables = TxtConsumables.Value.Trim();
        string diet = TxtDiet.Text.Trim();

        decimal decDutydoccharge, decAnsthesia, decAsstsurgeonfee, decBedSide, decConsumables, decDiet, decICU;

        objClaimReimburseBO.VILLAGE = village;
        objClaimReimburseBO.FAMILYTYPE = familytype;
        objClaimReimburseBO.FAMILYCARDTYPE = familycardtype;

        objClaimReimburseBO.SP_CLAIMTYPE = SpecialClaimType;
        objClaimReimburseBO.PRESENTILLNESSDUETO = IllnessCause;
        objClaimReimburseBO.TYPEOFANESTHESIA = typeofanesthesia;
        objClaimReimburseBO.PULSE = Txtpulse.Text.Trim();

        objClaimReimburseBO.CNS = TxtCNS.Text.Trim();
        objClaimReimburseBO.CONGENT_DISEASE = CongenitalDisease;
        objClaimReimburseBO.CONSANG_MARRIAGE = ConsanguineousMarriage;
        objClaimReimburseBO.SMOKING = SmokingHistory;

        objClaimReimburseBO.EPILEPSY = Epilepsy;
        objClaimReimburseBO.CANCER = Cancer;
        objClaimReimburseBO.ARTHRITIS = Arthritis;
        Decimal.TryParse(dutydoccharge, out decDutydoccharge);
        objClaimReimburseBO.DUTYDOC_CHARGES = decDutydoccharge;

        Decimal.TryParse(asstsurgeonfee, out decAsstsurgeonfee);
        Decimal.TryParse(ansthesia, out decAnsthesia);
        Decimal.TryParse(TxtICUCharge.Value.Trim(), out decICU);
        Decimal.TryParse(BedSide, out decBedSide);
        Decimal.TryParse(consumables, out decConsumables);
        Decimal.TryParse(diet, out decDiet);

        objClaimReimburseBO.ASSTSURGEON_CHARGES = decAsstsurgeonfee;
        objClaimReimburseBO.ANESTHESIA_CHARGES = decAnsthesia;
        objClaimReimburseBO.ICU_CHARGES = decICU;
        objClaimReimburseBO.BEDSIDE_CHARGES = decBedSide;

        objClaimReimburseBO.CONSUMABLES_CHARGES = decConsumables;
        objClaimReimburseBO.DIET_CHARGES = decDiet;

        packagename = "";
        packagerate = "";
        if (TxtPackage1.Text.Trim().Length > 3)
        {
            if (TxtSelrate1.Value.Trim().Length > 0)
            {
                packagename = TxtPackage1.Text.Trim();
                packagerate = TxtSelrate1.Value.Trim();
            }
        }
        objClaimReimburseBO.PACKAGE_PROC2 = packagename;
        objClaimReimburseBO.PACKAGE_RATE2 = packagerate;

        packagename = "";
        packagerate = "";
        if (TxtPackage2.Text.Trim().Length > 3)
        {
            if (TxtSelrate2.Value.Trim().Length > 0)
            {
                packagename = TxtPackage2.Text.Trim();
                packagerate = TxtSelrate2.Value.Trim();
            }
        }

        objClaimReimburseBO.PACKAGE_PROC3 = packagename;
        objClaimReimburseBO.PACKAGE_RATE3 = packagerate;

        packagename = "";
        packagerate = "";
        if (TxtPackage3.Text.Trim().Length > 3)
        {
            if (TxtSelrate3.Value.Trim().Length > 0)
            {
                packagename = TxtPackage3.Text.Trim();
                packagerate = TxtSelrate3.Value.Trim();
            }
        }
        objClaimReimburseBO.PACKAGE_PROC4 = packagename;
        objClaimReimburseBO.PACKAGE_RATE4 = packagerate;
        packagename = "";
        packagerate = "";
        if (TxtPackage4.Text.Trim().Length > 3)
        {
            if (TxtSelrate4.Value.Trim().Length > 0)
            {
                packagename = TxtPackage4.Text.Trim();
                packagerate = TxtSelrate4.Value.Trim();
            }
        }
        objClaimReimburseBO.PACKAGE_PROC5 = packagename;
        objClaimReimburseBO.PACKAGE_RATE5 = packagerate;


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


        string message = "";
        try
        {
            string reff_no = string.Empty;
            reff_no = objReImbursementClaimsBAL.ReImbursementRequestUpdate(objClaimReimburseBO, reqType);
            isTrue = true;

            if (Request.QueryString["refno"] != null)
            {
                message = "Claim Re-Imbursement Request Re-Request For  " + txtpname.Text + " Is Submitted ... ";
                emailSend = true;
            }
            else
            {
                message = "Claim Re-Imbursement Request For  " + txtpname.Text + " Is Submitted ... ";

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
            message = "Your Request could not be submitted. Please check the data and Re-Submit !!";
            MessageLBL.Text = message;
        }
        finally
        {
            if (isTrue)
            {
                string ref_no = Request.QueryString["refno"];
                if ((Request.QueryString["memberid"] != null) || (Request.QueryString["refno"] != null))
                {
                    Session["msg"] = message;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('PayerMemberInfo.aspx?memberid=" + txttpaid.Text.Trim() + "','_parent','menubar=1,scrollbars=1,resizable=1');", true);
                }
                else
                {
                    MessageLBL.Text = message;
                    ResetFields();
                }
            }
        }
    }

    private bool FinalValidation()
    {
        string claimtype = Request.QueryString["ctype"];

        if (txtpname.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Patient Name !!";
            return false;
        }
        else if (txtage.Value.Trim().Length < 1)
        {
            MessageLBL.Text = "Please Enter Age !!";
            return false;
        }
        else if (txttpaid.Text.Trim().Length < 1)
        {
            MessageLBL.Text = "Please Enter Payer/TPA/CGHS/ECHS Id  !!";
            return false;
        }
        else if (txtmobile.Value.Trim().Length < 10)
        {
            MessageLBL.Text = "Please Enter Mobile No. !!";
            return false;
        }
        else if (txtpolno.Value.Trim().Length < 1)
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
        else if (txtailment.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Admission Ailment !!";
            return false;
        }
        else if (claimtype.Equals("IP") && txtpdiagnosis1.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Provisional Diagnosis !!";
            return false;
        }
        else if (claimtype.Equals("IP") && txtinvest.Value.Trim().Length < 3 && txtintensive.Value.Trim().Length < 3 && txtmedical.Value.Trim().Length < 3 && txtsmanage.Value.Trim().Length < 3 && txtprothers.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Atleast One Line of Treatment !!";
            return false;
        }
        else if (txtFromDate.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Admission Date !!";
            return false;
        }
        else if (claimtype.Equals("IP") && txtToDate.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Expected Discharge Date !!";
            return false;
        }
        else if (claimtype.Equals("IP") && TxtRoomType.Value.Trim().Length < 1)
        {
            MessageLBL.Text = "Please Enter Room/Ward Type !!";
            return false;
        }
        else if (TxtDocName.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Doctor Name !!";
            return false;
        }
        else if (claimtype.Equals("IP") && txtrrent.Value.Trim().Length < 2)
        {
            MessageLBL.Text = "Please Enter Room Rent !!";
            return false;
        }
        else if (txttcost.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Treatment Cost !!";
            return false;
        }


        HtmlInputText[] HtmlTextBox = new HtmlInputText[] { txttcost, txtdfee, TxtICUCharge, txtrrent, txticharge, txtmedicine, txtothers, txtexpen, Txtdutydoctor, TxtConsumables, TxtBedsidecharges, TxtAnesthesia, TxtAsstSurgeon, txtdurstay };
        TextBox[] AspTextBox = new TextBox[] { TxtSurgeonFees, TxtNursCharge, TxtImplantCharge, TxtDiet };
        double result = 0;
        for (int i = 0; i < HtmlTextBox.Length; i++)
        {
            if (HtmlTextBox[i].Value.Trim().Length > 0)
            {
                if (!Double.TryParse(HtmlTextBox[i].Value.Trim(), out result))
                {
                    MessageLBL.Text = "Please Enter Charges in Numbers !!";
                    return false;
                }
            }
        }
        for (int i = 0; i < AspTextBox.Length; i++)
        {
            if (AspTextBox[i].Text.Trim().Length > 0)
            {
                if (!Double.TryParse(AspTextBox[i].Text.Trim(), out result))
                {
                    MessageLBL.Text = "Please Enter Charges in Numbers !!";
                    return false;
                }
            }
        }

        HtmlTextBox = null;
        AspTextBox = null;

        return true;
    }

    private void ResetFields()
    {

        txtpname.Text = "";
        txtmail.Value = "";
        txtmobile.Value = "";
        ddlsex.ClearSelection();
        txtcorporate.Value = "";
        txtEmpID.Value = "";
        txttpaid.Text = "";
        TXTIPNum.Value = "";
        txtmobile.Value = "";
        txtcardtype.Text = "";
        txtpolno.Value = "";
        txtaddr.Value = "";
        txtmail.Value = "";
        txtEmpName.Value = "";
        DdlRelation.ClearSelection();
        txtage.Value = "";
        CityTB.Text = "";
        CountryTB.Text = "";
        PostalCodeTB.Text = "";
        TxtVillage.Text = "";

        txtailment.Value = "";
        txtdofpail.Value = "";
        txtehistory.Value = "";
        txtcfinding.Value = "";
        txtpdiagnosis1.Text = "";
        txtpdiagnosis2.Text = "";
        txtinvest.Value = "";
        txtintensive.Value = "";
        txtmedical.Value = "";
        txtsmanage.Value = "";
        txtprothers.Value = "";
        txtFromDate.Value = "";
        txtToDate.Value = "";
        TxtRoomType.Value = "";
        TxtRoomNo.Text = "";
        TxtBedNo.Text = "";
        TxtDocName.Text = "";
        TxtCGHSCardValidity.Text = "";

        txtremark1.Text = "";
        txtremark2.Text = "";
        txtremark3.Text = "";
        txtremark4.Text = "";

        TxtPackage.Text = "";
        TxtSelrate.Value = "";
        TxtHidRebind.Value = "";
        DdlPackageRate.Items.Clear();

        TxtComplication.Text = "";
        TxtICD1.Text = "";
        TxtICD2.Text = "";
        TxtCPT1.Text = "";
        TxtCPT2.Text = "";
        TxtCPT3.Text = "";
        TxtCPT4.Text = "";
        TxtCPT5.Text = "";

        txtBP.Text = "";
        txtCVS.Text = "";
        txtPA.Text = "";
        txtRS.Text = "";

        txtHT.Text = "";
        txtDiabetic.Text = "";
        txtcopd.Text = "";
        txtAsthama.Text = "";
        txtHeart.Text = "";
        txtstd.Text = "";
        txtDiseases.Text = "";
        txtg.Value = "";
        txtp.Value = "";
        txtl.Value = "";
        txta.Value = "";
        txtlmp.Value = "";
        txtedd.Value = "";
        ddlexpected.ClearSelection();
        txtinjuri.Value = "";
        txtinjurydate.Text = "";
        txtdphone.Value = "";
        txtdurstay.Value = "";
        txtregno.Value = "";
        TxtImplantName.Text = "";
        txtrrent.Value = "";
        txtdfee.Value = "";

        txtmedicine.Value = "";
        txticharge.Value = "";
        txtexpen.Value = "";
        txtothers.Value = "";
        txttcost.Value = "";
        Txttcostwords.Text = "";
        txtcasheet.Value = "";
        txtAlcoholDrug.Text = "";
        DdlInsComp.ClearSelection();

        rbPredis.ClearSelection();
        rbPredis.Items[2].Selected = true;
        rbHT.ClearSelection();
        rbHT.Items[2].Selected = true;

        rbDiabetic.ClearSelection();
        rbDiabetic.Items[2].Selected = true;
        rbHeart.ClearSelection();
        rbHeart.Items[2].Selected = true;
        rbCOPD.ClearSelection();
        rbCOPD.Items[2].Selected = true;
        rbSTD.ClearSelection();
        rbSTD.Items[2].Selected = true;
        rbAsthama.ClearSelection();
        rbAsthama.Items[2].Selected = true;
        rbDiseases.ClearSelection();
        rbDiseases.Items[2].Selected = true;
        rbDrugsIntox.ClearSelection();
        rbDrugsIntox.Items[1].Selected = true;

    }

    public String GetEmployeeName(String PolicyNo)
    {
        String EmployeeName = "";

        try
        {
            EmployeeName = objMemberBAL.GetEmployeeName(PolicyNo);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return EmployeeName;
    }
    #endregion
}