using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

public partial class LabSync_CourierConsignment : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    double CacheExp = 5;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                if (!IsPostBack)
                {
                    if ((Request.QueryString["courierid"]) != null || (Request.QueryString["consignmentno"]) != null)
                    {
                        string courierid = Convert.ToString(Request.QueryString["courierid"]);
                        string consignmentno = Convert.ToString(Request.QueryString["consignmentno"]);

                        if (Helper.CheckBlackList(courierid))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid CourierID !!');window.close();", true);
                        }
                        else if (Helper.CheckBlackList(consignmentno))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Consignmentno !!');window.close();", true);
                        }
                        else
                        {
                            FillGridView();
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillGridView()
    {
        CourierSaveUpdateBAL CourierBal = new CourierSaveUpdateBAL();
        courier_stausmanage courierstatus = new courier_stausmanage();
        courierstatus.ENTITYCODE = Convert.ToString(Session["entitycode"]);
        courierstatus.CONSIGNMENTNO = Convert.ToString(Request.QueryString["consignmentno"]);
        courierstatus.COURIERID = Convert.ToString(Request.QueryString["courierid"]);
        string recipient = Convert.ToString(Request.QueryString["recipient"]);
        courierstatus.SERV_STATION = Convert.ToString(Request.QueryString["couriername"]);
        DataTable dt = null;
        try
        {
            dt = CourierBal.ConsigmentFillGridView(courierstatus);
            GridApplicant.DataSource = dt;
            GridApplicant.DataBind();
            LblConsignmentNo_Courier_SentTo.Text = courierstatus.CONSIGNMENTNO + "_" + courierstatus.SERV_STATION + "_" + recipient;
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        catch(Exception ex)
        {
            Lblmsg.Text = ex.ToString() +"There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    #endregion
}
