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

public partial class CGHS_ProjectOfficerMIS : System.Web.UI.Page
{
    HospitalVisitBAL objHospitalVisitBAL = null;
    PatientVisitBAL objPatientVisitBAL = null;
    HelperBAL objHelper = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
        }
        else
        {
        }
    }
    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        try
        {
            GenerateMIS();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an Network exception. Please inform the IT Team !! ";
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an exception. Please inform the IT Team !!" + Ex.ToString();
        }
    }
    protected void Expandmis_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtMIS = new DataTable();
            dtMIS = (DataTable)ViewState["PO_MIS"];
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

    private void GenerateMIS()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string Status = Convert.ToString(ddlStatus.SelectedValue);
        string RequestType = Convert.ToString(RequestTypeDDL.SelectedValue);
        if (RequestType == "1")
        {
            FillPatintVisitInbox(entitycode, Status);
            GridHospitalVisit.Visible = false;
        }
        else
        {
            FillHospitalVisitInbox(entitycode, Status);
            GridPatientVisit.Visible = false;
        }
    }
    private void FillHospitalVisitInbox(string entitycode, string Status)
    {
        try
        {
            objHospitalVisitBAL = new HospitalVisitBAL();

            DataTable dt = objHospitalVisitBAL.FillHospitalVisitMIS(entitycode, Status, txtFromDate.Value, txtToDate.Value);

            GridHospitalVisit.Visible = true;
            GridHospitalVisit.DataSource = dt;
            GridHospitalVisit.DataBind();
            ViewState["PO_MIS"] = dt;

            if (dt.Rows.Count == 0)
            {
                Lblmsg.Text = "No items to display.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an Network exception. Please inform the IT Team !! ";
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an exception. Please inform the IT Team !!" + Ex.ToString();
        }
    }

    private void FillPatintVisitInbox(string entitycode, string Status)
    {
        try
        {
            objPatientVisitBAL = new PatientVisitBAL();
            DataTable dt = objPatientVisitBAL.FillHospitalVisitMIS(entitycode, Status, txtFromDate.Value, txtToDate.Value);

            GridPatientVisit.Visible = true;
            GridPatientVisit.DataSource = dt;
            GridPatientVisit.DataBind();
            ViewState["PO_MIS"] = dt;

            if (dt.Rows.Count ==0)
            {
                Lblmsg.Text = "No items to display.";
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void DownloadMIS(DataTable soDt)
    {
        DataTable oDt = new DataTable();
        objHelper = new HelperBAL();
        oDt = soDt.Copy();
        string RequestType = Convert.ToString(RequestTypeDDL.SelectedValue);
        if (RequestType == "1")
        {

            oDt.Columns["VisitID"].ColumnName = "Ref ID";
            oDt.Columns["REFNO"].ColumnName = "CMCHIS Ref ID";
            oDt.Columns["VigilanceofficerName"].ColumnName = "Vigilance officer Name";
            oDt.Columns["DateofVisit"].ColumnName = "Date of Visit";
            oDt.Columns["DISTRICT"].ColumnName = "District";

            oDt.Columns["activityassignedby"].ColumnName = "Origin of activity assigned by";
            oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
            oDt.Columns["PR_AGE"].ColumnName = "Age";
            oDt.Columns["PR_MOBILE"].ColumnName = "Mobile No";
            oDt.Columns["PR_POLNO"].ColumnName = "Smart Card No";

            oDt.Columns["HOSPNAME"].ColumnName = "Hospital Name";
            oDt.Columns["TREATMENT_TYPE"].ColumnName = "Treatment Plan";
            oDt.Columns["ADATE1"].ColumnName = "Date of Admission";
            oDt.Columns["EXPECTED_DATE_SURGERY1"].ColumnName = "Date of Surgery";
            oDt.Columns["DDATE1"].ColumnName = "Date of Discharge";

            oDt.Columns["PACKAGE_PRO"].ColumnName = "Procedure";
            oDt.Columns["Treatment_Satisfied1"].ColumnName = "Treatment Satisfied";
            oDt.Columns["MoneyCollection1"].ColumnName = "Money Collection";
            oDt.Columns["Amountcollected"].ColumnName = "Amount collected";
            oDt.Columns["PatientStatus"].ColumnName = "Patient Status";
			oDt.Columns.Remove("Treatment_Satisfied");
			oDt.Columns.Remove("MoneyCollection");
        }
        else
        {
            oDt.Columns["HospVisitId"].ColumnName = "Ref No.";
            oDt.Columns["VigilanceofficerName"].ColumnName = "Vigilance officer Name";
            oDt.Columns["DateofDPOorDCvisits1"].ColumnName = "Date of Visit";
            oDt.Columns["DISTRICT"].ColumnName = "District";
            oDt.Columns["HospitalName"].ColumnName = "Hospital Name";

            oDt.Columns["Hospitalofficial"].ColumnName = "Name of MD / Hospital official";
            oDt.Columns["Remarksofofficial"].ColumnName = "Remarks of MD / Hospital official";
            oDt.Columns["DisplaySchemeBoard1"].ColumnName = "Display of Scheme Board";
            oDt.Columns["insCoordinatorName"].ColumnName = "Name of Insurance Coordinator";
            oDt.Columns["insCoordinatorMOBNO"].ColumnName = "Insurance Coordinator Mobile No";

            oDt.Columns["IsCoordinatorRegular1"].ColumnName = "Whether Insurance Coordinator was present and he / she is regular";
            oDt.Columns["CoordinatorRemarks"].ColumnName = "If NO, Remarks";
            oDt.Columns["IsfacilitiesProvided1"].ColumnName = "Required facilities provided by hospital to Insurance coordinator";
            oDt.Columns["FacilitiesRemarks"].ColumnName = "If NO Remarks";
            oDt.Columns["DPOorDCvisits1"].ColumnName = "DPO / DC visits the hospital periodically";

            oDt.Columns["DateofVisit1"].ColumnName = "If NO, Mention last date of visit";
            oDt.Columns["NoOfInpatients"].ColumnName = "No. of Inpatients in the hospital during visit";
            oDt.Columns["NoOfMedicalpatients"].ColumnName = "No. of patients – Medical Management";
            oDt.Columns["NoOfSurgicalpatients"].ColumnName = "No. of patients – Surgical Management";
            oDt.Columns["NoOfawaitingpatients"].ColumnName = "No. of Patients – awaiting for Surgery";

            oDt.Columns["DvoRemarks"].ColumnName = "Remarks of DVO";
			
			oDt.Columns.Remove("DisplaySchemeBoard");
			oDt.Columns.Remove("IsCoordinatorRegular");
			oDt.Columns.Remove("IsfacilitiesProvided");
			oDt.Columns.Remove("DPOorDCvisits");
        }
        string strBody = objHelper.DataTable2ExcelString(oDt);
        Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
        Response.AppendHeader("Content-disposition", "attachment; filename=ExpandedMISReport.xls");
        Response.Write(strBody);


    }
}
