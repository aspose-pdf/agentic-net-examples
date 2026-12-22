// Export PDF Form Fields to FDF File
//
// Loads a PDF form, enumerates all form fields, and writes their names and values to a basic FDF
// file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // Core form API

class Program
{
    static void Main()
    {
        const string inputPdf = "FormB.pdf";
        const string outputFdf = "FormB_fields.fdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for proper disposal
        using (Document doc = new Document(inputPdf))
        {
            // Enumerate all form fields and display their names and values
            foreach (Field field in doc.Form.Fields)
            {
                Console.WriteLine($"Field: {field.FullName}, Value: {field.Value}");
            }

            // Export form data to a simple FDF file (core API does not provide ExportFdf,
            // so we create a minimal FDF representation manually).
            ExportFieldsToFdf(doc, outputFdf);
        }

        Console.WriteLine($"Form data exported to '{outputFdf}'.");
    }

    /// <summary>
    /// Writes a very basic FDF file containing the names and values of the form fields.
    /// This implementation follows the FDF 1.2 specification enough for most simple cases.
    /// It does not handle complex data types, binary streams, or special characters –
    /// those would need proper PDF string escaping which is beyond the scope of this example.
    /// </summary>
    private static void ExportFieldsToFdf(Document doc, string fdfPath)
    {
        using (StreamWriter writer = new StreamWriter(fdfPath, false))
        {
            // FDF header
            writer.WriteLine("%FDF-1.2");
            writer.WriteLine("%âãÏÓ"); // binary comment required by the spec
            writer.WriteLine("1 0 obj");
            writer.WriteLine("<< /FDF << /Fields [");

            foreach (Field field in doc.Form.Fields)
            {
                string name = EscapeFdfString(field.FullName ?? string.Empty);
                string value = EscapeFdfString(field.Value?.ToString() ?? string.Empty);
                writer.WriteLine($"<< /T ({name}) /V ({value}) >>");
            }

            writer.WriteLine("] >> >>");
            writer.WriteLine("endobj");
            writer.WriteLine("trailer");
            writer.WriteLine("<< /Root 1 0 R >>");
            writer.WriteLine("%%EOF");
        }
    }

    /// <summary>
    /// Escapes characters that are not allowed directly inside an FDF string.
    /// For simplicity we only escape backslashes and parentheses.
    /// </summary>
    private static string EscapeFdfString(string input)
    {
        return input.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    }
}
