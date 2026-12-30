// Convert XML Form Data to FDF with FormDataConverter
//
// Shows how to convert an XML form data file into an FDF file using
// Aspose.Pdf.Facades.FormDataConverter, handling both the modern ConvertXmlToFdf method and the
// legacy BindXml/SaveFdf workflow.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.Reflection;
using Aspose.Pdf.Facades;

public static class XmlToFdfConverter
{
    /// <summary>
    /// Converts an XML form data file to an FDF file using Aspose.Pdf.Facades.FormDataConverter.
    /// Supports both the newer `ConvertXmlToFdf` API and the legacy `BindXml`/`SaveFdf` API.
    /// </summary>
    /// <param name="xmlPath">Full path to the source XML file.</param>
    /// <param name="fdfPath">Full path where the resulting FDF file will be saved.</param>
    public static void Convert(string xmlPath, string fdfPath)
    {
        // Validate input arguments
        if (string.IsNullOrWhiteSpace(xmlPath))
            throw new ArgumentException("Source XML path must be provided.", nameof(xmlPath));

        if (string.IsNullOrWhiteSpace(fdfPath))
            throw new ArgumentException("Destination FDF path must be provided.", nameof(fdfPath));

        // FormDataConverter does NOT implement IDisposable – instantiate directly.
        FormDataConverter converter = new FormDataConverter();

        // Prefer the modern API if it exists.
        MethodInfo modernMethod = typeof(FormDataConverter).GetMethod("ConvertXmlToFdf", new[] { typeof(string), typeof(string) });
        if (modernMethod != null)
        {
            // Newer versions expose ConvertXmlToFdf(xmlPath, fdfPath).
            modernMethod.Invoke(converter, new object[] { xmlPath, fdfPath });
            return;
        }

        // Fallback to the legacy API (BindXml + SaveFdf).
        MethodInfo bindMethod = typeof(FormDataConverter).GetMethod("BindXml", new[] { typeof(string) });
        MethodInfo saveMethod = typeof(FormDataConverter).GetMethod("SaveFdf", new[] { typeof(string) });
        if (bindMethod == null || saveMethod == null)
            throw new NotSupportedException("FormDataConverter does not expose a supported XML‑to‑FDF conversion method in this library version.");

        bindMethod.Invoke(converter, new object[] { xmlPath });
        saveMethod.Invoke(converter, new object[] { fdfPath });
    }
}

public class Program
{
    // Entry point required for compilation when the project is built as an executable.
    public static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine("Usage: XmlToFdfConverter <xmlPath> <fdfPath>");
            return;
        }

        try
        {
            XmlToFdfConverter.Convert(args[0], args[1]);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}