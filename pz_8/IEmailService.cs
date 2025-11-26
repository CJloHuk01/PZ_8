using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pz_8
{
    public interface IEmailService
    {
        void SendOrderConfirmation(string customerEmail, int orderId);
    }
}
