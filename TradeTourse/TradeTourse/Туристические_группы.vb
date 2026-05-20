Public Class Туристические_группы
    Private Sub TourGroupsBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TourGroupsBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TourGroupsBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.TravelAgencyDataSet)

    End Sub

    Private Sub Туристические_группы_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.Tours". При необходимости она может быть перемещена или удалена.
        Me.ToursTableAdapter.Fill(Me.TravelAgencyDataSet.Tours)
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.GroupComposition". При необходимости она может быть перемещена или удалена.
        Me.GroupCompositionTableAdapter.Fill(Me.TravelAgencyDataSet.GroupComposition)
        'TODO: данная строка кода позволяет загрузить данные в таблицу "TravelAgencyDataSet.TourGroups". При необходимости она может быть перемещена или удалена.
        Me.TourGroupsTableAdapter.Fill(Me.TravelAgencyDataSet.TourGroups)

    End Sub
End Class