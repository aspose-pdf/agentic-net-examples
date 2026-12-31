// Read PDF FitWindow Flag and Write to XML Report
//
// Loads a PDF using Aspose.Pdf, retrieves the FitWindow flag, and saves the boolean value into a
// simple XML report file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xmlReportPath = "fitwindow_report.xml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF using Aspose.Pdf Document (exposes FitWindow flag)
            using (var document = new Document(pdfPath))
            {
                bool fitWindow = document.FitWindow;

                // Build a simple XML report
                XDocument report = new XDocument(
                    new XElement("Report",
                        new XElement("FitWindow", fitWindow)
                    )
                );

                // Save the XML report
                report.Save(xmlReportPath);
                Console.WriteLine($"FitWindow flag ({fitWindow}) written to '{xmlReportPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
