using System;
using System.Data;
using System.Web;
using System.Web.UI;

public partial class Payer_MemberClaim : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    // OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    EPaymentBAL ObjEPayBAL = null;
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
                    if ((Request.QueryString["refno"] != null) && (Request.QueryString["type"] != null))
                    {
                        if (Convert.ToString(Request.QueryString["type"]) == "ADVANCE")
                        {
                            LblHeader.Text = "Cashless Claims Advance Payment History";
                        }
                        FillPaymentData();
                    }
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillPaymentData()
    {
        string type = Convert.ToString(Request.QueryString["type"]);
        string refno = Convert.ToString(Request.QueryString["refno"]);
        DataTable Gdt = null;
        ObjEPayBAL = new EPaymentBAL();

        try
        {
            Gdt = new DataTable();
            Gdt=ObjEPayBAL.FillAgvancePaymentHistryData(type, refno);
           if (Gdt.Rows.Count > 0)
            {
                DataRow eftrow = Gdt.Rows[0];
                double totalnetpayble = 0;
                double totalpaid = 0;

                foreach (DataRow grow in Gdt.Rows)
                {
                    if (Convert.ToString(grow["PAYMENTSTATUS"]) == "PAID")
                    {
                        totalpaid += Convert.ToDouble(grow["NETPAYBLE"]);
                    }

                    if (Convert.ToString(grow["PAYMENTSTATUS"]) != "CANCELLED")
                    {
                        totalnetpayble += Convert.ToDouble(grow["NETPAYBLE"]);
                    }
                }

                Lblmsg.Text = "Ref No: " + Convert.ToString(eftrow["CREATIONTIME"]) + "; Patient Name: " + Convert.ToString(eftrow["EFTFILEID"]) +
                    "<br>Claim Approved Amt.: " + Convert.ToString(eftrow["PAYABLEAMT"]) + "Claim Status: " + Convert.ToString(eftrow["PAYMENTSTATUS"]) +
                "<br>Total Net Payable: " + totalnetpayble + "; Total Paid Amt.: " + totalpaid;

                Gdt.Rows.Remove(eftrow);
                GVEftData.DataSource = Gdt;
                GVEftData.DataBind();
            }
            if (Gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
       finally
        {
            if (Gdt != null)
            {
                Gdt.Dispose();
            }
            ObjEPayBAL = null;
        }
    }
    #endregion

}
