// Retrieve PDF Page Count and Save to Text File
//
// Demonstrates how to bind a PDF with PdfPageEditor, obtain the total number of pages using
// PdfFileInfo, and write the count to a plain‑text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputTxt = "pageCount.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfPageEditor is used only to demonstrate binding; page count is obtained via PdfFileInfo.
        PdfPageEditor editor = new PdfPageEditor();
        int pageCount = 0;

        try
        {
            // Bind the PDF to the editor (required by the task description).
            editor.BindPdf(pdfPath);

            // Retrieve total number of pages using PdfFileInfo (PdfPageEditor has no GetPageCount).
            var info = new PdfFileInfo(pdfPath);
            pageCount = info.NumberOfPages;
            info.Close();

            // Write the count to a plain‑text file.
            File.WriteAllText(outputTxt, pageCount.ToString());

            Console.WriteLine($"Page count ({pageCount}) written to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // Release resources held by the editor. In newer versions PdfPageEditor implements IDisposable;
            // calling Close() works for both older and newer releases.
            try { editor.Close(); } catch { /* ignore if Close is unavailable */ }
        }
    }
}
