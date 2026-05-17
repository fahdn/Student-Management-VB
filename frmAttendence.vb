Imports System.Drawing

Public Class frmAttendence

    Private Shared ReadOnly AttendedBack As Color = Color.FromArgb(144, 238, 144)
    Private Shared ReadOnly AttendedFore As Color = Color.FromArgb(0, 90, 0)
    Private Shared ReadOnly NotAttendedBack As Color = Color.FromArgb(255, 179, 179)
    Private Shared ReadOnly NotAttendedFore As Color = Color.FromArgb(120, 0, 0)

    Private Sub frmAttendence_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Material.BindMaterialsCombo(ComboBox2)
        If ComboBox2.Items.Count > 0 Then
            RefreshAttendanceGrid()
        End If
    End Sub

    Private Function GetSelectedMaterialId() As Integer
        Return Material.GetMaterialIdFromCombo(ComboBox2)
    End Function

    Private Sub RefreshAttendanceGrid()
        Dim materialId = GetSelectedMaterialId()
        If materialId < 0 Then
            DataGridView1.DataSource = Nothing
            Exit Sub
        End If

        DataGridView1.DataSource = Material.GetStudentsAttendanceStatus(
            materialId, DateTimePicker1.Value.Date)
        DataGridView1.ClearSelection()
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object,
                                            e As DataGridViewCellFormattingEventArgs) _
        Handles DataGridView1.CellFormatting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim col = DataGridView1.Columns(e.ColumnIndex)
        If col Is Nothing Then Exit Sub

        ' Bound column from GetStudentsAttendanceStatus is "attendance_status"
        If col.DataPropertyName <> "attendance_status" Then Exit Sub

        Dim status As String = If(e.Value?.ToString(), "").Trim().ToUpperInvariant()

        If status = "ATTENDED" Then
            e.CellStyle.BackColor = AttendedBack
            e.CellStyle.ForeColor = AttendedFore
            e.CellStyle.SelectionBackColor = Color.FromArgb(60, 160, 80)
            e.CellStyle.SelectionForeColor = Color.White
        ElseIf status.IndexOf("NOT ATTENDED", StringComparison.OrdinalIgnoreCase) >= 0 Then
            e.CellStyle.BackColor = NotAttendedBack
            e.CellStyle.ForeColor = NotAttendedFore
            e.CellStyle.SelectionBackColor = Color.FromArgb(200, 80, 80)
            e.CellStyle.SelectionForeColor = Color.White
        End If
    End Sub

    Private Function GetSelectedStudentId() As Integer
        If DataGridView1.SelectedRows.Count = 0 Then Return -1
        Return Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("ID").Value)
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a student!", "Attendance",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim studentId = GetSelectedStudentId()
        Dim materialId = GetSelectedMaterialId()
        If studentId < 0 OrElse materialId < 0 Then Exit Sub

        Dim std As New Student(studentId)
        If std.AddAttendance(materialId, DateTimePicker1.Value.Date) Then
            RefreshAttendanceGrid()
        Else
            MessageBox.Show("Could not mark attendance.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a student!", "Attendance",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim studentId = GetSelectedStudentId()
        Dim materialId = GetSelectedMaterialId()
        If studentId < 0 OrElse materialId < 0 Then Exit Sub

        Dim std As New Student(studentId)
        If std.RemoveAttendance(materialId, DateTimePicker1.Value.Date) Then
            RefreshAttendanceGrid()
        Else
            MessageBox.Show("Could not remove attendance record.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles ComboBox2.SelectedIndexChanged
        RefreshAttendanceGrid()
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) _
        Handles DateTimePicker1.ValueChanged
        RefreshAttendanceGrid()
    End Sub

End Class
