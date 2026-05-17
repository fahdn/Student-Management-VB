' =========================
' DatabaseHelper.vb
' =========================
Imports System.Data
Imports System.Data.SqlClient

Public Class DatabaseHelper

    Private Shared ReadOnly _connectionString As String = My.Settings.connectionString

    Public Shared Function GetConnection() As SqlConnection
        Return New SqlConnection(_connectionString)
    End Function

    ''' <summary>
    ''' Adds an nvarchar parameter for Unicode text (Arabic etc.). Matches SQL Server nvarchar columns.
    ''' Use maxLen = -1 for nvarchar(MAX); otherwise matches column length (e.g. 255).
    ''' </summary>
    Public Shared Sub AddNvarchar(cmd As SqlCommand, parameterName As String, value As String, Optional maximumLength As Integer = -1)
        Dim param As SqlParameter
        If maximumLength < 0 Then
            param = New SqlParameter(parameterName, SqlDbType.NVarChar, -1)
        Else
            param = New SqlParameter(parameterName, SqlDbType.NVarChar, maximumLength)
        End If
        param.Value = If(value Is Nothing, CType(DBNull.Value, Object), value)
        cmd.Parameters.Add(param)
    End Sub

End Class