// Create Multi-Page PDF from HTML/XML using HtmlFragment
//
// The example loads an XML/HTML file, creates an Aspose.Pdf Document, adds two pages, inserts the
// same HtmlFragment on each page, and saves the result as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath      = "input.xml";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the XML content as a string (assumed to contain HTML markup)
        string xmlContent = File.ReadAllText(xmlPath);

        try
        {
            // Create a new PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document())
            {
                // ----- Page 1 -------------------------------------------------
                // Add a new page to the document
                Page page1 = pdfDoc.Pages.Add();

                // Create an HtmlFragment from the XML/HTML content
                HtmlFragment htmlFragment1 = new HtmlFragment(xmlContent);

                // Add the fragment to the page's paragraph collection
                page1.Paragraphs.Add(htmlFragment1);

                // ----- Page 2 -------------------------------------------------
                // Add a second page
                Page page2 = pdfDoc.Pages.Add();

                // Create another HtmlFragment (could be different content if needed)
                HtmlFragment htmlFragment2 = new HtmlFragment(xmlContent);

                // Add the second fragment to the second page
                page2.Paragraphs.Add(htmlFragment2);

                // Save the resulting PDF
                pdfDoc.Save(outputPdfPath);
            }

            Console.WriteLine($"PDF created successfully: {outputPdfPath}");
        }
        catch (TypeInitializationException)
        {
            // HtmlFragment rendering may require GDI+ (Windows only)
            Console.WriteLine("HTML rendering requires Windows (GDI+). Operation skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}