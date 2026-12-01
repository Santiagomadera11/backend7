namespace Syspharma.Domain
{
    /// <summary>
    /// Precio de venta a partir del costo y la ganancia sobre la venta: costo / (1 - ganancia).
    /// Se redondea a los $50 hacia arriba, así la ganancia nunca queda por debajo de la pedida.
    /// </summary>
    public static class PrecioVentaCalculator
    {
        private const decimal MultiploRedondeo = 50m;

        public static decimal? Calcular(decimal costo, decimal? porcentajeGanancia)
        {
            if (!porcentajeGanancia.HasValue || costo <= 0 || porcentajeGanancia < 0 || porcentajeGanancia >= 100)
                return null;

            return RedondearHaciaArriba(costo / (1 - porcentajeGanancia.Value / 100m));
        }

        /// <summary>Precio de otra forma de venta (blíster, caja) conservando su proporción con la unidad.</summary>
        public static decimal AjustarFormaVenta(decimal precioForma, int factor, decimal precioAnterior, decimal precioNuevo)
        {
            if (precioAnterior <= 0 || precioForma <= 0)
                return precioNuevo * factor;

            return RedondearHaciaArriba(precioForma * precioNuevo / precioAnterior);
        }

        // El redondeo previo a centavos evita que un decimal residual suba el precio otros $50.
        private static decimal RedondearHaciaArriba(decimal valor) =>
            Math.Ceiling(Math.Round(valor, 2) / MultiploRedondeo) * MultiploRedondeo;
    }
}
