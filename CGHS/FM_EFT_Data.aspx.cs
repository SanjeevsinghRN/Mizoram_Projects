using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_FM_EFT_Data : System.Web.UI.Page
{
    #region Private Fields
    EPaymentHCBAL objEPaymentHCBAL = null;
    HelperBAL objHelperBAL = new HelperBAL();
    #endregion

    #region Event Methods
     protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PayerEFTFileDataHC";
                GridEftData.DataSourceID = "ObjectDataSource1";

                LblEFTID_ProcessInfo.Text = "";
                if (!IsPostBack)
                {
                    if (Request.QueryString["eftfileid"] != null)
                    {
                        string eftfileid = Convert.ToString(Request.QueryString["eftfileid"]);
                        if (eftfileid.Length > 3 && eftfileid.Length < 50)
                        {
                            if (objHelperBAL.CheckBlackList(eftfileid))
                            {
                                LblEFTID_ProcessInfo.Text = "Invalid EFT File ID !!";

                            }
                            else
                            {
                                Lblmsg.Text = eftfileid;
                                FillPaymentData();
                            }
                        }
                        else
                        {
                            LblEFTID_ProcessInfo.Text = "Invalid EFT File ID !!";
                        }
                    }
                    else
                    {
                        Response.Redirect("../hConnect/LoginPPN.aspx");
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
     #endregion

    #region Private Methods
    private void FillPaymentData()
    {
         DataTable Gdt = null;
         objEPaymentHCBAL = new EPaymentHCBAL();
        try
        {          
            string eftfileid = Convert.ToString(Request.QueryString["eftfileid"]);
            Gdt = new DataTable();
            Gdt = objEPaymentHCBAL.EFTFileDataHistory(eftfileid);
            string Cachekey = "PayerEFTFileDataHC_" + Session.SessionID;
            Cache.Insert(Cachekey, Gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (Gdt.Rows.Count < 1)
            {
                LblEFTID_ProcessInfo.Text = "There is no Item to Show !!";
            }
            else
            {
                DataRow grow = Gdt.Rows[0];
                string msg = "EFT Excel Creation Time: " + grow["CREATIONTIME"].ToString();
                if (grow["CONFIRMTIME"].ToString().Length > 3)
                {
                    msg += "; EFT Confirmation Time: " + grow["CONFIRMTIME"].ToString();
                }
                msg += "; Payment Status: " + grow["STATUS"].ToString();
                msg += "<br> Total No. of Claim: " + grow["TOTALCOUNT"].ToString() + "; Total Claim Amount: " + grow["TOTALAMT"].ToString();
                LblEFTID_ProcessInfo.Text = msg;
            }
        }
        finally
        {
            if (Gdt != null)
            {
                Gdt.Dispose();
            }
            objEPaymentHCBAL = null;
        }

    }
    #endregion
}
