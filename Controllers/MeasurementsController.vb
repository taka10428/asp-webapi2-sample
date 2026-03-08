Imports System.Net
Imports System.Net.Http
Imports System.Web.Http

Namespace Controllers

    Public Class MeasurementsController
        Inherits ApiController

        '' GET api/measurements
        <HttpGet>
        <Route("api/measurements")>
        Public Function GetAll() As IHttpActionResult

            Dim measurments As New List(Of Measurement) From {
                New Measurement With {.Id = 1, .Category = "Lenth", .Value = 100},
                New Measurement With {.Id = 2, .Category = "Width", .Value = 300},
                New Measurement With {.Id = 3, .Category = "Height", .Value = 50}
                }

            Debug.WriteLine("GET api/measurements")

            If measurments.Count > 0 Then
                Return Ok(measurments)
            Else
                Return NotFound()
            End If

        End Function

        '' GET api/measurements/{id}
        <HttpGet>
        <Route("api/measurements/{id}")>
        Public Function GetMeasurement(ByVal id As Integer) As IHttpActionResult

            Dim measurments As New List(Of Measurement) From {
                New Measurement With {.Id = 1, .Category = "Lenth", .Value = 100},
                New Measurement With {.Id = 2, .Category = "Width", .Value = 300},
                New Measurement With {.Id = 3, .Category = "Height", .Value = 50}
                }

            Debug.WriteLine("GET api/measurements/" & id.ToString)

            If measurments.Any(Function(x) x.Id = id) Then
                Return Ok(measurments.Where(Function(x) x.Id = id).FirstOrDefault)
            Else
                Return NotFound()
            End If

        End Function

        '' POST api/measurements
        <HttpPost>
        <Route("api/measurements")>
        Public Function PostMeasurement(ByVal measurment As Measurement) As HttpResponseMessage

            Debug.WriteLine("POST api/measurements")
            Debug.WriteLine("[request parameter]")
            Debug.WriteLine("Id : " & measurment.Id.ToString)
            Debug.WriteLine("Category : " & measurment.Category)
            Debug.WriteLine("Value : " & measurment.Value.ToString)

            Dim message As String = "This message is returned by HttpResponseMessage."
            message &= vbNewLine & "Id : " & measurment.Id.ToString
            message &= vbNewLine & "Category : " & measurment.Category
            message &= vbNewLine & "Value : " & measurment.Value.ToString

            Dim response As HttpResponseMessage = Request.CreateResponse(HttpStatusCode.OK)
            response.Content = New StringContent(message, System.Text.Encoding.UTF8, "text/plain")

            Return response

        End Function

    End Class
End Namespace