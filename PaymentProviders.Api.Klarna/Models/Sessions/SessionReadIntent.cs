namespace PaymentProviders.Api.Klarna.Models;

public static class SessionReadIntent
{
    public const string Buy = "buy";

    public const string Tokenize = "tokenize";

    public const string BuyAndTokenize = "buy_and_tokenize";
}
