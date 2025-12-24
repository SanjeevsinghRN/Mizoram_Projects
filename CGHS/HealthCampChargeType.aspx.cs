using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CGHS_HealthCampChargeType : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ChargeTypeBAL objChargeTypeBAL = null;
    string chargetypeid = "";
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
            try
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HCBillChargeTypeDt";
                gvdoctype.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        FillBillCategory();
                        FillBillCategoryGrid();
                    }
                    else
                    {
                        Response.Redirect(logOutURL);
                    }

                }
            }
            catch (HttpException ex)
            {
                lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
            }
        }
    }

    protected void btnsaveupdate_click(object sender, EventArgs e)
    {
        objChargeTypeBAL = new ChargeTypeBAL();
        try
        {
            if (FinalValidation())
            {
                string BtnType = btnsaveupdate.Text.Trim();
                string entitycode = Convert.ToString(Session["entitycode"]);
                int BillCategoryid = Convert.ToInt32(ddldoccat.SelectedItem.Value);
                string  BillCategory = ddldoccat.SelectedItem.Text;
                string userid = Convert.ToString(Session["userid"]);
                string docType = txtdoctype.Text.ToUpper().Trim();               
                bool isValid = ExistsData(entitycode, Convert.ToString(BillCategoryid), docType);
                 if (isValid)
                 {
                     lblmsg.Text = "Bill Category " +BillCategory+" & Bill Charge/Header Type " +txtdoctype.Text + " Already Exists!!";
                     txtdoctype.Text = "";
                 }
                 else
                 {
                     if (txtdoctype.Text.Length >= 2)
                     {
                         if (BtnType.Equals("Save"))
                         {
                             objChargeTypeBAL.SaveBillCategory(btnsaveupdate.Text, entitycode, BillCategoryid, docType, userid, chargetypeid);
                         }
                         else
                         {
                             chargetypeid = Convert.ToString(gvdoctype.SelectedDataKey.Values[0]);
                             objChargeTypeBAL.SaveBillCategory(btnsaveupdate.Text, entitycode, BillCategoryid, docType, userid, chargetypeid);
                         }
                         string cachkey = entitycode + "_BillCategory";
                         if (Cache[cachkey] != null)
                         {
                             Cache.Remove(cachkey);
                         }
                         lblmsg.Text = "The Bill Category Has Been " + btnsaveupdate.Text + "d !!";
                         btnsaveupdate.Text = "Save";
                     }
                 }
                string cachkey1 = entitycode + "_HCBillChargeType";
                if (Cache[cachkey1] != null)
                {
                    Cache.Remove(cachkey1);
                }
                FillBillCategoryGrid();
                Clear();
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            objChargeTypeBAL = null;
        }
    }

    protected void gvdoctype_SelectedIndexChanged(object sender, EventArgs e)
    {
        chargetypeid = gvdoctype.SelectedDataKey.Values[0].ToString();
        objChargeTypeBAL = new ChargeTypeBAL();
        try
        {
            btnsaveupdate.Text = "Update";
            string[] str = new string[2];
            str = objChargeTypeBAL.GetBillChargeType(chargetypeid);            
            if (ddldoccat.Items.FindByValue(Convert.ToString(str[0].ToString())) != null)
            {
                ddldoccat.ClearSelection();
                ddldoccat.Items.FindByValue(Convert.ToString(str[0].ToString())).Selected = true;
            }
            txtdoctype.Text = str[1].ToString();
        }
        catch (HttpException ex)
        {
            lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            objChargeTypeBAL = null;
        }
    }

    protected void btnclear_click(object sender, EventArgs e)
    {
        Clear();
    }
    #endregion

    #region PRIVATE METHODS

    private void FillBillCategory()
    {
        DataTable dt = null;
        objChargeTypeBAL = new ChargeTypeBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_BillCategory";
            if (Cache[cachkey] == null)
            {
                dt = objChargeTypeBAL.FillBillCategory(entitycode);
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachkey];
            ddldoccat.DataSource = dt;
            ddldoccat.DataBind();
            ddldoccat.Items.Insert(0, "Select Bill Category");
            ddldoccat.SelectedIndex = 0;
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }            
        }
    }

    private bool FinalValidation()
    {
        if (ddldoccat.SelectedIndex < 1)
        {
            lblmsg.Text = "Please Select Bill Document Type!!";
            return false;
        }
        else if (txtdoctype.Text.Trim().Length < 3)
        {
            lblmsg.Text = "Please Enter Document Type !!";
            return false;
        }
        else
        {
            return true;
        }
    
    }

    private void FillBillCategoryGrid()
    {      
        DataTable dt = null;
        objChargeTypeBAL = new ChargeTypeBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_HCBillChargeType";
            if (Cache[cachkey] == null)
            {
                dt = objChargeTypeBAL.FillBillCategoryGrid(entitycode);
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count ==0)
            {
                lblmsg.Text = "No Item To Show !!";
            }
        }       
        finally
        {
            if (dt != null) { dt.Dispose(); }            
        }
    }
    
    private void Clear()
    {
        txtdoctype.Text = "";
        ddldoccat.SelectedIndex = 0;
    }

    private bool CheckBillCategory(string  DocCategory, string DocType)
    {
        bool isValid = false;
        for (int i = 0; i < gvdoctype.Rows.Count; i++)
        {
            if ((gvdoctype.Rows[i].Cells[1].Text == DocCategory) && (gvdoctype.Rows[i].Cells[2].Text == DocType))
            {
                isValid = true;
            }
        }
        return isValid;
    }

    private bool ExistsData(string entitycode, string billcategoryid, string chargetype)
    {
        bool flag = false;
        objChargeTypeBAL = new ChargeTypeBAL();
        try
        {
            flag = objChargeTypeBAL.ExistsData(entitycode, billcategoryid, chargetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }
    #endregion
}
