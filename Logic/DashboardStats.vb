Imports System.Data.SqlClient

Public Class DashboardStats

    Public Shared Function GetStudentCount() As Integer
        Return GetScalarInt("SELECT COUNT(*) FROM students")
    End Function

    Public Shared Function GetMaterialCount() As Integer
        Return GetScalarInt("SELECT COUNT(*) FROM materials")
    End Function

    Public Shared Function GetPassRate() As Double
        Const sql As String =
            "SELECT CASE WHEN COUNT(*) = 0 THEN 0 " &
            "ELSE CAST(SUM(CASE WHEN grade >= 60 THEN 1 ELSE 0 END) AS FLOAT) / COUNT(*) * 100 END " &
            "FROM grades"
        Return GetScalarDouble(sql)
    End Function

    Public Shared Function GetFailRate() As Double
        Const sql As String =
            "SELECT CASE WHEN COUNT(*) = 0 THEN 0 " &
            "ELSE CAST(SUM(CASE WHEN grade < 60 THEN 1 ELSE 0 END) AS FLOAT) / COUNT(*) * 100 END " &
            "FROM grades"
        Return GetScalarDouble(sql)
    End Function

    Private Shared Function GetScalarInt(sql As String) As Integer
        Using con As SqlConnection = DatabaseHelper.GetConnection()
            Using cmd As New SqlCommand(sql, con)
                con.Open()
                Dim result = cmd.ExecuteScalar()
                If result Is Nothing OrElse IsDBNull(result) Then Return 0
                Return Convert.ToInt32(result)
            End Using
        End Using
    End Function

    Private Shared Function GetScalarDouble(sql As String) As Double
        Using con As SqlConnection = DatabaseHelper.GetConnection()
            Using cmd As New SqlCommand(sql, con)
                con.Open()
                Dim result = cmd.ExecuteScalar()
                If result Is Nothing OrElse IsDBNull(result) Then Return 0
                Return Convert.ToDouble(result)
            End Using
        End Using
    End Function

End Class
