namespace Syspharma.Domain
{
    /// <summary>
    /// Precio de venta a partir del costo y la ganancia sobre la venta: costo / (1 - ganancia).
    /// Todo precio de venta se redondea a la centena más cercana: 12.550 → 12.600 y 12.540 → 12.500.
    /// </summary>
    public static class PrecioVentaCalculator
    {
        private const decimal Centena = 100m;

        public static decimal? Calcular(decimal costo, decimal? porcentajeGanancia)
        {
            if (!porcentajeGanancia.HasValue || costo <= 0 || porcentajeGanancia < 0 || porcentajeGanancia >= 100)
                return null;

            return Redondear(costo / (1 - porcentajeGanancia.Value / 100m));
        }

        /// <summary>Un precio mayor que cero nunca queda en $0: lo mínimo es una centena.</summary>
        public static decimal Redondear(decimal valor)
        {
            if (valor <= 0) return 0;
            var redondeado = Math.Round(valor / Centena, MidpointRounding.AwayFromZero) * Centena;
            return redondeado > 0 ? redondeado : Centena;
        }
    }
}
