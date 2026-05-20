<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Туристы
    Inherits System.Windows.Forms.Form

    'Форма переопределяет dispose для очистки списка компонентов.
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

    'Является обязательной для конструктора форм Windows Forms
    Private components As System.ComponentModel.IContainer

    'Примечание: следующая процедура является обязательной для конструктора форм Windows Forms
    'Для ее изменения используйте конструктор форм Windows Form.  
    'Не изменяйте ее в редакторе исходного кода.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim FullNameLabel As System.Windows.Forms.Label
        Dim PassportInfoLabel As System.Windows.Forms.Label
        Dim GenderLabel As System.Windows.Forms.Label
        Dim AgeLabel As System.Windows.Forms.Label
        Dim HasChildrenLabel As System.Windows.Forms.Label
        Dim CreatedAtLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Туристы))
        Me.TravelAgencyDataSet = New TradeTourse.TravelAgencyDataSet()
        Me.TouristsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TouristsTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.TouristsTableAdapter()
        Me.TableAdapterManager = New TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager()
        Me.TouristsBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.TouristsBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.FullNameTextBox = New System.Windows.Forms.TextBox()
        Me.PassportInfoTextBox = New System.Windows.Forms.TextBox()
        Me.GenderComboBox = New System.Windows.Forms.ComboBox()
        Me.AgeTextBox = New System.Windows.Forms.TextBox()
        Me.HasChildrenCheckBox = New System.Windows.Forms.CheckBox()
        Me.CreatedAtDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        FullNameLabel = New System.Windows.Forms.Label()
        PassportInfoLabel = New System.Windows.Forms.Label()
        GenderLabel = New System.Windows.Forms.Label()
        AgeLabel = New System.Windows.Forms.Label()
        HasChildrenLabel = New System.Windows.Forms.Label()
        CreatedAtLabel = New System.Windows.Forms.Label()
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TouristsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TouristsBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TouristsBindingNavigator.SuspendLayout()
        Me.SuspendLayout()
        '
        'FullNameLabel
        '
        FullNameLabel.AutoSize = True
        FullNameLabel.Location = New System.Drawing.Point(119, 136)
        FullNameLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        FullNameLabel.Name = "FullNameLabel"
        FullNameLabel.Size = New System.Drawing.Size(51, 20)
        FullNameLabel.TabIndex = 1
        FullNameLabel.Text = "ФИО:"
        AddHandler FullNameLabel.Click, AddressOf Me.FullNameLabel_Click
        '
        'PassportInfoLabel
        '
        PassportInfoLabel.AutoSize = True
        PassportInfoLabel.Location = New System.Drawing.Point(119, 178)
        PassportInfoLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        PassportInfoLabel.Name = "PassportInfoLabel"
        PassportInfoLabel.Size = New System.Drawing.Size(169, 20)
        PassportInfoLabel.TabIndex = 3
        PassportInfoLabel.Text = "Паспортные данные:"
        '
        'GenderLabel
        '
        GenderLabel.AutoSize = True
        GenderLabel.Location = New System.Drawing.Point(119, 221)
        GenderLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        GenderLabel.Name = "GenderLabel"
        GenderLabel.Size = New System.Drawing.Size(44, 20)
        GenderLabel.TabIndex = 5
        GenderLabel.Text = "Пол:"
        '
        'AgeLabel
        '
        AgeLabel.AutoSize = True
        AgeLabel.Location = New System.Drawing.Point(119, 261)
        AgeLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        AgeLabel.Name = "AgeLabel"
        AgeLabel.Size = New System.Drawing.Size(76, 20)
        AgeLabel.TabIndex = 7
        AgeLabel.Text = "Возраст:"
        '
        'HasChildrenLabel
        '
        HasChildrenLabel.AutoSize = True
        HasChildrenLabel.Location = New System.Drawing.Point(119, 303)
        HasChildrenLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        HasChildrenLabel.Name = "HasChildrenLabel"
        HasChildrenLabel.Size = New System.Drawing.Size(52, 20)
        HasChildrenLabel.TabIndex = 9
        HasChildrenLabel.Text = "Дети:"
        '
        'CreatedAtLabel
        '
        CreatedAtLabel.AutoSize = True
        CreatedAtLabel.Location = New System.Drawing.Point(119, 345)
        CreatedAtLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CreatedAtLabel.Name = "CreatedAtLabel"
        CreatedAtLabel.Size = New System.Drawing.Size(79, 20)
        CreatedAtLabel.TabIndex = 11
        CreatedAtLabel.Text = "Создана:"
        '
        'TravelAgencyDataSet
        '
        Me.TravelAgencyDataSet.DataSetName = "TravelAgencyDataSet"
        Me.TravelAgencyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TouristsBindingSource
        '
        Me.TouristsBindingSource.DataMember = "Tourists"
        Me.TouristsBindingSource.DataSource = Me.TravelAgencyDataSet
        '
        'TouristsTableAdapter
        '
        Me.TouristsTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.GroupCompositionTableAdapter = Nothing
        Me.TableAdapterManager.HotelsTableAdapter = Nothing
        Me.TableAdapterManager.SalesRegisterTableAdapter = Nothing
        Me.TableAdapterManager.TourGroupsTableAdapter = Nothing
        Me.TableAdapterManager.TouristsTableAdapter = Me.TouristsTableAdapter
        Me.TableAdapterManager.ToursTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'TouristsBindingNavigator
        '
        Me.TouristsBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.TouristsBindingNavigator.BindingSource = Me.TouristsBindingSource
        Me.TouristsBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.TouristsBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.TouristsBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.TouristsBindingNavigatorSaveItem})
        Me.TouristsBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.TouristsBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.TouristsBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.TouristsBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.TouristsBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.TouristsBindingNavigator.Name = "TouristsBindingNavigator"
        Me.TouristsBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.TouristsBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.TouristsBindingNavigator.Size = New System.Drawing.Size(530, 25)
        Me.TouristsBindingNavigator.TabIndex = 0
        Me.TouristsBindingNavigator.Text = "BindingNavigator1"
        '
        'BindingNavigatorAddNewItem
        '
        Me.BindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorAddNewItem.Image = CType(resources.GetObject("BindingNavigatorAddNewItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorAddNewItem.Name = "BindingNavigatorAddNewItem"
        Me.BindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorAddNewItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorAddNewItem.Text = "Добавить"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(43, 22)
        Me.BindingNavigatorCountItem.Text = "для {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Общее число элементов"
        '
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorDeleteItem.Text = "Удалить"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveFirstItem.Image = CType(resources.GetObject("BindingNavigatorMoveFirstItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Переместить в начало"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMovePreviousItem.Image = CType(resources.GetObject("BindingNavigatorMovePreviousItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem.Text = "Переместить назад"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Положение"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Текущее положение"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Переместить вперед"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveLastItem.Text = "Переместить в конец"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'TouristsBindingNavigatorSaveItem
        '
        Me.TouristsBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TouristsBindingNavigatorSaveItem.Image = CType(resources.GetObject("TouristsBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.TouristsBindingNavigatorSaveItem.Name = "TouristsBindingNavigatorSaveItem"
        Me.TouristsBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 22)
        Me.TouristsBindingNavigatorSaveItem.Text = "Сохранить данные"
        '
        'FullNameTextBox
        '
        Me.FullNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TouristsBindingSource, "FullName", True))
        Me.FullNameTextBox.Location = New System.Drawing.Point(178, 133)
        Me.FullNameTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.FullNameTextBox.Name = "FullNameTextBox"
        Me.FullNameTextBox.Size = New System.Drawing.Size(246, 26)
        Me.FullNameTextBox.TabIndex = 2
        '
        'PassportInfoTextBox
        '
        Me.PassportInfoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TouristsBindingSource, "PassportInfo", True))
        Me.PassportInfoTextBox.Location = New System.Drawing.Point(296, 175)
        Me.PassportInfoTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PassportInfoTextBox.Name = "PassportInfoTextBox"
        Me.PassportInfoTextBox.Size = New System.Drawing.Size(128, 26)
        Me.PassportInfoTextBox.TabIndex = 4
        '
        'GenderComboBox
        '
        Me.GenderComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TouristsBindingSource, "Gender", True))
        Me.GenderComboBox.FormattingEnabled = True
        Me.GenderComboBox.Items.AddRange(New Object() {"Мужской", "Женский"})
        Me.GenderComboBox.Location = New System.Drawing.Point(306, 218)
        Me.GenderComboBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.GenderComboBox.Name = "GenderComboBox"
        Me.GenderComboBox.Size = New System.Drawing.Size(118, 28)
        Me.GenderComboBox.TabIndex = 6
        '
        'AgeTextBox
        '
        Me.AgeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TouristsBindingSource, "Age", True))
        Me.AgeTextBox.Location = New System.Drawing.Point(339, 261)
        Me.AgeTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.AgeTextBox.Name = "AgeTextBox"
        Me.AgeTextBox.Size = New System.Drawing.Size(85, 26)
        Me.AgeTextBox.TabIndex = 8
        '
        'HasChildrenCheckBox
        '
        Me.HasChildrenCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.TouristsBindingSource, "HasChildren", True))
        Me.HasChildrenCheckBox.Location = New System.Drawing.Point(306, 296)
        Me.HasChildrenCheckBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.HasChildrenCheckBox.Name = "HasChildrenCheckBox"
        Me.HasChildrenCheckBox.Size = New System.Drawing.Size(118, 37)
        Me.HasChildrenCheckBox.TabIndex = 10
        Me.HasChildrenCheckBox.Text = "Есть дети?"
        Me.HasChildrenCheckBox.UseVisualStyleBackColor = True
        '
        'CreatedAtDateTimePicker
        '
        Me.CreatedAtDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.TouristsBindingSource, "CreatedAt", True))
        Me.CreatedAtDateTimePicker.Location = New System.Drawing.Point(217, 343)
        Me.CreatedAtDateTimePicker.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.CreatedAtDateTimePicker.Name = "CreatedAtDateTimePicker"
        Me.CreatedAtDateTimePicker.Size = New System.Drawing.Size(207, 26)
        Me.CreatedAtDateTimePicker.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(173, 58)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(201, 25)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Таблица ""Туристы"""
        '
        'Туристы
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(530, 557)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(CreatedAtLabel)
        Me.Controls.Add(Me.CreatedAtDateTimePicker)
        Me.Controls.Add(HasChildrenLabel)
        Me.Controls.Add(Me.HasChildrenCheckBox)
        Me.Controls.Add(AgeLabel)
        Me.Controls.Add(Me.AgeTextBox)
        Me.Controls.Add(GenderLabel)
        Me.Controls.Add(Me.GenderComboBox)
        Me.Controls.Add(PassportInfoLabel)
        Me.Controls.Add(Me.PassportInfoTextBox)
        Me.Controls.Add(FullNameLabel)
        Me.Controls.Add(Me.FullNameTextBox)
        Me.Controls.Add(Me.TouristsBindingNavigator)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Туристы"
        Me.Text = "Туристы"
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TouristsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TouristsBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TouristsBindingNavigator.ResumeLayout(False)
        Me.TouristsBindingNavigator.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TravelAgencyDataSet As TravelAgencyDataSet
    Friend WithEvents TouristsBindingSource As BindingSource
    Friend WithEvents TouristsTableAdapter As TravelAgencyDataSetTableAdapters.TouristsTableAdapter
    Friend WithEvents TableAdapterManager As TravelAgencyDataSetTableAdapters.TableAdapterManager
    Friend WithEvents TouristsBindingNavigator As BindingNavigator
    Friend WithEvents BindingNavigatorAddNewItem As ToolStripButton
    Friend WithEvents BindingNavigatorCountItem As ToolStripLabel
    Friend WithEvents BindingNavigatorDeleteItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveFirstItem As ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As ToolStripSeparator
    Friend WithEvents TouristsBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents FullNameTextBox As TextBox
    Friend WithEvents PassportInfoTextBox As TextBox
    Friend WithEvents GenderComboBox As ComboBox
    Friend WithEvents AgeTextBox As TextBox
    Friend WithEvents HasChildrenCheckBox As CheckBox
    Friend WithEvents CreatedAtDateTimePicker As DateTimePicker
    Friend WithEvents Label1 As Label
End Class
