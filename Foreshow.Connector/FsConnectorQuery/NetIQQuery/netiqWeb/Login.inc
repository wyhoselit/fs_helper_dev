<%
' parameters:
'bSingleRepository
'szErrorMessage

' nCookie is:
' -1: don't show any cookie information
' 0: cookie isn't available, but give the option to store a cookie
' 1: cookie is alive and well.  Show option to login using cookie
Function CreateComplicatedLogin(ByVal bSingleRepository, ByVal szError, ByVal szAction, ByVal szRootPath, ByVal szDefaultUser, ByVal szDefaultServer, ByVal szDefaultRepository, ByVal bUseNTAuthentication, ByVal nCookie, ByVal bRememberMe)
'Session("new_console") = true
'if Session("new_console") = True Then
	szDarkClass = "DarkPurpleBackground"
	szBorderClass = "DarkPurpleBorder"
	szLightClass = "LightPurpleBackground"
'else
'	szDarkClass = "DarkGreenBackground"
'	szBorderClass = "DarkGreenBorder"
'	szLightClass = "LightGreenBackground"
'End if
%>
<CENTER>
<TABLE BORDER=0 CELLPADDING=0 CELLSPACING=0>
<TR>
<TD>

<TABLE BORDER=0 CELLPADDING=0 CELLSPACING=0 >
<TR>
<TD WIDTH=160 COLSPAN=2>&nbsp;</TD>
<TD class=<%=szDarkClass%> WIDTH=145 HEIGHT=45 VALIGN=CENTER ALIGN=MIDDLE ROWSPAN=2>
<IMG SRC="<%=szRootPath%>images/netiqlogotopwhite.GIF" ALT="<%=SC_NETIQ%>"></TD>

</TR>
<TR>
<TD class=<%=szDarkClass%> WIDTH=340 ALIGN=LEFT VALIGN=MIDDLE>
<B>
<FONT FACE="Arial, Helvetica, Geneva" SIZE=2 COLOR="#ffffff">
<%
	bIsReports = false
	bIsReports = Session("bAMReports")
	Response.write "&nbsp;"
	if bIsReports = true Then		
		Response.Write SC_REPORT_VIEWER_LOGIN
	else		
		Response.Write SC_OPERATOR_CONSOLE_LOGIN
	end if
%>
</FONT>
</B>
</TD>
</TR>
</TABLE>

</TD>
</TR>
<TR>
<TD>
<TABLE 
 BORDERCOLOR=#6666cc
WIDTH=108 BORDER=1 CELLPADDING=0 CELLSPACING=0><TR><TD ALIGN=left>
<%
if Len(szError) > 0 Then
%>
<TABLE class="<%=szLightClass%>" WIDTH=100%>

<TR class="<%=szLightClass%>">
<TD class="<%=szLightClass%>">
<%
	Response.write("<FONT size=-1>")
	Response.write(SC_LOGIN_ERROR & ": ")
	Response.write("</FONT>")
	If (Session("AutoLoginError") = True) Then
		Response.write("<FONT size=-1 COLOR=#0000ff>")
		Response.write(SC_AUTOLOGIN_FAILED)
		Response.write("</FONT>")
		Session("AutoLoginError") = False
	End if
	Response.write("<FONT size=-1 COLOR=#ff0000>")
	Response.write(szError)
	Response.write("</FONT>")
%>
</TD>
</TR>
</TABLE>
<%
end if
%>
<TABLE WIDTH=482 BORDER=0 CELLPADDING=0 CELLSPACING=0>
<TR>
<TD class="<%=szLightClass%>" WIDTH=570 ALIGN=left><FONT SIZE=2>
<BR>
	<CENTER>
<!-- was 250 -->
<TABLE BORDER=0 WIDTH=80%>
<FORM METHOD=POST NAME=form1 ACTION=<%=szAction%>>
<%
if nCookie = 1 Then
'cookie exists, allow user to login automatically
	if session("logoff") = true then
		szMessage = SC_YOU_HAVE_SUCCESSFULLY_LOGGED_OFF
		session("logoff") = false
	Else
		szMessage = SC_WELCOME_BACK_TO_APPMANAGER_ON & " \\" & Session("Machine") & "\" & Session("Repository") & "!"
	End if
%>
<TR>
	<TD ALIGN="CENTER"><b><%=szMessage%></TD>
