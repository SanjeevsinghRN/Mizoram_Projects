/*'**************************************************************************************************
'   File Name			: ClaimProcessFees.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: ClaimProcessFees Master Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 *13/08/2011           Digesh Patel           Created
 *08/09/2011           Muzamil Tahir Shora    Issue-56  Float to int formatting
' **************************************************************************************************/
using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;

public partial class Payer_ClaimProcessFees : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ClaimProcessFeesBAL objClaimProcessFeesBAL = null;
    #endregion

    #region PRIVATE METHODS
    public bool finalvalidation()
    {
        float comm;
        if (txtfeesvalue.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Fees Value !!";
            return false;
        }
        else if (!float.TryParse(txtfeesvalue.Text.Trim(), out comm))
        {
            Lblmsg.Text = "Please Enter Fees Value in Numbers !!";
            return false;
        }
        else if (rbfeestype.SelectedItem.Value.Equals("P"))
        {
            if (float.Parse(txtfeesvalue.Text.Trim()) > 100)
            {
                Lblmsg.Text = "Please Enter Correct Fees Value In % !!";
                return false;
            }
        }
        return true;
    }

    public void display()
    {
        objClaimProcessFeesBAL = new ClaimProcessFeesBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        DataRow dr = null;
        string STEnable = "";
        try
        {
            dt = new DataTable();
            dt = objClaimProcessFeesBAL.display(entitycode);
            if (dt.Rows.Count > 0)
            {
                dr = dt.Rows[0];
                double feeValue = 0;
                if (Double.TryParse(Convert.ToString(dr["feevalue"]), out feeValue))
                {
                    txtfeesvalue.Text = Convert.ToString(feeValue);
                }                
                STEnable = Convert.ToString(dr["SERVICETAXENABLE"]);
                if (STEnable.Contains("Y"))
                {
                    CB_ST.Checked = true;
                }
                if (rbfeestype.Items.FindByValue(dr["feetype"].ToString()) != null)
                {
                    rbfeestype.ClearSelection();
                    rbfeestype.Items.FindByValue(dr["feetype"].ToString()).Selected = true;
                }
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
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
                txtfeesvalue.Attributes.Add("OnKeyPress", "javascript:return DecimalValidate(event);");
                if (!IsPostBack)
                {
                    display();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        objClaimProcessFeesBAL = new ClaimProcessFeesBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string feetype = rbfeestype.SelectedItem.Value;
        string STEnable = "N";
        string feevalue =txtfeesvalue.Text.Trim();
        string cachkey1 = "PaymentClaimFeesType_" + entitycode;
        string cachkey2 = "PaymentClaimFeeValue_" + entitycode;
        string cachkey3 = "PaymentSTEnable_" + entitycode;
        if (CB_ST.Checked)
        {
            STEnable = "Y";
        }
        Lblmsg.Text = "";
        try
        {
            if (finalvalidation())
            {
                objClaimProcessFeesBAL.InsertClaimProcessFee(entitycode, feetype, feevalue,STEnable);
                Cache.Insert(cachkey1,feetype, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                Cache.Insert(cachkey2,feevalue, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                Cache.Insert(cachkey3,STEnable, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                Lblmsg.Text = "Claim Process Fees has been Updated !!";
             }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }
    #endregion
}
