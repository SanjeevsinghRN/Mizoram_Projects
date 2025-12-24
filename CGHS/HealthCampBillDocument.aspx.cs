using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CGHS_HealthCampBillDocument : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperUI objHelperUI = null;
    BillDocumenTypeBAL objBillDocumentTypeBAL = null;
    string billdocumenttypeid = "";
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
                ObjectDataSource1.TypeName = "HCBillDocumentTypeDt";
                GVDocType.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        FillBillDocumentCategory();
                        FillHCBillDocType();
                    }
                    else
                    {
                        Response.Redirect(logOutURL);
                    }
                }
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!"+ex.ToString();
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
            }
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        objBillDocumentTypeBAL = new BillDocumenTypeBAL();
        try
        {
            if (FinalValidation())
            {
                string BtnType = BtnSaveUpdate.Text.Trim();
                string entitycode = Convert.ToString(Session["entitycode"]);
                int documentcategoryid = Convert.ToInt32(DdlDocCat.SelectedItem.Value);
                string Doc = DdlDocCat.SelectedItem.Text;
                string userid = Convert.ToString(Session["userid"]);
                string docType = TxtDocType.Text.ToUpper();
                bool isValid = ExistsData(entitycode,Convert.ToString(documentcategoryid), docType);
                if (isValid)
                {
                    Lblmsg.Text = "Document Category " + Doc + " & Bill Document Type " + TxtDocType.Text + " Already Exists!!";
                    TxtDocType.Text = "";
                    BtnSaveUpdate.Text = "Save";
                }
                else
                {
                    if (TxtDocType.Text.Length >= 2)
                    {
                        if (BtnType.Equals("Save"))
                        {
                            objBillDocumentTypeBAL.SaveBillDocumentType(BtnSaveUpdate.Text, entitycode, documentcategoryid, docType, userid, billdocumenttypeid);
                        }
                        else
                        {
                            billdocumenttypeid = GVDocType.SelectedDataKey.Values[0].ToString();
                            objBillDocumentTypeBAL.SaveBillDocumentType(BtnSaveUpdate.Text, entitycode, documentcategoryid, docType, userid, billdocumenttypeid);
                        }
                        string cachkey = entitycode + "_HCBillDocumentType";
                        if (Cache[cachkey] != null)
                        {
                            Cache.Remove(cachkey);
                        }
                        Lblmsg.Text = "The Bill Category Has Been " + BtnSaveUpdate.Text + "d !!";
                        BtnSaveUpdate.Text = "Save";
                    }                    
                    FillHCBillDocType();
                    Clear();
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
        finally
        {           
            objBillDocumentTypeBAL = null;
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            Clear();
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

    protected void GVDocType_SelectedIndexChanged(object sender, EventArgs e)
    {
        billdocumenttypeid = GVDocType.SelectedDataKey.Values[0].ToString();
        objBillDocumentTypeBAL = new BillDocumenTypeBAL();
        try
        {           
            BtnSaveUpdate.Text = "Update";
            string[] str = new string[2];
            str=objBillDocumentTypeBAL.GetBillDocumentType(billdocumenttypeid);
            if (DdlDocCat.Items.FindByValue(Convert.ToString(str[0].ToString())) != null)
            {
                DdlDocCat.ClearSelection();
                DdlDocCat.Items.FindByValue(Convert.ToString(str[0].ToString())).Selected = true;
            }
            TxtDocType.Text = str[1].ToString();         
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
            objBillDocumentTypeBAL = null;
        }
    }   
    #endregion

    #region PRIVATE METHODS
    private void FillHCBillDocType()
    {
        DataTable dt = null;
        objBillDocumentTypeBAL = new BillDocumenTypeBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_HCBillDocumentType";
            if (Cache[cachkey] == null)
            {
                dt = objBillDocumentTypeBAL.FillBillDocumentType(entitycode);
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "No Item To Show !!";
            }
        }        
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objBillDocumentTypeBAL = null;
        }
    }

    public void Clear()
    {
        TxtDocType.Text = "";
        DdlDocCat.SelectedIndex = 0;
    }

    public bool FinalValidation()
    {
        if (DdlDocCat.SelectedIndex<1)
        {
            Lblmsg.Text = "Please Select Bill Document Type!!";
            return false;
        }
        else if (TxtDocType.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Document Type !!";
            return false;
        }
        else
        {
            return true;
        }
    }

    private bool CheckBillCategory(string  DocCategory, string DocType)
    {
        bool isValid = false;
        for (int i = 0; i < GVDocType.Rows.Count; i++)
        {
            if ((GVDocType.Rows[i].Cells[0].Text == DocCategory) && (GVDocType.Rows[i].Cells[1].Text == DocType))
            {
                isValid = true;
            }
        }
        return isValid;
    }

    private void FillBillDocumentCategory()
    {
        DataTable dt = null;
        objBillDocumentTypeBAL = new BillDocumenTypeBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_BillDocumentCategory";
            if (Cache[cachkey] == null)
            {
                dt = objBillDocumentTypeBAL.FillBillDocumentCategory(entitycode);
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachkey];
            DdlDocCat.DataSource = dt;
            DdlDocCat.DataBind();
            DdlDocCat.Items.Insert(0, "Select Document Category");
            DdlDocCat.SelectedIndex = 0;
        }       
        finally
        {
            if (dt != null) { dt.Dispose(); }            
        }
    }

    private bool ExistsData(string entitcode, string documentcategoryid, string doctype)
    {
        bool flag = false;
        objBillDocumentTypeBAL = new BillDocumenTypeBAL();
        try
        {
            flag = objBillDocumentTypeBAL.ExistsData(entitcode, documentcategoryid, doctype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    #endregion
}
