using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
using System.Net;
using System.Net.Mail;
using System.Web.Services;
using System.Globalization;
using System.Collections;
using Encrypt;
using System.Net.Mime;
public class HRM
{
    public HRM()
    {

    }

    public static string EncryptPassword(string password)
    {
        FE_Symmetric encryptedPasswordObject = new FE_Symmetric();
        string key = password;
        string inputPassword = password;
        string encryptedPassword = encryptedPasswordObject.EncryptData(key, inputPassword);
        return encryptedPassword;
    }

    public static ListItem[] GetBranchZone()
    {
        ListItem[] Zone = new ListItem[11];
        Zone[0] = new ListItem("Select Branch Zone", "0");
        Zone[1] = new ListItem("BANGALORE");
        Zone[2] = new ListItem("CHENNAI");
        Zone[3] = new ListItem("COCHIN");
        Zone[4] = new ListItem("COIMBATORE");
        Zone[5] = new ListItem("HYDERABAD");
        Zone[6] = new ListItem("KOLKATA");
        Zone[7] = new ListItem("MANGALORE");
        Zone[8] = new ListItem("MUMBAI");
        Zone[9] = new ListItem("NCR/DELHI");
        Zone[10] = new ListItem("PUNE");

        return Zone;
    }

    public static ListItem[] GetBranchType()
    {
        ListItem[] BranchType = new ListItem[3];
        BranchType[0] = new ListItem("Local Office");
        BranchType[1] = new ListItem("Head Office");
        BranchType[2] = new ListItem("Zonal Office");

        return BranchType;
    }
    public static ListItem[] GetLetterType()
    {
        ListItem[] LetterType = new ListItem[8];
        LetterType[0] = new ListItem("Select Letter", "0");
        LetterType[1] = new ListItem("Appointment Letter");
        LetterType[2] = new ListItem("Demotion Letter");
        LetterType[3] = new ListItem("Offer Letter");
        LetterType[4] = new ListItem("Probation Confirmation Letter");
        LetterType[5] = new ListItem("Promotion letter");
        LetterType[6] = new ListItem("Termination Letter");
        LetterType[7] = new ListItem("Transfer Letter");
        return LetterType;
    }
    public static ListItem[] GetLeaveStatus()
    {
        ListItem[] LeaveStatus = new ListItem[6];
        LeaveStatus[0] = new ListItem("Pending Approval", "0");
        LeaveStatus[1] = new ListItem("Approved");
        LeaveStatus[2] = new ListItem("Cancelled");      
        LeaveStatus[3] = new ListItem("Rejected");
        LeaveStatus[4] = new ListItem("Taken");
        LeaveStatus[5] = new ListItem("Taken without Approval");
        return LeaveStatus;
    }
    public static ListItem[] GetLeaveType()
    {
        ListItem[] LeaveType = new ListItem[9];
        LeaveType[0] = new ListItem("Select Leave Type", "0");
        LeaveType[1] = new ListItem("Casual Leave");
        LeaveType[2] = new ListItem("Compensatory Off");        
        LeaveType[3] = new ListItem("Earned Leave");
        LeaveType[4] = new ListItem("Maternity Leave");
        LeaveType[5] = new ListItem("Medical Leave");
        LeaveType[6] = new ListItem("Paternity Leave");
        LeaveType[7] = new ListItem("Sabbatical Leave");
        LeaveType[8] = new ListItem("Unpaid Leave");

        return LeaveType;
    }
    public static void EmailGenerator(string sentas, string smtphost, int smtpport, string smtpuser, string smtppasswd, string to, string cc, string subject, string message)
    {
        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(sentas);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;
       
        SmtpClient smtp = new SmtpClient(smtphost, smtpport);
        smtp.Credentials = new NetworkCredential(smtpuser, smtppasswd);
        smtp.EnableSsl = true;
        try
        {
            smtp.Send(mail);
        }
        finally
        {

        }
        
    }

    public static ListItem[] GetGeneralDept()
    {
        ListItem[] Dept = new ListItem[23];
        Dept[0] = new ListItem("Select Department", "0");
        Dept[1] = new ListItem("Accounts & Finance","1");
        Dept[2] = new ListItem("Customer Relations", "2");
        Dept[3] = new ListItem("Customer Technical Support", "3");
        Dept[4] = new ListItem("General Administration", "4");
        Dept[5] = new ListItem("House Keeping", "5");
        Dept[6] = new ListItem("Human Resource & Recruitment", "6");
        Dept[7] = new ListItem("Investor Relations", "7");
        Dept[8] = new ListItem("IT Administration", "8");
        Dept[9] = new ListItem("Legal", "9");
        Dept[10] = new ListItem("Marketing & Corporate Relations", "10");
        Dept[11] = new ListItem("Operations", "11");
        Dept[12] = new ListItem("Production/Engineering", "12");
        Dept[13] = new ListItem("Purchase, Supply-Chain", "13");
        Dept[14] = new ListItem("Research & Development", "14");
        Dept[15] = new ListItem("Sales & Business Development", "15");
        Dept[16] = new ListItem("Technology Hardware Development", "16");
        Dept[17] = new ListItem("Technology Software Development", "17");
        Dept[18] = new ListItem("Press Relations", "18");
        Dept[19] = new ListItem("Technical Maintenance", "19");
        Dept[20] = new ListItem("Insurance Operations", "20");
        Dept[21] = new ListItem("Top Management", "21"); 
		Dept[22] = new ListItem("Medical Services", "22");  		

        return Dept;
    }

    public static ListItem[] GetJobRole(string value)
    {
        switch (value)
        {
            case "1":
                return HRM.JobRoles_1();
                break;
            case "2":
                return HRM.JobRoles_2();
                break;
            case "3":
                return HRM.JobRoles_3();
                break;
            case "4":
                return HRM.JobRoles_4();
                break;
            case "5":
                return HRM.JobRoles_5();
                break;
            case "6":
                return HRM.JobRoles_6();
                break;
            case "7":
                return HRM.JobRoles_7();
                break;
            case "8":
                return HRM.JobRoles_8();
                break;
            case "9":
                return HRM.JobRoles_9();
                break;

            case "10":
                return HRM.JobRoles_10();
                break;
            case "11":
                return HRM.JobRoles_11();
                break;
            case "12":
                return HRM.JobRoles_12();
                break;
            case "13":
                return HRM.JobRoles_13();
                break;
            case "14":
                return HRM.JobRoles_14();
                break;
            case "15":
                return HRM.JobRoles_15();
                break;
            case "16":
                return HRM.JobRoles_16();
                break;

            case "17":
                return HRM.JobRoles_17();
                break;
            case "18":
                return HRM.JobRoles_18();
                break;
            case "19":
                return HRM.JobRoles_19();
                break;
            case "20":
                return HRM.JobRoles_20();
                break;
            case "21":
                return HRM.JobRoles_21();
                break;
            case "22":
                return HRM.JobRoles_22();
                break;
            default:                
                return HRM.GetDefaultJobRoles();
                break;
        }
    }

    public static ListItem[] JobRoles_1()
    {
        ListItem[] Role = new ListItem[14];
        Role[0] = new ListItem("Accounts Exec./Accountant");
        Role[1] = new ListItem("Accounts Manager");
        Role[2] = new ListItem("Chartered Accountant");
        Role[3] = new ListItem("Cost Accountant");
        Role[4] = new ListItem("Financial Accountant");
        Role[5] = new ListItem("ICWA");
        Role[6] = new ListItem("Taxation(Direct) Manager");
        Role[7] = new ListItem("Taxation(Indirect) Manager");
        Role[8] = new ListItem("Credit / Control Executive");
        Role[9] = new ListItem("Credit / Control Manager");
        Role[10] = new ListItem("Finance / Budgeting Manager");
        Role[11] = new ListItem("Finance Exec");
        Role[12] = new ListItem("Financial Analyst");
        Role[13] = new ListItem("Investor Relationship-Exec./ Manager");
        return Role;
    }
    public static ListItem[] JobRoles_2()
    {
        ListItem[] Role = new ListItem[4];
        Role[0] = new ListItem("Customer Relations Manager");
        Role[1] = new ListItem("PR Manager");
        Role[2] = new ListItem("PR Executive");
        Role[3] = new ListItem("Senior PR  Manager");
        return Role;
    }   
    public static ListItem[] JobRoles_3()
    {
        ListItem[] Role = new ListItem[3];
        Role[0] = new ListItem("Customer Support Engineer");
        Role[1] = new ListItem("GM-Tech. Support");
        Role[2] = new ListItem("Technical Support Manager");
        return Role;
    }
    public static ListItem[] JobRoles_4()
    {
        ListItem[] Role = new ListItem[3];
        Role[0] = new ListItem("Office Admin");
        Role[1] = new ListItem("General Administrator");
        Role[2] = new ListItem("Senior Office Admin");
        return Role;
    }
     public static ListItem[] JobRoles_5()
    {
        ListItem[] Role = new ListItem[4];

        Role[0] = new ListItem("Office Boy");
        Role[1] = new ListItem("Ward Boy");
        Role[2] = new ListItem("Cleaner");
        Role[3] = new ListItem("House keeping Incharge");           

        return Role;
    }

