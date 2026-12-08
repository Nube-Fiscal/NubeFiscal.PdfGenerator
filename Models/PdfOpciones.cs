namespace NubeFiscal.PdfGenerator.Models;

/// <summary>
/// Opciones de presentación para personalizar la generación del PDF sin alterar los datos del CFDI.
/// </summary>
public class PdfOpciones
{
    /// <summary>
    /// Etiqueta mostrada para el campo <c>SalarioBaseCotApor</c> del Complemento de Nómina 1.2.
    /// Si es <c>null</c> o vacía, se usa el texto oficial abreviado <c>"Sal. base cot. apor.:"</c>.
    /// </summary>
    public string? EtiquetaSalarioBaseCotApor { get; set; }
}
