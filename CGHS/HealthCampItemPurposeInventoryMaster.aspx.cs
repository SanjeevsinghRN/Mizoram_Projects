using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CGHS_HealthCampItemPurposeInventoryMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PurposeNameBAL ObjPurposeNameBAL = null;
    HelperBAL objHelperBAL = null;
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
                ObjectDataSource1.TypeName = "PurposeNameData";
                GVArticleType.DataSourceID = "ObjectDataSource1";
                objHelperBAL = new HelperBAL();
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        TxtItemPurpose.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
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
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception. !!";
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
            TxtItemPurpose.Text = "";
            BtnSaveUpdate.Text = "Save";
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }

    }

    protected void BtnSaveUpdate_OnClick(object sender, EventArgs e)
    {
        string EntryBy = Convert.ToString(Session["userid"]);
        string Entitycode = Convert.ToString(Session["entitycode"]);
        string ItemI = "";
        String ItemId = "";
        try
        {
            ObjPurposeNameBAL = new PurposeNameBAL();
            if (FinalValidation())
            {
                string btnText = BtnSaveUpdate.Text.Trim();
                ItemI = TxtItemPurpose.Text.Trim().ToUpper();
                string ItemType = DdlItemType.SelectedItem.Text;                
                bool isValid = ExistsData(Entitycode,ItemI,ItemType);
                if(isValid)
                {
                    LblMsg.Text = "Item Type "+ ItemType+ " & Item Purpose " + TxtItemPurpose.Text + " Already Exists!!";
                    TxtItemPurpose.Text = "";
                    BtnSaveUpdate.Text = "Save";
                }
                else
                {                    
                    if (btnText.Equals("Save"))
                    {
                        ObjPurposeNameBAL.SaveUpdateItem(btnText, ItemId, Entitycode, ItemI,ItemType, EntryBy);
                    }
                    else
                    {
                        ItemId = GVArticleType.SelectedDataKey.Values[0].ToString();
                        ObjPurposeNameBAL.SaveUpdateItem(btnText, ItemId, Entitycode, ItemI,ItemType, EntryBy);
                    }
                    string cachekey = "PurposeName_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                    cachekey = "HCPromotionalMaterialPurpoase";
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                    LblMsg.Text = "The Purpose Name Has Been " + BtnSaveUpdate.Text + "d !!";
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
            TxtItemPurpose.Text = "";
            if (ObjPurposeNameBAL != null) { ObjPurposeNameBAL = null; }
        }
    }


    protected void GVArticleType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        
        ObjPurposeNameBAL = new PurposeNameBAL();
        try
        {
            string ItemInventoryId = GVArticleType.SelectedDataKey.Values[0].ToString();
            BtnSaveUpdate.Text = "Update";
            string itemtype = ObjPurposeNameBAL.GetItemType(ItemInventoryId);
            DdlItemType.SelectedIndex = DdlItemType.Items.IndexOf(DdlItemType.Items.FindByText(itemtype));
            TxtItemPurpose.Text = GVArticleType.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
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
        ObjPurposeNameBAL = new PurposeNameBAL();
        try
        {
            string cachkey = "PurposeName_" + Session.SessionID;
            string entitycode = Convert.ToString(Session["entitycode"]);
            string ddlText = DdlItemType.SelectedItem.Text;
            if (Cache[cachkey] == null)
            {
                ObjPurposeNameBAL.FillItemName(entitycode,ddlText);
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
        finally
        {
            if (ObjPurposeNameBAL != null) { ObjPurposeNameBAL = null; }
        }
    }

    protected void GVArticleType_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkBtn = (LinkButton)e.Row.Cells[6].Controls[0];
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

    protected void GVArticleType_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {        
        bool isDeleted = false;
        string purpose = "";
        try
        {
            ObjPurposeNameBAL = new PurposeNameBAL();
            if (e.CommandName.Equals("Remove"))
            {
                
                int index = Convert.ToInt32(e.CommandArgument);
                string entitycode = Convert.ToString(Session["entitycode"]);
                string id = Convert.ToString(GVArticleType.DataKeys[index].Values[0]);
                purpose = GVArticleType.Rows[index].Cells[1].Text.Trim();
                ObjPurposeNameBAL.DeleteItem(id, entitycode);
                isDeleted = true;

            }
            if (isDeleted)
            {
                if (ObjPurposeNameBAL != null) { ObjPurposeNameBAL = null; }
                LblMsg.Text = "The Purpose " + purpose + "  Has Been Deleted !!";
                string cachekey = "PurposeName_" + Session.SessionID;
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
                BtnSaveUpdate.Text = "Save";
                Gvarticle();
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
            string cachekey = "PurposeName_" + Session.SessionID;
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
        string entitycode = Convert.ToString(Session["entitycode"]);
        string ddlText = DdlItemType.SelectedItem.Text;
        ObjPurposeNameBAL = new PurposeNameBAL();
        try
        {
            string cachkey = "PurposeName_" + Session.SessionID;
            dt = new DataTable();
            dt = ObjPurposeNameBAL.FillItemName(entitycode,ddlText);
            Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));           
            if (dt.Rows.Count < 1)
            {
                LblMsg.Text = "There is no item to show.";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }           
        }
    }

    private bool Validation()
    {
        try
        {
            if (TxtItemPurpose.Text.Trim().Length < 3)
            {
                LblMsg.Text = "Please Enter Purpose Name with atleast 3 characters !!";
                return false;
            }
            else
            {
                string itemname = TxtItemPurpose.Text.Trim().ToUpper();
                for (int i = 0; i < GVArticleType.Rows.Count; i++)
                {
                    if (itemname.Equals(GVArticleType.Rows[i].Cells[0].Text.Trim()))
                    {
                        LblMsg.Text = "The Purpose Name" + itemname + " Already Exists !!";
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

    public bool FinalValidation()
    {
        if (TxtItemPurpose.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Item Purpose !!";
            return false;
        }
        else
        {
            return true;
        }
    }

    private bool ExistsData(string entitycode,string ItemI, string ItemType)
    {
        bool flag = false;
        ObjPurposeNameBAL = new PurposeNameBAL();
        try
        {
            flag = ObjPurposeNameBAL.ExistsData(entitycode, ItemI, ItemType);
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
        TxtItemPurpose.Text = "";       
    }
    #endregion
}
