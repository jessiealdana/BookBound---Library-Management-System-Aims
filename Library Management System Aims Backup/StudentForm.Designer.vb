<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StudentForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        text1 = New Label()
        text2 = New Label()
        text3 = New Label()
        text4 = New Label()
        btnAdd = New Button()
        txtStudentID = New TextBox()
        txtFullName = New TextBox()
        txtCourse = New TextBox()
        txtContact = New TextBox()
        Label1 = New Label()
        btnEdit = New Button()
        btnDelete = New Button()
        btnClear = New Button()
        dgvStudents = New DataGridView()
        Label2 = New Label()
        btnBack = New Button()
        CType(dgvStudents, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' text1
        ' 
        text1.AutoSize = True
        text1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        text1.Location = New Point(41, 198)
        text1.Name = "text1"
        text1.Size = New Size(95, 21)
        text1.TabIndex = 0
        text1.Text = "Student ID:"
        ' 
        ' text2
        ' 
        text2.AutoSize = True
        text2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        text2.Location = New Point(41, 276)
        text2.Name = "text2"
        text2.Size = New Size(92, 21)
        text2.TabIndex = 1
        text2.Text = "Full Name:"
        ' 
        ' text3
        ' 
        text3.AutoSize = True
        text3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        text3.Location = New Point(41, 361)
        text3.Name = "text3"
        text3.Size = New Size(107, 21)
        text3.TabIndex = 2
        text3.Text = "Course/Year:"
        ' 
        ' text4
        ' 
        text4.AutoSize = True
        text4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        text4.Location = New Point(41, 448)
        text4.Name = "text4"
        text4.Size = New Size(100, 21)
        text4.TabIndex = 3
        text4.Text = "Contact No:"
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.DarkSeaGreen
        btnAdd.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAdd.Location = New Point(105, 522)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(139, 32)
        btnAdd.TabIndex = 4
        btnAdd.Text = "Add Student"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' txtStudentID
        ' 
        txtStudentID.BorderStyle = BorderStyle.FixedSingle
        txtStudentID.CharacterCasing = CharacterCasing.Upper
        txtStudentID.Location = New Point(210, 196)
        txtStudentID.Name = "txtStudentID"
        txtStudentID.Size = New Size(255, 23)
        txtStudentID.TabIndex = 5
        ' 
        ' txtFullName
        ' 
        txtFullName.BorderStyle = BorderStyle.FixedSingle
        txtFullName.CharacterCasing = CharacterCasing.Upper
        txtFullName.Location = New Point(210, 274)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(255, 23)
        txtFullName.TabIndex = 6
        ' 
        ' txtCourse
        ' 
        txtCourse.BorderStyle = BorderStyle.FixedSingle
        txtCourse.CharacterCasing = CharacterCasing.Upper
        txtCourse.Location = New Point(210, 359)
        txtCourse.Name = "txtCourse"
        txtCourse.Size = New Size(255, 23)
        txtCourse.TabIndex = 7
        ' 
        ' txtContact
        ' 
        txtContact.BorderStyle = BorderStyle.FixedSingle
        txtContact.CharacterCasing = CharacterCasing.Upper
        txtContact.Location = New Point(210, 446)
        txtContact.Name = "txtContact"
        txtContact.Size = New Size(255, 23)
        txtContact.TabIndex = 8
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Maroon
        Label1.BorderStyle = BorderStyle.FixedSingle
        Label1.Font = New Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonFace
        Label1.Location = New Point(44, 107)
        Label1.Name = "Label1"
        Label1.Size = New Size(176, 32)
        Label1.TabIndex = 9
        Label1.Text = "ENTER DETAILS"
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = SystemColors.ActiveCaption
        btnEdit.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEdit.Location = New Point(819, 522)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(139, 32)
        btnEdit.TabIndex = 10
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.Crimson
        btnDelete.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDelete.ForeColor = Color.Black
        btnDelete.Location = New Point(674, 522)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(139, 32)
        btnDelete.TabIndex = 11
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Crimson
        btnClear.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = SystemColors.ActiveCaptionText
        btnClear.Location = New Point(250, 522)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(139, 32)
        btnClear.TabIndex = 12
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' dgvStudents
        ' 
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvStudents.BackgroundColor = SystemColors.ButtonHighlight
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStudents.Location = New Point(616, 162)
        dgvStudents.Name = "dgvStudents"
        dgvStudents.ReadOnly = True
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvStudents.Size = New Size(392, 340)
        dgvStudents.TabIndex = 13
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Maroon
        Label2.BorderStyle = BorderStyle.FixedSingle
        Label2.Font = New Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonFace
        Label2.Location = New Point(616, 107)
        Label2.Name = "Label2"
        Label2.Size = New Size(131, 32)
        Label2.TabIndex = 14
        Label2.Text = "DATABASE"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = SystemColors.ControlDark
        btnBack.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.ForeColor = SystemColors.ActiveCaptionText
        btnBack.Location = New Point(25, 715)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(114, 23)
        btnBack.TabIndex = 15
        btnBack.Text = "<-- Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' StudentForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Azure
        ClientSize = New Size(1084, 761)
        Controls.Add(btnBack)
        Controls.Add(Label2)
        Controls.Add(dgvStudents)
        Controls.Add(btnClear)
        Controls.Add(btnDelete)
        Controls.Add(btnEdit)
        Controls.Add(Label1)
        Controls.Add(txtContact)
        Controls.Add(txtCourse)
        Controls.Add(txtFullName)
        Controls.Add(txtStudentID)
        Controls.Add(btnAdd)
        Controls.Add(text4)
        Controls.Add(text3)
        Controls.Add(text2)
        Controls.Add(text1)
        Name = "StudentForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "StudentForm"
        CType(dgvStudents, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents text1 As Label
    Friend WithEvents text2 As Label
    Friend WithEvents text3 As Label
    Friend WithEvents text4 As Label
    Friend WithEvents btnAdd As Button
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtCourse As TextBox
    Friend WithEvents txtContact As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvStudents As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents btnBack As Button
End Class