    public static ListItem[] JobRoles_6()
    {
        ListItem[] Role = new ListItem[24];
        Role[0] = new ListItem("HR Admin");
        Role[1] = new ListItem("Executive Secretary");
        Role[2] = new ListItem("Senior HR Manager");
        Role[3] = new ListItem("Trainee-HR");  
        Role[4] = new ListItem("HR Executive");
        Role[5] = new ListItem("HR Manager");
        Role[6] = new ListItem("Industrial Relations/Personnel Manager");
        Role[7] = new ListItem("Management Trainee");
        Role[8] = new ListItem("Assistant HR Manager");
        Role[9] = new ListItem("External Consultant");
        Role[10] = new ListItem("Payroll/Compensation - Manager");
        Role[11] = new ListItem("Payroll/Compensation Executive");
        Role[12] = new ListItem("Receptionist/ Front Office Executive");
        Role[13] = new ListItem("Recruitment Manager");
        Role[14] = new ListItem("Training & Development - Head");
        Role[15] = new ListItem("Training & Development Executive");
        Role[16] = new ListItem("HR - Head");
        Role[17] = new ListItem("AVP - HR");
        Role[18] = new ListItem("VP - HR");
        Role[19] = new ListItem("GM - HR");
        Role[20] = new ListItem("Senior HR Executive");
        Role[21] = new ListItem("Assistant HR Executive");
        Role[22] = new ListItem("Recruitment Executive");
        Role[23] = new ListItem("Senior Recruitment Manager");
        return Role;
    }
    public static ListItem[] JobRoles_7()
    {
        ListItem[] Role = new ListItem[4];
        Role[0] = new ListItem("Investor Relations Manager");
        Role[1] = new ListItem("Investor PR Manager");
        Role[2] = new ListItem("Investor PR Executive");
        Role[3] = new ListItem("Senior Investor PR  Manager");
        return Role;
    }   
    public static ListItem[] JobRoles_8()
    {
        ListItem[] Role = new ListItem[14];
        Role[0] = new ListItem("Database Administrator (DBA) -IT");
        Role[1] = new ListItem("Database Manager -IT");
        Role[2] = new ListItem("ERP, CRM - Functional Consultant -IT");
        Role[3] = new ListItem("ERP, CRM - Technical Consultant -IT");
        Role[4] = new ListItem("IT Manager");
        Role[5] = new ListItem("Network Administrator");
        Role[6] = new ListItem("Manager EDP");
        Role[7] = new ListItem("Quality Assurance -IT Manager");
        Role[8] = new ListItem("Software Test Engineer");
        Role[9] = new ListItem("System Administrator");
        Role[10] = new ListItem("System Analyst/ Tech Architect -IT");
        Role[11] = new ListItem("Team Leader/ Technical Leader -IT");
        Role[12] = new ListItem("Technical Support Engineer");
        Role[13] = new ListItem("Web Master/ Web Site Manager");

        return Role;
    }

    public static ListItem[] JobRoles_9()
    {
        ListItem[] Role = new ListItem[13];

        Role[0] = new ListItem("Company Secretary");
        Role[1] = new ListItem("Trainee -Legal");
        Role[2] = new ListItem("Law Officer");
        Role[3] = new ListItem("Project Leader");
        Role[4] = new ListItem("Lawyer/ Attorney");
        Role[5] = new ListItem("Legal Advisor");
        Role[6] = new ListItem("Legal Assistant");
        Role[7] = new ListItem("Legal Consultant/ Solicitor");
        Role[8] = new ListItem("Legal Editor");
        Role[9] = new ListItem("Legal Head");
        Role[10] = new ListItem("Legal Services - Manager");
        Role[11] = new ListItem("Private Practitioner / Lawyer");
        Role[12] = new ListItem("Proof Reader (Law)");

        return Role;
    }

    public static ListItem[] JobRoles_10()
    {
        ListItem[] Role = new ListItem[29];
        
        Role[0] = new ListItem("Account Manager - Direct Marketing");
        Role[1] = new ListItem("Brand Manager");
        Role[2] = new ListItem("Business Analyst");
        Role[3] = new ListItem("Business Consultant");
        Role[4] = new ListItem("Corporate Communications Manager");
        Role[5] = new ListItem("Corporate Communications Executive");       
        Role[6] = new ListItem("Direct Marketing - Executive");
        Role[7] = new ListItem("Direct Marketing - Manager");
        Role[8] = new ListItem("Events/ Promotions Manager");
        Role[9] = new ListItem("Executive - Internet Marketing");
        Role[10] = new ListItem("GM-Marketing");
        Role[11] = new ListItem("GM-Business Alliances ");
        Role[12] = new ListItem("Market Research - Executive");
        Role[13] = new ListItem("Market Research - Manager");
        Role[14] = new ListItem("Marketing Manager");    
        Role[15] = new ListItem("Trainee -Marketing");
        Role[16] = new ListItem("Market Research Executive");
        Role[17] = new ListItem("Market Research Manager");
        Role[18] = new ListItem("Media Buying - Manager/ Executive");
        Role[19] = new ListItem("Media Planning - Manager/ Executive");
        Role[20] = new ListItem("Other Advertising/ PR/ MR/DM");
        Role[21] = new ListItem("External Consultant");
        Role[22] = new ListItem("Product Manager/ Product Head");
        Role[23] = new ListItem("Public Relations - Executive");
        Role[24] = new ListItem("Telesales/Telemarketing Executive");
        Role[25] = new ListItem("Trainee - Business Development");
        Role[26] = new ListItem("VP-Marketing");
        Role[27] = new ListItem("VP-Business Alliances ");
        Role[28] = new ListItem("Other Marketing");
        return Role;
    }
    public static ListItem[] JobRoles_11()
    {
        ListItem[] Role = new ListItem[19];

        Role[0] = new ListItem("Operations -Head");
        Role[1] = new ListItem("Operations -GM");
        Role[2] = new ListItem("Operations Manager");
        Role[3] = new ListItem("Assistant Operations Manager");
        Role[4] = new ListItem("Senior Operations Manager");
        Role[5] = new ListItem("Operations -VP");
        Role[6] = new ListItem("Project Manager-Ops");
        Role[7] = new ListItem("Asst. Project Manager-Ops");
        Role[8] = new ListItem("Senior Project Manager-Ops");
        Role[9] = new ListItem("Asst. Manager-Ops");
        Role[10] = new ListItem("Manager-Ops");
        Role[11] = new ListItem("RCM-Asst. Manager");
        Role[12] = new ListItem("RCM-Executive");
        Role[13] = new ListItem("RCM-Manager");
        Role[14] = new ListItem("RCM-Senior Executive");
        Role[15] = new ListItem("Asst. Manager-Implementation");
        Role[16] = new ListItem("Senior Manager-Implementation");
        Role[17] = new ListItem("Manager-Implementation");
        Role[18] = new ListItem("GM-Implementation");
        return Role;
    }

    public static ListItem[] JobRoles_12()
    {
        ListItem[] Role = new ListItem[25];

        Role[0] = new ListItem("Design Engineer");
        Role[1] = new ListItem("Design Manager");
        Role[2] = new ListItem("Engineering Manager");
        Role[3] = new ListItem("Factory Head");
        Role[4] = new ListItem("Industrial Engineer");
        Role[5] = new ListItem("Product Development Executive");
        Role[6] = new ListItem("Product Development Manager");
        Role[7] = new ListItem("Production Manager");
        Role[8] = new ListItem("Project Manager-Production");
        Role[9] = new ListItem("Project Manager-Manufacturing");
        Role[10] = new ListItem("Project Manager-Maintenance");
        Role[11] = new ListItem("Service/Maintenance Supervisor");
        Role[12] = new ListItem("QA/QC Executive");
        Role[13] = new ListItem("QA/QC Manager");
        Role[14] = new ListItem("Workman/Foreman/Technician");
        Role[15] = new ListItem("Environment Engineer/Officer");
        Role[16] = new ListItem("Health-Officer");
        Role[17] = new ListItem("Health-Manager");
        Role[18] = new ListItem("Safety Officer ");
        Role[19] = new ListItem("Safety-Manager ");
        Role[20] = new ListItem("Head/VP/GM-Production");
        Role[21] = new ListItem("Head/VP/GM-Manufacturing");
        Role[22] = new ListItem("Head/VP/GM-Maintenance");
        Role[23] = new ListItem("Head/VP/GM-Regulatory Affairs");
        Role[24] = new ListItem("SBU Head/Profit Centre Head");
        return Role;
    }
    public static ListItem[] JobRoles_13()
    {
        ListItem[] Role = new ListItem[6];

        Role[0] = new ListItem("Procurement -Head");
        Role[1] = new ListItem("Procurement -GM");
        Role[2] = new ListItem("Procurement Manager");
        Role[3] = new ListItem("Assistant Procurement Manager");
        Role[4] = new ListItem("Senior Procurement Manager");
        Role[5] = new ListItem("Procurement -VP");

        return Role;
    }
    public static ListItem[] JobRoles_14()
    {
        ListItem[] Role = new ListItem[9];

        Role[0] = new ListItem("Research Associate");
        Role[1] = new ListItem("Assitant Research Scientist");
        Role[2] = new ListItem("Assitant Scientific Manager");
        Role[3] = new ListItem("Scientific Manager");
        Role[4] = new ListItem("Senior Scientific Manager");
        Role[5] = new ListItem("Research Assistant");        
        Role[6] = new ListItem("Technical Associate");
        Role[7] = new ListItem("Research Manager");
        Role[8] = new ListItem("Senior Research Scientist");
      
        return Role;
    }
    
    public static ListItem[] JobRoles_15()
    {
        ListItem[] Role = new ListItem[27];

        Role[0] = new ListItem("Area/Territory Sales Manager");
        Role[1] = new ListItem("Branch Manager");
        Role[2] = new ListItem("Business Development Executive");
        Role[3] = new ListItem("Business Development Manager");
        Role[4] = new ListItem("Channel Sales Manager");
        Role[5] = new ListItem("Direct Sales Agent");
        Role[6] = new ListItem("International Business Dev. Manager");
        Role[7] = new ListItem("Key Accounts Manager");
        Role[8] = new ListItem("Medical Representative");
        Role[9] = new ListItem("National Sales Manager");
        Role[10] = new ListItem("Regional Sales Manager");
        Role[11] = new ListItem("Relationship Manager");
        Role[12] = new ListItem("Customer Accounts Manager");
        Role[13] = new ListItem("Business Analyst");
        Role[14] = new ListItem("Sales Executive");
        Role[15] = new ListItem("Sales Representative");
        Role[16] = new ListItem("Sales Promotion Manager");
        Role[17] = new ListItem("Trainee - Sales");
        Role[18] = new ListItem("Telesales/Telemarketing Executive");
        Role[19] = new ListItem("Head - Sales");
        Role[20] = new ListItem("GM - Sales");
        Role[21] = new ListItem("VP - Sales");
        Role[22] = new ListItem("AVP - Sales");
        Role[23] = new ListItem("Senior Manager - Sales");
        Role[24] = new ListItem("Senior Manager - BD");
        Role[25] = new ListItem("Senior Manager - Marketing");
        Role[26] = new ListItem("Senior Manager - Channel Sales");


        return Role;
    }
    public static ListItem[] JobRoles_16()
    {
        ListItem[] Role = new ListItem[22];

        Role[0] = new ListItem("Trainee-Hardware Development");
        Role[1] = new ListItem("Hardware Designer");
        Role[2] = new ListItem("Hardware Administrator");
        Role[3] = new ListItem("Project Leader-Hardware");
        Role[4] = new ListItem("Quality Assurance - Hardware");
        Role[5] = new ListItem("Hardware Test Engineer");
        Role[6] = new ListItem("System Administrator-Hardware");
        Role[7] = new ListItem("System Analyst/ Tech Architect-Hardware");
        Role[8] = new ListItem("Team Leader/ Technical Leader-Hardware");
        Role[9] = new ListItem("Technical Support Engineer-Hardware");
        Role[10] = new ListItem("Trainee-Hardware");
        Role[11] = new ListItem("Application Manager-Hardware");
        Role[12] = new ListItem("Customer Support Engineer-Hardware");
        Role[13] = new ListItem("Business Analyst-Hardware");
        Role[14] = new ListItem("Database Administrator (DBA)-Hardware");
        Role[15] = new ListItem("Database Architect/ Designer-Hardware");
        Role[16] = new ListItem("Hardware Engineer");
        Role[17] = new ListItem("Senior Hardware Engineer");
        Role[18] = new ListItem("Project Manager-Hardware");
        Role[19] = new ListItem("Assistant Hardware Engineer");
        Role[20] = new ListItem("Assistant Project Manager-Hardware");
        Role[21] = new ListItem("Assistant Project Leader-Hardware");
        return Role;
    }

