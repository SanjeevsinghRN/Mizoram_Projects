using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class PPN_TPA_UI_PackageGradeEditAuditrail : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PackagePayerUploadBAL ObjPackagePayerUploadBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            MessageLBL.Text = "";
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                if (!IsPostBack)
                {
                    FillAuditrail();
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Exception. Please inform the IT Team. " + ex.Message; ;
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void FillAuditrail()
    {
        try
        {
            ObjPackagePayerUploadBAL = new PackagePayerUploadBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            DataTable dt = new DataTable();
            string proc_code = string.Empty;
            if (!string.IsNullOrEmpty(Request.QueryString["procode"]))
            {
                proc_code = Convert.ToString(Request.QueryString["procode"]);
                dt = ObjPackagePayerUploadBAL.getPackageEditAuditrail(entitycode, proc_code);
                if (dt.Rows.Count > 0)
                {
                    GVPackageEdit.DataSource = dt;
                    GVPackageEdit.DataBind();
                }
            }

            
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
