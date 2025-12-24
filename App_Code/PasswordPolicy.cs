using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web;

/// <summary>
/// Summary description for PasswordPolicy
/// </summary>
public class PasswordPolicy
{
    public PasswordPolicy()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    private static int Minimum_Length = 8;
    private static int Upper_Case_length = 1;
    private static int Lower_Case_length = 1;
    private static int NonAlpha_length = 1;
    private static int Numeric_length = 1;

    public bool IsValid(string Password)
    {
        if (Password.Length < Minimum_Length)
            return false;
        if (UpperCaseCount(Password) < Upper_Case_length)
            return false;
        if (LowerCaseCount(Password) < Lower_Case_length)
            return false;
        if (NumericCount(Password) < 1)
            return false;
        if (NonAlphaCount(Password) < NonAlpha_length)
            return false;
        return true;
    }

    private static int UpperCaseCount(string Password)
    {
        return Regex.Matches(Password, "[A-Z]").Count;
    }

    private static int LowerCaseCount(string Password)
    {
        return Regex.Matches(Password, "[a-z]").Count;
    }
    private static int NumericCount(string Password)
    {
        return Regex.Matches(Password, "[0-9]").Count;
    }
    private static int NonAlphaCount(string Password)
    {
        //!@#$&*-_
        return Regex.Matches(HttpUtility.HtmlEncode(Password), @"[^0-9a-zA-Z `~%^()+={}\\|;:'&quot;,<.>/?\[\]]").Count;
    }

}