    public static ListItem[] JobRoles_17()
    {
        ListItem[] Role = new ListItem[56];

        Role[0] = new ListItem("Trainee-Software Development");
        Role[1] = new ListItem("Graphic Designer/ Animator");
        Role[2] = new ListItem("Network Administrator");
        Role[3] = new ListItem("Project Leader");
        Role[4] = new ListItem("Quality Assurance - Manager");
        Role[5] = new ListItem("Software Test Engineer");
        Role[6] = new ListItem("System Administrator");
        Role[7] = new ListItem("System Analyst");
        Role[8] = new ListItem("Team Leader");
        Role[9] = new ListItem("Technical Support Engineer");
        Role[10] = new ListItem("Trainee-QA");
        Role[11] = new ListItem("Web Master/ Web Site Manager");
        Role[12] = new ListItem("Customer Support Engineer");
        Role[13] = new ListItem("Business Analyst");
        Role[14] = new ListItem("Database Administrator (DBA)");
        Role[15] = new ListItem("Database Architect/ Designer");
        Role[16] = new ListItem("ERP, CRM - Functional Consultant");
        Role[17] = new ListItem("ERP, CRM - Technical Consultant");
        Role[18] = new ListItem("Software Engineer");
        Role[19] = new ListItem("Senior Software Engineer");
        Role[20] = new ListItem("Project Manager");
        Role[21] = new ListItem("Assistant Software Engineer");
        Role[22] = new ListItem("Assistant Project Manager");
        Role[23] = new ListItem("Assistant Project Leader");
        Role[24] = new ListItem("Asst. Technical Architect");
        Role[25] = new ListItem("Technical Architect");
        Role[26] = new ListItem("Senior Technical Architect");
        Role[27] = new ListItem("Chief Technical Architect");
        Role[28] = new ListItem("Principal Technical Architect");
        Role[29] = new ListItem("Chief Software Architect");
        Role[30] = new ListItem("AVP - Tech");
        Role[31] = new ListItem("Head - Tech");
        Role[32] = new ListItem("Database Architect");
        Role[33] = new ListItem("Senior Database Architect");
        Role[34] = new ListItem("Chief Database Architect");
        Role[35] = new ListItem("Principal Database Architect");
        Role[36] = new ListItem("Chief Solution Architect");
        Role[37] = new ListItem("QA Engineer");
        Role[38] = new ListItem("Senior QA Engineer");
        Role[39] = new ListItem("Application Engineer");
        Role[40] = new ListItem("Senior Application Engineer");
        Role[41] = new ListItem("Software Test Engineer");
        Role[42] = new ListItem("Asst. QA Lead");
        Role[43] = new ListItem("QA Lead");
        Role[44] = new ListItem("Senior QA Lead");
        Role[45] = new ListItem("Asst. Tech Lead");
        Role[46] = new ListItem("Senior Tech Lead");
        Role[47] = new ListItem("Tech Lead");
        Role[48] = new ListItem("Tech Writer");
        Role[49] = new ListItem("Asst. Tech Writer");
        Role[50] = new ListItem("Senior Tech Writer");
        Role[51] = new ListItem("Asst. System Analyst");
        Role[52] = new ListItem("Senior System Analyst");
        Role[53] = new ListItem("Functional Analyst");
        Role[54] = new ListItem("Asst. Functional Analyst");
        Role[55] = new ListItem("Senior Functional Analyst");
        return Role;
    }
    public static ListItem[] JobRoles_18()
    {
        ListItem[] Role = new ListItem[3];
        Role[0] = new ListItem("Press Relations Manager");
        Role[1] = new ListItem("Senior Press Relations Manager");
        Role[2] = new ListItem("Press Relations Executive");
        return Role;
    }   
    
    public static ListItem[] JobRoles_19()
    {
        ListItem[] Role = new ListItem[5];
        Role[0] = new ListItem("Computer Technician");
        Role[1] = new ListItem("Power Technician");
        Role[2] = new ListItem("Radiology Machine Technician");
        Role[3] = new ListItem("Network Technician");
        Role[4] = new ListItem("Hardware Technician");     

        return Role;
    }

    public static ListItem[] JobRoles_20()
    {
        ListItem[] Role = new ListItem[14];

        Role[0] = new ListItem("Insurance Coordinator/helpdesk");
        Role[1] = new ListItem("Claims Validator");
        Role[2] = new ListItem("Claims Approver");
        Role[3] = new ListItem("Senior Validator");
        Role[4] = new ListItem("Senior Approver");
        Role[5] = new ListItem("Surveyor");
        Role[6] = new ListItem("Senior Surveyor");
        Role[7] = new ListItem("Policy Designer");
        Role[8] = new ListItem("Medical Officer-Health Insurance");
        Role[9] = new ListItem("Domain Specialist-Health Insurance");
        Role[10] = new ListItem("Senior Medical Officer-Health Insurance");
        Role[11] = new ListItem("Senior Domain Specialist-Health Insurance");
        Role[12] = new ListItem("Operations Manager-Health Insurance");
        Role[13] = new ListItem("Asst. Operations Manager-Health Insurance");
        return Role;
    }

    public static ListItem[] JobRoles_21()
    {
        ListItem[] Role = new ListItem[15];

        Role[0] = new ListItem("CEO");
        Role[1] = new ListItem("MD");
        Role[2] = new ListItem("Chief Information Officer");
        Role[3] = new ListItem("Director");
        Role[4] = new ListItem("Independent Director");
        Role[5] = new ListItem("President");
        Role[6] = new ListItem("CFO");
        Role[7] = new ListItem("Chief Legal Officer");
        Role[8] = new ListItem("President - HR");
        Role[9] = new ListItem("President - Technology");
        Role[10] = new ListItem("CTO");
        Role[11] = new ListItem("COO");
        Role[12] = new ListItem("Chief Marketing Officer");
        Role[13] = new ListItem("Chief Medical Officer");
        Role[14] = new ListItem("Executive Director");
        return Role;
    }

    public static ListItem[] JobRoles_22()
    {
        ListItem[] Role = new ListItem[35];
        Role[0] = new ListItem("Accountant");
        Role[1] = new ListItem("Admin");
        Role[2] = new ListItem("Finance Manager");
        Role[3] = new ListItem("FrontDesk Executive");
        Role[4] = new ListItem("House Keeping Staff");
        Role[5] = new ListItem("Insurance Executive");
        Role[6] = new ListItem("IT Manager");
        Role[7] = new ListItem("Lab Clinician");
        Role[8] = new ListItem("Lab Technician");
        Role[9] = new ListItem("Nurse");
        Role[10] = new ListItem("Pharmacist");
        Role[11] = new ListItem("Ward Boy");
        Role[12] = new ListItem("Ward Manager");
        Role[13] = new ListItem("Administrative Officer");
        Role[14] = new ListItem("Business Development Executive");
        Role[15] = new ListItem("Driver");
        Role[16] = new ListItem("Front Office-Assistant");
        Role[17] = new ListItem("House Keeping Supervisor");
        Role[18] = new ListItem("HR Executive");
        Role[19] = new ListItem("IP Incharge");
        Role[20] = new ListItem("Maintenance Supervisor");
        Role[21] = new ListItem("Medical Co-ordinator & Medical Services");
        Role[22] = new ListItem("MRD Assistant");
        Role[23] = new ListItem("MRD Incharge");
        Role[24] = new ListItem("Nursing Superintendent");
        Role[25] = new ListItem("Office Assistant");
        Role[26] = new ListItem("OPD Incharge");
        Role[27] = new ListItem("Physiotherapist");
        Role[28] = new ListItem("Senior Staff Nurse");
        Role[29] = new ListItem("Staff Nurse");
        Role[30] = new ListItem("TPA Co-ordinator");
        Role[31] = new ListItem("Trainee-Nurse Assistant");
        Role[32] = new ListItem("Trainee-First AID Assistant");
        Role[33] = new ListItem("Trainee-Lab Technician");
        Role[34] = new ListItem("Trainee-Staff Nurse");
        return Role;
    }

