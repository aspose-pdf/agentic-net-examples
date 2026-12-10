// Extract Image Dimensions from PDF
//
// Loads a PDF, iterates through each page's image resources, captures the width and height of each
// XImage, and saves the collected data to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    // Simple DTO to hold image size information
    private class ImageInfo
    {
        public int PageNumber { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }

    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "images.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // List to collect image size data
        List<ImageInfo> images = new List<ImageInfo>();

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Pages are 1‑based; iterate accordingly
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                // XImageCollection is not a dictionary; iterate directly
                foreach (XImage img in page.Resources.Images)
                {
                    images.Add(new ImageInfo
                    {
                        PageNumber = i,
                        Width = img.Width,
                        Height = img.Height
                    });
                }
            }
        }

        // Serialize the list to JSON with indentation for readability
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(images, jsonOptions);

        // Write JSON to the output file
        File.WriteAllText(outputJsonPath, json);
        Console.WriteLine($"Image dimensions saved to '{outputJsonPath}'.");
    }
}