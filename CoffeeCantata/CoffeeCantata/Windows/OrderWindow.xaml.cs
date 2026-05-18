using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CoffeeCantata.Windows
{
    public partial class OrderWindow : Window
    {
        Models.УП_01Entities db = new Models.УП_01Entities();
        private string currentUserFIO = "";

        public OrderWindow(string userFIO = "Гость")
        {
            InitializeComponent();
            currentUserFIO = userFIO;
            UpdateOrderDisplay();
        }

        private void UpdateOrderDisplay()
        {
            orderList.ItemsSource = null;
            orderList.ItemsSource = Helpers.OrderHelper.CurrentOrder;

            totalItemsText.Text = Helpers.OrderHelper.GetTotalItems().ToString();
            totalSumText.Text = $"{Helpers.OrderHelper.GetTotalSum():F2} р.";
            discountSumText.Text = $"{Helpers.OrderHelper.GetDiscountSum():F2} р.";
            finalSumText.Text = $"{Helpers.OrderHelper.GetFinalSum():F2} р.";
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as Helpers.OrderItem;

            if (item != null)
            {
                Helpers.OrderHelper.RemoveComplete(item.Product.IDTovar);
                UpdateOrderDisplay();
            }
        }

        private void clearOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите очистить весь заказ?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Helpers.OrderHelper.ClearOrder();
                UpdateOrderDisplay();
            }
        }

        private void confirmOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Helpers.OrderHelper.CurrentOrder.Any())
            {
                MessageBox.Show("Корзина пуста! Добавьте товары в заказ.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
              
                int authorizedClientId = 1; // Значение по умолчанию

                if (currentUserFIO != "Гость")
                {
                
                    var user = db.Users.FirstOrDefault(x =>
                        (x.LasrtName + " " + x.FirstName + " " + x.Middlename).Trim() == currentUserFIO);

                    if (user != null)
                    {
                        authorizedClientId = user.IDUsers;
                    }
                    else
                    {
                        MessageBox.Show("Пользователь не найден в базе данных!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
                else
                {
                    
                    var guestUser = db.Users.FirstOrDefault();
                    if (guestUser != null)
                    {
                        authorizedClientId = guestUser.IDUsers;
                    }
                    else
                    {
                        MessageBox.Show("В базе данных нет пользователей!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

            
                var pickupPoint = db.PickupPoints.FirstOrDefault();
                if (pickupPoint == null)
                {
                    MessageBox.Show("В базе данных нет пунктов выдачи!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                int pickupPointId = pickupPoint.IDPickupPoint;

           
                int pickupCode = Helpers.OrderHelper.GeneratePickupCode();
                int deliveryDays = Helpers.OrderHelper.GetDeliveryDays();

           
                int nextOrderId = 1;
                if (db.Orders.Any())
                {
                    nextOrderId = db.Orders.Max(x => x.IDOrder) + 1;
                }
                var order = new Models.Orders
                {
                    IDOrder = nextOrderId,
                    OrderNumber = Helpers.OrderHelper.GetNextOrderNumber(),
                    OrderDate = DateTime.Now,
                    DekiveryDate = DateTime.Now.AddDays(deliveryDays),
                    IDPicupPoint = pickupPointId,
                    IDAuthorizedCient = authorizedClientId,
                    PickupCode = pickupCode,
                    IDStatus = 2  
                };

                db.Orders.Add(order);
                db.SaveChanges();
                foreach (var item in Helpers.OrderHelper.CurrentOrder)
                {

                    int nextOrderTovarId = 1;
                    if (db.OrdersTovars.Any())
                    {
                        nextOrderTovarId = db.OrdersTovars.Max(x => x.IDOrderTovar) + 1;
                    }

                    var orderItem = new Models.OrdersTovars
                    {
                        IDOrderTovar = nextOrderTovarId,
                        IDOrder = order.IDOrder,
                        IDTovar = item.Product.IDTovar,
                        Quantity = item.Quantity
                    };
                    db.OrdersTovars.Add(orderItem);


                    var product = db.Towars.Find(item.Product.IDTovar);
                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                    }
                }

                db.SaveChanges();

                var receiptWindow = new ReceiptWindow(order, Helpers.OrderHelper.CurrentOrder.ToList(), currentUserFIO);
                receiptWindow.ShowDialog();

               
                Helpers.OrderHelper.ClearOrder();
                UpdateOrderDisplay();
                Close();
            }
            catch (Exception ex)
            {
                string errorMsg = "Ошибка: " + ex.Message;

                if (ex.InnerException != null)
                {
                    errorMsg += "\n\nInner: " + ex.InnerException.Message;

                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += "\n\nInnerInner: " + ex.InnerException.InnerException.Message;
                    }
                }

                MessageBox.Show(errorMsg, "Ошибка при оформлении заказа",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void closeButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}