    public static ListItem[] GetDefaultJobRoles()
    {
        ListItem[][] LIArray = new ListItem[][] { JobRoles_1(), JobRoles_2(), JobRoles_3(), JobRoles_4(), JobRoles_5(), JobRoles_6(), JobRoles_7(), JobRoles_8(), JobRoles_9(), JobRoles_10(), JobRoles_11(), JobRoles_12(), JobRoles_13(), JobRoles_14(), JobRoles_15(), JobRoles_16(), JobRoles_17(), JobRoles_18(), JobRoles_19(), JobRoles_20(), JobRoles_21(), JobRoles_22() };
        int LIArrCnt = LIArray.Length;
        int[] IndexArr = new int[LIArrCnt];
        int total_cnt = 0;
        int i;

        //Create Total Items Count and Start Indices
        for (i = 0; i < LIArrCnt; i++)
        {
            total_cnt = total_cnt + LIArray[i].Length;
            if (i == 0)
            {
                IndexArr[i] = 0;
            }
            else
            {
                IndexArr[i] = IndexArr[i - 1] + LIArray[i - 1].Length;
            }
        }

        //Merge ListITems
        ListItem[] LI = new ListItem[total_cnt];
        for (i = 0; i < LIArrCnt; i++)
        {
            LIArray[i].CopyTo(LI, IndexArr[i]);
        }

        //Remove Duplicate Items
        ArrayList AList = new ArrayList();
        for (i = 0; i < total_cnt; i++)
        {
            if (!AList.Contains(LI[i].ToString()))
            {
                AList.Add(LI[i].ToString());
            }
        }

        //Sort items in ArrayList
        AList.Sort();
        total_cnt = AList.Count;
        LI = new ListItem[total_cnt];        
        for (i = 0; i < total_cnt; i++)
        {
            LI[i] = new ListItem(Convert.ToString(AList[i]));
        }

        return LI;        
    }

    //public static ListItem[] GetDefaultJobRoles()
    //{
    //    ListItem[] Role = new ListItem[166];

    //    Role[0] = new ListItem("CEO");
    //    Role[1] = new ListItem("MD");
    //    Role[2] = new ListItem("Chief Information Officer");
    //    Role[3] = new ListItem("Director on Board");
    //    Role[4] = new ListItem("Director");
    //    Role[5] = new ListItem("Practice Head (PR)");
    //    Role[6] = new ListItem("GM - Finance");
    //    Role[7] = new ListItem("GM - Design (Production & Engg)");
    //    Role[8] = new ListItem("GM - Accounts");
    //    Role[9] = new ListItem("Management Consultant");
    //    Role[10] = new ListItem("GM - Administration");
    //    Role[11] = new ListItem("GM - Commercial");
    //    Role[12] = new ListItem("GM - Engg/ Production");
    //    Role[13] = new ListItem("GM - HR");
    //    Role[14] = new ListItem("GM - Marketing");
    //    Role[15] = new ListItem("GM - Sales");

    //    Role[16] = new ListItem("HR Admin");
    //    Role[17] = new ListItem("Executive Secretary");
    //    Role[18] = new ListItem("Facilities Manager");
    //    Role[19] = new ListItem("Fresher");
    //    Role[20] = new ListItem("HR Executive");
    //    Role[21] = new ListItem("HR Manager");
    //    Role[22] = new ListItem("Industrial Relations / Personnel Manager");
    //    Role[23] = new ListItem("Management Trainee");
    //    Role[24] = new ListItem("Office Secretary");
    //    Role[25] = new ListItem("External Consultant");
    //    Role[26] = new ListItem("Payroll/ Compensation - Manager");
    //    Role[27] = new ListItem("Payroll/ Compensation Executive");
    //    Role[28] = new ListItem("Receptionist/ Front Office Executive");
    //    Role[29] = new ListItem("Recruitment Manager");
    //    Role[30] = new ListItem("Training & Development - Head");
    //    Role[31] = new ListItem("Training & Development Executive");

    //    Role[32] = new ListItem("Accounts Exec./Accountant");
    //    Role[33] = new ListItem("Accounts Manager");
    //    Role[34] = new ListItem("Chartered Accountant");
    //    Role[35] = new ListItem("Cost Accountant");
    //    Role[36] = new ListItem("Financial Accountant");
    //    Role[37] = new ListItem("ICWA");
    //    Role[38] = new ListItem("Taxation(Direct) Manager");
    //    Role[39] = new ListItem("Taxation(Indirect) Manager");
    //    Role[40] = new ListItem("Credit / Control Executive");
    //    Role[41] = new ListItem("Credit/ Control Manager");
    //    Role[42] = new ListItem("Finance / Budgeting Manager");
    //    Role[43] = new ListItem("Finance Exec");
    //    Role[44] = new ListItem("Financial Analyst");
    //    Role[45] = new ListItem("Investor Relationship-Exec./ Manager");

    //    Role[46] = new ListItem("Fresher");
    //    Role[47] = new ListItem("Graphic Designer/ Animator");
    //    Role[48] = new ListItem("Network Administrator");
    //    Role[49] = new ListItem("Project Leader");
    //    Role[50] = new ListItem("Quality Assurance - Manager");
    //    Role[51] = new ListItem("Software Test Engineer");
    //    Role[52] = new ListItem("System Administrator");
    //    Role[53] = new ListItem("System Analyst/ Tech Architect");
    //    Role[54] = new ListItem("Team Leader/ Technical Leader");
    //    Role[55] = new ListItem("Technical Support Engineer");
    //    Role[56] = new ListItem("Trainee");
    //    Role[57] = new ListItem("Web Master/ Web Site Manager");
    //    Role[58] = new ListItem("Customer Support Engineer");
    //    Role[59] = new ListItem("Business Analyst");
    //    Role[60] = new ListItem("Database Administrator (DBA)");
    //    Role[61] = new ListItem("Database Architect/ Designer");
    //    Role[62] = new ListItem("ERP, CRM - Functional Consultant");
    //    Role[63] = new ListItem("ERP, CRM - Technical Consultant");
    //    Role[64] = new ListItem("Software Engineer");
    //    Role[65] = new ListItem("Senior Software Engineer");
    //    Role[66] = new ListItem("Project Manager");

    //    Role[67] = new ListItem("Insurance Coordinator/helpdesk");
    //    Role[68] = new ListItem("Claims Validator");
    //    Role[69] = new ListItem("Claims Approver");
    //    Role[70] = new ListItem("Senior Validator");
    //    Role[71] = new ListItem("Senior Approver");
    //    Role[72] = new ListItem("Surveyor");
    //    Role[73] = new ListItem("Senior Surveyor");
    //    Role[74] = new ListItem("Policy Designer");

    //    Role[75] = new ListItem("Computer Technician");
    //    Role[76] = new ListItem("Power Technician");
    //    Role[77] = new ListItem("Radiology Machine Technician");
    //    Role[78] = new ListItem("Network Technician");
    //    Role[79] = new ListItem("Hardware Technician");
    //    Role[80] = new ListItem("Company Secretary");
    //    Role[81] = new ListItem("Fresher");
    //    Role[82] = new ListItem("Law Officer");
    //    Role[83] = new ListItem("Project Leader");
    //    Role[84] = new ListItem("Lawyer/ Attorney");
    //    Role[85] = new ListItem("Legal Advisor");
    //    Role[86] = new ListItem("Legal Assistant");
    //    Role[87] = new ListItem("Legal Consultant/ Solicitor");
    //    Role[88] = new ListItem("Legal Editor");
    //    Role[89] = new ListItem("Legal Head");
    //    Role[90] = new ListItem("Legal Services - Manager");
    //    Role[91] = new ListItem("Private Practitioner / Lawyer");
    //    Role[92] = new ListItem("Proof Reader (Law)");

    //    Role[93] = new ListItem("Research Associate");
    //    Role[94] = new ListItem("Assitant Research Scientist");
    //    Role[95] = new ListItem("Assitant Scientific Manager");
    //    Role[96] = new ListItem("Scientific Manager");
    //    Role[97] = new ListItem("Senior Scientific Manager");
    //    Role[98] = new ListItem("Research Assistant");
    //    Role[99] = new ListItem("Technical Associate");
    //    Role[100] = new ListItem("Research Manager");
    //    Role[101] = new ListItem("Senior Research Scientist");

    //    Role[102] = new ListItem("Area/Territory Sales Manager");
    //    Role[103] = new ListItem("Branch Manager");
    //    Role[104] = new ListItem("Business Development Executive");
    //    Role[105] = new ListItem("Business Development Manager");
    //    Role[106] = new ListItem("Channel Sales Manager");
    //    Role[107] = new ListItem("Direct Sales Agent");
    //    Role[108] = new ListItem("International Business Dev. Manager");
    //    Role[109] = new ListItem("Key Accounts Manager");
    //    Role[110] = new ListItem("Medical Representative");
    //    Role[111] = new ListItem("National Sales Manager");
    //    Role[112] = new ListItem("Regional Sales Manager");
    //    Role[113] = new ListItem("Relationship Manager");
    //    Role[114] = new ListItem("Account Servicing");
    //    Role[115] = new ListItem("Business Analyst");
    //    Role[116] = new ListItem("Sales Executive");
    //    Role[117] = new ListItem("Sales Representative");
    //    Role[118] = new ListItem("Sales Promotion Manager");
    //    Role[119] = new ListItem("Sales Trainee");
    //    Role[120] = new ListItem("Telesales/Telemarketing Executive");
    //    Role[121] = new ListItem("Head - Sales");
    //    Role[122] = new ListItem("GM - Sales");
    //    Role[123] = new ListItem("VP - Sales");
    //    Role[124] = new ListItem("AVP - Sales");
    //    Role[125] = new ListItem("Office Boy");
    //    Role[126] = new ListItem("Ward Boy");
    //    Role[127] = new ListItem("Cleaner");
    //    Role[128] = new ListItem("House keeping Incharge");

    //    Role[129] = new ListItem("Design Engineer");
    //    Role[130] = new ListItem("Design Manager");
    //    Role[131] = new ListItem("Engineering Manager");
    //    Role[132] = new ListItem("Factory Head");
    //    Role[133] = new ListItem("Industrial Engineer");
    //    Role[134] = new ListItem("Product Development Executive");
    //    Role[135] = new ListItem("Product Development Manager");
    //    Role[136] = new ListItem("Production Manager");
    //    Role[137] = new ListItem("Project Manager-Production");
    //    Role[138] = new ListItem("Project Manager-Manufacturing");
    //    Role[139] = new ListItem("Project Manager-Maintenance");
    //    Role[140] = new ListItem("Service/Maintenance Supervisor");
    //    Role[141] = new ListItem("QA/QC Executive");
    //    Role[142] = new ListItem("QA/QC Manager");
    //    Role[143] = new ListItem("Workman/Foreman/Technician");
    //    Role[144] = new ListItem("Environment Engineer/Officer");
    //    Role[145] = new ListItem("Health-Officer");
    //    Role[146] = new ListItem("Health-Manager");
    //    Role[147] = new ListItem("Safety Officer ");
    //    Role[148] = new ListItem("Safety-Manager ");
    //    Role[149] = new ListItem("Head/VP/GM-Production");
    //    Role[150] = new ListItem("Head/VP/GM-Manufacturing");
    //    Role[151] = new ListItem("Head/VP/GM-Maintenance");
    //    Role[152] = new ListItem("Head/VP/GM-Regulatory Affairs");
    //    Role[153] = new ListItem("SBU Head/Profit Centre Head");
    //    Role[154] = new ListItem("President");