</TR>
<TR><TD>&nbsp;</TD></TR>
<TR>
			<TD ALIGN="CENTER"><INPUT TYPE="SUBMIT" NAME="DataAction" VALUE="<%=SC_LOGON%>"></TD>
</TR>
<TR><TD COLSPAN=100%>&nbsp</TD></TR>
<TR><TD COLSPAN=100%><HR></TD></TR>
<TR>
	<TD ALIGN="CENTER"><a href="login.asp?DataAction=different"><B>Sign in as a different user or to a different repository</a></TD>
</TR>
<TR><TD COLSPAN=100%>&nbsp</TD></TR>
<%
End if
' no cookie, normal login
if nCookie <> 1 Then
	if bUseNTAuthentication Then
		szNTAuthenticationChecked = " CHECKED "
		szSQLServerAuthenticationChecked = ""
	else
		szNTAuthenticationChecked = ""
		szSQLServerAuthenticationChecked = " CHECKED "
	End if
	if bRememberMe Then
		szRememberMeChecked = " CHECKED "
	End if
%>
		<TR>
			<TD WIDTH=30% ALIGN="RIGHT" NOWRAP><font size=5>&nbsp<font size=3><LABEL FOR="SERVER"><%=SC_SERVER%>:</LABEL></font></td>
			<TD WIDTH=70% VALIGN="bottom" ALIGN="LEFT" NOWRAP>
			<INPUT
			<%
			if bSingleRepository = True Then
				Response.write("READONLY")
			End if
			%>
			ID="SERVER" TYPE="TEXT" SIZE="25" NAME="MACHINE" VALUE="<%=szDefaultServer%>"> 
			</TD>
		</TR>
		<TR>
			<TD WIDTH=30% ALIGN="RIGHT" NOWRAP><font size=5>&nbsp<font size=3><LABEL FOR="REPOSITORY"><%=SC_REPOSITORY%>:</LABEL></font></TD>
			<TD WIDTH=70% VALIGN="bottom" ALIGN="LEFT" NOWRAP>
			<INPUT 
			<%
			if bSingleRepository = True Then
				Response.write("READONLY")
			End if
			%>
			ID="REPOSITORY" TYPE="TEXT" SIZE="25" NAME="DATABASE" VALUE="<%=szDefaultRepository%>">
			</TD>
		</TR>

<TR>
<TD COLSPAN=100%>
<HR>
</TD>
</TR>
<TR><TD colspan=2>
<%=SC_CONNECTION_INFORMATION%>:
</TD></TR>
<TR><TD colspan=2>
<font size=-1>
<span id="NTAUTHENTICATION_SPAN"><INPUT ID="WINDOWS_AUTHENTICATION" TYPE="Radio" Name="use_windows_authentication" <%=szNTAuthenticationChecked%> VALUE="1" onclick="OnAuthenticationChange(this);"><LABEL FOR="WINDOWS_AUTHENTICATION"><%=SC_USE_WINDOWS_AUTHENTICATION%></LABEL></INPUT></SPAN>
</TD></TR>
<TR><TD colspan=2>
<font size=-1>
<span id="SQLAUTHENTICATION_SPAN"><INPUT ID="SQL_AUTHENTICATION" TYPE="Radio" Name="use_windows_authentication" <%=szSQLServerAuthenticationChecked%> VALUE="0" onclick="OnAuthenticationChange(this)";><LABEL FOR="SQL_AUTHENTICATION"><%=SC_USE_SQL_AUTHENTICATION%></LABEL></INPUT></SPAN>
</TD></TR>

		<TR>
			<TD VALIGN="bottom" ALIGN="RIGHT" NOWRAP><font
			size=5>&nbsp<font size=3><SPAN ID="SC_NAME_SPAN"><LABEL FOR="USER"><%=SC_LOGIN_NAME%>:</LABEL></SPAN></font></td>
			<TD VALIGN="bottom" ALIGN="LEFT" NOWRAP>
<SPAN ID="user_span">

						<INPUT ID="USER"
			TYPE="TEXT" SIZE="25"
			style="font-size=x-small"
			NAME="USERNAME" VALUE="<%=szDefaultUser%>">
