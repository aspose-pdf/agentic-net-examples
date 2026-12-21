// Add Image to PDF Loaded from XML
//
// Loads a PDF represented as an XML file, inserts an image from a file onto the first page, and
// saves the modified document as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for any text‑related classes if needed

class Program
{
    static void Main()
    {
        const string xmlPath   = "input.xml";   // source XML representing a PDF
        const string imagePath = "picture.jpg"; // image file to embed
        const string pdfPath   = "output.pdf";  // result PDF file

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the XML as a PDF document using XmlLoadOptions
        XmlLoadOptions loadOptions = new XmlLoadOptions();
        using (Document doc = new Document(xmlPath, loadOptions))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            // Get the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create an Image object and bind it to the file path
            Image img = new Image
            {
                File = imagePath // use File (or ImageStream) – ImageInfo does not exist in core API
            };

            // Add the image to the page's paragraph collection
            page.Paragraphs.Add(img);

            // Save the modified document as PDF
            doc.Save(pdfPath);
        }

        Console.WriteLine($"PDF saved to '{pdfPath}'.");
    }
}
