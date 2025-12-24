using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class HealthsprintAdmin_RoleAppLimit : System.Web.UI.Page
{
    #region private fields
    UpdateLockTimeBAL LockBAL = null;
    NewEntityBAL EntityBAL = new NewEntityBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region Event methods
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {

                LblMsg.Text = "";
                TxtPreauth.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtPreauth.Attributes.Add("Onpaste", "javascript:return false;");
                TxtClaim.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtClaim.Attributes.Add("Onpaste", "javascript:return false;");
                if (!IsPostBack)
                {
                    DataTable EntitynameDT = new DataTable();
                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = EntityBAL.GetALLTPA();
                    }
                    EntitynameDT = (DataTable)Application["AllTPA"];
                    if (EntitynameDT != null)
                    {
                        if (EntitynameDT.Rows.Count > 0)
                        {
                            DdlEntity.DataSource = EntitynameDT;
                            DdlEntity.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);
                            DdlEntity.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                            DdlEntity.DataBind();
                        }
                    }
                    DdlEntity.Items.Insert(0, "Select");
                    DdlEntity.Items[0].Value = "0";
                    string userRole = Session["userRole"].ToString();

                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {

                    }
                    else if (userRole.Contains("Hospital Power User") || userRole.Equals("Master Viewer"))
                    {
                        if (userRole.Contains("Viewer"))
                        {
                            BtnAddUpdate.Visible = false;
                        }
                        string entitycode = Session["entitycode"].ToString();
                        if (DdlEntity.Items.FindByValue(entitycode) != null)
                        {
                            DdlEntity.ClearSelection();
                            DdlEntity.Items.FindByValue(entitycode).Selected = true;
                            DdlEntity.Enabled = false;
                            FillLockTime();
                        }
                        else
                        {
                            Response.Redirect(logoutUrl);
                        }

                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }

    }
    
    protected void DdlEntity_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlEntity.SelectedIndex > 0)
            {
                FillLockTime();
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }

    }

    protected void BtnAddUpdate_OnClick(object sender, EventArgs e)
    {
        LockBAL = new UpdateLockTimeBAL();
        DataTable dt = null;
        string updatequery = "";
        string[] strArr = new string[2];
        if (FinalValidation())
        {
            try
            {
                string entitycode = DdlEntity.SelectedValue;
                strArr =LockBAL.GetLoadLockTime(entitycode);
                string preauth = TxtPreauth.Text.Trim();
                string claims = TxtClaim.Text.Trim();

                if (strArr[0] != null) //if (strArr.Length > 0)
                {
                    LockBAL.SaveLockTime(preauth, claims, entitycode, "Update");
                }
                else
                {
                    LockBAL.SaveLockTime(preauth, claims, entitycode, "Insert");
                }
                LblMsg.Text = "Lock Duration for Preauth and Claim has been Updated.";
                PreauthClaimLockCache();

            }
            catch (HttpException ex)
            {
                LblMsg.Text = "There seems to be a Network Problem.";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.ToString();
            }
            finally
            {
                LockBAL = null;
              
            }
        }
    }
    #endregion

    #region Public methods
    private void FillLockTime()
    {   
        string entitycode = DdlEntity.SelectedValue;        
        string cachkey = entitycode + "PrauthClaimLock";
        if (Cache[cachkey] == null)
        {
           PreauthClaimLockCache();
        }
        //string[] strArray = new string[2];
        //strArray = (string[])Cache[cachkey];

        //if (strArray[0] != null)
        //{
        //    TxtPreauth.Text = strArray[0].ToString();
        //    TxtClaim.Text = strArray[1].ToString();
        //}    
        
        DataTable gdt = (DataTable)Cache[cachkey];
        if (gdt.Rows.Count > 0)
        {
            TxtPreauth.Text = gdt.Rows[0]["PREAUTH"].ToString();
            TxtClaim.Text = gdt.Rows[0]["CLAIMS"].ToString();
        }
    }

    private bool FinalValidation()
    {
        bool flag = true;

        if (DdlEntity.SelectedIndex<1)
        {
            LblMsg.Text = "Please Select Entity.";
            flag = false;
        }       
        if (TxtPreauth.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter Preauth Lock Duration(in Min).";
            flag = false;
        }        
        if (TxtClaim.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter Claim Lock Duration(in Min).";
            flag = false;
        }

        int result = 0;
        if (!Int32.TryParse(TxtPreauth.Text.Trim(), out result))
        {
            LblMsg.Text = "Please Enter Preauth Lock Duration in Numbers.";
            flag = false;
        }
        if (!Int32.TryParse(TxtClaim.Text.Trim(), out result))
        {
            LblMsg.Text = "Please Enter Claim Lock Duration in Numbers.";
            flag = false;
        }
        return flag;
    }

    public void PreauthClaimLockCache()
    {
        string entitycode = DdlEntity.SelectedValue;
        LockBAL = new UpdateLockTimeBAL();
        string[] StrArr = new string[2];
        try
        {
             StrArr = LockBAL.GetLoadLockTime(entitycode);

            if (StrArr[0] == null)
            { 
                StrArr[0] = "10";
                StrArr[1] = "10";
               // dt.Rows.Add(row);
            }
            
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("PREAUTH", typeof(string)));
            dt.Columns.Add(new DataColumn("CLAIMS", typeof(string)));
            if (StrArr[0] != null)
            {
                DataRow row = dt.NewRow();
                row["PREAUTH"] = StrArr[0].ToString();
                row["CLAIMS"] = StrArr[1].ToString();
                dt.Rows.Add(row);
            }

            string cachkey = entitycode + "PrauthClaimLock";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        finally
        {
            LockBAL = null;         
        }
    }
    #endregion
}
