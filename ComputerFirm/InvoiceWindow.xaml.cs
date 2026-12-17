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
    public partial class InvoiceWindow : Window
    {
        private KP_Orders _order;
        private List<InvoiceItem> _invoiceItems;

        public InvoiceWindow(KP_Orders order)
        {
            InitializeComponent();
            _order = order;
            _invoiceItems = new List<InvoiceItem>();
            LoadInvoice();
        }

        private void LoadInvoice()
        {
            try
            {
                KP_Orders order = App.Context.KP_Orders.FirstOrDefault(x => x.OrderID == _order.OrderID);

                if (order == null)
                {
                    MessageBox.Show("Заказ не найден.", "Счёт", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                InvoiceNumberText.Text = "№ " + order.OrderID;
                InvoiceDateText.Text = "от " + order.OrderDate.ToString("dd.MM.yyyy");
                InvoiceTitleText.Text = "Счёт на оплату по заказу № " + order.OrderID;

                if (order.KP_Clients != null)
                {
                    ClientNameText.Text = order.KP_Clients.FullName;

                    string contact = "";

                    if (!string.IsNullOrWhiteSpace(order.KP_Clients.Phone))
                    {
                        contact += "Тел.: " + order.KP_Clients.Phone;
                    }

                    if (!string.IsNullOrWhiteSpace(order.KP_Clients.Email))
                    {
                        if (!string.IsNullOrWhiteSpace(contact))
                        {
                            contact += " · ";
                        }

                        contact += "E-mail: " + order.KP_Clients.Email;
                    }

                    ClientContactText.Text = string.IsNullOrWhiteSpace(contact) ? "Контактные данные не указаны" : contact;
                    ClientAddressText.Text = string.IsNullOrWhiteSpace(order.KP_Clients.Address) ? "Адрес не указан" : order.KP_Clients.Address;
                }
                else
                {
                    ClientNameText.Text = "Клиент не указан";
                    ClientContactText.Text = "";
                    ClientAddressText.Text = "";
                }

                var orderItems = App.Context.KP_OrderItems
                    .Where(x => x.OrderID == order.OrderID)
                    .OrderBy(x => x.OrderItemID)
                    .ToList();

                _invoiceItems = orderItems.Select((item, index) => new InvoiceItem
                {
                    Number = index + 1,
                    Name = item.KP_Components == null ? "Комплектующее не указано" : item.KP_Components.Name,
                    Quantity = item.Quantity,
                    Price = item.PriceAtOrder,
                    Total = item.LineTotal ?? (item.PriceAtOrder * item.Quantity)
                }).ToList();

                InvoiceItemsDataGrid.ItemsSource = _invoiceItems;

                decimal calculatedTotal = _invoiceItems.Sum(x => x.Total);
                decimal totalAmount = order.TotalAmount > 0 ? order.TotalAmount : calculatedTotal;

                TotalAmountText.Text = totalAmount.ToString("N2") + " ₽";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сформировать счёт:\n" + ex.Message, "Счёт", MessageBoxButton.OK, MessageBoxImage.Error);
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
                    printDialog.PrintDocument(documentPaginatorSource.DocumentPaginator, "Счёт № " + _order.OrderID);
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
            document.FontSize = 11;

            Paragraph companyTitle = new Paragraph();
            companyTitle.Inlines.Add(new Run("КОМПЬЮТЕРНАЯ ФИРМА"));
            companyTitle.FontSize = 18;
            companyTitle.FontWeight = FontWeights.Bold;
            companyTitle.Foreground = Brushes.RoyalBlue;
            document.Blocks.Add(companyTitle);

            Paragraph companyInfo = new Paragraph();
            companyInfo.Inlines.Add(new Run("Продажа комплектующих и сборка персональных компьютеров\nТел.: +7 (000) 000-00-00 · E-mail: info@computerfirm.ru"));
            companyInfo.Margin = new Thickness(0, 0, 0, 20);
            document.Blocks.Add(companyInfo);

            Paragraph invoiceTitle = new Paragraph();
            invoiceTitle.Inlines.Add(new Run("СЧЁТ № " + _order.OrderID + " от " + _order.OrderDate.ToString("dd.MM.yyyy")));
            invoiceTitle.FontSize = 16;
            invoiceTitle.FontWeight = FontWeights.Bold;
            invoiceTitle.Margin = new Thickness(0, 0, 0, 15);
            document.Blocks.Add(invoiceTitle);

            Paragraph clientInfo = new Paragraph();
            clientInfo.Inlines.Add(new Run("Плательщик: " + ClientNameText.Text + "\n" + ClientContactText.Text + "\n" + ClientAddressText.Text));
            clientInfo.Margin = new Thickness(0, 0, 0, 15);
            document.Blocks.Add(clientInfo);

            Table table = new Table();
            table.CellSpacing = 0;
            table.BorderBrush = Brushes.Gray;
            table.BorderThickness = new Thickness(1);

            table.Columns.Add(new TableColumn { Width = new GridLength(45) });
            table.Columns.Add(new TableColumn { Width = new GridLength(260) });
            table.Columns.Add(new TableColumn { Width = new GridLength(65) });
            table.Columns.Add(new TableColumn { Width = new GridLength(95) });
            table.Columns.Add(new TableColumn { Width = new GridLength(105) });

            TableRowGroup rowGroup = new TableRowGroup();
            TableRow headerRow = new TableRow();
            headerRow.Background = Brushes.LightGray;

            headerRow.Cells.Add(CreateTableCell("№", true));
            headerRow.Cells.Add(CreateTableCell("Наименование", true));
            headerRow.Cells.Add(CreateTableCell("Кол-во", true));
            headerRow.Cells.Add(CreateTableCell("Цена, ₽", true));
            headerRow.Cells.Add(CreateTableCell("Сумма, ₽", true));

            rowGroup.Rows.Add(headerRow);

            foreach (InvoiceItem item in _invoiceItems)
            {
                TableRow row = new TableRow();

                row.Cells.Add(CreateTableCell(item.Number.ToString(), false));
                row.Cells.Add(CreateTableCell(item.Name, false));
                row.Cells.Add(CreateTableCell(item.Quantity.ToString(), false));
                row.Cells.Add(CreateTableCell(item.Price.ToString("N2"), false));
                row.Cells.Add(CreateTableCell(item.Total.ToString("N2"), false));

                rowGroup.Rows.Add(row);
            }

            table.RowGroups.Add(rowGroup);
            document.Blocks.Add(table);

            Paragraph totalParagraph = new Paragraph();
            totalParagraph.Inlines.Add(new Run("Итого к оплате: " + TotalAmountText.Text));
            totalParagraph.FontSize = 15;
            totalParagraph.FontWeight = FontWeights.Bold;
            totalParagraph.TextAlignment = TextAlignment.Right;
            totalParagraph.Margin = new Thickness(0, 15, 0, 0);
            document.Blocks.Add(totalParagraph);

            Paragraph validityParagraph = new Paragraph();
            validityParagraph.Inlines.Add(new Run("Счёт действителен в течение 5 рабочих дней."));
            validityParagraph.Margin = new Thickness(0, 20, 0, 0);
            document.Blocks.Add(validityParagraph);

            return document;
        }

        private TableCell CreateTableCell(string text, bool isHeader)
        {
            TableCell cell = new TableCell(new Paragraph(new Run(text)));
            cell.BorderBrush = Brushes.Gray;
            cell.BorderThickness = new Thickness(0.5);
            cell.Padding = new Thickness(5);

            if (isHeader)
            {
                cell.FontWeight = FontWeights.Bold;
            }

            return cell;
        }

        private class InvoiceItem
        {
            public int Number { get; set; }
            public string Name { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public decimal Total { get; set; }
        }
    }
}