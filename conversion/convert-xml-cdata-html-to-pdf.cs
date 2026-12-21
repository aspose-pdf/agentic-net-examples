// Create PDF from HTML CDATA in XML
//
// Loads an XML file, extracts an HTML snippet stored in a CDATA section, and renders it into a PDF
// using Aspose.Pdf's HtmlFragment.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath      = "source.xml";          // XML containing the CDATA with HTML
        const string outputPdf    = "result.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the XML and extract the first CDATA section that holds the HTML snippet
        string htmlCdata;
        try
        {
            XDocument xdoc = XDocument.Load(xmlPath);
            // Assuming the CDATA is directly under the root element; adjust the query as needed
            var cdataNode = xdoc.Root?.FirstNode as XCData;
            if (cdataNode == null)
            {
                Console.Error.WriteLine("No CDATA section with HTML found in the XML.");
                return;
            }
            htmlCdata = cdataNode.Value;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading XML: {ex.Message}");
            return;
        }

        // Create a new PDF document and bind the HTML fragment
        try
        {
            using (Document pdfDoc = new Document())
            {
                // Add a blank page to host the HTML fragment
                Page page = pdfDoc.Pages.Add();

                // HtmlFragment expects a full HTML snippet; the CDATA already contains it
                HtmlFragment htmlFragment = new HtmlFragment(htmlCdata);

                // Add the fragment to the page's paragraphs collection
                page.Paragraphs.Add(htmlFragment);

                // Save the resulting PDF
                pdfDoc.Save(outputPdf);
            }

            Console.WriteLine($"PDF successfully created: {outputPdf}");
        }
        catch (TypeInitializationException)
        {
            // HTML rendering requires GDI+ and is Windows‑only
            Console.WriteLine("HTML rendering requires Windows (GDI+). Operation skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error creating PDF: {ex.Message}");
        }
    }
}