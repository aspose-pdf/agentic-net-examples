// Rotate PDF Page 11 and Retrieve New Dimensions
//
// Loads a PDF, rotates the eleventh page 90° clockwise, obtains its new width and height, saves the
// updated PDF, and writes the dimensions to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputInfo = "Rotated11Info.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Ensure the document has at least 11 pages (1‑based indexing)
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("The document has fewer than 11 pages.");
                return;
            }

            // Access page 11 (1‑based index)
            Page page11 = doc.Pages[11];

            // Rotate the page 90 degrees clockwise using the core API
            page11.Rotate = Rotation.on90;

            // After rotation, retrieve the page dimensions
            double width = page11.PageInfo.Width;
            double height = page11.PageInfo.Height;

            // Save the modified PDF (optional)
            doc.Save("Rotated11.pdf");

            // Write dimensions to a text file
            using (StreamWriter writer = new StreamWriter(outputInfo, false))
            {
                writer.WriteLine("Page 11 rotated 90° clockwise.");
                writer.WriteLine($"New Width : {width}");
                writer.WriteLine($"New Height: {height}");
            }

            Console.WriteLine($"Rotation applied and dimensions written to '{outputInfo}'.");
        }
    }
}