</SPAN>
			
			</TD>
		</TR>

		<TR>
			<TD ALIGN="RIGHT" NOWRAP><font size=5>&nbsp<SPAN ID="SC_PASSWORD_SPAN"><font size=3><LABEL FOR="PASSWORD"><%=SC_PASSWORD%>:</LABEL></SPAN></font></TD>
			<TD VALIGN="bottom" ALIGN="LEFT" NOWRAP>
			<INPUT ID="PASSWORD"
			 TYPE="PASSWORD" SIZE="11" NAME="PASSWORD"></TD>
		</TR>
<%
if nCookie = 0 Then
%>
<TR><TD>&nbsp;</TD></TR>
<TR><TD colspan=2>
<font size=-1>
<INPUT ID="RememberMe" TYPE="Checkbox" Name="RememberMe" VALUE="1" <%=szRememberMeChecked%>><LABEL FOR="RememberMe"><%=SC_REMEMBER_MY_ID_ON_THIS_COMPUTER%></LABEL></INPUT>
</TD></TR>
<%
End if
if Len(szAction) > 0 Then
%>
		<TR>	
			<TD> &nbsp;</TD>
			<TD ALIGN="RIGHT"><INPUT onClick="JavaScript:return ValidateInput();" TYPE="SUBMIT" NAME="DataAction" VALUE="<%=SC_LOGON%>"></TD>
		</TR>
		<TR><TD>&nbsp</TD></TR>
<%
End if
%>
<%
End if
%>
	</FORM>
</TABLE>
<%
if Len(szAction) > 0 Then
%>
<TABLE>
<FONT SIZE=1 FACE="Arial, Helvetica"><%=SC_COPYRIGHT%></FONT>
</TABLE>
<%
End if
%>

</TABLE>

</TABLE>

</TD>
</TR>
</TABLE>
</CENTER>
</BODY>
</HTML>
<SCRIPT LANGUAGE="JavaScript">
function Clear()
{
	document.forms[0].USERNAME.value = "";
	document.forms[0].MACHINE.value = "";
	document.forms[0].DATABASE.value = "";
}

function IsFilled(input)
{
	return(input.value.length!=0);
}


function ValidateInput() 
{				
	// check the machine field
	if(!IsFilled(document.form1.MACHINE))
	{
		alert("<%=SC_SERVER_FIELD_CANNOT_BE_BLANK%>")
		document.form1.MACHINE.focus();
		return false;
	}

	// check the database field
	if(!IsFilled(document.form1.DATABASE))
	{
		alert("<%=SC_REPOSITORY_FIELD_CANNOT_BE_BLANK%>");
		document.form1.DATABASE.focus();
		return false;
	}

	// check the username field	
	if(document.form1.use_windows_authentication[1].checked && !IsFilled(document.form1.USERNAME))
	{
		alert("<%=SC_LOGIN_NAME_FIELD_CANNOT_BE_BLANK%>")
		document.form1.USERNAME.focus();
		return false;
	}
	document.form1.PASSWORD.value=xor_str(document.form1.PASSWORD.value); //ENG193525
	// all is OK - go ahead and submit
	document.form1.submit();
}
function xor_str(to_enc)//ENG193525
{
	var xor_key=6
	var the_res="";//the result will be here
	for(i=0;i<to_enc.length;++i)
	{
		the_res+=String.fromCharCode(xor_key^to_enc.charCodeAt(i));
	}
	return the_res;
}

function OnAuthenticationChange(control)
{
	
	var bDisplayUserField;
	bDisplayUserField = true;
	if (control == null)
	{
		control = document.form1.use_windows_authentication[0];

		if (control.checked)
		{
			bDisplayUserField = false;
		}
	}
	else
	{
		if (control.value == 1)
		{
			bDisplayUserField = false;
		}
	}
	if (!bDisplayUserField)
	{
		//NN6 compatability
		document.form1.USERNAME.style.display = "none";
		document.getElementById("SC_NAME_SPAN").style.display = "none";
		document.form1.PASSWORD.style.display = "none";
		document.getElementById("SC_PASSWORD_SPAN").style.display = "none";
//		document.form1.USERNAME.style.display = "none";
//		SC_NAME_SPAN.style.display = "none";
//		document.form1.PASSWORD.style.display = "none";
//		SC_PASSWORD_SPAN.style.display = "none"
	}
	else
	{
		//NN6 compatability
		document.form1.USERNAME.style.display = "inline";
		document.getElementById("SC_NAME_SPAN").style.display = "inline";
		document.form1.PASSWORD.style.display = "inline";
		document.getElementById("SC_PASSWORD_SPAN").style.display = "inline";
//		document.form1.USERNAME.style.display = "inline";
//		SC_NAME_SPAN.style.display = "inline";
//		document.form1.PASSWORD.style.display = "inline";
//		SC_PASSWORD_SPAN.style.display = "inline"
	}
}

