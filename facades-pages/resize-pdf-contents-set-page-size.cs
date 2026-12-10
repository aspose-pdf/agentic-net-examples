using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output5.pdf";
        const double newWidth = 500; // points
        const double newHeight = 700; // points

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document.
            Document doc = new Document(inputPath);

            // Prepare resize parameters – we only need to specify zero margins
            // because the actual page size will be set afterwards.
            var resizeParams = PdfFileEditor.ContentsResizeParameters.Margins(0, 0, 0, 0);

            // Resize the contents of all pages (null = all pages).
            PdfFileEditor editor = new PdfFileEditor();
            editor.ResizeContents(doc, null, resizeParams);

            // After the content has been resized, set the desired page size for each page.
            foreach (Page page in doc.Pages)
            {
                page.SetPageSize(newWidth, newHeight);
            }

            // Save the result.
            doc.Save(outputPath);

            Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
