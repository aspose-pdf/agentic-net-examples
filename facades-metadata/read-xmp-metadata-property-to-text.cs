// Read PDF XMP Metadata and Save to Text File
//
// The example loads a PDF, binds it to the XMP metadata handler, registers the Dublin Core
// namespace, retrieves a specific metadata property, and writes the value to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "ReportA.pdf";
        const string txtPath = "ReportA_Meta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(pdfPath);

            // Register the Dublin Core namespace (prefix "dc")
            const string dcPrefix = "dc";
            const string dcNamespace = "http://purl.org/dc/elements/1.1/";
            xmp.RegisterNamespaceURI(dcPrefix, dcNamespace);

            // Retrieve a metadata property (e.g., Dublin Core title)
            string propertyKey = $"{dcPrefix}:title"; // "dc:title"
            string title;

            if (xmp.TryGetValue(propertyKey, out XmpValue value) && value != null)
            {
                title = value.ToStringValue();
            }
            else
            {
                title = "(no title metadata)";
            }

            // Write the retrieved value to a text file
            File.WriteAllText(txtPath, title);

            Console.WriteLine($"Metadata '{propertyKey}' saved to '{txtPath}'.");
        }
    }
}
