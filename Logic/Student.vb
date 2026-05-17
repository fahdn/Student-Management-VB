Imports System.Data.SqlClient

Public Class Student

    Private Const LenName As Integer = 255
    Private Const LenGender As Integer = 100

    Public Property ID As Integer
    Public Property FirstName As String
    Public Property SecondName As String
    Public Property ThirdName As String
    Public Property LastName As String
    Public Property DOB As Date
    Public Property Gender As String

    Public Sub New()
    End Sub

    Public Sub New(studentId As Integer)
        Load(studentId)
    End Sub

    Private Sub Load(studentId As Integer)

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "SELECT * FROM students WHERE ID = @ID"

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@ID", studentId)

                con.Open()

                Using reader As SqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then

                        ID = Convert.ToInt32(reader("ID"))
                        FirstName = reader("firstName").ToString()
                        SecondName = reader("secondName").ToString()
                        ThirdName = reader("thirdName").ToString()
                        LastName = reader("lastName").ToString()
                        DOB = Convert.ToDateTime(reader("dob"))
                        Gender = reader("gender").ToString()

                    End If

                End Using

            End Using

        End Using

    End Sub

    ' =========================
    ' Assign student to material
    ' =========================
    Public Function AssignToMaterial(materialId As Integer) As Boolean

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim checkSql As String =
                "SELECT COUNT(*) FROM material_students 
                 WHERE material_id = @material_id AND student_id = @student_id"

            Using checkCmd As New SqlCommand(checkSql, con)

                checkCmd.Parameters.AddWithValue("@material_id", materialId)
                checkCmd.Parameters.AddWithValue("@student_id", ID)

                con.Open()

                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                If count > 0 Then
                    Return False
                End If

                Dim insertSql As String =
                    "INSERT INTO material_students
                    (material_id, student_id, date_assign)
                    VALUES (@material_id, @student_id, @date_assign)"

                Using insertCmd As New SqlCommand(insertSql, con)

                    insertCmd.Parameters.AddWithValue("@material_id", materialId)
                    insertCmd.Parameters.AddWithValue("@student_id", ID)
                    insertCmd.Parameters.AddWithValue("@date_assign", Date.Now.Date)

                    insertCmd.ExecuteNonQuery()

                End Using

            End Using

        End Using

        Return True

    End Function

    ' =========================
    ' Remove student from material
    ' =========================
    Public Function RemoveFromMaterial(materialId As Integer) As Boolean

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "DELETE FROM material_students
                 WHERE material_id = @material_id AND student_id = @student_id"

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@material_id", materialId)
                cmd.Parameters.AddWithValue("@student_id", ID)

                con.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

    ' =========================
    ' Add attendance
    ' =========================
    Public Function AddAttendance(materialId As Integer,
                                  attendanceDate As Date) As Boolean

        Dim day As Date = attendanceDate.Date

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim checkSql As String =
                "SELECT COUNT(*) FROM student_attendence
                 WHERE material_id = @material_id AND student_id = @student_id AND [date] = @date"

            Using checkCmd As New SqlCommand(checkSql, con)

                checkCmd.Parameters.AddWithValue("@material_id", materialId)
                checkCmd.Parameters.AddWithValue("@student_id", ID)
                checkCmd.Parameters.AddWithValue("@date", day)

                con.Open()

                If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                    Return True
                End If

                Dim sql As String =
                    "INSERT INTO student_attendence
                    (material_id, student_id, [date])
                    VALUES (@material_id, @student_id, @date)"

                Using cmd As New SqlCommand(sql, con)

                    cmd.Parameters.AddWithValue("@material_id", materialId)
                    cmd.Parameters.AddWithValue("@student_id", ID)
                    cmd.Parameters.AddWithValue("@date", day)

                    Return cmd.ExecuteNonQuery() > 0

                End Using

            End Using

        End Using

    End Function

    ' =========================
    ' Add or update grade
    ' =========================
    Public Function SetGrade(materialId As Integer,
                             gradeValue As Double) As Boolean

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            con.Open()

            Dim checkSql As String =
                "SELECT COUNT(*) FROM grades
                 WHERE material_id = @material_id AND student_id = @student_id"

            Using checkCmd As New SqlCommand(checkSql, con)

                checkCmd.Parameters.AddWithValue("@material_id", materialId)
                checkCmd.Parameters.AddWithValue("@student_id", ID)

                Dim count As Integer =
                    Convert.ToInt32(checkCmd.ExecuteScalar())

                If count > 0 Then

                    Dim updateSql As String =
                        "UPDATE grades
                         SET grade = @grade
                         WHERE material_id = @material_id AND student_id = @student_id"

                    Using updateCmd As New SqlCommand(updateSql, con)

                        updateCmd.Parameters.AddWithValue("@grade", gradeValue)
                        updateCmd.Parameters.AddWithValue("@material_id", materialId)
                        updateCmd.Parameters.AddWithValue("@student_id", ID)

                        Return updateCmd.ExecuteNonQuery() > 0

                    End Using

                Else

                    Dim insertSql As String =
                        "INSERT INTO grades
                        (material_id, student_id, grade)
                        VALUES (@material_id, @student_id, @grade)"

                    Using insertCmd As New SqlCommand(insertSql, con)

                        insertCmd.Parameters.AddWithValue("@material_id", materialId)
                        insertCmd.Parameters.AddWithValue("@student_id", ID)
                        insertCmd.Parameters.AddWithValue("@grade", gradeValue)

                        Return insertCmd.ExecuteNonQuery() > 0

                    End Using

                End If

            End Using

        End Using

    End Function


    ' =========================
    ' Get all students
    ' =========================
    Public Shared Function GetAllStudents() As DataTable

        Dim dt As New DataTable()

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "SELECT * FROM students
             ORDER BY firstName, secondName, thirdName, lastName"

            Using da As New SqlDataAdapter(sql, con)

                da.Fill(dt)

            End Using

        End Using

        Return dt

    End Function

    ' =========================
    ' Insert student
    ' =========================
    Public Function Insert() As Boolean
        Using con As SqlConnection = DatabaseHelper.GetConnection()



            Dim sql As String =
                "INSERT INTO students
            (firstName, secondName, thirdName,
             lastName, dob, gender)

            VALUES (@firstName, @secondName, @thirdName, @lastName, @dob, @gender)"

            Using cmd As New SqlCommand(sql, con)

                DatabaseHelper.AddNvarchar(cmd, "@firstName", FirstName, LenName)
                DatabaseHelper.AddNvarchar(cmd, "@secondName", SecondName, LenName)
                DatabaseHelper.AddNvarchar(cmd, "@thirdName", ThirdName, LenName)
                DatabaseHelper.AddNvarchar(cmd, "@lastName", LastName, LenName)
                cmd.Parameters.AddWithValue("@dob", DOB)
                DatabaseHelper.AddNvarchar(cmd, "@gender", Gender, LenGender)

                con.Open()

                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

    ' =========================
    ' Update student
    ' =========================
    Public Function Update() As Boolean
        If ID <= 0 Then Return False

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "UPDATE students SET
                    firstName = @firstName, secondName = @secondName, thirdName = @thirdName,
                    lastName = @lastName, dob = @dob, gender = @gender
                 WHERE ID = @ID"

            Using cmd As New SqlCommand(sql, con)

                DatabaseHelper.AddNvarchar(cmd, "@firstName", FirstName, LenName)
                DatabaseHelper.AddNvarchar(cmd, "@secondName", SecondName, LenName)
                DatabaseHelper.AddNvarchar(cmd, "@thirdName", ThirdName, LenName)
                DatabaseHelper.AddNvarchar(cmd, "@lastName", LastName, LenName)
                cmd.Parameters.AddWithValue("@dob", DOB)
                DatabaseHelper.AddNvarchar(cmd, "@gender", Gender, LenGender)
                cmd.Parameters.AddWithValue("@ID", ID)

                con.Open()
                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

    ' =========================
    ' Delete student
    ' =========================
    Public Function Delete() As Boolean
        If ID <= 0 Then Return False

        Using con As SqlConnection = DatabaseHelper.GetConnection()
            con.Open()




            Using cmd As New SqlCommand("DELETE FROM students WHERE ID = @ID", con)
                cmd.Parameters.AddWithValue("@ID", ID)
                Return cmd.ExecuteNonQuery() > 0
            End Using

        End Using

    End Function

    ' =========================
    ' Remove attendance
    ' =========================
    Public Function RemoveAttendance(materialId As Integer,
                                     attendanceDate As Date) As Boolean

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "DELETE FROM student_attendence
                 WHERE material_id = @material_id AND student_id = @student_id AND [date] = @date"

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@material_id", materialId)
                cmd.Parameters.AddWithValue("@student_id", ID)
                cmd.Parameters.AddWithValue("@date", attendanceDate.Date)

                con.Open()
                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

    ' =========================
    ' Remove grade
    ' =========================
    Public Function RemoveGrade(materialId As Integer) As Boolean

        Using con As SqlConnection = DatabaseHelper.GetConnection()

            Dim sql As String =
                "DELETE FROM grades
                 WHERE material_id = @material_id AND student_id = @student_id"

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@material_id", materialId)
                cmd.Parameters.AddWithValue("@student_id", ID)

                con.Open()
                Return cmd.ExecuteNonQuery() > 0

            End Using

        End Using

    End Function

    Public Function GetDisplayName() As String
        Return String.Join(" ", New String() {FirstName, SecondName, ThirdName, LastName}).
            Trim()
    End Function

    Public Shared Function GetDisplayNameFromRow(row As DataRow) As String
        Return String.Format("{0} {1} {2} {3}",
            row("firstName"), row("secondName"), row("thirdName"), row("lastName")).Trim()
    End Function

End Class