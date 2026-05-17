Public Class frmMaterials

    Private Sub frmMaterials_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshMaterialsList()
    End Sub

    Private Sub RefreshMaterialsList()
        Dim dt = Material.GetAllMaterials()
        DataGridView1.DataSource = Nothing
        DataGridView1.AutoGenerateColumns = True
        DataGridView1.DataSource = dt

        If DataGridView1.Columns.Contains("material_name") Then
            DataGridView1.Columns("material_name").HeaderText = "Course Name"
        End If
        If DataGridView1.Columns.Contains("ID") Then
            DataGridView1.Columns("ID").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        End If
    End Sub

    Private Function GetSelectedMaterialId() As Integer
        If DataGridView1.CurrentRow Is Nothing OrElse DataGridView1.CurrentRow.IsNewRow Then
            Return -1
        End If
        Dim cellVal = DataGridView1.CurrentRow.Cells("ID").Value
        If cellVal Is Nothing OrElse IsDBNull(cellVal) Then Return -1
        Return Convert.ToInt32(cellVal)
    End Function

    ''' <summary>
    ''' Ensures a click on any cell selects that row for toolbar actions.
    ''' </summary>
    Private Sub DataGridView1_CellClick(sender As Object,
                                        e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= DataGridView1.Rows.Count Then Exit Sub

        Dim row = DataGridView1.Rows(e.RowIndex)
        DataGridView1.ClearSelection()
        row.Selected = True

        ' Row-header clicks use ColumnIndex = -1; Cells(-1) throws ArgumentOutOfRangeException.
        Dim colIdx = e.ColumnIndex
        If colIdx < 0 OrElse colIdx >= DataGridView1.ColumnCount Then
            colIdx = GetFirstVisibleColumnIndex(DataGridView1)
        End If
        If colIdx >= 0 Then
            DataGridView1.CurrentCell = row.Cells(colIdx)
        End If
    End Sub

    Private Shared Function GetFirstVisibleColumnIndex(dgv As DataGridView) As Integer
        For i = 0 To dgv.Columns.Count - 1
            If dgv.Columns(i).Visible Then Return i
        Next
        Return If(dgv.Columns.Count > 0, 0, -1)
    End Function

    Private Function GetSelectedMaterial() As Material
        Dim materialId = GetSelectedMaterialId()
        If materialId < 0 Then Return Nothing
        Return New Material(materialId)
    End Function

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim materialName = InputBox("Enter material name:", "Add Course")
        If String.IsNullOrWhiteSpace(materialName) Then Exit Sub

        Dim mat As New Material With {.MaterialName = materialName.Trim()}
        If mat.Insert() Then
            RefreshMaterialsList()
        Else
            MessageBox.Show("Could not add course.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim mat = GetSelectedMaterial()
        If mat Is Nothing Then
            MessageBox.Show("Please select a course to update.", "Update Course",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim materialName = InputBox("Enter material name:", "Update Course", mat.MaterialName)
        If String.IsNullOrWhiteSpace(materialName) Then Exit Sub

        mat.MaterialName = materialName.Trim()
        If mat.Update() Then
            RefreshMaterialsList()
        Else
            MessageBox.Show("Could not update course.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim mat = GetSelectedMaterial()
        If mat Is Nothing Then
            MessageBox.Show("Please select a course to remove.", "Remove Course",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim result = MessageBox.Show("Remove this course and all related enrollments?",
                                     "Confirm Delete",
                                     MessageBoxButtons.YesNo,
                                     MessageBoxIcon.Question)
        If result <> DialogResult.Yes Then Exit Sub

        If mat.Delete() Then
            RefreshMaterialsList()
        Else
            MessageBox.Show("Could not remove course.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

End Class
