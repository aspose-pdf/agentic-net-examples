// Extract PDF Page Box Dimensions to JSON
//
// Opens a PDF, iterates through each page, reads MediaBox and CropBox dimensions, and writes the
// data to separate JSON files.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputFolder = "PageBoxes";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF document. Document implements IDisposable, so we use a using block.
            using (Document doc = new Document(inputPath))
            {
                int pageCount = doc.Pages.Count; // total number of pages

                for (int i = 1; i <= pageCount; i++)
                {
                    // Retrieve the Page object and its PageInfo.
                    Page page = doc.Pages[i];
                    PageInfo info = page.PageInfo;

                    // Build an anonymous object to serialize. All rectangle values are
                    // taken from the Page's MediaBox and CropBox (if present).
                    var pageData = new
                    {
                        PageNumber = i,
                        Width = info.Width,
                        Height = info.Height,
                        MediaBox = new
                        {
                            LowerLeftX = page.MediaBox?.LLX ?? 0,
                            LowerLeftY = page.MediaBox?.LLY ?? 0,
                            UpperRightX = page.MediaBox?.URX ?? 0,
                            UpperRightY = page.MediaBox?.URY ?? 0
                        },
                        CropBox = new
                        {
                            LowerLeftX = page.CropBox?.LLX ?? 0,
                            LowerLeftY = page.CropBox?.LLY ?? 0,
                            UpperRightX = page.CropBox?.URX ?? 0,
                            UpperRightY = page.CropBox?.URY ?? 0
                        }
                    };

                    // Serialize to JSON with indentation for readability.
                    string json = JsonSerializer.Serialize(pageData, new JsonSerializerOptions { WriteIndented = true });

                    // Write each page's JSON to a separate file.
                    string jsonPath = Path.Combine(outputFolder, $"page_{i}.json");
                    File.WriteAllText(jsonPath, json);
                }
            }

            Console.WriteLine("Page box sizes have been written to JSON files.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
