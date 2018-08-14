Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.ComponentModel

Namespace StandardUnits
    ''' <summary>
    ''' This class handles Customer Generated Calculations.
    ''' </summary>
    Public Class SpecialCalculations

        ''' <summary>
        ''' Example...
        ''' Returns the Sum of the specified numbers.
        ''' </summary>
        ''' <param name="Value1"></param>
        ''' <param name="Value2"></param>
        ''' <param name="Result"></param>
        <Description("Returns the Sum of the specified numbers."), Category("Simple Math Functions")>
        Public Shared Sub Add(Value1 As Double, Value2 As Double, ByRef Result As Double)
            Result = Value1 + Value2
        End Sub

    End Class

End Namespace
