// Clear Typewriter Form Text on Specific PDF Page
//
// Shows how to clear the values of TextBox (typewriter) form fields and erase visible text
// fragments on page three of a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleared.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least three pages (1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // 1️⃣ Clear the value of every TextBoxField (typewriter form) that lives on page 3.
            foreach (Field field in doc.Form)
            {
                if (field is TextBoxField txt && txt.PageIndex == 3)
                {
                    txt.Value = string.Empty; // remove the field content
                }
            }

            // 2️⃣ Additionally, use TextFragmentAbsorber to erase any visible text fragments
            //    that are not part of a form field on page 3.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages[3].Accept(absorber);

            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = string.Empty; // clear the fragment's text
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleared PDF saved to '{outputPath}'.");
    }
}
