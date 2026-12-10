// Split PDF into Individual Pages from Stream
//
// The example loads a PDF from a memory stream, saves it to a temporary file, and uses
// PdfFileEditor.SplitToPages to generate separate PDF files for each page.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdfPath = "input.pdf";
        const string outputFolder = "SplitPages";

        // ------------------------------------------------------------
        // 1️⃣ Ensure a source PDF exists. If it does not, create a minimal
        //    placeholder PDF so the example is self‑contained.
        // ------------------------------------------------------------
        if (!File.Exists(sourcePdfPath))
        {
            using var placeholder = new Document();
            placeholder.Pages.Add();
            placeholder.Save(sourcePdfPath);
        }

        // ------------------------------------------------------------
        // 2️⃣ Prepare the output directory.
        // ------------------------------------------------------------
        Directory.CreateDirectory(outputFolder);

        // ------------------------------------------------------------
        // 3️⃣ Load the PDF from a stream (as required by the task).
        // ------------------------------------------------------------
        byte[] pdfBytes = File.ReadAllBytes(sourcePdfPath);
        using var sourceStream = new MemoryStream(pdfBytes);
        // Aspose.Pdf.Document can be created directly from a stream.
        var document = new Document(sourceStream);

        // ------------------------------------------------------------
        // 4️⃣ PdfFileEditor works only with file paths, so we save the
        //    in‑memory document to a temporary file that the editor can
        //    consume.
        // ------------------------------------------------------------
        string tempPdfPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".pdf");
        document.Save(tempPdfPath);

        try
        {
            // --------------------------------------------------------
            // 5️⃣ Split the temporary PDF into individual page files.
            //    The file name template MUST contain the %NUM% placeholder
            //    which will be replaced by the page number.
            // --------------------------------------------------------
            var editor = new PdfFileEditor();
            string fileNameTemplate = Path.Combine(outputFolder, "input_page_%NUM%.pdf");
            editor.SplitToPages(tempPdfPath, fileNameTemplate);
        }
        finally
        {
            // --------------------------------------------------------
            // 6️⃣ Clean up the temporary file.
            // --------------------------------------------------------
            if (File.Exists(tempPdfPath))
            {
                try { File.Delete(tempPdfPath); } catch { /* ignore cleanup errors */ }
            }
        }

        Console.WriteLine($"PDF split into individual pages under '{outputFolder}'.");
    }
}
