using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace ComputerFirm
{
    public partial class SpecificationWindow : Window
    {
        private KP_Orders _order;
        private List<SpecificationItem> _specificationItems;

        public SpecificationWindow(KP_Orders order)
        {
            InitializeComponent();

            _order = order;
            _specificationItems = new List<SpecificationItem>();

            LoadSpecification();
        }

        private void LoadSpecification()
        {
            try
            {
                KP_Orders order = App.Context.KP_Orders.FirstOrDefault(x => x.OrderID == _order.OrderID);

                if (order == null)
                {
                    MessageBox.Show("Заказ не найден.", "Спецификация", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                OrderNumberText.Text = "Заказ № " + order.OrderID;
                OrderDateText.Text = "от " + order.OrderDate.ToString("dd.MM.yyyy");
                ClientNameText.Text = order.KP_Clients == null ? "Клиент не указан" : order.KP_Clients.FullName;
                DueDateText.Text = order.DueDate.ToString("dd.MM.yyyy");

                var orderItems = App.Context.KP_OrderItems
                    .Where(x => x.OrderID == order.OrderID)
                    .OrderBy(x => x.OrderItemID)
                    .ToList();

                _specificationItems = orderItems.Select((item, index) => new SpecificationItem
                {
                    Number = index + 1,
                    Name = item.KP_Components == null ? "Комплектующее не указано" : item.KP_Components.Name,
                    CategoryName = item.KP_Components == null || item.KP_Components.KP_Categories == null ? "" : item.KP_Components.KP_Categories.Name,
                    Specs = item.KP_Components == null ? "" : item.KP_Components.Specs,
                    Quantity = item.Quantity,
                    Price = item.PriceAtOrder,
                    Total = item.LineTotal ?? (item.PriceAtOrder * item.Quantity)
                }).ToList();

                SpecificationItemsDataGrid.ItemsSource = _specificationItems;

                decimal calculatedTotal = _specificationItems.Sum(x => x.Total);
                decimal totalAmount = order.TotalAmount > 0 ? order.TotalAmount : calculatedTotal;

                TotalAmountText.Text = totalAmount.ToString("N2") + " ₽";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сформировать спецификацию:\n" + ex.Message, "Спецификация", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();

                if (printDialog.ShowDialog() == true)
                {
                    FlowDocument document = CreatePrintDocument();

                    document.PagePadding = new Thickness(40);
                    document.PageWidth = printDialog.PrintableAreaWidth;
                    document.PageHeight = printDialog.PrintableAreaHeight;
                    document.ColumnWidth = double.PositiveInfinity;

                    IDocumentPaginatorSource documentPaginatorSource = document;
                    printDialog.PrintDocument(documentPaginatorSource.DocumentPaginator, "Спецификация заказа № " + _order.OrderID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выполнить печать:\n" + ex.Message, "Печать", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private FlowDocument CreatePrintDocument()
        {
            FlowDocument document = new FlowDocument();
            document.FontFamily = new FontFamily("Segoe UI");
            document.FontSize = 10;

            Paragraph companyTitle = new Paragraph();
            companyTitle.Inlines.Add(new Run("КОМПЬЮТЕРНАЯ ФИРМА"));
            companyTitle.FontSize = 18;
            companyTitle.FontWeight = FontWeights.Bold;
            companyTitle.Foreground = Brushes.RoyalBlue;
            document.Blocks.Add(companyTitle);

            Paragraph documentTitle = new Paragraph();
            documentTitle.Inlines.Add(new Run("ТЕХНИЧЕСКАЯ СПЕЦИФИКАЦИЯ К ЗАКАЗУ № " + _order.OrderID + " от " + _order.OrderDate.ToString("dd.MM.yyyy")));
            documentTitle.FontSize = 14;
            documentTitle.FontWeight = FontWeights.Bold;
            documentTitle.Margin = new Thickness(0, 10, 0, 15);
            document.Blocks.Add(documentTitle);

            Paragraph orderInfo = new Paragraph();
            orderInfo.Inlines.Add(new Run("Клиент: " + ClientNameText.Text + "\nСрок изготовления: " + DueDateText.Text));
            orderInfo.Margin = new Thickness(0, 0, 0, 15);
            document.Blocks.Add(orderInfo);

            Table table = new Table();
            table.CellSpacing = 0;
            table.BorderBrush = Brushes.Gray;
            table.BorderThickness = new Thickness(1);

            table.Columns.Add(new TableColumn { Width = new GridLength(35) });
            table.Columns.Add(new TableColumn { Width = new GridLength(170) });
            table.Columns.Add(new TableColumn { Width = new GridLength(100) });
            table.Columns.Add(new TableColumn { Width = new GridLength(170) });
            table.Columns.Add(new TableColumn { Width = new GridLength(55) });
            table.Columns.Add(new TableColumn { Width = new GridLength(75) });
            table.Columns.Add(new TableColumn { Width = new GridLength(80) });

            TableRowGroup rowGroup = new TableRowGroup();
            TableRow headerRow = new TableRow();
            headerRow.Background = Brushes.LightGray;

            headerRow.Cells.Add(CreateTableCell("№", true));
            headerRow.Cells.Add(CreateTableCell("Комплектующее", true));
            headerRow.Cells.Add(CreateTableCell("Категория", true));
            headerRow.Cells.Add(CreateTableCell("Характеристики", true));
            headerRow.Cells.Add(CreateTableCell("Кол-во", true));
            headerRow.Cells.Add(CreateTableCell("Цена", true));
            headerRow.Cells.Add(CreateTableCell("Сумма", true));

            rowGroup.Rows.Add(headerRow);

            foreach (SpecificationItem item in _specificationItems)
            {
                TableRow row = new TableRow();

                row.Cells.Add(CreateTableCell(item.Number.ToString(), false));
                row.Cells.Add(CreateTableCell(item.Name, false));
                row.Cells.Add(CreateTableCell(item.CategoryName, false));
                row.Cells.Add(CreateTableCell(item.Specs, false));
                row.Cells.Add(CreateTableCell(item.Quantity.ToString(), false));
                row.Cells.Add(CreateTableCell(item.Price.ToString("N2"), false));
                row.Cells.Add(CreateTableCell(item.Total.ToString("N2"), false));

                rowGroup.Rows.Add(row);
            }

            table.RowGroups.Add(rowGroup);
            document.Blocks.Add(table);

            Paragraph totalParagraph = new Paragraph();
            totalParagraph.Inlines.Add(new Run("Итоговая стоимость: " + TotalAmountText.Text));
            totalParagraph.FontSize = 14;
            totalParagraph.FontWeight = FontWeights.Bold;
            totalParagraph.TextAlignment = TextAlignment.Right;
            totalParagraph.Margin = new Thickness(0, 15, 0, 0);
            document.Blocks.Add(totalParagraph);

            return document;
        }

        private TableCell CreateTableCell(string text, bool isHeader)
        {
            TableCell cell = new TableCell(new Paragraph(new Run(text ?? "")));
            cell.BorderBrush = Brushes.Gray;
            cell.BorderThickness = new Thickness(0.5);
            cell.Padding = new Thickness(4);

            if (isHeader)
            {
                cell.FontWeight = FontWeights.Bold;
            }

            return cell;
        }

        private class SpecificationItem
        {
            public int Number { get; set; }
            public string Name { get; set; }
            public string CategoryName { get; set; }
            public string Specs { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public decimal Total { get; set; }
        }
    }
}