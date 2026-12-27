using System;
using System.Collections.Generic;
using System.Text;

namespace TradeJounal.Domain.Exceptions
{
    public sealed class InvalidTradeStateException(string message) : Exception(message);
    
}
