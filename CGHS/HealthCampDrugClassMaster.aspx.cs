using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class CGHS_HealthCampDrugClassMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HealthCampDrugClassMasterBAL objHealthCampDrugClassMasterBAL = null;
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
                ObjectDataSource1.TypeName = "HCDrugClassMasterData";
                GVClassName.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        FillDrugClassDetails();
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
        string DrugClassId = "";
        try
        {
            string EntryBy = Convert.ToString(Session["userid"]);
            if (FinalValidation())
            {
                string DrugClass = txtClassName.Text.Trim().ToUpper();
                string BtnText = BtnSaveUpdate.Text;
                bool ifExist = CheckIfExist(DrugClass);
                if (ifExist)
                {
                    Lblmsg.Text = "Drug Class " + txtClassName.Text + " Already Exists!!";
                    txtClassName.Text = "";
                    BtnSaveUpdate.Text = "Save";
                }
                else
                {
                    objHealthCampDrugClassMasterBAL = new HealthCampDrugClassMasterBAL();
                    if (BtnText.Equals("Save"))
                    {
                        objHealthCampDrugClassMasterBAL.SaveUpdateItem(BtnText, DrugClassId, DrugClass, EntryBy);
                    }
                    else
                    {
                        DrugClassId = GVClassName.SelectedDataKey.Values[0].ToString();
                        objHealthCampDrugClassMasterBAL.SaveUpdateItem(BtnText, DrugClassId, DrugClass,EntryBy);
                    }
                    string cachekey = "HCDrugClassMaster_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }                    
                    Lblmsg.Text = "The Drug Class Has Been " + BtnSaveUpdate.Text + "d !!";
                    BtnSaveUpdate.Text = "Save";
                }
            }
            FillDrugClassDetails();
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
            txtClassName.Text = "";
            if (objHealthCampDrugClassMasterBAL != null) { objHealthCampDrugClassMasterBAL = null; }
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            txtClassName.Text = "";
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

    protected void GVClassName_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            txtClassName.Text = GVClassName.SelectedRow.Cells[0].Text.Replace("&alt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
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
    private void FillDrugClassDetails()
    {
        objHealthCampDrugClassMasterBAL = new HealthCampDrugClassMasterBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string cachekey = "HCDrugClassMaster_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                dt = objHealthCampDrugClassMasterBAL.FillDrugClassDetails();
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            dt = (DataTable)Cache[cachekey];
            if (dt==null || dt.Rows.Count < 1)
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
        if (txtClassName.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Drug Class !!";
            return false;
        }
        return true;
    }

    private bool CheckIfExist(string DrugClass)
    {
        bool isValid = false;
        objHealthCampDrugClassMasterBAL = new HealthCampDrugClassMasterBAL();
        try
        {
            isValid = objHealthCampDrugClassMasterBAL.CheckIfExists(DrugClass);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isValid;
    }
    #endregion
}
