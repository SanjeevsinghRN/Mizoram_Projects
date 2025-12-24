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

public partial class CGHS_PatientVisitResponse : System.Web.UI.Page
{
    DownloadBAL fBAL = new DownloadBAL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
        }
        else
        {
            if (!IsPostBack)
            {
                hidVisitId.Value = Convert.ToString(Request.QueryString["HospVisitId"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                FillPatinetVisit(entitycode, hidVisitId.Value);
            }
        }
    }

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            string status = ddlStatus.SelectedItem.Text;
            string Remarks = txtRemarks.Text;
            string userid = Convert.ToString(Session["userid"]);
            PatientVisitBAL objPatientVisitBAL = new PatientVisitBAL();
            objPatientVisitBAL.InsertPatintVisitProcess(status, Remarks, userid, hidVisitId.Value);
            Response.Redirect("PatientVisit.aspx");
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!! " + Ex.ToString();
        }
    }

    private void FillPatinetVisit(string entitycode, string VisitId)
    {
        try
        {
            PatientVisitBAL objPatientVisitBAL = new PatientVisitBAL();
            DataTable dt = objPatientVisitBAL.FillPatintVisitData(VisitId);
            if (dt.Rows.Count > 0)
            {
                DataRow dRow = dt.Rows[0];
                lblPatientName.Text = Convert.ToString(dRow["PR_NAME"]);
                lblAgeandGender.Text = Convert.ToString(dRow["PR_AGE"]) + "/" + Convert.ToString(dRow["PR_SEX"]);
                lblMobileno.Text = Convert.ToString(dRow["PR_MOBILE"]);
                lblSmartCardNo.Text = Convert.ToString(dRow["PR_POLNO"]);

                lblRefno.Text = Convert.ToString(dRow["REFNO"]);
                lblHospitalName.Text = Convert.ToString(dRow["HOSPNAME"]);
                lblTreatmentPlan.Text = Convert.ToString(dRow["TREATMENT_TYPE"]);
                lblDOA.Text = Convert.ToString(dRow["ADATE"]);

                lblDOS.Text = Convert.ToString(dRow["EXPECTED_DATE_SURGERY"]);
                lblDOD.Text = Convert.ToString(dRow["DDATE"]);
                lblProcedure.Text = Convert.ToString(dRow["PACKAGE_PRO"]);
                lblTreatmentSatisfied.Text = Convert.ToString(dRow["Treatment_Satisfied"]) == "1" ? "Yes" : "No";
                lnkSatisfied.Text = Convert.ToString(dRow["Treatment_Complaintletter"]);

                lblMoneyColleted.Text = Convert.ToString(dRow["MoneyCollection"]) == "1" ? "Yes" : "No";
                lblAmountCollected.Text = Convert.ToString(dRow["Amountcollected"]);
                lnkBill.Text = Convert.ToString(dRow["MoneyCollection_Bill_UPLOAD"]);
                lnkComplaintLetter.Text = Convert.ToString(dRow["MoneyCollection_letter"]);

                lnkPatientPhoto.Text = Convert.ToString(dRow["PatientPhoto"]);
                lblPreauthStatus.Text = Convert.ToString(dRow["PatientStatus"]);
                
                if (Convert.ToString(dRow["Longitude"]).Contains("Longitude:"))
                    lblLongitude.Text = Convert.ToString(dRow["Longitude"]).Replace("Longitude:", "");
                else
                    lblLongitude.Text = Convert.ToString(dRow["Longitude"]);

                if (Convert.ToString(dRow["Latitude"]).Contains("Latitude:"))
                {
                    lblLatitude.Text = Convert.ToString(dRow["Latitude"]).Replace("Latitude:", "");
                }
                else
                    lblLatitude.Text = Convert.ToString(dRow["Latitude"]);
                
                if (dRow["PO_STATUS"].ToString() != "Submitted")
                {
                    if (ddlStatus.Items.FindByText(dRow["PO_STATUS"].ToString()) != null)
                    {
                        ddlStatus.Items.FindByText(dRow["PO_STATUS"].ToString()).Selected = true;
                        ddlStatus.Enabled = false;
                    }
                    txtRemarks.Text = dRow["PO_REMARKS"].ToString();
                    txtRemarks.Enabled = false;

                    lblProcessedBy.Visible = true;
                    lblProcessedBy.Text = "Processed by " + dRow["PO_UPDATEDBY"].ToString() + " On " + dRow["PO_UPDATEDTIME"].ToString();
                    BtnUpdate.Visible = false;
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }


    protected void lnkSatisfied_Click(object sender, EventArgs e)
    {
        try
        {
            if (lnkSatisfied.Text.Length > 3)
            {
                DownloadFile(lnkSatisfied.Text);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    protected void lnkBill_Click(object sender, EventArgs e)
    {
        try
        {
            if (lnkBill.Text.Length > 3)
            {
                DownloadFile(lnkBill.Text);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    protected void lnkComplaintLetter_Click(object sender, EventArgs e)
    {
        try
        {
            if (lnkComplaintLetter.Text.Length > 3)
            {
                DownloadFile(lnkComplaintLetter.Text);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void lnkPatientPhoto_Click(object sender, EventArgs e)
    {
        try
        {
            if (lnkPatientPhoto.Text.Length > 3)
            {
                DownloadFile(lnkPatientPhoto.Text);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    private void DownloadFile(string FileName)
    {
        try
        {
            string fixedpath = ConfigurationManager.AppSettings["UploadAttachPath"] + "\\";
            string path = fixedpath + FileName;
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
                Lblmsg.Text = "This file does not exist.";
            }
            /*
            byte[] returnFile = fBAL.downloadFiles("MOBILEAPP", FileName);   //added by Karthick on 15-12-2014 - file upload download
            if (returnFile != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFile);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                    Lblmsg.Text = "The server is busy. Please download the file after sometime.";
                }
                else
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + FileName);
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFile);
                    Response.End();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
            }
            */
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
}