<%
	if (bSingleRepository = False and Len(szError) = 0) Then 
'		Response.write "Clear();"
	End if
%>

function OnLoad()
{
	
<%
If nCookie <> 1 Then
%>
	OnAuthenticationChange(null);
<%
End if
%>

	if (!IsIE())
	{
		document.getElementById("NTAUTHENTICATION_SPAN").style.display = "none";
		document.getElementById("SQLAUTHENTICATION_SPAN").style.display = "none";

	}
	else
	{
	}
}

OnLoad()

</SCRIPT>
<%
End Function

Function CreateLogin(ByVal bSingleRepository, ByVal szError, szAction)
	Dim szErrorCookie, szMachine, szDatabase, bNTAuthentication
	nCookie = -1
	szMachine = ""
	szDatabase = ""
	bNTAuthentication = false
	Session("cookielogin") = false
' see if there's a login cookie
	if IsCookieEnabled() Then
		nCookie = 0
		szEncryptedCookie = Request.Cookies("AppManagerWebconsoleTracking")
		if Len(szEncryptedCookie) > 0 Then
'			Response.write szEncryptedCookie
			szCookie = Scramble(szEncryptedCookie)
			szLoginArray = Split(szCookie, Chr(11))
			if UBound(szLoginArray) = 4 Then
				szMachine = szLoginArray(0)
				szDatabase = szLoginArray(1)
				szUser = szLoginArray(2)
				szPassword = szLoginArray(3)
				bNTAuthentication = CBool(szLoginArray(4))
				szErrorCookie = VerifyConnection(szUser, szPassword, szMachine, szDatabase, bNTAuthentication)
				if Len(szErrorCookie) = 0 Then
' login via cookie was successful
					nCookie = 1
					Session("cookielogin") = true
					Session("UserName") = szUser
					Session("Password") = szPassword
					Session("Machine") = szMachine
					Session("Repository") = szDatabase
					Session("UseNTAuthentication") = bNTAuthentication
				else
					Response.Cookies("AppManagerWebconsoleTracking") = ""
				End if
			End if
		End if
	else 'only search for machine and database name in cookie
		szEncryptedCookie = Request.Cookies("AppManagerWebconsoleTracking")
		if Len(szEncryptedCookie) > 0 Then
'			Response.write szEncryptedCookie
			szCookie = Scramble(szEncryptedCookie)
			if Len(szCookie) > 0 then
				szLoginArray = Split(szCookie, Chr(11))
				if UBound(szLoginArray) = 2 Then
					szMachine = szLoginArray(0)
					szDatabase = szLoginArray(1)
					bNTAuthentication = CBool(szLoginArray(2))
				end if
			else
			'Hmm.. something is wrong with the cookie
				'Response.Cookies("AppManagerWebconsoleTracking") = ""
			end if
		end if
	End if
	
	if Len(Session("QDB_RuntimeMachineName")) > 0 or Len(Session("QDB_RuntimeDatabase")) > 0 then
		szMachine = Session("QDB_RuntimeMachineName")
		szDatabase = Session("QDB_RuntimeDatabase")
		if Len(Session("NTAuthentication")) > 0 Then
			bNTAuthentication = Session("NTAuthentication")
		else
			bNTAuthentication = false
		End if
	end if
	
	if Len(Session("RememberMe")) = 0 Then
		Session("RememberMe") = False
	End if
	CreateComplicatedLogin bSingleRepository, szError, szAction, "", Session("QDB_RuntimeUserName"), szMachine, szDatabase, bNTAuthentication, nCookie, Session("RememberMe")
End Function

Function CreateWizardLogin(ByVal szError, ByVal szUserName, szMachine, szDatabase)
'Response.write "<br>szError: "&szError
	nCookie = -1
	CreateComplicatedLogin false, szError, "", "../", szUserName, szMachine, szDatabase, false, nCookie, false
End Function

%>