    //    Role[155] = new ListItem("CFO");
    //    Role[156] = new ListItem("Chief Legal Officer");
    //    Role[157] = new ListItem("President - HR");
    //    Role[158] = new ListItem("President - Technology");
    //    Role[159] = new ListItem("CTO");
    //    Role[160] = new ListItem("COO");
    //    Role[161] = new ListItem("Chief Marketing Officer");
    //    Role[162] = new ListItem("Chief Medical Officer");

    //    Role[163] = new ListItem("Assistant Software Engineer");
    //    Role[164] = new ListItem("Assistant Project Manager");
    //    Role[165] = new ListItem("Assistant Project Leader");
        
    //    return Role;
    //}

  
    public static ListItem[] GetEmployeeType()
    {
        ListItem[] EmpType = new ListItem[7];
        EmpType[0] = new ListItem("Full-Time Permanent", "0");
        EmpType[1] = new ListItem("Part-Time Permanent", "1");
        EmpType[2] = new ListItem("Full-Time Contract", "2");
        EmpType[3] = new ListItem("Part-Time Contract", "3");
        EmpType[4] = new ListItem("Full-Time Trainee", "4");
        EmpType[5] = new ListItem("Part-Time Trainee", "5");
        EmpType[6] = new ListItem("On Probation", "6");
        

        return EmpType;
    }

    public static ListItem[] GetSalaryFrequency()
    {
        ListItem[] Frequency = new ListItem[7];
        Frequency[0] = new ListItem("Monthly", "0");
        Frequency[1] = new ListItem("Quarterly", "1");
        Frequency[2] = new ListItem("Half Yearly", "2");
        Frequency[3] = new ListItem("Yearly", "3");
        Frequency[4] = new ListItem("One Time", "4");
        Frequency[5] = new ListItem("Daily", "5");
        Frequency[6] = new ListItem("Weekly", "6");

        return Frequency;
    }
        
    public static bool ValidatefileExt(string filename)
    {
        string[] AllowExt = new string[] { ".gif", ".pdf", ".jpg", ".jpeg" };
        bool retval = false;
        string fileext = filename.Substring(filename.Length - 5, 5).ToLower();
        for(int i=0;i<AllowExt.Length;i++)
        {
            if (fileext.Contains(AllowExt[i]))
            {
                retval = true;
                break;
            }
        }
        return retval;
    }
    public static bool ValidateImagefileExt(string filename)
    {
        string[] AllowExt = new string[] { ".gif", ".png", ".jpg", ".bmp", ".jpeg" };
        bool retval = false;
        string fileext = filename.Substring(filename.Length - 5,5).ToLower();
        for (int i = 0; i < AllowExt.Length; i++)
        {
            if (fileext.Contains(AllowExt[i]))
            {
                retval = true;
                break;
            }
        }
        return retval;
    }

    public static void CreateEntityEmailCOnfig()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string selectQuery = "select * from hr_ENTITYEMAILCONFIG where entitycode=:ventitycode";
        OracleCommand cmd = new OracleCommand(selectQuery, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        OracleDataAdapter EntityAdpt = new OracleDataAdapter(cmd);
        EntityAdpt.Fill(EntityDT);
        string cachekey = entitycode + "_HREmailConfig";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }
    
    public static void GetHRMBranches()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string query = "SELECT BRANCHCODE,BRANCHNAME,BRANCH_ZONE,BRANCH_TYPE  FROM HR_BRANCH WHERE entitycode=:ventitycode and STATUS=:vSTATUS ";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        cmd.Parameters.Add("vSTATUS", "Active");
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_HRMBranches";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static ListItem[] GetCompetence()
    {
        ListItem[] Competence = new ListItem[4];
        Competence[0] = new ListItem("Select", "0");
        Competence[1] = new ListItem("Beginner", "1");
        Competence[2] = new ListItem("Proficient", "2");
        Competence[3] = new ListItem("Expert", "3");
        return Competence;
    }

    public static void GetHRMEmployees()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string query = "SELECT b.EMPID,b.EMPNAME,JOBROLE,b.EMP_MOB  FROM HR_EMPJOB a,HR_EMPINFO b WHERE a.empid=b.empid AND entitycode=:ventitycode and STATUS=:vSTATUS  and a.EMPTYPE like '%Permanent%' order by LOWER(b.EMPNAME) asc ";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        cmd.Parameters.Add("vSTATUS", "Active");
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_HRMEmployees";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static ListItem[] GetSpeakingLang()
    {
        ListItem[] Lang = new ListItem[152];
        Lang[0] = new ListItem("Select Language", "0");
        Lang[1] = new ListItem("Afrikaans", "1");
        Lang[2] = new ListItem("Ainu", "2");
        Lang[3] = new ListItem("Albanian", "3");
        Lang[4] = new ListItem("Amharic", "4");
        Lang[5] = new ListItem("Amo", "5");
        Lang[6] = new ListItem("Arabic", "6");
        Lang[7] = new ListItem("Armenian", "7");
        Lang[8] = new ListItem("Aymara", "8");
        Lang[9] = new ListItem("Azerbaijani", "9");
        Lang[10] = new ListItem("Azeri", "10");
        Lang[11] = new ListItem("Bahasa", "11");
        Lang[12] = new ListItem("Basque", "12");
        Lang[13] = new ListItem("Batak", "13");
        Lang[14] = new ListItem("Batak toba", "14");
        Lang[15] = new ListItem("Belarusian", "15");
        Lang[16] = new ListItem("Bengali", "16");
        Lang[17] = new ListItem("Bihari", "17");
        Lang[18] = new ListItem("Bosnian", "18");
        Lang[19] = new ListItem("Breton", "19");
        Lang[20] = new ListItem("Bulgarian", "20");
        Lang[21] = new ListItem("Catalan", "21");
        Lang[22] = new ListItem("Cherokee", "22");
        Lang[23] = new ListItem("Chinese (Simplified)", "23");
        Lang[24] = new ListItem("Chinese (Traditional)", "24");
        Lang[25] = new ListItem("Cornish", "25");
        Lang[26] = new ListItem("Corsican", "26");
        Lang[27] = new ListItem("Cree", "27");
        Lang[28] = new ListItem("Croatian", "28");
        Lang[29] = new ListItem("Czech", "29");
        Lang[30] = new ListItem("Danish", "30");
        Lang[31] = new ListItem("Dutch", "31");
        Lang[32] = new ListItem("Edo", "32");
        Lang[33] = new ListItem("English (UK)", "33");
        Lang[34] = new ListItem("English (US)", "34");
        Lang[35] = new ListItem("Esperanto", "35");
        Lang[36] = new ListItem("Estonian", "36");
        Lang[37] = new ListItem("Faroese", "37");
        Lang[38] = new ListItem("Fijian", "38");
        Lang[39] = new ListItem("Filipino", "39");
        Lang[40] = new ListItem("Finnish", "40");
        Lang[41] = new ListItem("French", "41");
        Lang[42] = new ListItem("Frisian", "42");
        Lang[43] = new ListItem("Gaelic", "43");
        Lang[44] = new ListItem("Galician", "44");
        Lang[45] = new ListItem("Gascon", "45");
        Lang[46] = new ListItem("Georgian", "46");
        Lang[47] = new ListItem("German", "47");
        Lang[48] = new ListItem("Greek", "48");
        Lang[49] = new ListItem("Guarani", "49");
        Lang[50] = new ListItem("Gujarati", "50");
        Lang[51] = new ListItem("Hanuno'o", "51");
        Lang[52] = new ListItem("Hausa", "52");
        Lang[53] = new ListItem("Hawaiian", "53");
        Lang[54] = new ListItem("Hebrew", "54");
        Lang[55] = new ListItem("Hindi", "55");
        Lang[56] = new ListItem("Hmong", "56");
        Lang[57] = new ListItem("Hopi", "57");
        Lang[58] = new ListItem("Hungarian", "58");
        Lang[59] = new ListItem("Ibibio", "59");
        Lang[60] = new ListItem("Icelandic", "60");
        Lang[61] = new ListItem("Indonesian", "61");
        Lang[62] = new ListItem("Ingush", "62");
        Lang[63] = new ListItem("Interlingua", "63");
        Lang[64] = new ListItem("Inuktitut", "64");
        Lang[65] = new ListItem("Inupiaq", "65");
        Lang[66] = new ListItem("Irish", "66");
        Lang[67] = new ListItem("Italian", "67");
        Lang[68] = new ListItem("Japanese", "68");
        Lang[69] = new ListItem("Javanese", "69");
        Lang[70] = new ListItem("Kannada", "70");
        Lang[71] = new ListItem("Kanuri", "71");
        Lang[72] = new ListItem("Karelian", "72");
        Lang[73] = new ListItem("Khasi", "73");
        Lang[74] = new ListItem("Kirghiz", "74");
        Lang[75] = new ListItem("Komi", "75");
        Lang[76] = new ListItem("Korean", "76");
        Lang[77] = new ListItem("Kurdish", "77");
        Lang[78] = new ListItem("Kyrgyz", "78");
        Lang[79] = new ListItem("Laothian", "79");
        Lang[80] = new ListItem("Lapp", "80");
        Lang[81] = new ListItem("Latin", "81");
        Lang[82] = new ListItem("Latvian", "82");
        Lang[83] = new ListItem("Lithuanian", "83");
        Lang[84] = new ListItem("Lushootseed", "84");
        Lang[85] = new ListItem("Luxemburgish", "85");
        Lang[86] = new ListItem("Macedonian", "86");
        Lang[87] = new ListItem("Malay", "87");
        Lang[88] = new ListItem("Malayalam", "88");
        Lang[89] = new ListItem("Maltese", "89");
        Lang[90] = new ListItem("Marathi", "90");
        Lang[91] = new ListItem("Mari", "91");
        Lang[92] = new ListItem("Mongolian", "92");
        Lang[93] = new ListItem("Naga", "93");
        Lang[94] = new ListItem("Navajo", "94");
        Lang[95] = new ListItem("Nepali", "95");
        Lang[96] = new ListItem("Norwegian", "96");
        Lang[97] = new ListItem("Norwegian (Nynorsk)", "97");
        Lang[98] = new ListItem("Occitan", "98");
        Lang[99] = new ListItem("Oriya", "99");
        Lang[100] = new ListItem("Pashto", "100");
        Lang[101] = new ListItem("Persian", "101");
        Lang[102] = new ListItem("Polish", "102");
        Lang[103] = new ListItem("Portuguese (Brazil)", "103");
        Lang[104] = new ListItem("Portuguese (Portugal)", "104");
        Lang[105] = new ListItem("Provencal", "105");
        Lang[106] = new ListItem("Prussian", "106");
        Lang[107] = new ListItem("Punjabi", "107");
        Lang[108] = new ListItem("Quechua", "108");
        Lang[109] = new ListItem("Romanian", "109");
        Lang[110] = new ListItem("Romansh", "110");
        Lang[111] = new ListItem("Romany", "111");
        Lang[112] = new ListItem("Russian", "112");
        Lang[113] = new ListItem("Sami", "113");
        Lang[114] = new ListItem("Scots Gaelic", "114");
        Lang[115] = new ListItem("Serbian", "115");
        Lang[116] = new ListItem("Serbo-Croatian", "116");
        Lang[117] = new ListItem("Sesotho", "117");
        Lang[118] = new ListItem("Shona", "118");
        Lang[119] = new ListItem("Sindhi", "119");
        Lang[120] = new ListItem("Sinhalese", "120");
        Lang[121] = new ListItem("Slovak", "121");
        Lang[122] = new ListItem("Slovenian", "122");
        Lang[123] = new ListItem("Somali", "123");
        Lang[124] = new ListItem("Spanish", "124");
        Lang[125] = new ListItem("Spanish (Latin America)", "125");
        Lang[126] = new ListItem("Sudanese", "126");
        Lang[127] = new ListItem("Swahili", "127");
        Lang[128] = new ListItem("Swedish", "128");
        Lang[129] = new ListItem("Tagbanwa", "129");
        Lang[130] = new ListItem("Tahitian", "130");
        Lang[131] = new ListItem("Tajik", "131");
        Lang[132] = new ListItem("Tamazight", "132");
        Lang[133] = new ListItem("Tamil", "133");
        Lang[134] = new ListItem("Telugu", "134");
        Lang[135] = new ListItem("Thai", "135");
        Lang[136] = new ListItem("Tigrinya", "136");
        Lang[137] = new ListItem("Turkish", "137");
        Lang[138] = new ListItem("Turkmen", "138");
        Lang[139] = new ListItem("Twi", "139");
        Lang[140] = new ListItem("Udmurt", "140");
        Lang[141] = new ListItem("Uighur", "141");
        Lang[142] = new ListItem("Ukrainian", "142");
        Lang[143] = new ListItem("Urdu", "143");
        Lang[144] = new ListItem("Uzbek", "144");
        Lang[145] = new ListItem("Vietnamese", "145");
        Lang[146] = new ListItem("Welsh", "146");
        Lang[147] = new ListItem("Xhosa", "147");
        Lang[148] = new ListItem("Yi", "148");
        Lang[149] = new ListItem("Yiddish", "149");
        Lang[150] = new ListItem("Yoruba", "150");
        Lang[151] = new ListItem("Zulu", "151");

        return Lang;
    }

