// Load XML Template and Insert Image into PDF
//
// The example loads a PDF structure from an XML file, adds an image using a relative file path, and
// saves the resulting PDF document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath = "template.xml";
        const string outputPdf = "result.pdf";
        const string imageRelativePath = "images/picture.png";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load PDF structure from the XML file
        using (Document doc = new Document(xmlPath, new XmlLoadOptions()))
        {
            // Ensure there is at least one page (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            Page page = doc.Pages[1];

            // Define an Image element with a relative file path
            // In recent Aspose.Pdf versions the ImageInfo property is removed; use the File property instead.
            Image img = new Image
            {
                File = imageRelativePath
            };

            // Add the image to the page's content
            page.Paragraphs.Add(img);

            // Save the bound PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
