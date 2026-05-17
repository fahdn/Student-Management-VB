Public Class frmAdminDashboard

    Private Sub frmAdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshStats()
    End Sub

    Private Sub frmAdminDashboard_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        RefreshStats()
    End Sub

    Private Sub RefreshStats()
        Try
            Label8.Text = String.Format("عدد الطلاب : {0}", DashboardStats.GetStudentCount())
            Label9.Text = String.Format("عدد المواد: {0}", DashboardStats.GetMaterialCount())
            Label10.Text = String.Format("نسبة النجاح: %{0:0}", DashboardStats.GetPassRate())
            Label11.Text = String.Format("نسبة الرسوب: %{0:0}", DashboardStats.GetFailRate())
        Catch ex As Exception
            MessageBox.Show("Could not load dashboard statistics: " & ex.Message,
                            "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim frmStuds As New frmStudents
        frmStuds.Show()
    End Sub

    Private Sub Admin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim p As Form = Me.Tag

        p.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim frmAtt As New frmAttendence
        frmAtt.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        'Assign Grades
        Dim frmGrades As New frmGrades
        frmGrades.Show()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        'Materials View
        Dim frmMaterials As New frmMaterials
        frmMaterials.Show()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        'Assign student to material
        Dim frmAssignStdMaterial As New frmAssignStudentToMaterials
        frmAssignStdMaterial.Show()
    End Sub
End Class