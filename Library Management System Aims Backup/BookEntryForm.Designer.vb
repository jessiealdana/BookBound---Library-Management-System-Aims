<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BookEntryForm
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtAccession = New TextBox()
        txtTitle = New TextBox()
        txtAuthor = New TextBox()
        btnAdd = New Button()
        btnDelete = New Button()
        btnEdit = New Button()
        btnClear = New Button()
        Label6 = New Label()
        Label7 = New Label()
        txtSearch = New TextBox()
        btnBack = New Button()
        Label5 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        dgvBooks = New DataGridView()
        txtCopyright = New TextBox()
        txtCourseCode = New TextBox()
        CType(dgvBooks, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Maroon
        Label1.BorderStyle = BorderStyle.FixedSingle
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ButtonFace
        Label1.Location = New Point(19, 22)
        Label1.Name = "Label1"
        Label1.Size = New Size(321, 34)
        Label1.TabIndex = 0
        Label1.Text = "ADD / EDIT BOOK DETAILS"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(95, 73)
        Label2.Name = "Label2"
        Label2.Size = New Size(143, 23)
        Label2.TabIndex = 1
        Label2.Text = "ACCESSION NO.:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(95, 107)
        Label3.Name = "Label3"
        Label3.Size = New Size(58, 23)
        Label3.TabIndex = 2
        Label3.Text = "TITLE:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(95, 147)
        Label4.Name = "Label4"
        Label4.Size = New Size(86, 23)
        Label4.TabIndex = 3
        Label4.Text = "AUTHOR:"
        ' 
        ' txtAccession
        ' 
        txtAccession.BackColor = Color.White
        txtAccession.BorderStyle = BorderStyle.FixedSingle
        txtAccession.CharacterCasing = CharacterCasing.Upper
        txtAccession.Location = New Point(280, 73)
        txtAccession.Name = "txtAccession"
        txtAccession.Size = New Size(206, 23)
        txtAccession.TabIndex = 5
        ' 
        ' txtTitle
        ' 
        txtTitle.BackColor = Color.White
        txtTitle.BorderStyle = BorderStyle.FixedSingle
        txtTitle.CharacterCasing = CharacterCasing.Upper
        txtTitle.Location = New Point(280, 107)
        txtTitle.Name = "txtTitle"
        txtTitle.Size = New Size(206, 23)
        txtTitle.TabIndex = 6
        ' 
        ' txtAuthor
        ' 
        txtAuthor.BackColor = Color.White
        txtAuthor.BorderStyle = BorderStyle.FixedSingle
        txtAuthor.CharacterCasing = CharacterCasing.Upper
        txtAuthor.Location = New Point(280, 147)
        txtAuthor.Name = "txtAuthor"
        txtAuthor.Size = New Size(206, 23)
        txtAuthor.TabIndex = 7
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.LimeGreen
        btnAdd.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAdd.Location = New Point(599, 131)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(116, 34)
        btnAdd.TabIndex = 9
        btnAdd.Text = "Add Book"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.Red
        btnDelete.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDelete.Location = New Point(865, 131)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(116, 34)
        btnDelete.TabIndex = 10
        btnDelete.Text = "Delete Book"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        btnEdit.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEdit.Location = New Point(730, 131)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(116, 34)
        btnEdit.TabIndex = 11
        btnEdit.Text = "Edit/Update"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = SystemColors.GradientActiveCaption
        btnClear.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.Location = New Point(599, 200)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(382, 42)
        btnClear.TabIndex = 12
        btnClear.Text = "Clear Fields"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Maroon
        Label6.BorderStyle = BorderStyle.FixedSingle
        Label6.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ButtonFace
        Label6.Location = New Point(19, 292)
        Label6.Name = "Label6"
        Label6.Size = New Size(340, 32)
        Label6.TabIndex = 13
        Label6.Text = "BOOK INVENTORY AND SEARCH"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(95, 338)
        Label7.Name = "Label7"
        Label7.Size = New Size(143, 25)
        Label7.TabIndex = 14
        Label7.Text = "SEARCH TITLE:"
        ' 
        ' txtSearch
        ' 
        txtSearch.BackColor = Color.White
        txtSearch.BorderStyle = BorderStyle.FixedSingle
        txtSearch.CharacterCasing = CharacterCasing.Upper
        txtSearch.Location = New Point(280, 340)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(343, 23)
        txtSearch.TabIndex = 15
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = SystemColors.AppWorkspace
        btnBack.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(33, 692)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(75, 23)
        btnBack.TabIndex = 17
        btnBack.Text = "<-- Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(95, 188)
        Label5.Name = "Label5"
        Label5.Size = New Size(110, 23)
        Label5.TabIndex = 18
        Label5.Text = "COPYRIGHT:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(95, 223)
        Label8.Name = "Label8"
        Label8.Size = New Size(132, 23)
        Label8.TabIndex = 19
        Label8.Text = "COURSE CODE:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(499, 369)
        Label9.Name = "Label9"
        Label9.Size = New Size(0, 23)
        Label9.TabIndex = 20
        ' 
        ' dgvBooks
        ' 
        dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBooks.BackgroundColor = Color.FloralWhite
        dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBooks.Location = New Point(33, 369)
        dgvBooks.Name = "dgvBooks"
        dgvBooks.ReadOnly = True
        dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBooks.Size = New Size(1012, 301)
        dgvBooks.TabIndex = 16
        ' 
        ' txtCopyright
        ' 
        txtCopyright.BackColor = Color.White
        txtCopyright.BorderStyle = BorderStyle.FixedSingle
        txtCopyright.CharacterCasing = CharacterCasing.Upper
        txtCopyright.Location = New Point(280, 188)
        txtCopyright.Name = "txtCopyright"
        txtCopyright.Size = New Size(206, 23)
        txtCopyright.TabIndex = 21
        ' 
        ' txtCourseCode
        ' 
        txtCourseCode.BackColor = Color.White
        txtCourseCode.BorderStyle = BorderStyle.FixedSingle
        txtCourseCode.CharacterCasing = CharacterCasing.Upper
        txtCourseCode.Location = New Point(280, 223)
        txtCourseCode.Name = "txtCourseCode"
        txtCourseCode.Size = New Size(206, 23)
        txtCourseCode.TabIndex = 22
        ' 
        ' BookEntryForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Azure
        ClientSize = New Size(1084, 761)
        Controls.Add(txtCourseCode)
        Controls.Add(txtCopyright)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label5)
        Controls.Add(btnBack)
        Controls.Add(dgvBooks)
        Controls.Add(txtSearch)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(btnClear)
        Controls.Add(btnEdit)
        Controls.Add(btnDelete)
        Controls.Add(btnAdd)
        Controls.Add(txtAuthor)
        Controls.Add(txtTitle)
        Controls.Add(txtAccession)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "BookEntryForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "BookEntryForm"
        CType(dgvBooks, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtAccession As TextBox
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents txtAuthor As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents dgvBooks As DataGridView
    Friend WithEvents btnBack As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtCopyright As TextBox
    Friend WithEvents txtCourseCode As TextBox
End Class
