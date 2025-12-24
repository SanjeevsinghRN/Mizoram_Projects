using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AAT_ClinicalMIS : System.Web.UI.Page
{
    int CacheExp = 5;
    WellnessBAL objWellnessBAL = new WellnessBAL();
    HelperBAL objHelper = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        ObjectDataSource1.SelectMethod = "Select";
        ObjectDataSource1.TypeName = "ClinicalMIS";
        dgrdsearch.DataSourceID = "ObjectDataSource1";
        string Cachekey = "ClinicalMIS_" + Session.SessionID;
        if (!IsPostBack)
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            if (entitytype.Equals("AT"))
            {
                tpaHeader.Visible = false;
            }
            AATFillZone();
            getAffHospitals();
            Cache.Remove(Cachekey);
        }
        int pageIndex = 0;
        if (Session["ClinicalMIS_PageIndex"] != null)
        {
            pageIndex = Convert.ToInt32(Session["ClinicalMIS_PageIndex"]);
        }
        else
        {
            pageIndex = 0;
        }
        dgrdsearch.PageIndex = pageIndex;
    }

    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";

        
        if ((txtFromDate.Value.Length == 10  &&  txtToDate.Value.Length == 10) )
        {
            if ((txtRefno.Text.ToString().Length > 0 && txtRefno.Text.ToString().Length < 3) || (txtReportRefno.Text.ToString().Length > 0 && txtReportRefno.Text.ToString().Length < 3) || (txtMobile.Text.ToString().Length > 0 && txtMobile.Text.ToString().Length < 3) || (txtPatientName.Text.ToString().Length > 0 && txtPatientName.Text.ToString().Length < 3))
            {
                Lblmsg.Text = "Please enter search input with minimum 3 characters  !!!";
            }
            else
            {
                FillGridView();
            }
        }
        else
        {
            Lblmsg.Text = "Please select the from date and to date";
            //message.Text = "AASASA";
        }
    }
    private void FillGridView()
    {
        DataTable globalDataTable = new DataTable();
        globalDataTable = null;
        try
        {
            this.dgrdsearch.DataSource = null;
            string Cachekey = "ClinicalMIS_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {

                string FromDate = string.Empty;
                string ToDate = string.Empty;
                if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                {
                    FromDate = txtFromDate.Value.Trim();
                    ToDate = txtToDate.Value.Trim();
                }
                string entitycode = Convert.ToString(Session["entitycode"]);
                string entitytype = Convert.ToString(Session["entitytype"]);                
                string district = ddlDistrict.SelectedValue.ToString().Trim();
                string hospcode = ddltpa.SelectedValue.ToString().Trim();
                string status = DdlStatus.SelectedItem.Text.Trim();
                if (entitytype.Equals("AT"))
                {
                    hospcode = entitycode;
                    entitycode = string.Empty;
                    tpaHeader.Visible = false;
                }

                string refno = txtRefno.Text.Trim();
                string mobileNo = txtMobile.Text.Trim();
                string patientName = txtPatientName.Text.Trim();
                string reportrefno = txtReportRefno.Text.Trim();

                globalDataTable = objWellnessBAL.GetReportInbox(entitycode, district, hospcode, status, FromDate, ToDate, refno, mobileNo, patientName, reportrefno);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;
                Session["Clinical_MIS"] = globalDataTable;
            }
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = " There is no Item to Show !!";
            }

        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }
    protected void Expandmis_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtMIS = new DataTable();
            dtMIS = (DataTable)Session["Clinical_MIS"];
            if (dtMIS != null)
            {
                if (dtMIS.Rows.Count > 0)
                {
                    DownloadMIS(dtMIS);
                }
                else
                {
                    Lblmsg.Text = "No items to display.";
                }
            }
            else
            {
                Lblmsg.Text = "No items to display.";
            }
        }
        catch (Exception)
        {

            throw;
        }
    }

    private void DownloadMIS(DataTable soDt)
    {
        DataTable oDt = new DataTable();
        objHelper = new HelperBAL();
        oDt = soDt.Copy();

        oDt.Columns["REFNO"].ColumnName = "PIN";
        oDt.Columns.Remove("HOSP_CODE");
        oDt.Columns["AATNAME"].ColumnName = "Hospital Name";
        oDt.Columns["PATIENT_NAME"].ColumnName = "Patient Name";
        oDt.Columns["DATE_OF_BIRTH"].ColumnName = "Date of Birth";
        oDt.Columns["AGE"].ColumnName = "Age";
        oDt.Columns["AGE_TIME"].ColumnName = "Age_Time";
        oDt.Columns["GENDER"].ColumnName = "Gender";
        oDt.Columns["MOBILE"].ColumnName = "Mobile";
        oDt.Columns["ADDRESS"].ColumnName = "Address";
        oDt.Columns["PATIENT_VILLAGE"].ColumnName = "Village";
        oDt.Columns["PATIENT_TALUK"].ColumnName = "Taluk";
        oDt.Columns["PATIENT_DISTRICT"].ColumnName = "District";
        oDt.Columns["PATIENT_STATE"].ColumnName = "State";
        oDt.Columns["PATIENT_COUNTRY"].ColumnName = "Country";
        oDt.Columns["PINCODE"].ColumnName = "Pincode";
        oDt.Columns["LOCALITY_TYPE"].ColumnName = "Locality Type";
        oDt.Columns.Remove("AADHAARNO");
        oDt.Columns["FAMILY_CARD_NO"].ColumnName = "Ration Card No.";
        oDt.Columns["CMCHISTNNO"].ColumnName = "URN No";
        oDt.Columns["HMISNO"].ColumnName = "HMIS PIN No";
        //oDt.Columns["BLOCK"].ColumnName = "BLOCK";
        //oDt.Columns["PHC"].ColumnName = "PHC";
        //oDt.Columns["HSC"].ColumnName = "HSC";
        //oDt.Columns["VHN"].ColumnName = "VHN";
        oDt.Columns.Remove("BLOCK");
        oDt.Columns.Remove("PHC");
        oDt.Columns.Remove("HSC");
        oDt.Columns.Remove("VHN");
        oDt.Columns["REPORTREFNO"].ColumnName = "ReportRefno";
        oDt.Columns["CHECKUP_HISTORYID"].ColumnName = "Patient History id";
        oDt.Columns["HEIGHTS"].ColumnName = "Height(cms)";
        oDt.Columns["WEIGHTS"].ColumnName = "Weight(kgs)";
        oDt.Columns["BMI"].ColumnName = "BMI";
        oDt.Columns["BPS"].ColumnName = "BPS";
        oDt.Columns["PR"].ColumnName = "PR";
        oDt.Columns["RBS"].ColumnName = "RBS";
        oDt.Columns["CANCER_CERVIX"].ColumnName = "Cancer Cervix(VIA/VILI)";
        oDt.Columns["CANCER_BREAST"].ColumnName = "Cancer Breast(CBE)";
        oDt.Columns["CANCER_ORAL"].ColumnName = "Cancer Oral";
        oDt.Columns["EYE_ACUITYVISION"].ColumnName = "Eye Screening for acuity of vision";
        oDt.Columns["EYE_SCREENING"].ColumnName = "Eye Screening for Cataract";
        oDt.Columns["EYE_SCREENING_TYPE"].ColumnName = "Eye Screening Type";
        oDt.Columns["EYE_SCREENING_REMARKS"].ColumnName = "Eye Screening Remarks";
        oDt.Columns["SKIN_SCREENING"].ColumnName = "Skin Screening";
        oDt.Columns["SKIN_SCREENING_TYPE"].ColumnName = "Skin Screening Type";
        oDt.Columns["SKIN_SCREENING_REMARKS"].ColumnName = "Skin Screening Remarks";
        oDt.Columns["USG_ABDOMEN"].ColumnName = "USG - Abdomen";
        oDt.Columns["USG_ABDOMEN_TYPE"].ColumnName = "USG - Abdomen Type";
        oDt.Columns["USG_ABDOMEN_REMARKS"].ColumnName = "USG - Abdomen Remarks";
        oDt.Columns["ECG"].ColumnName = "ECG";
        oDt.Columns["ECG_TYPE"].ColumnName = "ECG Type";
        oDt.Columns["ECG_REMARKS"].ColumnName = "ECG Remarks";
        oDt.Columns["OTHERS"].ColumnName = "Others";
        oDt.Columns["DATEOFVISIT"].ColumnName = "Date of Visit";
        oDt.Columns["BLOOD_COUNT"].ColumnName = "Blood Total Count";
        oDt.Columns["DIFFERENTIAL_COUNT_N"].ColumnName = "Differential Count DLC-N";
        oDt.Columns["DIFFERENTIAL_COUNT_E"].ColumnName = "Differential Count DLC-E";
        oDt.Columns["DIFFERENTIAL_COUNT_L"].ColumnName = "Differential Count DLC-L";
        oDt.Columns["DIFFERENTIAL_COUNT_M"].ColumnName = "Differential Count DLC-M";
        oDt.Columns["DIFFERENTIAL_COUNT_B"].ColumnName = "Differential Count DLC-B";
        oDt.Columns["HEMOGLOBIN"].ColumnName = "Hemoglobin";
        oDt.Columns["BLOOD_CHOLESTEROL"].ColumnName = "Blood Cholesterol";
        oDt.Columns["BLOOD_CREATININE"].ColumnName = "Blood Creatinine";
        oDt.Columns["BLOOD_GROUPING_AND_TYPING"].ColumnName = "Blood Grouping and Typing";
        oDt.Columns["PERIPHERAL_SMEAR"].ColumnName = "Peripheral Smear";
        oDt.Columns["SPUTUM_MICROSCOPY"].ColumnName = "Sputum Microscopy";
        oDt.Columns["URINE_ALBUMIN"].ColumnName = "Urine Albumin";
        oDt.Columns["URINE_SUGAR"].ColumnName = "Urine Sugar";
        oDt.Columns["URINE_DEPOSITS"].ColumnName = "Urine Deposits";
        oDt.Columns["X_RAY"].ColumnName = "X ray";
        oDt.Columns["X_RAY_TYPE"].ColumnName = "X ray Type";
        oDt.Columns["X_RAY_REMARKS"].ColumnName = "X ray Remarks";
        oDt.Columns["GENERAL_EXAMINATION"].ColumnName = "General Examination";
        oDt.Columns["REVIEW_DATE"].ColumnName = "Review Date";
        oDt.Columns["SUBMIT_BY"].ColumnName = "Submitted by";
        oDt.Columns["SUBMIT_DATE"].ColumnName = "Submitted Date";
        oDt.Columns["SUBMIT_STATUS"].ColumnName = "Submit Status";
        oDt.Columns["CREATED_DATE"].ColumnName = "Created Date";

        string strBody = objHelper.DataTable2ExcelString(oDt);
        Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
        Response.AppendHeader("Content-disposition", "attachment; filename=AATMISReport.xls");
        Response.Write(strBody);


    }
    protected void dgrdsearch_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string type = e.CommandName.ToString().Trim();

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "ClinicalMIS_PageIndex" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["ClinicalMIS_PageIndex"] = dgrdsearch.PageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString();
            //appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
            //appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }

    private void getAffHospitals()
    {
        DataTable getAffHospDT = null;

        try
        {
            ddltpa.Items.Clear();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string keyEntityCodeCahe = entitycode + "_AATHOSP_AFF";
            getAffHospDT = new DataTable();

            if (Cache[keyEntityCodeCahe] == null)
            {
                objWellnessBAL.getAffEntities(entitycode, entitytype);
            }

            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            ddltpa.DataSource = getAffHospDT;
            ddltpa.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            ddltpa.DataBind();

            ddltpa.Items.Insert(0, "Select Hospital");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }
    private void AATFillZone()
    {
        DataTable getAffAATdT = null;
        try
        {
            ddlDistrict.Items.Clear();
            if (Cache["AATAffZone"] == null)
            {
                objWellnessBAL.GetAATAffZone();
            }
            getAffAATdT = new DataTable();
            getAffAATdT = (DataTable)Cache["AATAffZone"];
            ddlDistrict.DataSource = getAffAATdT;
            ddlDistrict.DataTextField = Convert.ToString(getAffAATdT.Columns[1]);
            ddlDistrict.DataValueField = Convert.ToString(getAffAATdT.Columns[0]);
            ddlDistrict.DataBind();
            ddlDistrict.Items.Insert(0, "Select District");
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

}