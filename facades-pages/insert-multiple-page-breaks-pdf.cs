// Insert Multiple Page Breaks into PDF using PdfFileEditor
//
// Demonstrates how to insert several blank pages (page breaks) at specific positions in an existing
// PDF by using Aspose.Pdf.Facades.PdfFileEditor and a temporary one‑page blank PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths
        const string inputPath  = "input.pdf";
        const string outputPath = "output_with_breaks.pdf";
        const string blankPdfPath = "blank_page.pdf"; // temporary one‑page blank PDF

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a one‑page blank PDF (used as the page break source).
        // This file is created only once and reused for all insertions.
        CreateBlankPdf(blankPdfPath);

        // Positions (1‑based) where a blank page should be inserted.
        // Example: after page 2 and after page 5 of the original document.
        int[] breakPositions = { 2, 5 };
        Array.Sort(breakPositions); // ensure ascending order

        // PdfFileEditor does NOT implement IDisposable – do NOT wrap in using.
        var editor = new PdfFileEditor();

        // Working file that will be updated after each insertion.
        string workingFile = inputPath;
        string tempFile    = Path.GetTempFileName();

        int offset = 0; // tracks how many pages have been added so far

        foreach (int originalPos in breakPositions)
        {
            // Adjust the position to account for previously inserted pages.
            int adjustedPos = originalPos + offset;

            // Insert a blank page after the adjusted page number.
            // Insert(string inputFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
            // insertLocation is 1‑based and indicates the position *before* which the source pages are inserted.
            // To insert *after* page N we therefore insert at N+1.
            editor.Insert(workingFile, adjustedPos + 1, blankPdfPath, 1, 1, tempFile);

            // Replace the working file with the newly created file.
            if (workingFile != inputPath)
                File.Delete(workingFile); // delete previous temp file

            File.Move(tempFile, workingFile);

            // One new page has been added.
            offset++;
        }

        // If no breaks were inserted, simply copy the original to the output.
        if (workingFile == inputPath)
        {
            File.Copy(inputPath, outputPath, true);
        }
        else
        {
            // Move the final working file to the desired output location.
            File.Copy(workingFile, outputPath, true);
            // Clean up the temporary working file if it is not the original input.
            if (workingFile != inputPath)
                File.Delete(workingFile);
        }

        // Clean up the temporary blank PDF.
        if (File.Exists(blankPdfPath))
            File.Delete(blankPdfPath);

        Console.WriteLine($"PDF with page breaks saved to '{outputPath}'.");
    }

    /// <summary>
    /// Creates a one‑page PDF that contains only a blank page.
    /// </summary>
    private static void CreateBlankPdf(string path)
    {
        using (var doc = new Document())
        {
            // Adding a page without any content results in a blank page.
            doc.Pages.Add();
            doc.Save(path);
        }
    }
}
