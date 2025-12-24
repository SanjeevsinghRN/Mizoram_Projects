using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;

public partial class HighEnd_HighEndReq_Issues : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    int cachexp = 5;
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();

    UserBAL objUserBAL = new UserBAL();
    HelperBAL ObjHelperBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    HighEndBAL objHighEndBAL = null;
    #endregion

    #region EVENT METHODS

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
                Lblmsg.Text = "";

                //ObjectDataSource1.SelectMethod = "Select";
                //ObjectDataSource1.TypeName = "BufferPolicyProduct";
                //GVPackageBuffer.DataSourceID = "ObjectDataSource1";
  
                if (!IsPostBack)
                {
                    ddlRefNoPrefix.Items.AddRange(new ReportBAL().getRefNoPrefix());
                    objMasterTypeBAL = new MasterTypeBAL();
                    string refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet("POLYN", Session["entitycode"].ToString());
                    if (ddlRefNoPrefix.Items.FindByText(refnoprefix) != null)
                    {
                        ddlRefNoPrefix.ClearSelection();
                        ddlRefNoPrefix.Items.FindByText(refnoprefix).Selected = true;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
       
    }


    protected void GVPackageBuffer_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            string userrole = Convert.ToString(Session["userRole"]).Trim();        

            string module = ddlModule.SelectedItem.Value;
            string refnoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Value : string.Empty;
            
            string refno = string.Empty;
            string userid = string.Empty;
            string hid = string.Empty;
            string procedure = string.Empty;

            if (e.CommandName == "IsEnable")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument.ToString());
                refno = GVPackageBuffer.Rows[rowIndex].Cells[0].Text.Trim();
                hid = GVPackageBuffer.Rows[rowIndex].Cells[1].Text.Trim();
                procedure = GVPackageBuffer.Rows[rowIndex].Cells[2].Text.Trim();

                bool flag = false;
                objHighEndBAL = new HighEndBAL();
                flag = objHighEndBAL.create_highendDraftFiles(module, entitycode, refno, hid, procedure);
               
                Lblmsg.Text = flag == true ? refno + " updated sucessfully" : refno + " not udpated. Please contact IT Team" ;
                btnSearch_Click(null, null);
            }
           
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        finally
        {
            objHighEndBAL = null;
        }
    }    
    #endregion


    private bool FinalValidation()
    {
        if (ddlRefNoPrefix.SelectedIndex == 0)
        {
            Lblmsg.Text = "Please Select Refno Prefix";
            return false;
        }

        //if(txtFileID.Text.Trim().Length == 0)
        //{
        //    Lblmsg.Text = "Please Enter EFTFileID";
        //    return false;
        //}

        return true;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            string userrole = Convert.ToString(Session["userRole"]).Trim();
            string userid = Convert.ToString(Session["userid"]).Trim();

            string module = ddlModule.SelectedItem.Value;          
            string refnoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Value : string.Empty;
            string refno = txtRefNo.Text.Length > 0 ? txtRefNo.Text.Trim() : string.Empty;
            string historyid = txtHistoryId.Text.Length > 0 ? txtHistoryId.Text.Trim() : string.Empty;

            if (FinalValidation())
            {

                objHighEndBAL = new HighEndBAL();
                DataTable dt = new DataTable();
                dt = objHighEndBAL.get_highEndNoFiles(module, entitycode, refnoPrefix, refno, historyid, userrole, userid);

                GVPackageBuffer.DataSource = dt;
                GVPackageBuffer.DataBind();

                if(dt.Rows.Count == 0)
                {
                    Lblmsg.Text = "There is no item to show";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        finally
        {
            objHighEndBAL = null;
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            string userrole = Convert.ToString(Session["userRole"]).Trim();
            string userid = Convert.ToString(Session["userid"]).Trim();

            string module = ddlModule.SelectedItem.Value;
            string refnoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Value : string.Empty;
            string refno = txtRefNo.Text.Length > 0 ? txtRefNo.Text.Trim() : string.Empty;
            string historyid = txtHistoryId.Text.Length > 0 ? txtHistoryId.Text.Trim() : string.Empty;

            if (txtRefNo.Text.Trim().Length == 0)
            {
                Lblmsg.Text = "Please Enter Refno";
                return;
            }

            if (txtHistoryId.Text.Trim().Length == 0)
            {
                Lblmsg.Text = "Please Enter History ID";
                return;
            }

            if (txtHistoryId.Text.Trim().Length > 0)
            {
                objHighEndBAL = new HighEndBAL();
                bool flag = objHighEndBAL.delete_highendDraft(module, entitycode, refno, historyid);

                Lblmsg.Text = flag == true ? historyid + " updated sucessfully" : historyid + " not udpated. Please contact IT Team";
                btnSearch_Click(null, null);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        finally
        {
            objHighEndBAL = null;
        }
    }
    protected void btnMove_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            string userrole = Convert.ToString(Session["userRole"]).Trim();
            string userid = Convert.ToString(Session["userid"]).Trim();

            string module = ddlModule.SelectedItem.Value;
            string refnoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Value : string.Empty;
            string refno = txtRefNo.Text.Length > 0 ? txtRefNo.Text.Trim() : string.Empty;
            string historyid = txtHistoryId_From.Text.Length > 0 ? txtHistoryId_From.Text.Trim() : string.Empty;

            if (txtRefNo.Text.Trim().Length == 0)
            {
                Lblmsg.Text = "Please Enter Refno";
                return;
            }

            if (txtHistoryId_From.Text.Trim().Length == 0)
            {
                Lblmsg.Text = "Please Enter From History ID";
                return;
            }

            if (txtHistoryId_To.Text.Trim().Length == 0)
            {
                Lblmsg.Text = "Please Enter To History ID";
                return;
            }

            if (txtHistoryId_From.Text.Trim().Length > 0 && txtHistoryId_To.Text.Trim().Length > 0)
            {
                objHighEndBAL = new HighEndBAL();
                bool flag = objHighEndBAL.move_highendDraftFiles(module, entitycode, refno, txtHistoryId_From.Text.Trim(), txtHistoryId_To.Text.Trim());

                Lblmsg.Text = flag == true ? historyid + " updated sucessfully" : historyid + " not udpated. Please contact IT Team";
                btnSearch_Click(null, null);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        finally
        {
            objHighEndBAL = null;
        }
    }
}
