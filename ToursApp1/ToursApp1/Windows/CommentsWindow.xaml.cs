using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ToursApp1.Windows
{
    public partial class CommentsWindow : Window
    {
        public static ToursEntities _context = new ToursEntities();
        private List<HotelComment> _allComments;

        public CommentsWindow()
        {
            InitializeComponent();
            LoadData();
            NameAuthor.TextChanged += NameAuthor_TextChanged;
        }

        private void LoadData()
        {
            _allComments = new List<HotelComment>();
            foreach (var comment in _context.HotelComment.Include(h => h.Hotel))
            {
                _allComments.Add(comment);
            }

            var authors = new List<string>();
            foreach (var comment in _allComments)
            {
                if (!authors.Contains(comment.Author))
                {
                    authors.Add(comment.Author);
                }
            }

            authors.Sort();
            authors.Insert(0, "Все авторы");

            CmbType.ItemsSource = authors;
            CmbType.SelectedIndex = 0;
            DataGridComments.ItemsSource = _allComments;
        }

        private void CmbType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void NameAuthor_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allComments == null) return;

            var filtered = _allComments.AsEnumerable();

            if (CmbType.SelectedItem is string selectedAuthor && selectedAuthor != "Все авторы")
            {
                filtered = filtered.Where(c => c.Author == selectedAuthor);
            }

            if (!string.IsNullOrWhiteSpace(NameAuthor.Text))
            {
                string searchText = NameAuthor.Text.Trim().ToLower();
                filtered = filtered.Where(c => c.Author.ToLower().Contains(searchText));
            }

            DataGridComments.ItemsSource = filtered.ToList();
        }
    }
}