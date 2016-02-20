<%
Function CloseParentAndSubmit()
%>
<SCRIPT LANGUAGE="javascript">
<!--
parent.window.opener.document.form1.submit();
parent.close();
//-->
</SCRIPT>
<%
    Response.end
End Function
%>
