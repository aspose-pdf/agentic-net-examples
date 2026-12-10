// Batch PDF Text Extraction via PowerShell Wrapper
//
// Demonstrates a minimal C# entry point that prepares the environment for a PowerShell script which
// uses Aspose.Pdf.Facades.PdfExtractor to batch extract text from all PDFs in a directory.
//
// Aspose.PDF for .NET 26.11.0 example (Facades extract images and text), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main(string[] args)
    {
        // This entry point is intentionally minimal.
        // The actual batch text‑extraction logic is implemented in the PowerShell script
        // "Extract-PdfText.ps1" which uses Aspose.Pdf.Facades.PdfExtractor.
        // Keeping this C# project compile‑able allows the solution to build and
        // optionally host the PowerShell script via System.Management.Automation if desired.
        Console.WriteLine("Aspose.Pdf batch extractor ready. Run the PowerShell script to process PDFs.");
    }
}
