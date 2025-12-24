using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.IO;

public partial class Dashboard_Dashboard_Govt_Pvt_rpt : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ReportBAL objReportBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictDAL = null;
    string AutoRefreshDuration = Convert.ToString(ConfigurationManager.AppSettings["AutoRefreshDuration"]);
    HelperBAL objHelperBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    private int Total_Col3 = 0;
    private double Total_Col4 = 0;
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                ListItem[] allPrefixes = new ReportBAL().getRefNoPrefix();

                // Filter only K and onwards
                List<ListItem> filtered = allPrefixes
                    .Where(x => x.Value == "0" || x.Value == "K" || x.Value == "12" || x.Value == "13" || x.Value == "14")
                    .ToList();

                // Bind filtered values
                ddlRefNoPrefix.Items.Clear();
                ddlRefNoPrefix.Items.AddRange(filtered.ToArray());

                BindPayerDropdown();

                getGovtPvtreport();
                
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an HttpException. Please inform the IT team." + ex.ToString(), true);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an exception. Please inform the IT team." + ex.ToString(), true);
        }
    }

    protected bool Validation()
    {
        LblMessage.Text = "";

        return true;
    }



    private void getGovtPvtreport()
    {
        string fromDate = string.Empty;

        if (Validation())
        {
            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
            dt = objReportBAL.getTPAGovtPvtShare("","","",null,null);



            if (dt.Rows.Count > 0)
            {
                lblTPA1.Text = dt.Rows[0]["TPA"].ToString().ToUpper();
                lblMDI_Govt_Nos.Text = dt.Rows[0]["GovtNos"].ToString();
                lblMDI_Govt_Amt.Text = dt.Rows[0]["GovtAppAmount"].ToString();
                lblMDI_Govt_Percent.Text= dt.Rows[0]["GovtPercent"].ToString();
                lblMDI_Pvt_Nos.Text = dt.Rows[0]["PvtNos"].ToString();
                lblMDI_Pvt_Amt.Text = dt.Rows[0]["PvtAppAmount"].ToString();
                lblMDI_Pvt_Percent.Text = dt.Rows[0]["PvtPercent"].ToString();
                lblMDI_Total_Nos.Text = dt.Rows[0]["TotalNos"].ToString();
                lblMDI_Total_Amt.Text = dt.Rows[0]["TotalAppAmount"].ToString();


                lblTPA2.Text = dt.Rows[1]["TPA"].ToString().ToUpper();
                lblMEDI_Govt_Nos.Text = dt.Rows[1]["GovtNos"].ToString();
                lblMEDI_Govt_Amt.Text = dt.Rows[1]["GovtAppAmount"].ToString();
                lblMEDI_Govt_Percent.Text = dt.Rows[1]["GovtPercent"].ToString();
                lblMEDI_Pvt_Nos.Text = dt.Rows[1]["PvtNos"].ToString();
                lblMEDI_Pvt_Amt.Text = dt.Rows[1]["PvtAppAmount"].ToString();
                lblMEDI_Pvt_Percent.Text = dt.Rows[1]["PvtPercent"].ToString();
                lblMEDI_Total_Nos.Text = dt.Rows[1]["TotalNos"].ToString();
                lblMEDI_Total_Amt.Text = dt.Rows[1]["TotalAppAmount"].ToString();



                lblTpa3.Text = dt.Rows[2]["TPA"].ToString().ToUpper();
                lblVIDAL_Govt_Nos.Text = dt.Rows[2]["GovtNos"].ToString();
                lblVIDAL_Govt_Amt.Text = dt.Rows[2]["GovtAppAmount"].ToString();
                lblVIDAL_Govt_Percent.Text = dt.Rows[2]["GovtPercent"].ToString();
                lblVIDAL_Pvt_Nos.Text = dt.Rows[2]["PvtNos"].ToString();
                lblVIDAL_Pvt_Amt.Text = dt.Rows[2]["PvtAppAmount"].ToString();
                lblVIDAL_Pvt_Percent.Text = dt.Rows[2]["PvtPercent"].ToString();
                lblVIDAL_Total_Nos.Text = dt.Rows[2]["TotalNos"].ToString();
                lblVIDAL_Total_Amt.Text = dt.Rows[2]["TotalAppAmount"].ToString();


                lbltpa4.Text = dt.Rows[3]["TPA"].ToString().ToUpper();
                lblTotal_Govt_Nos.Text = dt.Rows[3]["GovtNos"].ToString();
                lblTotal_Govt_Amt.Text = dt.Rows[3]["GovtAppAmount"].ToString();
                lblTotal_Govt_Percent.Text = dt.Rows[3]["GovtPercent"].ToString();
                lblTotal_Pvt_Nos.Text = dt.Rows[3]["PvtNos"].ToString();
                lblTotal_Pvt_Amt.Text = dt.Rows[3]["PvtAppAmount"].ToString();
                lblTotal_Pvt_Percent.Text = dt.Rows[3]["PvtPercent"].ToString();
                lblTotal_Total_Nos.Text = dt.Rows[3]["TotalNos"].ToString();
                lblTotal_Total_Amt.Text = dt.Rows[3]["TotalAppAmount"].ToString();



            }






        }
    }
    private void BindPayerDropdown()
    {
        try
        {
            DataTable dt = new ReportDAL().getTPAList(); 

            if (dt != null && dt.Rows.Count > 0)
            {
                ddlPayer.DataSource = dt;
                ddlPayer.DataTextField = "TPA";  
                ddlPayer.DataValueField = "TPA_ID";
                ddlPayer.DataBind();
            }

            // Add default option
            ddlPayer.Items.Insert(0, new ListItem("-- Select Payer --", "0"));
        }
        catch (Exception ex)
        {
            // Handle exception properly (log or show message)
            throw ex;
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            // Clear all labels first
            lblTPA1.Text = lblMDI_Govt_Nos.Text = lblMDI_Govt_Amt.Text = lblMDI_Govt_Percent.Text =
            lblMDI_Pvt_Nos.Text = lblMDI_Pvt_Amt.Text = lblMDI_Pvt_Percent.Text =
            lblMDI_Total_Nos.Text = lblMDI_Total_Amt.Text =

            lblTPA2.Text = lblMEDI_Govt_Nos.Text = lblMEDI_Govt_Amt.Text = lblMEDI_Govt_Percent.Text =
            lblMEDI_Pvt_Nos.Text = lblMEDI_Pvt_Amt.Text = lblMEDI_Pvt_Percent.Text =
            lblMEDI_Total_Nos.Text = lblMEDI_Total_Amt.Text =

            lblTpa3.Text = lblVIDAL_Govt_Nos.Text = lblVIDAL_Govt_Amt.Text = lblVIDAL_Govt_Percent.Text =
            lblVIDAL_Pvt_Nos.Text = lblVIDAL_Pvt_Amt.Text = lblVIDAL_Pvt_Percent.Text =
            lblVIDAL_Total_Nos.Text = lblVIDAL_Total_Amt.Text =

            lbltpa4.Text = lblTotal_Govt_Nos.Text = lblTotal_Govt_Amt.Text = lblTotal_Govt_Percent.Text =
            lblTotal_Pvt_Nos.Text = lblTotal_Pvt_Amt.Text = lblTotal_Pvt_Percent.Text =
            lblTotal_Total_Nos.Text = lblTotal_Total_Amt.Text = string.Empty;

            // Hide all rows initially
            trMDI.Visible = false;
            trMEDI.Visible = false;
            trVIDAL.Visible = false;
            trTotal.Visible = false;

            objReportBAL = new ReportBAL();

            string refNo = ddlRefNoPrefix.SelectedValue;
            if (refNo == "0") refNo = string.Empty;

            string payer = "";
            if (ddlPayer.SelectedValue != "0")
            {
                payer = ddlPayer.SelectedItem.Text;
            }
             

            DateTime? fromDate = null;
            DateTime? toDate = null;

            if (!string.IsNullOrEmpty(txtFromDate.Text))
                fromDate = DateTime.ParseExact(txtFromDate.Text, "dd-MM-yyyy", null);

            if (!string.IsNullOrEmpty(txtToDate.Text))
                toDate = DateTime.ParseExact(txtToDate.Text, "dd-MM-yyyy", null);

            DataTable dt = objReportBAL.getTPAGovtPvtShare(refNo+"%", "T_18193", payer, fromDate, toDate);

            if (dt.Rows.Count > 0)
            {
                // Show only the selected payer row
                switch (payer.ToUpper())
                {
                    case "MDI":
                        trMDI.Visible = true;
                        lblTPA1.Text = dt.Rows[0]["TPA"].ToString().ToUpper();
                        lblMDI_Govt_Nos.Text = dt.Rows[0]["GovtNos"].ToString();
                        lblMDI_Govt_Amt.Text = dt.Rows[0]["GovtAppAmount"].ToString();
                        lblMDI_Govt_Percent.Text = dt.Rows[0]["GovtPercent"].ToString();
                        lblMDI_Pvt_Nos.Text = dt.Rows[0]["PvtNos"].ToString();
                        lblMDI_Pvt_Amt.Text = dt.Rows[0]["PvtAppAmount"].ToString();
                        lblMDI_Pvt_Percent.Text = dt.Rows[0]["PvtPercent"].ToString();
                        lblMDI_Total_Nos.Text = dt.Rows[0]["TotalNos"].ToString();
                        lblMDI_Total_Amt.Text = dt.Rows[0]["TotalAppAmount"].ToString();
                        break;

                    case "MEDIASSIT":
                        trMEDI.Visible = true;
                        lblTPA2.Text = dt.Rows[0]["TPA"].ToString().ToUpper();
                        lblMEDI_Govt_Nos.Text = dt.Rows[0]["GovtNos"].ToString();
                        lblMEDI_Govt_Amt.Text = dt.Rows[0]["GovtAppAmount"].ToString();
                        lblMEDI_Govt_Percent.Text = dt.Rows[0]["GovtPercent"].ToString();
                        lblMEDI_Pvt_Nos.Text = dt.Rows[0]["PvtNos"].ToString();
                        lblMEDI_Pvt_Amt.Text = dt.Rows[0]["PvtAppAmount"].ToString();
                        lblMEDI_Pvt_Percent.Text = dt.Rows[0]["PvtPercent"].ToString();
                        lblMEDI_Total_Nos.Text = dt.Rows[0]["TotalNos"].ToString();
                        lblMEDI_Total_Amt.Text = dt.Rows[0]["TotalAppAmount"].ToString();
                        break;

                    case "VIDAL":
                        trVIDAL.Visible = true;
                        lblTpa3.Text = dt.Rows[0]["TPA"].ToString().ToUpper();
                        lblVIDAL_Govt_Nos.Text = dt.Rows[0]["GovtNos"].ToString();
                        lblVIDAL_Govt_Amt.Text = dt.Rows[0]["GovtAppAmount"].ToString();
                        lblVIDAL_Govt_Percent.Text = dt.Rows[0]["GovtPercent"].ToString();
                        lblVIDAL_Pvt_Nos.Text = dt.Rows[0]["PvtNos"].ToString();
                        lblVIDAL_Pvt_Amt.Text = dt.Rows[0]["PvtAppAmount"].ToString();
                        lblVIDAL_Pvt_Percent.Text = dt.Rows[0]["PvtPercent"].ToString();
                        lblVIDAL_Total_Nos.Text = dt.Rows[0]["TotalNos"].ToString();
                        lblVIDAL_Total_Amt.Text = dt.Rows[0]["TotalAppAmount"].ToString();
                        break;

                    case "":
                        lblTPA1.Text = dt.Rows[0]["TPA"].ToString().ToUpper();
                        lblMDI_Govt_Nos.Text = dt.Rows[0]["GovtNos"].ToString();
                        lblMDI_Govt_Amt.Text = dt.Rows[0]["GovtAppAmount"].ToString();
                        lblMDI_Govt_Percent.Text = dt.Rows[0]["GovtPercent"].ToString();
                        lblMDI_Pvt_Nos.Text = dt.Rows[0]["PvtNos"].ToString();
                        lblMDI_Pvt_Amt.Text = dt.Rows[0]["PvtAppAmount"].ToString();
                        lblMDI_Pvt_Percent.Text = dt.Rows[0]["PvtPercent"].ToString();
                        lblMDI_Total_Nos.Text = dt.Rows[0]["TotalNos"].ToString();
                        lblMDI_Total_Amt.Text = dt.Rows[0]["TotalAppAmount"].ToString();


                        lblTPA2.Text = dt.Rows[1]["TPA"].ToString().ToUpper();
                        lblMEDI_Govt_Nos.Text = dt.Rows[1]["GovtNos"].ToString();
                        lblMEDI_Govt_Amt.Text = dt.Rows[1]["GovtAppAmount"].ToString();
                        lblMEDI_Govt_Percent.Text = dt.Rows[1]["GovtPercent"].ToString();
                        lblMEDI_Pvt_Nos.Text = dt.Rows[1]["PvtNos"].ToString();
                        lblMEDI_Pvt_Amt.Text = dt.Rows[1]["PvtAppAmount"].ToString();
                        lblMEDI_Pvt_Percent.Text = dt.Rows[1]["PvtPercent"].ToString();
                        lblMEDI_Total_Nos.Text = dt.Rows[1]["TotalNos"].ToString();
                        lblMEDI_Total_Amt.Text = dt.Rows[1]["TotalAppAmount"].ToString();



                        lblTpa3.Text = dt.Rows[2]["TPA"].ToString().ToUpper();
                        lblVIDAL_Govt_Nos.Text = dt.Rows[2]["GovtNos"].ToString();
                        lblVIDAL_Govt_Amt.Text = dt.Rows[2]["GovtAppAmount"].ToString();
                        lblVIDAL_Govt_Percent.Text = dt.Rows[2]["GovtPercent"].ToString();
                        lblVIDAL_Pvt_Nos.Text = dt.Rows[2]["PvtNos"].ToString();
                        lblVIDAL_Pvt_Amt.Text = dt.Rows[2]["PvtAppAmount"].ToString();
                        lblVIDAL_Pvt_Percent.Text = dt.Rows[2]["PvtPercent"].ToString();
                        lblVIDAL_Total_Nos.Text = dt.Rows[2]["TotalNos"].ToString();
                        lblVIDAL_Total_Amt.Text = dt.Rows[2]["TotalAppAmount"].ToString();


                        lbltpa4.Text = dt.Rows[3]["TPA"].ToString().ToUpper();
                        lblTotal_Govt_Nos.Text = dt.Rows[3]["GovtNos"].ToString();
                        lblTotal_Govt_Amt.Text = dt.Rows[3]["GovtAppAmount"].ToString();
                        lblTotal_Govt_Percent.Text = dt.Rows[3]["GovtPercent"].ToString();
                        lblTotal_Pvt_Nos.Text = dt.Rows[3]["PvtNos"].ToString();
                        lblTotal_Pvt_Amt.Text = dt.Rows[3]["PvtAppAmount"].ToString();
                        lblTotal_Pvt_Percent.Text = dt.Rows[3]["PvtPercent"].ToString();
                        lblTotal_Total_Nos.Text = dt.Rows[3]["TotalNos"].ToString();
                        lblTotal_Total_Amt.Text = dt.Rows[3]["TotalAppAmount"].ToString();
                        trMDI.Visible = trMEDI.Visible = trVIDAL.Visible = true;trTotal.Visible = true;
                        break;
                        //default:
                        //    // if "All" or unknown, show all rows
                        //    trMDI.Visible = trMEDI.Visible = trVIDAL.Visible = true;
                        //    break;
                }

                // Always show Grand Total
                //trTotal.Visible = true;
                //lbltpa4.Text = dt.Rows[0]["TPA"].ToString().ToUpper();
                //lblTotal_Govt_Nos.Text = dt.Rows[0]["GovtNos"].ToString();
                //lblTotal_Govt_Amt.Text = dt.Rows[0]["GovtAppAmount"].ToString();
                //lblTotal_Govt_Percent.Text = dt.Rows[0]["GovtPercent"].ToString();
                //lblTotal_Pvt_Nos.Text = dt.Rows[0]["PvtNos"].ToString();
                //lblTotal_Pvt_Amt.Text = dt.Rows[0]["PvtAppAmount"].ToString();
                //lblTotal_Pvt_Percent.Text = dt.Rows[0]["PvtPercent"].ToString();
                //lblTotal_Total_Nos.Text = dt.Rows[0]["TotalNos"].ToString();
                //lblTotal_Total_Amt.Text = dt.Rows[0]["TotalAppAmount"].ToString();
            }
        }
        catch (Exception ex)
        {
            // handle exception
        }
    }

    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        ExportTableToExcel(tbldata, "TPA_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".xls");
    }

    private void ExportTableToExcel(Control table, string fileName)
    {
        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
        Response.ContentType = "application/vnd.ms-excel";
        Response.Charset = "";

        using (StringWriter sw = new StringWriter())
        {
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            table.RenderControl(htw);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        // Required for ASP.NET export
    }



}