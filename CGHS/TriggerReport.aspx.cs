using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Text;
using System.Web.UI.WebControls;
using System.Web;
using System.Web.UI;

public partial class CGHS_TriggerReport : System.Web.UI.Page
{
    HelperBAL objHelperBAL = null;
    TriggerMasterBAL MandatoryTriggerMasterBALobj = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "TriggerReportData";
                gvTriggerLogs.DataSourceID = "ObjectDataSource1";

                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    BindGrid();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !! " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !! " + ex.ToString();
        }
        if (!IsPostBack)
        {
            BindGrid();
        }
    }

    private void BindGrid()
    {
        MandatoryTriggerMasterBALobj = new TriggerMasterBAL();
        DataTable dt = null;
        try
        {
            dt = MandatoryTriggerMasterBALobj.FillGridReport();
            string cachekey = "triggerReport_" + Convert.ToString(Session.SessionID);
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to display !!"; ;
            }
            //else
            //{
            //    gvTriggerLogs.DataSource = dt;
            //    gvTriggerLogs.DataBind();
            //}
           
            ViewState["Exceldt"] = dt;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }


    protected void btnDownloadExcel_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
       
        try
        {
            soDt = (DataTable)ViewState["Exceldt"];
            oDt = soDt.Copy();


            objHelperBAL = new HelperBAL();
            string strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=TriggerLogs.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }
}
