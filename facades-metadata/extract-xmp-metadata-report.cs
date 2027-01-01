// Extract XMP Metadata from PDF and Generate Report
//
// The example opens a PDF, reads its XMP metadata using the PdfXmpMetadata facade, parses the XML
// and writes a plain‑text report of all leaf metadata fields.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string reportPath = "metadata_report.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document first (Aspose.Pdf.Document)
        Document pdfDoc = new Document(pdfPath);

        // Initialise the XMP metadata facade with the Document instance
        PdfXmpMetadata xmpFacade = new PdfXmpMetadata(pdfDoc);

        // GetXmpMetadata returns a byte[]; convert it to a UTF‑8 string
        byte[] xmpBytes = xmpFacade.GetXmpMetadata();
        string xmpXml = xmpBytes != null && xmpBytes.Length > 0
            ? Encoding.UTF8.GetString(xmpBytes)
            : string.Empty;

        // Prepare report content
        List<string> reportLines = new List<string>();
        reportLines.Add($"XMP Metadata Report for '{Path.GetFileName(pdfPath)}'");
        reportLines.Add(new string('=', 50));

        if (string.IsNullOrWhiteSpace(xmpXml))
        {
            reportLines.Add("No XMP metadata found in the PDF.");
        }
        else
        {
            // Parse the XMP packet (XML) and enumerate all leaf elements
            XDocument xmpDoc = XDocument.Parse(xmpXml);
            foreach (var element in xmpDoc.Descendants())
            {
                // Consider only elements that contain a value and have no child elements
                if (!element.HasElements && !string.IsNullOrWhiteSpace(element.Value))
                {
                    string name = element.Name.LocalName;
                    string ns = element.Name.NamespaceName;
                    string line = string.IsNullOrEmpty(ns)
                        ? $"{name}: {element.Value}"
                        : $"{ns}:{name}: {element.Value}";
                    reportLines.Add(line);
                }
            }
        }

        // Write the report to a text file
        File.WriteAllLines(reportPath, reportLines);
        Console.WriteLine($"Metadata report generated: {reportPath}");
    }
}
