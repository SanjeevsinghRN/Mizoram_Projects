using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Payer_PayerReferalTypeMaster : System.Web.UI.Page
{
    #region PRIVATE FIELD
    PayerReferalTypeMasterBAL objPayerReferalTypeMasterBAL = null;
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    #endregion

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
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtReferal.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    //Fillzonedetails();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        DataTable Gdt = null;
        bool isUpdate = false;
        bool isDuplicate = false;
        string payerReferal = "";
        String referaltype = string.Empty;
        try
        {
            if (TxtReferal.Text.Trim().Length > 2)
            {
                payerReferal = TxtReferal.Text.Trim().ToUpper();
                if (payerReferal.Contains("|"))
                {
                    payerReferal = payerReferal.Replace("|", "");
                }
                if (payerReferal.Length > 2)
                {
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string userid = Convert.ToString(Session["userid"]);
                    string Cachekey = "Entity_Referal" + Session.SessionID;
                    if (Cache[Cachekey] == null)
                    {
                        //
                    }
                    Gdt = (DataTable)Cache[Cachekey];
                    foreach (DataRow Grow in Gdt.Rows)
                    {
                        if (Grow[0].ToString().Equals(entitycode))
                        {
                            isUpdate = true;
                            if (Grow[2].ToString().ToUpper().Equals(payerReferal))
                            {
                                isDuplicate = true;
                                break;
                            }
                        }
                    }

                    if (isDuplicate)
                    {
                        Lblmsg.Text = "Payer Referal '" + payerReferal + "' is already Added";
                    }
                    else 
                    {
                        if (payerReferal.Length > 100)
                        {
                            payerReferal = payerReferal.Substring(0, 100);
                        }

                        referaltype=TxtReferal.Text.Trim().ToUpper();
                        //objPayerReferalTypeMasterBAL.InsertReferalType(
                    }
                }
            }
            else
            {
                Lblmsg.Text = "Please Enter Referal Type !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (Gdt != null) { Gdt.Dispose(); }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ResetFields();", true);
        }
    }
}
