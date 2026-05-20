Public Class Состав_групп
    Private Sub GroupCompositionBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles GroupCompositionBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.GroupCompositionBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.TravelAgencyDataSet)

    End Sub

    Private Sub Состав_групп_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.TourGroups". При необходимости она может быть перемещена или удалена.
        Me.TourGroupsTableAdapter.Fill(Me.TravelAgencyDataSet.TourGroups)
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.Tourists". При необходимости она может быть перемещена или удалена.
        Me.TouristsTableAdapter.Fill(Me.TravelAgencyDataSet.Tourists)
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.GroupComposition". При необходимости она может быть перемещена или удалена.
        Me.GroupCompositionTableAdapter.Fill(Me.TravelAgencyDataSet.GroupComposition)

    End Sub
End Class