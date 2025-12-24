using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for IdCardTemplateBAL
/// </summary>
public class IdCardTemplateBAL
{
    string imageVPath = ConfigurationManager.AppSettings["vPathIdCard"];

	public IdCardTemplateBAL()
	{

	}

    public IdCardTemplateBO insertData(IdCardTemplateBO objIdCardBO, string strSaveOrUpdate)
    {
        try
        {
            IdcardTemplateDAL objIdCardDAL = new IdcardTemplateDAL();
            objIdCardBO = objIdCardDAL.insertData(objIdCardBO, strSaveOrUpdate);
        }
        catch (Exception Ex)
        {
            throw  Ex;
        }
        return objIdCardBO;

    }

    public DataTable selectPolicy(IdCardTemplateBO objIdCardBO, string strQry)
    {
        DataTable dtTable = null;
        try
        {
            IdcardTemplateDAL objIdCardDAL = new IdcardTemplateDAL();
            dtTable = objIdCardDAL.selectPolicy(objIdCardBO, strQry);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable selectData(IdCardTemplateBO objIdCardBO, String strQry)
    {
        DataTable dtTable=null ;
        try
        {
            IdcardTemplateDAL objIdCardDAL = new IdcardTemplateDAL();
            dtTable = objIdCardDAL.selectData(objIdCardBO, strQry);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public void bindFiedsToTable(Table table,DataTable dtTable,  string strFont, int intFontSize, string strFontWt)
    {

        //********************   bind FieldName label to specified location and Priority **********************

        string[] strArrAllList = new string[20];
        strArrAllList = getAllLabelFieldToArray(dtTable);

        int intCellNo = 0;
        for (int intRow = 1; intRow <= 3; intRow++)
        {
            intCellNo = 0;
            for (int intColm = 1; intColm <= 3; intColm++)
            {
                for (int intCount = 0; intCount < 20; intCount++)
                {
                    intCellNo = calculateCellNo(intRow, intColm);

                    string[] strArr = new string[5];
                    strArr = strArrAllList[intCount].Split('-');
                    if (strArr[0] == "1")
                    {
                        if (strArr[1] == "1")
                        {
                            if (strArr[2] != "0" && Convert.ToInt32(strArr[2]) == intCellNo)
                            {
                                bindTextToCell(table, intRow - 1, intColm - 1, getLabelName(Convert.ToInt32(strArr[4]) - 1), strFont, Convert.ToInt32(intFontSize), strFontWt);
                            }
                        }
                    }

                }
            }

        }  

    }
    
    public void bindTextToCell(Table table, int intRow, int intColm, string strText, string strFont, int intFontSize, string strFontWt)
    {

        //********************   bind label values to specified location **********************
        try
        {
            Label lblText = new Label();
            lblText.Text = strText;
            lblText.Font.Size = intFontSize;
            if (strFontWt == "Regular")
            {
                lblText.Font.Bold = false;
                lblText.Font.Italic = false;
                lblText.Font.Underline = false;
            }
            else if (strFontWt == "Bold")
            {
                lblText.Font.Bold = true;
            }
            else if (strFontWt == "Italic")
            {
                lblText.Font.Italic = true;
            }
            else if (strFontWt == "Undeline")
            {
                lblText.Font.Underline = true;
            }
            table.Rows[intRow].Cells[intColm].Controls.Add(lblText);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void backContent(Table table, String strContent1, String strContent2, String strContent3)
    {
        //********************   bind back side table content  **********************
        if (strContent1.Trim().Length > 0)
        {
            table.Rows[1].Cells[0].Text = strContent1;
        }
        if (strContent1.Trim().Length > 0)
        {
            table.Rows[1].Cells[1].Text = strContent2;
        }
        if (strContent1.Trim().Length > 0)
        {
            table.Rows[1].Cells[2].Text = strContent3;
        }

    }

    public  void createTable(Table table, int intMaxRow, int intMaxColm, string strDesign)
    {
        //********************   create table with 3x3 **********************
        try
        {
            table.Visible = true;
            table.Rows.Clear();
            for (int iRow = 0; iRow < intMaxRow; iRow++)
            {
                TableRow Row = new TableRow();
                for (int iCol = 0; iCol < intMaxColm; iCol++)
                {
                    TableCell Cell = new TableCell();
                    if ((iRow == 0) || (iCol == 1) || (iRow == 5) || (iRow == 2))
                    {
                        Row.Cells.Add(Cell);
                    }
                    if ((iRow == 1) && (iCol == 0) || ((iRow == 1) && (iCol == 2)))
                    {
                        Row.Cells.Add(Cell);
                    }
                }
                table.Rows.Add(Row);
            }
        }
        catch (Exception Ex)
        {
            throw  Ex;
        }

    }    

    public void setTableWidthHeight(Table table, double dobWidth, double dobHeight)
    {
        //********************   set table width and height **********************
        try
        {
            //table.Width = Unit.Pixel(convetToPixel(Convert.ToDouble(dobWidth)));
            //table.Height = Unit.Pixel(convetToPixel(Convert.ToDouble(dobHeight)));

            string tablestyle = "width:" + dobWidth + "in; height:" + dobHeight + "in;";
            table.Attributes.Add("style", tablestyle);
            table.BorderColor = System.Drawing.ColorTranslator.FromHtml("#900000");
            table.BorderWidth = 2;
        }
        catch (Exception Ex)
        {
            throw  Ex;
        }
    }

    public int cellWidth(int intCellWidth, double dblWidth)
    {
            int intWidth = 0;
        try
        {
            int intTbaleWd = 0;

            intTbaleWd = Convert.ToInt32(convetToPixel(Convert.ToDouble(dblWidth)));
            intWidth = ((intTbaleWd * intCellWidth) / 100);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return intWidth;
    }

    public int columnHeight(int intCellHeight, double dblHeight)
    {
        int intHeight = 0;
        try
        {
            int intTbaleWd = 0;
            intTbaleWd = Convert.ToInt32(convetToPixel(dblHeight));
            intHeight = ((intTbaleWd * intCellHeight) / 100);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return intHeight;
    }

    public void imageBind(Table table, string strImgLoca, string imgName, Double dblHt)
    {
        try
        {
            if (strImgLoca.Trim().Length >= 1)
            {
                HtmlImage imgLog1 = new HtmlImage();
                string imageloc = ConfigurationManager.AppSettings["IDCARDTEMPLATE"] + imgName;
                if (System.IO.File.Exists(imageloc))
                {
                    imgLog1.Src = imageVPath + "/preauthfiles/IDCARDTEMPLATE/" + imgName;
                    imgLog1.Height = convetToPixel(dblHt);
                    int intLoc = checkLocationIsNull(strImgLoca);
                    switch (intLoc)
                    {
                        case 1:
                            table.Rows[0].Cells[0].Controls.Add(imgLog1);
                            break;
                        case 2:
                            table.Rows[0].Cells[1].Controls.Add(imgLog1);
                            break;
                        case 3:
                            table.Rows[0].Cells[2].Controls.Add(imgLog1);
                            break;
                        case 4:

                            table.Rows[1].Cells[0].Controls.Add(imgLog1);
                            break;
                        case 5:
                            table.Rows[1].Cells[1].Controls.Add(imgLog1);
                            break;
                        case 6:
                            table.Rows[1].Cells[2].Controls.Add(imgLog1);
                            break;
                        case 7:
                            table.Rows[2].Cells[0].Controls.Add(imgLog1);
                            break;
                        case 8:
                            table.Rows[2].Cells[1].Controls.Add(imgLog1);
                            break;
                        case 9:
                            table.Rows[2].Cells[2].Controls.Add(imgLog1);
                            break;
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void mergTableCell(Table table, string strMerge, int[] intCells, int intRow, int intColm)
    {
        try
        {
            if (strMerge.Equals("Row"))
            {
                table.Rows[intRow].Cells[intColm].ColumnSpan = intCells.Length;

                for (int i = 1; i < intCells.Length; i++)
                {
                    table.Rows[intRow].Cells[intColm + i].Visible = false;
                }
            }
            else if (strMerge.Equals("Column"))
            {
                table.Rows[intRow].Cells[intColm].RowSpan = intCells.Length;
                for (int i = 1; i < intCells.Length; i++)
                {
                    table.Rows[intRow + i].Cells[intColm].Visible = false;
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void setCellWidth(Table table, int intRowId, int intCellId, int intCellWidth)
    {
        try
        {
            int n = 3 - intCellId;
            for (int i = 0; i < n; i++)
            {
                table.Rows[intRowId].Cells[intCellId].Width = Unit.Pixel(Convert.ToInt32(intCellWidth));
                table.Rows[intRowId].Cells[intCellId].Wrap = true;
                table.Rows[intRowId + 1].Cells[intCellId].Width = Unit.Pixel(Convert.ToInt32(intCellWidth));
                table.Rows[intRowId + 1].Cells[intCellId].Wrap = true;
                table.Rows[intRowId + 2].Cells[intCellId].Width = Unit.Pixel(Convert.ToInt32(intCellWidth));
                table.Rows[intRowId + 2].Cells[intCellId].Wrap = true;
                intCellId++;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void setCellHeight(Table table, int intRowId, int intCellId, int intCellWidth)
    {
        try
        {
            int n = 3 - intRowId;
            for (int i = 0; i < n; i++)
            {
                table.Rows[intRowId].Cells[intCellId].Height = Unit.Pixel(Convert.ToInt32(intCellWidth));
                table.Rows[intRowId].Cells[intCellId].Wrap = true;
                table.Rows[intRowId].Cells[intCellId + 1].Height = Unit.Pixel(Convert.ToInt32(intCellWidth));
                table.Rows[intRowId].Cells[intCellId + 1].Wrap = true;
                table.Rows[intRowId].Cells[intCellId + 2].Height = Unit.Pixel(Convert.ToInt32(intCellWidth));
                table.Rows[intRowId].Cells[intCellId + 2].Wrap = true;
                intRowId++;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private int calculateCellNo(int intRow, int intColm)
    {

        int intCellNo = 0;
        try
        {

            intCellNo = ((intRow - 1) * 3) + intColm;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return intCellNo;
    }

    private int convetToPixel(double doubleInch)
    {
        // pixel = inches * dpi   (dpi-dots per inch)
        // Computer Display	about 1/75th of an inch	75

        double intPixel = doubleInch * 75;
        return Convert.ToInt32(intPixel);
    }

    private int checkLocationIsNull(String strValue)
    {
        int intValue = 0;
        try
        {
            if (strValue.Trim().Length > 0)
            {
                intValue = int.Parse(strValue);
            }
            else
            {
                intValue = 0;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return intValue;
    }

    public string[] getAllLabelFieldToArray(DataTable dtTable  )
    {
        String strShown = null;
        String[] strArrField = new string[20];
        strArrField[0] = dtTable.Rows[0]["MEMBERNAME"].ToString() + "-1";
        strArrField[1] = dtTable.Rows[0]["MEMBERAGE"].ToString() + "-2";
        strArrField[2] = dtTable.Rows[0]["RELATN_MAIN_MEMB"].ToString() + "-3";
        strArrField[3] = dtTable.Rows[0]["MEMBERID"].ToString() + "-4";

        strArrField[4] = dtTable.Rows[0]["POLICY_FAMILYCARDNO"].ToString() + "-5";
        strArrField[5] = dtTable.Rows[0]["HOSPITALNAME"].ToString() + "-6";
        strArrField[6] = dtTable.Rows[0]["EMPLOYEE_ID"].ToString() + "-7";
        strArrField[7] = dtTable.Rows[0]["NPS_NUMBER"].ToString() + "-8";

        strArrField[8] = dtTable.Rows[0]["EMP_GRADE"].ToString() + "-9";
        strArrField[9] = dtTable.Rows[0]["INSURANCECO"].ToString() + "-10";
        strArrField[10] = dtTable.Rows[0]["MEMBERDOB"].ToString() + "-11";
        strArrField[11] = dtTable.Rows[0]["MEMBERBLOODGROUP"].ToString() + "-12";

        strArrField[12] = dtTable.Rows[0]["FATHER_HUSBAND"].ToString() + "-13";
        strArrField[13] = dtTable.Rows[0]["POLICITY_VAL"].ToString() + "-14";
        strArrField[14] = dtTable.Rows[0]["MAIN_MEMB_NAME"].ToString() + "-15";
        strArrField[15] = dtTable.Rows[0]["MEMBERADDRESS_CITY"].ToString() + "-16";

        strArrField[16] = dtTable.Rows[0]["MEMBERMOBILE"].ToString() + "-17";
        strArrField[17] = dtTable.Rows[0]["MEMBEREMAIL"].ToString() + "-18";
        strArrField[18] = dtTable.Rows[0]["MEMBEREMERCOCTGNO"].ToString() + "-19";
        strArrField[19] = dtTable.Rows[0]["TPANAME"].ToString() + "-20";

        strArrField = labelPrioritySort(strArrField);
        return strArrField;


    }

    public  string[] labelPrioritySort(string[] strArrAllList)
    {
        string strTemp = null;
        string[] labelPriority1 = new string[5];
        string[] labelPriority2 = new string[5];
        for (int intCount = 0; intCount < strArrAllList.Length - 1; intCount++)
        {
            for (int intCount1 = 0; intCount1 < strArrAllList.Length - 1; intCount1++)
            {
                labelPriority1 = strArrAllList[intCount1].Split('-');
                labelPriority2 = strArrAllList[intCount1 + 1].Split('-');
                if (Convert.ToInt32(labelPriority1[3]) > Convert.ToInt32(labelPriority2[3]))
                {
                    strTemp = strArrAllList[intCount1].ToString();
                    strArrAllList[intCount1] = strArrAllList[intCount1 + 1].ToString();
                    strArrAllList[intCount1 + 1] = strTemp;
                }
            }
        }
        return strArrAllList;
    }

    public string getLabelName(int intLabelPosition)
    {
        ListItem[] listCell = new ListItem[20];
        listCell[0] = new ListItem("Member Name :<br/>");
        listCell[1] = new ListItem("Age/Gender :<br/>");
        listCell[2] = new ListItem("Relationship :<br/>");
        listCell[3] = new ListItem("Member ID :<br/>");

        listCell[4] = new ListItem("Policy No. :<br/>");
        listCell[5] = new ListItem("Corporate Name :<br/>");
        listCell[6] = new ListItem("Employee Id :<br/>");
        listCell[7] = new ListItem("NPS Number :<br/>");

        listCell[8] = new ListItem("Employee Grade :<br/>");
        listCell[9] = new ListItem("Insurance Co. :<br/>");
        listCell[10] = new ListItem("Date of Birth :<br/>");
        listCell[11] = new ListItem("Blood Group :<br/>");

        listCell[12] = new ListItem("Father/Husband :<br/>");
        listCell[13] = new ListItem("Policy Validity :<br/>");
        listCell[14] = new ListItem("Main Member Name :<br/>");
        listCell[15] = new ListItem("Address/City :<br/>");

        listCell[16] = new ListItem("Mobile/Telephone :<br/>");
        listCell[17] = new ListItem("Email :<br/>");
        listCell[18] = new ListItem("Emergency Contact No. :<br/>");
        listCell[19] = new ListItem("TPA Name :<br/>");

        return listCell[intLabelPosition].Text;
    }

    public Boolean selectMasterTemplate(string strMemberId, string tpacode)
    {
        Boolean memberAvailability = false;
        try
        {
            IdcardTemplateDAL objIdcardTemplateDAL = new IdcardTemplateDAL();
            memberAvailability = objIdcardTemplateDAL.selectMasterTemplate(strMemberId, tpacode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return memberAvailability;
    }
}
