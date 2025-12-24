using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CGHS_HealthCampIndentBillLimit : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    IndentBillLimitBAL objIndentBillLimitBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
        if (Session["userid"] == null)
        {
            Response.Redirect(logOutURL);
        }
        else
        {
            if (!IsPostBack)
            {
                try
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        txtgreen.Attributes.Add("OnkeyPress", "javascript:return KeyValidate(event)");
                        txtpink.Attributes.Add("OnkeyPress", "javascript:return KeyValidate(event)");
                        txtorange.Attributes.Add("OnkeyPress", "javascript:return KeyValidate(event)");
                        txtred.Attributes.Add("OnkeyPress", "javascript:return KeyValidate(event)");

                        FillIndentBillLimit();

                    }
                    else
                    {
                        Response.Redirect(logOutURL);
                    }
                }
                catch (HttpException ex)
                {
                    Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
                }
            }
        }

    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        DataTable dt =null;
        objIndentBillLimitBAL = new IndentBillLimitBAL();
        try
        {
            if (FinalValidation())
            {
                dt = new DataTable();
                string entitycode = Convert.ToString(Session["entitycode"]);
                double indentminvalue;
                if (Double.TryParse(txtgreen.Text.Trim(), out indentminvalue))
                {                    
                }
                double indentmaxvalue;
                if (Double.TryParse(txtpink.Text.Trim(), out indentmaxvalue))
                {
                }
                double claimbillminvalue;
                if (Double.TryParse(txtorange.Text.Trim(), out claimbillminvalue))
                {
                }
                double claimbillmaxvalue;
                if (Double.TryParse(txtred.Text.Trim(), out claimbillmaxvalue))
                {
                }
                dt = objIndentBillLimitBAL.FillIndentBillLimit(entitycode);                                
                string userid = Convert.ToString(Session["userid"]);
                if (dt.Rows.Count < 1)
                {
                    objIndentBillLimitBAL.InsertIndentBillLimit(entitycode, indentminvalue, indentmaxvalue, claimbillminvalue, claimbillmaxvalue, userid);
                    Lblmsg.Text = "Camp Indent and Bill values saved !!";                                    
                }
                else
                {
                    objIndentBillLimitBAL.UpdateIndentBillLimit(entitycode, indentminvalue, indentmaxvalue, claimbillminvalue, claimbillmaxvalue, userid);
                    Lblmsg.Text ="Camp Indent and Bill values updated !!";                                      
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            objIndentBillLimitBAL = null;           
        }
    }
    #endregion


    #region PRIVATE FIELDS

    private void FillIndentBillLimit()
    {
        DataTable dt = null;
        objIndentBillLimitBAL = new IndentBillLimitBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);            
            dt = objIndentBillLimitBAL.FillIndentBillLimit(entitycode);
            if (dt.Rows.Count >0)
            {
                clearvalues();
                txtgreen.Text = (Convert.ToString(dt.Rows[0][0]));
                txtpink.Text = (Convert.ToString(dt.Rows[0][1]));
                txtorange.Text = (Convert.ToString(dt.Rows[0][2]));
                txtred.Text = (Convert.ToString(dt.Rows[0][3]));                
            }
            else
            {
                Lblmsg.Text = "No Items To Show !!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objIndentBillLimitBAL = null;
        }
    }

    private void clearvalues()
    {
        txtgreen.Text = "";
        txtpink.Text = "";
        txtorange.Text = "";
        txtred.Text = "";
    }

    private bool FinalValidation()
    {
        try
        {
            if (txtgreen.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Indent Min Value !!";
                return false;
            }
            if (txtpink.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Indent Max Value !!";
                return false;
            }
            if (txtorange.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Claim Bill Min Value !!";
                return false;
            }
            if (txtred.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Claim Bill Max Value !!";
                return false;
            }
            double indentminval;
            if (!Double.TryParse(txtgreen.Text.Trim(), out indentminval))
            {
                Lblmsg.Text = "Please Enter Indent Min Value !!";
                return false;
            }
            double indentmaxval;
            if (!Double.TryParse(txtpink.Text.Trim(), out indentmaxval))
            {
                Lblmsg.Text = "Please Enter Indent Max Value !!";
                return false;
            }
            double claimbillminval;
            if (!Double.TryParse(txtorange.Text.Trim(), out claimbillminval))
            {
                Lblmsg.Text = "Please Enter Claim Bill Min Value !!";
                return false;
            }
            double claimbillmaxval;
            if (!Double.TryParse(txtred.Text.Trim(), out claimbillmaxval))
            {
                Lblmsg.Text = "Please Enter Claim Bill Max Value !!";
                return false;
            }
        }
        catch (Exception EX)
        {
            throw EX;
        }
        return true;
    }

    #endregion
}
