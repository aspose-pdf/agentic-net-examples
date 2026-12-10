// Extract XMP Metadata from PDF and Generate Summary Report
//
// The example opens a PDF, uses Aspose.Pdf.Facades.PdfXmpMetadata to retrieve the XMP packet,
// parses selected metadata fields, and writes a concise summary report to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "xmp_summary.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load XMP metadata from the PDF using the Facades API
            using (var xmpMetadata = new Aspose.Pdf.Facades.PdfXmpMetadata())
            {
                // Bind the PDF file to the XMP handler
                xmpMetadata.BindPdf(inputPdfPath);

                // Retrieve raw XMP packet (XML) as a byte array
                byte[] rawXmp = xmpMetadata.GetXmpMetadata();

                // Convert to string for XML parsing
                string xmpXml = Encoding.UTF8.GetString(rawXmp);

                // Parse the XMP XML
                XDocument xdoc = XDocument.Parse(xmpXml);

                // Common XMP namespaces
                XNamespace dc   = "http://purl.org/dc/elements/1.1/";
                XNamespace xmp  = "http://ns.adobe.com/xap/1.0/";
                XNamespace pdf  = "http://ns.adobe.com/pdf/1.3/";
                XNamespace pdfx = "http://ns.adobe.com/pdfx/1.3/";

                // Helper to safely get element value
                string GetValue(XNamespace ns, string localName)
                {
                    var elem = xdoc.Root?.Descendants(ns + localName).FirstOrDefault();
                    return elem != null ? elem.Value.Trim() : "(not set)";
                }

                // Extract a few representative fields
                string title          = GetValue(dc,   "title");
                string creator        = GetValue(dc,   "creator");
                string description    = GetValue(dc,   "description");
                string keywords       = GetValue(pdf,  "Keywords");
                string producer       = GetValue(pdf,  "Producer");
                string createDate     = GetValue(xmp,  "CreateDate");
                string modifyDate     = GetValue(xmp,  "ModifyDate");
                string pdfVersion     = GetValue(pdfx, "PDFVersion");

                // Build the summary report
                var sb = new StringBuilder();
                sb.AppendLine("XMP Metadata Summary");
                sb.AppendLine("---------------------");
                sb.AppendLine($"Title          : {title}");
                sb.AppendLine($"Creator        : {creator}");
                sb.AppendLine($"Description    : {description}");
                sb.AppendLine($"Keywords       : {keywords}");
                sb.AppendLine($"Producer       : {producer}");
                sb.AppendLine($"Create Date    : {createDate}");
                sb.AppendLine($"Modify Date    : {modifyDate}");
                sb.AppendLine($"PDF Version    : {pdfVersion}");

                // Write the report to a text file
                File.WriteAllText(reportPath, sb.ToString(), Encoding.UTF8);
                Console.WriteLine($"XMP summary written to '{reportPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing XMP metadata: {ex.Message}");
        }
    }
}