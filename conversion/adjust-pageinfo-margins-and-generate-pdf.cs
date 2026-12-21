// Load PDF from XML and Adjust Page Margins
//
// Demonstrates loading a PDF document from its XML representation, modifying the first page's
// margins, and saving the result as a PDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath = "input.xml";
        const string pdfPath = "output.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        try
        {
            // Load PDF structure from its XML representation
            using (Document doc = new Document(xmlPath, new XmlLoadOptions()))
            {
                // Ensure at least one page exists
                if (doc.Pages.Count == 0)
                {
                    Console.Error.WriteLine("No pages found in the loaded document.");
                    return;
                }

                // Adjust margins of the first page (1‑based indexing)
                PageInfo pageInfo = doc.Pages[1].PageInfo;
                // Set left, right, top, bottom margins (in points)
                pageInfo.Margin = new MarginInfo(50, 50, 72, 72);

                // Save the modified document as PDF
                doc.Save(pdfPath);
            }

            Console.WriteLine($"PDF saved to '{pdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
