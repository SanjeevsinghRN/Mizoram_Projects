using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;

public partial class Payer_RoomTypeMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PayerNewAgentBAL ObjAgentBAL = new PayerNewAgentBAL();
    #endregion

    #region EVENTS METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtRoomType.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtRoomType.Attributes.Add("OnPaste", "javascript:return false;");
                    AgentTypeDetails();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        string rType = TxtRoomType.Text.Trim().ToUpper();
        try
        {
            if (rType.Length >= 2)
            {
                bool isValid = CheckData(rType);
                if (isValid)
                {
                    TxtRoomType.Text = "";
                    Lblmsg.Text = "Agent Type Already Exists!!";
                }
                else
                {
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string UserId = Convert.ToString(Session["userid"]);

                    ObjAgentBAL.SaveAgentType(entitycode, rType, UserId);
                    Lblmsg.Text = "Agent Type has been Created!!";
                    ObjAgentBAL.CreateAgentTypeMasterCache(entitycode);
                    AgentTypeDetails();
                    TxtRoomType.Text = "";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setfocus();", true);
                }
            }
            else
            {
                Lblmsg.Text = "Please Enter Valid Agent Type!!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GVRoomType_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool emailSend = false;
        GridViewRow row = grdRoomType.SelectedRow;
        string rType = Convert.ToString(row.Cells[0].Text);
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            ObjAgentBAL.DeleteAgentType(entitycode, rType);
            Lblmsg.Text = "Agent Type has been Deleted!!";
            ObjAgentBAL.CreateAgentTypeMasterCache(entitycode);
            AgentTypeDetails();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setfocus();", true);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GVRoomType_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton btn = (LinkButton)e.Row.Cells[3].Controls[0];
            string AgentType = e.Row.Cells[0].Text.Trim();
            btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the Agent Type " + AgentType + " ?');");
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void AgentTypeDetails()
    {
        string entityCode = Convert.ToString(Session["entitycode"]);
        string Cachekey = "";
        DataTable dt = null;
        try
        {
            Cachekey = entityCode + "Enable_AgenttypeMaster";
            if (Cache[Cachekey] == null)
            {
                ObjAgentBAL.CreateAgentTypeMasterCache(entityCode);
            }
            string iscompenable = Convert.ToString(Cache[Cachekey]);
            if (iscompenable == "Y")
            {
                Cachekey = entityCode + "_AgenttypeMaster";
                if (Cache[Cachekey] == null)
                {
                    ObjAgentBAL.CreateAgentTypeMasterCache(entityCode);
                }
                dt = (DataTable)Cache[Cachekey];
                grdRoomType.DataSource = dt;
                grdRoomType.DataBind();
            }
            else
            {
                grdRoomType.DataSource = null;
                grdRoomType.DataBind();
                Lblmsg.Text = "There is no Item to Show!!";

            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private bool CheckData(string txtValue)
    {
        bool isValid = false;
        for (int i = 0; i < grdRoomType.Rows.Count; i++)
        {
            if (grdRoomType.Rows[i].Cells[0].Text == txtValue)
            {
                isValid = true;
            }
        }
        return isValid;
    }
    #endregion
}
