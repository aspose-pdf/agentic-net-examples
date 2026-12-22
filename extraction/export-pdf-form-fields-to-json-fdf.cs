// Load FormF.pdf, enumerate Document.Form fields, and export all field data to FormF_fields.fdf.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "FormF.pdf";
        const string outputFdf = "FormF_fields.fdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Enumerate all form fields and output their names and values
            Console.WriteLine("Form fields:");
            foreach (Field field in doc.Form.Fields)
            {
                string name = field.PartialName;
                string value = field.Value?.ToString() ?? string.Empty;
                Console.WriteLine($"{name} = {value}");
            }

            // Export the form data to an FDF file using core API only (no Aspose.Pdf.Fdf assembly)
            ExportFormToFdf(doc, inputPath, outputFdf);
        }

        Console.WriteLine($"Form data exported to '{outputFdf}'.");
    }

    /// <summary>
    /// Writes a minimal FDF representation of the form fields.
    /// This implementation uses only the core Aspose.Pdf APIs and does not rely on the Aspose.Pdf.Fdf assembly.
    /// </summary>
    private static void ExportFormToFdf(Document doc, string pdfFilePath, string fdfPath)
    {
        using (var writer = new StreamWriter(fdfPath, false))
        {
            // Header
            writer.WriteLine("%FDF-1.2");
            writer.WriteLine("%âãÏÓ");
            writer.WriteLine("1 0 obj");
            writer.WriteLine("<<");
            writer.WriteLine($"/F ({Escape(Path.GetFileName(pdfFilePath))})");
            writer.WriteLine("/Fields [");

            // Fields
            foreach (Field field in doc.Form.Fields)
            {
                string name = field.PartialName ?? string.Empty;
                string value = field.Value?.ToString() ?? string.Empty;
                writer.WriteLine("<<");
                writer.WriteLine($"/T ({Escape(name)})");
                writer.WriteLine($"/V ({Escape(value)})");
                writer.WriteLine(">>");
            }

            // Footer
            writer.WriteLine("]");
            writer.WriteLine(">>");
            writer.WriteLine("endobj");
            writer.WriteLine("trailer");
            writer.WriteLine("<< /Root 1 0 R >>");
            writer.WriteLine("%%EOF");
        }
    }

    /// <summary>
    /// Escapes characters that have special meaning in PDF strings.
    /// </summary>
    private static string Escape(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        return text
            .Replace("\\", "\\\\")   // backslash
            .Replace("(", "\\(")       // opening parenthesis
            .Replace(")", "\\)");      // closing parenthesis
    }
}
