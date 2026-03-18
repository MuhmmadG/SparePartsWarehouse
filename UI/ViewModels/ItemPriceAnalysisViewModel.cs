using MvvmHelpers;
using SparePartsWarehouse.CORE.View;
using SparePartsWarehouse.DATA.Context;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SparePartsWarehouse.UI.ViewModels
{
    public class ItemPriceAnalysisViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;

        public ItemPriceAnalysisViewModel(AppDbContext context)
        {
            _context = context;
            LoadData();
        }

        public ObservableCollection<ItemPriceListView> AllData { get; set; } = new();
        public ObservableCollection<ItemPriceListView> FilteredData { get; set; } = new();

        public ObservableCollection<string> Categories { get; set; } = new();
        public ObservableCollection<string> Items { get; set; } = new();
        public ObservableCollection<string> ItemCodes { get; set; } = new();

        private string _selectedCategory;
        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
                FilterItems();
            }
        }

        private string _selectedItem;
        public string SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
                FilterItemCodes();
            }
        }

        private string _selectedItemCode;
        public string SelectedItemCode
        {
            get => _selectedItemCode;
            set
            {
                _selectedItemCode = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        private void LoadData()
        {
            var data = _context.ItemPriceLists.ToList();

            AllData = new ObservableCollection<ItemPriceListView>(data);
            FilteredData = new ObservableCollection<ItemPriceListView>(data);

            Categories = new ObservableCollection<string>(data.Select(x => x.CategoryName).Distinct());
        }

        private void FilterItems()
        {
            if (string.IsNullOrEmpty(SelectedCategory)) return;

            var items = AllData
                .Where(x => x.CategoryName == SelectedCategory)
                .Select(x => x.ItemName)
                .Distinct();

            Items = new ObservableCollection<string>(items);
            OnPropertyChanged(nameof(Items));
        }

        private void FilterItemCodes()
        {
            if (string.IsNullOrEmpty(SelectedItem)) return;

            var codes = AllData
                .Where(x => x.ItemName == SelectedItem)
                .Select(x => x.ItemCode)
                .Distinct();

            ItemCodes = new ObservableCollection<string>(codes);
            OnPropertyChanged(nameof(ItemCodes));
        }

        private void ApplyFilter()
        {
            var result = AllData.AsEnumerable();

            if (!string.IsNullOrEmpty(SelectedCategory))
                result = result.Where(x => x.CategoryName == SelectedCategory);

            if (!string.IsNullOrEmpty(SelectedItem))
                result = result.Where(x => x.ItemName == SelectedItem);

            if (!string.IsNullOrEmpty(SelectedItemCode))
                result = result.Where(x => x.ItemCode == SelectedItemCode);

            FilteredData = new ObservableCollection<ItemPriceListView>(result);
            OnPropertyChanged(nameof(FilteredData));
        }
    }
}
