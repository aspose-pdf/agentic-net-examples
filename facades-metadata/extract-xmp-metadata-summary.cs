// Extract XMP Metadata from PDF and Generate Summary Report
//
// The example opens a PDF, binds it to the PdfXmpMetadata facade, reads common XMP fields (title,
// creator, dates, etc.) and writes a formatted summary to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;                     // Document class
using Aspose.Pdf.Facades;            // PdfXmpMetadata, XmpValue

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string reportPath = "xmp_summary.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF (required only to verify the file exists; XMP handling is done via the facade)
            using (Document doc = new Document(pdfPath))
            {
                // Bind the PDF to the XMP metadata facade
                var xmp = new PdfXmpMetadata();
                xmp.BindPdf(pdfPath);

                // Register the namespaces we are interested in
                xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");
                xmp.RegisterNamespaceURI("xap", "http://ns.adobe.com/xap/1.0/");

                // Helper to read a property safely
                string GetValue(string qualifiedName)
                {
                    return xmp.TryGetValue(qualifiedName, out XmpValue val) ? val.ToStringValue() : string.Empty;
                }

                // Retrieve common XMP properties
                string title = GetValue("dc:title");
                string creator = GetValue("dc:creator");
                string description = GetValue("dc:description");
                string createDate = GetValue("xap:CreateDate");
                string modifyDate = GetValue("xap:ModifyDate");
                string tool = GetValue("xap:CreatorTool");

                // Build report content
                var report = $"XMP Metadata Summary for '{Path.GetFileName(pdfPath)}'{Environment.NewLine}" +
                             "----------------------------------------------------" + Environment.NewLine +
                             $"Title        : {title}{Environment.NewLine}" +
                             $"Creator      : {creator}{Environment.NewLine}" +
                             $"Description  : {description}{Environment.NewLine}" +
                             $"Create Date  : {createDate}{Environment.NewLine}" +
                             $"Modify Date  : {modifyDate}{Environment.NewLine}" +
                             $"Creator Tool : {tool}{Environment.NewLine}";

                // Write report to file
                File.WriteAllText(reportPath, report);
                Console.WriteLine($"XMP summary written to '{reportPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing XMP metadata: {ex.Message}");
        }
    }
}
