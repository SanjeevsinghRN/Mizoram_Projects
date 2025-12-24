/*
 * Author: Chandaan Balakrishna
 * Date: February 18, 2025
 * Description: ControlHelper class to disable various ASP.NET controls such as TextBox, DropDownList, Button, etc. 
 *              in the page, except for certain controls based on their ID.
 *              This class recursively disables controls, including those inside GridView and DataGrid.
 */

using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public static class ControlHelper
{
    public static void DisableControls(ControlCollection controls)
    {
        foreach (Control c in controls)
        {
            if (c is CheckBox && ((CheckBox)c).ID == "chkSubmitToSVC")
            {
                continue;
            }
            if (c is Button && ((Button)c).ID == "BtnValidate")
            {
                continue;
            }
            if (c is Button && ((Button)c).ID == "TxtTDS_Update")
            {
                continue;
            }
            if (c is DropDownList && ((DropDownList)c).ID == "DdlVerifierStatus")
            {
                continue;
            }
            if (c is TextBox && ((TextBox)c).ID == "TxtStage7Remarks")
            {
                continue;
            }
            if (c is TextBox)
            {
                ((TextBox)c).Enabled = false;
            }
            else if (c is DropDownList)
            {
                ((DropDownList)c).Enabled = false;
            }
            else if (c is CheckBox)
            {
                ((CheckBox)c).Enabled = false;
            }
            else if (c is RadioButtonList)
            {
                ((RadioButtonList)c).Enabled = false;
            }
            else if (c is Button)
            {
                ((Button)c).Visible = false;
            }
            else if (c is CheckBoxList)
            {
                ((CheckBoxList)c).Enabled = false;
            }
            else if (c is RadioButton)
            {
                ((RadioButton)c).Enabled = false;
            }
            else if (c is ListBox)
            {
                ((ListBox)c).Enabled = false;
            }
            // Disable ASP.NET FileUpload controls
            else if (c is FileUpload)
            {
                ((FileUpload)c).Enabled = false;
            }
            // Disable ASP.NET Calendar controls (used for date selection)
            else if (c is Calendar)
            {
                ((Calendar)c).Enabled = false;
            }
            // Disable HTML input file controls (if any)
            else if (c is HtmlInputFile)
            {
                ((HtmlInputFile)c).Disabled = true;
            }
            else if (c is HtmlInputText)
            {
                ((HtmlInputText)c).Disabled = true;
            }
            else if (c is HtmlInputButton) // <== Delete button
            {
                ((HtmlInputButton)c).Visible = false;
            }
            else if (c is GridView)  // Handle GridView by iterating its rows
            {
                GridView gv = (GridView)c;
                foreach (GridViewRow row in gv.Rows)
                {
                    DisableControls(row.Controls);
                }
            }
            else if (c is DataGrid)  // Handle DataGrid similarly
            {
                DataGrid dg = (DataGrid)c;
                foreach (DataGridItem item in dg.Items)
                {
                    DisableControls(item.Controls);
                }
            }
            else if (c.HasControls()) // Recursively disable nested controls
            {
                DisableControls(c.Controls);
            }
        }
    }

    //bhavya
    public static void EnableControls(ControlCollection controls)
    {
        foreach (Control c in controls)
        {
            if (c is CheckBox && ((CheckBox)c).ID == "chkSubmitToSVC")
            {
                continue;
            }
            if (c is Button && ((Button)c).ID == "BtnValidate")
            {
                continue;
            }
            if (c is Button && ((Button)c).ID == "TxtTDS_Update")
            {
                continue;
            }
            if (c is DropDownList && ((DropDownList)c).ID == "Ddlproviderstatus")
            {
                continue;
            }
            if (c is TextBox && ((TextBox)c).ID == "TxtStage7ProviderRemarks")
            {
                continue;
            }
            if (c is TextBox)
            {
                ((TextBox)c).Enabled = true;
            }
            else if (c is DropDownList)
            {
                ((DropDownList)c).Enabled = true;
            }
            else if (c is CheckBox)
            {
                ((CheckBox)c).Enabled = true;
            }
            else if (c is RadioButtonList)
            {
                ((RadioButtonList)c).Enabled = true;
            }
            else if (c is Button)
            {
                ((Button)c).Visible = true;
            }
            else if (c is CheckBoxList)
            {
                ((CheckBoxList)c).Enabled = true;
            }
            else if (c is RadioButton)
            {
                ((RadioButton)c).Enabled = true;
            }
            else if (c is ListBox)
            {
                ((ListBox)c).Enabled = true;
            }
            else if (c is FileUpload)
            {
                ((FileUpload)c).Enabled = true;
            }
            else if (c is Calendar)
            {
                ((Calendar)c).Enabled = true;
            }
            else if (c is HtmlInputFile)
            {
                ((HtmlInputFile)c).Disabled = false;
            }
            else if (c is HtmlInputText)
            {
                ((HtmlInputText)c).Disabled = false;
            }
            else if (c is GridView)
            {
                GridView gv = (GridView)c;
                foreach (GridViewRow row in gv.Rows)
                {
                    DisableControls(row.Controls);
                }
            }
            else if (c is DataGrid)
            {
                DataGrid dg = (DataGrid)c;
                foreach (DataGridItem item in dg.Items)
                {
                    DisableControls(item.Controls);
                }
            }
            else if (c.HasControls())
            {
                DisableControls(c.Controls);
            }
        }
    }



    public static void DisablegridControls(ControlCollection controls)
    {
        foreach (Control c in controls)
        {
            if (c is CheckBox && ((CheckBox)c).ID == "chkSubmitToSVC")
            {
                continue;
            }
            if (c is Button && ((Button)c).ID == "BtnValidate")
            {
                continue;
            }
            if (c is Button && ((Button)c).ID == "TxtTDS_Update")
            {
                continue;
            }
            if (c is DropDownList && ((DropDownList)c).ID == "DdlVerifierStatus")
            {
                continue;
            }
            if (c is TextBox && ((TextBox)c).ID == "TxtStage7Remarks")
            {
                continue;
            }
            if (c is TextBox)
            {
                ((TextBox)c).Enabled = false;
            }
            else if (c is DropDownList)
            {
                ((DropDownList)c).Enabled = false;
            }
            else if (c is CheckBox)
            {
                ((CheckBox)c).Enabled = false;
            }
            else if (c is RadioButtonList)
            {
                ((RadioButtonList)c).Enabled = false;
            }
            else if (c is Button)
            {
                ((Button)c).Visible = false;
            }
            else if (c is CheckBoxList)
            {
                ((CheckBoxList)c).Enabled = false;
            }
            else if (c is RadioButton)
            {
                ((RadioButton)c).Enabled = false;
            }
            else if (c is ListBox)
            {
                ((ListBox)c).Enabled = false;
            }
            // Disable ASP.NET FileUpload controls
            else if (c is FileUpload)
            {
                ((FileUpload)c).Enabled = false;
            }
            // Disable ASP.NET Calendar controls (used for date selection)
            else if (c is Calendar)
            {
                ((Calendar)c).Enabled = false;
            }
            // Disable HTML input file controls (if any)
            else if (c is HtmlInputFile)
            {
                ((HtmlInputFile)c).Disabled = true;
            }
            else if (c is HtmlInputText)
            {
                ((HtmlInputText)c).Disabled = true;
            }
            else if (c is HtmlInputButton) // <== Delete button
            {
                ((HtmlInputButton)c).Visible = false;
            }
            else if (c is GridView)  // Handle GridView by iterating its rows
            {
                GridView gv = (GridView)c;
                foreach (GridViewRow row in gv.Rows)
                {
                    DisableControls(row.Controls);
                }
            }
            else if (c is DataGrid)  // Handle DataGrid similarly
            {
                DataGrid dg = (DataGrid)c;
                foreach (DataGridItem item in dg.Items)
                {
                    DisableControls(item.Controls);
                }
            }
            else if (c.HasControls()) // Recursively disable nested controls
            {
                DisableControls(c.Controls);
            }
            else if (c is LinkButton)
            {
                ((LinkButton)c).Visible = false;
            }
        }
    }
    public static void DisableGridViewControls(GridView gridView)
    {
        foreach (GridViewRow row in gridView.Rows)
        {
            DisablegridControls(row.Controls);
        }

        if (gridView.FooterRow != null)
        {
            DisablegridControls(gridView.FooterRow.Controls);
        }

        if (gridView.HeaderRow != null)
        {
            DisablegridControls(gridView.HeaderRow.Controls);
        }
    }

}
