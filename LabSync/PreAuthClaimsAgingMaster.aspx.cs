using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class LabSync_PreAuthClaimsAgingMaster : System.Web.UI.Page
{
    #region PRIVATE FIELD
    PreAuthClaimsAgingMasterBAL ObjPreBal = new PreAuthClaimsAgingMasterBAL();
    PAYER_AGINGMASTER ObjPreBo = new PAYER_AGINGMASTER();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";

                if (!IsPostBack)
                {
                    TextBox[] BillAmnt = new TextBox[] { txtgreen, txtpink, txtorange, txtred, txtgreen1, txtpink1, txtorange1, txtred1, Txtgreenpay, TxtOrapay, Txtpinkpay, TxtRedpay };
                    for (int i = 0; i < BillAmnt.Length; i++)
                    {
                        BillAmnt[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    }

                    string UserRole = Session["userrole"].ToString().Trim();
                    if (UserRole.Contains("Manager") || UserRole.Contains("CMO") || UserRole.Contains("Head"))
                    {
                        FillAgingData();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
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

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        if (FinalValidation())
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string msg = "";
            try
            {
                ObjPreBo.Pre_Green = txtgreen.Text.Trim();
                ObjPreBo.Pre_Pink = txtpink.Text.Trim();
                ObjPreBo.Pre_Orange = txtorange.Text.Trim();
                ObjPreBo.Cla_Green = txtgreen1.Text.Trim();
                ObjPreBo.Cla_Pink = txtpink1.Text.Trim();
                ObjPreBo.Cla_Orange = txtorange1.Text.Trim();
                ObjPreBo.Epay_Green = Txtgreenpay.Text.Trim();
                ObjPreBo.Epay_Pink = Txtpinkpay.Text.Trim();
                ObjPreBo.Epay_Orange = TxtOrapay.Text.Trim();
                ObjPreBo.Type = BTNUpdate.Text;
                ObjPreBo.Entitycode = entitycode;


                ObjPreBal.SaveAging(ObjPreBo);
                BTNUpdate.Text = "Update";
                Lblmsg.Text = "PreAuth/Claims  Aging Threshold information has been Updated !!";

                string CacheKey = entitycode + "_AgingMaster";
                dt = ObjPreBal.Fillagingdata(ObjPreBo);
                HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
    }
    #endregion

    #region PRIVATE METHODS
    public void FillAgingData()
    {
        DataTable dt = new DataTable();
        string entitycode = Convert.ToString(Session["entitycode"]);
        ObjPreBo.Entitycode = entitycode;
        string CacheKey = entitycode + "_AgingMaster";
        try
        {
            if (Cache[CacheKey] == null)
            {
                dt = ObjPreBal.Fillagingdata(ObjPreBo);
                HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                dt = (DataTable)Cache[CacheKey];
            }

            if (dt.Rows.Count > 0)
            {
                BTNUpdate.Text = "Update";
                DataRow gvrow = dt.Rows[0];
                txtgreen.Text = gvrow["PRE_GREEN"].ToString();
                txtpink.Text = gvrow["PRE_PINK"].ToString();
                txtorange.Text = gvrow["PRE_ORANGE"].ToString();
                txtred.Text = gvrow["PRE_RED"].ToString();
                txtgreen1.Text = gvrow["CLA_GREEN"].ToString();
                txtpink1.Text = gvrow["CLA_PINK"].ToString();
                txtorange1.Text = gvrow["CLA_ORANGE"].ToString();
                txtred1.Text = gvrow["CLA_RED"].ToString();
                Txtgreenpay.Text = gvrow["EPAY_GREEN"].ToString();
                Txtpinkpay.Text = gvrow["EPAY_PINK"].ToString();
                TxtOrapay.Text = gvrow["EPAY_ORANGE"].ToString();
                TxtRedpay.Text = gvrow["EPAY_RED"].ToString();
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    private bool FinalValidation()
    {
        TextBox[] BillAmnt = new TextBox[] { txtgreen, txtpink, txtorange, txtgreen1, txtpink1, txtorange1, Txtgreenpay, Txtpinkpay, TxtOrapay };
        float result1 = 0;
        double result = 0;
        for (int i = 0; i < BillAmnt.Length; i++)
        {
            if (BillAmnt[i].Text.Trim().Length > 1)
            {
                if (!float.TryParse(BillAmnt[i].Text.Trim(), out result1))
                {
                    Lblmsg.Text = "Please Enter Aging Threshold Master Management value in Number !! ";
                    return false;
                }
            }
        }
        if ((txtgreen.Text.Trim().Length > 0) && (txtpink.Text.Trim().Length > 0))
        {
            if ((float.Parse(txtgreen.Text.Trim())) >= (float.Parse(txtpink.Text.Trim())))
            {
                Lblmsg.Text = "Pink Threshold value should be greater than Green Threshold value !! ";
                return false;
            }
        }
        if ((txtpink.Text.Trim().Length > 0) && (txtorange.Text.Trim().Length > 0))
        {
            if ((float.Parse(txtpink.Text.Trim())) >= (float.Parse(txtorange.Text.Trim())))
            {
                Lblmsg.Text = "Orange Threshold value should be greater than Pink Threshold value !! ";
                return false;
            }
        }
        if ((txtgreen1.Text.Trim().Length > 0) && (txtpink1.Text.Trim().Length > 0))
        {
            if ((float.Parse(txtgreen1.Text.Trim())) >= (float.Parse(txtpink1.Text.Trim())))
            {
                Lblmsg.Text = "Pink Threshold value should be greater than Green Threshold value !! ";
                return false;
            }
        }
        if ((txtpink1.Text.Trim().Length > 0) && (txtorange1.Text.Trim().Length > 0))
        {
            if ((float.Parse(txtpink1.Text.Trim())) >= (float.Parse(txtorange1.Text.Trim())))
            {
                Lblmsg.Text = "Orange Threshold value should be greater than Pink Threshold value !! ";
                return false;
            }
        }
        if ((Txtgreenpay.Text.Trim().Length > 0) && (Txtpinkpay.Text.Trim().Length > 0))
        {
            if ((float.Parse(Txtgreenpay.Text.Trim())) >= (float.Parse(Txtpinkpay.Text.Trim())))
            {
                Lblmsg.Text = "Pink Threshold value should be greater than Green Threshold value !! ";
                return false;
            }
        }
        if ((Txtpinkpay.Text.Trim().Length > 0) && (TxtOrapay.Text.Trim().Length > 0))
        {
            if ((float.Parse(Txtpinkpay.Text.Trim())) >= (float.Parse(TxtOrapay.Text.Trim())))
            {
                Lblmsg.Text = "Orange Threshold value should be greater than Pink Threshold value !! ";
                return false;
            }
        }
        return true;
    }
    #endregion
}
