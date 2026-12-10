// Embed DICOM Image in PDF with Alt Text and Extract It
//
// Demonstrates how to create a PDF, embed a DICOM image, assign alternative text for accessibility,
// then read the alt text back from the PDF and save it to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string dicomPath = "sample.dcm";   // input DICOM image
        const string pdfPath = "output.pdf";     // PDF with embedded image
        const string textPath = "alttext.txt";   // extracted alt‑text file
        const string altText = "Chest X‑ray – frontal view";

        if (!File.Exists(dicomPath))
        {
            Console.Error.WriteLine($"DICOM file not found: {dicomPath}");
            return;
        }

        // ---------- Create PDF and embed DICOM image ----------
        using (Document doc = new Document())
        {
            // Add a blank page (Pages are 1‑based)
            Page page = doc.Pages.Add();

            // Create an Image object that loads the DICOM file
            Image dicomImage = new Image
            {
                File = dicomPath
            };

            // Add the image to the page's paragraph collection
            page.Paragraphs.Add(dicomImage);

            // Set alternative text for accessibility on each XImage resource
            foreach (XImage img in page.Resources.Images)
            {
                // TrySetAlternativeText returns a bool indicating success; we ignore it here.
                img.TrySetAlternativeText(altText, page);
            }

            // Save the PDF
            doc.Save(pdfPath);
        }

        // ---------- Open the PDF, read back the alt text, and save to a text file ----------
        using (Document doc = new Document(pdfPath))
        {
            // Assume the PDF has only one page and one image.
            foreach (Page page in doc.Pages)
            {
                foreach (XImage img in page.Resources.Images)
                {
                    // Retrieve the alternative text that was set earlier.
                    // GetAlternativeText returns List<string>; join them into a single string.
                    List<string> altList = img.GetAlternativeText(page);
                    string extractedAlt = altList != null && altList.Any()
                        ? string.Join("; ", altList)
                        : string.Empty;

                    // Write the alt text to a plain‑text file.
                    File.WriteAllText(textPath, extractedAlt);
                    Console.WriteLine($"Alt text extracted and saved to '{textPath}'.");
                    // Exit after the first image (as per this example).
                    return;
                }
            }

            // If no images were found, create an empty text file.
            File.WriteAllText(textPath, string.Empty);
            Console.WriteLine("No images found; empty alt‑text file created.");
        }
    }
}
