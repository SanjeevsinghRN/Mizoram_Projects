using System; 
using System.Data;
using System.Configuration;

public partial class CGHS_ClaimRemarks : System.Web.UI.Page
{
    ClaimsBAL objClaimsBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect(logoutUrlSession);
        }
        else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
        {
            Response.Redirect(logoutUrl);
        }
        else
        {
            if (!IsPostBack)
            {
                DataTable dt1 = new DataTable();
                DataRow odr = null;
                string aprRemarks = string.Empty;
                string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                string historyId = QueryStringModule.DecryptParam("historyid", Request.QueryString["historyid"]); 
                lblrefno.Text = refno;
                lblHistoryid.Text = historyId;
                objClaimsBAL = new ClaimsBAL();
                dt1 = objClaimsBAL.GetAllExtendedClaims(refno, historyId, historyId);
                odr = dt1.NewRow();
                if (dt1.Rows.Count > 0)
                {
                    odr = dt1.Rows[0];
                    lblTime.Text = Convert.ToString(odr["APVR_TIME"]);
                    aprRemarks = Convert.ToString(odr["APVR_REMARKS"]);
                    lblRemarks.Text = aprRemarks;
                }
                if (aprRemarks.Length < 3)
                {
                    lblMsg.Text = "Remarks not found. ";
                }
             
            }
        }
    }
}