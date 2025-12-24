using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class CGHS_HealthCampItemNameInventoryMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    ItemNameInventoryMasterBAL ObjItemNameInventoryMasterBAL = new ItemNameInventoryMasterBAL();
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
                ObjectDataSource1.TypeName = "ItemNameInventoryData";
                GVArticleType.DataSourceID = "ObjectDataSource1";
                objHelperBAL = new HelperBAL();
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        TxtItemName.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                        DdlItemType.Items.AddRange(objHelperBAL.GetInventoryItemType());
                        Gvarticle();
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
        finally
        {
            objHelperBAL = null;
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            TxtItemName.Text = "";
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

    protected void BtnSaveUpdate_OnClick(object sender, EventArgs e)
    {        
        string ItemI = "";
        String ItemId = "";
        try
        {
            ObjItemNameInventoryMasterBAL = new ItemNameInventoryMasterBAL();
            if(FinalValidation())
            {
                string EntryBy = Convert.ToString(Session["userid"]);
                string Entitycode = Convert.ToString(Session["entitycode"]);

                string btnText = BtnSaveUpdate.Text.Trim();
                ItemI = TxtItemName.Text.Trim().ToUpper();
                string ItemType = DdlItemType.SelectedItem.Text;
                bool isValid = ExistsData(Entitycode, ItemI, ItemType);
                if(isValid)
                {
                    LblMsg.Text = "Item Type "+ ItemType+ " & Item Name " + TxtItemName.Text + " Already Exists!!";
                    TxtItemName.Text = "";
                    BtnSaveUpdate.Text = "Save";
                }
                else
                {
                   
                    if (btnText.Equals("Save"))
                    {
                        ObjItemNameInventoryMasterBAL.SaveUpdateItem(btnText,ItemId,Entitycode,ItemI,ItemType, EntryBy);
                    }
                    else
                    {
                        ItemId = GVArticleType.SelectedDataKey.Values[0].ToString();
                        ObjItemNameInventoryMasterBAL.SaveUpdateItem(btnText, ItemId, Entitycode, ItemI,ItemType, EntryBy);
                    }
                    string cachekey = "ItemNameInventory_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                    cachekey = "HCPromotionalMaterialName";
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                    LblMsg.Text = "The Item Name Has Been "+  BtnSaveUpdate.Text + "d !!";
                    BtnSaveUpdate.Text = "Save";
                }                
            }           
            Gvarticle();            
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
            TxtItemName.Text="";
            if (ObjItemNameInventoryMasterBAL != null) { ObjItemNameInventoryMasterBAL = null; }
        }
    }    

   
    protected void GVArticleType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        
        ObjItemNameInventoryMasterBAL = new ItemNameInventoryMasterBAL();
        try
        {
            string ItemInventoryId = GVArticleType.SelectedDataKey.Values[0].ToString();
            BtnSaveUpdate.Text = "Update";
            string itemtype = ObjItemNameInventoryMasterBAL.GetItemType(ItemInventoryId);
            DdlItemType.SelectedIndex = DdlItemType.Items.IndexOf(DdlItemType.Items.FindByText(itemtype));
            TxtItemName.Text = GVArticleType.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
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
            ObjItemNameInventoryMasterBAL = null;
        }
    }

    protected void GVArticleType_OnRowDataBound(object sender,GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton db = (LinkButton)e.Row.Cells[6].Controls[0];
                db.OnClientClick = string.Format("return confirm('Are You Sure To Delete This Item?')");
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

    protected void GVArticleType_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachkey = "ItemNameInventory_"+Session.SessionID;
            string entitycode = Convert.ToString(Session["entitycode"]);
            string ddlText = DdlItemType.SelectedItem.Text;
            if (Cache[cachkey] == null)
            {
                ObjItemNameInventoryMasterBAL.FillItemName(entitycode, ddlText);
            }            
            GVArticleType.PageIndex = e.NewPageIndex;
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

    protected void GVArticleType_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        bool isDeleted = false;
        string itemname = "";        
        try
        {
            if (e.CommandName.Equals("Remove"))
            {
                ObjItemNameInventoryMasterBAL = new ItemNameInventoryMasterBAL();
                int index = Convert.ToInt32(e.CommandArgument);
                string entitycode = Convert.ToString(Session["entitycode"]);
                string id = Convert.ToString(GVArticleType.DataKeys[index].Values[0]);
                itemname = GVArticleType.Rows[index].Cells[1].Text.Trim();
                if (e.CommandName.Equals("Remove"))
                {
                    ObjItemNameInventoryMasterBAL.DeleteItem(id, entitycode);
                    isDeleted=true;
                }
                if (isDeleted)
                {
                    if (ObjItemNameInventoryMasterBAL != null) { ObjItemNameInventoryMasterBAL = null; }
                    LblMsg.Text = "The Item Name " + itemname + "  Has Been Deleted !!";
                    string cachekey = "ItemNameInventory_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                    BtnSaveUpdate.Text = "Save";
                    Gvarticle();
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

    protected void DdlItemType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string cachekey = "ItemNameInventory_" + Session.SessionID;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
            Gvarticle();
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
    #endregion

    #region PRIVATE METHODS
    private void Gvarticle()
    {
        DataTable dt = null;

        ObjItemNameInventoryMasterBAL = new ItemNameInventoryMasterBAL();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string ddlText = DdlItemType.SelectedItem.Text;

            string cachkey = "ItemNameInventory_"+Session.SessionID;
            dt = new DataTable();           
            dt = ObjItemNameInventoryMasterBAL.FillItemName(entitycode,ddlText);
            Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));           
            if (dt.Rows.Count ==0)
            {
                LblMsg.Text = "There is no item to show.";
            } 
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    private bool FinalValidation()
    {
        if (TxtItemName.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Item Name !!";
            return false;
        }
        else
        {
            return true;
        }
    }

    private bool Validation()
    {
        try
        {
            if (TxtItemName.Text.Trim().Length < 3)
            {
                LblMsg.Text = "Please Enter Item Name with atleast 3 characters !!";
                return false;
            }
            else
            {
                string itemname = TxtItemName.Text.Trim().ToUpper();
                for (int i = 0; i < GVArticleType.Rows.Count; i++)
                {
                    if (itemname.Equals(GVArticleType.Rows[i].Cells[0].Text.Trim()))
                    {
                        LblMsg.Text = "The Item Name" + itemname + " Already Exists !!";
                        return false;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return true;
    }

    private bool ExistsData(string entitycode, string ItemI, string ItemType)
    {
        bool flag = false;
        ObjItemNameInventoryMasterBAL = new ItemNameInventoryMasterBAL();
        try
        {
            flag = ObjItemNameInventoryMasterBAL.ExistsData(entitycode, ItemI, ItemType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;  
    }

    private bool CheckItemType(string ItemType, string ItemI)
    {
        bool isValid = false;
        try
        {
            for (int i = 0; i < GVArticleType.Rows.Count; i++)
            {
                if ((GVArticleType.Rows[i].Cells[2].Text == ItemType) && (GVArticleType.Rows[i].Cells[1].Text == ItemI))
                {
                    isValid = true;
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isValid;
    }

    public void Clear()
    {
        TxtItemName.Text = "";
    }
    #endregion
}
