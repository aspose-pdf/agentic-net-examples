// Remove Images from PDF and Detect Remaining Text
//
// The example loads a PDF, removes all embedded images from each page, then checks whether any
// textual content remains and writes the result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string resultFilePath = "result.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Remove all images from the page's resources
                // XImageCollection supports Clear() to empty the collection
                page.Resources.Images.Clear();
            }

            // Extract all text from the modified document
            TextAbsorber absorber = new TextAbsorber();
            doc.Pages.Accept(absorber);
            bool textExists = !string.IsNullOrWhiteSpace(absorber.Text);

            // Write detection result to a plain text file
            string result = textExists
                ? "Text found in the document."
                : "No text found in the document.";
            File.WriteAllText(resultFilePath, result);
        }

        Console.WriteLine("Processing completed.");
    }
}