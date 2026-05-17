Imports System.Data.SqlClient

Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Me.Hide()
        Dim admFrm As New frmAdminDashboard
        admFrm.Show()
        admFrm.Tag = Me
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SqlConnection(My.Settings.connectionString)
            Try
                conn.Open()
            Catch ex As Exception
                MessageBox.Show("Error connecting to database: " & ex.Message,
                                "Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
End Class
