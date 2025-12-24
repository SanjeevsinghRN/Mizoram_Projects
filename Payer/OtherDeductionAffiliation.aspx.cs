using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class Payer_OtherDeductionAffiliation : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OtherDuductionBAL ObjOtherDuductionBAL = null;
    TaxPayeeAccBAL ObjTaxPayeeAccBAL = null;
    OtherDeductionAffiBAL ObjOtherDeductionAffiBAL = null;
    OtherdeductionAffiBO ObjOtherdeductionAffiBO = null;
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
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                   
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    FillPayee();
                    FillDeductionType();
                    FillZoneGroup();
                    FillOtherDeductionAffi();
                }
            }
            
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }

    }

    protected void DDLPayeeBankAccount_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DDLPayeeBankAccount.SelectedIndex > 0 && DDLDeductionType.SelectedIndex > 0)
            {
                FillAffiliatedZone();
            }

            if (DDLDeductionType.SelectedIndex.Equals(0))
            {
                ckblZoneGroup.DataSource = "";
                ckblZoneGroup.DataBind();
                FillZoneGroup();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }

    }

    protected void DDLDeductionType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DDLPayeeBankAccount.SelectedIndex > 0 && DDLDeductionType.SelectedIndex >0)
            {
                FillAffiliatedZone();
            }


            if (DDLDeductionType.SelectedIndex < 1)
            {
                FillZoneGroup();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }

    }

    protected void Updatebtn_Click(object sender, EventArgs e)
    {
        try
        {
            Save();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }

    }
    #endregion


    #region PRIVATE METHODS
    private void FillPayee()
    {
        DataTable dt = null;
        try
        {
            ObjTaxPayeeAccBAL = new TaxPayeeAccBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            dt = ObjTaxPayeeAccBAL.getTaxPayee(entitycode);
            
            if(dt.Rows.Count >0)
            {
                DDLPayeeBankAccount.DataSource = dt;
                DDLPayeeBankAccount.DataTextField = Convert.ToString(dt.Columns[0]);
                DDLPayeeBankAccount.DataValueField = Convert.ToString(dt.Columns[1]);
                DDLPayeeBankAccount.DataBind();
            }
            DDLPayeeBankAccount.Items.Insert(0, new ListItem("Select payee bank account", "0"));
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillDeductionType()
    {
        DataTable dt = null;
        try
        {
            ObjOtherDuductionBAL = new OtherDuductionBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            dt = ObjOtherDuductionBAL.getDeductionType(entitycode);

            if (dt.Rows.Count > 0)
            {
                DDLDeductionType.DataSource = dt;
                DDLDeductionType.DataTextField = Convert.ToString(dt.Columns[0]);
                DDLDeductionType.DataValueField = Convert.ToString(dt.Columns[1]);
                DDLDeductionType.DataBind();

            }
            DDLDeductionType.Items.Insert(0, new ListItem("Select deduction type", "0"));
            DDLDeductionType.Items.Insert(1, new ListItem("TDS", "TDS"));

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillZoneGroup()
    {
        DataTable dt = null;
        try
        {
            ObjOtherDeductionAffiBAL = new OtherDeductionAffiBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            dt = ObjOtherDeductionAffiBAL.getZoneGroup(entitycode);

            if (dt.Rows.Count > 0)
            {
                string Cachekey = "OtherDeductionZone_" + entitycode;
                HttpRuntime.Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

                ckblZoneGroup.DataSource = dt;
                ckblZoneGroup.DataTextField = Convert.ToString(dt.Columns[0]);
                ckblZoneGroup.DataValueField = Convert.ToString(dt.Columns[1]);
                ckblZoneGroup.DataBind();

            }
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void Save()
    {
        try
        {
            if (FinalValidation())
            {
                ObjOtherDeductionAffiBAL = new OtherDeductionAffiBAL();
                ObjOtherdeductionAffiBO = new OtherdeductionAffiBO();
                string entitycode = Convert.ToString(Session["entitycode"]);

                ObjOtherdeductionAffiBO.Entitycode = entitycode;
                string[] payeeinfos = DDLPayeeBankAccount.SelectedItem.Value.Trim().Split('|');

                if (payeeinfos != null)
                {
                    ObjOtherdeductionAffiBO.BankCode = payeeinfos[0];
                    ObjOtherdeductionAffiBO.AccoNo = payeeinfos[1];
                }
                ObjOtherdeductionAffiBO.Deductiontype = Convert.ToString(DDLDeductionType.SelectedItem.Value.Trim());
                ObjOtherDeductionAffiBAL.DeleteAffiliatedDeduction(ObjOtherdeductionAffiBO);
                
                ObjOtherdeductionAffiBO.UpdatedBy = Convert.ToString(Session["userid"]);
               // ObjOtherdeductionAffiBO.RefNoPrefix = Convert.ToString(txtIdPrefix.Text.Trim());
                foreach (ListItem lstItm in ckblZoneGroup.Items)
                {
                    if (lstItm.Selected)
                    {
                        ObjOtherdeductionAffiBO.Zonegroup = Convert.ToString(lstItm.Value);
                        ObjOtherDeductionAffiBAL.SaveOtherDeductionAffi(ObjOtherdeductionAffiBO);
                    }
                }

                Lblmsg.Text = "Other deduction Affiliation has done.";
                
                DDLDeductionType.DataSource = "";
                DDLDeductionType.DataBind();
                DDLPayeeBankAccount.DataSource = "";
                DDLPayeeBankAccount.DataBind();
                ckblZoneGroup.DataSource = "";
                ckblZoneGroup.DataBind();
                FillOtherDeductionAffi();
                FillDeductionType();
                FillPayee();
                FillZoneGroup();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillOtherDeductionAffi()
    {
        try
        {
            DataTable dt = new DataTable();

            string entitycode = Convert.ToString(Session["entitycode"]);
            ObjOtherDeductionAffiBAL = new OtherDeductionAffiBAL();

           dt = ObjOtherDeductionAffiBAL.FillOtherDeductionAffi(entitycode);
           if (dt.Rows.Count > 0)
           {
               GridAff.DataSource = dt;
               GridAff.DataBind();
           }
        }

        catch (Exception ex)
        {
            throw ex;
        }
    }
    
    private bool FinalValidation()
    {
        if (DDLPayeeBankAccount.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select payee bank account.";
            return false;
        }
        else if (DDLDeductionType.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select deduction type.";
            return false;
        }
        //else if (txtIdPrefix.Text.Length < 1)
        //{
        //    Lblmsg.Text = "Please enter deduction Id prefix.";
        //    return false;
        //}
            
        //else if (ckblZoneGroup.Items.Count > 0)
        //{
        //    bool ischecked = false;
        //    for (int count = 0; count < ckblZoneGroup.Items.Count; count++)
        //    {
        //        if (ckblZoneGroup.Items[count].Selected || ckblZoneGroup.Items[count].Enabled.Equals(false))
        //        {
        //            ischecked = true;
                    
        //        }
        //        //else
        //        //{
        //        //    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "Please select atleast one zone.", true);
        //        //    Lblmsg.Text = "Please select atleast one zone group.";
        //        //    ischecked= false;
        //        //}
        //    }
        //    Lblmsg.Text = "Please select atleast one zone group.";
        //    return ischecked;
        //}
        else
        {
            return true;
        }
    }

    private void FillAffiliatedZone()
    {
        try
        {
            DataTable dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            ObjOtherDeductionAffiBAL = new OtherDeductionAffiBAL();
            string[] payeeinfos = DDLPayeeBankAccount.SelectedItem.Value.Trim().Split('|');
            string deductionType = Convert.ToString(DDLDeductionType.SelectedItem.Value.Trim());
            string Bankcode = string.Empty;
            string accno = string.Empty;
            if (payeeinfos != null)
            {
                Bankcode = Convert.ToString(payeeinfos[0]);
                accno = Convert.ToString(payeeinfos[1]);
            }

            //dt = ObjOtherDeductionAffiBAL.getAffiliatedDeduction(entitycode, Bankcode, accno, deductionType);
            dt = ObjOtherDeductionAffiBAL.getAffiliatedDeduction(entitycode, deductionType);

            if (dt.Rows.Count > 0)
            {
                string Cachekey = "OtherDeductionZone_" + entitycode;
                if (Cache[Cachekey] == null)
                {
                    FillZoneGroup();
                }
                DataTable dt1 = new DataTable();
                dt1 = (DataTable)Cache[Cachekey];

                DataTable affDt = new DataTable();
                

                //affDt = ObjOtherDeductionAffiBAL.getAllAffiliatedDeduction(entitycode);
                //if (affDt.Rows.Count > 0)
                //{
                //    foreach (DataRow dr in affDt.Rows)
                //    {
                //        foreach (ListItem lstItm in ckblZoneGroup.Items)
                //        {
                //            if (lstItm.Value.Equals(Convert.ToString(dr["ZONEGROUP"])))
                //            {
                //                lstItm.Selected = false;
                //                lstItm.Enabled = false;
                //            }
                //        }
                //    }
                //}
                
                foreach (DataRow dr in dt.Rows)
                {
                    
                    foreach (ListItem lstItm in ckblZoneGroup.Items)
                    {
                        if (Bankcode.Equals(Convert.ToString(dr["BANKCODE"])) && accno.Equals(Convert.ToString(dr["PayeeAccountNo"])))
                        {
                            if (lstItm.Value.Equals(Convert.ToString(dr["ZONEGROUP"])))
                            {

                                lstItm.Selected = true;
                                lstItm.Enabled = true;
                            }

                        }
                        else
                        {
                            if (lstItm.Value.Equals(Convert.ToString(dr["ZONEGROUP"])))
                            {

                                lstItm.Selected = false;
                                lstItm.Enabled = false;
                            }
                        }
                    }

                }

            }
            else
            {
                //DataTable affDt = new DataTable();
                //affDt = ObjOtherDeductionAffiBAL.getAffiliatedDeduction(entitycode, Bankcode, accno, deductionType);
                //if (affDt.Rows.Count > 0)
                //{
                //    foreach (DataRow dr in affDt.Rows)
                //    {
                //        foreach (ListItem lstItm in ckblZoneGroup.Items)
                //        {
                //            if (lstItm.Value.Equals(Convert.ToString(dr["ZONEGROUP"])))
                //            {
                //                lstItm.Selected = false;
                //                lstItm.Enabled = false;
                //            }
                //        }
                //    }
                //}

                foreach (ListItem lstItm in ckblZoneGroup.Items)
                {

                    lstItm.Selected = false;
                    lstItm.Enabled = true;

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
