namespace AutomaticDtr.Services;

public static class Money
{
    public static decimal ToPesos(long centavos) => centavos / 100m;

    // Rounding payroll calculations is a policy decision. Never silently
    // truncate a fraction of a centavo at the storage boundary.
    public static long ToCentavos(decimal pesos)
    {
        var centavos = pesos * 100m;
        if (centavos != decimal.Truncate(centavos))
            throw new ArgumentException("Enter an amount with at most two decimal places.", nameof(pesos));
        return checked((long)centavos);
    }
}
