<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Гостиницы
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Гостиницы))
        Dim HotelNameLabel As System.Windows.Forms.Label
        Dim CountryLabel As System.Windows.Forms.Label
        Dim CityLabel As System.Windows.Forms.Label
        Dim AddressLabel As System.Windows.Forms.Label
        Dim CapacityLabel As System.Windows.Forms.Label
        Dim HotelTypeLabel As System.Windows.Forms.Label
        Dim RatingLabel As System.Windows.Forms.Label
        Dim IsActiveLabel As System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TravelAgencyDataSet = New TradeTourse.TravelAgencyDataSet()
        Me.HotelsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.HotelsTableAdapter = New TradeTourse.TravelAgencyDataSetTableAdapters.HotelsTableAdapter()
        Me.TableAdapterManager = New TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager()
        Me.HotelsBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox()
        Me.BindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel()
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.BindingNavigatorAddNewItem = New System.Windows.Forms.ToolStripButton()
        Me.BindingNavigatorDeleteItem = New System.Windows.Forms.ToolStripButton()
        Me.HotelsBindingNavigatorSaveItem = New System.Windows.Forms.ToolStripButton()
        Me.HotelNameTextBox = New System.Windows.Forms.TextBox()
        Me.CountryTextBox = New System.Windows.Forms.TextBox()
        Me.CityTextBox = New System.Windows.Forms.TextBox()
        Me.AddressTextBox = New System.Windows.Forms.TextBox()
        Me.CapacityTextBox = New System.Windows.Forms.TextBox()
        Me.HotelTypeTextBox = New System.Windows.Forms.TextBox()
        Me.RatingTextBox = New System.Windows.Forms.TextBox()
        Me.IsActiveCheckBox = New System.Windows.Forms.CheckBox()
        HotelNameLabel = New System.Windows.Forms.Label()
        CountryLabel = New System.Windows.Forms.Label()
        CityLabel = New System.Windows.Forms.Label()
        AddressLabel = New System.Windows.Forms.Label()
        CapacityLabel = New System.Windows.Forms.Label()
        HotelTypeLabel = New System.Windows.Forms.Label()
        RatingLabel = New System.Windows.Forms.Label()
        IsActiveLabel = New System.Windows.Forms.Label()
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HotelsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HotelsBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HotelsBindingNavigator.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(145, 38)
        Me.Label1.Margin = New System.Windows.Forms.Padding(9, 0, 9, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(225, 25)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Таблица ""Гостиницы"""
        '
        'TravelAgencyDataSet
        '
        Me.TravelAgencyDataSet.DataSetName = "TravelAgencyDataSet"
        Me.TravelAgencyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'HotelsBindingSource
        '
        Me.HotelsBindingSource.DataMember = "Hotels"
        Me.HotelsBindingSource.DataSource = Me.TravelAgencyDataSet
        '
        'HotelsTableAdapter
        '
        Me.HotelsTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.GroupCompositionTableAdapter = Nothing
        Me.TableAdapterManager.HotelsTableAdapter = Me.HotelsTableAdapter
        Me.TableAdapterManager.SalesRegisterTableAdapter = Nothing
        Me.TableAdapterManager.TourGroupsTableAdapter = Nothing
        Me.TableAdapterManager.TouristsTableAdapter = Nothing
        Me.TableAdapterManager.ToursTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = TradeTourse.TravelAgencyDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        '
        'HotelsBindingNavigator
        '
        Me.HotelsBindingNavigator.AddNewItem = Me.BindingNavigatorAddNewItem
        Me.HotelsBindingNavigator.BindingSource = Me.HotelsBindingSource
        Me.HotelsBindingNavigator.CountItem = Me.BindingNavigatorCountItem
        Me.HotelsBindingNavigator.DeleteItem = Me.BindingNavigatorDeleteItem
        Me.HotelsBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.BindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.BindingNavigatorAddNewItem, Me.BindingNavigatorDeleteItem, Me.HotelsBindingNavigatorSaveItem})
        Me.HotelsBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.HotelsBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.HotelsBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.HotelsBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.HotelsBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.HotelsBindingNavigator.Name = "HotelsBindingNavigator"
        Me.HotelsBindingNavigator.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.HotelsBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.HotelsBindingNavigator.Size = New System.Drawing.Size(530, 25)
        Me.HotelsBindingNavigator.TabIndex = 17
        Me.HotelsBindingNavigator.Text = "BindingNavigator1"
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
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 23)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Текущее положение"
        '
        'BindingNavigatorCountItem
        '
        Me.BindingNavigatorCountItem.Name = "BindingNavigatorCountItem"
        Me.BindingNavigatorCountItem.Size = New System.Drawing.Size(43, 15)
        Me.BindingNavigatorCountItem.Text = "для {0}"
        Me.BindingNavigatorCountItem.ToolTipText = "Общее число элементов"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 6)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveNextItem.Image = CType(resources.GetObject("BindingNavigatorMoveNextItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 20)
        Me.BindingNavigatorMoveNextItem.Text = "Переместить вперед"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorMoveLastItem.Image = CType(resources.GetObject("BindingNavigatorMoveLastItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 20)
        Me.BindingNavigatorMoveLastItem.Text = "Переместить в конец"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 6)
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
        'BindingNavigatorDeleteItem
        '
        Me.BindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.BindingNavigatorDeleteItem.Image = CType(resources.GetObject("BindingNavigatorDeleteItem.Image"), System.Drawing.Image)
        Me.BindingNavigatorDeleteItem.Name = "BindingNavigatorDeleteItem"
        Me.BindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorDeleteItem.Size = New System.Drawing.Size(23, 20)
        Me.BindingNavigatorDeleteItem.Text = "Удалить"
        '
        'HotelsBindingNavigatorSaveItem
        '
        Me.HotelsBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.HotelsBindingNavigatorSaveItem.Image = CType(resources.GetObject("HotelsBindingNavigatorSaveItem.Image"), System.Drawing.Image)
        Me.HotelsBindingNavigatorSaveItem.Name = "HotelsBindingNavigatorSaveItem"
        Me.HotelsBindingNavigatorSaveItem.Size = New System.Drawing.Size(23, 23)
        Me.HotelsBindingNavigatorSaveItem.Text = "Сохранить данные"
        '
        'HotelNameLabel
        '
        HotelNameLabel.AutoSize = True
        HotelNameLabel.Location = New System.Drawing.Point(112, 97)
        HotelNameLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        HotelNameLabel.Name = "HotelNameLabel"
        HotelNameLabel.Size = New System.Drawing.Size(87, 20)
        HotelNameLabel.TabIndex = 17
        HotelNameLabel.Text = "Название:"
        '
        'HotelNameTextBox
        '
        Me.HotelNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HotelsBindingSource, "HotelName", True))
        Me.HotelNameTextBox.Location = New System.Drawing.Point(207, 94)
        Me.HotelNameTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.HotelNameTextBox.Name = "HotelNameTextBox"
        Me.HotelNameTextBox.Size = New System.Drawing.Size(148, 26)
        Me.HotelNameTextBox.TabIndex = 18
        '
        'CountryLabel
        '
        CountryLabel.AutoSize = True
        CountryLabel.Location = New System.Drawing.Point(112, 133)
        CountryLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CountryLabel.Name = "CountryLabel"
        CountryLabel.Size = New System.Drawing.Size(69, 20)
        CountryLabel.TabIndex = 18
        CountryLabel.Text = "Страна:"
        '
        'CountryTextBox
        '
        Me.CountryTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HotelsBindingSource, "Country", True))
        Me.CountryTextBox.Location = New System.Drawing.Point(189, 130)
        Me.CountryTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.CountryTextBox.Name = "CountryTextBox"
        Me.CountryTextBox.Size = New System.Drawing.Size(148, 26)
        Me.CountryTextBox.TabIndex = 19
        '
        'CityLabel
        '
        CityLabel.AutoSize = True
        CityLabel.Location = New System.Drawing.Point(112, 168)
        CityLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CityLabel.Name = "CityLabel"
        CityLabel.Size = New System.Drawing.Size(60, 20)
        CityLabel.TabIndex = 19
        CityLabel.Text = "Город:"
        '
        'CityTextBox
        '
        Me.CityTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HotelsBindingSource, "City", True))
        Me.CityTextBox.Location = New System.Drawing.Point(180, 166)
        Me.CityTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.CityTextBox.Name = "CityTextBox"
        Me.CityTextBox.Size = New System.Drawing.Size(148, 26)
        Me.CityTextBox.TabIndex = 20
        '
        'AddressLabel
        '
        AddressLabel.AutoSize = True
        AddressLabel.Location = New System.Drawing.Point(112, 205)
        AddressLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        AddressLabel.Name = "AddressLabel"
        AddressLabel.Size = New System.Drawing.Size(61, 20)
        AddressLabel.TabIndex = 20
        AddressLabel.Text = "Адрес:"
        '
        'AddressTextBox
        '
        Me.AddressTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HotelsBindingSource, "Address", True))
        Me.AddressTextBox.Location = New System.Drawing.Point(181, 202)
        Me.AddressTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.AddressTextBox.Name = "AddressTextBox"
        Me.AddressTextBox.Size = New System.Drawing.Size(148, 26)
        Me.AddressTextBox.TabIndex = 21
        '
        'CapacityLabel
        '
        CapacityLabel.AutoSize = True
        CapacityLabel.Location = New System.Drawing.Point(112, 241)
        CapacityLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        CapacityLabel.Name = "CapacityLabel"
        CapacityLabel.Size = New System.Drawing.Size(89, 20)
        CapacityLabel.TabIndex = 21
        CapacityLabel.Text = "Свободно:"
        '
        'CapacityTextBox
        '
        Me.CapacityTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HotelsBindingSource, "Capacity", True))
        Me.CapacityTextBox.Location = New System.Drawing.Point(210, 238)
        Me.CapacityTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.CapacityTextBox.Name = "CapacityTextBox"
        Me.CapacityTextBox.Size = New System.Drawing.Size(148, 26)
        Me.CapacityTextBox.TabIndex = 22
        '
        'HotelTypeLabel
        '
        HotelTypeLabel.AutoSize = True
        HotelTypeLabel.Location = New System.Drawing.Point(112, 279)
        HotelTypeLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        HotelTypeLabel.Name = "HotelTypeLabel"
        HotelTypeLabel.Size = New System.Drawing.Size(40, 20)
        HotelTypeLabel.TabIndex = 22
        HotelTypeLabel.Text = "Тип:"
        '
        'HotelTypeTextBox
        '
        Me.HotelTypeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HotelsBindingSource, "HotelType", True))
        Me.HotelTypeTextBox.Location = New System.Drawing.Point(160, 274)
        Me.HotelTypeTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.HotelTypeTextBox.Name = "HotelTypeTextBox"
        Me.HotelTypeTextBox.Size = New System.Drawing.Size(148, 26)
        Me.HotelTypeTextBox.TabIndex = 23
        '
        'RatingLabel
        '
        RatingLabel.AutoSize = True
        RatingLabel.Location = New System.Drawing.Point(112, 313)
        RatingLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        RatingLabel.Name = "RatingLabel"
        RatingLabel.Size = New System.Drawing.Size(75, 20)
        RatingLabel.TabIndex = 23
        RatingLabel.Text = "Рейтинг:"
        '
        'RatingTextBox
        '
        Me.RatingTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.HotelsBindingSource, "Rating", True))
        Me.RatingTextBox.Location = New System.Drawing.Point(195, 310)
        Me.RatingTextBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.RatingTextBox.Name = "RatingTextBox"
        Me.RatingTextBox.Size = New System.Drawing.Size(148, 26)
        Me.RatingTextBox.TabIndex = 24
        '
        'IsActiveLabel
        '
        IsActiveLabel.AutoSize = True
        IsActiveLabel.Location = New System.Drawing.Point(112, 357)
        IsActiveLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        IsActiveLabel.Name = "IsActiveLabel"
        IsActiveLabel.Size = New System.Drawing.Size(85, 20)
        IsActiveLabel.TabIndex = 24
        IsActiveLabel.Text = "Доступен:"
        '
        'IsActiveCheckBox
        '
        Me.IsActiveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.HotelsBindingSource, "IsActive", True))
        Me.IsActiveCheckBox.Location = New System.Drawing.Point(205, 361)
        Me.IsActiveCheckBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.IsActiveCheckBox.Name = "IsActiveCheckBox"
        Me.IsActiveCheckBox.Size = New System.Drawing.Size(13, 16)
        Me.IsActiveCheckBox.TabIndex = 25
        Me.IsActiveCheckBox.UseVisualStyleBackColor = True
        '
        'Гостиницы
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(530, 557)
        Me.Controls.Add(IsActiveLabel)
        Me.Controls.Add(Me.IsActiveCheckBox)
        Me.Controls.Add(RatingLabel)
        Me.Controls.Add(Me.RatingTextBox)
        Me.Controls.Add(HotelTypeLabel)
        Me.Controls.Add(Me.HotelTypeTextBox)
        Me.Controls.Add(CapacityLabel)
        Me.Controls.Add(Me.CapacityTextBox)
        Me.Controls.Add(AddressLabel)
        Me.Controls.Add(Me.AddressTextBox)
        Me.Controls.Add(CityLabel)
        Me.Controls.Add(Me.CityTextBox)
        Me.Controls.Add(CountryLabel)
        Me.Controls.Add(Me.CountryTextBox)
        Me.Controls.Add(HotelNameLabel)
        Me.Controls.Add(Me.HotelNameTextBox)
        Me.Controls.Add(Me.HotelsBindingNavigator)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Гостиницы"
        Me.Text = "Гостиницы"
        CType(Me.TravelAgencyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HotelsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HotelsBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HotelsBindingNavigator.ResumeLayout(False)
        Me.HotelsBindingNavigator.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TravelAgencyDataSet As TravelAgencyDataSet
    Friend WithEvents HotelsBindingSource As BindingSource
    Friend WithEvents HotelsTableAdapter As TravelAgencyDataSetTableAdapters.HotelsTableAdapter
    Friend WithEvents TableAdapterManager As TravelAgencyDataSetTableAdapters.TableAdapterManager
    Friend WithEvents HotelsBindingNavigator As BindingNavigator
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
    Friend WithEvents HotelsBindingNavigatorSaveItem As ToolStripButton
    Friend WithEvents HotelNameTextBox As TextBox
    Friend WithEvents CountryTextBox As TextBox
    Friend WithEvents CityTextBox As TextBox
    Friend WithEvents AddressTextBox As TextBox
    Friend WithEvents CapacityTextBox As TextBox
    Friend WithEvents HotelTypeTextBox As TextBox
    Friend WithEvents RatingTextBox As TextBox
    Friend WithEvents IsActiveCheckBox As CheckBox
End Class
