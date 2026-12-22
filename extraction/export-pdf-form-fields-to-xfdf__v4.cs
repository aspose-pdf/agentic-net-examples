// Export PDF Form Fields to XFDF
//
// Loads a PDF document, enumerates its AcroForm fields, prints each field's name and value, and
// serialises all form data to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // required for Form and Field classes

class Program
{
    static void Main()
    {
        const string inputPdf = "FormC.pdf";
        const string outputXfdf = "FormC_fields.xfdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Enumerate all form fields and write their names and values to the console
            if (doc.Form != null && doc.Form.Fields != null)
            {
                foreach (var field in doc.Form.Fields)
                {
                    string fieldName = field.Name;
                    string fieldValue = field.Value?.ToString() ?? string.Empty;
                    Console.WriteLine($"Field: {fieldName}, Value: {fieldValue}");
                }
            }

            // Export the complete form data to an XFDF file using a custom serializer
            ExportFormDataToXfdf(doc, outputXfdf);
        }

        Console.WriteLine($"Form data exported to '{outputXfdf}'.");
    }

    /// <summary>
    /// Serialises the AcroForm fields of a PDF document to an XFDF file.
    /// This implementation builds the XFDF XML manually because the core
    /// Aspose.Pdf API does not expose a direct ExportToXfdf method.
    /// </summary>
    /// <param name="doc">The loaded PDF document.</param>
    /// <param name="xfdfPath">The destination XFDF file path.</param>
    private static void ExportFormDataToXfdf(Document doc, string xfdfPath)
    {
        if (doc?.Form?.Fields == null)
        {
            File.WriteAllText(xfdfPath, string.Empty, Encoding.UTF8);
            return;
        }

        XNamespace ns = "http://ns.adobe.com/xfdf/";
        var xfdf = new XDocument(
            new XDeclaration("1.0", "UTF-8", "yes"),
            new XElement(ns + "xfdf",
                new XElement(ns + "fields",
                    doc.Form.Fields.Select(f =>
                        new XElement(ns + "field",
                            new XAttribute("name", f.Name ?? string.Empty),
                            new XElement(ns + "value", f.Value?.ToString() ?? string.Empty)
                        )
                    )
                )
            )
        );

        // Ensure the directory exists
        var dir = Path.GetDirectoryName(Path.GetFullPath(xfdfPath));
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        // Save with UTF‑8 encoding without BOM to match typical XFDF files
        using (var writer = new StreamWriter(xfdfPath, false, new UTF8Encoding(false)))
        {
            xfdf.Save(writer);
        }
    }
}