    public static void GetHRMRecruitJobs()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string query = "SELECT JOBID,(JOBROLE||' - '||(case when b.BRANCHNAME is null then 'All' else b.BRANCHNAME end)) JOBROLE FROM HR_RECRUITJOB a LEFT OUTER JOIN  HR_BRANCH b  ON (a.BRANCHCODE=b.BRANCHCODE) WHERE  a.entitycode=:ventitycode AND a.status=:vstatus AND trunc(todate)>=trunc(sysdate) order by JOBROLE ";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        cmd.Parameters.Add("vSTATUS", "Active");
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_HRMRecJobRoles";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static ListItem[] GetEducation()
    {
        ListItem[] Education = new ListItem[42];
        Education[0] = new ListItem("Select", "0");
        Education[1] = new ListItem("X /Secondary School", "1");
        Education[2] = new ListItem("XII Standard(Higher Secondary)", "2");
        Education[3] = new ListItem("B.A", "3");
        Education[4] = new ListItem("B.Arch", "4");
        Education[5] = new ListItem("B.B.A", "5");
        Education[6] = new ListItem("B.Com", "6");
        Education[7] = new ListItem("B.Ed", "7");
        Education[8] = new ListItem("B.Pharma", "8");
        Education[9] = new ListItem("B.Plan", "9");
        Education[10] = new ListItem("B.Sc", "10");
        Education[11] = new ListItem("B.E/B.Tech", "11");
        Education[12] = new ListItem("BCA", "12");
        Education[13] = new ListItem("BDS", "13");
        Education[14] = new ListItem("BGL", "14");
        Education[15] = new ListItem("BHM", "15");
        Education[16] = new ListItem("BVSC", "16");
        Education[17] = new ListItem("CA", "17");
        Education[18] = new ListItem("CS", "18");
        Education[19] = new ListItem("Diploma PG", "19");
        Education[20] = new ListItem("ICWA", "20");
        Education[21] = new ListItem("Integrated PG", "21");
        Education[22] = new ListItem("ITI", "22");
        Education[23] = new ListItem("LLB", "23");
        Education[24] = new ListItem("LLM", "24");
        Education[25] = new ListItem("M.A", "25");
        Education[26] = new ListItem("M.Arch", "26");
        Education[27] = new ListItem("M.Com", "27");
        Education[28] = new ListItem("M.Ed", "28");
        Education[29] = new ListItem("M.Pharma", "29");
        Education[30] = new ListItem("M.Sc", "30");
        Education[31] = new ListItem("M.Tech", "31");
        Education[32] = new ListItem("MBA/PGDM", "32");
        Education[33] = new ListItem("MBBS", "33");
        Education[34] = new ListItem("MCA", "34");
        Education[35] = new ListItem("MCM", "35");
        Education[36] = new ListItem("MPHIL", "36");
        Education[37] = new ListItem("MS", "37");
        Education[38] = new ListItem("MVSC", "38");
        Education[39] = new ListItem("PG Diploma", "39");
        Education[40] = new ListItem("Ph.D/Doctorate", "40");
        Education[41] = new ListItem("Others", "41");
        return Education;
    }

    public static ListItem[] GetLetterStatus()
    {
        ListItem[] LetterStatus = new ListItem[3];
        LetterStatus[0] = new ListItem("Pending Approval", "0");
        LetterStatus[1] = new ListItem("Issued", "1");
        LetterStatus[2] = new ListItem("Cancelled", "2");
        return LetterStatus;
    }

    public static ListItem[] GetAppraisalType()
    {
        ListItem[] AppType = new ListItem[3];
        AppType[0] = new ListItem("Quarterly", "1");
        AppType[1] = new ListItem("Half Yearly", "2");
        AppType[2] = new ListItem("Yearly", "3");
        return AppType;
    }

    public static ListItem[] GetApplicantStatus()
    {
        ListItem[] AppType = new ListItem[11];        
        AppType[0] = new ListItem("Scheduled", "1");
        AppType[1] = new ListItem("No Show", "2");
        AppType[2] = new ListItem("Selected For Next Round", "3");
        AppType[3] = new ListItem("Rescheduled", "4");
        AppType[4] = new ListItem("Interviewed", "5");
        AppType[5] = new ListItem("Cancelled", "6");
        AppType[6] = new ListItem("Selected", "7");
        AppType[7] = new ListItem("Not Selected", "8");
        AppType[8] = new ListItem("Selected For Final Round", "9");
        AppType[9] = new ListItem("Offer Letter Sent", "10");
        AppType[10] = new ListItem("Confirmation Received", "11");
        return AppType;
    }

    public static ListItem[] GetReimburseType()
    {
        ListItem[] AppType = new ListItem[10];
        AppType[0] = new ListItem("Select Reimbursement Type", "0");
        AppType[1] = new ListItem("Accommodation", "1");
        AppType[2] = new ListItem("Internet", "2");
        AppType[3] = new ListItem("Leave Travel Allowance(LTA)", "3");
        AppType[4] = new ListItem("Medical  Allowance(MA)", "4");
        AppType[5] = new ListItem("Mobile", "5");
        AppType[6] = new ListItem("Team Expenses", "6");
        AppType[7] = new ListItem("Telephone", "7");
        AppType[8] = new ListItem("Travel", "8");        
        AppType[9] = new ListItem("Others", "9");
        return AppType;
    }

    public static ListItem[] GetReimburseStatus()
    {
        ListItem[] LeaveStatus = new ListItem[4];
        LeaveStatus[0] = new ListItem("Pending Approval", "0");
        LeaveStatus[1] = new ListItem("Approved");
        LeaveStatus[2] = new ListItem("Cancelled");
        LeaveStatus[3] = new ListItem("Rejected");
        return LeaveStatus;
    }
    public static ListItem[] GetReligion()
    {
        ListItem[] Dept = new ListItem[16];
        Dept[0] = new ListItem("Select Religion", "0");
        Dept[1] = new ListItem("Atheism", "1");
        Dept[2] = new ListItem("Christianity", "2");
        Dept[3] = new ListItem("Islam", "3");
        Dept[4] = new ListItem("Judaism", "4");
        Dept[5] = new ListItem("Bahai Faith", "5");
        Dept[6] = new ListItem("Buddhism", "6");
        Dept[7] = new ListItem("Hinduism", "7");
        Dept[8] = new ListItem("Jainism", "8");
        Dept[9] = new ListItem("Sikhism", "9");
        Dept[10] = new ListItem("Taoism", "10");
        Dept[11] = new ListItem("Shinto", "11");
        Dept[12] = new ListItem("Juche", "12");
        Dept[13] = new ListItem("Chondogyo", "13");
        Dept[14] = new ListItem("Tenrikyo", "14");
        Dept[15] = new ListItem("Cao Dai", "15");



        return Dept;
    }

