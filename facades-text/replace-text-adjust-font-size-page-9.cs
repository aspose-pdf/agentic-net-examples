// Replace Text and Set Font Size on a Specific PDF Page
//
// Demonstrates how to replace the word "Draft" with "Final" on page 9 of a PDF using
// PdfContentEditor, then adjust the font size of the inserted text to 10 points with the high‑level
// Document API.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string tempPath = "temp_replaced.pdf"; // intermediate file

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Use PdfContentEditor to replace the word "Draft" with "Final"
        //    on page 9.  The overload without options is used because the
        //    ReplaceTextOptions class is not available in the referenced
        //    Aspose.Pdf version.
        // ------------------------------------------------------------
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPath);
        editor.ReplaceText("Draft", "Final", 9); // page numbers are 1‑based
        editor.Save(tempPath);

        // ------------------------------------------------------------
        // 2. Open the intermediate PDF with the high‑level Document API
        //    and change the font size of the newly inserted "Final"
        //    fragments to 10 points, but only on page 9.
        // ------------------------------------------------------------
        Document doc = new Document(tempPath);
        TextFragmentAbsorber absorber = new TextFragmentAbsorber("Final");
        doc.Pages.Accept(absorber);
        foreach (TextFragment fragment in absorber.TextFragments)
        {
            // TextFragmentAbsorber does not expose a PageNumber property.
            // Use the Page property of the fragment to filter by page.
            if (fragment.Page != null && fragment.Page.Number == 9)
            {
                fragment.TextState.FontSize = 10;
            }
        }

        // ------------------------------------------------------------
        // 3. Save the final result.
        // ------------------------------------------------------------
        doc.Save(outputPath);

        // Clean up the temporary file.
        if (File.Exists(tempPath))
        {
            File.Delete(tempPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
