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

public partial class LabSync_HospcodeMapper : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            Lblmsg.Text = "";
            if (!IsPostBack)
            {
                string userRole = Session["userRole"].ToString();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = Helper.GetALLTPA();
                    }
                    DataTable zonedt = (DataTable)Application["AllTPA"];
                    ddlTPA.DataSource = zonedt;
                    ddlTPA.DataTextField = Convert.ToString(zonedt.Columns[1]);
                    ddlTPA.DataValueField = Convert.ToString(zonedt.Columns[0]);
                    ddlTPA.DataBind();
                    ddlTPA.Items.Insert(0, "Select Payer");
                    ddlTPA.Items[0].Value = "0";
                    
                }
                else
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
            }
        }
    }
    private void FillHospDdl()
    {
        string entitycode = ddlTPA.SelectedValue.Trim();
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffHospDT;
        if (Cache[keyEntityCodeCahe] == null)
        {
            string selectQuery = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode='" + entitycode + "')";
            getAffHospDT = Helper.GetDataTableGiveSql(selectQuery);
            Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
        }
        getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
        DdlProvider.DataSource = getAffHospDT;
        DdlProvider.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
        DdlProvider.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
        getAffHospDT.DefaultView.Sort = Convert.ToString(getAffHospDT.Columns[1].ColumnName);
        DdlProvider.DataBind();
        DdlProvider.Items.Insert(0, "  All ");
        DdlProvider.Items[0].Value = "0";
        getAffHospDT.Dispose();
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Save";
        DdlProvider.ClearSelection();
        DdlProvider.Enabled = true;
        TxtMapperHospcode.Text = "";
        TxtMapperHospname.Text = "";
    }
    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        string payercode = ddlTPA.SelectedValue;
        if (ddlTPA.SelectedIndex > 0)
        {
            if (DdlProvider.SelectedIndex > 0)
            {

                string providercode = DdlProvider.SelectedValue.Trim();
                string providername = DdlProvider.SelectedItem.Text;
                string mappercode = TxtMapperHospcode.Text.Trim();
                string mappername = TxtMapperHospname.Text.Trim();
                string sql = "";
                OleDbCommand cmd;
                try
                {
                    if (BTNUpdate.Text.Equals("Save"))
                    {
                        sql = "INSERT INTO HOSPCODE_MAPPER(ENTITYCODE,HSHOSPCODE,HSHOSPNAME,MAPPERHOSPCODE,MAPPERHOSPNAME ) VALUES(?,?,?,?,?)";
                        cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@vpayercode", payercode);
                        cmd.Parameters.AddWithValue("@vprovidercode", providercode);
                        cmd.Parameters.AddWithValue("@vprovidername", providername);
                        cmd.Parameters.AddWithValue("@vmappercode", mappercode);
                        cmd.Parameters.AddWithValue("@vmappername", mappername);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "HS Provider Name:" + providername + "-" + " is Mapped to Mapper Hosp Name: " + mappername + " !!";
                    }
                    else
                    {
                        sql = "UPDATE HOSPCODE_MAPPER set MAPPERHOSPCODE=?,MAPPERHOSPNAME=? where ENTITYCODE=? and HSHOSPCODE=?  ";
                        cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@vmappercode", mappercode);
                        cmd.Parameters.AddWithValue("@vmappername", mappername);
                        cmd.Parameters.AddWithValue("@vpayercode", payercode);
                        cmd.Parameters.AddWithValue("@vprovidercode", providercode);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "HS Provider Name:" + providername + "-" + " is Mapped to Mapper Hosp Name: " + mappername + " is Updated !!";
                        BTNUpdate.Text = "Save";
                    }
                }
                catch (System.Exception ex)
                {
                    Lblmsg.Text = "There seems to be an exception !!";
                }
                finally
                {
                    if (conn.State != ConnectionState.Closed)
                    {
                        conn.Close();
                    }
                }
                DdlProvider.Enabled = true;
                DdlProvider.ClearSelection();
                TxtMapperHospcode.Text = "";
                TxtMapperHospname.Text = "";
               // PowerUser.XMlHospcodeMapping_Entity(payercode);
                FillTemplate();
            }
            else
            {
                Lblmsg.Text = "Please Select a Provider ";
            }
        }
        else
        {
            Lblmsg.Text = "Please Select a Payer";
        }
    }
    protected void GVExcelTemplate_SelectedIndexChanged(object sender, EventArgs e)
    {
        BTNUpdate.Text = "Update";
        string provider = GVhospital.SelectedDataKey.Value.ToString().Trim();
        string mappername = GVhospital.SelectedRow.Cells[3].Text;
        if (DdlProvider.Items.FindByValue(provider) != null)
        {
            DdlProvider.ClearSelection();
            DdlProvider.Items.FindByValue(provider).Selected = true;
        }
        DdlProvider.Enabled = false;
        TxtMapperHospcode.Text = GVhospital.SelectedRow.Cells[2].Text;
        TxtMapperHospname.Text = mappername.Replace("amp;","");
    }
    protected void ddlTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillTemplate();
    }
    private void FillTemplate()
    {
        if (ddlTPA.SelectedIndex > 0)
        {
            FillHospDdl();
            string sql = "SELECT * FROM HOSPCODE_MAPPER where ENTITYCODE=? ORDER BY HSHOSPNAME ASC ";
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPayercode", ddlTPA.SelectedValue);
            OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
            DataTable columnDt = new DataTable();
            adpt.Fill(columnDt);
            if (columnDt.Rows.Count > 0)
            {
                GVhospital.DataSource = columnDt;
                GVhospital.DataBind();
            }
            else
            {
                GVhospital.DataSource = "";
                GVhospital.DataBind();
                Lblmsg.Text = "No Item to Show !!";
            }
        }
        else
        {
            GVhospital.DataSource = "";
            GVhospital.DataBind();
        }
    }
}
