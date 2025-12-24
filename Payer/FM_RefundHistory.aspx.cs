using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_FM_RefundHistory : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    EPaymentBAL objEPaymentBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/LoginPPN.aspx");
            }
            else
            {
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    FillRefundHistoryData();
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

    #region PUBLIC METHODS
    private void FillRefundHistoryData()
    {
        DataTable dt = null;
        objEPaymentBAL = new EPaymentBAL();
        try
        {

            string refno = Convert.ToString(Request.QueryString["refno"]);
            dt = new DataTable();
            dt = objEPaymentBAL.FillRefundHistory(refno);
            GVRefundData.DataSource = dt;
            GVRefundData.DataBind();
        }
        finally 
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objEPaymentBAL = null;
        }

    }
    #endregion
}
