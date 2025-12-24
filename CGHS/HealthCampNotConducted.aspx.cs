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

public partial class CGHS_HealthCampNotConducted : System.Web.UI.Page
{
    HCMISBAL objHCMISBAL = null;
    HelperBAL objHelper = new HelperBAL();
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        try
        {
            objHCMISBAL = new HCMISBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            DataTable dt = objHCMISBAL.GetHcNotSubmittes(txtFromDate.Value, txtToDate.Value, entitycode);
            if (dt.Rows.Count > 0)
            {
                gdvProvider.DataSource = dt;
                gdvProvider.DataBind();
                ViewState["CAMPHOSPITAL"] = dt;
            }
            else
            {
                Lblmsg.Text = "No data to display";
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable soDt = (DataTable)ViewState["CAMPHOSPITAL"];
            if (soDt.Rows.Count > 0)
            {
                DataTable oDt = soDt.Copy();
                oDt.Columns["HOSPNAME"].ColumnName = "Hospital";

                string strBody = objHelper.DataTable2ExcelString(oDt);
                Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
                Response.Write(strBody);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
}
