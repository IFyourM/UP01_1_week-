using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace CoffeeCantata.Windows
{
    public partial class ReceiptWindow : Window
    {
        private Models.Orders _order;
        private List<Helpers.OrderItem> _items;
        private string _userFIO;

        public ReceiptWindow(Models.Orders order, List<Helpers.OrderItem> items, string userFIO)
        {
            InitializeComponent();
            _order = order;
            _items = items;
            _userFIO = userFIO;
            LoadReceiptData();
        }

        private void LoadReceiptData()
        {
            using (var db = new Models.УП_01Entities())
            {
                pickupCodeText.Text = _order.PickupCode.ToString();
                orderDateText.Text = _order.OrderDate.ToString("dd.MM.yyyy HH:mm");
                orderNumberText.Text = _order.OrderNumber.ToString();
                clientNameText.Text = _userFIO;

                itemsList.ItemsSource = _items;

                double totalSum = _items.Sum(x => x.TotalPrice);
                double discountSum = _items.Sum(x => x.TotalPrice - x.DiscountedTotal);
                double finalSum = _items.Sum(x => x.DiscountedTotal);

                totalSumText.Text = $"{totalSum:F2} руб.";
                discountSumText.Text = $"{discountSum:F2} руб.";
                finalSumText.Text = $"{finalSum:F2} руб.";

                var pickupPoint = db.PickupPoints.FirstOrDefault(x => x.IDPickupPoint == _order.IDPicupPoint);
                if (pickupPoint != null)
                {
                    pickupPointText.Text = $"{pickupPoint.City}, {pickupPoint.Street}, {pickupPoint.Home}";
                }

                int deliveryDays = Helpers.OrderHelper.GetDeliveryDays();
                deliveryDaysText.Text = deliveryDays.ToString();
            }
        }

        private void savePdfButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Microsoft.Win32.SaveFileDialog saveDialog = new Microsoft.Win32.SaveFileDialog();
                saveDialog.Filter = "HTML files (*.html)|*.html|PDF files (*.pdf)|*.pdf";
                saveDialog.FileName = $"Талон_заказ_{_order.OrderNumber}.html";

                if (saveDialog.ShowDialog() == true)
                {
                    // Генерируем HTML содержимое
                    string htmlContent = GenerateHtmlReceipt();
                    File.WriteAllText(saveDialog.FileName, htmlContent, Encoding.UTF8);

                    MessageBox.Show($"Талон сохранен!\n\nФайл: {saveDialog.FileName}\n\nЧтобы сохранить как PDF:\n1. Откройте файл в браузере\n2. Нажмите Ctrl+P\n3. Выберите 'Сохранить как PDF'",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Открываем файл в браузере
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(saveDialog.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GenerateHtmlReceipt()
        {
            // Формируем состав заказа в HTML
            StringBuilder itemsHtml = new StringBuilder();
            foreach (var item in _items)
            {
                itemsHtml.AppendLine($@"
                    <tr>
                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>{item.Product.ProductName}</td>
                        <td style='padding: 8px; border-bottom: 1px solid #ddd; text-align: center;'>{item.Quantity}</td>
                        <td style='padding: 8px; border-bottom: 1px solid #ddd; text-align: right;'>{item.Product.Price:F2} руб.</td>
                        <td style='padding: 8px; border-bottom: 1px solid #ddd; text-align: right;'><b>{item.TotalPrice:F2} руб.</b></td>
                    </tr>");
            }

            double totalSum = _items.Sum(x => x.TotalPrice);
            double discountSum = _items.Sum(x => x.TotalPrice - x.DiscountedTotal);
            double finalSum = _items.Sum(x => x.DiscountedTotal);

            string html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>Талон на получение заказа №{_order.OrderNumber}</title>
    <style>
        body {{
            font-family: 'Georgia', 'Times New Roman', serif;
            margin: 0;
            padding: 20px;
            background-color: #F5DEB3;
        }}
        .receipt {{
            max-width: 600px;
            margin: 0 auto;
            background: white;
            border: 2px solid #8B4513;
            border-radius: 15px;
            padding: 20px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
        }}
        .header {{
            text-align: center;
            border-bottom: 2px solid #8B4513;
            padding-bottom: 10px;
            margin-bottom: 20px;
        }}
        .header h1 {{
            color: #8B4513;
            margin: 0;
            font-size: 24px;
        }}
        .pickup-code {{
            text-align: center;
            background: #f0f0f0;
            padding: 15px;
            border-radius: 10px;
            margin: 20px 0;
            border: 2px solid #8B4513;
        }}
        .pickup-code .code {{
            font-size: 36px;
            font-weight: bold;
            color: red;
            letter-spacing: 5px;
        }}
        .info {{
            margin: 20px 0;
            padding: 10px;
            background: #f9f9f9;
            border-radius: 10px;
        }}
        .info p {{
            margin: 8px 0;
        }}
        table {{
            width: 100%;
            border-collapse: collapse;
            margin: 15px 0;
        }}
        th {{
            background-color: #8B4513;
            color: white;
            padding: 10px;
            text-align: left;
        }}
        .total {{
            text-align: right;
            margin-top: 20px;
            padding-top: 10px;
            border-top: 2px solid #8B4513;
        }}
        .total p {{
            font-size: 18px;
            margin: 5px 0;
        }}
        .final {{
            font-size: 24px;
            font-weight: bold;
            color: green;
        }}
        .footer {{
            text-align: center;
            margin-top: 20px;
            padding-top: 10px;
            border-top: 1px solid #ddd;
            font-size: 12px;
            color: #666;
        }}
    </style>
</head>
<body>
    <div class='receipt'>
        <div class='header'>
            <h1>Кофейная кантата</h1>
            <p>ТАЛОН НА ПОЛУЧЕНИЕ ЗАКАЗА</p>
        </div>
        
        <div class='pickup-code'>
            <div class='code'>{_order.PickupCode}</div>
            <p>Код получения заказа</p>
        </div>
        
        <div class='info'>
            <p><strong>Дата заказа:</strong> {_order.OrderDate.ToString("dd.MM.yyyy HH:mm")}</p>
            <p><strong>Номер заказа:</strong> {_order.OrderNumber}</p>
            <p><strong>Клиент:</strong> {_userFIO}</p>
            <p><strong>Пункт выдачи:</strong> {pickupPointText.Text}</p>
            <p><strong>Срок доставки:</strong> {deliveryDaysText.Text} дня(ей)</p>
        </div>
        
        <h3>Состав заказа:</h3>
        <table>
            <tr>
                <th>Товар</th>
                <th>Кол-во</th>
                <th>Цена</th>
                <th>Сумма</th>
            </tr>
            {itemsHtml.ToString()}
        </table>
        
        <div class='total'>
            <p><strong>Сумма без скидки:</strong> {totalSum:F2} руб.</p>
            <p><strong>Скидка:</strong> <span style='color: red;'>{discountSum:F2} руб.</span></p>
            <p class='final'>ИТОГО К ОПЛАТЕ: {finalSum:F2} руб.</p>
        </div>
        
        <div class='footer'>
            <p>ВНИМАНИЕ! Сохраните этот талон.</p>
            <p>Код получения необходим для получения заказа.</p>
        </div>
    </div>
</body>
</html>";

            return html;
        }

        private void closeButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}