// Add and Import PDF Annotations Using XFDF
//
// Demonstrates how to programmatically add a text annotation to a PDF, import additional
// annotations from an XFDF string via a MemoryStream, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";

        // Example XFDF content (normally this would come from elsewhere)
        const string xfdfContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<xfdf xmlns=""http://ns.adobe.com/xfdf/"" xml:space=""preserve"">
  <annots>
    <text page=""1"" rect=""100,500,300,550"" title=""XFDF Note"" contents=""Imported via XFDF""/>
  </annots>
</xfdf>";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // -------------------------------------------------
            // 1. Add an extra annotation programmatically
            // -------------------------------------------------
            // Choose the first page (pages are 1‑based)
            Page page = doc.Pages[1];

            // Define the annotation rectangle (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a text annotation
            TextAnnotation extraAnnotation = new TextAnnotation(page, rect)
            {
                Title    = "Extra Note",
                Contents = "This annotation was added by code.",
                Open     = true,
                Icon     = TextIcon.Note
            };

            // Add the annotation to the page
            page.Annotations.Add(extraAnnotation);

            // -------------------------------------------------
            // 2. Import additional annotations from XFDF via MemoryStream
            // -------------------------------------------------
            // Convert the XFDF string to a UTF‑8 byte array and wrap it in a MemoryStream
            using (MemoryStream xfdfStream = new MemoryStream(Encoding.UTF8.GetBytes(xfdfContent)))
            {
                // ImportAnnotationsFromXfdf reads XFDF from the provided stream and merges the annotations
                doc.ImportAnnotationsFromXfdf(xfdfStream);
            }

            // -------------------------------------------------
            // 3. Save the modified PDF
            // -------------------------------------------------
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with annotations to '{outputPdfPath}'.");
    }
}
