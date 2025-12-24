using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.IO;

public partial class Payer_PreAuthPayer : System.Web.UI.Page
{
    #region PRIVATE FIELDS 
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    PreAuthBAL objPreAuthBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    ZoneBAL objZoneBAL = null;
    MemberBAL objMemberBAL = null;
    HelperBAL objHelperBAL = null;
    MasterVillageBAL objMasterVillageBAL = null;
    MasterCardBAL objMasterCardBAL = null;
    FamilyMasterBAL objFamilyMasterBAL = null;
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int Uploadinmb = 0;
    #endregion

    #region PRIVATE FUNCTIONS 
    private void GetAffiliatedProvider()
    {
        DataTable getAffTPAdT = null;
        DataTable zonedt = null;

        try
        {
            objNewEntityBAL = new NewEntityBAL();
            objZoneBAL = new ZoneBAL();
            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";
            getAffTPAdT = new DataTable();

            if (Application["AllInsuranceCompany"] == null)
            {
                Application["AllInsuranceCompany"] = objNewEntityBAL.GetALLInsuranceCompany();
            }

            getAffTPAdT = (DataTable)Application["AllInsuranceCompany"];
            DdlInsComp.DataSource = getAffTPAdT;
            DdlInsComp.DataTextField = getAffTPAdT.Columns[1].ToString();
            DdlInsComp.DataValueField = getAffTPAdT.Columns[0].ToString();
            DdlInsComp.DataBind();
            DdlInsComp.Items.Insert(0, "Select Insurance Comp.");
            getAffTPAdT.Dispose();

            if (Request.QueryString.Count == 0)
            {
                bool isPayerZone = false;
                int i = 0;

                if (Cache["AffZone"] == null)
                {
                    objZoneBAL.GetAffZone();
                }

                zonedt = new DataTable();
                zonedt = (DataTable)Cache["AffZone"];

                foreach (DataRow row in zonedt.Rows)
                {
                    if (row["PAYERCODE"].ToString().Equals(entitycode))
                    {
                        isPayerZone = true;
                        string[] Zonename = row["ZONENAME"].ToString().Split('|');

                        if (Zonename.Length == 1)
                        {
                            Lblpayerzone.Visible = true;
                            DDLtpaZone.Visible = false;
                            Lblpayerzone.Text = Zonename[0];
                        }
                        else
                        {
                            if (Zonename.Length > 1)
                            {
                                Lblpayerzone.Visible = false;
                                DDLtpaZone.Visible = true;

                                for (int j = 0; j < Zonename.Length; j++)
                                {
                                    DDLtpaZone.Items.Insert(j, Zonename[j]);
                                    DDLtpaZone.Items[j].Value = Zonename[j];
                                }

                                DDLtpaZone.Items.Insert(0, "Select TPA Zone");
                                DDLtpaZone.Items[0].Value = "0";
                            }
                        }
                        break;
                    }
                }
                if (!isPayerZone)
                {
                    Lblpayerzone.Visible = false;
                    DDLtpaZone.Visible = true;

                    if (Application["TPAZONE"] == null)
                    {
                        Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                    }

                    zonedt = (DataTable)Application["TPAZONE"];
                    DDLtpaZone.DataSource = zonedt;
                    DDLtpaZone.DataTextField = zonedt.Columns[0].ToString();
                    DDLtpaZone.DataValueField = zonedt.Columns[0].ToString();
                    DDLtpaZone.DataBind();
                    DDLtpaZone.Items.Insert(0, "Select TPA Zone");
                    DDLtpaZone.Items[0].Value = "0";
                }
            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (zonedt != null) zonedt.Dispose();
        }
    }

    private void FillMemberDetails(string memberid)
    {
        DataTable MembDt = null;

        try
        {
            objMemberBAL = new MemberBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);

            MembDt = objMemberBAL.GetMemberDetails(memberid, entitycode);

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
                    txtEmpName.Value = objMemberBAL.GetEmployeeName(odr["POLICYNO"].ToString());
                }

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
                //if (DdlVillage.Items.FindByText(Convert.ToString(odr["MEMB_VILLAGE"])) != null)
                //{
                //    DdlVillage.Items.FindByText(Convert.ToString(odr["MEMB_VILLAGE"])).Selected = true;
                //}
                TxtVillage.Text = Convert.ToString(odr["MEMB_VILLAGE"]);
                TxtDistrict.Text = Convert.ToString(odr["MEMB_DISTRICT"]);

                Lblpayerzone.Text = Convert.ToString(odr["BRANCHZONE"]);
                txttpaid.Value = Convert.ToString(odr["MEMBERID"]);

                if (DdlRelation.Items.FindByValue(Convert.ToString(odr["RELATIONID_EMP"])) != null)
                {
                    DdlRelation.Items.FindByValue(Convert.ToString(odr["RELATIONID_EMP"])).Selected = true;
                }
                if (DdlFamilyCardType.Items.FindByText(Convert.ToString(odr["CARDTYPE"])) != null)
                {
                    DdlFamilyCardType.Items.FindByText(Convert.ToString(odr["CARDTYPE"])).Selected = true;
                }
                if (DdlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])) != null)
                {
                    DdlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])).Selected = true;
                }
                if (DdlInsComp.Items.FindByValue(Convert.ToString(odr["INSURANCE"])) != null)
                {
                    DdlInsComp.Items.FindByValue(Convert.ToString(odr["INSURANCE"])).Selected = true;
                }

                txtmobile.Value = Convert.ToString(odr["MEMB_MOB"]);
                txtcardtype.Text = Convert.ToString(odr["POLICYNAME"]);
                txtpolno.Value = Convert.ToString(odr["POLICYNO"]);
                txtaddr.Value = Convert.ToString(odr["ADDRESS"]);
                txtmail.Value = Convert.ToString(odr["EMAIL"]);
                CityTB.Text = Convert.ToString(odr["CITY"]);
                CountryTB.Text = Convert.ToString(odr["COUNTRY"]);
                PostalCodeTB.Text = Convert.ToString(odr["PINCODE"]);
                TxtCGHSCardValidity.Text = Convert.ToString(odr["POLICY_CLOSEDATE1"]);
                txtEmpID.Value = Convert.ToString(odr["EMP_NO"]);
                TxtState.Text = Convert.ToString(odr["STATE"]);


                string[] tempArr = Convert.ToString(odr["HT"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (rbHT.Items.FindByValue(tempArr[0]) != null)
                    {
                        rbHT.ClearSelection();
                        rbHT.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    txtHT.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        txtHT.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    txtHT.Text = Convert.ToString(odr["HT"]);
                }

                tempArr = Convert.ToString(odr["DIABETIC"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (rbDiabetic.Items.FindByValue(tempArr[0]) != null)
                    {
                        rbDiabetic.ClearSelection();
                        rbDiabetic.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    txtDiabetic.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        txtDiabetic.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    txtDiabetic.Text = Convert.ToString(odr["DIABETIC"]);
                }

                tempArr = Convert.ToString(odr["HEART"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (rbHeart.Items.FindByValue(tempArr[0]) != null)
                    {
                        rbHeart.ClearSelection();
                        rbHeart.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    txtHeart.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        txtHeart.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    txtHeart.Text = Convert.ToString(odr["HEART"]);
                }

                tempArr = Convert.ToString(odr["COPD"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (rbCOPD.Items.FindByValue(tempArr[0]) != null)
                    {
                        rbCOPD.ClearSelection();
                        rbCOPD.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    txtcopd.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        txtcopd.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    txtcopd.Text = Convert.ToString(odr["COPD"]);
                }

                tempArr = Convert.ToString(odr["STD"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (rbSTD.Items.FindByValue(tempArr[0]) != null)
                    {
                        rbSTD.ClearSelection();
                        rbSTD.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    txtstd.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        txtstd.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    txtstd.Text = Convert.ToString(odr["STD"]);
                }

                tempArr = Convert.ToString(odr["ASTHMA"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (rbAsthama.Items.FindByValue(tempArr[0]) != null)
                    {
                        rbAsthama.ClearSelection();
                        rbAsthama.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    txtAsthama.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        txtAsthama.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    txtAsthama.Text = Convert.ToString(odr["ASTHMA"]);
                }

                tempArr = Convert.ToString(odr["OTHERDIS"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (rbDiseases.Items.FindByValue(tempArr[0]) != null)
                    {
                        rbDiseases.ClearSelection();
                        rbDiseases.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    txtDiseases.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        txtDiseases.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    txtDiseases.Text = Convert.ToString(odr["OTHERDIS"]);
                }

                tempArr = Convert.ToString(odr["ALCOHOLDRUG"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (rbDrugsIntox.Items.FindByValue(tempArr[0]) != null)
                    {
                        rbDrugsIntox.ClearSelection();
                        rbDrugsIntox.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    txtAlcoholDrug.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        txtAlcoholDrug.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    txtAlcoholDrug.Text = Convert.ToString(odr["ALCOHOLDRUG"]);
                }

                tempArr = Convert.ToString(odr["EPILEPSY"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (RadEpilepsy.Items.FindByValue(tempArr[0]) != null)
                    {
                        RadEpilepsy.ClearSelection();
                        RadEpilepsy.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    TxtEpilepsy.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        TxtEpilepsy.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    TxtEpilepsy.Text = Convert.ToString(odr["EPILEPSY"]);
                }

                tempArr = Convert.ToString(odr["CANCER"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (RadCancer.Items.FindByValue(tempArr[0]) != null)
                    {
                        RadCancer.ClearSelection();
                        RadCancer.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    TxtCancer.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        TxtCancer.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    TxtCancer.Text = Convert.ToString(odr["CANCER"]);
                }

                tempArr = Convert.ToString(odr["ARTHRITIS"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (RadArthritis.Items.FindByValue(tempArr[0]) != null)
                    {
                        RadArthritis.ClearSelection();
                        RadArthritis.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    TxtArthritis.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        TxtArthritis.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    TxtArthritis.Text = Convert.ToString(odr["ARTHRITIS"]);
                }

                tempArr = Convert.ToString(odr["CONGDISEASE"]).Split('-');
                if (tempArr.Length >= 1)
                {
                    if (RadCongDis.Items.FindByValue(tempArr[0]) != null)
                    {
                        RadCongDis.ClearSelection();
                        RadCongDis.Items.FindByValue(tempArr[0]).Selected = true;
                    }

                }

                tempArr = Convert.ToString(odr["CONSANGMARRIAGE"]).Split('-');
                if (tempArr.Length >= 1)
                {
                    if (RadConsangMarriage.Items.FindByValue(tempArr[0]) != null)
                    {
                        RadConsangMarriage.ClearSelection();
                        RadConsangMarriage.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                }

                tempArr = Convert.ToString(odr["SMOKING"]).Split('-');
                if (tempArr.Length > 1)
                {
                    if (RdoSmoking.Items.FindByValue(tempArr[0]) != null)
                    {
                        RdoSmoking.ClearSelection();
                        RdoSmoking.Items.FindByValue(tempArr[0]).Selected = true;
                    }
                    TxtSmoking.Text = tempArr[1];
                    if (tempArr.Length > 2)
                    {
                        TxtSmoking.Text += " " + tempArr[2];
                    }
                }
                else
                {
                    TxtSmoking.Text = Convert.ToString(odr["SMOKING"]);
                }

                #region CORPORATE COMMENTED
                ////string corpid = Convert.ToString(odr["CORPORATE"]);
                ////if (corpid.Length > 3)
                ////{
                ////    if (Application["AllCorporate"] == null)
                ////    {
                ////        Application["AllCorporate"] = Helper.GetALLCorporate();
                ////    }
                ////    DataTable corpdt = (DataTable)Application["AllCorporate"];
                ////    foreach (DataRow row in corpdt.Rows)
                ////    {
                ////        if (row["entitycode"].ToString().Equals(corpid))
                ////        {
                ////            txtcorporate.Text = row["entityname"].ToString();
                ////            break;
                ////        }
                ////    }
                ////}
                #endregion
            }
        }
        finally
        {
            if (MembDt != null) MembDt.Dispose();
            objMemberBAL = null;
        }
    }

    private void CustomizeLabelHeader(string TPACodeY)
    {
        objHelperBAL = new HelperBAL();

        if (objHelperBAL.GetYeshswiniTPACode(TPACodeY))
        {
            LblEmployer.Text = "Cooperative Society Name<sup>*</sup>";
            Lblpayerzone_H.Text = "Payer Zone";
            LblTokenVal.Text = "Membership Date [dd/MM/yyyy]";
            LblFamilyType.Text = "Poverty Line<sup>*</sup>";
            TBWEACECorporate.WatermarkText = "Enter Cooperative Society Name";
            LblPackageH1.Text = "Treatment/Procedure Code & Package 1<sup>*</sup>";
            LblTpaid_H.Text = "Family Card No./Membership ID#<sup>*</sup>";
            TxtHisMandatory.Value = "Y";
            LblEmployee.Text = "Main Member Name<sup>*</sup>";
            LblRoomCharge_H.Text = "Room Charges/Day";
            //LblMembCast.Text = "Member Caste/Category<sup>*</sup>";
            LblOccupation.Text = "Main Member Occupation<sup>*</sup>";
            //   LblRelation.Text = "Relation with Primary Insured/Main Member<sup>*</sup>";
            // LblPrmNum.Text = "Premium paid receipt number<sup>*</sup>";
            //   LblVillageH.Text = "Patient Village<sup>*</sup>";
            //   LblCity.Text = "Patient City/Taluk<sup>*</sup>";
            //  LblPatDistrict.Text = "Patient District<sup>*</sup>";
            ///   LblAddress.Text = "Address<sup>*</sup>";
            LblEmployerVillage.Text = "Cooperative Society Village<sup>*</sup>";
            LblEmployerTaluk.Text = "Cooperative Society Taluk<sup>*</sup>";
            LblEmployerDistrict.Text = "Cooperative Society District<sup>*</sup>";

            TR_PolicyProduct.Visible = false;
            Tr_Occupation.Visible = true;
            //LblPrmNum.Visible = true;
            //TxtPrmNum.Visible = true;
            //TR_AnnualIncome.Visible = true;

            TR_EmployerVillage.Visible = true;
            LblEmployerTaluk.Visible = true;
            TxtEmployerTaluk.Visible = true;
            LblEmployerDistrict.Visible = true;
            TxtEmployerDistrict.Visible = true;
            TR_RelevantClinical.Visible = false;
            TR_PEDComplication.Visible = false;
            TR_Causes.Visible = false;
            TR_ClinicalFindings.Visible = false;
            TR_PEDTable.Visible = false;
            TR_TypeOfAnesthesia.Visible = false;

            //if (DDLtpaZone.Items.FindByText("BANGALORE") != null)
            //{
            //    DDLtpaZone.ClearSelection();
            //    DDLtpaZone.Items.FindByText("BANGALORE").Selected = true;             
            //}
        }
    }

    private void UpdateToDataBase()
    {
        objPreAuthBAL = new PreAuthBAL();
        PatientInfoDetailsBO patientInfoDetailsBO = null;
        PatientMedicalDetailBO patientMedicalDetailBO = null;
        HospitalDetailsBO hospitalDetailsBO = null;
        TPADetailsBO TPADetailBO = null;
        PPNPatientAdditionalInfoBO PPNPatientAddInfoBO = null;
        String reff_no = String.Empty;
        string message = "";

        try
        {
            if (!Directory.Exists(fBAL.getUploadPath("PREAUTH"))) //added by Karthick on 15-12-2014 - file upload download
            {
                try
                {
                    Directory.CreateDirectory((fBAL.getUploadPath("PREAUTH")));
                }
                catch
                {
                    MessageLBL.Text = "PreAuth folder doesn't exist. Please create it. !!";
                    return;
                }
            }
            patientInfoDetailsBO = new PatientInfoDetailsBO();
            patientMedicalDetailBO = new PatientMedicalDetailBO();
            hospitalDetailsBO = new HospitalDetailsBO();
            TPADetailBO = new TPADetailsBO();
            PPNPatientAddInfoBO = new PPNPatientAdditionalInfoBO();

            string timediff = "";
            string requestDT = DateTime.Now.ToString();
            string hospName = TxtHospName.Text.Trim();
            string hospCode = HidHospcode.Value.Trim();

            string tpaname = Session["entityName"].ToString();
            string TPACode = Session["entitycode"].ToString();

            string Userid = Session["userid"].ToString();
            string pname = txtpname.Text.Trim();
            string tpazone = "";
            if (Lblpayerzone.Text.Length > 2)
            {
                tpazone = Lblpayerzone.Text;
            }
            else if (DDLtpaZone.SelectedIndex > 0)
            {
                tpazone = DDLtpaZone.SelectedItem.Text;
            }
            string dispensary = "";

            if (Cache["AllCGHSData"] == null)
            {
                objHelperBAL.GetCGHSECHSData();
            }
            DataTable CghsDT = (DataTable)Cache["AllCGHSData"];
            foreach (DataRow row in CghsDT.Rows)
            {
                if ((row["CGHSCODE"].ToString().Contains(TPACode)) && (row["ZONE"].ToString().Equals(tpazone)))
                {
                    dispensary = row["CGHSCODE"].ToString();
                    break;
                }
            }

            string to = txtmail.Value.Trim();
            string tomobile = txtmobile.Value.Trim();

            # region infoInsert Parameters

            string appamnt = "";
            string address = txtaddr.Value.Trim();
            if (address.Length > 70)
            {
                address = address.Substring(0, 70);
            }
            string pdiag1 = txtpdiagnosis1.Text.Trim();
            if (pdiag1.Length > 200)
            {
                pdiag1 = pdiag1.Substring(0, 200);
            }
            string pdiag2 = txtpdiagnosis2.Text.Trim();
            if (pdiag2.Length > 200)
            {
                pdiag2 = pdiag2.Substring(0, 200);
            }
            string casesheet = txtcasheet.Value.Trim();
            if (casesheet.Length > 1000)
            {
                casesheet = casesheet.Substring(0, 1000);
            }
            string causeinjury = txtinjuri.Value.Trim();
            if (causeinjury.Length > 150)
            {
                causeinjury = causeinjury.Substring(0, 150);
            }
            string policytype = txtcardtype.Text.Trim();
            if (policytype.Length > 60)
            {
                policytype = policytype.Substring(0, 60);
            }
            string city = CityTB.Text.Trim();
            if (city.Length > 50)
            {
                city = city.Substring(0, 50);
            }

            patientInfoDetailsBO.PR_NAME = pname;
            patientInfoDetailsBO.PR_SEX = ddlsex.SelectedItem.Text;
            patientInfoDetailsBO.PR_CORP = txtcorporate.Text.Trim();
            patientInfoDetailsBO.PR_CORPID = txtEmpID.Value.Trim();
            patientInfoDetailsBO.PR_TPA = tpaname;
            patientInfoDetailsBO.PR_TPAID = txttpaid.Value.Trim();
            patientInfoDetailsBO.PR_MOBILE = txtmobile.Value.Trim();
            patientMedicalDetailBO.IP_OPNO = TXTIPNum.Value.Trim();
            patientInfoDetailsBO.PR_POLTYPE = policytype;
            patientInfoDetailsBO.PR_POLNO = txtpolno.Value.Trim();
            patientInfoDetailsBO.USERID = Userid;
            patientInfoDetailsBO.DATETIME1 = requestDT;
            patientInfoDetailsBO.PR_ADD = address;
            patientInfoDetailsBO.PR_MAILID = txtmail.Value.Trim();
            patientInfoDetailsBO.EMPLOYEENAME = txtEmpName.Value.Trim();

            //Changed TextBox Input to DropDwon Driven : 'Relation'
            string relation = "";
            if (DdlRelation.SelectedIndex > 0)
            {
                relation = DdlRelation.SelectedItem.Value + "|" + DdlRelation.SelectedItem.Text;
            }
            //put RELATION here---------------

            patientInfoDetailsBO.RELATION = relation;
            patientInfoDetailsBO.TPACODE = TPACode;
            patientInfoDetailsBO.PR_AGE = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
            patientInfoDetailsBO.CITY = city;
            patientInfoDetailsBO.COUNTRY = CountryTB.Text.Trim();
            patientInfoDetailsBO.POSTCODE = PostalCodeTB.Text.Trim();
            patientInfoDetailsBO.TPAZONE = tpazone;

            string inscompcode = "";
            if (DdlInsComp.SelectedIndex > 0)
            {
                inscompcode = DdlInsComp.SelectedValue;
            }
            patientInfoDetailsBO.PR_INSCOMP = inscompcode;
            # endregion

            # region mediInsert Parameters
            patientMedicalDetailBO.ADAILMENT = txtailment.Value.Trim();
            patientMedicalDetailBO.DURADALIMENT = txtdofpail.Value.Trim();
            patientMedicalDetailBO.EARHISOFAILMENT = txtehistory.Value.Trim();
            patientMedicalDetailBO.RELAVENTCLINFIND = txtcfinding.Value.Trim();
            string anypredis = Convert.ToString(rbPredis.SelectedValue) + "-" + TxtComplication.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.ANYPREDIS = anypredis;
            patientMedicalDetailBO.PDIAGNOSIS1 = pdiag1;
            patientMedicalDetailBO.ICD1 = TxtICD1.Text.Trim();
            patientMedicalDetailBO.PDIAGNOSIS2 = pdiag2;
            patientMedicalDetailBO.ICD2 = TxtICD2.Text.Trim();
            patientMedicalDetailBO.INVESTIGATION = txtinvest.Value.Trim();
            patientMedicalDetailBO.CPTCODE1 = TxtCPT1.Text.Trim();
            patientMedicalDetailBO.INTENSIVECARE = txtintensive.Value.Trim();
            patientMedicalDetailBO.CPTCODE2 = TxtCPT2.Text.Trim();
            patientMedicalDetailBO.MEDICALMANGEMENT = txtmedical.Value.Trim();
            patientMedicalDetailBO.CPTCODE3 = TxtCPT3.Text.Trim();
            patientMedicalDetailBO.SURGICALMANAGEMENT = txtsmanage.Value.Trim();
            patientMedicalDetailBO.CPTCODE4 = TxtCPT4.Text.Trim();
            patientMedicalDetailBO.PROPOSEDOTHERS = txtprothers.Value.Trim();
            patientMedicalDetailBO.CPTCODE5 = TxtCPT5.Text.Trim();
            patientMedicalDetailBO.BP = txtBP.Text.Trim();
            patientMedicalDetailBO.CSV = txtCVS.Text.Trim();
            patientMedicalDetailBO.PA = txtPA.Text.Trim();
            patientMedicalDetailBO.RS = txtRS.Text.Trim();
            string hyperten = Convert.ToString(rbHT.SelectedValue) + "-" + txtHT.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.HYPERTENSION = hyperten;
            string diabetics = Convert.ToString(rbDiabetic.SelectedValue) + "-" + txtDiabetic.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.DIABETICS = diabetics;
            string heart = Convert.ToString(rbHeart.SelectedValue) + "-" + txtHeart.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.HEARTDISEASE = heart;
            string copd = Convert.ToString(rbCOPD.SelectedValue) + "-" + txtcopd.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.COPD = copd;
            string asthma = Convert.ToString(rbAsthama.SelectedValue) + "-" + txtAsthama.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.ASTHMA = asthma;
            string std = Convert.ToString(rbSTD.SelectedValue) + "-" + txtstd.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.STD = std;
            string others = Convert.ToString(rbDiseases.SelectedValue) + "-" + txtDiseases.Text.Trim();
            patientMedicalDetailBO.PREOTHERS = others;
            patientMedicalDetailBO.CAUSEOFINJURY = causeinjury;
            patientMedicalDetailBO.DATEOFINJURY = txtinjurydate.Text.Trim();
            patientMedicalDetailBO.FIR = Convert.ToString(rbDocCer.SelectedValue);
            string alcohol = Convert.ToString(rbDrugsIntox.SelectedValue) + "-" + txtAlcoholDrug.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.ALCOHOL_DRUGS = alcohol;
            patientMedicalDetailBO.G = txtg.Value.Trim();
            patientMedicalDetailBO.P = txtp.Value.Trim();
            patientMedicalDetailBO.L = txtl.Value.Trim();
            patientMedicalDetailBO.A = txta.Value.Trim();
            patientMedicalDetailBO.LMP = txtlmp.Value.Trim();
            patientMedicalDetailBO.EDD = txtedd.Value.Trim();
            patientMedicalDetailBO.EXPECTED = Convert.ToString(ddlexpected.SelectedItem.Text);
            # endregion

            int hist = 1;
            string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;

            string roomno = TxtRoomNo.Text.Trim().Replace("|", "");
            string bedno = TxtBedNo.Text.Trim().Replace("|", "");
            string roomtype = TxtRoomType.Value.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
            if (roomtype.Length > 50)
            {
                roomtype = roomtype.Substring(0, 50);
            }

            string reqtype = RadioButtonList1.SelectedValue;

            hospitalDetailsBO.ADATE = addate;
            hospitalDetailsBO.DDATE = txtToDate.Value.Trim();
            hospitalDetailsBO.ROOMTYPE = roomtype;
            hospitalDetailsBO.TREATDOCTOR = TxtDocName.Text.Trim();
            hospitalDetailsBO.HOSPREQUEST = reqtype;
            hospitalDetailsBO.DOCPHNNO = txtdphone.Value.Trim();
            hospitalDetailsBO.DURSTAY = txtdurstay.Value.Trim();
            hospitalDetailsBO.PATIENTID = txtregno.Value.Trim();
            hospitalDetailsBO.IMPLANTNAME = TxtImplantName.Text.Trim();
            hospitalDetailsBO.ROOMRENT = txtrrent.Value.Trim();
            hospitalDetailsBO.DOCFEES = txtdfee.Value.Trim();
            hospitalDetailsBO.MEDICINE = txtmedicine.Value.Trim();
            hospitalDetailsBO.INVCHARGES = txticharge.Value.Trim();
            hospitalDetailsBO.SEREXPENCIES = txtexpen.Value.Trim();
            hospitalDetailsBO.OTHERS = txtothers.Value.Trim();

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

            hospitalDetailsBO.PACKAGE_PRO = packagename;
            hospitalDetailsBO.PACKAGE_RATE = packagerate;
            hospitalDetailsBO.TREATMENTCOST = txttcost.Value.Trim();
            hospitalDetailsBO.TCINWORDS = Txttcostwords.Text.Trim();
            hospitalDetailsBO.CASESHEET = casesheet;
            hospitalDetailsBO.HOSPNAME = hospName;
            hospitalDetailsBO.HOSPCLAIMREQ = "UNSUBMITTED";
            hospitalDetailsBO.HIST_TABLE_SIZE = hist.ToString();
            # region tpaInsert Parameters

            Decimal ap = 0;
            string tparesponse = "";

            TPADetailBO.PREAUTHSTATUS = reqtype;
            TPADetailBO.HOSPCODE = hospCode;
            TPADetailBO.CLAIMSTATUS = "UNSUBMITTED";
            TPADetailBO.APPAMOUNT = ap.ToString();
            TPADetailBO.TOTALAPPAMOUNT = ap.ToString();
            patientInfoDetailsBO.TOKEN_VAL = TxtCGHSCardValidity.Text.Trim();
            // New Fields

            PPNPatientAddInfoBO.MEMBCATEGORY = "";
            PPNPatientAddInfoBO.EMPCATEGORY = "";
            PPNPatientAddInfoBO.DISTRICT = TxtDistrict.Text.Trim();
            PPNPatientAddInfoBO.STATE = TxtState.Text.Trim();
            PPNPatientAddInfoBO.DOCSPECIALITY = "";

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

            PPNPatientAddInfoBO.PACKAGE_PROC2 = packagename;
            PPNPatientAddInfoBO.PACKAGE_RATE2 = packagerate;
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

            PPNPatientAddInfoBO.PACKAGE_PROC3 = packagename;
            PPNPatientAddInfoBO.PACKAGE_RATE3 = packagerate;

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

            PPNPatientAddInfoBO.PACKAGE_PROC4 = packagename;
            PPNPatientAddInfoBO.PACKAGE_RATE4 = packagerate;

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

            PPNPatientAddInfoBO.PACKAGE_PROC5 = packagename;
            PPNPatientAddInfoBO.PACKAGE_RATE5 = packagerate;
            PPNPatientAddInfoBO.PULSE = Txtpulse.Text.Trim();
            PPNPatientAddInfoBO.REFERRER_TYPE = "";
            PPNPatientAddInfoBO.REFERRER_REM = "";
            PPNPatientAddInfoBO.CNS = TxtCNS.Text.Trim();
            PPNPatientAddInfoBO.CONGENT_DISEASE = RadCongDis.SelectedValue;
            PPNPatientAddInfoBO.CONSANG_MARRIAGE = RadConsangMarriage.SelectedValue;

            string familytype = "";
            string familycardtype = "";
            if (DdlFamilyType.SelectedIndex > 0)
            {
                familytype = DdlFamilyType.SelectedItem.Text;
            }
            if (DdlFamilyCardType.SelectedIndex > 0)
            {
                familycardtype = DdlFamilyCardType.SelectedItem.Text;
            }

            PPNPatientAddInfoBO.FAMILYTYPE = familytype;
            PPNPatientAddInfoBO.FAMILYCARDTYPE = familycardtype;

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

            string epilepsy = Convert.ToString(RadEpilepsy.SelectedValue) + "-" + TxtEpilepsy.Text.Trim().Replace("-", " ");
            string cancer = Convert.ToString(RadCancer.SelectedValue) + "-" + TxtCancer.Text.Trim().Replace("-", " ");
            string arthiritis = Convert.ToString(RadArthritis.SelectedValue) + "-" + TxtArthritis.Text.Trim().Replace("-", " ");
            string SmokingHistory = Convert.ToString(RdoSmoking.SelectedValue) + "-" + TxtSmoking.Text.Trim().Replace("-", " ");

            if (epilepsy.Length > 500)
            {
                epilepsy = epilepsy.Substring(0, 500);
            }
            if (cancer.Length > 500)
            {
                cancer = cancer.Substring(0, 500);
            }
            if (arthiritis.Length > 500)
            {
                arthiritis = arthiritis.Substring(0, 500);
            }

            PPNPatientAddInfoBO.PRESENTILLNESSDUETO = IllnessCause;
            PPNPatientAddInfoBO.TYPEOFANESTHESIA = typeofanesthesia;

            string village = "";
            if (TxtVillage.Text.Trim().Length > 0)
            {
                village = TxtVillage.Text.Trim();
            }

            PPNPatientAddInfoBO.VILLAGE = village;
            PPNPatientAddInfoBO.SMOKING = SmokingHistory;
            PPNPatientAddInfoBO.EPILEPSY = epilepsy;
            PPNPatientAddInfoBO.CANCER = cancer;
            PPNPatientAddInfoBO.ARTHRITIS = arthiritis;

            PPNPatientAddInfoBO.DUTYDOC_CHARGES = Txtdutydoctor.Value.Trim();
            PPNPatientAddInfoBO.NURSE_CHARGES = Txtnursingcharges.Value.Trim();
            PPNPatientAddInfoBO.ICU_CHARGES = txticucharge.Value.Trim();
            PPNPatientAddInfoBO.SURGEON_CHARGES = TxtSurgeonCharges.Value.Trim();
            PPNPatientAddInfoBO.ASSTSURGEON_CHARGES = TxtAsstSurgeon.Value.Trim();
            PPNPatientAddInfoBO.ANESTHESIA_CHARGES = TxtAnesthesia.Value.Trim();
            PPNPatientAddInfoBO.IMPLANT_CHARGES = TxtImplantCharge.Value.Trim();
            PPNPatientAddInfoBO.CONSUMABLES_CHARGES = TxtConsumables.Value.Trim();
            PPNPatientAddInfoBO.DIET_CHARGES = TxtDiet.Text.Trim();
            PPNPatientAddInfoBO.BEDSIDE_CHARGES = TxtBedsidecharges.Value.Trim();
            PPNPatientAddInfoBO.PREM_RECIEPTNO = "";
            PPNPatientAddInfoBO.PATIENT_OCCUPATION = TxtPatOccupation.Value.Trim();
            PPNPatientAddInfoBO.EMP_OCCUPATION = TxtEmpOccupation.Value.Trim();
            PPNPatientAddInfoBO.EMP_ANNUALINCOME = "";
            PPNPatientAddInfoBO.EMPLOYER_VILLAGE = TxtEmployerVillage.Text.Trim();
            PPNPatientAddInfoBO.EMPLOYER_TALUK = TxtEmployerTaluk.Text.Trim();
            PPNPatientAddInfoBO.EMPLOYER_DISTRICT = TxtEmployerDistrict.Text.Trim();
            PPNPatientAddInfoBO.PATIENT_PHONE = txtmobile.Value.Trim();

            string mlc_nonmlc = "";
            //if (RBMLC.SelectedIndex > -1)
            //{
            //    mlc_nonmlc = RBMLC.SelectedItem.Text;
            //}
            PPNPatientAddInfoBO.MLC_NONMLC = mlc_nonmlc;
            #endregion

            reff_no = objPreAuthBAL.SendPreAuthRequest(patientInfoDetailsBO, patientMedicalDetailBO, hospitalDetailsBO, TPADetailBO, PPNPatientAddInfoBO);
            message = "New Preauth Request For  " + txtpname.Text + " Is Submitted ... ";
        }
        catch (System.Exception ex)
        {
            message = "Your Request could not be submitted. Please check the data and Re-Submit !!" + ex.Message;
            MessageLBL.Text = message;
        }
        finally
        {
            patientInfoDetailsBO = null;
            patientMedicalDetailBO = null;
            hospitalDetailsBO = null;
            TPADetailBO = null;
            PPNPatientAddInfoBO = null;
        }

        FileUpload[] FileCtrl = new FileUpload[4] { File1, File2, File3, File4 };
        string SaveLocationDir = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download
        string[] filename = new string[4];
        string SaveLocation = "";
        BrowserBO objBrowserBO = null;

        try
        {
            if (reff_no.Length > 3)
            {
                string report1 = txtremark1.Text.Trim();
                string report2 = txtremark2.Text.Trim();
                string report3 = txtremark3.Text.Trim();
                string report4 = txtremark4.Text.Trim();

                for (int i = 0; i < 4; i++)
                {
                    if (FileCtrl[i].HasFile)
                    {
                        filename[i] = System.IO.Path.GetFileName(FileCtrl[i].PostedFile.FileName);
                        filename[i] = objUnZipFile.ReplaceSpecialCharacters(filename[i]);   
                        //if (filename[i].Contains("&"))
                        //{
                        //    filename[i] = filename[i].Replace("&", "_");
                        //}
                        //if (filename[i].Contains("'"))
                        //{
                        //    filename[i] = filename[i].Replace("'", "_");
                        //}
                        filename[i] = reff_no + filename[i];
                        if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            SaveLocation = SaveLocationDir + filename[i];
                            FileCtrl[i].PostedFile.SaveAs(SaveLocation);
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

                objBrowserBO = new BrowserBO();
                objBrowserBO.FILE1 = filename[0];
                objBrowserBO.FILE2 = filename[1];
                objBrowserBO.FILE3 = filename[2];
                objBrowserBO.FILE4 = filename[3];
                objBrowserBO.REMARKS1 = report1;
                objBrowserBO.REMARKS2 = report2;
                objBrowserBO.REMARKS3 = report3;
                objBrowserBO.REMARKS4 = report4;
                objBrowserBO.REFNO = reff_no;
                objPreAuthBAL.UpdateBrowser(objBrowserBO);
                objPreAuthBAL.UpdateBrowserHistory(objBrowserBO);
            }

            ////message = message + " But File Upload transaction is failed Please check uploaded file data in Re-Request webform !!";

            if (Convert.ToString(ViewState["memberid"]).Equals(txttpaid.Value.Trim()))
            {
                Session["msg"] = message;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('PayerMemberInfo.aspx?memberid=" + txttpaid.Value.Trim() + "','_parent','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                MessageLBL.Text = message;
                ResetFields();
            }
        }
        catch (System.Exception ex)
        {
            //message = "Your Request could not be submitted. Please check the data and Re-Submit !!" + ex.Message;
            message = "Your files couldn't be uploaded. Please try again !!" + ex.Message;
            MessageLBL.Text = message;
        }
        finally
        {
            objBrowserBO = null;
        }
    }

    private void UpdateReRequest()
    {
        objPreAuthBAL = new PreAuthBAL();
        bool emailsend = false;
        string message = "";
        DataTable filedt = null;

        PatientInfoDetailsBO patientInfoDetailsBO = new PatientInfoDetailsBO();
        PatientMedicalDetailBO patientMedicalDetailBO = new PatientMedicalDetailBO();
        HospitalDetailsBO hospitalDetailsBO = new HospitalDetailsBO();
        TPADetailsBO TPADetailBO = new TPADetailsBO();
        PPNPatientAdditionalInfoBO PPNPatientAddInfoBO = new PPNPatientAdditionalInfoBO();

        try
        {
            if (!Directory.Exists(fBAL.getUploadPath("PREAUTH")))  //added by Karthick on 15-12-2014 - file upload download
            {
                try
                {
                    Directory.CreateDirectory(fBAL.getUploadPath("PREAUTH"));
                }
                catch
                {
                    MessageLBL.Text = "PreAuth folder doesn't exist. Please create it. !!";
                    return;
                }
            }
            string refNo = Request.QueryString["refno"].ToString().Trim();
            string address = txtaddr.Value.Trim();
            if (address.Length > 70)
            {
                address = address.Substring(0, 70);
            }
            string pdiag1 = txtpdiagnosis1.Text.Trim();
            if (pdiag1.Length > 200)
            {
                pdiag1 = pdiag1.Substring(0, 200);
            }
            string pdiag2 = txtpdiagnosis2.Text.Trim();
            if (pdiag2.Length > 200)
            {
                pdiag2 = pdiag2.Substring(0, 200);
            }
            string casesheet = txtcasheet.Value.Trim();
            if (casesheet.Length > 1000)
            {
                casesheet = casesheet.Substring(0, 1000);
            }
            string causeinjury = txtinjuri.Value.Trim();
            if (causeinjury.Length > 150)
            {
                causeinjury = causeinjury.Substring(0, 150);
            }
            string policytype = txtcardtype.Text.Trim();
            if (policytype.Length > 60)
            {
                policytype = policytype.Substring(0, 60);
            }
            string city = CityTB.Text.Trim();
            if (city.Length > 20)
            {
                city = city.Substring(0, 20);
            }
            string dt = System.DateTime.Now.ToString();
            string requestDT = System.DateTime.Now.ToString();

            patientInfoDetailsBO.REFNO = refNo;
            patientInfoDetailsBO.PR_NAME = txtpname.Text;
            patientInfoDetailsBO.PR_AGE = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
            patientInfoDetailsBO.PR_SEX = ddlsex.SelectedItem.Text;
            patientInfoDetailsBO.PR_CORP = txtcorporate.Text.Trim();
            patientInfoDetailsBO.PR_CORPID = txtEmpID.Value.Trim();
            patientInfoDetailsBO.PR_TPA = Convert.ToString(Session["entityname"]);
            patientInfoDetailsBO.PR_TPAID = txttpaid.Value.Trim();
            patientInfoDetailsBO.PR_MOBILE = txtmobile.Value.Trim();
            patientInfoDetailsBO.PR_POLTYPE = policytype;
            patientInfoDetailsBO.PR_POLNO = txtpolno.Value.Trim();
            patientInfoDetailsBO.DATETIME1 = requestDT;
            patientInfoDetailsBO.PR_ADD = address;
            patientInfoDetailsBO.PR_MAILID = txtmail.Value.Trim();
            patientInfoDetailsBO.EMPLOYEENAME = txtEmpName.Value.Trim();

            string relation = "";
            if (DdlRelation.SelectedIndex > 0)
            {
                relation = DdlRelation.SelectedItem.Value + "|" + DdlRelation.SelectedItem.Text;
            }

            patientInfoDetailsBO.RELATION = relation;
            patientMedicalDetailBO.IP_OPNO = TXTIPNum.Value.Trim();
           
            string inscompcode = "";
            if (DdlInsComp.SelectedIndex > 0)
            {
                inscompcode = DdlInsComp.SelectedValue;
            }

            patientInfoDetailsBO.PR_INSCOMP = inscompcode;
            patientMedicalDetailBO.ADAILMENT = txtailment.Value.Trim();
            patientMedicalDetailBO.DURADALIMENT = txtdofpail.Value.Trim();
            patientMedicalDetailBO.EARHISOFAILMENT = txtehistory.Value.Trim();
            patientMedicalDetailBO.RELAVENTCLINFIND = txtcfinding.Value.Trim();

            string anypredis = Convert.ToString(rbPredis.SelectedValue) + "-" + TxtComplication.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.ANYPREDIS = anypredis;
            patientMedicalDetailBO.PDIAGNOSIS1 = pdiag1;
            patientMedicalDetailBO.ICD1 = TxtICD1.Text.Trim();
            patientMedicalDetailBO.PDIAGNOSIS2 = pdiag2;
            patientMedicalDetailBO.ICD2 = TxtICD2.Text.Trim();
            patientMedicalDetailBO.PDIAGNOSIS3 = "";
            patientMedicalDetailBO.ICD3 = "";
            patientMedicalDetailBO.PDIAGNOSIS4 = "";
            patientMedicalDetailBO.ICD4 = "";
            patientMedicalDetailBO.PDIAGNOSIS5 = "";
            patientMedicalDetailBO.ICD5 = "";

            patientMedicalDetailBO.INVESTIGATION = txtinvest.Value.Trim();
            patientMedicalDetailBO.CPTCODE1 = TxtCPT1.Text.Trim();
            patientMedicalDetailBO.INTENSIVECARE = txtintensive.Value.Trim();
            patientMedicalDetailBO.CPTCODE2 = TxtCPT2.Text.Trim();
            patientMedicalDetailBO.MEDICALMANGEMENT = txtmedical.Value.Trim();
            patientMedicalDetailBO.CPTCODE3 = TxtCPT3.Text.Trim();
            patientMedicalDetailBO.SURGICALMANAGEMENT = txtsmanage.Value.Trim();
            patientMedicalDetailBO.CPTCODE4 = TxtCPT4.Text.Trim();
            patientMedicalDetailBO.PROPOSEDOTHERS = txtprothers.Value.Trim();
            patientMedicalDetailBO.CPTCODE5 = TxtCPT5.Text.Trim();
            patientMedicalDetailBO.BP = txtBP.Text.Trim();
            patientMedicalDetailBO.CSV = txtCVS.Text.Trim();
            patientMedicalDetailBO.PA = txtPA.Text.Trim();
            patientMedicalDetailBO.RS = txtRS.Text.Trim();

            string hyperten = Convert.ToString(rbHT.SelectedValue) + "-" + txtHT.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.HYPERTENSION = hyperten;
            string diabetics = Convert.ToString(rbDiabetic.SelectedValue) + "-" + txtDiabetic.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.DIABETICS = diabetics;
            string heart = Convert.ToString(rbHeart.SelectedValue) + "-" + txtHeart.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.HEARTDISEASE = heart;
            string copd = Convert.ToString(rbCOPD.SelectedValue) + "-" + txtcopd.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.COPD = copd;
            string asthma = Convert.ToString(rbAsthama.SelectedValue) + "-" + txtAsthama.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.ASTHMA = asthma;
            string std = Convert.ToString(rbSTD.SelectedValue) + "-" + txtstd.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.STD = std;
            string others = Convert.ToString(rbDiseases.SelectedValue) + "-" + txtDiseases.Text.Trim().Replace("-", " ");
            patientMedicalDetailBO.PREOTHERS = others;

            patientMedicalDetailBO.CAUSEOFINJURY = causeinjury;
            patientMedicalDetailBO.DATEOFINJURY = txtinjurydate.Text.Trim();
            patientMedicalDetailBO.FIR = Convert.ToString(rbDocCer.SelectedValue);

            string alcohol = Convert.ToString(rbDrugsIntox.SelectedValue) + "-" + txtAlcoholDrug.Text.Trim().Replace("-", " ");
            
            patientMedicalDetailBO.ALCOHOL_DRUGS = alcohol;
            patientMedicalDetailBO.G = txtg.Value.Trim();
            patientMedicalDetailBO.P = txtp.Value.Trim();
            patientMedicalDetailBO.L = txtl.Value.Trim();
            patientMedicalDetailBO.A = txta.Value.Trim();
            patientMedicalDetailBO.LMP = txtlmp.Value.Trim();
            patientMedicalDetailBO.EDD = txtedd.Value.Trim();
            patientMedicalDetailBO.EXPECTED = Convert.ToString(ddlexpected.SelectedItem.Text);

            string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;

            string roomno = TxtRoomNo.Text.Trim().Replace("|", "");
            string bedno = TxtBedNo.Text.Trim().Replace("|", "");
            string roomtype = TxtRoomType.Value.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
            if (roomtype.Length > 50)
            {
                roomtype = roomtype.Substring(0, 50);
            }

            string reqtype = "";
            if (LblReqType.Text.Trim().Length > 3)
            {
                reqtype = LblReqType.Text;
            }
            else
            {
                reqtype = RadioButtonList1.SelectedItem.Text;
            }

            hospitalDetailsBO.ADATE = addate;
            hospitalDetailsBO.DDATE = txtToDate.Value.Trim();
            hospitalDetailsBO.DURSTAY = txtdurstay.Value.Trim();
            hospitalDetailsBO.ROOMTYPE = roomtype;
            hospitalDetailsBO.ROOMRENT = txtrrent.Value.Trim();
            hospitalDetailsBO.MEDICINE = txtmedicine.Value.Trim();
            hospitalDetailsBO.SEREXPENCIES = txtexpen.Value.Trim();
            hospitalDetailsBO.TREATDOCTOR = TxtDocName.Text.Trim();
            hospitalDetailsBO.DOCPHNNO = txtdphone.Value.Trim();
            hospitalDetailsBO.HOSPREQUEST = reqtype;
            hospitalDetailsBO.DOCFEES = txtdfee.Value.Trim();
            hospitalDetailsBO.INVCHARGES = txticharge.Value.Trim();
            hospitalDetailsBO.OTHERS = txtothers.Value.Trim();
            hospitalDetailsBO.TREATMENTCOST = txttcost.Value.Trim();
            hospitalDetailsBO.TCINWORDS = Txttcostwords.Text.Trim();
            hospitalDetailsBO.CASESHEET = casesheet;
            hospitalDetailsBO.PATIENTID = txtregno.Value.Trim();

            int ap = 0;

            TPADetailBO.PREAUTHSTATUS = reqtype;
            TPADetailBO.TPARESPONSE = "";
            TPADetailBO.APPAMOUNT = ap.ToString();
            TPADetailBO.TIMEDIFF = "";
            TPADetailBO.AUTHORIZEDTIME = "";

            string packagename = "";
            string packagerate = "";

            if ((TxtPackage.Text.Trim().Length > 3) && (DdlPackageRate.SelectedIndex > 0))
            {
                packagename = TxtPackage.Text.Trim();
                packagerate = DdlPackageRate.SelectedItem.Text;
            }

            hospitalDetailsBO.PACKAGE_PRO = packagename;
            hospitalDetailsBO.PACKAGE_RATE = packagerate;

            hospitalDetailsBO.IMPLANTNAME = TxtImplantName.Text.Trim();
            patientInfoDetailsBO.TOKEN_VAL = TxtCGHSCardValidity.Text.Trim();
            patientInfoDetailsBO.TPAZONE = Lblpayerzone.Text;

            PPNPatientAddInfoBO.MEMBCATEGORY = "";
            PPNPatientAddInfoBO.EMPCATEGORY = "";
            PPNPatientAddInfoBO.DISTRICT = TxtDistrict.Text.Trim();
            PPNPatientAddInfoBO.STATE = TxtState.Text.Trim();
            PPNPatientAddInfoBO.DOCSPECIALITY = "";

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

            PPNPatientAddInfoBO.PACKAGE_PROC2 = packagename;
            PPNPatientAddInfoBO.PACKAGE_RATE2 = packagerate;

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

            PPNPatientAddInfoBO.PACKAGE_PROC3 = packagename;
            PPNPatientAddInfoBO.PACKAGE_RATE3 = packagerate;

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

            PPNPatientAddInfoBO.PACKAGE_PROC4 = packagename;
            PPNPatientAddInfoBO.PACKAGE_RATE4 = packagerate;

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
            PPNPatientAddInfoBO.PACKAGE_PROC5 = packagename;
            PPNPatientAddInfoBO.PACKAGE_RATE5 = packagerate;

            PPNPatientAddInfoBO.PULSE = Txtpulse.Text.Trim();
            PPNPatientAddInfoBO.REFERRER_TYPE = "";
            PPNPatientAddInfoBO.REFERRER_REM = "";
            PPNPatientAddInfoBO.CNS = TxtCNS.Text.Trim();
            PPNPatientAddInfoBO.CONGENT_DISEASE = RadCongDis.SelectedValue;
            PPNPatientAddInfoBO.CONSANG_MARRIAGE = RadConsangMarriage.SelectedValue;

            string familytype = "";
            string familycardtype = "";
            if (DdlFamilyType.SelectedIndex > 0)
            {
                familytype = DdlFamilyType.SelectedItem.Text;
            }
            if (DdlFamilyCardType.SelectedIndex > 0)
            {
                familycardtype = DdlFamilyCardType.SelectedItem.Text;
            }

            PPNPatientAddInfoBO.FAMILYTYPE = familytype;
            PPNPatientAddInfoBO.FAMILYCARDTYPE = familycardtype;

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

            string epilepsy = Convert.ToString(RadEpilepsy.SelectedValue) + "-" + TxtEpilepsy.Text.Trim().Replace("-", " ");
            string cancer = Convert.ToString(RadCancer.SelectedValue) + "-" + TxtCancer.Text.Trim().Replace("-", " ");
            string arthiritis = Convert.ToString(RadArthritis.SelectedValue) + "-" + TxtArthritis.Text.Trim().Replace("-", " ");
            string SmokingHistory = Convert.ToString(RdoSmoking.SelectedValue) + "-" + TxtSmoking.Text.Trim().Replace("-", " ");

            if (epilepsy.Length > 500)
            {
                epilepsy = epilepsy.Substring(0, 500);
            }
            if (cancer.Length > 500)
            {
                cancer = cancer.Substring(0, 500);
            }
            if (arthiritis.Length > 500)
            {
                arthiritis = arthiritis.Substring(0, 500);
            }

            PPNPatientAddInfoBO.PRESENTILLNESSDUETO = IllnessCause;
            PPNPatientAddInfoBO.TYPEOFANESTHESIA = typeofanesthesia;

            string village = "";
            if (TxtVillage.Text.Trim().Length > 0)
            {
                village = TxtVillage.Text.Trim();
            }

            PPNPatientAddInfoBO.VILLAGE = village;
            PPNPatientAddInfoBO.SMOKING = SmokingHistory;
            PPNPatientAddInfoBO.EPILEPSY = epilepsy;
            PPNPatientAddInfoBO.CANCER = cancer;
            PPNPatientAddInfoBO.ARTHRITIS = arthiritis;

            PPNPatientAddInfoBO.DUTYDOC_CHARGES = Txtdutydoctor.Value.Trim();
            PPNPatientAddInfoBO.NURSE_CHARGES = Txtnursingcharges.Value.Trim();
            PPNPatientAddInfoBO.ICU_CHARGES = txticucharge.Value.Trim();
            PPNPatientAddInfoBO.SURGEON_CHARGES = TxtSurgeonCharges.Value.Trim();
            PPNPatientAddInfoBO.ASSTSURGEON_CHARGES = TxtAsstSurgeon.Value.Trim();
            PPNPatientAddInfoBO.ANESTHESIA_CHARGES = TxtAnesthesia.Value.Trim();
            PPNPatientAddInfoBO.IMPLANT_CHARGES = TxtImplantCharge.Value.Trim();
            PPNPatientAddInfoBO.CONSUMABLES_CHARGES = TxtConsumables.Value.Trim();
            PPNPatientAddInfoBO.DIET_CHARGES = TxtDiet.Text.Trim();
            PPNPatientAddInfoBO.BEDSIDE_CHARGES = TxtBedsidecharges.Value.Trim();
            PPNPatientAddInfoBO.PREM_RECIEPTNO = "";
            PPNPatientAddInfoBO.PATIENT_OCCUPATION = TxtPatOccupation.Value.Trim();
            PPNPatientAddInfoBO.EMP_OCCUPATION = TxtEmpOccupation.Value.Trim();
            PPNPatientAddInfoBO.EMP_ANNUALINCOME = "";
            PPNPatientAddInfoBO.EMPLOYER_VILLAGE = TxtEmployerVillage.Text.Trim();
            PPNPatientAddInfoBO.EMPLOYER_TALUK = TxtEmployerTaluk.Text.Trim();
            PPNPatientAddInfoBO.EMPLOYER_DISTRICT = TxtEmployerDistrict.Text.Trim();
            PPNPatientAddInfoBO.PATIENT_PHONE = txtmobile.Value.Trim();

            patientInfoDetailsBO.CITY = CityTB.Text.Trim();
            patientInfoDetailsBO.POSTCODE = PostalCodeTB.Text.Trim();
            string mlc_nonmlc = "";

            //if (RBMLC.SelectedIndex > -1)
            //{
            //    mlc_nonmlc = RBMLC.SelectedItem.Text;
            //}
            
            PPNPatientAddInfoBO.MLC_NONMLC = mlc_nonmlc;

            objPreAuthBAL.SendPreAuthReRequest(patientInfoDetailsBO,  patientMedicalDetailBO,  hospitalDetailsBO,  TPADetailBO,  PPNPatientAddInfoBO);
            message = "Preauth Re-Request/Enhance For  " + txtpname.Text + " Is Submitted !! ";

            string SaveLocationDir = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download
            int count = 0;
            FileUpload[] FileControlsArr = { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15, File16, File17, File18, File19, File20 };
            TextBox[] fileremarks ={ txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8, txtremark9, txtremark10, txtremark11, txtremark12, txtremark13, txtremark14, txtremark15, txtremark16, txtremark17, txtremark18, txtremark19, txtremark20 };
            String[] FileRemarksText ={ txtremark1.Text, txtremark2.Text, txtremark3.Text, txtremark4.Text, txtremark5.Text, txtremark6.Text, txtremark7.Text, txtremark8.Text, txtremark9.Text, txtremark10.Text, txtremark11.Text, txtremark12.Text, txtremark13.Text, txtremark14.Text, txtremark15.Text, txtremark16.Text, txtremark17.Text, txtremark18.Text, txtremark19.Text, txtremark20.Text };

            string[] fnArr = new string[20];

            try
            {
                for (int i = 0; i < 20; i++)
                {
                    fnArr[i] = "";
                }

                string filename = "";

                for (int i = 0; i < 20; i++)
                {
                    filename = "";
                    if ((FileControlsArr[i].Enabled) && (FileControlsArr[i].HasFile))
                    {
                        if ((FileControlsArr[i].PostedFile.ContentLength > 0) && (FileControlsArr[i].PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            filename = System.IO.Path.GetFileName(FileControlsArr[i].PostedFile.FileName);
                            //if (filename.Contains("&"))
                            //{
                            //    filename = filename.Replace("&", "_");
                            //}
                            //if (filename.Contains("'"))
                            //{
                            //    filename = filename.Replace("'", "_");
                            //}
                            filename = objUnZipFile.ReplaceSpecialCharacters(filename);   
                            FileControlsArr[i].PostedFile.SaveAs(SaveLocationDir + refNo + "_" + filename);
                            count++;
                            fnArr[i] = refNo + "_" + filename;
                        }
                        else
                        {
                            message += "File " + FileControlsArr[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than " + Uploadinmb + " MB !!";
                        }

                    }
                }

                filedt = new DataTable();
                filedt = objPreAuthBAL.GetBrowserDataByRefNo(refNo.ToString());

                if (filedt.Rows.Count > 0)
                {
                    DataRow filerow = filedt.Rows[0];
                    string updateQuery = "Update browser set ";
                    string fileQuery = updateQuery;
                    bool isfileavailable = false;

                    for (int i = 1; i <= 20; i++)
                    {
                        if ((filerow[i].ToString().Length < 3) && (fnArr[i - 1].ToString().Length > 3))
                        {
                            isfileavailable = true;
                            fileQuery += filedt.Columns[i].ColumnName + "='" + fnArr[i - 1].ToString() + "'," + filedt.Columns[i + 20].ColumnName + "='" + fileremarks[i - 1].Text.Trim() + "',";
                            updateQuery += filedt.Columns[i].ColumnName + "=:files," + filedt.Columns[i + 20].ColumnName + "=:remarks,";
                        }
                    }

                    updateQuery = updateQuery.TrimEnd(',');
                    updateQuery += " where refNo =? ";

                    fileQuery = fileQuery.TrimEnd(',');

                    if (isfileavailable)
                    {
                        objPreAuthBAL.UpdateBrowserData(updateQuery, refNo, filerow, fnArr, FileRemarksText);
                    }
                }
            }
            catch (Exception ex)
            {
                message += " Files Cannot be Uploaded...";
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Files Cannot be Uploaded... !!" + ex.ToString() + "');", true);
            }
            finally
            {
                if (filedt != null) filedt.Dispose();
            }

            Session["msg"] = message;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('PayerMemberInfo.aspx?memberid=" + txttpaid.Value.Trim() + "','_parent','menubar=1,scrollbars=1,resizable=1');", true);
        }
        catch (System.Exception ex)
        {
            MessageLBL.Text = "Request could not be submitted. Please check the Information Data !!";
        }
    }

    private void ResetFields()
    {
        HidHospcode.Value = "";
        TxtHospName.Text = "";
        txtpname.Text = "";
        txtmail.Value = "";
        txtmobile.Value = "";
        ddlsex.ClearSelection();
        txtcorporate.Text = "";
        txtEmpID.Value = "";
        txttpaid.Value = "";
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
        TxtState.Text = "";
        DdlFamilyType.ClearSelection();
        DdlFamilyCardType.ClearSelection();

        TxtPatOccupation.Value = "";
        TxtEmpOccupation.Value = "";
        TxtVillage.Text = "";
        TxtDistrict.Text = "";
        TxtEmployerVillage.Text = "";
        TxtEmployerTaluk.Text = "";
        TxtEmployerDistrict.Text = "";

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
        RadioButtonList1.ClearSelection();
        RadioButtonList1.Items[1].Selected = true;
        rbDocCer.ClearSelection();
        rbDocCer.Items[1].Selected = true;
    }

    private bool FinalValidation()
    {
        long result;
        bool isempid = false;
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
        else if (HidHospcode.Value.Trim().Length < 2)
        {
            MessageLBL.Text = "Please Select Provider !!";
            return false;
        }
        else if (txtailment.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Admission Ailment !!";
            return false;
        }
        else if (txtpdiagnosis1.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Provisional Diagnosis !!";
            return false;
        }
        else if (txtFromDate.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Admission Date !!";
            return false;
        }
        else if (txtToDate.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Discharge Date !!";
            return false;
        }
        else if (TxtRoomType.Value.Trim().Length < 1)
        {
            MessageLBL.Text = "Please Enter Room Type !!";
            return false;
        }
        else if (TxtDocName.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Doctor Name !!";
            return false;
        }
        else if (txttcost.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Treatment Cost !!";
            return false;
        }
        else if (!Int64.TryParse(txttcost.Value.Trim(), out result))
        {
            MessageLBL.Text = "Please Enter Treatment Cost in Numbers !!";
            return false;
        }
        else
        {
            if (txttpaid.Value.Trim().Length < 1)
            {
                if (txtpolno.Value.Trim().Length < 1)
                {
                    if (txtEmpID.Value.Trim().Length < 1)
                    {
                        MessageLBL.Text = "Please Enter Payer ID or Employee ID or Policy No. !!";
                        return false;
                    }
                    else
                    {
                        isempid = true;
                    }
                }
            }
        }

        double result1 = 0;
        HtmlInputText[] BillAmnt = new HtmlInputText[] { txtdurstay, txtrrent, txtdfee, Txtdutydoctor, Txtnursingcharges, txticucharge, txtmedicine, txticharge, TxtSurgeonCharges, TxtAsstSurgeon, TxtAnesthesia, txtexpen, TxtImplantCharge, TxtConsumables, TxtBedsidecharges, txtothers };
        for (int i = 0; i < BillAmnt.Length; i++)
        {
            if (BillAmnt[i].Value.Trim().Length > 0)
            {
                if (!double.TryParse(BillAmnt[i].Value.Trim(), out result1))
                {
                    if (i == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Duration of Stay (Days) in numbers !!');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Charges in numbers !!');", true);
                    }
                    return false;
                }
            }
        }
        if (TxtDiet.Text.Trim().Length > 0)
        {
            if (!double.TryParse(TxtDiet.Text.Trim(), out result1))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Charges in numbers !!');", true);
                return false;
            }
        }

        if (isempid)
        {
            if (txtcorporate.Text.Trim().Length < 1)
            {
                MessageLBL.Text = "Please Enter Corporate !!";
                return false;
            }
            else if (txtEmpName.Value.Trim().Length < 1)
            {
                MessageLBL.Text = "Please Enter Employee Name !!";
                return false;
            }
            else if (DdlRelation.SelectedIndex < 1)
            {
                MessageLBL.Text = "Please Select Relation !!";
                return false;
            }
            else
            {
                return true;
            }
        }
        else
        {
            if (TxtHisMandatory.Value.Trim() != "Y")
            {
                if (txtrrent.Value.Trim().Length < 3)
                {
                    MessageLBL.Text = "Please Enter Room Rent !!";
                    return false;
                }
            }

            return true;
        }
    }

    private void FillReRequestDetails(string vrefno)
    {
        DataTable MembDt = null;
        String entitycode  = String.Empty;

        try
        {
            objMemberBAL = new MemberBAL();
            TBRereqFiles.Visible = true;
            entitycode = Convert.ToString(Session["entitycode"]);
            MembDt = new DataTable();
            MembDt = objMemberBAL.GetReRequestMemberDetails(vrefno, entitycode);

            if (MembDt.Rows.Count > 0)
            {
                DataRow odr = MembDt.Rows[0];

                txtpname.Text = Convert.ToString(odr["PR_NAME"]);
                txtEmpName.Value = Convert.ToString(odr["EMPLOYEENAME"]);
                txtcorporate.Text = Convert.ToString(odr["PR_CORP"]);

                string[] age = Convert.ToString(odr["PR_AGE"]).Split(' ');
                if (age.Length == 2)
                {
                    txtage.Value = age[0].Trim();
                    if (DDlage.Items.FindByText(age[1].Trim()) != null)
                    {
                        DDlage.Items.FindByText(age[1].Trim()).Selected = true;
                    }
                }

                string gender = Convert.ToString(odr["PR_SEX"]);
                if (ddlsex.Items.FindByText(gender) != null)
                {
                    ddlsex.Items.FindByText(gender).Selected = true;
                }

                Lblpayerzone.Text = Convert.ToString(odr["TPAZONE"]);
                txttpaid.Value = Convert.ToString(odr["PR_TPAID"]);
                DdlRelation.Items.FindByValue("M").Selected = true;
                txtmobile.Value = Convert.ToString(odr["PR_MOBILE"]);
                txtcardtype.Text = Convert.ToString(odr["PR_POLTYPE"]);
                txtpolno.Value = Convert.ToString(odr["PR_POLNO"]);
                txtaddr.Value = Convert.ToString(odr["PR_ADD"]);
                txtmail.Value = Convert.ToString(odr["PR_MAILID"]);
                TXTIPNum.Value = Convert.ToString(odr["IP_OPNO"]);

                //if (DdlProvider.Items.FindByValue(odr["HOSPCODE"].ToString()) != null)
                //{
                //    DdlProvider.ClearSelection();
                //    DdlProvider.Items.FindByValue(odr["HOSPCODE"].ToString()).Selected = true;
                //}

                TxtHospName.Text = odr["HOSPNAME"].ToString();
                HidHospcode.Value = odr["HOSPCODE"].ToString();

                TxtCGHSCardValidity.Text = Convert.ToString(odr["TOKEN_VAL"]);
                txtEmpID.Value = Convert.ToString(odr["PR_CORPID"]);

                txtaddr.Value = odr["PR_ADD"].ToString();
                txtcorporate.Text = odr["PR_CORP"].ToString();
                TxtEmployerVillage.Text = odr["EMPLOYER_VILLAGE"].ToString();
                TxtEmployerTaluk.Text = odr["EMPLOYER_TALUK"].ToString();
                TxtEmployerDistrict.Text = odr["EMPLOYER_DISTRICT"].ToString();

                string relation = Convert.ToString(odr["RELATION"]);

                if (relation.Trim().Length > 2 & relation.Contains("|"))
                {
                    string r_code = Convert.ToString(relation.Split('|').GetValue(0));
                    if (DdlRelation.Items.FindByValue(r_code) != null)
                    {
                        DdlRelation.ClearSelection();
                        DdlRelation.Items.FindByValue(r_code).Selected = true;
                    }
                }

                if (DdlInsComp.Items.FindByValue(odr["PR_INSCOMP"].ToString()) != null)
                {
                    DdlInsComp.ClearSelection();
                    DdlInsComp.Items.FindByValue(odr["PR_INSCOMP"].ToString()).Selected = true;
                }

                //if (DdlVillage.Items.FindByText(Convert.ToString(odr["VILLAGE"])) != null)
                //{
                //    DdlVillage.Items.FindByText(Convert.ToString(odr["VILLAGE"])).Selected = true;
                //}
                TxtVillage.Text = Convert.ToString(odr["VILLAGE"]);

                TxtDistrict.Text = Convert.ToString(odr["DISTRICT"]);
                TxtState.Text = Convert.ToString(odr["state"]);
                CityTB.Text = odr["CITY"].ToString();
                CountryTB.Text = odr["COUNTRY"].ToString();
                PostalCodeTB.Text = odr["POSTCODE"].ToString();
                if (DdlFamilyCardType.Items.FindByText(Convert.ToString(odr["FAMILYCARDTYPE"])) != null)
                {
                    DdlFamilyCardType.Items.FindByText(Convert.ToString(odr["FAMILYCARDTYPE"])).Selected = true;
                }
                if (DdlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])) != null)
                {
                    DdlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])).Selected = true;
                }


                // Patient medical Information

                txtailment.Value = odr["ADAILMENT"].ToString();
                txtdofpail.Value = odr["DURADALIMENT"].ToString();
                txtehistory.Value = odr["EARHISOFAILMENT"].ToString();
                txtcfinding.Value = odr["RELAVENTCLINFIND"].ToString();

                string[] anypredis = odr["ANYPREDIS"].ToString().Split('-');

                if (anypredis.Length == 2)
                {
                    rbPredis.Items.FindByText(anypredis[0]).Selected = true;
                    TxtComplication.Text = anypredis[1];
                }
                else
                {
                    TxtComplication.Text = anypredis[0];
                }

                txtpdiagnosis1.Text = odr["PDIAGNOSIS1"].ToString();
                txtpdiagnosis2.Text = odr["PDIAGNOSIS2"].ToString();
                TxtICD1.Text = odr["ICD1"].ToString();
                TxtICD2.Text = odr["ICD2"].ToString();

                txtinvest.Value = odr["INVESTIGATION"].ToString();
                txtintensive.Value = odr["INTENSIVECARE"].ToString();
                txtmedical.Value = odr["MEDICALMANGEMENT"].ToString();
                txtsmanage.Value = odr["SURGICALMANAGEMENT"].ToString();
                txtprothers.Value = odr["PROPOSEDOTHERS"].ToString();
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

                string[] temp = odr["HYPERTENSION"].ToString().Split('-');
                rbHT.ClearSelection();
                if (temp.Length == 2)
                {
                    if (rbHT.Items.FindByValue(temp[0]) != null)
                    {
                        rbHT.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtHT.Text = temp[1];
                }
                rbDiabetic.ClearSelection();
                temp = odr["DIABETICS"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbDiabetic.Items.FindByValue(temp[0]) != null)
                    {
                        rbDiabetic.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtDiabetic.Text = temp[1];
                }

                rbHeart.ClearSelection();
                temp = odr["HEARTDISEASE"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbHeart.Items.FindByValue(temp[0]) != null)
                    {
                        rbHeart.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtHeart.Text = temp[1];
                }
                rbAsthama.ClearSelection();
                temp = odr["ASTHMA"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbAsthama.Items.FindByValue(temp[0]) != null)
                    {
                        rbAsthama.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtAsthama.Text = temp[1];
                }
                rbDiseases.ClearSelection();
                temp = odr["PREOTHERS"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbDiseases.Items.FindByValue(temp[0]) != null)
                    {
                        rbDiseases.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtDiseases.Text = temp[1];

                }
                temp = odr["COPD"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    rbCOPD.ClearSelection();
                    if (rbCOPD.Items.FindByValue(temp[0]) != null)
                    {
                        rbCOPD.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtcopd.Text = temp[1];
                }
                temp = odr["STD"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    rbSTD.ClearSelection();
                    if (rbSTD.Items.FindByValue(temp[0]) != null)
                    {
                        rbSTD.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtstd.Text = temp[1];
                }

                temp = odr["ALCOHOL_DRUGS"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    rbDrugsIntox.ClearSelection();
                    if (rbDrugsIntox.Items.FindByValue(temp[0]) != null)
                    {
                        rbDrugsIntox.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtAlcoholDrug.Text = temp[1];
                }

                char[] ch = new char[] { '-' };
                temp = odr["CANCER"].ToString().Split(ch, 2);
                if (RadCancer.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RadCancer.ClearSelection();
                    RadCancer.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RadCancer.Items.FindByValue("Not Mentioned").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtCancer.Text = temp[1];
                }

                temp = odr["EPILEPSY"].ToString().Split(ch, 2);
                if (RadEpilepsy.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RadEpilepsy.ClearSelection();
                    RadEpilepsy.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RadEpilepsy.Items.FindByValue("Not Mentioned").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtEpilepsy.Text = temp[1];
                }


                temp = odr["ARTHRITIS"].ToString().Split(ch, 2);
                if (RadArthritis.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RadArthritis.ClearSelection();
                    RadArthritis.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RadArthritis.Items.FindByValue("Not Mentioned").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtArthritis.Text = temp[1];
                }
                temp = Convert.ToString(odr["SMOKING"]).Split(ch, 2);
                if (RdoSmoking.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RdoSmoking.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RdoSmoking.Items.FindByValue("No").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtSmoking.Text = temp[1];
                }

                if (RadCongDis.Items.FindByValue(Convert.ToString(odr["CONGENT_DISEASE"])) != null)
                {
                    RadCongDis.ClearSelection();
                    RadCongDis.Items.FindByValue(Convert.ToString(odr["CONGENT_DISEASE"])).Selected = true;
                }
                if (RadConsangMarriage.Items.FindByValue(Convert.ToString(odr["CONSANG_MARRIAGE"])) != null)
                {
                    RadConsangMarriage.ClearSelection();
                    RadConsangMarriage.Items.FindByValue(Convert.ToString(odr["CONSANG_MARRIAGE"])).Selected = true;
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

                txtToDate.Value = odr["ddate"].ToString();
                txtdurstay.Value = odr["durstay"].ToString();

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

                txtmedicine.Value = odr["medicine"].ToString();
                txtexpen.Value = odr["serexpencies"].ToString();
                TxtDocName.Text = odr["treatdoctor"].ToString();
                txtdphone.Value = odr["docphnno"].ToString();
                txtdfee.Value = odr["docfees"].ToString();
                txticharge.Value = odr["invcharges"].ToString();
                txttcost.Value = odr["treatmentcost"].ToString();
                Txttcostwords.Text = odr["TCInwords"].ToString();
                txtrrent.Value = odr["ROOMRENT"].ToString();
                txtothers.Value = odr["othershosp"].ToString();
                txtcasheet.Value = odr["CASESHEET"].ToString();
                txttcost.Value = odr["TREATMENTCOST"].ToString();



                Txtdutydoctor.Value = odr["DUTYDOC_CHARGES"].ToString();
                Txtnursingcharges.Value = odr["NURSE_CHARGES"].ToString();
                txticucharge.Value = odr["ICU_CHARGES"].ToString();
                TxtSurgeonCharges.Value = odr["SURGEON_CHARGES"].ToString();
                TxtAsstSurgeon.Value = odr["ASSTSURGEON_CHARGES"].ToString();

                TxtAnesthesia.Value = odr["ANESTHESIA_CHARGES"].ToString();

                TxtImplantCharge.Value = odr["IMPLANT_CHARGES"].ToString();
                TxtConsumables.Value = odr["CONSUMABLES_CHARGES"].ToString();
                TxtDiet.Text = odr["DIET_CHARGES"].ToString();
                TxtBedsidecharges.Value = odr["BEDSIDE_CHARGES"].ToString();


                string[] tpoanesthesia = odr["TYPEOFANESTHESIA"].ToString().Split('|');
                for (int i = 0; i < tpoanesthesia.Length; i++)
                {
                    foreach (ListItem item in CBLAnesthesiaType.Items)
                    {
                        if (item.Text.Equals(tpoanesthesia[i]))
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }

                string[] preillnessdueto = odr["PRESENTILLNESSDUETO"].ToString().Split('|');
                for (int i = 0; i < preillnessdueto.Length; i++)
                {
                    foreach (ListItem item in CBLIllnessReasons.Items)
                    {
                        if (item.Text.Equals(preillnessdueto[i]))
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }
                txtregno.Value = odr["PATIENTID"].ToString();

                if ((odr["PACKAGE_PRO"].ToString().Length > 3) && (odr["PACKAGE_RATE"].ToString().Length > 1))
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

                if ((odr["PACKAGE_PROC2"].ToString().Length > 3) && (odr["PACKAGE_PROC2"].ToString().Length > 1))
                {
                    TxtPackage1.Text = odr["PACKAGE_PRO"].ToString();
                    DdlPackageRat1.Items.Insert(0, "Select");
                    DdlPackageRat1.Items[0].Value = "Select";
                    DdlPackageRat1.Items.Insert(1, odr["PACKAGE_RATE2"].ToString());
                    DdlPackageRat1.Items[1].Value = odr["PACKAGE_RATE2"].ToString();
                    DdlPackageRat1.Items[1].Selected = true;
                    TxtHidRebind1.Value = odr["PACKAGE_RATE2"].ToString();
                    TxtSelrate1.Value = odr["PACKAGE_RATE2"].ToString();

                }
                if ((odr["PACKAGE_PROC3"].ToString().Length > 3) && (odr["PACKAGE_RATE3"].ToString().Length > 1))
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
                if ((odr["PACKAGE_PROC4"].ToString().Length > 3) && (odr["PACKAGE_RATE4"].ToString().Length > 1))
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
                if ((odr["PACKAGE_PROC5"].ToString().Length > 3) && (odr["PACKAGE_RATE5"].ToString().Length > 1))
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

                TxtImplantName.Text = odr["IMPLANTNAME"].ToString();

                RadioButtonList1.Visible = false;

                string preauthstatus = odr["preauthstatus"].ToString();
                string tparesponse = odr["tparesponse"].ToString();

                ListItem[] hospstatus = objHelperBAL.GetHospitalStatus();
                if ((preauthstatus == "APPROVED") || (preauthstatus == "ENHANCED") || (preauthstatus == "ENHANCE") || (preauthstatus == "RECOMMENDED") || (preauthstatus == "ACKNOWLEDGED") || (preauthstatus == "NO COMMENT"))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("4"))
                        {
                            LblReqType.Text = item.Text;
                            break;
                        }
                    }
                }
                else if (((preauthstatus == "DENIED") && (tparesponse.Length > 3)) || (preauthstatus == "RECONSIDER") || (preauthstatus == "NOT ENTITLED"))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("5"))
                        {
                            LblReqType.Text = item.Text;
                            break;
                        }
                    }
                }
                else if (((preauthstatus == "NEED MORE INFO") && (tparesponse.Length > 3)) || ((preauthstatus == "INFO SUBMITTED") && (tparesponse.Length < 3)))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("3"))
                        {
                            LblReqType.Text = item.Text;
                            break;
                        }
                    }
                }
                else if (preauthstatus == "SUBMITTED")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if ((item.Value.Equals("1")) || (item.Value.Equals("2")))
                        {
                            LblReqType.Text = "";
                            RadioButtonList1.Visible = true;
                            break;
                        }
                    }

                }
                else if (preauthstatus == "EMERGENCY")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("2"))
                        {
                            LblReqType.Text = item.Text;
                            break;
                        }
                    }
                }
                else if (preauthstatus == "REFERRAL")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if ((item.Value.Equals("2")) || (item.Value.Equals("6")))
                        {
                            LblReqType.Text = item.Text;
                            break;
                        }
                    }
                }
                else if ((preauthstatus == "CASHLESS REQUEST") || (preauthstatus == "ACCEPTED") || ((preauthstatus == "NEED MORE INFO") && (tparesponse.Length < 3)) || ((preauthstatus == "INFO SUBMITTED") && (tparesponse.Length > 3)))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if ((item.Value.Equals("7")) || (item.Value.Equals("8")) || (item.Value.Equals("9")))
                        {
                            LblReqType.Text = item.Text;
                            break;
                        }
                    }
                }
                else if ((preauthstatus == "CANCELLED") || (preauthstatus == "DENIED"))
                {
                    BtnSubmit.Visible = false;
                }

                FileUpload[] FileControlsArr = { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15, File16, File17, File18, File19, File20 };
                TextBox[] FileRemarksArr ={ txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8, txtremark9, txtremark10, txtremark11, txtremark12, txtremark13, txtremark14, txtremark15, txtremark16, txtremark17, txtremark18, txtremark19, txtremark20 };

                for (int i = 0; i < 20; i++)
                {
                    if (odr[FileControlsArr[i].ID].ToString().Length > 3)
                    {
                        FileControlsArr[i].Enabled = false;
                        FileRemarksArr[i].Enabled = false;

                    }
                }
            }
        }
        finally
        {
            if (MembDt != null) MembDt.Dispose();
        }
    }
     
    private bool IsDouble(String text) 
    {
        double result; 
        return (Double.TryParse(text, out result)); 
    }

    private bool IsInteger(String text) 
    {
        Int32 result; 
        return (Int32.TryParse(text, out result)); 
    }
    #endregion

    #region EVENT FUNCTIONS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        try
        {
            objHelperBAL = new HelperBAL();
            objMasterVillageBAL = new MasterVillageBAL();
            objMasterCardBAL = new MasterCardBAL();
            objFamilyMasterBAL = new FamilyMasterBAL();

            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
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

                if (!IsPostBack)
                {
                    ViewState["redirectURL"] = string.Empty;

                    if (Request.UrlReferrer != null)
                    {
                        ViewState["redirectURL"] = Request.UrlReferrer.AbsoluteUri;
                    }

                    // TxtPackage.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                    // TxtPackage.Attributes.Add("onkeyup", "javascript:ValidatePackageAval();");
                    // DdlProvider.Attributes.Add("onchange", "javascript:SetContextKey('onchange');");
                    //TxtPackage.Attributes.Add("onBlur", "javascript:ValidatePackagename();");
                    //DdlPackageRate.Attributes.Add("onchange", "javascript:GetSelRate();");

                    txtcorporate.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtEmployerVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtEmployerTaluk.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtEmployerDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    CityTB.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtHospName.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");

                    txtrrent.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtdfee.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtdurstay.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    Txtdutydoctor.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    Txtnursingcharges.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txticucharge.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtmedicine.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txticharge.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtSurgeonCharges.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtAsstSurgeon.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtAnesthesia.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtexpen.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

                    TxtImplantCharge.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtConsumables.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtDiet.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtBedsidecharges.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtothers.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

                    BtnSubmit.Attributes.Add("onclick", "return FinalValidation();");
                    txtage.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtmobile.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    PostalCodeTB.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txttcost.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    ddlsex.Attributes.Add("Onchange", "javascript:return ShowHideMaternity();");
                    TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                    TxtHospName.Attributes.Add("OnKeyPress", "javascript:ClearHospcode();");

                    GetAffiliatedProvider();
                    DdlPackageRate.DataBind();
                    DdlRelation.Items.AddRange(objHelperBAL.GetRelation());
                    CBLIllnessReasons.Items.AddRange(objHelperBAL.GetPresentIllnessCause());
                    CBLAnesthesiaType.Items.AddRange(objHelperBAL.GetTypeofAnesthesia());
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    hidTpacode.Value = entitycode;
                    CustomizeLabelHeader(entitycode);

                    string cachekey = entitycode + "EnablePayerVillage";
                    dt = new DataTable();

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
                        TR_Village.Visible = false;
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
                        DdlFamilyCardType.Visible = true;
                        TR_familyType.Visible = true;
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

                        DdlFamilyCardType.Items.Insert(0, "Select Card Type");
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
                        DdlFamilyType.Visible = true;
                        TR_familyType.Visible = true;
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

                    if (flag == false)
                    {
                        TR_familyType.Visible = false;
                    }

                    ViewState["memberid"] = "";
                    MessageLBL.Text = "New Preauth !!";

                    if (Request.QueryString["memberid"] != null)
                    {
                        string memberid = Convert.ToString(Request.QueryString["memberid"]);

                        if ((memberid.Length > 5) && (memberid.Length <= 30))
                        {
                            if (objHelperBAL.CheckBlackList(memberid))
                            {
                                MessageLBL.Text = "Invalid Member Id !!";
                            }
                            else
                            {
                                ViewState["memberid"] = memberid;
                                FillMemberDetails(memberid);
                                ////txtpolno.Attributes.Add("ReadOnly", "True");
                                ////txttpaid.Attributes.Add("ReadOnly", "True");
                            }
                        }
                        else
                        {
                            MessageLBL.Text = "Invalid Member Id !!";
                        }
                    }
                    else if ((Request.QueryString["refno"] != null) && (Request.QueryString["reqtype"] != null))
                    {
                        string refno = Convert.ToString(Request.QueryString["refno"]);
                        string reqtype = Convert.ToString(Request.QueryString["reqtype"]);

                        if ((refno.Length > 5) && (refno.Length <= 30))
                        {
                            if (objHelperBAL.CheckBlackList(refno))
                            {
                                MessageLBL.Text = "Invalid Refno !!";
                            }
                            else
                            {
                                if (reqtype.Equals("rerequest"))
                                {
                                    MessageLBL.Text = "Preauth Re-Request !!";
                                    ViewState["refno"] = refno;
                                    BtnSubmit.Text = "Re-Request";
                                    FillReRequestDetails(refno);
                                    txtpolno.Disabled = true;
                                    txttpaid.Disabled = true;
                                    BtnMemberSearch.Visible = false;
                                    ////txtpolno.Attributes.Add("ReadOnly", "True");
                                    ////txttpaid.Attributes.Add("ReadOnly", "True");
                                }
                            }
                        }
                        else
                        {
                            MessageLBL.Text = "Invalid Refno !!";
                        }
                    }

                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.Message + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.Message + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            //DdlPackageRate.Items.Clear();
            //string selrate = TxtSelrate.Value.Trim();
            //string avalrates = TxtHidRebind.Value.Trim();
            //char[] ch = new char[] { '|' };
            //string[] Allrates = avalrates.Split(ch);
            //DdlPackageRate.Items.Insert(0, "Select");
            //DdlPackageRate.Items[0].Value = "Select";
            //for (int i = 0; i < Allrates.Length; i++)
            //{
            //    DdlPackageRate.Items.Insert(i + 1, Allrates[i].Trim());
            //    DdlPackageRate.Items[i + 1].Value = Allrates[i].Trim();
            //}
            //if (DdlPackageRate.Items.FindByText(selrate) != null)
            //{
            //    DdlPackageRate.Items.FindByText(selrate).Selected = true;
            //}

            TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4 };
            DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4 };
            HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4 };
            HtmlInputHidden[] txtHidAllRate = new HtmlInputHidden[] { TxtHidRebind, TxtHidRebind1, TxtHidRebind2, TxtHidRebind3, TxtHidRebind4 };

            string selrate = "";
            string avalrates = "";
            char[] ch = new char[] { '|' };
            string[] Allrates = new string[] { };

            for (int pcont = 0; pcont < txtPackage.Length; pcont++)
            {
                ddlpackgeRate[pcont].Items.Clear();
                selrate = txtHidRate[pcont].Value.Trim();
                avalrates = txtHidAllRate[pcont].Value.Trim();

                Allrates = avalrates.Split(ch);
                ddlpackgeRate[pcont].Items.Insert(0, "Select");
                ddlpackgeRate[pcont].Items[0].Value = "Select";
                for (int i = 0; i < Allrates.Length; i++)
                {
                    ddlpackgeRate[pcont].Items.Insert(i + 1, Allrates[i].Trim());
                    ddlpackgeRate[pcont].Items[i + 1].Value = Allrates[i].Trim();
                }
                if (ddlpackgeRate[pcont].Items.FindByText(selrate) != null)
                {
                    ddlpackgeRate[pcont].Items.FindByText(selrate).Selected = true;
                }
            }

            if (FinalValidation())
            {
                if (BtnSubmit.Text.Equals("Re-Request"))
                {
                    UpdateReRequest();
                    Response.Redirect(ViewState["redirectURL"].ToString());
                    // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('submitted');", true);
                }
                else
                {
                    UpdateToDataBase();
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.Message + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.Message + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    #endregion
}
