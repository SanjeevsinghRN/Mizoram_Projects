using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CGHS_HealthCampDrugListMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    double CacheExp = 5;
    DrugListMasterBAL objDrugListMasterBAL = null;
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
                LblMsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HCDrugListMasterData";
                GVDrugList.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        FillDrugListDetails();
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
            LblMsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }

    protected void BtnSearch_OnClick(object sender, EventArgs e)
    {
        try
        {
            string searchstr = Textsearch.Text.Trim();
            if (searchstr.Length > 2)
            {
                FillDrugListDetails();
            }
            else
            {
                LblMsg.Text = "Please Enter Atleast 3 Characters to Start Search !!";
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {       
        string DrugListId = "";
        try
        {
            string EntryBy = Convert.ToString(Session["userid"]);
            string EntityCode = Convert.ToString(Session["entitycode"]);
            if (FinalValidation())
            {
                string GenericName = TxtGenericName.Text.Trim().ToUpper();
                string BrandName = TxtBrandName.Text.Trim().ToUpper();
                string ClassName = TxtClassName.Text.Trim().ToUpper();
                string BtnText = BtnSaveUpdate.Text;
                bool ifBrandExist = CheckIfBrandExist(BrandName);
                if (ifBrandExist && BtnText == "Save")
                {
                    LblMsg.Text = "Brand Name " + TxtBrandName.Text + " Already Exists!!";
                    TxtGenericName.Text = "";
                    TxtBrandName.Text = "";
                    TxtClassName.Text = "";
                    hidClassName.Value = "";
                    hidGenericName.Value = "";
                    BtnSaveUpdate.Text = "Save";
                }
                else if (ifBrandExist && BtnText == "Update")
                {
                    if (CheckIfExist(GenericName, BrandName, ClassName))
                    {
                        LblMsg.Text = " Brand Name " + TxtBrandName.Text + " & Generic Name " + TxtGenericName.Text + " & Class " + TxtClassName.Text + " Already Exists!!";
                        TxtGenericName.Text = "";
                        TxtBrandName.Text = "";
                        TxtClassName.Text = "";
                        hidClassName.Value = "";
                        hidGenericName.Value = "";
                        BtnSaveUpdate.Text = "Save";
                    }
                    else
                    {
                        SaveDrugDetails(BtnText, DrugListId, EntityCode, GenericName, BrandName, ClassName, EntryBy);
                    }
                }
                else
                {
                    SaveDrugDetails(BtnText, DrugListId, EntityCode, GenericName, BrandName, ClassName, EntryBy);
                }
            }
            FillDrugListDetails();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
        finally
        {
            TxtGenericName.Text = "";
            TxtBrandName.Text = "";
            TxtClassName.Text = "";
            if (objDrugListMasterBAL != null) { objDrugListMasterBAL = null; }
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            TxtGenericName.Text = "";
            TxtBrandName.Text = "";
            TxtClassName.Text = "";
            BtnSaveUpdate.Text = "Save";           
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }

    protected void GVDrugList_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachekey = "DrugListMaster_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                FillDrugListDetails();
            }
            GVDrugList.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }

    protected void GVDrugList_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        string genericName = "";
        string drugClass="";
        try
        {
            objDrugListMasterBAL = new DrugListMasterBAL();
            BtnSaveUpdate.Text = "Update";
            Tab_BrandMaster.Visible = true;
            TxtBrandName.Text = GVDrugList.SelectedRow.Cells[1].Text.Replace("&alt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
            genericName = GVDrugList.SelectedRow.Cells[2].Text.Replace("&alt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
            TxtGenericName.Text = genericName;
            drugClass = GVDrugList.SelectedRow.Cells[3].Text.Replace("&alt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
            TxtClassName.Text = drugClass;
            hidGenericName.Value = objDrugListMasterBAL.GetGenericNameId(genericName);
            hidClassName.Value = objDrugListMasterBAL.GetDrugClassId(drugClass);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
        finally
        {
            if (objDrugListMasterBAL != null) { objDrugListMasterBAL = null; }
        }
    }

    protected void GVDrugList_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if(e.Row.RowType == DataControlRowType.DataRow)
            {                
                LinkButton lnkBtn = (LinkButton)e.Row.Cells[7].Controls[0];
                lnkBtn.OnClientClick = string.Format("return confirm('Are You Sure To Delete This Item?')");
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
    }

    protected void GVDrugList_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        bool isDeleted = false;
        string genericName = "";
        string brandName = "";
        string className = "";
        try
        {
            objDrugListMasterBAL = new DrugListMasterBAL();
            if (e.CommandName.Equals("Remove"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string entityCode = Convert.ToString(Session["entitycode"]);
                string DrugListId = Convert.ToString(GVDrugList.DataKeys[index].Values[0]);
                genericName = GVDrugList.Rows[index].Cells[1].Text.Trim();
                brandName = GVDrugList.Rows[index].Cells[2].Text.Trim();
                className = GVDrugList.Rows[index].Cells[3].Text.Trim();
                objDrugListMasterBAL.DeleteItem(DrugListId, entityCode);
                isDeleted = true;
            }
            if (isDeleted)
            {
                if (objDrugListMasterBAL != null) { objDrugListMasterBAL = null; }
                LblMsg.Text = "The Generic Name " + genericName + " ,Brand Name " + brandName + " and Class " + className + "  Have Been Deleted !!";
                string cachekey = "DrugListMaster_" + Session.SessionID;
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
                BtnSaveUpdate.Text = "Save";
                TxtGenericName.Text = "";
                TxtBrandName.Text = "";
                TxtClassName.Text = "";
                FillDrugListDetails();
            }
        }
        catch (System.Data.OleDb.OleDbException)
        {
            LblMsg.Text = "";
            LblMsg.Text = "The drug could not be deleted as it is used in transaction !!";
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }              
    }

    protected void btnAddNewDrug_OnClick(object sender, EventArgs e)
    {
        Tab_BrandMaster.Visible = true;
        TxtBrandName.Text = "";
        TxtGenericName.Text = "";
        TxtClassName.Text = "";
        hidGenericName.Value = "";
        hidClassName.Value = "";
        BtnSaveUpdate.Text = "Save";
    }
    #endregion

    #region PRIVATE METHODS
    private void FillDrugListDetails()
    {
        objDrugListMasterBAL = new DrugListMasterBAL();
        DataTable dt = null;
        try
        {
            string searchstr = Textsearch.Text.Trim().ToUpper();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            dt = objDrugListMasterBAL.SearchDetails(entitycode, searchstr);
            string cachekey = "DrugListMaster_" + Session.SessionID;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (dt.Rows.Count < 1)
            {
                LblMsg.Text = "There is no Item to Show !!!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }           
        }
    }

    private bool CheckIfExist(string GenericName, string BrandName,string ClassName)
    {
        bool isValid = false;        
        objDrugListMasterBAL = new DrugListMasterBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            isValid = objDrugListMasterBAL.CheckIfExists(entitycode, GenericName, BrandName, ClassName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isValid;
    }

    public bool FinalValidation()
    {
        if(TxtBrandName.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Brand Name !!";
            return false;
        }
        else if (TxtGenericName.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Generic Name !!";
            return false;
        }
        else if (TxtClassName.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Class !!";
            return false;
        }
        return true;
    }

    private bool CheckIfBrandExist(string BrandName)
    {
        bool isValid = false;
        objDrugListMasterBAL = new DrugListMasterBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            isValid = objDrugListMasterBAL.CheckIfBrandExists(entitycode, BrandName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isValid;
    }

    private void SaveDrugDetails(string BtnText, string DrugListId, string EntityCode, string GenericName, string BrandName, string ClassName, string EntryBy)
    {
        objDrugListMasterBAL = new DrugListMasterBAL();
        if (BtnText.Equals("Save"))
        {
            objDrugListMasterBAL.SaveUpdateItem(BtnText, DrugListId, EntityCode, GenericName, BrandName, ClassName, EntryBy);
        }
        else
        {
            DrugListId = GVDrugList.SelectedDataKey.Values[0].ToString();
            objDrugListMasterBAL.SaveUpdateItem(BtnText, DrugListId, EntityCode, GenericName, BrandName, ClassName, EntryBy);
        }
        string cachekey = "DrugListMaster_" + Session.SessionID;
        if (Cache[cachekey] != null)
        {
            Cache.Remove(cachekey);
        }
        cachekey = "HCCampGenericName";
        if (Cache[cachekey] != null)
        {
            Cache.Remove(cachekey);
        }
        LblMsg.Text = "The Generic Name,Brand Name, Class Name Has Been " + BtnSaveUpdate.Text + "d !!";
        BtnSaveUpdate.Text = "Save";
    }
    #endregion
}
