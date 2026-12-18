// Add Link Annotation and Export Annotations to XFDF
//
// Demonstrates loading a PDF, adding a link annotation to the first page, exporting the annotation
// data to XFDF using a MemoryStream, and saving the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // -------------------------------------------------
            // 1. Add a link annotation to the first page
            // -------------------------------------------------
            Page page = doc.Pages[1]; // 1‑based indexing

            // Define the rectangle where the link will appear (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 700, 300, 720);

            // Create the link annotation and set its action (open a URL)
            LinkAnnotation link = new LinkAnnotation(page, linkRect)
            {
                Action = new GoToURIAction("https://example.com")
            };

            // Add the annotation to the page
            page.Annotations.Add(link);

            // -------------------------------------------------
            // 2. Export link annotations to XFDF via MemoryStream
            // -------------------------------------------------
            using (MemoryStream xfdfStream = new MemoryStream())
            {
                // Export only the annotations to the memory stream as XFDF XML
                doc.ExportAnnotationsToXfdf(xfdfStream);

                // (Optional) Reset stream position if you need to read the XFDF content
                xfdfStream.Position = 0;
                // Example: display XFDF as string (for debugging)
                // string xfdfXml = new StreamReader(xfdfStream).ReadToEnd();
                // Console.WriteLine(xfdfXml);
            }

            // -------------------------------------------------
            // 3. Save the modified PDF
            // -------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}' with link annotation added.");
    }
}
