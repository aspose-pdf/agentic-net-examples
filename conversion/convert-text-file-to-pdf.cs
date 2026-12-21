// Convert Text File to PDF using Aspose.Pdf
//
// Demonstrates reading a plain‑text file, creating a PDF document, adding the text as a
// TextFragment, and saving the result as a PDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Path to the plain‑text file to be read
        const string textFilePath = "input.txt";
        // Path for the generated PDF
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(textFilePath))
        {
            Console.Error.WriteLine($"File not found: {textFilePath}");
            return;
        }

        // Read the entire text file
        string fileContent = File.ReadAllText(textFilePath);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document())
        {
            // Add a new blank page to the document
            Page page = pdfDoc.Pages.Add();

            // Create a TextFragment with the file content
            TextFragment txtFragment = new TextFragment(fileContent);

            // Optionally set some text properties (font, size, color)
            txtFragment.TextState.Font = FontRepository.FindFont("Arial");
            txtFragment.TextState.FontSize = 12;
            txtFragment.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the TextFragment to the page's paragraph collection
            page.Paragraphs.Add(txtFragment);

            // Save the PDF to the specified path
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF created successfully at '{outputPdfPath}'.");
    }
}