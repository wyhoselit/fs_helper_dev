<%
action = Request("action")
dataIDs = request("dataIDs")
'Response.write("action: "&action&"<p>")
'Response.write("dataIDs: "&dataIDs&"<p>")
'	Response.write(Session("GraphPersist"))
if (action = "store") then
	'Response.write("storing data<p>")
	Session("GraphPersist") = dataIDs
	Response.write("stored data: "&dataIDS&"<p>")
elseif (action = "retrieve") then
	Response.write(Session("GraphPersist"))
'	Response.write("23,24,25")
end if
%>
<p>