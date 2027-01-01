// Add and Replace Image in PDF using PdfFileMend and PdfContentEditor
//
// Shows how to bind a PDF, insert an image at specific page coordinates with PdfFileMend, then
// replace that image at the same location using PdfContentEditor, and finally save the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input and output file paths
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string imagePath = "image.png";
        // (Optional) second image to demonstrate replacement – can be the same file
        const string replacementImagePath = "image.png";

        // Verify that required files exist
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
        if (!File.Exists(replacementImagePath))
        {
            Console.Error.WriteLine($"Replacement image file not found: {replacementImagePath}");
            return;
        }

        try
        {
            // -----------------------------------------------------------------
            // 1. Add the original image to the PDF using PdfFileMend
            // -----------------------------------------------------------------
            var mend = new PdfFileMend();
            mend.BindPdf(inputPdfPath);

            // Page number and rectangle coordinates (float values, points)
            int pageNumber = 1;
            float llx = 100f; // lower‑left X
            float lly = 500f; // lower‑left Y
            float urx = 300f; // upper‑right X
            float ury = 700f; // upper‑right Y

            // AddImage(string path, int page, float llx, float lly, float urx, float ury)
            mend.AddImage(imagePath, pageNumber, llx, lly, urx, ury);

            // Save to a temporary file that will be used for the replacement step
            const string tempPdfPath = "temp_intermediate.pdf";
            mend.Save(tempPdfPath);
            mend.Close();

            // -----------------------------------------------------------------
            // 2. Replace the image at the same location using PdfContentEditor
            //    ReplaceImage works by image index on the page (1‑based). Since we
            //    added only one image, its index is 1.
            // -----------------------------------------------------------------
            var editor = new PdfContentEditor();
            editor.BindPdf(tempPdfPath);
            // ReplaceImage(pageNumber, imageIndex, newImagePath)
            editor.ReplaceImage(pageNumber, 1, replacementImagePath);
            editor.Save(outputPdfPath);
            editor.Close();

            // Clean up the intermediate file (optional)
            if (File.Exists(tempPdfPath))
                File.Delete(tempPdfPath);

            Console.WriteLine($"PDF successfully processed and saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
