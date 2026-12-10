// Apply Text Stamp to All PDF Pages
//
// Creates a one‑page PDF containing the word “Confidential” and uses Aspose.Pdf.Facades.Stamp with
// PdfFileStamp to apply this stamp to every page of an existing PDF, saving the result as
// textStampAll.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "textStampAll.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Build a one‑page PDF that will be used as the stamp (contains text)
        // ---------------------------------------------------------------------
        byte[] stampBytes;
        using (Document stampDoc = new Document())
        {
            Page stampPage = stampDoc.Pages.Add();

            TextFragment tf = new TextFragment("Confidential");
            tf.TextState.FontSize = 48;
            tf.TextState.FontStyle = FontStyles.Bold;
            tf.TextState.ForegroundColor = Aspose.Pdf.Color.Red;
            tf.Position = new Position(100, 500); // position on the page

            stampPage.Paragraphs.Add(tf);

            using (MemoryStream ms = new MemoryStream())
            {
                stampDoc.Save(ms);
                stampBytes = ms.ToArray();
            }
        }

        // ---------------------------------------------------------------
        // 2. Write the stamp PDF to a temporary file – PdfFileStamp works
        //    with file paths (or streams). We'll keep the file for BindPdf.
        // ---------------------------------------------------------------
        string tempStampPath = Path.Combine(Path.GetTempPath(), "tempStamp.pdf");
        File.WriteAllBytes(tempStampPath, stampBytes);

        // ---------------------------------------------------------------
        // 3. Configure a Facades.Stamp that uses the temporary PDF page.
        //    BindPdf(path, pageNumber) tells Aspose which page of the
        //    stamp‑PDF is the stamp content.
        //    Leaving the Pages property unset means "apply to every page".
        // ---------------------------------------------------------------
        Aspose.Pdf.Facades.Stamp facadesStamp = new Aspose.Pdf.Facades.Stamp();
        facadesStamp.BindPdf(tempStampPath, 1); // use page 1 of the stamp PDF
        facadesStamp.IsBackground = false;      // stamp over existing content
        // Optional: adjust position, opacity, etc.
        // facadesStamp.SetOrigin(100, 500);
        // facadesStamp.Opacity = 0.8f;

        // ---------------------------------------------------------------
        // 4. Apply the stamp to all pages of the source PDF.
        // ---------------------------------------------------------------
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(sourcePath);
            pdfStamp.AddStamp(facadesStamp); // single argument of type Aspose.Pdf.Facades.Stamp
            pdfStamp.Save(outputPath);
        }

        // ---------------------------------------------------------------
        // 5. Clean up the temporary stamp file.
        // ---------------------------------------------------------------
        File.Delete(tempStampPath);

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
