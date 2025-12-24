using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;

public partial class LabSync_WebFormMaster : System.Web.UI.Page
{
    //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    WebFormMasterBAL objWebFormMasterBAL = null;
    LabelTextMasterBAL objLabelTextMasterBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();

    protected void Page_Load(object sender, EventArgs e)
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

            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "WebFormMaster";
            GVCategory.DataSourceID = "ObjectDataSource1";

            LblCategory.Text = "";
            if (!IsPostBack)
            {
                TxtWebform.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event)");
                TxtWebformLocation.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event)");

                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("Power User") || userRole.Contains("Super"))
                {
                    FillGrid();
                }
                else
                {
                    Response.Redirect(logoutUrl);
                }
            }
        }
    }

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {

        if (FinalValidation())
        {
            string sql = "";
            string webForm = TxtWebform.Text.Trim().ToLower();
            string webLoc = TxtWebformLocation.Text.Trim().ToLower();
            string status = "";
            bool emailSend = false;
            bool valid = false;
            string userid= Convert.ToString(Session["userid"]);
            objLabelTextMasterBAL = new LabelTextMasterBAL();

            string Cachekey = "HSPPN_WebForms";

            if (Cache[Cachekey] == null)
            {
                //Pharmacy.CreateWebFormsCache();
                objLabelTextMasterBAL.CreateWebFormsCache();
            }

            DataTable dt = (DataTable)Cache[Cachekey];

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string wForm = Convert.ToString(dt.Rows[i].ItemArray.GetValue(1));
                string wLocation = Convert.ToString(dt.Rows[i].ItemArray.GetValue(2));
                string wId = Convert.ToString(dt.Rows[i].ItemArray.GetValue(0));

                if (hidUpdate.Value.Equals("Update"))
                {
                    if (wForm.Equals(webForm) && wLocation.Equals(webLoc) && (!wId.Equals(Convert.ToString(ViewState["WebId"]))))
                    {
                        valid = true;
                    }
                }
                else
                {
                    if (wForm.Equals(webForm) && wLocation.Equals(webLoc))
                    {
                        valid = true;
                    }
                }
                if (valid)
                {
                    LblCategory.Text = "Web Form " + webForm + " Already Exists.";
                    break;
                }
            }
            string lastValue = webLoc.Substring(webLoc.Length - 1);
            if (!lastValue.Equals("/"))
            {
                valid = true;
                LblCategory.Text = "Please Enter Last Letter / in Web Form Location.";
            }

            if (!valid)
            {
                //if (hidUpdate.Value.Equals("Save"))
                //{
                //    sql = "INSERT INTO MASTER_WEBFORM(FORMNAME,FORMLOCATION,ENTRYBY,ENTRYDT,FORMID) VALUES(?,?,?,SYSDATE,SEQ_SCHDULE_APPOINTMENT.NEXTVAL)";
                //    status = "Save";
                //}
                //else
                //{
                //    sql = "UPDATE MASTER_WEBFORM SET FORMNAME=?,FORMLOCATION=?,ENTRYBY=?,ENTRYDT=SYSDATE WHERE FORMID=?";
                //    status = "Update";
                //}

                //OleDbCommand cmd = new OleDbCommand(sql, conn);
                //cmd.Parameters.AddWithValue("@vWEBFORM", webForm);
                //cmd.Parameters.AddWithValue("@vWEBFORMLOC", webLoc);
                //cmd.Parameters.AddWithValue("@vENTRYBY", Convert.ToString(Session["userid"]));

                //if (status.Equals("Update"))
                //{
                //    string id = Convert.ToString(ViewState["WebId"]);
                //    cmd.Parameters.AddWithValue("@vWebID", id);
                //}

                try
                {
                    //conn.Open();
                    //cmd.ExecuteNonQuery();
                    objWebFormMasterBAL = new WebFormMasterBAL();
                    if (hidUpdate.Value.Equals("Save"))
                    {
                        objWebFormMasterBAL.InsertUpdateFormDetails("Save", webForm, webLoc, userid, "");
                        status = "Save";
                    }
                    else
                    {
                        string id = Convert.ToString(ViewState["WebId"]);                        
                        objWebFormMasterBAL.InsertUpdateFormDetails("Update", webForm, webLoc, userid,id);
                        status = "Update";
                    }
                    emailSend = true;
                    //cmd.Dispose();
                    //conn.Close();

                    //Pharmacy.CreateWebFormsCache();
                    objLabelTextMasterBAL.CreateWebFormsCache();
                    string CacheKey1 = "HSPPN_WebControlIds";
                    Cache.Remove(CacheKey1);

                }
                catch (Exception ex)
                {
                    LblCategory.Text = "There Seems to be an Exception. Please Inform the IT Team.";
                }
                finally
                {
                    //if (conn.State != ConnectionState.Closed)
                    //{
                    //    conn.Close();

                    //}
                    if (emailSend)
                    {
                        if (status.Equals("Save"))
                        {
                            LblCategory.Text = "Web Form " + webForm + " has been Added.";
                        }
                        else if (status.Equals("Update"))
                        {
                            LblCategory.Text = "Web Form " + webForm + " has been Updated.";
                            BtnUpdate.Text = "Save";
                            hidUpdate.Value = "Save";
                        }
                        FillGrid();
                        TxtWebform.Text = "";
                        TxtWebformLocation.Text = "";
                    }
                }
            }
        }
    }

    private bool FinalValidation()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = "";
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (TxtWebform.Text.Length < 2)
        {
            LblCategory.Text = "Please Enter Web Form Name.";
            return false;
        }
        else if (TxtWebform.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtWebform.Text.Trim()))
        {
            LblCategory.Text = specialCharError + " in Web Form Name.";
            return false;
        }
        else if (TxtWebformLocation.Text.Length < 2)
        {
            LblCategory.Text = "Please Enter Web Form Location";
            return false;
        }
        else if (TxtWebformLocation.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtWebformLocation.Text.Trim()))
        {
            LblCategory.Text = specialCharError + " in Web Form Location.";
            return false;
        }
        else
        {
            return true;
        }

    }

    protected void GVCategory_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string Cachekey = "HSPPN_WebForms";
        objLabelTextMasterBAL = new LabelTextMasterBAL();
        if (Cache[Cachekey] == null)
        {
            //Pharmacy.CreateWebFormsCache();
            objLabelTextMasterBAL.CreateWebFormsCache();
        }

        DataTable dt = (DataTable)Cache[Cachekey];
       // GVCategory.DataSource = dt;
        GVCategory.PageIndex = e.NewPageIndex;
        //GVCategory.DataBind();
    }

    protected void GVCategory_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        TxtWebform.Text = GVCategory.SelectedRow.Cells[0].Text.Replace("&nbsp;", "");
        TxtWebformLocation.Text = GVCategory.SelectedRow.Cells[1].Text.Replace("&nbsp;", "");
        ViewState["WebId"] = GVCategory.SelectedDataKey.Values[0];
        BtnUpdate.Text = "Update";
        hidUpdate.Value = "Update";
    }

    private void FillGrid()
    {
        objLabelTextMasterBAL = new LabelTextMasterBAL();
        string CacheKey = "HSPPN_WebForms";
        if (Cache[CacheKey] == null)
        {
            //Pharmacy.CreateWebFormsCache();
            objLabelTextMasterBAL.CreateWebFormsCache();
        }

        DataTable dt = (DataTable)Cache[CacheKey];
        //GVCategory.DataSource = dt;
        //GVCategory.DataBind();

        if (dt.Rows.Count < 1)
        {
            LblCategory.Text = "There Is No Item To Show.";
        }

    }
}

