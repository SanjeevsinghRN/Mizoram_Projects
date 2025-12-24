using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class CGHS_HealthCampDrugGenericNameMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HealthCampDrugGenericNameMasterBAL objHealthCampDrugGenericNameMasterBAL = null;
    int CacheExp = 5;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
            if (Session["userid"] == null)
            {
                Response.Redirect(logOutURL);
            }
            else
            {
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HCDrugGenericNameMasterData";
                GVGenericName.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        FillGenericNameDetails();
                    }
                    else
                    {
                        Response.Redirect(logOutURL);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        string DrugGenericNameId = "";
        try
        {
            string EntryBy = Convert.ToString(Session["userid"]);
            if (FinalValidation())
            {
                string GenericName = txtGenericName.Text.Trim().ToUpper();
                string BtnText = BtnSaveUpdate.Text;
                bool ifExist = CheckIfExist(GenericName);
                if (ifExist)
                {
                    Lblmsg.Text = "Generic Name " + txtGenericName.Text + " Already Exists!!";
                    txtGenericName.Text = "";
                    BtnSaveUpdate.Text = "Save";
                }
                else
                {
                    objHealthCampDrugGenericNameMasterBAL = new HealthCampDrugGenericNameMasterBAL();
                    if (BtnText.Equals("Save"))
                    {
                        objHealthCampDrugGenericNameMasterBAL.SaveUpdateItem(BtnText, DrugGenericNameId, GenericName, EntryBy);
                    }
                    else
                    {
                        DrugGenericNameId =GVGenericName.SelectedDataKey.Values[0].ToString();
                        objHealthCampDrugGenericNameMasterBAL.SaveUpdateItem(BtnText, DrugGenericNameId, GenericName, EntryBy);
                    }
                    string cachekey = "HCDrugGenericNameMaster_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                    Lblmsg.Text = "The Generic Name Has Been " + BtnSaveUpdate.Text + "d !!";
                    BtnSaveUpdate.Text = "Save";
                }
            }
            FillGenericNameDetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
        finally
        {
            txtGenericName.Text = "";
            if (objHealthCampDrugGenericNameMasterBAL != null) { objHealthCampDrugGenericNameMasterBAL = null; }
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            txtGenericName.Text = "";
            BtnSaveUpdate.Text = "Save";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }

    protected void GVGenericName_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            txtGenericName.Text = GVGenericName.SelectedRow.Cells[0].Text.Replace("&alt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillGenericNameDetails()
    {
        objHealthCampDrugGenericNameMasterBAL = new HealthCampDrugGenericNameMasterBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string cachekey = "HCDrugGenericNameMaster_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                dt = objHealthCampDrugGenericNameMasterBAL.FillGenericNameDetails();
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            dt = (DataTable)Cache[cachekey];
            if (dt == null || dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    public bool FinalValidation()
    {
        if (txtGenericName.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Generic Name !!";
            return false;
        }
        return true;
    }

    private bool CheckIfExist(string GenericName)
    {
        bool isValid = false;
        objHealthCampDrugGenericNameMasterBAL = new HealthCampDrugGenericNameMasterBAL();
        try
        {
            isValid = objHealthCampDrugGenericNameMasterBAL.CheckIfExists(GenericName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isValid;
    }
    #endregion
}
