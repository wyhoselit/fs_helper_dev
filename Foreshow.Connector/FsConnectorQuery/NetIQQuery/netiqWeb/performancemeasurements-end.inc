<SCRIPT LANGUAGE="Javascript">
var endDate = new Date();
//document.writeln("client measurement: " + (endDate.valueOf() - beginDate.valueOf())/1000 + " seconds")
</SCRIPT>

<%
endDate = now
nDiff = DateDiff("s", beginDate, endDate)
'Response.write("<BR>Server measurement: " & nDiff & " seconds<BR>")
%>