// Read Custom PDF Metadata and Save to Text File
//
// Demonstrates how to load a PDF with PdfFileInfo, retrieve a custom metadata attribute named
// "Project", and write the value to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputTxt = "ProjectInfo.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable; ensure deterministic disposal
            using (PdfFileInfo info = new PdfFileInfo(pdfPath))
            {
                // Retrieve the custom metadata attribute named "Project"
                string projectValue = info.GetMetaInfo("Project");

                if (string.IsNullOrEmpty(projectValue))
                {
                    Console.WriteLine("Custom attribute 'Project' not found in the PDF.");
                }
                else
                {
                    // Save the retrieved value to a text file
                    File.WriteAllText(outputTxt, projectValue);
                    Console.WriteLine($"Project information saved to '{outputTxt}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}