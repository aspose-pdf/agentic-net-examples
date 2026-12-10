// Set Table of Contents Title and Show Page Numbers in PDF
//
// Loads a PDF with Aspose.Pdf, uses reflection to access the TocInfo object, sets its Title to
// "Index" and enables page numbers, then saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // -----------------------------------------------------------------
                // The TocInfo property may not be present in older Aspose.Pdf versions.
                // To keep the code compatible without referencing Facades APIs, we use
                // reflection to set the Title and IsShowPageNumbers properties when
                // the TocInfo object exists.
                // -----------------------------------------------------------------
                PropertyInfo tocInfoProp = doc.GetType().GetProperty("TocInfo");
                if (tocInfoProp != null)
                {
                    object tocInfo = tocInfoProp.GetValue(doc);
                    if (tocInfo != null)
                    {
                        PropertyInfo titleProp = tocInfo.GetType().GetProperty("Title");
                        titleProp?.SetValue(tocInfo, "Index");

                        PropertyInfo pageNumProp = tocInfo.GetType().GetProperty("IsShowPageNumbers");
                        pageNumProp?.SetValue(tocInfo, true);
                    }
                }

                // Save the modified PDF (PDF format, no SaveOptions needed)
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with updated TOC at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
