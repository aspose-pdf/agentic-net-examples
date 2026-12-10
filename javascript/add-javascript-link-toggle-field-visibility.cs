// Create JavaScript Link Annotation to Toggle PDF Form Field Visibility
//
// Loads a PDF, adds a link annotation on the first page, and assigns a JavaScript action that
// toggles the visibility of a form field named "myField". The modified PDF is then saved.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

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
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Define the rectangle area (llx, lly, urx, ury) where the link will appear
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);

            // Create a link annotation that will execute JavaScript when clicked
            LinkAnnotation link = new LinkAnnotation(page, linkRect);

            // JavaScript toggles the visibility of a form field named "myField"
            // The script checks the current display state and switches between visible and hidden
            string js = @"
                var f = this.getField('myField');
                if (f != null) {
                    f.display = (f.display == display.visible) ? display.hidden : display.visible;
                }
            ";
            link.Action = new JavascriptAction(js);

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified PDF (still inside the using block)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}