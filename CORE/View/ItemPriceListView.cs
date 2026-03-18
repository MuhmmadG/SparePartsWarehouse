using System;
using System.Collections.Generic;
using System.Text;

namespace SparePartsWarehouse.CORE.View
{
    public class ItemPriceListView
    {
        public DateTime Date { get; set; }
        public string SupplierName { get; set; }
        public string NumberInvoice { get; set; }
        public string PurchasedBy { get; set; }
        public string CategoryName { get; set; }
        public string ItemName { get; set; }
        public string ItemCode { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
