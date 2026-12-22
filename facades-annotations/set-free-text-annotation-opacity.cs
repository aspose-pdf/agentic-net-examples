// Set Free Text Annotation Opacity with PdfContentEditor
//
// Demonstrates how to create a Free Text annotation, set its opacity to 50 % and save the PDF using
// PdfContentEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;
using System.Drawing; // for System.Drawing.Color used in DefaultAppearance

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document first – we need a Page object to create the annotation.
        Document doc = new Document(inputPath);
        Page page = doc.Pages[1]; // first page (1‑based index)

        // Rectangle defining the annotation bounds (llx, lly, urx, ury).
        Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

        // FreeTextAnnotation requires a DefaultAppearance (font, size, colour).
        DefaultAppearance appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);
        FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, appearance)
        {
            Title = "Note",
            Contents = "Sample free text annotation",
            Opacity = 0.5f,               // 50 % opacity
            Color = Aspose.Pdf.Color.LightGray // background colour (fully qualified to avoid ambiguity)
        };

        // Add the annotation to the page.
        page.Annotations.Add(freeText);

        // Use PdfContentEditor to bind the modified document and save it.
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(doc); // overload accepts a Document instance
        editor.Save(outputPath);

        Console.WriteLine($"Free Text annotation with 0.5 opacity saved to '{outputPath}'.");
    }
}
