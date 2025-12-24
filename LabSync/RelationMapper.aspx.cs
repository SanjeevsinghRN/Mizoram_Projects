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

public partial class LabSync_RelationMapper : System.Web.UI.Page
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
                    DdlRelation.Items.AddRange(Helper.GetRelation());
                }
                else
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
            }
        }
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        DdlRelation.ClearSelection();
        DdlRelation.Enabled = true;
        TxtMapperrelation.Text = "";
        TxtMapperrelationname.Text = "";
    }
    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        string payercode = ddlTPA.SelectedValue;
        if (ddlTPA.SelectedIndex > 0)
        {
            if (DdlRelation.SelectedIndex > 0)
            {

                string hsrelationcode = DdlRelation.SelectedValue.Trim();
                string hsrelationname = DdlRelation.SelectedItem.Text;
                string mapperrelcode = TxtMapperrelation.Text.Trim();
                string mapperrelname = TxtMapperrelationname.Text.Trim();

                string sql = "";
                OleDbCommand cmd;
                try
                {
                    if (BTNUpdate.Text.Equals("Save"))
                    {
                        sql = "INSERT INTO RELATION_MAPPER(ENTITYCODE,HSRELATIONCODE,HSRELATIONNAME,MAPPERRCODE,MAPPERRNAME) VALUES(?,?,?,?,?)";
                        cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@vpayercode", payercode);
                        cmd.Parameters.AddWithValue("@vhsrelationcode", hsrelationcode);
                        cmd.Parameters.AddWithValue("@vhsrelationname", hsrelationname);
                        cmd.Parameters.AddWithValue("@vmapperrelcode", mapperrelcode);
                        cmd.Parameters.AddWithValue("@vmapperrelname", mapperrelname);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "HS Relation:" + hsrelationname + "-" + " is Mapped to Mapper Relation Name: " + mapperrelname + " !!";
                    }
                    else
                    {
                        sql = "UPDATE RELATION_MAPPER set MAPPERRCODE=? ,MAPPERRNAME=? where  ENTITYCODE=? and HSRELATIONCODE=?  ";
                        cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@vmapperrelcode", mapperrelcode);
                        cmd.Parameters.AddWithValue("@vmapperrelname", mapperrelname);
                        cmd.Parameters.AddWithValue("@vpayercode", payercode);
                        cmd.Parameters.AddWithValue("@vhsrelationcode", hsrelationcode);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        Lblmsg.Text = "HS Relation:" + hsrelationname + "-" + " is Mapped to Mapper Relation Name:" + mapperrelname + " is Updated !!";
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
                DdlRelation.Enabled = true;
                DdlRelation.ClearSelection();
                TxtMapperrelation.Text = "";
                TxtMapperrelationname.Text = "";
               // PowerUser.XMlRelationMapping_Entity(payercode);
                FillTemplate();
            }
            else
            {
                Lblmsg.Text = "Please Select a Relation ";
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
        string hsrelation = GVrelation.SelectedRow.Cells[0].Text;
        DdlRelation.ClearSelection();
        if (DdlRelation.Items.FindByText(hsrelation) != null)
        {
            DdlRelation.Items.FindByText(hsrelation).Selected = true;
        }
        DdlRelation.Enabled = false;
        TxtMapperrelation.Text = GVrelation.SelectedRow.Cells[2].Text;
        TxtMapperrelationname.Text = GVrelation.SelectedRow.Cells[3].Text;
    }
    protected void ddlTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillTemplate();
    }
    private void FillTemplate()
    {
        if (ddlTPA.SelectedIndex > 0)
        {
            string sql = "SELECT * FROM RELATION_MAPPER where ENTITYCODE=? order by HSRELATIONNAME asc ";
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPayercode", ddlTPA.SelectedValue);
            OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
            DataTable columnDt = new DataTable();
            adpt.Fill(columnDt);
            if (columnDt.Rows.Count > 0)
            {
                GVrelation.DataSource = columnDt;
                GVrelation.DataBind();
            }
            else
            {
                GVrelation.DataSource = "";
                GVrelation.DataBind();
                Lblmsg.Text = "No Item to Show !!";
            }
        }
        else
        {
            GVrelation.DataSource = "";
            GVrelation.DataBind();
        }
    }
}
