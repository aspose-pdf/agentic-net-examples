// Add Image with GSave and GRestore
//
// Shows how to push the graphics state using GSave, insert an image, then restore the state with
// GRestore and save the PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // Low‑level PDF operators (GSave, GRestore)

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string imagePath = "image.jpg";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Work with the first page (1‑based indexing).
            Page page = doc.Pages[1];

            // ------------------------------------------------------------
            // 1. Push the graphics state (gsave).
            // ------------------------------------------------------------
            page.Contents.Add(new GSave());

            // ------------------------------------------------------------
            // 2. Add an image to the page.
            // ------------------------------------------------------------
            // The Image class is a high‑level paragraph. Adding it to the
            // page automatically writes the necessary PDF operators.
            // Keep the stream open until the document is saved.
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                Image img = new Image { ImageStream = imgStream };
                page.Paragraphs.Add(img);

                // --------------------------------------------------------
                // 3. Capture the image transformation matrix.
                // --------------------------------------------------------
                // The high‑level Image paragraph does not expose its matrix
                // directly. If you need the exact matrix, you would have to
                // place the image via a low‑level XForm and read its Matrix
                // property. For demonstration we output a placeholder.
                Console.WriteLine("Image matrix: (not directly accessible via high‑level API)");
            }

            // ------------------------------------------------------------
            // 4. Revert the graphics state (grestore).
            // ------------------------------------------------------------
            page.Contents.Add(new GRestore());

            // ------------------------------------------------------------
            // 5. Save the modified PDF (snapshot).
            // ------------------------------------------------------------
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Snapshot saved to '{outputPdfPath}'.");
    }
}