    public static ListItem[] GetCaste()
    {
        ListItem[] LeaveStatus = new ListItem[7];
        LeaveStatus[0] = new ListItem("General", "0");
        LeaveStatus[1] = new ListItem("OBC");
        LeaveStatus[2] = new ListItem("SC");
        LeaveStatus[3] = new ListItem("ST");
        LeaveStatus[4] = new ListItem("FC");
        LeaveStatus[5] = new ListItem("BC");
        LeaveStatus[6] = new ListItem("MBC");
        return LeaveStatus;
    }

    public static ListItem[] GetCurrency()
    {
        ListItem[] Currency = new ListItem[195];
        Currency[0] = new ListItem("Select", "0");
        Currency[1] = new ListItem("Afghanistan Afghani", "AFN");
        Currency[2] = new ListItem("Albanian Lek", "ALL");
        Currency[3] = new ListItem("Algerian Dinar", "DZD");
        Currency[4] = new ListItem("Andorran Franc", "ADF");
        Currency[5] = new ListItem("Andorran Peseta", "ADP");
        Currency[6] = new ListItem("Angolan Kwanza", "AOA");
        Currency[7] = new ListItem("Angolan New Kwanza", "AON");
        Currency[8] = new ListItem("Argentine Peso", "ARS");
        Currency[9] = new ListItem("Armenian Dram", "AMD");
        Currency[10] = new ListItem("Aruban Florin", "AWG");
        Currency[11] = new ListItem("Australian Dollar", "AUD");
        Currency[12] = new ListItem("Austrian Schilling", "ATS");
        Currency[13] = new ListItem("Azerbaijan Manat", "AZM");
        Currency[14] = new ListItem("Azerbaijan New Manat", "AZN");
        Currency[15] = new ListItem("Bahamian Dollar", "BSD");
        Currency[16] = new ListItem("Bahraini Dinar", "BHD");
        Currency[17] = new ListItem("Bangladeshi Taka", "BDT");
        Currency[18] = new ListItem("Barbados Dollar", "BBD");
        Currency[19] = new ListItem("Belarusian Ruble", "BYR");
        Currency[20] = new ListItem("Belgian Franc", "BEF");
        Currency[21] = new ListItem("Belize Dollar", "BZD");
        Currency[22] = new ListItem("Bermudian Dollar", "BMD");
        Currency[23] = new ListItem("Bhutan Ngultrum", "BTN");
        Currency[24] = new ListItem("Bolivian Boliviano", "BOB");
        Currency[25] = new ListItem("Bosnian Mark", "BAM");
        Currency[26] = new ListItem("Botswana Pula", "BWP");
        Currency[27] = new ListItem("Brazilian Real", "BRL");
        Currency[28] = new ListItem("British Pound", "GBP");
        Currency[29] = new ListItem("Brunei Dollar", "BND");
        Currency[30] = new ListItem("Bulgarian Lev", "BGN");
        Currency[31] = new ListItem("Burundi Franc", "BIF");
        Currency[32] = new ListItem("CFA Franc BCEAO", "XOF");
        Currency[33] = new ListItem("CFA Franc BEAC", "XAF");
        Currency[34] = new ListItem("CFP Franc", "XPF");
        Currency[35] = new ListItem("Cambodian Riel", "KHR");
        Currency[36] = new ListItem("Canadian Dollar", "CAD");
        Currency[37] = new ListItem("Cape Verde Escudo", "CVE");
        Currency[38] = new ListItem("Cayman Islands Dollar", "KYD");
        Currency[39] = new ListItem("Chilean Peso", "CLP");
        Currency[40] = new ListItem("Chinese Yuan Renminbi", "CNY");
        Currency[41] = new ListItem("Colombian Peso", "COP");
        Currency[42] = new ListItem("Comoros Franc", "KMF");
        Currency[43] = new ListItem("Congolese Franc", "CDF");
        Currency[44] = new ListItem("Costa Rican Colon", "CRC");
        Currency[45] = new ListItem("Croatian Kuna", "HRK");
        Currency[46] = new ListItem("Cuban Convertible Peso", "CUC");
        Currency[47] = new ListItem("Cuban Peso", "CUP");
        Currency[48] = new ListItem("Cyprus Pound", "CYP");
        Currency[49] = new ListItem("Czech Koruna", "CZK");
        Currency[50] = new ListItem("Danish Krone", "DKK");
        Currency[51] = new ListItem("Djibouti Franc", "DJF");
        Currency[52] = new ListItem("Dominican R.Peso", "DOP");
        Currency[53] = new ListItem("Dutch Guilder", "NLG");
        Currency[54] = new ListItem("ECU", "XEU");
        Currency[55] = new ListItem("East Caribbean Dollar", "XCD");
        Currency[56] = new ListItem("Ecuador Sucre", "ECS");
        Currency[57] = new ListItem("Egyptian Pound", "EGP");
        Currency[58] = new ListItem("El Salvador Colon", "SVC");
        Currency[59] = new ListItem("Estonian Kroon", "EEK");
        Currency[60] = new ListItem("Ethiopian Birr", "ETB");
        Currency[61] = new ListItem("Euro", "EUR");
        Currency[62] = new ListItem("Falkland Islands Pound", "FKP");
        Currency[63] = new ListItem("Fiji Dollar", "FJD");
        Currency[64] = new ListItem("Finnish Markka", "FIM");
        Currency[65] = new ListItem("French Franc", "FRF");
        Currency[66] = new ListItem("Gambian Dalasi", "GMD");
        Currency[67] = new ListItem("Georgian Lari", "GEL");
        Currency[68] = new ListItem("German Mark", "DEM");
        Currency[69] = new ListItem("Ghanaian Cedi", "GHC");
        Currency[70] = new ListItem("Ghanaian New Cedi", "GHS");
        Currency[71] = new ListItem("Gibraltar Pound", "GIP");
        Currency[72] = new ListItem("Gold (oz.)", "XAU");
        Currency[73] = new ListItem("Greek Drachma", "GRD");
        Currency[74] = new ListItem("Guatemalan Quetzal", "GTQ");
        Currency[75] = new ListItem("Guinea Franc", "GNF");
        Currency[76] = new ListItem("Guyanese Dollar", "GYD");
        Currency[77] = new ListItem("Haitian Gourde", "HTG");
        Currency[78] = new ListItem("Honduran Lempira", "HNL");
        Currency[79] = new ListItem("Hong Kong Dollar", "HKD");
        Currency[80] = new ListItem("Hungarian Forint", "HUF");
        Currency[81] = new ListItem("Iceland Krona", "ISK");
        Currency[82] = new ListItem("Indian Rupee", "INR");
        Currency[83] = new ListItem("Indonesian Rupiah", "IDR");
        Currency[84] = new ListItem("Iranian Rial", "IRR");
        Currency[85] = new ListItem("Iraqi Dinar", "IQD");
        Currency[86] = new ListItem("Irish Punt", "IEP");
        Currency[87] = new ListItem("Israeli New Shekel", "ILS");
        Currency[88] = new ListItem("Italian Lira", "ITL");
        Currency[89] = new ListItem("Jamaican Dollar", "JMD");
        Currency[90] = new ListItem("Japanese Yen", "JPY");
        Currency[91] = new ListItem("Jordanian Dinar", "JOD");
        Currency[92] = new ListItem("Kazakhstan Tenge", "KZT");
        Currency[93] = new ListItem("Kenyan Shilling", "KES");
        Currency[94] = new ListItem("Kuwaiti Dinar", "KWD");
        Currency[95] = new ListItem("Kyrgyzstanian Som", "KGS");
        Currency[96] = new ListItem("Lao Kip", "LAK");
        Currency[97] = new ListItem("Latvian Lats", "LVL");
        Currency[98] = new ListItem("Lebanese Pound", "LBP");
        Currency[99] = new ListItem("Lesotho Loti", "LSL");
        Currency[100] = new ListItem("Liberian Dollar", "LRD");
        Currency[101] = new ListItem("Libyan Dinar", "LYD");
        Currency[102] = new ListItem("Lithuanian Litas", "LTL");
        Currency[103] = new ListItem("Luxembourg Franc", "LUF");
        Currency[104] = new ListItem("Macau Pataca", "MOP");
        Currency[105] = new ListItem("Macedonian Denar", "MKD");
        Currency[106] = new ListItem("Malagasy Ariary", "MGA");
        Currency[107] = new ListItem("Malagasy Franc", "MGF");
        Currency[108] = new ListItem("Malawi Kwacha", "MWK");
        Currency[109] = new ListItem("Malaysian Ringgit", "MYR");
        Currency[110] = new ListItem("Maldive Rufiyaa", "MVR");
        Currency[111] = new ListItem("Maltese Lira", "MTL");
        Currency[112] = new ListItem("Mauritanian Ouguiya", "MRO");
        Currency[113] = new ListItem("Mauritius Rupee", "MUR");
        Currency[114] = new ListItem("Mexican Peso", "MXN");
        Currency[115] = new ListItem("Moldovan Leu", "MDL");
        Currency[116] = new ListItem("Mongolian Tugrik", "MNT");
        Currency[117] = new ListItem("Moroccan Dirham", "MAD");
        Currency[118] = new ListItem("Mozambique Metical", "MZM");
        Currency[119] = new ListItem("Mozambique New Metical", "MZN");
        Currency[120] = new ListItem("Myanmar Kyat", "MMK");
        Currency[121] = new ListItem("NL Antillian Guilder", "ANG");
        Currency[122] = new ListItem("Namibia Dollar", "NAD");
        Currency[123] = new ListItem("Nepalese Rupee", "NPR");
        Currency[124] = new ListItem("New Zealand Dollar", "NZD");
        Currency[125] = new ListItem("Nicaraguan Cordoba Oro", "NIO");
        Currency[126] = new ListItem("Nigerian Naira", "NGN");
        Currency[127] = new ListItem("North Korean Won", "KPW");
        Currency[128] = new ListItem("Norwegian Kroner", "NOK");
        Currency[129] = new ListItem("Omani Rial", "OMR");
        Currency[130] = new ListItem("Pakistan Rupee", "PKR");
        Currency[131] = new ListItem("Palladium (oz.)", "XPD");
        Currency[132] = new ListItem("Panamanian Balboa", "PAB");
        Currency[133] = new ListItem("Papua New Guinea Kina", "PGK");
        Currency[134] = new ListItem("Paraguay Guarani", "PYG");
        Currency[135] = new ListItem("Peruvian Nuevo Sol", "PEN");
        Currency[136] = new ListItem("Philippine Peso", "PHP");
        Currency[137] = new ListItem("Platinum (oz.)", "XPT");
        Currency[138] = new ListItem("Polish Zloty", "PLN");
        Currency[139] = new ListItem("Portuguese Escudo", "PTE");
        Currency[140] = new ListItem("Qatari Rial", "QAR");
        Currency[141] = new ListItem("Romanian Lei", "ROL");
        Currency[142] = new ListItem("Romanian New Lei", "RON");
        Currency[143] = new ListItem("Russian Rouble", "RUB");
        Currency[144] = new ListItem("Rwandan Franc", "RWF");
        Currency[145] = new ListItem("Samoan Tala", "WST");
        Currency[146] = new ListItem("Sao Tome/Principe Dobra", "STD");
        Currency[147] = new ListItem("Saudi Riyal", "SAR");
        Currency[148] = new ListItem("Serbian Dinar", "RSD");
        Currency[149] = new ListItem("Seychelles Rupee", "SCR");
        Currency[150] = new ListItem("Sierra Leone Leone", "SLL");
        Currency[151] = new ListItem("Silver (oz.)", "XAG");
        Currency[152] = new ListItem("Singapore Dollar", "SGD");
        Currency[153] = new ListItem("Slovak Koruna", "SKK");
        Currency[154] = new ListItem("Slovenian Tolar", "SIT");
        Currency[155] = new ListItem("Solomon Islands Dollar", "SBD");
        Currency[156] = new ListItem("Somali Shilling", "SOS");
        Currency[157] = new ListItem("South African Rand", "ZAR");
        Currency[158] = new ListItem("South-Korean Won", "KRW");
        Currency[159] = new ListItem("Spanish Peseta", "ESP");
        Currency[160] = new ListItem("Sri Lanka Rupee", "LKR");
        Currency[161] = new ListItem("St. Helena Pound", "SHP");
        Currency[162] = new ListItem("Sudanese Dinar", "SDD");
        Currency[163] = new ListItem("Sudanese Old Pound", "SDP");
        Currency[164] = new ListItem("Sudanese Pound", "SDG");
        Currency[165] = new ListItem("Suriname Dollar", "SRD");
        Currency[166] = new ListItem("Suriname Guilder", "SRG");
        Currency[167] = new ListItem("Swaziland Lilangeni", "SZL");
        Currency[168] = new ListItem("Swedish Krona", "SEK");
        Currency[169] = new ListItem("Swiss Franc", "CHF");
        Currency[170] = new ListItem("Syrian Pound", "SYP");
        Currency[171] = new ListItem("Taiwan Dollar", "TWD");
        Currency[172] = new ListItem("Tajikistani Somoni", "TJS");
        Currency[173] = new ListItem("Tanzanian Shilling", "TZS");
        Currency[174] = new ListItem("Thai Baht", "THB");
        Currency[175] = new ListItem("Tonga Pa'anga", "TOP");
        Currency[176] = new ListItem("Trinidad/Tobago Dollar", "TTD");
        Currency[177] = new ListItem("Tunisian Dinar", "TND");
        Currency[178] = new ListItem("Turkish Lira", "TRY");
        Currency[179] = new ListItem("Turkish Old Lira", "TRL");
        Currency[180] = new ListItem("Turkmenistan Manat", "TMM");
        Currency[181] = new ListItem("Turkmenistan New Manat", "TMT");
        Currency[182] = new ListItem("Uganda Shilling", "UGX");
        Currency[183] = new ListItem("Ukraine Hryvnia", "UAH");
        Currency[184] = new ListItem("Uruguayan Peso", "UYU");
        Currency[185] = new ListItem("Utd. Arab Emir. Dirham", "AED");
        Currency[186] = new ListItem("Uzbekistan Som", "UZS");
        Currency[187] = new ListItem("Vanuatu Vatu", "VUV");
        Currency[188] = new ListItem("Venezuelan Bolivar", "VEB");
        Currency[189] = new ListItem("Venezuelan Bolivar Fuerte", "VEF");
        Currency[190] = new ListItem("Vietnamese Dong", "VND");
        Currency[191] = new ListItem("Yemeni Rial", "YER");
        Currency[192] = new ListItem("Yugoslav Dinar", "YUN");
        Currency[193] = new ListItem("Zambian Kwacha", "ZMK");
        Currency[194] = new ListItem("Zimbabwe Dollar", "ZWD");
        return Currency;
    }

