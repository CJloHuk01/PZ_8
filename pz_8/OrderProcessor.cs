using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pz_8
{
    public class OrderProcessor
    {
        private readonly IDatabase _database;
        private readonly IEmailService _emailService;
        private const decimal EMAIL_THRESHOLD = 100m;

        public OrderProcessor(IDatabase database, IEmailService emailService)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));
            _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        }
        public bool ProcessOrder(Order order)
        {
            ValidateOrder(order);

            if (!IsValidOrderAmount(order.TotalAmount))
                return false;

            EnsureDatabaseConnection();

            return TryProcessOrder(order);
        }
        private void ValidateOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));
        }
        private bool IsValidOrderAmount(decimal amount)
        {
            return amount > 0;
        }
        private void EnsureDatabaseConnection()
        {
            if (!_database.IsConnected)
            {
                _database.Connect();
            }
        }
        private bool TryProcessOrder(Order order)
        {
            try
            {
                ProcessOrderInternal(order);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private void ProcessOrderInternal(Order order)
        {
            _database.Save(order);

            if (ShouldSendConfirmationEmail(order.TotalAmount))
            {
                SendOrderConfirmationEmail(order);
            }

            order.IsProcessed = true;
        }
        private bool ShouldSendConfirmationEmail(decimal orderAmount)
        {
            return orderAmount > EMAIL_THRESHOLD;
        }

        private void SendOrderConfirmationEmail(Order order)
        {
            _emailService.SendOrderConfirmation(order.CustomerEmail, order.Id);
        }
    }
}
