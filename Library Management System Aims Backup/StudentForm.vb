Imports MySql.Data.MySqlClient

Public Class StudentForm
    Private connString As String = "server=127.0.0.1;port=3306;uid=root;pwd=;database=library_db;AllowUserVariables=True;UseAffectedRows=True;"

    Private Sub StudentForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStudentData()
    End Sub

    Private Sub LoadStudentData()
        Try
            Using conn As New MySqlConnection(connString)

                Dim query As String = "SELECT student_id AS 'ID', full_name AS 'Name', course AS 'Course' FROM students"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvStudents.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading records: " & ex.Message)
        End Try
    End Sub
    Private Sub dgvStudents_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStudents.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvStudents.Rows(e.RowIndex)
            txtStudentID.Text = row.Cells(0).Value.ToString()
            txtFullName.Text = row.Cells(1).Value.ToString()
            txtCourse.Text = row.Cells(2).Value.ToString()
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim query As String = "INSERT INTO students (student_id, full_name, course) VALUES (@id, @name, @course)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", txtStudentID.Text.Trim())
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim())
                    cmd.Parameters.AddWithValue("@course", txtCourse.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadStudentData()
            MessageBox.Show("Student Added!")
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If String.IsNullOrWhiteSpace(txtStudentID.Text) Then
            MessageBox.Show("Please select a student from the list first.")
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim query As String = "UPDATE students SET full_name=@name, course=@course WHERE student_id=@id"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", txtStudentID.Text.Trim())
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim())
                    cmd.Parameters.AddWithValue("@course", txtCourse.Text.Trim())

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        LoadStudentData()
                        MessageBox.Show("Student Updated Successfully!")
                    Else
                        MessageBox.Show("Update failed: ID '" & txtStudentID.Text.Trim() & "' not found in database.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database Error: " & ex.Message)
        End Try
    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If MessageBox.Show("Delete this student?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Using conn As New MySqlConnection(connString)
                    conn.Open()
                    Dim query As String = "DELETE FROM students WHERE student_id=@id"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id", txtStudentID.Text.Trim())
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                LoadStudentData()
            Catch ex As Exception
                MessageBox.Show("Error deleting: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtStudentID.Clear()
        txtFullName.Clear()
        txtCourse.Clear()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        DashboardForm.Show()
        Me.Close()
    End Sub
End Class