    public static ListItem[] Gethrworkdays()
    {
        ListItem[] work = new ListItem[4];
        work[0] = new ListItem("Select Work Day", "0");
        work[1] = new ListItem("Full Day ", "1");
        work[2] = new ListItem("Half Day", "2");
        work[3] = new ListItem("Weekend", "3");
        return work;
    }
    public static ListItem[] Gethrworkmonth()
    {
        ListItem[] month = new ListItem[12];
        month[0] = new ListItem("Jan", "0");
        month[1] = new ListItem("Feb", "1");
        month[2] = new ListItem("Mar", "2");
        month[3] = new ListItem("Apr", "3");
        month[4] = new ListItem("May", "4");
        month[5] = new ListItem("Jun", "5");
        month[6] = new ListItem("Jul", "6");
        month[7] = new ListItem("Aug", "7");
        month[8] = new ListItem("Sep", "8");
        month[9] = new ListItem("Oct", "9");
        month[10] = new ListItem("Nov", "10");
        month[11] = new ListItem("Dec", "11");
        return month;
    }

    public static void GetHRMSignatory()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string query = "select a.empname,a.empid from hr_empinfo a,HR_signatory b where a.EMPID=b.EMPID and b.entitycode=:ventitycode and a.status=:vstatus order by a.empname asc ";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        cmd.Parameters.Add("vstatus", "Active");
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_HRMSignatory";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static void GetHRMJobRoleBasicsal()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        string query = "SELECT JOBROLE,MINBASICSAL,INCSTEP FROM HR_PAYSCALE WHERE entitycode=:ventitycode order by JOBROLE ";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);        
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_HRMJobRolBasicSal";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static void GetTaxationData()
    {
       
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        int cur_year = DateTime.Now.Year;
        string query = "SELECT * FROM TAXATION_MASTER WHERE country='India' AND FIN_YEAR LIKE '%'||:param1||'%' AND FIN_YEAR LIKE '%'||:param2||'%' ";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@param1", cur_year);
        cmd.Parameters.Add("@param2", cur_year+1);        
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = "HRMTaxation";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static void IsSalaryGenerated()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        int cur_year = DateTime.Now.Year;
        string query = "SELECT * FROM HR_SALARY_GENERATE where entitycode=:ventitycode";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_HRMSalaryGenerated";        
        HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
       
    }

    public static void Resetempleave()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        string connString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        OracleConnection conn = new OracleConnection(connString);
        // string selectQuery = "SELECT ENTITYCODE,TO_CHAR(TO_DATE('01/'||TO_CHAR(TO_DATE(LEAVEMONTH,'mm'),'MM')||TO_CHAR(SYSDATE,'yyyy'),'dd/MM/yyyy'),'dd/MM/yyyy')LEAVEMONTH,TO_CHAR(RESETDATE,'dd/MM/yyyy')RESETDATE,CASE WHEN RESETDATE IS NULL THEN TO_CHAR(TO_DATE('01/'||TO_CHAR(TO_DATE(LEAVEMONTH,'mm'),'MM')||TO_CHAR(SYSDATE,'yyyy'),'dd/MM/yyyy'),'dd/MM/yyyy') ELSE '01'||SUBSTR(TO_CHAR(ADD_MONTHS(RESETDATE,12),'dd/MM/yyyy'),3,10) END  NEXTYEAR FROM HR_EMPENTITLED WHERE entitycode=:ventitycode";
        string selectQuery = "SELECT ENTITYCODE,TO_CHAR(TO_DATE('01/'||TO_CHAR(TO_DATE(LEAVEMONTH+1,'mm'),'MM')||TO_CHAR(SYSDATE,'yyyy'),'dd/MM/yyyy'),'dd/MM/yyyy')LEAVEMONTH ,NEXTRESET FROM HR_EMPENTITLED WHERE entitycode=:ventitycode";
        OracleCommand cmd = new OracleCommand(selectQuery, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        OracleDataAdapter EntityAdpt = new OracleDataAdapter(cmd);
        EntityAdpt.Fill(EntityDT);
        string cachekey = entitycode + "_HRResetLeave";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static void GetHRMActiveEmployees()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();        
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string query = "SELECT b.EMPID,b.EMPNAME,JOBROLE,b.EMP_MOB,a.EMPTYPE  FROM HR_EMPJOB a,HR_EMPINFO b WHERE a.empid=b.empid AND entitycode=:ventitycode and STATUS=:vSTATUS order by LOWER(b.EMPNAME) asc";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);
        cmd.Parameters.Add("vSTATUS", "Active");
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_HRMAllActiveEmp";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public static void GetHRMJobRoleAsHR()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        DataTable EntityDT = new DataTable();
        OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        string query = "SELECT JOBROLE FROM HR_JOBROLEASHR WHERE entitycode=:ventitycode";
        OracleCommand cmd = new OracleCommand(query, conn);
        cmd.Parameters.Add("@ventitycode", entitycode);        
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        adpt.Fill(EntityDT);
        string cachekey = entitycode + "_HRMJobAsHR";
        if (EntityDT.Rows.Count > 0)
        {
            string jobroles = EntityDT.Rows[0].ItemArray.GetValue(0).ToString();
            HttpRuntime.Cache.Insert(cachekey, jobroles, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }
}
