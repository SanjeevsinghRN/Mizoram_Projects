using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;

public partial class LabSync_InventoryMaster : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    double cacheExp = 1;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            LblItem.Text = "";
            LblInventory.Text = "";
            LblCategory.Text = "";
            LblSubCategory.Text = "";
            LblDiscount.Text = "";
            LblCost.Text = "";
            LblMIssue.Text = "";
            LblMReceipt.Text = "";
            LblUM.Text = "";

            if (!IsPostBack)
            {
                FillItemType();               
                FillInventoryType();
                FillCategoryType();
                GetCategoryType();
                FillSubCategoryType();
                FillDiscountType();
                FillCostType();
                FillMatlIssueType();
                FillMatlReceiptType();
                FillUMType();

                string userRole = Convert.ToString(Session["userrole"]);
                if (userRole.Contains("Power") || userRole.Contains("Super"))
                {
                    TabItem.Visible = true;
                    TabCategory.Visible = true;
                    TabSubCategory.Visible = true;
                    TabCost.Visible = true;
                    TabInventory.Visible = true;
                    TabMaterialIssue.Visible = true;
                    TabMaterialReceipt.Visible = true;
                    TabUM.Visible = true;
                    TabDiscount.Visible = true;
                }
                else
                {
                    GVItem.Columns[2].Visible = false;
                    GVItem.Columns[3].Visible = false;
                    GVItem.Columns[4].Visible = false;

                    GVInventory.Columns[2].Visible = false;
                    GVInventory.Columns[3].Visible = false;
                    GVInventory.Columns[4].Visible = false;

                    GVCategory.Columns[2].Visible = false;
                    GVCategory.Columns[3].Visible = false;
                    GVCategory.Columns[4].Visible = false;

                    GVSubCategory.Columns[3].Visible = false;
                    GVSubCategory.Columns[4].Visible = false;
                    GVSubCategory.Columns[5].Visible = false;

                    GVDiscount.Columns[2].Visible = false;
                    GVDiscount.Columns[3].Visible = false;
                    GVDiscount.Columns[4].Visible = false;

                    GVCost.Columns[2].Visible = false;
                    GVCost.Columns[3].Visible = false;
                    GVCost.Columns[4].Visible = false;

                    GVMatlIssue.Columns[2].Visible = false;
                    GVMatlIssue.Columns[3].Visible = false;
                    GVMatlIssue.Columns[4].Visible = false;

                    GVMReceipt.Columns[2].Visible = false;
                    GVMReceipt.Columns[3].Visible = false;
                    GVMReceipt.Columns[4].Visible = false;

                    GVUM.Columns[2].Visible = false;
                    GVUM.Columns[3].Visible = false;
                    GVUM.Columns[4].Visible = false;
                }
            }
        }
    }

    //Item Type
    private void FillItemType()
    {
        string cachkey = "MasterItemType";
        if (Cache[cachkey] == null)
        {
            CreateItemTypeCache();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        GVItem.DataSource = dt;
        GVItem.DataBind();

        if (dt.Rows.Count < 1)
        {
            LblItem.Text = "No Item To Show !!";
        }
    }
    private void CreateItemTypeCache()
    {
        string cachkey = "MasterItemType";
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "SELECT ITEMID,ITEMTYPE,ITEMDESC,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH12:MI:SS AM')ENTRYDATE  FROM MASTERITEMTYPE ORDER BY LOWER(ITEMTYPE)";
        da = new OleDbDataAdapter(selectQry, conn);
        da.Fill(dt);
        Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(cacheExp), TimeSpan.Zero);
    }
    protected void BtnItemUpdate_OnClick(object sender, EventArgs e)
    {
        if (TxtItemType.Text.Trim().Length < 1)
        {
            LblItem.Text = "Please Enter Item Type !!";
        }
        else if (TxtItemDesc.Text.Trim().Length < 3)
        {
            LblItem.Text = "Please Enter Description !!";
        }
        else
        {
            string opType = BtnItemUpdate.Text.Trim();
            string itemtype = TxtItemType.Text.Trim();
            bool emailSend = false;

            string itemId = "";
            string itemtypecurrent="";
            if (opType.Equals("Update"))
            {
                itemId = Convert.ToString(GVItem.SelectedDataKey.Values[0]);  
                itemtypecurrent=Convert.ToString(GVItem.SelectedDataKey.Values[1]);  
            }

            if (!(opType.Equals("Update") && itemtype.Equals(itemtypecurrent)))
            {
                int gvrow = GVItem.Rows.Count;
                for (int i = 0; i < gvrow; i++)
                {
                    if (itemtype.Equals(GVItem.Rows[i].Cells[0].Text.Trim()))
                    {
                        LblItem.Text = "Item Type " + itemtype + " Already Exists !!";
                        return;
                    }
                }
            }

            string sql = null;
            OleDbCommand cmd = null;
            try
            {
                if (opType.Equals("Save"))
                {
                    sql = "INSERT INTO MASTERITEMTYPE(ITEMID,ITEMTYPE,ITEMDESC,ENTRYBY,ENTRYDATE) VALUES(SEQ_HCOMM_OTID.NEXTVAL,:vITEMTYPE,:vITEMDESC,:vENTRYBY,sysdate)";
                }
                else
                {
                    sql = "UPDATE MASTERITEMTYPE SET ITEMTYPE=:vITEMTYPE,ITEMDESC=:vITEMDESC,ENTRYBY=:vENTRYBY,ENTRYDATE=sysdate  WHERE ITEMID=:vITEMID ";
                }
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@vITEMTYPE", itemtype);
                cmd.Parameters.AddWithValue("@vITEMDESC", TxtItemDesc.Text.Trim());
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));
                if (opType.Equals("Update"))
                {
                    cmd.Parameters.AddWithValue("@vITEMID", itemId);
                }

                conn.Open();
                cmd.ExecuteNonQuery();
                emailSend = true;
                conn.Close();
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                LblItem.Text = "There seems to be an exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }

                if (BtnItemUpdate.Text.Equals("Save"))
                {
                    LblItem.Text = "The Item  Type " + itemtype + "  Has Been Saved !!";
                }
                else
                {
                    LblItem.Text = "The Item  Type " + itemtype + "  Has Been Updated !!";
                }

                ClearInput("BtnCancel");
                CreateItemTypeCache();
                FillItemType();
            }
        }
    }
    protected void GVItem_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnItemUpdate.Text = "Update";
        //TxtItemType.ReadOnly = true;
        TxtItemType.Text = GVItem.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtItemDesc.Text = GVItem.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");       
    }
    protected void GVItem_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {    
        string cacheKey = "MasterItemType";
        if (Cache[cacheKey] == null)
        {
            FillItemType();
        }
        DataTable dt = (DataTable)Cache[cacheKey];
        GVItem.DataSource = dt;   
        GVItem.PageIndex = e.NewPageIndex;
        GVItem.DataBind();
    }

    //Inventory Type
    private void FillInventoryType()
    {
        string cachkey = "MasterInventoryType";
        if (Cache[cachkey] == null)
        {
            CreateInventoryTypeCache();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        GVInventory.DataSource = dt;
        GVInventory.DataBind();

        if (dt.Rows.Count < 1)
        {
            LblInventory.Text = "No Item To Show !!";
        }
    }
    private void CreateInventoryTypeCache()
    {
        string cachkey = "MasterInventoryType";
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "SELECT INVENTORYID,INVENTORYTYPE,INVENTORYDESC,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH12:MI:SS AM')ENTRYDATE  FROM MASTERINVENTORYTYPE ORDER BY LOWER(INVENTORYTYPE)";
        da = new OleDbDataAdapter(selectQry, conn);
        da.Fill(dt);
        Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(cacheExp), TimeSpan.Zero);
    }
    protected void BtnInvUpdate_OnClick(object sender, EventArgs e)
    {
        if (TxtInventoryType.Text.Trim().Length < 1)
        {
            LblInventory.Text = "Please Enter Inventory Type !!";
        }
        else if (TxtInventoryDesc.Text.Trim().Length < 3)
        {
            LblInventory.Text = "Please Enter Inventory Description !!";
        }
        else
        {
            string opType = BtnInvUpdate.Text.Trim();
            string invtype = TxtInventoryType.Text.Trim();
            bool emailSend = false;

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
                        LblInventory.Text = "Inventory Type " + invtype + " Already Exists !!";
                        return;
                    }
                }
            }            
            string sql = null;
            OleDbCommand cmd = null;
            try
            {
                if (opType.Equals("Save"))
                {
                    sql = "INSERT INTO MASTERINVENTORYTYPE(INVENTORYID,INVENTORYTYPE,INVENTORYDESC,ENTRYBY,ENTRYDATE) VALUES(SEQ_HCOMM_OTID.NEXTVAL,:vINVENTORYTYPE,:vINVENTORYDESC,:vENTRYBY,sysdate)";
                }
                else
                {
                    sql = "UPDATE MASTERINVENTORYTYPE SET INVENTORYTYPE=:vINVENTORYTYPE,INVENTORYDESC=:vINVENTORYDESC,ENTRYBY=:vENTRYBY,ENTRYDATE=sysdate  WHERE INVENTORYID=:vINVENTORYID ";
                }
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@vINVENTORYTYPE", invtype);
                cmd.Parameters.AddWithValue("@vINVENTORYDESC", TxtInventoryDesc.Text.Trim());
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));
                if (opType.Equals("Update"))
                {
                    cmd.Parameters.AddWithValue("@vINVENTORYID", invId);
                }

                conn.Open();
                cmd.ExecuteNonQuery();
                emailSend = true;
                conn.Close();
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                LblItem.Text = "There seems to be an exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }

                if (BtnInvUpdate.Text.Equals("Save"))
                {
                    LblInventory.Text = "The Inventory Type " + invtype + "  Has Been Saved !!";
                }
                else
                {
                    LblInventory.Text = "The Inventory  Type " + invtype + "  Has Been Updated !!";
                }

                ClearInput("BtnInvCancel");
                CreateInventoryTypeCache();
                FillInventoryType();
            }
        }
    }
    protected void GVInventory_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnInvUpdate.Text = "Update";
       // TxtInventoryType.ReadOnly = true;
        TxtInventoryType.Text = GVInventory.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtInventoryDesc.Text = GVInventory.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");          
    }
    protected void GVInventory_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string cacheKey = "MasterInventoryType";
        if (Cache[cacheKey] == null)
        {
            FillInventoryType();
        }
        DataTable dt = (DataTable)Cache[cacheKey];
        GVInventory.DataSource = dt;        
        GVInventory.PageIndex = e.NewPageIndex;
        GVInventory.DataBind();
    }

    //Category Type
    private void FillCategoryType()
    {
        string cachkey = "MasterCategoryType";
        if (Cache[cachkey] == null)
        {
            CreateCategoryTypeCache();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        GVCategory.DataSource = dt;
        GVCategory.DataBind();

        if (dt.Rows.Count < 1)
        {
            LblCategory.Text = "No Item To Show !!";
        }
    }
    private void CreateCategoryTypeCache()
    {
        string cachkey = "MasterCategoryType";
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "SELECT  CATEGORYID,CATEGORYTYPE,CATEGORYDESC,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH12:MI:SS AM')ENTRYDATE  FROM MASTERCATEGORYTYPE ORDER BY LOWER(CATEGORYTYPE)";
        da = new OleDbDataAdapter(selectQry, conn);
        da.Fill(dt);

        Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(cacheExp), TimeSpan.Zero);
    }
    protected void BtnCatUpdate_OnClick(object sender, EventArgs e)
    {
        if (TxtCategoryType.Text.Trim().Length < 1)
        {
            LblCategory.Text = "Please Enter Category Type !!";
        }
        else if (TxtCategoryDesc.Text.Trim().Length < 3)
        {
            LblCategory.Text = "Please Enter Category Description !!";
        }
        else
        {
            string opType = BtnCatUpdate.Text.Trim();
            string cattype = TxtCategoryType.Text.Trim();
            bool emailSend = false;

            string catId = "";
            string cattypecurrent = "";
            if (opType.Equals("Update"))
            {
                catId = Convert.ToString(GVCategory.SelectedDataKey.Values[0]);
                cattypecurrent = Convert.ToString(GVCategory.SelectedDataKey.Values[1]);
            }

           if (!(opType.Equals("Update") && cattype.Equals(cattypecurrent)))
            {
                int gvrow = GVCategory.Rows.Count;
                for (int i = 0; i < gvrow; i++)
                {
                    if (cattype.Equals(GVCategory.Rows[i].Cells[0].Text.Trim()))
                    {
                        LblCategory.Text = "Category Type " + cattype + " Already Exists !!";
                        return;
                    }
                }
            } 
            string sql = null;
            OleDbCommand cmd = null;
            try
            {
                if (opType.Equals("Save"))
                {
                    sql = "INSERT INTO MASTERCATEGORYTYPE(CATEGORYID,CATEGORYTYPE,CATEGORYDESC,ENTRYBY,ENTRYDATE) VALUES(SEQ_HCOMM_OTID.NEXTVAL,:vCATEGORYTYPE,:vCATEGORYDESC,:vENTRYBY,sysdate)";
                }
                else
                {
                    sql = "UPDATE MASTERCATEGORYTYPE SET CATEGORYTYPE=:vCATEGORYTYPE,CATEGORYDESC=:vCATEGORYDESC,ENTRYBY=:vENTRYBY,ENTRYDATE=sysdate  WHERE CATEGORYID=:vCATEGORYID ";
                }
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@vCATEGORYTYPE", cattype);
                cmd.Parameters.AddWithValue("@vCATEGORYDESC", TxtCategoryDesc.Text.Trim());
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));
                if (opType.Equals("Update"))
                {
                    cmd.Parameters.AddWithValue("@vCATEGORYID", catId);
                }

                conn.Open();
                cmd.ExecuteNonQuery();
                emailSend = true;
                conn.Close();
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                LblCategory.Text = "There seems to be an exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }

                if (BtnCatUpdate.Text.Equals("Save"))
                {
                    LblCategory.Text = "The Category Type " + cattype + "  Has Been Saved !!";
                }
                else
                {
                    LblCategory.Text = "The Category  Type " + cattype + "  Has Been Updated !!";
                }

                ClearInput("BtnCatCancel");
                CreateCategoryTypeCache();
                FillCategoryType();
                GetCategoryType();
            }
        }
    }
    protected void GVCategory_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnCatUpdate.Text = "Update";
       // TxtCategoryType.ReadOnly = true;
        TxtCategoryType.Text = GVCategory.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtCategoryDesc.Text = GVCategory.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
    }
    protected void GVCategory_OnPageIndexChanging(object sender,GridViewPageEventArgs e)
    {
        string cacheKey = "MasterCategoryType";
        if (Cache[cacheKey] == null)
        {
            FillCategoryType();
        }
        DataTable dt = (DataTable)Cache[cacheKey];
        GVCategory.DataSource = dt;
        
        GVCategory.PageIndex = e.NewPageIndex;
        GVCategory.DataBind();
    }

    //Subcategory Type
    private void GetCategoryType()
    {
        string cachkey = "MasterCategoryType";
        if (Cache[cachkey] == null)
        {
            CreateCategoryTypeCache();
        }
        DataTable dvm = (DataTable)Cache[cachkey];
        DdlCategory.DataSource = dvm;
        DdlCategory.DataTextField = dvm.Columns["CATEGORYTYPE"].ToString();
        DdlCategory.DataValueField = dvm.Columns["CATEGORYTYPE"].ToString();
        DdlCategory.DataBind();
        DdlCategory.Items.Insert(0, "Select Category Type");
    }
    private void FillSubCategoryType()
    {
        string cachkey = "MasterSubCategoryType";
        if(Cache[cachkey]==null)
        {
            CreateSubCategoryTypeCache();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        GVSubCategory.DataSource = dt;
        GVSubCategory.DataBind();
        if (dt.Rows.Count < 1)
        {
            LblSubCategory.Text = "No Item To Show !!";
        }    
    }
    private void CreateSubCategoryTypeCache()
    {
        string cachkey = "MasterSubCategoryType";
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "SELECT  SUBCATEGORYID,CATEGORYTYPE,SUBCATEGORYTYPE,SUBCATEGORYDESC,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH12:MI:SS AM')ENTRYDATE  FROM MASTERSUBCATEGORYTYPE ORDER BY LOWER(SUBCATEGORYTYPE)";
        da = new OleDbDataAdapter(selectQry, conn);
        da.Fill(dt);

        Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(cacheExp), TimeSpan.Zero);
    }
    protected void BtnSubCatUpdate_OnClick(object sender, EventArgs e)
    {

        if (TxtSubCategoryType.Text.Trim().Length < 1)
        {
            LblSubCategory.Text = "Please Enter SubCategory Type !!";
        }
        else if (DdlCategory.Text.Trim().Equals("Select Category Type"))
        {
            LblSubCategory.Text = "Please Enter Category Type !!";

        }
        else if (TxtSubCategoryDesc.Text.Trim().Length < 3)
        {
            LblSubCategory.Text = "Please Enter SubCategory Description !!";
        }

        else
        {
            string opType = BtnSubCatUpdate.Text.Trim();
            string subcattype = TxtSubCategoryType.Text.Trim();
            bool emailSend = false;

            string subcatId = "";
            string subcattypecurrent = "";
            if (opType.Equals("Update"))
            {
                subcatId = Convert.ToString(GVSubCategory.SelectedDataKey.Values[0]);
                subcattypecurrent = Convert.ToString(GVSubCategory.SelectedDataKey.Values[1]);
            }
            if (!(opType.Equals("Update") && subcattype.Equals(subcattypecurrent)))
            {
                int gvrow = GVSubCategory.Rows.Count;
                for (int i = 0; i < gvrow; i++)
                {
                    if (subcattype.Equals(GVSubCategory.Rows[i].Cells[0].Text.Trim()))
                    {
                        LblSubCategory.Text = "SubCategory Type " + subcattype + " Already Exists !!";
                        return;
                    }
                }
            }

            string sql = null;
            OleDbCommand cmd = null;
            try
            {
                if (opType.Equals("Save"))
                {
                    sql = "INSERT INTO MASTERSUBCATEGORYTYPE(SUBCATEGORYID,CATEGORYTYPE,SUBCATEGORYTYPE,SUBCATEGORYDESC,ENTRYBY,ENTRYDATE) VALUES(SEQ_HCOMM_OTID.NEXTVAL,:vCATEGORYTYPE,:vSUBCATEGORYTYPE,:vSUBCATEGORYDESC,:vENTRYBY,sysdate)";
                }
                else
                {
                    sql = "UPDATE MASTERSUBCATEGORYTYPE SET CATEGORYTYPE=:vCATEGORYTYPE,SUBCATEGORYTYPE=:vSUBCATEGORYTYPE,SUBCATEGORYDESC=:vSUBCATEGORYDESC,ENTRYBY=:vENTRYBY,ENTRYDATE=sysdate  WHERE SUBCATEGORYID=:vSUBCATEGORYID ";
                }
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@vCATEGORYTYPE", DdlCategory.SelectedValue.Trim());
                cmd.Parameters.AddWithValue("@vSUBCATEGORYTYPE", subcattype);
                cmd.Parameters.AddWithValue("@vSUBCATEGORYDESC", TxtSubCategoryDesc.Text.Trim());
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));
                if (opType.Equals("Update"))
                {
                    cmd.Parameters.AddWithValue("@vSUBCATEGORYID", subcatId);
                }

                conn.Open();
                cmd.ExecuteNonQuery();
                emailSend = true;
                conn.Close();
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                LblCategory.Text = "There seems to be an exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }

                if (BtnSubCatUpdate.Text.Equals("Save"))
                {
                    LblSubCategory.Text = "The SubCategory Type " + subcattype + "  Has Been Saved !!";
                }
                else
                {
                    LblSubCategory.Text = "The SubCategory  Type " + subcattype + "  Has Been Updated !!";
                }

                ClearInput("BtnSubCatCancel");
                CreateSubCategoryTypeCache();
                FillSubCategoryType();
            }
        }
    }
    protected void GVSubCategory_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnSubCatUpdate.Text = "Update";
       // TxtSubCategoryType.ReadOnly = true;
        TxtSubCategoryType.Text = GVSubCategory.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        DdlCategory.ClearSelection();
        string category = GVSubCategory.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        if (DdlCategory.Items.FindByValue(category) != null)
        {       
            DdlCategory.Items.FindByValue(category).Selected = true;
        }
        TxtSubCategoryDesc.Text = GVSubCategory.SelectedRow.Cells[2].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
    }
    protected void GVSubCategory_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string cacheKey = "MasterSubCategoryType";
        if (Cache[cacheKey] == null)
        {
            FillSubCategoryType();
        }
        DataTable dt = (DataTable)Cache[cacheKey];
        GVSubCategory.DataSource = dt;        
        GVSubCategory.PageIndex = e.NewPageIndex;
        GVSubCategory.DataBind();
    }

    //Discount Type
    private void FillDiscountType()
    {
        string cachkey = "MasterDiscountType";
        if (Cache[cachkey] == null)
        {
            CreateDiscountTypeCache();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        GVDiscount.DataSource = dt;
        GVDiscount.DataBind();

        if (dt.Rows.Count < 1)
        {
            LblDiscount.Text = "There Is No Item To Show !!";
        }
    }
    private void CreateDiscountTypeCache()
    {
        string cachkey = "MasterDiscountType";
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "SELECT DISCOUNTID,DISCOUNTTYPE,DISCOUNTDESC,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH:MI:SS AM') ENTRYDATE FROM MASTERDISCOUNTTYPE ORDER BY LOWER(DISCOUNTTYPE)";
        da = new OleDbDataAdapter(selectQry, conn);
        da.Fill(dt);

        Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(cacheExp), TimeSpan.Zero);
    }
    protected void BtnDiscUpdate_OnClick(object sender, EventArgs e)
    {
        if (TxtDiscType.Text.Trim().Length < 1)
        {
            LblDiscount.Text = "Please Enter Discount Type !!";
        }
        else if (TxtDiscDesc.Text.Trim().Length < 3)
        {
            LblDiscount.Text = "Please Enter Discount Description !!";
        }
        else
        {
            string opType = BtnDiscUpdate.Text.Trim();
            string discType = TxtDiscType.Text.Trim();
            bool emailSend = false;
            string discountId = "";
            string discTypeCurrent = "";

            try
            {
                if (opType.Equals("Update"))
                {
                    discountId = Convert.ToString(GVDiscount.SelectedDataKey.Values[0]);
                    discTypeCurrent = Convert.ToString(GVDiscount.SelectedDataKey.Values[1]);
                }
                if (!(opType.Equals("Update") && discType.Equals(discTypeCurrent)))
                {
                    int gridCnt = GVDiscount.Rows.Count;
                    for (int i = 0; i < gridCnt; i++)
                    {
                        if (discType.Equals(Convert.ToString(GVDiscount.Rows[i].Cells[0].Text.Trim())))
                        {
                            LblDiscount.Text = "Discount Type " + discType + " Is Already Exists !!";
                            return;
                        }
                    }
                }
                string updateQry;
                if (opType.Equals("Save"))
                {
                    updateQry = "INSERT INTO MASTERDISCOUNTTYPE (DISCOUNTID,DISCOUNTTYPE,DISCOUNTDESC,ENTRYBY,ENTRYDATE) VALUES (SEQ_HCOMM_OTID.NEXTVAL,:vDISCOUNTTYPE,:vDISCOUNTDESC,:vENTRYBY,SYSDATE)";
                }
                else
                {
                    updateQry = "UPDATE MASTERDISCOUNTTYPE SET DISCOUNTTYPE=:vDISCOUNTTYPE,DISCOUNTDESC=:vDISCOUNTDESC,ENTRYBY=:vENTRYBY,ENTRYDATE=SYSDATE WHERE DISCOUNTID=:vDISCOUNTID";
                }

                OleDbCommand cmd = new OleDbCommand(updateQry, conn);
                cmd.Parameters.AddWithValue("@vDISCOUNTTYPE", discType);
                cmd.Parameters.AddWithValue("@vDISCOUNTDESC", TxtDiscDesc.Text.Trim());
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));
                if (opType.Equals("Update"))
                {
                    cmd.Parameters.AddWithValue("@vDISCOUNTID", discountId);
                }

                conn.Open();
                cmd.ExecuteNonQuery();

                emailSend = true;
                conn.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                LblDiscount.Text = "There Seems to be an Exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
                if (emailSend)
                {
                    if (opType.Equals("Save"))
                    {
                        LblDiscount.Text = "Discount Type " + discType + " has been Saved !!";
                    }
                    else
                    {
                        LblDiscount.Text = "Discount Type " + discType + " has been Updated !!";
                    }
                    ClearInput("BtnDiscCancel");
                    CreateDiscountTypeCache();
                    FillDiscountType();
                }
            }
        }
    }
    protected void GVDiscount_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnDiscUpdate.Text = "Update";
        //TxtDiscType.ReadOnly = true;
        TxtDiscType.Text = GVDiscount.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtDiscDesc.Text = GVDiscount.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
    }

    //Cost Type
    private void FillCostType()
    {
        string cachkey = "MasterCostType";
        if (Cache[cachkey] == null)
        {
            CreateCostTypeCache();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        GVCost.DataSource = dt;
        GVCost.DataBind();

        if (dt.Rows.Count < 1)
        {
            LblCost.Text = "There Is No Item To Show !!";
        }
    }
    private void CreateCostTypeCache()
    {
        string cachkey = "MasterCostType";
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "SELECT COSTID,COSTTYPE,COSTDESC,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH:MI:SS AM') ENTRYDATE FROM MASTERCOSTTYPE ORDER BY LOWER(COSTTYPE)";
        da = new OleDbDataAdapter(selectQry, conn);
        da.Fill(dt);

        Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(cacheExp), TimeSpan.Zero);
    }
    protected void BtnCostUpdate_OnClick(object sender, EventArgs e)
    {
        if (TxtCostType.Text.Trim().Length < 1)
        {
            LblCost.Text = "Please Enter Cost Type !!";
        }
        else if (TxtCostDesc.Text.Trim().Length < 3)
        {
            LblCost.Text = "Please Enter Cost Description !!";
        }
        else
        {
            string opType = BtnCostUpdate.Text.Trim();
            string costType = TxtCostType.Text.Trim();
            bool emailSend = false;
            string costId = "";
            string costTypeCurrent = "";

            try
            {
                if (opType.Equals("Update"))
                {
                    costId = Convert.ToString(GVCost.SelectedDataKey.Values[0]);
                    costTypeCurrent = Convert.ToString(GVCost.SelectedDataKey.Values[1]);
                }
                if (!(opType.Equals("Update") && costType.Equals(costTypeCurrent)))
                {
                    int gridCnt = GVCost.Rows.Count;
                    for (int i = 0; i < gridCnt; i++)
                    {
                        if (costType.Equals(Convert.ToString(GVCost.Rows[i].Cells[0].Text.Trim())))
                        {
                            LblCost.Text = "Cost Type " + costType + " Is Already Exists !!";
                            return;
                        }
                    }
                }

                string updateQry;
                if (opType.Equals("Save"))
                {
                    updateQry = "INSERT INTO MASTERCOSTTYPE (COSTID,COSTTYPE,COSTDESC,ENTRYBY,ENTRYDATE) VALUES (SEQ_HCOMM_OTID.NEXTVAL,:vCOSTTYPE,:vCOSTDESC,:vENTRYBY,SYSDATE)";
                }
                else
                {
                    updateQry = "UPDATE MASTERCOSTTYPE SET COSTTYPE=:vCOSTTYPE,COSTDESC=:vCOSTDESC,ENTRYBY=:vENTRYBY,ENTRYDATE=SYSDATE WHERE COSTID=:vCOSTID";
                }

                OleDbCommand cmd = new OleDbCommand(updateQry, conn);
                cmd.Parameters.AddWithValue("@vCOSTTYPE", costType);
                cmd.Parameters.AddWithValue("@vCOSTDESC", TxtCostDesc.Text.Trim());
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));
                if (opType.Equals("Update"))
                {
                    cmd.Parameters.AddWithValue("@vCOSTID", costId);
                }

                conn.Open();
                cmd.ExecuteNonQuery();

                emailSend = true;
                conn.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                LblCost.Text = "There Seems to be an Exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
                if (emailSend)
                {
                    if (opType.Equals("Save"))
                    {
                        LblCost.Text = "Cost Type " + costType + " has been Saved !!";
                    }
                    else
                    {
                        LblCost.Text = "Cost Type " + costType + " has been Updated !!";
                    }

                    ClearInput("BtnCostCancel");
                    CreateCostTypeCache();
                    FillCostType();
                }
            }
        }
    }
    protected void GVCost_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnCostUpdate.Text = "Update";
        //TxtCostType.ReadOnly = true;
        TxtCostType.Text = GVCost.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtCostDesc.Text = GVCost.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
    }

    //Material Issue Type
    private void FillMatlIssueType()
    {
        string cachkey = "MasterMaterialIssueType";
        if (Cache[cachkey] == null)
        {
            CreateMaterialIssueTypeCache();
        }
        DataTable dt = (DataTable)Cache[cachkey];   
        GVMatlIssue.DataSource = dt;
        GVMatlIssue.DataBind();

        if (dt.Rows.Count < 1)
        {
            LblMIssue.Text = "There Is No Item To Show !!";
        }
    }
    private void CreateMaterialIssueTypeCache()
    {
        string cachkey = "MasterMaterialIssueType";
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "SELECT MATERIALID,MATERIALTYPE,MATERIALDESC,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH:MI:SS AM') ENTRYDATE FROM MASTERMATLISSUETYPE ORDER BY LOWER(MATERIALTYPE)";
        da = new OleDbDataAdapter(selectQry, conn);
        da.Fill(dt);

        Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(cacheExp), TimeSpan.Zero);
    }
    protected void BtnMIssueUpdate_OnClick(object sender, EventArgs e)
    {
        if (TxtMIssueType.Text.Trim().Length < 1)
        {
            LblMIssue.Text = "Please Enter Material Issue Type !!";
        }
        else if (TxtMIssueDesc.Text.Trim().Length < 3)
        {
            LblMIssue.Text = "Please Enter Material Issue Description !!";
        }
        else
        {
            string opType = BtnMIssueUpdate.Text.Trim();
            string MIssueType = TxtMIssueType.Text.Trim();
            bool emailSend = false;
            string MIssueId = "";
            string MIssueTypeCurrent = "";

            try
            {
                if (opType.Equals("Update"))
                {
                    MIssueId = Convert.ToString(GVMatlIssue.SelectedDataKey.Values[0]);
                    MIssueTypeCurrent = Convert.ToString(GVMatlIssue.SelectedDataKey.Values[1]);
                }
                if (!(opType.Equals("Update") && MIssueType.Equals(MIssueTypeCurrent)))
                {
                    int gridCnt = GVMatlIssue.Rows.Count;
                    for (int i = 0; i < gridCnt; i++)
                    {
                        if (MIssueType.Equals(Convert.ToString(GVMatlIssue.Rows[i].Cells[0].Text.Trim())))
                        {
                            LblMIssue.Text = "Material Issue Type " + MIssueType + " Is Already Exists !!";
                            return;
                        }
                    }
                }

                string updateQry;
                if (opType.Equals("Save"))
                {
                    updateQry = "INSERT INTO MASTERMATLISSUETYPE (MATERIALID,MATERIALTYPE,MATERIALDESC,ENTRYBY,ENTRYDATE) VALUES (SEQ_HCOMM_OTID.NEXTVAL,:vMATERIALTYPE,:vMATERIALDESC,:vENTRYBY,SYSDATE)";
                }
                else
                {
                    updateQry = "UPDATE MASTERMATLISSUETYPE SET MATERIALTYPE=:vMATERIALTYPE,MATERIALDESC=:vMATERIALDESC,ENTRYBY=:vENTRYBY,ENTRYDATE=SYSDATE WHERE MATERIALID=:vMATERIALID";
                }

                OleDbCommand cmd = new OleDbCommand(updateQry, conn);
                cmd.Parameters.AddWithValue("@vMATERIALTYPE", MIssueType);
                cmd.Parameters.AddWithValue("@vMATERIALDESC", TxtMIssueDesc.Text.Trim());
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));
                if (opType.Equals("Update"))
                {
                    cmd.Parameters.AddWithValue("@vMATERIALID", MIssueId);
                }

                conn.Open();
                cmd.ExecuteNonQuery();

                emailSend = true;
                conn.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                LblMIssue.Text = "There Seems to be an Exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
                if (emailSend)
                {
                    if (opType.Equals("Save"))
                    {
                        LblMIssue.Text = "Material Issue Type " + MIssueType + " has been Saved !!";
                    }
                    else
                    {
                        LblMIssue.Text = "Material Issue Type " + MIssueType + " has been Updated !!";
                    }

                    ClearInput("BtnMIssueCancel");
                    CreateMaterialIssueTypeCache();
                    FillMatlIssueType();
                }
            }
        }
    }
    protected void GVMatlIssue_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnMIssueUpdate.Text = "Update";
        //TxtMIssueType.ReadOnly = true;
        TxtMIssueType.Text = GVMatlIssue.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtMIssueDesc.Text = GVMatlIssue.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
    }

    //Material Receipt Type
    private void FillMatlReceiptType()
    {
        string cachkey = "MasterMaterialReceiptType";
        if (Cache[cachkey] == null)
        {
            CreateMaterialReceiptTypeCache();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        GVMReceipt.DataSource = dt;
        GVMReceipt.DataBind();

        if (dt.Rows.Count < 1)
        {
            LblMReceipt.Text = "There Is No Item To Show !!";
        }
    }
    private void CreateMaterialReceiptTypeCache()
    {
        string cachkey = "MasterMaterialReceiptType";
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "SELECT MATERIALID,MATERIALTYPE,MATERIALDESC,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH:MI:SS AM') ENTRYDATE FROM MASTERMATLRECEIPTTYPE ORDER BY LOWER(MATERIALTYPE)";
        da = new OleDbDataAdapter(selectQry, conn);
        da.Fill(dt);

        Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(cacheExp), TimeSpan.Zero);
    }
    protected void BtnMRcptUpdate_OnClick(object sender, EventArgs e)
    {
        if (TxtMRcptType.Text.Trim().Length < 1)
        {
            LblMReceipt.Text = "Please Enter Material Receipt Type !!";
        }
        else if (TxtMRcptDesc.Text.Trim().Length < 3)
        {
            LblMReceipt.Text = "Please Enter Material Receipt Description !!";
        }
        else
        {
            string opType = BtnMRcptUpdate.Text.Trim();
            string MRcptType = TxtMRcptType.Text.Trim();
            bool emailSend = false;
            string MRcptId = "";
            string MRcptTypeCurrent = "";

            try
            {
                if (opType.Equals("Update"))
                {
                    MRcptId = Convert.ToString(GVMReceipt.SelectedDataKey.Values[0]);
                    MRcptTypeCurrent = Convert.ToString(GVMReceipt.SelectedDataKey.Values[1]);
                }
                if (!(opType.Equals("Update") && MRcptType.Equals(MRcptTypeCurrent)))
                {
                    int gridCnt = GVMReceipt.Rows.Count;
                    for (int i = 0; i < gridCnt; i++)
                    {
                        if (MRcptType.Equals(Convert.ToString(GVMReceipt.Rows[i].Cells[0].Text.Trim())))
                        {
                            LblMReceipt.Text = "Material Receipt Type " + MRcptType + " Is Already Exists !!";
                            return;
                        }
                    }
                }

                string updateQry;
                if (opType.Equals("Save"))
                {
                    updateQry = "INSERT INTO MASTERMATLRECEIPTTYPE (MATERIALID,MATERIALTYPE,MATERIALDESC,ENTRYBY,ENTRYDATE) VALUES (SEQ_HCOMM_OTID.NEXTVAL,:vMATERIALTYPE,:vMATERIALDESC,:vENTRYBY,SYSDATE)";
                }
                else
                {
                    updateQry = "UPDATE MASTERMATLRECEIPTTYPE SET MATERIALTYPE=:vMATERIALTYPE,MATERIALDESC=:vMATERIALDESC,ENTRYBY=:vENTRYBY,ENTRYDATE=SYSDATE WHERE MATERIALID=:vMATERIALID";
                }

                OleDbCommand cmd = new OleDbCommand(updateQry, conn);
                cmd.Parameters.AddWithValue("@vMATERIALTYPE", MRcptType);
                cmd.Parameters.AddWithValue("@vMATERIALDESC", TxtMRcptDesc.Text.Trim());
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));
                if (opType.Equals("Update"))
                {
                    cmd.Parameters.AddWithValue("@vMATERIALID", MRcptId);
                }

                conn.Open();
                cmd.ExecuteNonQuery();

                emailSend = true;
                conn.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                LblMReceipt.Text = "There Seems to be an Exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
                if (emailSend)
                {
                    if (opType.Equals("Save"))
                    {
                        LblMReceipt.Text = "Material Receipt Type " + MRcptType + " has been Saved !!";
                    }
                    else
                    {
                        LblMReceipt.Text = "Material Receipt Type " + MRcptType + " has been Updated !!";
                    }

                    ClearInput("BtnMRcptCancel");
                    CreateMaterialReceiptTypeCache();
                    FillMatlReceiptType();
                }
            }
        }

    }
    protected void GVMReceipt_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnMRcptUpdate.Text = "Update";
      //  TxtMRcptType.ReadOnly = true;
        TxtMRcptType.Text = GVMReceipt.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtMRcptDesc.Text = GVMReceipt.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
    }

    //Unit/Measurement Type
    private void FillUMType()
    {
        string cachkey = "MasterUnitMeasureType";
        if (Cache[cachkey] == null)
        {
            CreateUnitMeasureTypeCache();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        GVUM.DataSource = dt;
        GVUM.DataBind();

        if (dt.Rows.Count < 1)
        {
            LblUM.Text = "There Is No Item To Show !!";
        }
    }
    private void CreateUnitMeasureTypeCache()
    {
        string cachkey = "MasterUnitMeasureType";
        DataTable dt = new DataTable();
        OleDbDataAdapter da;

        string selectQry = "SELECT UMID,UMTYPE,UMDESC,ENTRYBY,TO_CHAR(ENTRYDATE,'dd/MM/yyyy HH:MI:SS AM') ENTRYDATE FROM MASTERUNITMEASURETYPE ORDER BY LOWER(UMTYPE)";
        da = new OleDbDataAdapter(selectQry, conn);
        da.Fill(dt);

        Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(cacheExp), TimeSpan.Zero);
    }
    protected void BtnUMUpdate_OnClick(object sender, EventArgs e)
    {
        if (TxtUMType.Text.Trim().Length < 1)
        {
            LblUM.Text = "Please Enter Unit/Measurement Type !!";
        }
        else if (TxtUMDesc.Text.Trim().Length < 3)
        {
            LblUM.Text = "Please Enter Unit/Measurement Description !!";
        }
        else
        {
            string opType = BtnUMUpdate.Text.Trim();
            string UMType = TxtUMType.Text.Trim();
            bool emailSend = false;
            string UMId = "";
            string UMTypeCurrent = "";

            try
            {
                if (opType.Equals("Update"))
                {
                    UMId = Convert.ToString(GVUM.SelectedDataKey.Values[0]);
                    UMTypeCurrent = Convert.ToString(GVUM.SelectedDataKey.Values[1]);
                }
                if (!(opType.Equals("Update") && UMType.Equals(UMTypeCurrent)))
                {
                    int gridCnt = GVUM.Rows.Count;
                    for (int i = 0; i < gridCnt; i++)
                    {
                        if (UMType.Equals(Convert.ToString(GVUM.Rows[i].Cells[0].Text.Trim())))
                        {
                            LblUM.Text = "Unit/Measurement Type " + UMType + " Is Already Exists !!";
                            return;
                        }
                    }
                }

                string updateQry;
                if (opType.Equals("Save"))
                {
                    updateQry = "INSERT INTO MASTERUNITMEASURETYPE (UMID,UMTYPE,UMDESC,ENTRYBY,ENTRYDATE) VALUES (SEQ_HCOMM_OTID.NEXTVAL,:vUMTYPE,:vUMDESC,:vENTRYBY,SYSDATE)";
                }
                else
                {
                    updateQry = "UPDATE MASTERUNITMEASURETYPE SET UMTYPE=:vUMTYPE,UMDESC=:vUMDESC,ENTRYBY=:vENTRYBY,ENTRYDATE=SYSDATE WHERE UMID=:vUMID";
                }

                OleDbCommand cmd = new OleDbCommand(updateQry, conn);
                cmd.Parameters.AddWithValue("@vUMTYPE", UMType);
                cmd.Parameters.AddWithValue("@vUMDESC", TxtUMDesc.Text.Trim());
                cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));
                if (opType.Equals("Update"))
                {
                    cmd.Parameters.AddWithValue("@vUMID", UMId);
                }

                conn.Open();
                cmd.ExecuteNonQuery();

                emailSend = true;
                conn.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                LblUM.Text = "There Seems to be an Exception. Please Inform IT Team !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
                if (emailSend)
                {
                    if (opType.Equals("Save"))
                    {
                        LblUM.Text = "Unit/Measurement Type " + UMType + " has been Saved !!";
                    }
                    else
                    {
                        LblUM.Text = "Unit/Measurement Type " + UMType + " has been Updated !!";
                    }

                    ClearInput("BtnUMCancel");
                    CreateUnitMeasureTypeCache();
                    FillUMType();
                }
            }
        }
    }
    protected void GVUM_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnUMUpdate.Text = "Update";
      //  TxtUMType.ReadOnly = true;
        TxtUMType.Text = GVUM.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtUMDesc.Text = GVUM.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
    }

    protected void BtnCancel_Click(object sender, EventArgs e)
    {
        HtmlInputButton btnCancel = (HtmlInputButton)sender;
        string btnId = btnCancel.ID;

        ClearInput(btnId);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "setTimeout('onUpdated()',500)", true);
    }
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

            case "BtnSubCatCancel":
                TxtSubCategoryType.ReadOnly = false;
                TxtSubCategoryType.Text = "";
                TxtSubCategoryDesc.Text = "";
                DdlCategory.ClearSelection();
                BtnSubCatUpdate.Text = "Save";
                break;

            case "BtnDiscCancel":
                TxtDiscType.ReadOnly = false;
                TxtDiscType.Text = "";
                TxtDiscDesc.Text = "";
                BtnDiscUpdate.Text = "Save";
                break;

            case "BtnCostCancel":
                TxtCostType.ReadOnly = false;
                TxtCostType.Text = "";
                TxtCostDesc.Text = "";
                BtnCostUpdate.Text = "Save";
                break;

            case "BtnMIssueCancel":
                TxtMIssueType.ReadOnly = false;
                TxtMIssueType.Text = "";
                TxtMIssueDesc.Text = "";
                BtnMIssueUpdate.Text = "Save";
                break;

            case "BtnMRcptCancel":
                TxtMRcptType.ReadOnly = false;
                TxtMRcptType.Text = "";
                TxtMRcptDesc.Text = "";
                BtnMRcptUpdate.Text = "Save";
                break;

            case "BtnUMCancel":
                TxtUMType.ReadOnly = false;
                TxtUMType.Text = "";
                TxtUMDesc.Text = "";
                BtnUMUpdate.Text = "Save";
                break;
        }
    }

}