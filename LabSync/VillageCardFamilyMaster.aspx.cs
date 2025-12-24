/*'*****************************************************************************************************
'   File Name			: VillageCardFamilyMaster.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: VillageCardFamilyMaster form
'   Revision History
'   Date                Changed By              Summary
'-------------------------------------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 20/04/2011           Shilpa.V                Code managebility to 3-tier architecture.
' *****************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class LabSync_VillageCardFamilyMaster : System.Web.UI.Page
{
    #region Private FIELD
    FamilyMasterBAL FamilyBAL = null;
    MasterVillageBAL VillageBAL = null;   
    MasterCardBAL CardBAL = null;
    MasterVillageType villageBO = null;
    MasterFamilyType familyBO = null;
    MasterCardType cardBO = null;
    int cacheExp = 1;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
           // TxtItemType.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
            TxtInventoryType.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
           // TxtCategoryType.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
            TxtItemType.Attributes.Add("OnPaste", "javascript:return false;");
            TxtInventoryType.Attributes.Add("OnPaste", "javascript:return false;");
            TxtCategoryType.Attributes.Add("OnPaste", "javascript:return false;");
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                LblItem.Text = "";
                LblInventory.Text = "";
                LblCategory.Text = "";
                
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "VillageDt";
                GVItem.DataSourceID = "ObjectDataSource1";

                ObjectDataSource2.SelectMethod = "Select";
                ObjectDataSource2.TypeName = "FamilyDt";
                GVInventory.DataSourceID = "ObjectDataSource2";

                ObjectDataSource3.SelectMethod = "Select";
                ObjectDataSource3.TypeName = "CardDt";
                GVCategory.DataSourceID = "ObjectDataSource3";

                if (!IsPostBack)
                {
                    FillVillageType();
                    FillInventoryType();
                    FillCardType();
                }
            }   
        }
        catch (HttpException ex)
        {
            LblItem.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblItem.Text = ex.ToString();
        }
    }

    protected void BtnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            HtmlInputButton btnCancel = (HtmlInputButton)sender;
            string btnId = btnCancel.ID;
            ClearInput(btnId);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "setTimeout('onUpdated()',500)", true);
        }
        catch (HttpException ex)
        {
            LblItem.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            LblItem.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHOD
    private void ClearInput(string btnId)
    {
        switch (btnId)
        {
            case "BtnCancel":
                TxtItemType.ReadOnly = false;
                TxtItemType.Text = "";
                TxtItemDesc.Text = "";
                BtnItemUpdate.Text = "Save";
                break;

            case "BtnInvCancel":
                TxtInventoryType.ReadOnly = false;
                TxtInventoryType.Text = "";
                TxtInventoryDesc.Text = "";
                BtnInvUpdate.Text = "Save";
                break;

            case "BtnCatCancel":
                TxtCategoryType.ReadOnly = false;
                TxtCategoryType.Text = "";
                TxtCategoryDesc.Text = "";
                BtnCatUpdate.Text = "Save";
                break;
        }
    }
    #endregion

    //village type
    #region PRIVATE METHODS(VILLAGE)
    private void FillVillageType()
    { 
        DataTable dt =null;
        VillageBAL = new MasterVillageBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_MasterVillageType";
            if (Cache[cachkey] == null)
            {
                dt = VillageBAL.CreateVillageTypeCache(entitycode);
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromHours(cacheExp));             
            }           
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                LblItem.Text = "No Item To Show !!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            VillageBAL = null;
        
        }
    }
    #endregion

    #region EVENT METHODS(VILLAGE)
    protected void BtnItemUpdate_OnClick(object sender, EventArgs e)
    {
        MasterVillageType village = null;
        if (TxtItemType.Text.Trim().Length < 1)
        {
            LblItem.Text = "Please Enter Village Name !!";
        }
        else if (TxtItemDesc.Text.Trim().Length < 3)
        {
            LblItem.Text = "Please Enter Village Description !!";
        }
        else
        {
            try
            {
                string opType = BtnItemUpdate.Text.Trim();
                string itemtype = TxtItemType.Text.Trim().ToUpper();
                string entitycode = Convert.ToString(Session["entitycode"]);
                string itemId = "";
                string itemtypecurrent = "";
                if (opType.Equals("Update"))
                {
                    itemId = Convert.ToString(GVItem.SelectedDataKey.Values[0]);
                    itemtypecurrent = Convert.ToString(GVItem.SelectedDataKey.Values[1]);
                }

                if (!(opType.Equals("Update") && itemtype.Equals(itemtypecurrent)))
                {
                    int gvrow = GVItem.Rows.Count;
                    for (int i = 0; i < gvrow; i++)
                    {
                        if (itemtype.Equals(GVItem.Rows[i].Cells[0].Text.Trim()))
                        {
                            LblItem.Text = "Village Name " + itemtype + " Already Exists !!";
                            return;
                        }
                    }
                }
                villageBO = new MasterVillageType();
                VillageBAL = new MasterVillageBAL();
                villageBO.VillageName = itemtype;
                villageBO.VillageDesc = TxtItemDesc.Text.Trim();
                villageBO.VillageId = itemId;
                villageBO.EntityCode = entitycode;
                villageBO.EntryBy = Convert.ToString(Session["userid"]);
                villageBO.BtnType = opType;
          
                VillageBAL.SaveVillage(villageBO);
                LblItem.Text = "The Village  Named " + itemtype + "  Has Been " + BtnItemUpdate.Text + "d !!";
                ClearInput("BtnCancel");
                string cachkey = entitycode + "_MasterVillageType";
                if (Cache[cachkey] != null)
                {
                    Cache.Remove(cachkey);
                }
                string cachkey1 = entitycode + "EnablePayerVillage";
                if (Cache[cachkey1] != null)
                {
                    Cache.Remove(cachkey1);
                }               
                 FillVillageType(); 
            }
            catch (HttpException ex)
            {
                LblItem.Text = "There seems to be Network Problem !!";
            }
            catch (Exception ex)
            {
                LblItem.Text = ex.ToString();
            }
            finally
            {         
                villageBO = null;
                VillageBAL = null;
            }
        }
    }

    protected void GVItem_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnItemUpdate.Text = "Update";
            TxtItemType.Text = GVItem.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
            TxtItemDesc.Text = GVItem.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        }
        catch (HttpException ex)
        {
            LblItem.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LblItem.Text = ex.ToString();
        }
    }
    #endregion

    //Family Type
    #region PRIVATE METHODS(FAMILY)
    private void FillInventoryType()
    {
        FamilyBAL = new FamilyMasterBAL();
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_PayerMasterFamilyType";
            if (Cache[cachkey] == null)
            {
                dt = FamilyBAL.CreateFamilyTypeCache(entitycode);
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromHours(cacheExp));
               // CreateFamilyTypeCache();
            }
            dt = (DataTable)Cache[cachkey];
          
            if (dt.Rows.Count < 1)
            {
                LblInventory.Text = "No Item To Show !!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            FamilyBAL = null;
         
        }
    }

    private void CreateFamilyTypeCache()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string cachkey = entitycode + "_PayerMasterFamilyType";
        DataTable dt = null;
        FamilyBAL = new FamilyMasterBAL();
        
        try
        {
            dt=new DataTable();

            dt = FamilyBAL.CreateFamilyTypeCache(entitycode);
            Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromHours(cacheExp));
            if (dt.Rows.Count < 1)
            {
                LblInventory.Text = "There Is No Item To Show !!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            FamilyBAL = null;
        }
    }
    #endregion

    #region EVENT METHODS(FAMILY)
    protected void BtnInvUpdate_OnClick(object sender, EventArgs e)
    {
        FamilyBAL = new FamilyMasterBAL();
        if (TxtInventoryType.Text.Trim().Length < 1)
        {
            LblInventory.Text = "Please Enter Family Type !!";
        }
        else if (TxtInventoryDesc.Text.Trim().Length < 3)
        {
            LblInventory.Text = "Please Enter Family Description !!";
        }
        else
        {
            try
            {
                string opType = BtnInvUpdate.Text.Trim();
                string invtype = TxtInventoryType.Text.Trim().ToUpper();
                string entitycode = Convert.ToString(Session["entitycode"]);

                string invId = "";
                string invtypecurrent = "";
                if (opType.Equals("Update"))
                {
                    invId = Convert.ToString(GVInventory.SelectedDataKey.Values[0]);
                    invtypecurrent = Convert.ToString(GVInventory.SelectedDataKey.Values[1]);
                }
                if (!(opType.Equals("Update") && invtype.Equals(invtypecurrent)))
                {
                    int gvrow = GVInventory.Rows.Count;
                    for (int i = 0; i < gvrow; i++)
                    {
                        if (invtype.Equals(GVInventory.Rows[i].Cells[0].Text.Trim()))
                        {
                            LblInventory.Text = "Family Type " + invtype + " Already Exists !!";
                            return;
                        }
                    }
                }
                familyBO = new MasterFamilyType();
                FamilyBAL = new FamilyMasterBAL();
                familyBO.BtnType = opType;
                familyBO.FamilyId = invId;
                familyBO.FamilyName = invtype;
                familyBO.FamilyDesc = TxtInventoryDesc.Text.Trim();
                familyBO.EntityCode = entitycode;
                familyBO.EntryBy = Convert.ToString(Session["userid"]);
          
                FamilyBAL.SaveFamily(familyBO);
                LblInventory.Text = "The Family  Type " + invtype + "  Has Been " + BtnInvUpdate.Text + "d !!";
                ClearInput("BtnInvCancel");
                string cachkey = entitycode + "_PayerMasterFamilyType";
                if (Cache[cachkey] != null)
                {
                    Cache.Remove(cachkey);
                }
               string cachekey1 = entitycode + "EnablePayerFamilyType"; 
                if (Cache[cachekey1] != null)
                {
                    Cache.Remove(cachekey1);
                }
                string cachekey2 = entitycode + "_PayerFamilyType";
                if (Cache[cachekey2] != null)
                {
                    Cache.Remove(cachekey2);
                }
                FillInventoryType();
            }
            catch (HttpException ex)
            {
                LblInventory.Text = "There seems to be Network Problem !!";
            }
            catch (Exception ex)
            {
                LblInventory.Text = ex.ToString();
            }
            finally
            {
                familyBO = null;
                FamilyBAL = null;
            }
        }
    }

    protected void GVInventory_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnInvUpdate.Text = "Update";
            TxtInventoryType.Text = GVInventory.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
            TxtInventoryDesc.Text = GVInventory.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        }
        catch (HttpException ex)
        {
            LblInventory.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LblInventory.Text = ex.ToString();
        }
    }
    #endregion

    //Card Type
    #region PRIVATE METHODS(CARD)
    private void FillCardType()
    {
        DataTable dt = null;
        CardBAL = new MasterCardBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_PayerMasterCardType";
            if (Cache[cachkey] == null)
            {
                dt = CardBAL.CreateCardTypeCache(entitycode);
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromHours(cacheExp));
               // CreateCardTypeCache();
            }
            dt = (DataTable)Cache[cachkey];
             if (dt.Rows.Count < 1)
            {
                LblCategory.Text = "No Card Type To Show !!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            CardBAL = null;
        }
    } 
    #endregion

    #region EVENT METHODS(CARD)
    protected void BtnCatUpdate_OnClick(object sender, EventArgs e)
    {
        if (TxtCategoryType.Text.Trim().Length < 1)
        {
            LblCategory.Text = "Please Enter Card Type !!";
        }
        else if (TxtCategoryDesc.Text.Trim().Length < 3)
        {
            LblCategory.Text = "Please Enter Card Description !!";
        }
        else
        {
            try
            {
                string opType = BtnCatUpdate.Text.Trim();
                string itemtype = TxtCategoryType.Text.Trim().ToUpper();
                string entitycode = Convert.ToString(Session["entitycode"]);
                bool emailSend = false;

                string itemId = "";
                string itemtypecurrent = "";
                if (opType.Equals("Update"))
                {
                    itemId = Convert.ToString(GVCategory.SelectedDataKey.Values[0]);
                    itemtypecurrent = Convert.ToString(GVCategory.SelectedDataKey.Values[1]);
                }

                if (!(opType.Equals("Update") && itemtype.Equals(itemtypecurrent)))
                {
                    int gvrow = GVCategory.Rows.Count;
                    for (int i = 0; i < gvrow; i++)
                    {
                        if (itemtype.Equals(GVCategory.Rows[i].Cells[0].Text.Trim()))
                        {
                            LblCategory.Text = "Card Type " + itemtype + " Already Exists !!";
                            return;
                        }
                    }
                }
                cardBO = new MasterCardType();
                CardBAL = new MasterCardBAL();
                cardBO.BtnType = opType;
                cardBO.CardName = itemtype;
                cardBO.CardDesc = TxtCategoryDesc.Text.Trim();
                cardBO.CardId = itemId;
                cardBO.EntityCode = entitycode;
                cardBO.EntryBy = Convert.ToString(Session["userid"]);
         
                CardBAL.SaveCard(cardBO);
                emailSend = true;

                LblCategory.Text = "The Card  Type " + itemtype + "  Has Been " + BtnCatUpdate.Text + "d !!";
                ClearInput("BtnCatCancel");
                 string cachkey = entitycode + "_PayerMasterCardType";
                 if (Cache[cachkey]!= null)
                 {
                     Cache.Remove(cachkey); 
                 }
                string cachekey1 = entitycode + "EnablePayerCardType";
                 if (Cache[cachekey1] != null)
                 {
                     Cache.Remove(cachekey1);
                 }
                 string cachekey2 = entitycode + "_PayerCardType";
                 if (Cache[cachekey2] != null)
                 {
                     Cache.Remove(cachekey2);
                 }                FillCardType();
            }
            catch (HttpException ex)
            {
                LblCategory.Text = "There seems to be Network Problem !!";
            }
            catch (Exception ex)
            {
                LblCategory.Text = ex.ToString();
            }
            finally
            {
                cardBO = null;
            }
        }
    }

    protected void GVCategory_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnCatUpdate.Text = "Update";
            TxtCategoryType.Text = GVCategory.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
            TxtCategoryDesc.Text = GVCategory.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        }
        catch (HttpException ex)
        {
            LblCategory.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LblCategory.Text = ex.ToString();
        }
    }
    #endregion

}
