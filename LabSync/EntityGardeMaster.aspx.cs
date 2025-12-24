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

public partial class LabSync_EntityGardeMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    EntityGradeMasterBAL objEntityGradeMasterBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string entitytype = DDLEntitytype.SelectedValue.ToString();
        string entitycode = Session["entitycode"].ToString();       
       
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
                ObjectDataSource1.TypeName = "EntityGradeMasterDt";
                gvdoctype.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    loadEntityttype();
                    FillBillCategoryGrid();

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
        objEntityGradeMasterBAL = new EntityGradeMasterBAL();
              try
        {
            if (FinalValidation())
            {
                string BtnType = btnsaveupdate.Text.Trim();
                string entitycode = Convert.ToString(Session["entitycode"]);
                string Entitytype = DDLEntitytype.SelectedItem.Text;
                string Grade =txtGrade.Text.ToUpper().Trim();;
                string userid = Convert.ToString(Session["userid"]);              
                bool isValid = ExistsData(Entitytype,Grade,entitycode);
                double  GRADEMASTERID=0;
                if (isValid)
                {
                    lblmsg.Text = "Entitytype " + Entitytype + " & Grade " + Grade + " Already Exists!!";
                    txtGrade.Text = "";
                }
                else
                {
                  
                        if (BtnType.Equals("Save"))
                        {
                            objEntityGradeMasterBAL.SaveGradeMaster(BtnType,entitycode,GRADEMASTERID,Entitytype,Grade,userid);
                        }
                        else
                        {
                            GRADEMASTERID = Convert.ToDouble(gvdoctype.SelectedDataKey.Values[0]);
                            objEntityGradeMasterBAL.SaveGradeMaster(BtnType, entitycode, GRADEMASTERID, Entitytype, Grade, userid);
                        }

                        lblmsg.Text = "The Entitytype Grade Has Been " + btnsaveupdate.Text + "d !!";
                        btnsaveupdate.Text = "Save";                   
                }
                string cachkey1 = entitycode + "_EntityGradeMaster";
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
            objEntityGradeMasterBAL = null;
        }
    }

    protected void btnclear_click(object sender, EventArgs e)
    {
        Clear();
    }

    protected void gvdoctype_SelectedIndexChanged(object sender, EventArgs e)
    {
       double GRADEMASTERID =Convert.ToDouble(gvdoctype.SelectedDataKey.Values[0].ToString());
       objEntityGradeMasterBAL = new EntityGradeMasterBAL();
        try
        {
            btnsaveupdate.Text = "Update";
            string[] str = new string[2];
            str = objEntityGradeMasterBAL.GetEntityGrade(GRADEMASTERID);
            loadEntityttype();
            if (DDLEntitytype.Items.FindByText(Convert.ToString(str[0].ToString())) != null)
            {
                DDLEntitytype.ClearSelection();
                DDLEntitytype.Items.FindByText(Convert.ToString(str[0].ToString())).Selected = true;
            }
            txtGrade.Text = str[1].ToString();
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
            objEntityGradeMasterBAL = null;
        }
    }
    #endregion

    #region PRIVATE METHODS
    private bool FinalValidation()
    {
        if (DDLEntitytype.SelectedIndex < 1)
        {
            lblmsg.Text = "Please Select Entity Type!!";
            return false;
        }
        else if (txtGrade.Text.Trim().Length < 1)
        {
            lblmsg.Text = "Please Enter Grade !!";
            return false;
        }
        else
        {
            return true;
        }
    }

    private bool ExistsData(string Entitytype,string Grade,string entitycode)
    {
        bool flag = false;
        objEntityGradeMasterBAL = new EntityGradeMasterBAL(); 
        try
        {
            flag = objEntityGradeMasterBAL.GrademasterExists(Entitytype, Grade, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    private void FillBillCategoryGrid()
    {
        DataTable dt = null;
        objEntityGradeMasterBAL = new EntityGradeMasterBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_EntityGradeMaster";
            if (Cache[cachkey] == null)
            {
                dt = objEntityGradeMasterBAL.FillGrademasterGrid(entitycode);
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count == 0)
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
        txtGrade.Text = "";
        DDLEntitytype.SelectedIndex = 0;
    }

    private void loadEntityttype()
    {
       
        DataTable hospDT = null;
        if (Application["EntityNames"] == null)
        {
            Application["EntityNames"] = new ManageAffBAL().GetEntityNames();
        }
        hospDT = (DataTable)Application["EntityNames"];
        DDLEntitytype.DataSource = hospDT;
        DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
        DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
        DDLEntitytype.DataBind();

        DDLEntitytype.Items.Insert(0, "Select");
        DDLEntitytype.Items[0].Value = "0";
    }
    #endregion
}
