// Export PDF Form Fields to FDF
//
// Loads a PDF document, enumerates its form fields, and writes the field names and values to a
// minimal FDF file using Aspose.Pdf core APIs.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "FormD.pdf";
        const string outputFdf = "FormD_fields.fdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document containing the form
            using (Document doc = new Document(inputPath))
            {
                // Enumerate all form fields and output basic info
                if (doc.Form != null && doc.Form.Fields != null)
                {
                    foreach (Field field in doc.Form.Fields)
                    {
                        Console.WriteLine($"Field Name: {field.FullName}, Type: {field.GetType().Name}");
                    }
                }
                else
                {
                    Console.WriteLine("No form fields found in the document.");
                }

                // Export the form field data to a simple FDF file (core API only)
                ExportFormDataToFdf(doc, outputFdf);
                Console.WriteLine($"Form data exported to '{outputFdf}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Writes a minimal FDF representation of the form fields using only core Aspose.Pdf APIs.
    /// This implementation creates a basic FDF file that contains the field names and their values.
    /// It is sufficient for many extraction scenarios and avoids the need for the Facades namespace.
    /// </summary>
    private static void ExportFormDataToFdf(Document doc, string fdfPath)
    {
        if (doc.Form == null || doc.Form.Fields == null)
        {
            File.WriteAllText(fdfPath, "%FDF-1.2\n%âãÏÓ\n1 0 obj\n<< /FDF << /Fields [] >> >>\nendobj\ntrailer\n<< /Root 1 0 R >>\n%%EOF");
            return;
        }

        using (var writer = new StreamWriter(fdfPath, false, Encoding.ASCII))
        {
            // FDF header
            writer.WriteLine("%FDF-1.2");
            writer.WriteLine("%âãÏÓ");
            writer.WriteLine("1 0 obj");
            writer.WriteLine("<<");
            writer.WriteLine("/FDF << /Fields [");

            foreach (Field field in doc.Form.Fields)
            {
                string name = EscapeFdfString(field.FullName ?? field.Name ?? string.Empty);
                string value = EscapeFdfString(field.Value?.ToString() ?? string.Empty);
                writer.WriteLine($"<< /T ({name}) /V ({value}) >>");
            }

            // Close the arrays and dictionaries
            writer.WriteLine("] >>");
            writer.WriteLine(">> >>");
            writer.WriteLine("endobj");
            writer.WriteLine("trailer");
            writer.WriteLine("<< /Root 1 0 R >>");
            writer.WriteLine("%%EOF");
        }
    }

    /// <summary>
    /// Escapes parentheses and backslashes according to the PDF/FDF string rules.
    /// </summary>
    private static string EscapeFdfString(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var sb = new StringBuilder();
        foreach (char c in input)
        {
            switch (c)
            {
                case '\\': sb.Append("\\\\"); break;
                case '(': sb.Append("\\("); break;
                case ')': sb.Append("\\)"); break;
                case '\r': sb.Append("\\r"); break;
                case '\n': sb.Append("\\n"); break;
                case '\t': sb.Append("\\t"); break;
                default: sb.Append(c); break;
            }
        }
        return sb.ToString();
    }
}
