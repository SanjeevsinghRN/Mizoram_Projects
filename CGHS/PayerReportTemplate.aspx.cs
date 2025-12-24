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
using System.IO;
using Oracle.ManagedDataAccess.Client;

public partial class CGHS_PayerReportTemplate : System.Web.UI.Page
{
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    FieldDoctorBAL objFieldDoctorBAL = null;
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 6-11-2014 - file upload download



    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            Lblmsg.Text = "";
            if (!IsPostBack)
            {
                string entitytype = Convert.ToString(Session["entitytype"]);
                if (entitytype.Equals("T") || entitytype.Equals("I"))
                {
                    GridTemplate.Visible = false;
                    string userRole = Convert.ToString(Session["userrole"]);
                    if (userRole.Contains("CMO") || userRole.Contains("Admin") || userRole.Contains("Head") || userRole.Contains("Manager"))
                    {

                    }
                    else
                    {
                        File1.Visible = false;
                        File2.Visible = false;
                        File3.Visible = false;
                        File4.Visible = false;
                        BtnSave.Visible = false;
                    }
                }
                else
                {
                    Tab_PayerReport.Visible = false;
                    BtnSave.Visible = false;
                }
                FillTemplateData();
            }
        }

    }

    protected void LBDownload_Click(object sender, EventArgs e)
    {
        string filename = ((LinkButton)sender).Text.Trim();
        Download_Click(filename);
    }

    protected void GridTemplate_OnRowCommand(object sender, CommandEventArgs e)
    {
        string commandname = e.CommandName;
        int rowindex = Convert.ToInt32(e.CommandArgument.ToString());
        string filename = "";
        switch (commandname)
        {
            case "PatSatLetter":
                filename = GridTemplate.DataKeys[rowindex].Values[0].ToString();
                break;
            case "DisSummary":
                filename = GridTemplate.DataKeys[rowindex].Values[1].ToString();
                break;
            case "Fieldreport":
                filename = GridTemplate.DataKeys[rowindex].Values[2].ToString();
                break;
            case "DeathDetails":
                filename = GridTemplate.DataKeys[rowindex].Values[3].ToString();
                break;
        }
        Download_Click(filename);
    }

    protected void GridTemplate_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton btn = (LinkButton)e.Row.Cells[1].Controls[0];
            btn.Text = GridTemplate.DataKeys[e.Row.RowIndex].Values[0].ToString();
            btn = (LinkButton)e.Row.Cells[2].Controls[0];
            btn.Text = GridTemplate.DataKeys[e.Row.RowIndex].Values[1].ToString();
            btn = (LinkButton)e.Row.Cells[3].Controls[0];
            btn.Text = GridTemplate.DataKeys[e.Row.RowIndex].Values[2].ToString();
            btn = (LinkButton)e.Row.Cells[4].Controls[0];
            btn.Text = GridTemplate.DataKeys[e.Row.RowIndex].Values[3].ToString();
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        try
        {
            objFieldDoctorBAL = new FieldDoctorBAL();
            string SaveLocationDir = fBAL.getUploadPath("CLAIMS"); //added by Karthick on 15-12-2014 - file upload download
            string entitycode = Convert.ToString(Session["entitycode"]);
            string patsatletter = entitycode + "_PatientLetterTemplate";
            string dissummary = entitycode + "_DischargeSummaryTemplate";
            string fieldreport = entitycode + "_FieldReportTemplate";
            string deathdetails = entitycode + "_DeathDetailsTemplate";

            string SaveLocation = "";
            string updatequery = "";

            string filename1 = LBPatSatLetter.Text.Trim();
            string filename2 = LBDisSummary.Text.Trim();
            string filename3 = LBFieldReport.Text.Trim();
            string filename4 = LBDeathDetails.Text.Trim();

            //if ((LBPatSatLetter.Text.Length > 5) || (LBDisSummary.Text.Length > 5) || (LBFieldReport.Text.Length > 5) || (LBDeathDetails.Text.Length > 5))
            //{
            //    updatequery = "UPDATE PAYER_REPORT_TEMPLATE set PAT_SAT_LETTER=?,DIS_SUMMARY=?,FIELD_REPORT=?,DEATH_DETAILS=?,UPDATEBY=?,UPDATETIME=getdate() where PAYERCODE=?";
            //}
            //else
            //{
            //    updatequery = "INSERT INTO PAYER_REPORT_TEMPLATE(PAT_SAT_LETTER,DIS_SUMMARY,FIELD_REPORT,DEATH_DETAILS,UPDATEBY,UPDATETIME,PAYERCODE) values(?,?,?,?,?,getdate(),?)";
            //}

            if (File1.HasFile)
            {
                patsatletter = patsatletter + System.IO.Path.GetExtension(File1.PostedFile.FileName);
                if ((File1.PostedFile.ContentLength > 0) && (File1.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    patsatletter = objUnZipFile.ReplaceSpecialCharacters(patsatletter);
                    SaveLocation = SaveLocationDir + patsatletter;
                    File1.PostedFile.SaveAs(SaveLocation);
                    filename1 = patsatletter;
                }
            }
            if (File2.HasFile)
            {
                dissummary = dissummary + System.IO.Path.GetExtension(File2.PostedFile.FileName);
                if ((File2.PostedFile.ContentLength > 0) && (File2.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    dissummary = objUnZipFile.ReplaceSpecialCharacters(dissummary);
                    SaveLocation = SaveLocationDir + dissummary;
                    File2.PostedFile.SaveAs(SaveLocation);
                    filename2 = dissummary;

                }
            }
            if (File3.HasFile)
            {
                fieldreport = fieldreport + System.IO.Path.GetExtension(File3.PostedFile.FileName);
                if ((File3.PostedFile.ContentLength > 0) && (File3.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    fieldreport = objUnZipFile.ReplaceSpecialCharacters(fieldreport);
                    SaveLocation = SaveLocationDir + fieldreport;
                    File3.PostedFile.SaveAs(SaveLocation);
                    filename3 = fieldreport;
                }
            }
            if (File4.HasFile)
            {
                deathdetails = deathdetails + System.IO.Path.GetExtension(File4.PostedFile.FileName);
                if ((File4.PostedFile.ContentLength > 0) && (File4.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    deathdetails = objUnZipFile.ReplaceSpecialCharacters(deathdetails);
                    SaveLocation = SaveLocationDir + deathdetails;
                    File4.PostedFile.SaveAs(SaveLocation);
                    filename4 = deathdetails;
                }
            }

            string[] FileName = new string[4];
            //OracleCommand cmd = new OracleCommand(updatequery,conn);
            //cmd.Parameters.AddWithValue("@vPAT_SAT_LETTER",filename1);
            //cmd.Parameters.AddWithValue("@vDIS_SUMMARY", filename2);
            //cmd.Parameters.AddWithValue("@vFIELD_REPORT", filename3);
            //cmd.Parameters.AddWithValue("@vDEATH_DETAILS", filename4);      

            //cmd.Parameters.AddWithValue("@vUPDATEBY", Convert.ToString(Session["userid"]));
            //cmd.Parameters.AddWithValue("@vPAYERCODE",entitycode);

            //conn.Open();
            //cmd.ExecuteNonQuery();
            //conn.Close();
            FileName[0] = filename1;
            FileName[1] = filename2;
            FileName[2] = filename3;
            FileName[3] = filename4;

            string userid = Convert.ToString(Session["userid"]);
            objFieldDoctorBAL.InsertReportTemplate(LBPatSatLetter.Text, LBDisSummary.Text, LBFieldReport.Text, LBDeathDetails.Text, userid, FileName, entitycode);
            FillTemplateData();
            Lblmsg.Text = "Report Templates has been Updated !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception !!";
        }

    }
    #endregion



    #region PRIVATE METHODS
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server. !!');", true);
        }
    }

    private void FillTemplateData()
    {
        DataTable Gdt = new DataTable();

        try
        {
            objFieldDoctorBAL = new FieldDoctorBAL();
            Gdt = objFieldDoctorBAL.FillReportTemplate();
            string entitytype = Convert.ToString(Session["entitytype"]);
            if (entitytype.Equals("T") || entitytype.Equals("I"))
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                if (Gdt.Rows.Count > 0)
                {
                    foreach (DataRow grow in Gdt.Rows)
                    {
                        if (grow["PAYERCODE"].ToString().Equals(entitycode))
                        {
                            LBPatSatLetter.Text = grow["PAT_SAT_LETTER"].ToString();
                            LBDisSummary.Text = grow["DIS_SUMMARY"].ToString();
                            LBFieldReport.Text = grow["FIELD_REPORT"].ToString();
                            LBDeathDetails.Text = grow["DEATH_DETAILS"].ToString();
                            break;
                        }
                    }
                }

            }
            else
            {
                GridTemplate.DataSource = Gdt;
                GridTemplate.DataBind();
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception !!";
        }
    }

    #endregion
}
