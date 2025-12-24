using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
public partial class LabSync_performance_details : System.Web.UI.Page
{
    ReportBAL objReportBAL = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        lbldate.Text = DateTime.Today.AddDays(-1).ToString("dd-MM-yyyy");
        DataTable dt = new DataTable();
        objReportBAL = new ReportBAL();
        //DataTable dt = new DataTable();
        dt = objReportBAL.get_performance_details();
        //dt1 = objOPEPaymanetBAl.GetAllRecord(mergeREFNO.Trim(','));
        if (dt.Rows.Count > 0)
        {
            dgrdsearch.DataSource = dt;
            dgrdsearch.DataBind();

        }
    }
}