<SCRIPT LANGUAGE=JScript>
var count = 1
function StartTimer()
{
	if (++count<=2)
		setTimeout("StartTimer()",999)
	else
	{
		count=1
		RefreshImages()
		//RefreshPage()
	}
}

function RefreshPage()
{
	document.location.reload()
}

var graphicsCount = 0
var nIndex=0
function RefreshImages()
{
	graphicsCount = document.images.length
	
	for( nIndex=0; nIndex<graphicsCount; nIndex++)
	{				
		var newDateObj = new Date()
		var myImage = new Image()			
		//myImage.src = document.images[nIndex].src + "?time="  + newDateObj.getTime()
		myImage.src = document.images[nIndex].src 
		//alert( document.images[nIndex].src )		
		//document.images[nIndex].src = "fred.jpg"
		//alert(	document.images[nIndex].complete )

		//'var img = new Image()
		//'img.onload = doReadyImage
	

		//alert(myImage.readyState)
//		if( myImage.readyState == "complete" )
		//{			
	//document.images[nIndex].src = document.images[nIndex].src + "?time="  + newDateObj.getTime()
	document.images[nIndex].src = myImage.src	
	//	}				
	}
	StartTimer()
}

function InitChart() {
	var False = 0
	var True = 1
	var nSeries1

	AMChart1.SetRenderSize(400,300)
	AMChart1.ColorScheme = "Custom1"
	AMChart1.SetRotation( 30, 345 )	

	nSeries1 = AMChart1.EstablishSeries("Sample Data 1", 0, 0, 10)

	var nTime = 949941110
	AMChart1.InsertDataPoint( nSeries1, 0, nTime + 0, False )
    AMChart1.InsertDataPoint( nSeries1, 10, nTime + 10, False )
    AMChart1.InsertDataPoint( nSeries1, 20, nTime + 20, False )
    AMChart1.InsertDataPoint( nSeries1, 10, nTime + 30, False )
    AMChart1.InsertDataPoint( nSeries1, 20, nTime + 40, False )
    AMChart1.InsertDataPoint( nSeries1, 30, nTime + 50, False )
    AMChart1.InsertDataPoint( nSeries1, 20, nTime + 60, False )
    AMChart1.InsertDataPoint( nSeries1, 40, nTime + 70, False )
    AMChart1.InsertDataPoint( nSeries1, 30, nTime + 80, False )
    AMChart1.InsertDataPoint( nSeries1, 50, nTime + 90, False )
    AMChart1.InsertDataPoint( nSeries1, 40, nTime + 100, False )
    AMChart1.InsertDataPoint( nSeries1, 60, nTime + 110, False )
    AMChart1.InsertDataPoint( nSeries1, 65, nTime + 120, False )
    AMChart1.InsertDataPoint( nSeries1, 60, nTime + 130, False )
    AMChart1.InsertDataPoint( nSeries1, 65, nTime + 140, False )
    AMChart1.InsertDataPoint( nSeries1, 70, nTime + 150, False )
    AMChart1.InsertDataPoint( nSeries1, 70, nTime + 160, False )
    AMChart1.InsertDataPoint( nSeries1, 75, nTime + 170, False )
    AMChart1.InsertDataPoint( nSeries1, 70, nTime + 180, False )
    AMChart1.InsertDataPoint( nSeries1, 80, nTime + 190, False )
    AMChart1.InsertDataPoint( nSeries1, 95, nTime + 200, False )
    AMChart1.InsertDataPoint( nSeries1, 90, nTime + 210, False )
    AMChart1.InsertDataPoint( nSeries1, 95, nTime + 220, True )

	var nSeries2
	nSeries2 = AMChart1.EstablishSeries("Sample Data Series 2", 0, 1, 5)

//    AMChart1.InsertDataPoint( nSeries2, 85, nTime + 170, False )
//    AMChart1.InsertDataPoint( nSeries2, 80, nTime + 175, False )
//    AMChart1.InsertDataPoint( nSeries2, 90, nTime + 180, False )
//    AMChart1.InsertDataPoint( nSeries2, 100, nTime + 185, True )

	for (i = 0; i < 50; i++) 
	{   
		AMChart1.InsertDataPoint( nSeries2, Math.random()*100, nTime + (i*5), False )
	}
    AMChart1.InsertDataPoint( nSeries2, 100, nTime + 185, True )

    
    //AMChart1.RebuildScene()
    AMChart1.RefreshGraph()
	AMChart1.RenderScene()

	AMChart1.ZoomNormal()
}

function RotateChart() {
	AMChart1.BeginRotate()
}

</SCRIPT>
